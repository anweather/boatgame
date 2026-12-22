// The home village's ground map (C149, VillageGroundMap): the grass keeps off the ground where the map is trodden, at the very texel trodden and not beyond, and the shader's rectangle runs from the map's corner to its far corner.
using NUnit.Framework;
using UnityEngine;

public class VillageGroundMapTests
{
    const int Wide = 24, High = 18;
    const float Texel = 0.25f;
    static readonly Vector2 Corner = new(-7.3f, 12.6f);

    static byte[] Trodden(params (int x, int z)[] at)
    {
        var rgba = new byte[Wide * High * 4];
        foreach (var (x, z) in at) rgba[(z * Wide + x) * 4] = 255;
        return rgba;
    }

    static Vector2 Middle(int x, int z) => Corner + new Vector2((x + 0.5f) * Texel, (z + 0.5f) * Texel);

    [Test]
    public void TheGrassKeepsOffWhereTheMapIsTrodden()
    {
        var kept = VillageGroundMap.Trodden(Corner, Texel, Wide, High, Trodden((7, 5), (20, 14)));
        Assert.IsTrue(kept.Kept(Middle(7, 5)));
        Assert.IsTrue(kept.Kept(Middle(20, 14)));
        Assert.IsFalse(kept.Kept(Middle(9, 5)), "two texels along is grass");
        Assert.IsFalse(kept.Kept(Middle(7, 7)), "two texels up is grass");
        Assert.IsFalse(kept.Kept(Middle(12, 9)));
    }

    [Test]
    public void OnlyTheTroddenByteKeepsTheGrassOff()
    {
        var rgba = new byte[Wide * High * 4];
        for (int i = 0; i < Wide * High; i++)
        {
            rgba[i * 4 + 1] = 255;
            rgba[i * 4 + 2] = 255;
            rgba[i * 4 + 3] = 255;
        }
        var kept = VillageGroundMap.Trodden(Corner, Texel, Wide, High, rgba);
        for (int z = 0; z < High; z++)
            for (int x = 0; x < Wide; x++)
                Assert.IsFalse(kept.Kept(Middle(x, z)), $"texel {x},{z}: worn, damp or wet but not trodden");
    }

    [Test]
    public void TheShadersRectangleSpansTheMap()
    {
        var map = new VillageGroundMap { corner = Corner, texel = Texel, width = Wide, height = High };
        var r = map.Rect;
        Vector2 Uv(Vector2 p) => new((p.x - r.x) * r.z, (p.y - r.y) * r.w);
        var lo = Uv(Corner);
        var hi = Uv(Corner + new Vector2(Wide * Texel, High * Texel));
        Assert.AreEqual(0f, lo.x, 1e-5f);
        Assert.AreEqual(0f, lo.y, 1e-5f);
        Assert.AreEqual(1f, hi.x, 1e-5f);
        Assert.AreEqual(1f, hi.y, 1e-5f);
    }
}
