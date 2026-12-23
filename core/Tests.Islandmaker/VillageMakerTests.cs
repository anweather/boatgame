// The small fjord village laid by rules (#1595), on the fjord test ground and on the second inlets of the fjord islands of seeds 1 to 3, ground no hand placed a village on: every door reached from the landing, no way steeper than 1 in 3 nor through a wall, no pad deeper than the hand-made village's deepest, no home far from the rest, nothing overlapping or wet, the landing by the river's mouth, and the same village on a second run; and what the hand-made village has laid by rules too (#1596): every kind of its buildings, works and clutter or the reason it is left out, the fish racks by the landing, the byre by a meadow, the gut heap downwind of the homes, a better house on a terrace, a gate into every meadow.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class VillageMakerTests
{
    static readonly Lazy<(string name, ISettlementGround ground, LaidVillage village)[]> All = new(() =>
        new (string name, Func<ISettlementGround> of)[] { ("the test ground", () => SettlementGrounds.Fjord), ("island 1", () => Inlet(1)), ("island 2", () => Inlet(2)), ("island 3", () => Inlet(3)) }
            .AsParallel().AsOrdered().Select(g =>
            {
                var ground = g.of();
                return (g.name, ground, VillageMaker.Lay(ground));
            }).ToArray());

    static ISettlementGround Inlet(int seed) => new FjordInletGround(FjordIsland.For(seed));

    static LaidVillage OnTheTestGround => All.Value[0].village;

    [Test]
    public void EveryDoorIsReachedFromTheLandingWithNoFaultLeft()
    {
        foreach (var (name, _, v) in All.Value)
        {
            var entered = v.plan.buildings.Where(VillageMaker.Entered).ToList();
            TestContext.Out?.WriteLine($"{name}: {entered.Count - v.net.unreached.Count} of {entered.Count} doors reached, {v.Homes.Count()} homes, laid again {v.remade} times, {v.landingsTried} landings tried");
            Assert.IsEmpty(v.faults, $"{name}: {string.Join("; ", v.faults)}");
            Assert.IsEmpty(v.net.unreached, name);
            Assert.GreaterOrEqual(v.Homes.Count(), VillageMaker.CottagesLeast, name);
            foreach (var b in entered) Assert.LessOrEqual(FjordVillage.DoorReach(v.plan, b.door), FjordVillage.WornFrom, $"{name}: {b.name}'s door is on a way");
            foreach (var s in v.net.stretches.Where(s => s.toEnd)) Assert.Less(Vector2.Distance(s.line[^1], v.landing.at), VillageWalk.LandingReach + 1f, $"{name}: the ways end at the landing");
        }
    }

    [Test]
    public void NoWayIsSteeperThanOneInThree()
    {
        foreach (var (name, g, v) in All.Value)
        {
            float steepest = v.net.stretches.Max(s => VillageMaker.Steepest(s, g.Height));
            TestContext.Out?.WriteLine($"{name}: the steepest way 1 in {1f / steepest:0.0}");
            Assert.LessOrEqual(steepest, FjordVillage.PathSteepest, name);
        }
    }

    [Test]
    public void NoWayGoesThroughAWallButAtAGateOrAFlight()
    {
        foreach (var (name, g, v) in All.Value)
        {
            var plan = v.Settlement();
            var worked = new WorkedGround(LaidVillage.Key, new DrawnSettlementGround(g, LaidVillage.Key, new FjordTestGround().Palette), _ => plan.Worked(), climbs: () => plan.ways);
            var through = WaysThroughWalls.Crossings(name, plan.ways.Select(w => w.line).ToList(), WaysThroughWalls.Bounds(plan).Concat(WaysThroughWalls.Retaining(worked)));
            TestContext.Out?.WriteLine($"{name}: {plan.gates.Count} gates, {worked.Works.walls.Count} retaining walls, {worked.Flights.Count} flights, {through.Count} ways through a wall");
            Assert.IsEmpty(through, string.Join("\n", through));
        }
    }

    [Test]
    public void NoPadIsDeeperThanTheHandMadeVillagesDeepest()
    {
        var hand = TestGroundVillages.Fjord;
        float cut = hand.Pads.Max(p => p.cut), fill = hand.Pads.Max(p => p.fill);
        foreach (var (name, _, v) in All.Value)
        {
            TestContext.Out?.WriteLine($"{name}: {v.plan.Pads.Count()} pads, cut {v.plan.Pads.Max(p => p.cut):0.00} m, filled {v.plan.Pads.Max(p => p.fill):0.00} m; by hand {cut:0.00} and {fill:0.00}");
            Assert.LessOrEqual(v.plan.Pads.Max(p => p.cut), cut + 0.005f, name);
            Assert.LessOrEqual(v.plan.Pads.Max(p => p.fill), fill + 0.005f, name);
        }
    }

    [Test]
    public void NoHomeStandsFarFromItsNearest()
    {
        foreach (var (name, _, v) in All.Value)
        {
            var homes = v.Homes.ToList();
            float apart = homes.Max(a => homes.Where(b => b.name != a.name).Min(b => Vector2.Distance(a.pad.centre, b.pad.centre)));
            TestContext.Out?.WriteLine($"{name}: {apart:0.0} m");
            Assert.LessOrEqual(apart, 30f, name);
        }
    }

    [Test]
    public void NothingOverlapsAndEveryBuildingStandsDry()
    {
        foreach (var (name, g, v) in All.Value)
        {
            var b = v.plan.buildings;
            for (int i = 0; i < b.Count; i++)
            {
                Assert.Greater(b[i].pad.low, g.Water, $"{name}: {b[i].name} stands on dry ground");
                for (int k = i + 1; k < b.Count; k++) Assert.IsFalse(FjordVillage.Overlap(b[i].pad, b[k].pad), $"{name}: {b[i].name} overlaps {b[k].name}");
            }
            foreach (var lane in v.plan.lanes)
                foreach (var p in lane.line) Assert.Greater(g.Height(p.x, p.y), g.Water, $"{name}: {lane.name} runs into the sea at {p}");
        }
    }

    [Test]
    public void OnTheTestGroundTheLandingIsByTheRiversMouthAsTheHandMadeSlipwayIs()
    {
        float off = Vector2.Distance(OnTheTestGround.landing.at, FjordIsland.VillageSlipHead);
        TestContext.Out?.WriteLine($"{off:0} m from the hand-made slipway's head");
        Assert.Less(off, 75f);
    }

    [Test]
    public void EveryKindOfThingTheHandMadeVillageHasIsLaidOrNamedAsLeftOut()
    {
        var hand = TestGroundVillages.Fjord;
        foreach (var (name, _, v) in All.Value)
        {
            var missing = hand.buildings.Select(b => b.use).Distinct().Except(v.plan.buildings.Select(b => b.use)).Select(u => u.ToString())
                .Concat(hand.works.Select(w => w.kind).Distinct().Except(v.plan.works.Select(w => w.kind)).Select(w => w.ToString())).ToList();
            TestContext.Out?.WriteLine($"{name}: {v.plan.Pads.Count()} pads against the hand-made {hand.Pads.Count()}, {v.plan.clutter.Count} clutter against {hand.clutter.Count}; missing: {string.Join(", ", missing)}; left out: {string.Join("; ", v.leftOut)}");
            Assert.IsTrue(missing.Count == 0 || v.leftOut.Count > 0, $"{name}: {string.Join(", ", missing)} missing and not said");
            Assert.AreEqual(4, v.plan.buildings.Count(b => b.use == FjordUse.Privy), name);
            Assert.AreEqual(4, v.plan.buildings.Count(b => b.roof == FjordRoof.Lean && b.use == FjordUse.Store), $"{name}: lean-tos");
            Assert.Greater(v.plan.clutter.Count, 40, name);
        }
        Assert.Less(hand.Pads.Count() - OnTheTestGround.plan.Pads.Count(), OnTheTestGround.plan.Pads.Count() - 19, "nearer the hand-made village's pads than the trial's 19");
    }

    [Test]
    public void EachThingStandsWhereItsRuleSays()
    {
        foreach (var (name, g, v) in All.Value)
        {
            var plan = v.plan;
            foreach (var w in plan.works.Where(w => w.kind == FjordWorkKind.FishRack)) Assert.LessOrEqual(Vector2.Distance((w.from + w.to) * 0.5f, v.landing.at), VillageMaker.RackWithin, $"{name}: {w.name}");
            var meadows = plan.plots.Where(p => p.use == FjordUse.HayBarn).ToList();
            foreach (var b in plan.buildings.Where(b => b.use == FjordUse.Byre)) Assert.Less(meadows.Min(m => Ring(m.edge, b.pad.centre)), 2.5f + VillageMaker.ByreBeside, $"{name}: the byre by a meadow");
            var homes = v.Homes.Select(b => b.pad.centre).ToList();
            var middle = homes.Aggregate((a, b) => a + b) / homes.Count;
            foreach (var w in plan.works.Where(w => w.kind == FjordWorkKind.Midden))
            {
                float upwind = Vector2.Dot((w.from + w.to) * 0.5f - middle, g.Weather);
                TestContext.Out?.WriteLine($"{name}: the gut heap {-upwind:0} m downwind of the homes' middle, {homes.Min(h => Vector2.Distance(h, w.from)):0} m from the nearest");
                Assert.Less(upwind, 0f, $"{name}: the gut heap downwind of the homes");
            }
            foreach (var m in meadows) Assert.IsTrue(plan.lanes.Any(l => l.line.Any(p => FjordVillage.Inside(m.edge, p))), $"{name}: a way into {m.name}");
        }
    }

    static float Ring(Vector2[] edge, Vector2 p) => FjordVillage.ToLine(edge.Append(edge[0]).ToArray(), p);

    [Test]
    public void OnTheTestGroundABetterHouseStandsOnATerraceOnGroundTooSteepToWalkStraightUp()
    {
        var terraced = OnTheTestGround.plan.buildings.Where(b => b.use == FjordUse.House && b.pad.Scarred && b.pad.Walled).ToList();
        foreach (var b in terraced) TestContext.Out?.WriteLine($"{b.name}: cut {b.pad.cut:0.00} m, filled {b.pad.fill:0.00} m, the ground 1 in {b.pad.size.y / (b.pad.high - b.pad.low):0.0}");
        Assert.IsTrue(terraced.Any(b => (b.pad.high - b.pad.low) / b.pad.size.y > FjordVillage.PathSteepest));
        Assert.IsEmpty(OnTheTestGround.net.unreached, "its door is reached");
    }

    [Test]
    public void TheSameVillageIsLaidOnASecondRun()
    {
        var kept = All.Value;
        var again = kept.AsParallel().AsOrdered().Select(k => VillageMaker.Lay(k.ground)).ToArray();
        for (int i = 0; i < kept.Length; i++)
        {
            Assert.AreEqual(PlanDigest.Of(kept[i].village.plan), PlanDigest.Of(again[i].plan), kept[i].name);
            Assert.AreEqual(PlanDigest.Of(kept[i].village.Settlement()), PlanDigest.Of(again[i].Settlement()), kept[i].name);
        }
        Assert.AreEqual(kept.Length, kept.Select(k => PlanDigest.Of(k.village.plan)).Distinct().Count(), "each ground its own village");
    }

    [Test]
    public void TheWeatherIsPartOfTheGroundAMakerIsHanded()
    {
        foreach (var (name, g, _) in All.Value) Assert.AreEqual(1f, g.Weather.magnitude, 1e-3f, name);
        Assert.Less(Vector2.Distance(FjordIsland.For(1).weather, SettlementGrounds.Fjord.Weather), 1e-3f, "the test ground is island 1's kept site");
    }
}
