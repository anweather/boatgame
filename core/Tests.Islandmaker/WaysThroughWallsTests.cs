// Every village's ways meet its walls only at a way through (C149, the user's rule of 2026-12-10): each test-ground village's ways walked a quarter metre at a time cross no wall, fence or hedge but at a gap or gate, and climb a retaining wall only by a flight of steps laid up it; the quarter's road and lanes the same; no gateway much wider than its way, even where the way crosses at a slant; a low pad wall stepped by one step, a high one by a flight, two up one wall never overlapping; and the checker itself finds a way laid straight through a wall.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class WaysThroughWallsTests
{
    static IEnumerable<(string key, VillageDrawing drawn)> Villages()
    {
        yield return (CoastalVillageDrawn.Key, CoastalVillageDrawn.Of(TestGroundVillages.Coastal));
        yield return (FieldVillageDrawn.Key, FieldVillageDrawn.Of(TestGroundVillages.Field));
        yield return (FjordVillageDrawn.Key, FjordVillageDrawn.Of(TestGroundVillages.Fjord));
        yield return (ForestVillageDrawn.Key, ForestVillageDrawn.Of());
        yield return (MountainVillageDrawn.Key, MountainVillageDrawn.Of());
        yield return (TundraVillageDrawn.Key, TundraVillageDrawn.Of());
    }

    static List<WallCrossing> Of(string key, VillageDrawing v)
    {
        var g = (WorkedGround)TestGrounds.Of(key);
        var ways = v.ways.Select(w => w.line).ToList();
        return WaysThroughWalls.Crossings(key, ways, WaysThroughWalls.Bounds(v).Concat(WaysThroughWalls.Retaining(g)));
    }

    [Test]
    public void NoVillageWayGoesThroughAWall()
    {
        var all = new List<WallCrossing>();
        foreach (var (key, v) in Villages())
        {
            var found = Of(key, v);
            TestContext.Out?.WriteLine($"{key}: {v.ways.Count} ways, {v.bounds.Count} bounds, {found.Count} through a wall");
            foreach (var c in found) TestContext.Out?.WriteLine($"  {c}");
            all.AddRange(found);
        }
        Assert.IsEmpty(all, string.Join("\n", all));
    }

    [Test]
    public void NoQuarterWayGoesThroughAWall()
    {
        var g = (WorkedGround)TestGrounds.Of(FishingQuarter.Key);
        var plan = TestGroundVillages.Quarter;
        var ways = new List<Vector2[]> { plan.road.ToArray() };
        ways.AddRange(plan.lanes);
        var walls = plan.fences.SelectMany(f => Enumerable.Range(1, f.Length - 1).Select(i => (f[i - 1], f[i], "fence"))).Concat(WaysThroughWalls.Retaining(g));
        var found = WaysThroughWalls.Crossings(FishingQuarter.Key, ways, walls);
        var steps = WorkedGround.FlightStones(g.Works, g.Height, g.Flights);
        TestContext.Out?.WriteLine($"{g.Flights.Count} flights, {steps.Count} steps");
        Assert.Greater(g.Flights.Count, 10, "the lanes climb the pads' walls by steps");
        Assert.Greater(steps.Count, g.Flights.Count, "each flight has its steps");
        for (int i = 1; i < g.Flights.Count; i++)
            if (g.Flights[i].wall == g.Flights[i - 1].wall) Assert.Greater(g.Flights[i].from, g.Flights[i - 1].to, "two flights up one wall never overlap");
        foreach (var c in found) TestContext.Out?.WriteLine($"  {c}");
        Assert.IsEmpty(found, string.Join("\n", found));
    }

    [Test]
    public void AWayLaidThroughAWallIsFoundAndOneThroughAGapIsNot()
    {
        var drawn = new VillageDrawing();
        drawn.bounds.Add((new[] { new Vector2(0f, 0f), new Vector2(4f, 0f) }, VillageBound.DryStone));
        drawn.bounds.Add((new[] { new Vector2(5.2f, 0f), new Vector2(9f, 0f) }, VillageBound.DryStone));
        var through = new[] { new Vector2(2f, -3f), new Vector2(2.1f, 3f) };
        var gate = new[] { new Vector2(4.6f, -3f), new Vector2(4.6f, 3f) };
        Assert.AreEqual(1, WaysThroughWalls.Crossings("made", new[] { through }, WaysThroughWalls.Bounds(drawn)).Count);
        Assert.AreEqual(0, WaysThroughWalls.Crossings("made", new[] { gate }, WaysThroughWalls.Bounds(drawn)).Count);
    }

    [Test]
    public void NoGatewayIsMuchWiderThanItsWay()
    {
        foreach (var (key, v) in Villages())
            foreach (var (at, _, half, kind) in v.gates)
                Assert.LessOrEqual(half * 2f, 2f * (v.ways.Max(w => w.half) + VillageDrawing.GateClear + VillageDrawing.GateSlantMost) + 0.01f, $"{key}: the {kind} gateway at ({at.x:0.0}, {at.y:0.0}) is {half * 2f:0.0} m wide");
    }

    [Test]
    public void ALowPadWallTakesOneStepAndAHighOneAFlight()
    {
        Assert.AreEqual(1, WorkedGround.StepsDown(0.4f));
        Assert.AreEqual(1, WorkedGround.StepsDown(0.2f));
        Assert.Greater(WorkedGround.StepsDown(1.8f), 7);
        Assert.LessOrEqual(1.8f / (WorkedGround.StepsDown(1.8f) + 1), WorkedGround.Rise);
    }
}
