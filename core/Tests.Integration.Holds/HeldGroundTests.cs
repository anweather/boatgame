// The ground the check HeldPlaces stands its player on is the one the game stands a player on (brief 671): where people worked an island's ground the wide grid is cut away and the fine skin carries the feet, on a made-up slope with a level pad in it. Until this was so the check found two slots in world 5's cone city that are not in the game, and passed over what is.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class HeldGroundTests
{
    const int N = 21;
    const float Step = 4f, Half = 40f, PadHalf = 7f, Slope = 0.5f;

    static bool OnThePad(Vector2 p) => Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.y)) < PadHalf;

    static float Worked(Vector2 p, out float coral, out float rock)
    {
        (coral, rock) = (0f, 0f);
        return OnThePad(p) ? 0f : p.x * Slope;
    }

    static float[] Grid()
    {
        var heights = new float[N * N];
        for (int k = 0; k < heights.Length; k++) heights[k] = Worked(new Vector2(k % N * Step - Half, k / N * Step - Half), out _, out _);
        return heights;
    }

    static FineGround Skin(float[] heights) => FineGround.Of(new List<FineArea> { new(Vector2.zero, PadHalf * 2f, PadHalf * 2f, 0f) }, heights, new Color[N * N], N, Step, Half, Vector2.zero, Worked);

    static HeldPlaces Walked(bool skinned)
    {
        var heights = Grid();
        var fine = skinned ? Skin(heights) : null;
        var a = new HeldPlaces.Asked { name = "made up", lo = Vector2.one * -20f, hi = Vector2.one * 20f, water = (_, _) => HeldPlaces.Dry, ground = HeldIsland.Ground(fine, heights, N, Step, Half, (_, _) => false) };
        a.solids.AddRange(HeldIsland.Skin(fine));
        return new HeldPlaces(a);
    }

    [Test]
    public void OnWorkedGroundOneStandsOnTheFineSkin()
    {
        Vector3 byTheEdge = new(6.7f, 0f, 0f), outside = new(16f, 16f * Slope, 3f);
        Assert.That(Walked(true).ComeTo(byTheEdge), "the pad is level to its edge");
        Assert.That(Walked(false).ComeTo(byTheEdge), Is.False, "where the wide grid already climbs over it");
        Assert.That(Walked(true).ComeTo(outside));
    }

    [Test]
    public void UnderTheSkinTheGridIsOpen()
    {
        var heights = Grid();
        var fine = Skin(heights);
        var ground = HeldIsland.Ground(fine, heights, N, Step, Half, (i, _) => i == 0);
        Assert.That(ground(0f, 0f), Is.NaN, "the skin is there instead");
        Assert.That(ground(-39f, 0f), Is.NaN, "a hole of the rock's");
        Assert.That(ground(30f, 0f), Is.EqualTo(30f * Slope).Within(0.01f));
    }

    [Test]
    public void ARiversDepthIsAskedOverTheSkinAndNeverOverNothing()
    {
        var heights = Grid();
        var fine = Skin(heights);
        var bed = HeldIsland.Bed(HeldIsland.Ground(fine, heights, N, Step, Half, (_, _) => false), fine);
        Assert.That(bed(0f, 0f), Is.EqualTo(0f).Within(0.01f), "the pad, not the river's own height as over a hole");
        Assert.That(bed(30f, 0f), Is.EqualTo(30f * Slope).Within(0.01f));
    }
}
