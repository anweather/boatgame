// The islands' leaf sheets as painted (#1709): every picture has leaf and air, lies inside the outline it is cut by, keeps its share of leaf at every smaller copy, and bark is whole; the same sheet every time; and packed into blocks it is the size a card reads, with its edge and its colours kept.
using System;
using System.Collections.Concurrent;
using NUnit.Framework;
using UnityEngine;

public class IslandSprayPaintTests
{
    static readonly ConcurrentDictionary<LeafSheet, Lazy<Color[][]>> painted = new();

    static Color[][] Of(LeafSheet sheet) => painted.GetOrAdd(sheet, s => new Lazy<Color[][]>(() => IslandSprayPaint.Sheet(s))).Value;

    static float Share(Color[][] sheet, int mip, int cell)
    {
        int size = CutLeaves.Tile >> mip, wide = IslandSprayPaint.Wide >> mip, n = 0;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                if (sheet[mip][(cell / CutLeaves.Across * size + y) * wide + cell % CutLeaves.Across * size + x].a >= 0.5f) n++;
        return n / (float)(size * size);
    }

    [Test]
    public void EveryPictureHasLeafAndAirAndIsAsThickFarOff([Values] LeafSheet sheet)
    {
        var all = Of(sheet);
        for (int k = 0; k < IslandLeaves.Cells; k++)
        {
            var picture = IslandLeaves.On(sheet)[k];
            bool bark = picture.ToString().EndsWith("Bark", StringComparison.Ordinal);
            float near = Share(all, 0, k);
            Assert.That(near, Is.InRange(bark ? 0.76f : 0.12f, bark ? 1f : 0.72f), picture.ToString());
            for (int m = 1; m < 6; m++) Assert.AreEqual(near, Share(all, m, k), m < 4 ? 0.02f : 0.07f, $"{picture}, copy {m}");
        }
    }

    [Test]
    public void EveryPictureLiesInsideItsOutline([Values] LeafSheet sheet)
    {
        var all = Of(sheet)[0];
        for (int k = 0; k < IslandLeaves.Cells; k++)
        {
            var picture = IslandLeaves.On(sheet)[k];
            int leaf = 0, cut = 0;
            for (int y = 0; y < CutLeaves.Tile; y++)
                for (int x = 0; x < CutLeaves.Tile; x++)
                {
                    if (all[(k / CutLeaves.Across * CutLeaves.Tile + y) * IslandSprayPaint.Wide + k % CutLeaves.Across * CutLeaves.Tile + x].a < 0.5f) continue;
                    leaf++;
                    if (Mathf.Abs((x + 0.5f) / CutLeaves.Tile - 0.5f) > IslandLeaves.HalfAt(picture, (y + 0.5f) / CutLeaves.Tile)) cut++;
                }
            Assert.Less(cut / (float)leaf, 0.06f, picture.ToString());
        }
    }

    [Test]
    public void TheSameSheetEveryTime() => CollectionAssert.AreEqual(Of(LeafSheet.Fells)[2], IslandSprayPaint.Sheet(LeafSheet.Fells)[2]);

    [Test]
    public void PackedItKeepsItsEdgeAndItsColours([Values(LeafSheet.Fells, LeafSheet.Warm)] LeafSheet sheet)
    {
        var all = Of(sheet);
        var packed = BlockPacked.Packed(all, IslandSprayPaint.Wide, IslandSprayPaint.High);
        Assert.AreEqual(BlockPacked.Bytes(IslandSprayPaint.Wide, IslandSprayPaint.High, IslandSprayPaint.Mips), packed.Length);
        Assert.Less(packed.Length, 2.9e6);
        double off = 0, moved = 0, leaf = 0, n = 0;
        for (int y = 0; y < IslandSprayPaint.High; y += 3)
            for (int x = 0; x < IslandSprayPaint.Wide; x += 3)
            {
                Color was = all[0][y * IslandSprayPaint.Wide + x], now = BlockPacked.At(packed, 0, IslandSprayPaint.Wide, x, y), shown = was.gamma;
                n++;
                if (was.a >= 0.5f != now.a >= 0.5f) moved++;
                if (was.a < 0.5f) continue;
                leaf++;
                off += (Mathf.Abs(shown.r - now.r) + Mathf.Abs(shown.g - now.g) + Mathf.Abs(shown.b - now.b)) / 3f;
            }
        TestContext.Out?.WriteLine($"{sheet}: colours off by {off / leaf:0.0000}, {moved / n:0.0000} of the edge moved");
        Assert.Less(off / leaf, 0.03);
        Assert.Less(moved / n, 0.004);
    }
}
