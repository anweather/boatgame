// The fjord town's plan (C152): a town of 400 to 1,500 people beside the fjord village, which it leaves as it is; every building on its own pad on dry ground with a use, a quarter, and a household and trade where people live; no pad cut or filled over 2.5 m; every way within its kind's grade and on dry ground but the bridges and the quay; no way through a wall or fence but at a gap, gate, stile or steps, and none through a building; the wharf's store rows gable to the quay with a passage between; the terraces held by retaining walls the steps cross; the cotters' zig-zag; the mill by the fall's stream; the same every time.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class FjordTownTests
{
    static readonly FjordTownPlan plan = TestGroundVillages.Town;

    [Test]
    public void ItIsATownOfFourHundredToFifteenHundredPeopleInItsQuarters()
    {
        TestContext.Out?.WriteLine($"{plan.buildings.Count} buildings, {plan.Households} households, {plan.People} people");
        Assert.That(plan.People, Is.InRange(400, 1500));
        Assert.GreaterOrEqual(plan.buildings.Count, 100);
        foreach (FjordTownQuarter q in System.Enum.GetValues(typeof(FjordTownQuarter)))
            Assert.IsTrue(plan.buildings.Any(b => b.quarter == q), $"the {q} quarter has buildings");
        foreach (var u in new[] { FjordTownUse.Church, FjordTownUse.Inn, FjordTownUse.MerchantHouse, FjordTownUse.School, FjordTownUse.Rectory, FjordTownUse.Mill, FjordTownUse.Smithy })
            Assert.AreEqual(1, plan.buildings.Count(b => b.use == u), $"one {u}");
        Assert.AreEqual(1, plan.plots.Count(p => p.kind == FjordTownPlotKind.Square), "one market");
    }

    [Test]
    public void EveryHomeHasAHouseholdAndATradeAndEveryBuildingItsUse()
    {
        foreach (var b in plan.buildings)
        {
            Assert.IsFalse(string.IsNullOrEmpty(b.trade), $"{b.name} has its trade or work");
            if (!b.Home) continue;
            Assert.IsFalse(string.IsNullOrEmpty(b.household), $"{b.name} has its household");
            Assert.GreaterOrEqual(b.people, b.households * 3, $"{b.name}'s households are people");
            Assert.IsFalse(FjordTown.Outbuilding(b.use), $"{b.name} is a home, not an outbuilding");
        }
        Assert.Greater(plan.buildings.Where(b => b.Home).Select(b => b.trade).Distinct().Count(), 12, "a town of many trades");
        foreach (var b in plan.buildings.Where(b => b.use is FjordTownUse.Loft or FjordTownUse.Barn or FjordTownUse.Woodshed or FjordTownUse.Byre))
            Assert.IsTrue(plan.buildings.Any(h => h.Home && h.household == b.household), $"{b.name} belongs to a household");
    }

    [Test]
    public void EveryBuildingStandsOnItsPadOnDryGroundAndNoneOverlapsTheTownsOrTheVillages()
    {
        var all = plan.buildings.Select(b => (b.name, b.pad)).Concat(TestGroundVillages.Fjord.buildings.Select(b => (b.name, b.pad))).ToList();
        foreach (var b in plan.buildings)
        {
            Assert.Greater(b.pad.floor, FjordGround.Water + (b.use == FjordTownUse.Boathouse ? 0.4f : 1f), $"{b.name}'s floor stands over the water");
            Assert.Greater(b.pad.low, FjordGround.Water, $"{b.name} stands on dry ground");
            Assert.That(b.pad.floor, Is.InRange(b.pad.low - 0.01f, b.pad.high + 0.6f), $"{b.name}'s floor is chosen from its ground");
            Assert.LessOrEqual(b.pad.cut, 2.5f, $"{b.name} cuts too deep");
            Assert.LessOrEqual(b.pad.fill, 2.5f, $"{b.name} fills too high");
        }
        for (int i = 0; i < plan.buildings.Count; i++)
            for (int k = i + 1; k < all.Count; k++)
                Assert.IsFalse(FjordVillage.Overlap(all[i].pad, all[k].pad), $"{all[i].name} and {all[k].name} overlap");
    }

    [Test]
    public void EachWayIsNoSteeperThanItsKindAllowsAndKeepsOutOfTheWater()
    {
        foreach (var w in plan.ways)
        {
            if (w.kind is FjordTownWayKind.Bridge or FjordTownWayKind.Quay) continue;
            float most = w.kind switch
            {
                FjordTownWayKind.Street or FjordTownWayKind.Lane => FjordTown.StreetSteepest,
                FjordTownWayKind.Track => FjordTown.TrackSteepest,
                FjordTownWayKind.Steps => FjordTown.StepsSteepest,
                _ => FjordTown.PathSteepest,
            };
            float worst = FjordTown.Steepest(plan.ground, w, out var at);
            Assert.LessOrEqual(worst, most, $"{w.name} climbs 1 in {1f / worst:0.0} at {at}");
            for (float s = 0f; s <= w.Length; s += 1f)
            {
                var p = Along(w.line, s);
                Assert.Greater(FjordGround.Height(p.x, p.y), FjordGround.Water + 0.2f, $"{w.name} runs into the water at {p}");
            }
        }
        foreach (var b in plan.ways.Where(w => w.kind == FjordTownWayKind.Bridge))
        {
            foreach (var end in new[] { b.line[0], b.line[b.line.Length - 1] })
                Assert.Greater(FjordGround.Height(end.x, end.y), 0.8f, $"{b.name} lands on its bank at {end}");
            Assert.LessOrEqual(b.Length, 50f, $"{b.name} spans a river or a swale, no more");
        }
    }

    [Test]
    public void NoWayCrossesAWallOrFenceButAtAGapGateStileOrSteps()
    {
        var breaches = FjordTown.Breaches(plan);
        foreach (var (way, bound, at) in breaches) TestContext.Out?.WriteLine($"{way} crosses {bound} at {at}");
        Assert.IsEmpty(breaches, "every crossing of a wall or fence is at an opening of that wall or fence");
        var bounds = plan.Bounds.ToList();
        foreach (var o in plan.openings)
        {
            var on = bounds.Where(b => b.of == o.of && FjordVillage.ToLine(new[] { b.a, b.b }, o.at) < 0.05f).ToList();
            Assert.IsNotEmpty(on, $"the {o.kind} for {o.by} stands on {o.of}'s bound");
            bool retaining = on.All(b => b.kind == FjordTownBoundKind.RetainingWall);
            Assert.AreEqual(retaining, o.kind == FjordTownOpeningKind.Steps, $"steps, and only steps, take {o.by} through a retaining wall at {o.at}");
            Assert.IsTrue(plan.ways.Any(w => w.name == o.by && FjordVillage.ToLine(w.line, o.at) < 0.05f), $"the {o.kind} at {o.at} is where {o.by} passes");
        }
        Assert.Greater(plan.openings.Count(o => o.kind == FjordTownOpeningKind.Gate), 20);
        Assert.GreaterOrEqual(plan.openings.Count(o => o.kind == FjordTownOpeningKind.Stile), 3);
        Assert.AreEqual(FjordTown.Terraces, plan.openings.Count(o => o.kind == FjordTownOpeningKind.Steps));
    }

    [Test]
    public void EveryDoorReachesAWayOrItsYardAndNoWayRunsThroughABuilding()
    {
        foreach (var b in plan.buildings)
        {
            float reach = FjordTown.Reach(plan, b.door, plan.ways.Count);
            if (b.use == FjordTownUse.Boathouse)
            {
                Assert.IsTrue(ToWater(b.door, (b.door - b.pad.centre).normalized, 12f), $"{b.name}'s doors open to the water");
                continue;
            }
            bool yard = plan.plots.Any(p => p.kind != FjordTownPlotKind.Terrace && p.Holds(b.door));
            if (FjordTown.Outbuilding(b.use)) Assert.IsTrue(yard || reach <= 12f, $"{b.name}'s door is {reach:0.0} m from a way and in no yard");
            else Assert.LessOrEqual(reach, FjordTown.DoorReach, $"{b.name}'s door is {reach:0.0} m from a way");
        }
        foreach (var w in plan.ways)
            foreach (var b in plan.buildings.Select(b => (b.name, b.pad)).Concat(TestGroundVillages.Fjord.buildings.Select(b => (b.name, b.pad))))
                for (float s = 0.8f; s <= w.Length - 0.8f; s += 0.25f)
                    Assert.IsFalse(b.pad.Holds(Along(w.line, s), -0.05f), $"{w.name} runs through {b.name}");
    }

    static Vector2 NearestOf(FjordPad pad, Vector2[] line)
    {
        var best = pad.centre;
        for (float a = -0.5f; a <= 0.501f; a += 0.05f)
            for (float c = -0.5f; c <= 0.501f; c += 0.05f)
            {
                var p = pad.centre + pad.Along * (a * pad.size.x) + pad.Across * (c * pad.size.y);
                if (FjordVillage.ToLine(line, p) < FjordVillage.ToLine(line, best)) best = p;
            }
        return best;
    }

    static float Between(Vector2[] a, Vector2[] b)
    {
        float best = float.MaxValue;
        for (int i = 1; i < a.Length; i++)
        {
            foreach (var _ in Enumerable.Range(1, b.Length - 1).SelectMany(k => FjordTown.Crossings(a, b[k - 1], b[k]))) return 0f;
            best = Mathf.Min(best, Mathf.Min(FjordVillage.ToLine(b, a[i - 1]), FjordVillage.ToLine(b, a[i])));
        }
        foreach (var p in b) best = Mathf.Min(best, FjordVillage.ToLine(a, p));
        return best;
    }

    [Test]
    public void AWalkerFromTheQuayReachesEveryWayOfTheTownOnFoot()
    {
        var walked = plan.ways.Select(w => (w.name, w.line, half: w.width * 0.5f)).Concat(plan.village.lanes.Select(l => (name: "the village's " + l.name, l.line, half: l.width * 0.5f))).ToList();
        var square = plan.plots.Single(p => p.kind == FjordTownPlotKind.Square).edge;
        var reached = new HashSet<int> { walked.FindIndex(w => w.name == "the wharf") };
        for (bool more = true; more;)
        {
            more = false;
            for (int i = 0; i < walked.Count; i++)
            {
                if (reached.Contains(i)) continue;
                if (!reached.Any(k => Between(walked[k].line, walked[i].line) <= walked[k].half + walked[i].half + 0.5f || (walked[k].line.Any(p => FjordVillage.Inside(square, p)) && walked[i].line.Any(p => FjordVillage.Inside(square, p))))) continue;
                reached.Add(i);
                more = true;
            }
        }
        var left = plan.ways.Where((w, i) => !reached.Contains(i)).Select(w => w.name).ToList();
        Assert.That(left, Is.SubsetOf(new[] { "the mill path", "the miller's house's path" }), "the mill stands across the water and is come to by boat; every other way is walked to");
    }

    [Test]
    public void NothingStandsInAStreetAcrossItsWholeWidth()
    {
        var found = new List<string>();
        foreach (var w in plan.ways)
            for (float s = w.width * 0.5f + 0.8f; s <= w.Length - w.width * 0.5f - 0.8f; s += 0.25f)
            {
                var p = Along(w.line, s);
                var across = Vector2.Perpendicular((Along(w.line, s + 0.1f) - Along(w.line, s - 0.1f)).normalized) * (w.width * 0.5f);
                foreach (float side in new[] { -1f, -0.5f, 0.5f, 1f })
                    foreach (var b in plan.buildings)
                        if (Vector2.Distance(w.line[w.line.Length - 1], b.door) > 0.05f && Vector2.Distance(w.line[0], b.door) > 0.05f && b.pad.Holds(p + across * side, -0.05f)) found.Add($"{b.name} stands in {w.name}, a way {w.width:0.0} m wide, {FjordVillage.ToLine(w.line, NearestOf(b.pad, w.line)):0.00} m off its middle");
            }
        Assert.IsEmpty(found.Distinct(), string.Join("; ", found.Distinct()));
        foreach (var k in plan.works.Where(k => k.kind is FjordTownWorkKind.Well or FjordTownWorkKind.FishRack or FjordTownWorkKind.NetRack or FjordTownWorkKind.HayRack))
            foreach (var w in plan.ways)
                Assert.Greater(Between(w.line, new[] { k.from, k.to }), w.width * 0.5f, $"{k.name} stands in {w.name}");
    }

    [Test]
    public void TheTownLiesOnTheGroundTheFjordIslandKeepsAndOnTheGroundItIsDrawnOn()
    {
        var drawn = TestGrounds.Of(FjordTown.Key);
        foreach (var p in plan.buildings.SelectMany(b => b.pad.Corners).Concat(plan.ways.SelectMany(w => w.line)).Concat(plan.plots.SelectMany(q => q.edge)))
        {
            Assert.IsTrue(p.x > FjordIsland.KeptWest && p.x < FjordIsland.KeptEast && p.y > FjordIsland.KeptSouth && p.y < FjordIsland.KeptNorth, $"{p} is off the ground the island keeps");
            Assert.IsTrue(p.x < drawn.Size && p.y < drawn.Size, $"{p} is off the drawn ground");
            Assert.AreEqual(drawn.Folded(p.y), p.y, 1e-3f, "drawn as itself, not folded back");
        }
    }

    [Test]
    public void NoTreeStandsInAWayOrAgainstAWall()
    {
        var v = TestGroundVillages.Plan(FjordTown.Key);
        var before = new FjordTestGround().Scatter().trees;
        var after = TestGrounds.Of(FjordTown.Key).Scatter().trees;
        TestContext.Out?.WriteLine($"{before.Count} trees on the ground, {after.Count} left standing");
        Assert.Less(after.Count, before.Count);
        Assert.Greater(after.Count, before.Count / 2);
        foreach (var t in after) Assert.IsTrue(ClearedGround.Stands(t, v), $"a tree stands in the town's way at {t.foot}");
    }

    [Test]
    public void TheWharfsStoreRowsStandGableToTheQuayWithAPassageBetween()
    {
        var stores = plan.buildings.Where(b => b.use == FjordTownUse.WharfStore).ToList();
        Assert.AreEqual(12, stores.Count, "six rows of two stores");
        foreach (var s in stores)
        {
            float edge = FjordTown.RiverWest(plan.ground, s.pad.centre.y);
            Assert.Less(Mathf.Abs(s.pad.Along.y), 0.1f, $"{s.name}'s ridge runs from the quay inland, its gable to the water");
            Assert.That(edge - (s.pad.centre.x + s.pad.size.x * 0.5f), Is.InRange(1.5f, 5f), $"{s.name} fronts the quay");
            Assert.GreaterOrEqual(s.floors, 2);
        }
        foreach (var p in plan.ways.Where(w => w.kind == FjordTownWayKind.Passage))
        {
            float z = p.line[0].y;
            Assert.AreEqual(2, stores.Count(s => Mathf.Abs(s.pad.centre.y - z) < FjordTown.GardWide), $"{p.name} runs between two stores");
        }
        var quay = plan.ways.Single(w => w.kind == FjordTownWayKind.Quay);
        Assert.Greater(quay.Length, 90f);
        Assert.AreEqual(6, plan.works.Count(w => w.kind == FjordTownWorkKind.Crane), "a crane at each row");
    }

    static float HiddenTo(Vector2 eye, float up, Vector2 at)
    {
        float far = Vector2.Distance(eye, at), steepest = float.MinValue;
        for (float s = 10f; s < far - 14f; s += 0.5f)
        {
            var p = Vector2.Lerp(eye, at, s / far);
            float top = FjordGround.Height(p.x, p.y);
            foreach (var b in plan.buildings)
            {
                if (b.use == FjordTownUse.Church || !b.pad.Holds(p, 0.4f)) continue;
                top = Mathf.Max(top, b.pad.floor + b.Ridge);
            }
            steepest = Mathf.Max(steepest, (top - up) / s);
        }
        return up + steepest * far;
    }

    [Test]
    public void TheChurchsSpireStandsClearOverTheRoofsFromABoatOnTheFjord()
    {
        const float eye = 2.5f, quayEnd = 547f;
        var church = plan.buildings.Single(b => b.use == FjordTownUse.Church);
        var tower = church.door + (church.pad.centre - church.door).normalized * FjordTownKit.ChurchTowerWide * 0.5f;
        float bells = church.pad.floor + FjordTownKit.ChurchBelfryTop, tip = bells + FjordTownKit.ChurchSpire;
        foreach (var (outBy, from, to) in new[] { (300f, 330f, 440f), (1000f, 450f, 600f) })
            for (float x = from; x <= to; x += 10f)
            {
                var boat = new Vector2(x, quayEnd - outBy);
                Assert.Less(FjordGround.Shape(boat.x, boat.y, out _), -3f, $"{boat} is on the fjord");
                float hidden = HiddenTo(boat, eye, tower);
                TestContext.Out?.WriteLine($"{outBy:0} m out at x {x:0}: hidden to {hidden:0.0} m, the belfry's top {bells:0.0}, the spire's {tip:0.0}");
                Assert.Greater(tip - hidden, FjordTownKit.ChurchSpire, $"the whole spire shows from {boat}");
            }
    }

    [Test]
    public void TheTerracesStepUpTheScreeHeldByRetainingWallsThatTheStepsCross()
    {
        var terraces = plan.plots.Where(p => p.kind == FjordTownPlotKind.Terrace).OrderBy(p => p.floor).ToList();
        Assert.AreEqual(FjordTown.Terraces, terraces.Count);
        for (int i = 1; i < terraces.Count; i++) Assert.AreEqual(FjordTown.TerraceRise, terraces[i].floor - terraces[i - 1].floor, 1e-3f);
        foreach (var t in terraces)
        {
            float worst = t.edge.Max(c => Mathf.Abs(FjordGround.Height(c.x, c.y) - t.floor));
            Assert.LessOrEqual(worst, 1.6f, $"{t.name}'s corners lie near its floor: it is cut and filled no more than its wall holds");
        }
        var walls = plan.walls.Where(w => w.name.StartsWith("terrace")).ToList();
        Assert.AreEqual(FjordTown.Terraces, walls.Count);
        foreach (var w in walls) Assert.That(w.high, Is.InRange(0.5f, 2.5f), $"{w.name} is a real retaining wall");
        var steps = plan.ways.Single(w => w.name == "the terrace steps");
        foreach (var w in walls)
            Assert.IsTrue(Enumerable.Range(1, w.line.Length - 1).Any(i => FjordTown.Crossings(steps.line, w.line[i - 1], w.line[i]).Any()), $"the steps climb through {w.name}");
        var first = steps.line[0];
        var last = steps.line[steps.line.Length - 1];
        Assert.Greater(FjordGround.Height(last.x, last.y) - FjordGround.Height(first.x, first.y), 10f, "the steps climb the scree");
    }

    [Test]
    public void TheCottersZigZagTurnsBackOnItselfUpTheScree()
    {
        var zig = plan.ways.Single(w => w.name == "the cotters' zig-zag");
        int hairpins = 0;
        for (int i = 1; i < zig.line.Length - 1; i++)
        {
            float a = zig.line[i].y - zig.line[i - 1].y, b = zig.line[i + 1].y - zig.line[i].y;
            if (a * b < 0f) hairpins++;
        }
        var first = zig.line[0];
        var last = zig.line[zig.line.Length - 1];
        Assert.GreaterOrEqual(hairpins, 3);
        Assert.Greater(FjordGround.Height(last.x, last.y) - FjordGround.Height(first.x, first.y), 10f);
        Assert.AreEqual(2, plan.buildings.Count(b => b.quarter == FjordTownQuarter.Scree && b.Home), "two cotters up the scree");
    }

    [Test]
    public void TheMillStandsByTheFallsStreamOnTheFanWithALandingInTheWater()
    {
        var mill = plan.buildings.Single(b => b.use == FjordTownUse.Mill);
        Assert.Less(FjordVillage.ToLine(FjordGround.FanStream, mill.pad.centre), 8f, "the mill by its stream");
        Assert.AreEqual(FjordForm.Fan, FjordGround.Form(mill.pad.centre.x, mill.pad.centre.y), "on the fan");
        var landing = plan.works.Single(w => w.kind == FjordTownWorkKind.Landing);
        Assert.Less(FjordGround.Height(landing.to.x, landing.to.y), FjordGround.Water - 0.5f, "the landing reaches water a boat floats in");
        Assert.IsTrue(plan.works.Any(w => w.kind == FjordTownWorkKind.MillRace));
    }

    [Test]
    public void TheVillageIsLeftAsItIsAndTheBridgeJoinsItsShoreLane()
    {
        var village = FjordVillage.Make(SettlementGrounds.Fjord);
        Assert.AreEqual(TestGroundVillages.Fjord.buildings.Count, village.buildings.Count);
        Assert.AreEqual(39, village.buildings.Count, "the village's 39 buildings");
        var lane = village.lanes.Single(l => l.name == "the shore lane");
        Assert.IsTrue(plan.ways.Any(w => w.line.Any(p => Vector2.Distance(p, lane.line[0]) < 0.5f)), "a town way meets the village's shore lane at its end");
        Assert.IsTrue(plan.ways.Any(w => w.name == "the river bridge"));
    }

    [Test]
    public void TheTownIsDrawnWithTheVillageOnTheFjordGroundItsPadsLevelled()
    {
        var drawn = TestGroundVillages.Plan(FjordTown.Key);
        int villageHouses = TestGroundVillages.Plan(FjordVillage.Key).buildings.Count;
        Assert.AreEqual(villageHouses + plan.buildings.Count, drawn.buildings.Count, "the village's houses and the town's");
        var g = (WorkedGround)TestGrounds.Of(FjordTown.Key);
        int level = 0;
        foreach (var b in plan.buildings)
            if (Mathf.Abs(g.Height(b.pad.centre.x, b.pad.centre.y) - b.pad.floor) < 0.6f) level++;
        TestContext.Out?.WriteLine($"{level} of {plan.buildings.Count} pads levelled to within 0.6 m of their floor on the worked ground");
        Assert.Greater(level, plan.buildings.Count * 9 / 10);
    }

    [Test]
    public void ThePlanIsTheSameEveryTime()
    {
        var a = FjordTown.Make(TestGroundVillages.Fjord);
        var b = FjordTown.Make(TestGroundVillages.Fjord);
        Assert.AreEqual(a.buildings.Count, b.buildings.Count);
        for (int i = 0; i < a.buildings.Count; i++)
        {
            Assert.AreEqual(a.buildings[i].name, b.buildings[i].name);
            Assert.AreEqual(a.buildings[i].pad.centre, b.buildings[i].pad.centre);
            Assert.AreEqual(a.buildings[i].pad.floor, b.buildings[i].pad.floor);
            Assert.AreEqual(a.buildings[i].people, b.buildings[i].people);
        }
        Assert.AreEqual(a.openings.Select(o => o.at), b.openings.Select(o => o.at));
    }

    static Vector2 Along(Vector2[] line, float s)
    {
        for (int i = 1; i < line.Length; i++)
        {
            float l = Vector2.Distance(line[i - 1], line[i]);
            if (s <= l || i == line.Length - 1) return Vector2.Lerp(line[i - 1], line[i], l > 0f ? Mathf.Clamp01(s / l) : 0f);
            s -= l;
        }
        return line[line.Length - 1];
    }

    static bool ToWater(Vector2 from, Vector2 toward, float reach)
    {
        for (float d = 0f; d <= reach; d += 0.5f)
        {
            var p = from + toward * d;
            var cover = FjordGround.Cover(p.x, p.y);
            if (FjordGround.Height(p.x, p.y) < FjordGround.Water + 0.4f || cover == FjordCover.Sand || cover == FjordCover.Mud) return true;
        }
        return false;
    }
}
