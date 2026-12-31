// The ground the check HeldPlaces stands its player on is the one the game stands a player on (brief 671): where people worked an island's ground the wide grid is cut away and the fine skin carries the feet, on a made-up slope with a level pad in it. Until this was so the check found two slots in world 5's cone city that are not in the game, and passed over what is.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class HeldGroundTests
{
    const int N = 21;
    const float Step = 4f, Half = 40f, PadHalf = 5f, Slope = 0.5f;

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

    [Test]
    public void OnWorkedGroundItIsTheFineSkin()
    {
        var heights = Grid();
        var ground = HeldIsland.Ground(Skin(heights), heights, N, Step, Half, (_, _) => false);
        var before = HeldIsland.Ground(null, heights, N, Step, Half, (_, _) => false);
        Assert.That(ground(4.4f, 0f), Is.EqualTo(0f).Within(0.01f), "the pad is level to its edge");
        Assert.That(before(4.4f, 0f), Is.GreaterThan(0.3f), "where the wide grid already climbs");
        Assert.That(ground(20f, 3f), Is.EqualTo(20f * Slope).Within(0.01f));
    }

    [Test]
    public void AHoleInTheGridIsOpenOnlyWhereNoFineSkinCoversIt()
    {
        var heights = Grid();
        var ground = HeldIsland.Ground(Skin(heights), heights, N, Step, Half, (_, _) => true);
        Assert.That(ground(0f, 0f), Is.EqualTo(0f).Within(0.01f));
        Assert.That(ground(30f, 0f), Is.NaN);
    }
}
