// The ground's layers on plain made-up ground (B93, F61): the grass is lush in a hollow and dry on a ridge; on a low island the side the weather comes from is the dry one; on an island tall enough to make its own rain that side is the lush one and the lee golden; the worn bare spots are only where it is dry; and where an island says how wet a place is, the wet is lush and the dry golden. It is the same ground wherever an island's grid is laid.
using NUnit.Framework;
using UnityEngine;

public class GroundLayersTests
{
    const int N = 101;
    const float Step = 4f, Half = 200f;

    static GroundLayers.Map Made(System.Func<Vector2, float> ground, System.Func<Vector2, Vector2> wet = null, Vector2 shift = default)
    {
        var heights = new float[N * N];
        for (int j = 0; j < N; j++)
            for (int i = 0; i < N; i++)
                heights[j * N + i] = ground(new Vector2(-Half + i * Step, -Half + j * Step));
        return GroundLayers.Make(heights, N, Step, Half, Vector2.right, 7, shift, wet);
    }

    static float Cone(Vector2 at, float high) => high * Mathf.Max(0f, 1f - at.magnitude / 190f);

    static readonly Vector2 Weather = new(100f, 0f), Lee = new(-100f, 0f);

    [Test]
    public void AHollowIsLushAndARidgeDry()
    {
        var map = Made(p => 10f + (Mathf.Abs(p.x - 100f) < 8f ? -4f : 0f) + (Mathf.Abs(p.x + 100f) < 8f ? 4f : 0f));
        GroundLayers.Layers hollow = map.At(new Vector2(100f, 0f)), ridge = map.At(new Vector2(-100f, 0f)), flat = map.At(Vector2.zero);
        Assert.Greater(hollow.lush, 0.8f);
        Assert.Less(ridge.lush, 0.05f);
        Assert.Less(flat.lush, 0.05f);
        Assert.Greater(ridge.dry, hollow.dry + 0.3f);
        Assert.Greater(ridge.dry, flat.dry + 0.3f);
    }

    [Test]
    public void OnALowIslandTheWeatherSideIsTheDryOne()
    {
        var map = Made(p => Cone(p, 60f));
        Assert.Greater(map.At(Weather).dry, map.At(Lee).dry + 0.3f);
        Assert.Less(map.At(Weather).lush, 0.05f, "no rain of its own");
    }

    [Test]
    public void OnAnIslandThatMakesItsOwnRainTheWeatherSideIsLushAndTheLeeGolden()
    {
        var map = Made(p => Cone(p, 150f));
        Assert.Greater(map.At(Weather).lush, 0.7f);
        Assert.Less(map.At(Lee).lush, 0.05f);
        Assert.Greater(map.At(Lee).dry, map.At(Weather).dry + 0.3f);
    }

    [Test]
    public void TheBareWornSpotsAreOnlyWhereTheGrassIsDry()
    {
        var map = Made(p => Cone(p, 60f));
        int dry = 0, worn = 0;
        for (float x = -180f; x <= 180f; x += Step)
            for (float y = -180f; y <= 180f; y += Step)
            {
                var at = map.At(new Vector2(x, y));
                if (at.dry < 0.15f) Assert.AreEqual(0f, at.worn, $"a worn spot among green grass at {x}, {y}");
                else dry++;
                if (at.worn > 0.2f) worn++;
            }
        Assert.Greater(worn, dry / 50, "some worn spots");
        Assert.Less(worn, dry / 2, "spots, not the whole of it");
    }

    [Test]
    public void WhereAnIslandSaysHowWetItIsTheWetIsLushAndTheDryGolden()
    {
        var map = Made(_ => 10f, p => new Vector2(Mathf.Clamp01(0.5f + p.y / 160f), p.x > 0f ? 1f : 0f));
        GroundLayers.Layers wet = map.At(new Vector2(100f, 100f)), dry = map.At(new Vector2(100f, -100f)), unsaid = map.At(new Vector2(-100f, 100f));
        Assert.Greater(wet.lush, 0.95f);
        Assert.Less(wet.dry, 0.05f);
        Assert.Less(dry.lush, 0.05f);
        Assert.Greater(dry.dry, unsaid.dry + 0.5f);
        Assert.Less(unsaid.lush, 0.05f, "where it says nothing the ground is as it was");
        for (float y = -190f; y < 186f; y += Step)
            Assert.Less(Mathf.Abs(map.At(new Vector2(100f, y + Step)).lush - map.At(new Vector2(100f, y)).lush), 0.3f, $"a hard line across the grass at {y}");
    }

    [Test]
    public void TheSoftPatchesStayWithTheGroundWhenTheGridIsLaidElsewhere()
    {
        var shift = new Vector2(48f, -20f);
        GroundLayers.Map here = Made(_ => 10f), there = Made(_ => 10f, null, shift);
        float least = 1f, most = 0f;
        for (float x = -120f; x <= 120f; x += 20f)
            for (float y = -120f; y <= 120f; y += 20f)
            {
                float patch = here.At(new Vector2(x, y)).patch;
                Assert.That(there.At(new Vector2(x, y) + shift).patch, Is.EqualTo(patch).Within(0.01f), $"the patch at {x}, {y} moved");
                least = Mathf.Min(least, patch);
                most = Mathf.Max(most, patch);
            }
        Assert.Greater(most - least, 0.3f, "the grass all one shade");
    }

    [Test]
    public void OffTheMapReadsItsEdge()
    {
        var map = Made(p => Cone(p, 60f));
        var edge = map.At(new Vector2(Half, 0f));
        Assert.AreEqual(edge.patch, map.At(new Vector2(Half + 500f, 0f)).patch);
        Assert.AreEqual(map.At(new Vector2(0f, -Half)).patch, map.At(new Vector2(0f, -Half - 500f)).patch);
    }
}
