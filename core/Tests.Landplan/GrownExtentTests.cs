// The size an island tells its readers (C154): every island but the grown home tells today's numbers, field for field, so nothing moves with the switch off; the grown home tells its true peak, an extent that holds all its land and reef though it is longer than wide with the village on its east point, and the bench's view under the reef lands in its lagoon, not on its ridge.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class GrownExtentTests
{
    protected virtual int[] Seeds => new[] { 1, 6 };

    static readonly Dictionary<int, IslandPlan> grown = new();

    public static IslandPlan Grown(int seed)
    {
        lock (grown)
        {
            if (!grown.TryGetValue(seed, out var plan)) grown[seed] = plan = IslandPlan.MakeHome(seed);
            return plan;
        }
    }

    static void SameAsItsFields(IslandPlan p, string what)
    {
        var e = p.Extent;
        Assert.AreEqual(p.centre, e.centre, what);
        Assert.AreEqual(p.radius, e.radius, 0f, what);
        Assert.AreEqual(p.stretch, e.stretch, 0f, what);
        Assert.AreEqual(p.turn, e.turn, 0f, what);
        Assert.AreEqual(p.rough, e.rough, 0f, what);
        Assert.AreEqual(p.reefAt, e.reefAt, 0f, what);
        Assert.AreEqual(p.peak, e.peak, 0f, what);
        Assert.AreEqual(p.radius > 0f ? p.radius : p.reefAt, e.ShoreRadius, 0f, what);
    }

    [Test]
    public void EveryIslandButTheHomeTellsItsFieldsNumbers()
    {
        var world = new IslandWorld();
        var near = new List<IslandPlan>();
        foreach (int seed in new[] { 1, 2, 6, 13 })
        {
            var home = IslandPlan.MakeKeptHome(seed);
            SameAsItsFields(home, $"seed {seed}: home");
            SameAsItsFields(home.Moved(World.Around), $"seed {seed}: home a world away");
            SameAsItsFields(world.Wreck(seed), $"seed {seed}: the wreck cay");
            SameAsItsFields(world.Forest(seed), $"seed {seed}: the forest island");
            world.Near(seed, World.HomeCentre, 20000f, near);
            foreach (var p in near.Where(p => p.Grown == null)) SameAsItsFields(p, $"seed {seed}: the island at {p.centre}");
            var e = home.Extent;
            float b = (home.gapBearing + 180f) * Mathf.Deg2Rad;
            var dir = new Vector2(Mathf.Sin(b), -Mathf.Cos(b));
            var was = home.centre + dir * home.radius;
            for (float r = home.radius; r < home.radius * 3f; r += 2f)
            {
                float h = home.Height(home.centre + dir * r);
                if (h < -3f && h > -6f) { was = home.centre + dir * r; break; }
            }
            Assert.AreEqual(was, home.UnderTheReef(out var way), $"seed {seed}: the bench's view under the reef where it was");
            Assert.AreEqual(dir, way);
            Assert.AreEqual(home.centre, e.centre);
        }
    }

    [Test]
    public void TheGrownHomeTellsItsTrueSize()
    {
        foreach (int seed in Seeds)
        {
            var p = Grown(seed);
            var g = p.Grown;
            var e = p.Extent;
            float top = float.MinValue, outer = 0f, reef = 0f;
            for (float x = -p.half; x <= p.half; x += 8f)
                for (float z = -p.half; z <= p.half; z += 8f)
                {
                    var at = p.centre + new Vector2(x, z);
                    float h = p.Shape(at, out float coral, out _, out _);
                    float r = e.Local(at).magnitude;
                    if (h > 0f)
                    {
                        top = Mathf.Max(top, h);
                        outer = Mathf.Max(outer, r);
                    }
                    if (coral > 0.3f && (at - g.wreckCentre).magnitude > GrownHome.WreckHalf) reef = Mathf.Max(reef, r);
                }
            TestContext.Out?.WriteLine($"EXTENT seed {seed}: peak {e.peak:0.0} m (the highest of an 8 m grid {top:0.0}), {e.radius * 2f * e.stretch:0} by {e.radius * 2f:0} m, land out to {outer:0} of {e.radius * (1f + e.rough):0}, reef out to {reef:0} of {e.reefAt:0}");
            Assert.That(e.peak, Is.InRange(280f, 330f), $"seed {seed}: the peak is the ridge's, not today's 27 m");
            Assert.GreaterOrEqual(e.peak, top, $"seed {seed}: no ground above the peak");
            Assert.Less(e.peak - top, 3f, $"seed {seed}: the peak is the ground's own top");
            Assert.AreEqual(e.peak, p.Height(g.HighestAt), 0f);
            Assert.That(e.radius * 2f, Is.InRange(1000f, 1200f), $"seed {seed}: as wide as the island");
            Assert.That(e.radius * 2f * e.stretch, Is.InRange(1550f, 1750f), $"seed {seed}: as long as the island");
            Assert.LessOrEqual(outer, e.radius * (1f + e.rough), $"seed {seed}: every bit of land inside the shore's reach");
            Assert.LessOrEqual(reef, e.reefAt, $"seed {seed}: the reef inside the reef's reach");
            Assert.Less(e.Local(p.village).magnitude, e.radius * (1f + e.rough), $"seed {seed}: the village inside the extent, on its east point");
            Assert.Greater(e.Local(p.village).magnitude, e.radius * 0.7f, $"seed {seed}: the village toward its end, not in its middle");
        }
    }

    [Test]
    public void TheBenchsViewUnderTheReefIsInTheLagoonNotOnTheRidge()
    {
        foreach (int seed in Seeds)
        {
            var p = Grown(seed);
            var at = p.UnderTheReef(out var way);
            float h = p.Height(at);
            TestContext.Out?.WriteLine($"REEF-UNDER seed {seed}: at {at}, {h:0.0} m, {(at - p.centre).magnitude:0} m from the middle");
            Assert.That(h, Is.InRange(-6f, -3f), $"seed {seed}: the view is under water over the reef's lagoon");
            Assert.Less(p.Height(at - way * 40f), p.Height(at - way * 400f) + 1f, $"seed {seed}: the land lies behind it");
        }
    }
}

[Category("Long")]
public class GrownExtentEverySeedTests : GrownExtentTests
{
    protected override int[] Seeds => GrownHomeEverySeedTests.EverySeed;
}
