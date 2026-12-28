using System.Linq;
using NUnit.Framework;
using UnityEngine;

// A painting pressed on a worker (PaintingPacked): every level of it is there, it is half the bytes of one with a see-through part, and the wall that waited in the plain mean keeps its colour when the picture comes.
public class PaintingPackedTests
{
    static Color At(byte[] packed, int wide, int x, int y)
    {
        var block = new byte[16];
        System.Array.Copy(packed, (y / 4 * (wide / 4) + x / 4) * 8, block, 8, 8);
        block[0] = 255;
        return BlockPacked.At(block, 0, 4, x % 4, y % 4);
    }

    [TestCase(CityLooks.Combed), TestCase(CityLooks.Knapped), TestCase(CityLooks.KnappedPale)]
    public void APaintingHasTheMeanTheWallWaitedIn(string look)
    {
        var p = KitGrain.TonesOf(KitGrain.StuffOf(look));
        var packed = PaintingPacked.Of(p);
        Assert.AreEqual(BlockPacked.Bytes(p.width, p.height, PaintingPacked.Levels(p.width, p.height), true), packed.Length);
        var sum = Vector3.zero;
        int n = 0;
        for (int y = 0; y < p.height; y += 3)
            for (int x = 0; x < p.width; x += 3, n++)
            {
                var c = At(packed, p.width, x, y).linear;
                sum += new Vector3(c.r, c.g, c.b);
            }
        sum /= n;
        foreach (float v in new[] { sum.x, sum.y, sum.z }) Assert.AreEqual(PaintingPacked.Held, v, 0.02f, look);
    }

    [Test]
    public void EveryLevelIsHalfTheOneBeforeDownToOneDot()
    {
        var levels = PaintingPacked.Lit(Enumerable.Repeat(new Color(0.5f, 0.4f, 0.3f, 1f), 16 * 8).ToArray(), 16, 8);
        CollectionAssert.AreEqual(new[] { 128, 32, 8, 2, 1 }, levels.Select(l => l.Length));
        Assert.AreEqual(PaintingPacked.Held, levels[^1][0].g, 0.001f);
    }

    [TestCase(1024, 768), TestCase(512, 1536), TestCase(1024, 512)]
    public void ThePictureHasEveryBlockTheCardAsksFor(int wide, int high)
    {
        int asked = 0;
        for (int w = wide, h = high; ; w = System.Math.Max(1, w / 2), h = System.Math.Max(1, h / 2))
        {
            asked += (w + 3) / 4 * ((h + 3) / 4) * 8;
            if (w == 1 && h == 1) break;
        }
        Assert.AreEqual(asked, BlockPacked.Bytes(wide, high, PaintingPacked.Levels(wide, high), true));
    }
}
