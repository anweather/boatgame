// The cut leaves' sheet (#1709): every picture on it is a fair share leaf and a fair share air, lies inside the piece it is laid on, keeps the same share at every smaller copy so a far crown neither thins nor fills, and is made of the kit's own colours.
using NUnit.Framework;
using UnityEngine;

public class SprayPaintTests
{
    static float Share(int mip, LeafSpray spray)
    {
        var all = SprayPaint.Sheet(CutLeaves.SheetOf(spray))[mip];
        int size = CutLeaves.Tile >> mip, wide = SprayPaint.Wide >> mip, k = (int)spray % CutLeaves.Each, n = 0;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                if (all[(k / CutLeaves.Across * size + y) * wide + k % CutLeaves.Across * size + x].a >= 0.5f) n++;
        return n / (float)(size * size);
    }

    [Test]
    public void EveryPictureIsAsThickFarOffAsNear([Values] LeafSpray spray)
    {
        float near = Share(0, spray);
        bool strewn = spray == LeafSpray.FallenPetals;
        Assert.That(near, strewn ? Is.InRange(0.03f, 0.12f) : spray >= LeafSpray.PalmFrond ? Is.InRange(0.1f, 0.6f) : Is.InRange(0.2f, 0.72f));
        for (int m = 1; m < 6; m++) Assert.AreEqual(near, Share(m, spray), m < 4 ? 0.02f : 0.06f, $"copy {m}");
    }

    [Test]
    public void ASprayLiesInsideThePieceItIsLaidOn([Values(LeafSpray.Flowers, LeafSpray.FlowersGold, LeafSpray.Fronds, LeafSpray.Broad, LeafSpray.BroadGold, LeafSpray.BroadCoral, LeafSpray.Breadfruit, LeafSpray.Candlenut, LeafSpray.HillLeaf, LeafSpray.CloudLeaf, LeafSpray.GreatLeaf, LeafSpray.CaneLeaf, LeafSpray.CrotonLeaf, LeafSpray.SilverLeaf, LeafSpray.Rosettes)] LeafSpray spray)
    {
        var all = SprayPaint.Sheet(CutLeaves.SheetOf(spray))[0];
        int k = (int)spray % CutLeaves.Each, leaf = 0, cut = 0;
        for (int y = 0; y < CutLeaves.Tile; y++)
            for (int x = 0; x < CutLeaves.Tile; x++)
            {
                if (all[(k / CutLeaves.Across * CutLeaves.Tile + y) * SprayPaint.Wide + k % CutLeaves.Across * CutLeaves.Tile + x].a < 0.5f) continue;
                leaf++;
                float v = (y + 0.5f) / CutLeaves.Tile, half = v < 0.5f ? Mathf.Lerp(CutLeaves.HalfWide[0], CutLeaves.HalfWide[1], v * 2f) : Mathf.Lerp(CutLeaves.HalfWide[1], CutLeaves.HalfWide[2], v * 2f - 1f);
                if (Mathf.Abs((x + 0.5f) / CutLeaves.Tile - 0.5f) > half) cut++;
            }
        Assert.Less(cut / (float)leaf, CutLeaves.SheetOf(spray) == 0 ? 0.06f : 0.012f);
    }

    [Test]
    public void AFlowerSprayIsRedAndAFrondIsGreen()
    {
        (float r, float g) Of(LeafSpray spray)
        {
            var all = SprayPaint.Sheet(0)[3];
            int size = CutLeaves.Tile >> 3, wide = SprayPaint.Wide >> 3, k = (int)spray;
            float r = 0f, g = 0f;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    if (all[(k / CutLeaves.Across * size + y) * wide + k % CutLeaves.Across * size + x] is { a: >= 0.5f } c) (r, g) = (r + c.r, g + c.g);
            return (r, g);
        }
        Assert.Greater(Of(LeafSpray.Flowers).r, Of(LeafSpray.Flowers).g * 1.8f);
        Assert.Greater(Of(LeafSpray.Fronds).g, Of(LeafSpray.Fronds).r * 1.5f);
    }

    [Test]
    public void ASheetPackedOnAWorkerIsTheSheetThatWasPainted([Values(0, 1, 2, 3)] int sheet)
    {
        var all = SprayPaint.Sheet(sheet);
        var packed = BlockPacked.Packed(all, SprayPaint.Wide, SprayPaint.High);
        Assert.AreEqual(BlockPacked.Bytes(SprayPaint.Wide, SprayPaint.High, SprayPaint.Mips), packed.Length);
        float off = 0f;
        int seen = 0, crossed = 0;
        for (int y = 3; y < SprayPaint.High; y += 11)
            for (int x = 3; x < SprayPaint.Wide; x += 11)
            {
                Color was = all[0][y * SprayPaint.Wide + x], now = BlockPacked.At(packed, 0, SprayPaint.Wide, x, y), shown = was.gamma;
                if (was.a >= 0.5f != now.a >= 0.5f && Mathf.Abs(was.a - 0.5f) > 0.08f) crossed++;
                if (was.a < 0.5f) continue;
                seen++;
                off += (Mathf.Abs(shown.r - now.r) + Mathf.Abs(shown.g - now.g) + Mathf.Abs(shown.b - now.b)) / 3f;
            }
        TestContext.Out?.WriteLine($"sheet {sheet}: colours off by {off / seen:0.000}");
        Assert.Less(off / seen, 0.03f);
        Assert.AreEqual(0, crossed);
    }

}
