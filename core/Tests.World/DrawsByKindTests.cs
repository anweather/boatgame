// The draws of a frame by kind (#1647): a solid thing in the picture is drawn twice and once more a shadow square its shade falls in, a thing out of the picture only for its shade, and a thing that is neither not at all; the kinds are the names without their numbers, said dearest first.
using NUnit.Framework;
using UnityEngine;

public class DrawsByKindTests
{
    static readonly SeenFrame Noon = new(new Vector3(0f, 2f, 0f), Vector3.forward, Vector3.up, 60f, 16f / 9f, new Vector3(0.2f, 1f, 0f).normalized);

    static void Box(string kind, Vector3 middle, float half, bool pictured, bool casts, int passes = 2) => DrawsByKind.Tell(kind, middle - Vector3.one * half, middle + Vector3.one * half, pictured, casts, 10, passes);

    [Test]
    public void EachThingIsCountedAsItIsDrawn()
    {
        DrawsByKind.Listen(Noon);
        Box("near", new Vector3(0f, 1f, 6f), 1f, true, false);
        Box("far", new Vector3(0f, 1f, 600f), 1f, true, true);
        Box("behind", new Vector3(0f, 1f, -600f), 1f, true, true);
        Box("seen through", new Vector3(0f, 1f, 6f), 1f, true, false, 1);
        Box("shade", new Vector3(0f, 1f, 40f), 1f, false, true);
        DrawsByKind.Stop();
        Box("late", new Vector3(0f, 1f, 6f), 1f, true, true);
        Assert.AreEqual(2, DrawsByKind.Rows["near"].Draws);
        Assert.AreEqual(2, DrawsByKind.Rows["far"].Draws, "no shade of it falls within the shadows' reach");
        Assert.IsFalse(DrawsByKind.Rows.ContainsKey("behind"));
        Assert.AreEqual(1, DrawsByKind.Rows["seen through"].Draws);
        Assert.AreEqual(0, DrawsByKind.Rows["shade"].picture);
        Assert.GreaterOrEqual(DrawsByKind.Rows["shade"].shade, 1);
        Assert.IsFalse(DrawsByKind.Rows.ContainsKey("late"), "nobody listens any more");
        Assert.AreEqual(5 + DrawsByKind.Rows["shade"].shade, DrawsByKind.Draws);
    }

    [Test]
    public void WhatStandsInAShadowSquareIsFoundInIt()
    {
        for (int k = 0; k < SeenFrame.Squares; k++)
        {
            var (middle, radius) = Noon.Square(k);
            Assert.IsTrue(Noon.Shades(k, middle, middle));
            Assert.IsTrue(Noon.Shades(k, middle + Noon.toLight * 30f, middle + Noon.toLight * 30f + Vector3.one * 0.1f), "over it, toward the sun");
            var aside = middle + Vector3.forward * (radius + 5f);
            Assert.IsFalse(Noon.Shades(k, aside, aside + Vector3.one));
        }
        Assert.Greater(Noon.Square(3).radius, 25f);
    }

    [Test]
    public void AKindIsItsNameWithoutItsNumbers()
    {
        Assert.AreEqual("Ground", DrawsByKind.KindOf("Ground 12"));
        Assert.AreEqual("Cliff m", DrawsByKind.KindOf("Cliff 4 m -1 0 3"));
        Assert.AreEqual("Palm trunks", DrawsByKind.KindOf("Palm trunks (Clone)"));
        Assert.AreEqual("unnamed", DrawsByKind.KindOf("7"));
    }

    [Test]
    public void TheDearestIsSaidFirst()
    {
        DrawsByKind.Listen(Noon);
        for (int k = 0; k < 3; k++) Box("many", new Vector3(0f, 1f, 90f), 1f, true, false);
        Box("one", new Vector3(0f, 1f, 90f), 1f, true, false);
        DrawsByKind.Stop();
        Assert.AreEqual("DRAWS 8 counted, 8 in the picture and 0 for the sun's shadows, 0 thousand triangles; many 6 (6+0, 0k); 1 kinds more 2", DrawsByKind.Said(1));
    }
}
