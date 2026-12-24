// The village's hill path on the grown home island (C170): found again on the grown ground by the path's own rules from today's foot to today's top, its first stretch on the kept ground today's to the bit, no stretch steeper than today's steepest, clear of the streams and on the land; the shrine, the storm shrine's bowl and the calm stone where they stand today; the open grass of today's hilltop kept apart from the ridge's; today's path untouched with the switch off.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GrownHillPathTests
{
    const int Seed = 1;
    const float ShrineReach = 2.1f;
    protected virtual int[] Seeds => new[] { 1, 13 };
    static readonly Dictionary<int, (IslandPlan today, IslandPlan grown)> made = new();

    static (IslandPlan today, IslandPlan grown) Pair(int seed)
    {
        lock (made)
        {
            if (!made.TryGetValue(seed, out var pair)) made[seed] = pair = (IslandPlan.MakeHome(seed), IslandPlan.MakeGrownHome(seed));
            return pair;
        }
    }

    static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);

    [Test]
    public void WithTheSwitchOffThePathIsTodays()
    {
        var home = new IslandWorld().Home(Seed);
        var today = IslandPlan.MakeHome(Seed);
        Assert.IsNull(home.Grown);
        Assert.AreEqual(today.path.points.Count, home.path.points.Count);
        for (int i = 0; i < today.path.points.Count; i++) Assert.AreEqual(today.path.points[i], home.path.points[i]);
        var grown = Pair(Seed).grown;
        Assert.AreEqual(today.path.points.Count, grown.Grown.old.path.points.Count, "the kept ground is graded by today's path");
    }

    [Test]
    public void ThePathRunsFromTodaysFootToTodaysTop()
    {
        foreach (int seed in Seeds)
        {
            var (today, grown) = Pair(seed);
            var a = today.path;
            var b = grown.path;
            Assert.IsNotNull(b, $"seed {seed}: a path");
            Assert.AreEqual(a.points[0], b.points[0], $"seed {seed}: its foot is today's");
            Assert.Less((b.Top - a.Top).magnitude, 1f, $"seed {seed}: its top within a metre of today's in the plane");
            int same = 0;
            for (int i = 0; i < a.points.Count && grown.Grown.KeptOutside(Flat(a.points[i])) < HillPathFound.AgainOff; i++)
            {
                Assert.AreEqual(a.points[i], b.points[i], $"seed {seed}: point {i}, on or by the kept ground, is today's");
                same++;
            }
            TestContext.Out?.WriteLine($"PATH seed {seed}: {b.points.Count} points (today {a.points.Count}), the first {same} today's, grade {b.grade} (today {a.grade}), top {b.top} (today {a.top})");
            Assert.Greater(same, 0, $"seed {seed}: the foot on the kept ground");
        }
    }

    [Test]
    public void NoStretchIsSteeperThanTodaysSteepest()
    {
        foreach (int seed in Seeds)
        {
            var (today, grown) = Pair(seed);
            float was = today.path.Steepest(today, out _), now = grown.path.Steepest(grown, out var where);
            TestContext.Out?.WriteLine($"STEEP seed {seed}: {now:0.000} at {where} (today {was:0.000})");
            Assert.LessOrEqual(now, was + 1e-4f, $"seed {seed}: the steepest stretch at {where}");
            Assert.LessOrEqual(grown.path.SteepestDrawn(grown), HillPath.WalkableDrawn, $"seed {seed}: the drawn ground walkable");
        }
    }

    [Test]
    public void ThePathKeepsToTheLandAndClearOfTheStreams()
    {
        foreach (int seed in Seeds)
        {
            var (_, grown) = Pair(seed);
            var g = grown.Grown;
            float bench = HillPath.Flat + HillPath.Eased;
            foreach (var p in grown.path.points)
            {
                var xz = Flat(p);
                Assert.Greater(g.StreamDistance(xz), GrownHome.StreamHalf + bench, $"seed {seed}: the path's bench at {xz} off every stream bed");
                Assert.Greater(grown.Height(xz), 1f, $"seed {seed}: the path at {xz} on the land");
                Assert.Greater(p.y, 1f, $"seed {seed}: the path's level at {xz} above the sea");
            }
            for (int i = 1; i < grown.path.points.Count; i++)
            {
                var a = Flat(grown.path.points[i - 1]);
                var b = Flat(grown.path.points[i]);
                foreach (var stream in g.streams)
                    for (int k = 1; k < stream.at.Count; k++)
                        Assert.IsFalse(Crosses(a, b, stream.at[k - 1], stream.at[k]), $"seed {seed}: the path crosses a stream between {a} and {b}");
            }
        }
    }

    static bool Crosses(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
    {
        float Side(Vector2 p, Vector2 q, Vector2 r) => (q.x - p.x) * (r.y - p.y) - (q.y - p.y) * (r.x - p.x);
        return Side(a, b, c) * Side(a, b, d) < 0f && Side(c, d, a) * Side(c, d, b) < 0f;
    }

    [Test]
    public void TheShrineTheBowlAndTheStoneStandWhereTheyStandToday()
    {
        var (today, grown) = Pair(Seed);
        var places = new[] { ("the shrine", today.path.Top, grown.path.Top), ("the storm shrine's bowl", today.path.StormShrine, grown.path.StormShrine), ("the calm stone", today.path.CalmStone, grown.path.CalmStone) };
        foreach (var (what, was, now) in places)
        {
            var before = new Vector3(was.x, today.Height(was), was.y);
            var after = new Vector3(now.x, grown.Height(now), now.y);
            TestContext.Out?.WriteLine($"SHRINE {what}: {after} (today {before}), {(after - before).magnitude:0.00} m");
            Assert.Less((after - before).magnitude, 1.5f, $"{what} within 1.5 m of today's");
            Assert.Greater(after.y, 1f, $"{what} on the land");
        }
        Assert.AreEqual(grown.path.top.y, grown.Height(grown.path.Top), 0.01f, "the shrine on its levelled pad");
    }

    [Test]
    public void TodaysHilltopIsOpenGrassApartFromTheRidges()
    {
        var (today, grown) = Pair(Seed);
        float ridge = grown.Extent.peak;
        float todays = InlandPlants.Peak(BeachPlants.Heights(today, out _, out _));
        Assert.AreEqual(todays, grown.Grown.TodaysPeak, 0f);
        Assert.IsTrue(InlandPlants.OnTheHilltop(grown, grown.path.Top, grown.Height(grown.path.Top), ridge), "the shrine's top is open, as today");
        Assert.IsTrue(InlandPlants.OnTheHilltop(grown, grown.Grown.HighestAt, grown.Grown.Highest, ridge), "the ridge's top is open too");
        int same = 0;
        for (float x = -today.radius; x <= today.radius; x += 6f)
            for (float z = -today.radius; z <= today.radius; z += 6f)
            {
                var at = today.centre + new Vector2(x, z);
                bool was = InlandPlants.OnTheHilltop(today, today.Height(at), todays);
                bool now = InlandPlants.OnTheHilltop(grown, at, grown.Height(at), ridge);
                if (was) Assert.IsTrue(now, $"today's hilltop at {at} is open on the grown island");
                if (was) same++;
            }
        Assert.Greater(same, 0);
        var low = grown.Grown.World(grown.Grown.peakAt - 400f, grown.Grown.Spine(grown.Grown.peakAt - 400f));
        Assert.IsFalse(InlandPlants.OnTheHilltop(grown, low, grown.Height(low), ridge), "the ridge's middle flank is not a hilltop");
    }

    [Test]
    [Category("Long")]
    public void TheShrineStandsClearOfTheRocksAndThePalms()
    {
        var (_, grown) = Pair(Seed);
        var heights = BeachPlants.Heights(grown, out int n, out float step);
        var palms = PalmGroves.Place(grown, Seed);
        var standing = new List<Vector2>();
        foreach (var p in palms) standing.Add(p.Foot);
        var rocks = IslandRocks.Build(new IslandOptions(), grown, heights, n, step, standing);
        var places = new[] { ("the shrine", grown.path.Top, ShrineReach), ("the storm shrine's bowl", grown.path.StormShrine, 0.6f), ("the calm stone", grown.path.CalmStone, 0.6f) };
        foreach (var (what, at, reach) in places)
        {
            foreach (var r in rocks.rocks)
            {
                var rock = grown.centre + new Vector2(r.at.x, r.at.z);
                Assert.Greater((rock - at).magnitude, reach + 0.5f * Mathf.Max(r.size.x, r.size.z), $"{what} at {at} clear of the rock at {rock}");
            }
            foreach (var p in palms)
                Assert.Greater((grown.centre + p.Foot - at).magnitude, reach + 0.5f, $"{what} at {at} clear of the palm at {grown.centre + p.Foot}");
        }
    }
}

[Category("Long")]
public class GrownHillPathEverySeedTests : GrownHillPathTests
{
    protected override int[] Seeds => GrownHomeEverySeedTests.EverySeed;
}
