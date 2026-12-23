// The giant bird's shadow (K43): it passes only over bird mountain islands strange enough, never at night, under cloud, in fog or a storm, always after its sign, in from the sea and out again over the island's top at its pace; the same on a second making; its outline is a bird's, as wide as said and the same on both sides, and it falls down the sun's rays, so a hill has it where the ray through the hill meets it.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RocTests
{
    static readonly LegendSettings Settings = LegendSettings.Default;

    static (RocIsland roc, IslandShape shape, int seed)[] islands;

    static (RocIsland roc, IslandShape shape, int seed)[] Islands => islands ??= new[] { 1, 2, 16 }.AsParallel().AsOrdered().Select(seed =>
    {
        var (placed, w) = LegendGrounds.WorldOf(seed);
        var p = LegendGrounds.Shadowed(placed, w)[0];
        var shape = IslandMaker.Fitted(p.recipe, out _);
        return (LegendGrounds.Roc(seed, p, shape), shape, seed);
    }).ToArray();

    static RocPassing[] Passings(RocIsland roc) => Enumerable.Range(0, 24).Select(k => roc.In(k)).Where(p => p != null).ToArray();

    [Test]
    public void ItPassesOnlyInTheSunWithNothingBetween()
    {
        int passes = 0;
        foreach (var (roc, _, seed) in Islands)
            foreach (var p in Passings(roc))
            {
                passes++;
                for (double t = p.begins; t <= p.ends; t += 7.0)
                {
                    Assert.GreaterOrEqual(Mathf.Asin(roc.Sun(t).y) * Mathf.Rad2Deg, Settings.leastSun - 0.1f, $"seed {seed}: the sun");
                    var m = WeatherAhead.At(seed, roc.centre, t, PaceSettings.Default, 0f, Warmth.Latitude(roc.centre.y), new WeatherCells.Systems());
                    Assert.Less(m.storm, 0.1f, $"seed {seed}: a storm");
                    Assert.Less(m.local.Seen.overcast, 0.4f, $"seed {seed}: overcast");
                    Assert.Less(m.fog, 0.1f, $"seed {seed}: fog");
                }
            }
        Assert.Greater(passes, 6);
    }

    [Test]
    public void TheSignComesFirstAndTheSeaBeforeTheLand()
    {
        foreach (var (roc, shape, seed) in Islands)
            foreach (var p in Passings(roc))
            {
                Assert.AreEqual(30.0, p.reaches - p.silent, 1e-3);
                Assert.AreEqual(10.0, p.reaches - p.flat, 1e-3);
                Assert.AreEqual(60.0, p.rises - p.leaves, 1e-3);
                for (float x = -roc.reach; x <= roc.reach; x += 15f)
                    for (float y = -roc.reach; y <= roc.reach; y += 15f)
                    {
                        var at = new Vector2(x, y);
                        float h = shape.Height(at);
                        if (h <= 0f || h > 1.5f) continue;
                        Assert.Less(p.Shade(at, h, p.reaches - 1.0), 0.05f, $"seed {seed}: on the shore before its sign has run");
                        Assert.Less(p.Shade(at, h, p.leaves + 1.0), 0.05f, $"seed {seed}: on the shore after it has gone");
                    }
                Assert.Greater(p.Shade(roc.top, roc.topHeight, p.over), 0.9f, $"seed {seed}: the top is under it");
                Assert.AreEqual(Settings.shadowSpeed, (p.CentreAtSea(p.over + 1.0) - p.CentreAtSea(p.over)).magnitude, 0.01f);
            }
    }

    [Test]
    public void TheSameOnASecondMaking()
    {
        var (roc, shape, seed) = Islands[0];
        var again = new RocIsland(seed, roc.key, roc.centre, roc.reach, shape.Height, PaceSettings.Default, 0f, Settings);
        for (long k = 0; k < 12; k++)
        {
            var a = roc.In(k);
            var b = again.In(k);
            Assert.AreEqual(a == null, b == null);
            if (a == null) continue;
            Assert.AreEqual(a.over, b.over);
            Assert.AreEqual(a.way, b.way);
            Assert.AreEqual(a.Shade(roc.top, roc.topHeight, a.over + 1.0), b.Shade(roc.top, roc.topHeight, b.over + 1.0));
        }
        var next = roc.Next(0.0);
        Assert.AreSame(next, roc.Now(next.over));
        Assert.IsNull(roc.Now(next.silent - 40.0));
    }

    [Test]
    public void TheOutlineIsABirdsAsWideAsSaidAndTheSameOnBothSides()
    {
        Assert.Greater(RocOutline.Inside(Vector2.zero), 0.05f, "its body");
        Assert.Greater(RocOutline.Inside(new Vector2(0.5f, 0.1f)), 0.05f, "its wing");
        Assert.Less(RocOutline.Inside(new Vector2(0.45f, -0.3f)), 0f, "between the wing and the tail");
        Assert.Less(RocOutline.Inside(new Vector2(0.88f, 0.24f)), 0f, "between its end feathers");
        float widest = 0f;
        for (float x = -1.2f; x <= 1.2f; x += 0.01f)
            for (float y = -0.6f; y <= 0.6f; y += 0.01f)
            {
                float inside = RocOutline.Inside(new Vector2(x, y));
                Assert.AreEqual(inside, RocOutline.Inside(new Vector2(-x, y)), 1e-5f);
                if (inside > 0f) widest = Mathf.Max(widest, Mathf.Abs(x));
            }
        Assert.AreEqual(1f, widest, 0.02f);
    }

    [Test]
    public void ItFallsDownTheSunsRays()
    {
        var sun = new Vector3(0.6f, 0.6f, 0f).normalized;
        var p = new RocPassing { begins = 0.0, over = 100.0, ends = 200.0, way = Vector2.up, speed = 25f, span = 90f, birdHigh = 600f, showsOver = 1f, sun = _ => sun };
        Assert.Greater(p.Shade(Vector2.zero, 0f, 100.0), 0.9f);
        Assert.Less(p.Shade(Vector2.zero, 100f, 100.0), 0.05f, "a hilltop there is clear of it");
        Assert.Greater(p.Shade(new Vector2(100f, 0f), 100f, 100.0), 0.9f, "the hilltop up the ray has it");
        Assert.Greater(p.Dark(new Vector2(0f, 9f), 0f, 1f), p.Dark(new Vector2(0f, 18f), 0f, 1f));
    }
}
