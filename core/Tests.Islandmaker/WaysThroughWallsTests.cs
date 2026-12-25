// Every settlement's ways meet its walls only at a way through (C149, the user's rule of 2026-12-10), held once on the one plan type (C163): every maker's settlement plan (the six test-ground villages' and the quarter's, whose plan holds its road, lanes and fences) has its ways walked a quarter metre at a time and crossing no wall, fence or hedge but at a gap or gate, and climbing a retaining wall only by a flight of steps laid up it; the quarter's hill ways climb its pads' walls by flights; no gateway much wider than its way, even where the way crosses at a slant; a low pad wall stepped by one step, a high one by a flight, two up one wall never overlapping; and the checker itself finds a way laid straight through a wall.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class WaysThroughWallsTests
{
    [OneTimeSetUp]
    public void EveryPlaceHasItsGround()
    {
        IslandHomesHanded.Fill();
        HomeIslandGround.Fill();
        NearIsleGround.Fill();
    }

    static IEnumerable<SettlementPlan> Settlements() => TestGroundVillages.Keys.Select(TestGroundVillages.Plan);

    static List<WallCrossing> Of(SettlementPlan v)
    {
        var retaining = TestGrounds.Of(v.key) is WorkedGround g ? WaysThroughWalls.Retaining(g) : Enumerable.Empty<(Vector2 a, Vector2 b, string what)>();
        var ways = v.ways.Select(w => w.line).ToList();
        return WaysThroughWalls.Crossings(v.key, ways, WaysThroughWalls.Bounds(v).Concat(retaining));
    }

    [Test]
    public void NoSettlementsWayGoesThroughAWall()
    {
        var all = new List<WallCrossing>();
        var keys = new List<string>();
        foreach (var v in Settlements())
        {
            var found = Of(v);
            keys.Add(v.key);
            TestContext.Out?.WriteLine($"{v.key}: {v.ways.Count} ways, {v.bounds.Count} bounds, {found.Count} through a wall");
            foreach (var c in found) TestContext.Out?.WriteLine($"  {c}");
            all.AddRange(found);
        }
        Assert.That(keys, Is.EquivalentTo(PlaceList.All.Where(p => p.ready()).Select(p => p.key)), "every place's plan");
        Assert.GreaterOrEqual(keys.Count, 11, "the places in the list");
        Assert.IsEmpty(all, string.Join("\n", all));
    }

    [Test]
    public void TheQuartersSettlementPlanHoldsItsRoadLanesAndFences()
    {
        var plan = TestGroundVillages.Quarter;
        var v = TestGroundVillages.Plan(FishingQuarter.Key);
        var ways = new List<Vector2[]> { plan.road.ToArray() };
        ways.AddRange(plan.lanes);
        ways.AddRange(plan.hill.Select(s => s.line));
        CollectionAssert.AreEqual(ways, v.ways.Select(w => w.line));
        CollectionAssert.AreEqual(plan.fences, v.bounds.Select(b => b.line));
        Assert.AreEqual(plan.houses.Count, v.buildings.Count);
    }

    [Test]
    public void TheQuartersWaysClimbThePadsWallsByFlights()
    {
        var g = (WorkedGround)TestGrounds.Of(FishingQuarter.Key);
        var steps = WorkedGround.FlightStones(g.Works, g.Height, g.Flights);
        TestContext.Out?.WriteLine($"{g.Flights.Count} flights, {steps.Count} steps");
        Assert.Greater(g.Flights.Count, 10, "the ways climb the pads' walls by steps");
        Assert.Greater(steps.Count, g.Flights.Count, "each flight has its steps");
        for (int i = 1; i < g.Flights.Count; i++)
            if (g.Flights[i].wall == g.Flights[i - 1].wall) Assert.Greater(g.Flights[i].from, g.Flights[i - 1].to, "two flights up one wall never overlap");
    }

    [Test]
    public void AWayLaidThroughAWallIsFoundAndOneThroughAGapIsNot()
    {
        var drawn = new SettlementPlan("made");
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
        foreach (var v in Settlements())
            foreach (var (at, _, half, kind) in v.gates)
                Assert.LessOrEqual(half * 2f, 2f * (v.ways.Max(w => w.half) + SettlementPlan.GateClear + SettlementPlan.GateSlantMost) + 0.01f, $"{v.key}: the {kind} gateway at ({at.x:0.0}, {at.y:0.0}) is {half * 2f:0.0} m wide");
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
