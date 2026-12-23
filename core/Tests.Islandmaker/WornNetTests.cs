// The ways feet wear (#1616), on small made grounds and in the fishing quarter: a way slants up a slope a straight line would climb too steeply, ways join and are never crossed, no way crosses a wall but where it may be climbed, a door that is shut in is said to be unreached, a run on the flat is straightened, what a stretch carries widens and bares it; and the quarter's 52 hill doors all joined to its road, steps wherever a way is steeper than 1 in 2, a few busy ways with paths off them, the same on every run.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class WornNetTests
{
    static readonly WayWalker Walker = new(1f / 8f, 1f / 2.5f, 0.45f);

    static WayGround Ground(Func<float, float, float> height, Func<Vector2, bool> closed = null, IEnumerable<(Vector2 a, Vector2 b)> barriers = null, IEnumerable<(Vector2 a, Vector2 b)> climbs = null) =>
        new(Vector2.zero, new Vector2(60f, 60f), height, p => closed != null && closed(p) ? WayGround.Closed : 1f, p => p.y < 2f, barriers, climbs);

    static readonly Lazy<WornNet> Hill = new(() => FishingQuarter.HillWays(SettlementGrounds.Valley, TestGroundVillages.Quarter));

    static WayDoor Door(float x, float z) => new(new Vector2(x, z + 1.2f), new Vector2(x, z));

    [Test]
    public void AWaySlantsUpASlopeTooSteepToClimbStraight()
    {
        var net = WornNet.Lay(Ground((_, z) => z * 0.4f), new[] { Door(30f, 40f) }, Walker);
        float steepest = net.stretches.Max(s => WornNet.Steepest(s.line, net.ground.height));
        TestContext.Out?.WriteLine($"{net.walks[0]:0.0} m for 38, steepest {steepest:0.00}");
        Assert.IsEmpty(net.unreached);
        Assert.Greater(net.walks[0], 45f);
        Assert.Less(net.stretches.Sum(s => s.Length), 200f);
    }

    [Test]
    public void ARunOnTheFlatIsStraight()
    {
        var net = WornNet.Lay(Ground((_, _) => 0f), new[] { Door(30f, 40f) }, Walker);
        Assert.AreEqual(1, net.stretches.Count);
        Assert.LessOrEqual(net.stretches[0].line.Length, 3);
        Assert.IsTrue(net.stretches[0].fromDoor && net.stretches[0].toEnd);
    }

    [Test]
    public void WaysThatRunCloseJoinAndCountTheirDoors()
    {
        var net = WornNet.Lay(Ground((_, _) => 0f), new[] { Door(27f, 40f), Door(30f, 42f), Door(33f, 40f) }, Walker);
        var ends = net.stretches.Where(s => s.toEnd).ToList();
        Assert.AreEqual(1, ends.Count, "one mouth");
        Assert.AreEqual(3, ends[0].carried);
        var single = net.stretches.First(s => s.carried == 1);
        Assert.Greater(ends[0].Half, single.Half);
        Assert.Greater(ends[0].Wear, single.Wear);
        var path = ends[0].AsPath(PathGround.Lawn, 1);
        Assert.AreEqual(ends[0].line, path.line);
        Assert.AreEqual(ends[0].Half, path.halfWide[0]);
        Assert.LessOrEqual(new WornStretch(ends[0].line, 100, false, true).Half, PathNear.MostHalfWide);
    }

    [Test]
    public void AWayGoesRoundAWallToItsGateAndADoorShutInIsUnreached()
    {
        var wall = new[] { (new Vector2(-1f, 20f), new Vector2(45f, 20f)), (new Vector2(47.5f, 20f), new Vector2(61f, 20f)) };
        var net = WornNet.Lay(Ground((_, _) => 0f, null, wall), new[] { Door(20f, 40f) }, Walker);
        Assert.IsEmpty(net.unreached);
        Assert.IsEmpty(net.stretches.SelectMany(s => Enumerable.Range(1, s.line.Length - 1).Where(i => wall.Any(w => WaysThroughWalls.Crosses(s.line[i - 1], s.line[i], w.Item1, w.Item2, out _)))));
        Assert.IsTrue(net.stretches.Any(s => s.line.Any(p => p.x > 40f)), "by the gate");
        var shut = WornNet.Lay(Ground((_, _) => 0f, null, new[] { (new Vector2(-1f, 20f), new Vector2(61f, 20f)) }), new[] { Door(20f, 40f), Door(20f, 10f) }, Walker);
        CollectionAssert.AreEqual(new[] { 0 }, shut.unreached);
    }

    [Test]
    public void AStepTooSteepIsClimbedOnlyWhereAFlightCanStand()
    {
        float Terrace(float x, float z) => z > 20.3f ? 1.5f : 0f;
        Assert.AreEqual(1, WornNet.Lay(Ground(Terrace), new[] { Door(30f, 40f) }, Walker).unreached.Count);
        var climb = (new Vector2(40f, 20.3f), new Vector2(44f, 20.3f));
        var net = WornNet.Lay(Ground(Terrace, null, null, new[] { climb }), new[] { Door(30f, 40f) }, Walker);
        Assert.IsEmpty(net.unreached);
        Assert.IsTrue(net.stretches.Any(s => Enumerable.Range(1, s.line.Length - 1).Any(i => WaysThroughWalls.Crosses(s.line[i - 1], s.line[i], climb.Item1, climb.Item2, out _))));
    }

    static bool ByAFlight(WorkedGround g, Vector2[] line, Vector2 at)
    {
        foreach (var f in g.Flights)
        {
            var w = g.Works.walls[f.wall];
            var dir = (w.to - w.from).normalized;
            var drop = w.outward * GroundWorks.WallBack;
            if (WornNet.Segment(at, w.from + dir * f.from + drop, w.from + dir * f.to + drop) > 1.2f) continue;
            for (int i = 1; i < line.Length; i++)
                if (WaysThroughWalls.Crosses(line[i - 1], line[i], w.from, w.to, out _)) return true;
        }
        return false;
    }

    [Test]
    public void EveryHillDoorOfTheQuarterIsJoinedToItsRoad()
    {
        var plan = TestGroundVillages.Quarter;
        var net = Hill.Value;
        var hill = plan.houses.Where(h => h.row > 0).ToList();
        float Straight(Vector2 p) => Enumerable.Range(1, plan.road.Count - 1).Min(i => WornNet.Segment(p, plan.road[i - 1], plan.road[i]));
        var mouths = plan.hill.Where(s => s.toEnd).Select(s => s.carried).OrderByDescending(n => n).ToList();
        TestContext.Out?.WriteLine($"{hill.Count - net.unreached.Count} of {hill.Count} hill doors joined; the walk {net.walks.Average():0.0} m, {net.walks.Average() / hill.Average(h => Straight(h.Door)):0.00} times the straight line; {plan.hill.Sum(s => s.Length):0} m of way; mouths {string.Join(", ", mouths)}");
        Assert.AreEqual(52, hill.Count);
        Assert.IsEmpty(net.unreached);
        Assert.AreEqual(hill.Count, mouths.Sum(), "every door comes out on the road");
        foreach (var s in plan.hill.Where(s => s.toEnd)) Assert.Less(Straight(s.line[^1]), FishingQuarter.RoadWide * 0.5f);
        foreach (var h in hill) Assert.IsTrue(plan.hill.Any(s => s.fromDoor && Vector2.Distance(s.line[0], h.Door) < 0.25f), $"house {h.seed}'s way starts at its door");
        Assert.GreaterOrEqual(mouths.Count(n => n <= 5), 5, "paths of a few doors");
        Assert.GreaterOrEqual(mouths.Take(3).Sum(), hill.Count / 2, "a few busy ways");
        Assert.Greater(mouths[0], 10);
    }

    [Test]
    public void NoWayOfTheQuartersHillIsSteepButByAFlightOfSteps()
    {
        var plan = TestGroundVillages.Quarter;
        var g = (WorkedGround)TestGrounds.Of(FishingQuarter.Key);
        int byFlights = 0;
        var steep = new List<string>();
        foreach (var s in plan.hill)
            foreach (var (from, to, grade) in WornNet.Strides(s.line, g.Height))
            {
                if (grade <= WayWalker.StepsFrom) continue;
                if (ByAFlight(g, s.line, (from + to) * 0.5f)) byFlights++;
                else steep.Add($"1 in {1f / grade:0.0} at {from}");
            }
        TestContext.Out?.WriteLine($"{g.Flights.Count} flights; strides steeper than 1 in 2: {byFlights} at a flight, {steep.Count} elsewhere");
        Assert.IsEmpty(steep, string.Join("\n", steep));
    }

    [Test]
    public void TheQuartersWaysNeverCrossWithoutJoiningAndAreTheSameOnEveryRun()
    {
        var plan = TestGroundVillages.Quarter;
        var all = plan.hill;
        for (int a = 0; a < all.Count; a++)
            for (int b = a + 1; b < all.Count; b++)
                for (int i = 1; i < all[a].line.Length; i++)
                    for (int j = 1; j < all[b].line.Length; j++)
                        if (WaysThroughWalls.Crosses(all[a].line[i - 1], all[a].line[i], all[b].line[j - 1], all[b].line[j], out var at))
                            Assert.IsTrue(new[] { all[a].line[0], all[a].line[^1], all[b].line[0], all[b].line[^1] }.Any(p => Vector2.Distance(p, at) < 0.05f), $"ways {a} and {b} cross at {at}");
        var again = Hill.Value;
        Assert.AreEqual(all.Count, again.stretches.Count);
        for (int a = 0; a < all.Count; a++) CollectionAssert.AreEqual(all[a].line, again.stretches[a].line);
        Assert.AreEqual(all.Count, FishingQuarter.Paths(plan).Count());
    }
}
