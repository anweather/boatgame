// The starting village's new plan holds its rules (C149): the game's pieces where play lays them today, sums for sums (the walk-in hut and its bed places, the seats, posts and bench, the dock and its bell, the flax rack, the loom, the canoe yard, the landing) and on the ground as it was; every hut with a household and a trade; on the ground it stands on (a pad where the slope asks, stilts on the low slope, posts and steps that reach the ground); every footprint cleared; ways from every door to the fire and from the fire to the landing, the bay, the water and the canoe yard, clear of every hut and piece; canoes drawn up above the water and off the places the washed-up wake; only the island people's own things, each where it fits; no faults on the seed the game starts on, and a seed it was not laid for shows its faults; the same plan every time.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HomeVillageTests
{
    const int Seed = 1;
    static HomeVillagePlan laid;

    static IslandPlan Island => IslandPlan.Home(Seed);

    static HomeVillagePlan Plan => laid ??= HomeVillage.Lay(Site(Seed));

    public static HomeVillageSite Site(int seed)
    {
        var p = IslandPlan.Home(seed);
        var site = HomeVillageSite.Of(seed, p.village, p.villageWay, p.villageLevel, p.villageRound, p.dockFrom, p.dockLength, (x, z) => p.Height(new Vector2(x, z)));
        site.windBlows = new WindBelts(seed).Wind(p.village);
        if (p.path != null) site.keptWays.Add(p.path.points.Select(q => new Vector2(q.x, q.z)).ToArray());
        for (int k = 0; k < 360; k++)
        {
            float a = k * 2f * Mathf.PI / 360f;
            if (Strewn.Edge(p, new Vector2(Mathf.Sin(a), Mathf.Cos(a)), IslandPlan.WashedUpAbove, out var at) && (at - p.village).magnitude < 150f) site.washUp.Add(at);
        }
        return site;
    }

    static Vector3 Middle3 => new(Island.village.x, Island.villageLevel, Island.village.y);

    static float Facing => Mathf.Atan2(Island.villageWay.x, Island.villageWay.y) * Mathf.Rad2Deg;

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    [Test]
    public void TheOldHutsAreHutPlansOwnSums()
    {
        var site = Plan.site;
        for (int i = 0; i < HutPlan.Huts; i++)
        {
            var game = HutPlan.Of(Seed, Middle3, Facing, i);
            var mine = site.OldHut(i);
            Assert.AreEqual(0f, (Flat(game.middle) - mine.middle).magnitude, 1e-4f, $"hut {i}");
            Assert.AreEqual(game.r, mine.r, 1e-5f);
            Assert.AreEqual(game.wall, mine.wall, 1e-5f);
            Assert.AreEqual(game.eaves, mine.eaves, 1e-5f);
            Assert.AreEqual(game.peak, mine.Peak, 1e-5f);
            Assert.AreEqual(0f, Mathf.DeltaAngle(game.doorTo, mine.doorTo), 1e-3f);
        }
    }

    [Test]
    public void TheGamesPiecesStayWherePlayLaysThem()
    {
        var plan = Plan;
        var toSea = Island.villageWay;
        var side = new Vector2(toSea.y, -toSea.x);
        var mid = Island.village;
        void Near(HomePieceKind kind, Vector2 want, string what)
        {
            var p = plan.Piece(kind);
            Assert.AreEqual(0f, (p.at - want).magnitude, 1e-3f, what);
        }
        Near(HomePieceKind.Fire, mid, "the fire");
        var seats = plan.pieces.Where(p => p.kind == HomePieceKind.Seat).ToList();
        Assert.AreEqual(VillageLayout.Logs, seats.Count);
        for (int i = 0; i < VillageLayout.Logs; i++)
        {
            float a = VillageLayout.LogAngle(Facing, i);
            var want = mid + new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad)) * VillageLayout.LogOut;
            Assert.AreEqual(0f, (seats[i].at - want).magnitude, 1e-3f, $"seat {i}");
            Assert.AreEqual(0f, Vector2.Dot(seats[i].Along, (mid - want).normalized), 1e-3f, $"seat {i} lies across the way to the fire");
        }
        for (int k = 0; k < 4; k++)
            for (float r = 6f; r > 1.5f; r -= 0.1f)
            {
                var on = mid + HomeVillageSite.Compass(Facing + k * 90f) * r;
                Assert.Greater(seats.Min(s => s.Outside(on)), 0.6f, $"the way to the fire {k}, {r:0.0} m out");
            }
        Near(HomePieceKind.GamePost, Flat(VillageLayout.PostAt(Middle3, Facing, false)), "the game post");
        Near(HomePieceKind.RaceStake, Flat(VillageLayout.PostAt(Middle3, Facing, true)), "the race stake");
        Near(HomePieceKind.Bench, mid + side * VillageLayout.BenchOut, "the bench");
        Near(HomePieceKind.Shelter, mid - toSea * 6.5f, "the shelter");
        Near(HomePieceKind.Loom, mid - toSea * 6.5f, "the loom, under the shelter");
        Near(HomePieceKind.DockHead, Island.DockHead, "the dock's head");
        Near(HomePieceKind.Bell, Island.dockFrom + side * VillageLayout.BellAcross + toSea * (Island.dockLength + VillageLayout.BellIn), "the bell");
        Near(HomePieceKind.FlaxRack, Island.dockFrom - toSea * 3.5f - side * (VillageLayout.DockWide * 0.5f + 2.6f), "the flax rack");
        Near(HomePieceKind.NewMast, Island.dockFrom - toSea * 1.5f + side * (VillageLayout.DockWide * 0.5f + 1.3f), "the new mast");
        Assert.IsTrue(CanoeBuild.Yard(Island, out var yard, out var water, out _));
        Near(HomePieceKind.CanoeYard, Flat(yard), "the canoe yard");
        Near(HomePieceKind.CanoeLaunch, Flat(water), "the canoe's launch");
        Assert.AreEqual(Island.dockFrom.x, plan.site.dockFrom.x, 1e-5f);
        Assert.AreEqual(Island.dockLength, plan.site.dockLength, 1e-5f);
    }

    [Test]
    public void TheGroundUnderEveryPieceIsAsItWas()
    {
        var plan = Plan;
        foreach (var p in plan.pieces)
            for (float x = -1f; x <= 1f; x += 0.5f)
                for (float y = -1f; y <= 1f; y += 0.5f)
                {
                    var at = p.at + p.Across * (x * p.half.x) + p.Along * (y * p.half.y);
                    Assert.AreEqual(plan.site.Ground(at), plan.Ground(at), 1e-4f, p.name);
                }
    }

    [Test]
    public void TheWalkInHutKeepsItsPlaceItsSizeAndItsBedPlaces()
    {
        var plan = Plan;
        var kept = plan.huts.Single(h => h.kept);
        var game = HutPlan.Of(Seed, Middle3, Facing, 2);
        Assert.AreEqual(0f, (kept.at - Flat(game.middle)).magnitude, 1e-4f);
        Assert.AreEqual(game.r, kept.Radius, 1e-5f);
        Assert.AreEqual(Island.villageLevel + HutPlan.FloorUp, kept.floor, 1e-5f);
        Assert.AreEqual(HomeRaise.Footing, kept.raise);
        var mats = plan.Inside(kept.index).Where(t => t.kind == ThingKind.SleepingMat).ToList();
        for (int m = 0; m < VillageLayout.BedsAHut; m++)
        {
            float a = VillageLayout.BedAngle(Seed, game.doorTo, 2, m);
            var bed = Flat(VillageLayout.BedMiddle(game, a));
            Assert.IsTrue(mats.Any(t => (t.at - bed).magnitude < 1e-3f), $"bed place {m}");
        }
    }

    [Test]
    public void EveryLongHouseHasABedForEveryMatItsHouseholdSleepsOnInsideItsWalls()
    {
        foreach (var h in Plan.huts.Where(h => h.form == HomeForm.Long))
        {
            var beds = Plan.Beds(h.index);
            Assert.AreEqual(h.household.Mats, beds.Count, h.name);
            foreach (var (at, y, facing) in beds)
            {
                Assert.Less(h.Outside(at), -0.3f, h.name + ": a bed inside its walls");
                Assert.AreEqual(h.floor, y, 0.05f, h.name + ": a bed on its floor");
                Assert.LessOrEqual(Mathf.Abs(Mathf.DeltaAngle(facing, h.doorTo)), 90.01f, h.name + ": feet toward the door's side");
                Assert.Less(h.Outside(at - HomeVillageSite.Compass(facing) * (1f - HomeVillagePlan.BedHips)), -0.05f, h.name + ": a sleeper's head inside its walls");
            }
            for (int i = 0; i < beds.Count; i++)
                for (int j = i + 1; j < beds.Count; j++)
                    Assert.Greater((beds[i].at - beds[j].at).magnitude, 0.8f, h.name + ": beds apart");
        }
    }

    [Test]
    public void EveryHutHasAHouseholdAndTheVillageItsTrades()
    {
        var homes = Plan.huts.Where(h => h.form != HomeForm.Shed).ToList();
        Assert.IsTrue(homes.All(h => h.household != null && h.household.People > 0 && !string.IsNullOrEmpty(h.household.who)));
        Assert.AreEqual(Settlement.HomeVillagePeople, homes.Sum(h => h.household.People), "the economy's home village holds the plan's people");
        var trades = homes.Select(h => h.household.trade).ToList();
        foreach (var t in new[] { HomeTrade.Fisher, HomeTrade.Weaver, HomeTrade.Boatwright, HomeTrade.NetMender })
            Assert.Contains(t, trades);
        Assert.GreaterOrEqual(homes.Count(h => h.household.HasChildren), 3, "families with children");
        Assert.IsTrue(homes.Any(h => h.raise == HomeRaise.Stilts) && homes.Any(h => h.raise == HomeRaise.Platform) && homes.Any(h => h.raise == HomeRaise.Footing));
        Assert.IsTrue(homes.All(h => h.walls is HomeWalls.Reed or HomeWalls.Woven));
    }

    [Test]
    public void NoHutStandsOnAnotherOnAPieceOnThePathOrInTheSea()
    {
        var plan = Plan;
        for (int i = 0; i < plan.huts.Count; i++)
        {
            var h = plan.huts[i];
            foreach (var p in h.Footprint())
            {
                for (int j = 0; j < plan.huts.Count; j++)
                    if (j != i) Assert.Greater(plan.huts[j].Outside(p), 1f, $"{h.name} on {plan.huts[j].name}");
                foreach (var piece in plan.pieces)
                    if (!(h.kept && piece.kind == HomePieceKind.WalkInHut) && piece.keep > 0f) Assert.Greater(piece.Outside(p), piece.keep, $"{h.name} on {piece.name}");
                foreach (var path in plan.site.keptWays)
                    for (int k = 1; k < path.Length; k++) Assert.Greater(HomeWay.Segment(p, path[k - 1], path[k]), 1.5f, $"{h.name} on the hill path");
                Assert.Greater(plan.Ground(p), 1f, $"{h.name} in the wet");
            }
        }
    }

    [Test]
    public void EachHutStandsOnTheGroundItsSlopeAsksFor()
    {
        var plan = Plan;
        foreach (var h in plan.huts)
        {
            switch (h.raise)
            {
                case HomeRaise.Platform:
                    var pad = plan.pads[h.pad].pad;
                    foreach (var p in h.Footprint()) Assert.AreEqual(pad.floor, plan.Ground(p), 0.02f, h.name);
                    Assert.AreEqual(pad.floor + HomeVillage.PlatformUp, h.floor, 1e-5f);
                    Assert.Greater(plan.pads[h.pad].cut + plan.pads[h.pad].fill, HomeVillage.PadFrom, "a pad where none was needed");
                    break;
                case HomeRaise.Stilts:
                    Assert.AreEqual(h.posts.Count, h.postsHigh.Count);
                    for (int k = 0; k < h.posts.Count; k++)
                    {
                        Assert.AreEqual(h.floor - plan.Ground(h.posts[k]), h.postsHigh[k], 1e-4f, h.name);
                        Assert.GreaterOrEqual(h.postsHigh[k], HomeVillage.StiltClear - 0.01f, h.name);
                    }
                    Assert.LessOrEqual(h.floor - h.stepFootHigh, (h.stepFoot - h.Door).magnitude * HomeVillage.StepRise + 0.05f, $"{h.name}'s steps");
                    Assert.Less(h.floor - h.stepFootHigh, 2.5f);
                    break;
                default:
                    if (!h.kept && h.form != HomeForm.Shed) Assert.LessOrEqual(h.groundHigh - h.groundLow, h.onTheRound ? 0.05f : HomeVillage.PadFrom, $"{h.name} wants a pad");
                    break;
            }
        }
        Assert.IsTrue(plan.pads.All(p => p.cut > 0f && p.fill > 0f), "a pad on a slope is cut above and filled below");
    }

    [Test]
    public void EveryFootprintPadAndTheFiresGroundIsCleared()
    {
        var plan = Plan;
        foreach (var h in plan.huts)
            foreach (var p in h.Footprint())
            {
                Assert.AreEqual(1f, plan.Bare(p), 1e-5f, h.name);
                Assert.Greater(plan.Bare(p + (p - h.at).normalized * 0.5f), 0.3f, $"{h.name}'s margin");
            }
        foreach (var pad in plan.pads)
            for (float x = -0.45f; x <= 0.45f; x += 0.15f)
                Assert.AreEqual(1f, plan.Bare(pad.pad.World(new Vector2(x * pad.pad.wide, 0f))), 1e-5f, pad.name);
        for (float r = 0f; r <= HomeVillage.FireClear; r += 1f)
            for (int a = 0; a < 12; a++) Assert.AreEqual(1f, plan.Bare(plan.site.middle + HomeVillageSite.Compass(a * 30f) * r), 1e-5f);
        Assert.Less(plan.Bare(plan.site.middle - plan.site.Side * 30f - plan.site.toSea * 20f), 0.5f, "the grass comes back beyond the village");
    }

    [Test]
    public void WaysRunFromEveryDoorToTheFireAndFromTheFireToTheLandingTheBayTheWaterAndTheYard()
    {
        var plan = Plan;
        var fire = plan.site.middle;
        foreach (var w in plan.ways.Where(w => w.kind is HomeWayKind.Door or HomeWayKind.Landing or HomeWayKind.Bay or HomeWayKind.Yard))
        {
            if (w.joins < 0) Assert.AreEqual(HomeVillage.FireRing, (w.line[0] - fire).magnitude, 0.05f, w.name);
            else Assert.Less(plan.ways[w.joins].Distance(w.line[0]), 0.05f, w.name);
        }
        foreach (var h in plan.huts.Where(h => h.form != HomeForm.Shed))
            Assert.IsTrue(plan.ways.Any(w => w.kind == HomeWayKind.Door && w.hut == h.index && (w.line[^1] - h.DoorOut).magnitude < 0.05f), h.name);
        Assert.Less((plan.ways.Single(w => w.kind == HomeWayKind.Landing).line[^1] - plan.Piece(HomePieceKind.Landing).at).magnitude, 0.05f);
        Assert.IsTrue(plan.ways.Any(w => w.kind == HomeWayKind.Yard));
        Assert.IsTrue(plan.ways.Any(w => w.kind == HomeWayKind.Shore && plan.Ground(w.line[^1]) <= HomeVillage.WaterEdge + 0.05f), "a way to the water");
        foreach (var w in plan.ways)
        {
            Assert.LessOrEqual(w.Length, ((w.line[^1] - w.line[0]).magnitude + 1f) * 1.6f, $"{w.name} wanders too far");
            for (int i = 1; i < w.line.Length - 1; i++)
                Assert.Greater(HomeVillage.Blocked(plan, w.line[i], w.hut), w.wide * 0.5f - 0.05f, $"{w.name} at point {i}");
        }
    }

    static List<Vector2> WashedUpAt()
    {
        var home = Island;
        var at = new List<Vector2>();
        for (int k = 0; k < 360; k++)
        {
            float a = k * 2f * Mathf.PI / 360f;
            if (Strewn.Edge(home, new Vector2(Mathf.Sin(a), Mathf.Cos(a)), IslandPlan.WashedUpAbove, out var p)) at.Add(p);
        }
        return at;
    }

    [Test]
    public void CanoesLieAboveTheWaterBowsToTheSeaAndOffTheWashUpPlaces()
    {
        var plan = Plan;
        var shores = WashedUpAt().Where(p => (p - plan.site.middle).magnitude < 90f).ToList();
        Assert.Greater(shores.Count, 3);
        foreach (var s in plan.shore)
        {
            foreach (var w in shores) Assert.Greater(s.Outside(w), 1f, $"{s.name} on a wash-up place at {w}");
            if (s.kind != HomeShoreKind.Canoe) continue;
            var bow = s.at + s.Along * (s.lng * 0.5f);
            var stern = s.at - s.Along * (s.lng * 0.5f);
            Assert.Greater(plan.Ground(bow), 1f, $"{s.name}'s bow in the water");
            Assert.LessOrEqual(plan.Ground(bow), plan.Ground(stern) + 0.05f, $"{s.name} lies bow to the sea");
            foreach (var h in plan.huts)
                if (h.form != HomeForm.Shed) Assert.Greater(h.Outside(s.at), s.lng * 0.5f, $"{s.name} on {h.name}");
        }
        Assert.GreaterOrEqual(plan.shore.Count(s => s.kind == HomeShoreKind.Canoe), 4);
        Assert.GreaterOrEqual(plan.shore.Count(s => s.kind == HomeShoreKind.NetRack), 2);
    }

    static readonly ThingKind[] NotTheirs =
    {
        ThingKind.Table, ThingKind.Chair, ThingKind.BoxBed, ThingKind.Cradle, ThingKind.Chest, ThingKind.Dresser, ThingKind.SpinningWheel, ThingKind.Barrel, ThingKind.Kettle,
        ThingKind.WaterButt, ThingKind.Spade, ThingKind.Shovel, ThingKind.Pitchfork, ThingKind.Scythe, ThingKind.Barrow, ThingKind.Anvil, ThingKind.PeatStack, ThingKind.Oar,
    };

    [Test]
    public void TheyHaveOnlyTheirOwnThingsAndNoneTheyWouldNot()
    {
        var plan = Plan;
        Assert.IsEmpty(plan.missed, string.Join("; ", plan.missed));
        foreach (var t in plan.things)
        {
            Assert.IsTrue(HomeHouseholds.TheirOwn(t.kind), t.ToString());
            Assert.IsFalse(NotTheirs.Contains(t.kind), t.ToString());
            Assert.That(t.variation, Is.InRange(0, ThingKit.Variations(t.kind) - 1));
        }
        foreach (var k in new[] { ThingKind.SleepingMat, ThingKind.CarvedBowl, ThingKind.Gourd, ThingKind.FishTrap, ThingKind.NetFrame, ThingKind.Paddle, ThingKind.CoconutGrater, ThingKind.Mortar, ThingKind.FishRack })
            Assert.IsTrue(plan.things.Any(t => t.kind == k), $"no {k} laid");
    }

    [Test]
    public void EverySleeperHasAMatAndChildrenAloneHaveToys()
    {
        var plan = Plan;
        foreach (var h in plan.huts.Where(h => h.form != HomeForm.Shed))
        {
            var inside = plan.Inside(h.index);
            Assert.GreaterOrEqual(inside.Count(t => t.kind == ThingKind.SleepingMat && t.variation != 3), h.household.Mats, h.name);
            int toys = plan.things.Count(t => t.hut == h.index && YardSizes.Toy(t.kind));
            if (h.household.HasChildren) Assert.Greater(toys, 0, h.name);
            else Assert.AreEqual(0, toys, h.name);
        }
    }

    [Test]
    public void EveryThingStandsWhereItFits()
    {
        var plan = Plan;
        foreach (var t in plan.things.ToList())
        {
            var own = plan.huts[t.hut];
            plan.things.Remove(t);
            bool fits = HomeHouseholds.Fits(plan, own, t);
            plan.things.Insert(0, t);
            Assert.IsTrue(fits, $"{t} at {own.name}");
            if (t.inside) Assert.AreEqual(own.floor, t.y, 1e-5f);
            else Assert.AreEqual(plan.Ground(t.at) - YardSizes.Sink(t.kind), t.y, 1e-4f);
        }
    }

    [Test]
    public void TheInteriorAndYardPlansTakeTheThings()
    {
        var plan = Plan;
        int inside = 0;
        foreach (var h in plan.huts)
        {
            var list = plan.Interior(h.index);
            inside += list.Count;
            foreach (var t in list)
            {
                Assert.AreEqual(0f, (h.World(t.at) - t.world).magnitude, 1e-4f);
                Assert.That(t.lift, Is.InRange(-1e-4f, 1e-4f));
            }
        }
        Assert.AreEqual(plan.things.Count(t => t.inside), inside);
        var yard = plan.Yard();
        Assert.AreEqual(plan.things.Count(t => !t.inside), yard.Count);
        Assert.IsTrue(yard.All(y => y.grade <= YardPlan.Steepest + 1e-4f));
    }

    [Test]
    public void TheVillageTheGameStartsOnHasNoFaults()
    {
        Assert.IsEmpty(Plan.Faults(), string.Join("; ", Plan.Faults()));
    }

    [Test]
    public void ASeedTheVillageWasNotLaidForShowsItsFaults()
    {
        Assert.IsNotEmpty(HomeVillage.Lay(Site(7)).Faults());
    }

    [Test]
    public void TheSamePlanEveryTime()
    {
        var a = HomeVillage.Lay(Site(Seed));
        var b = HomeVillage.Lay(Site(Seed));
        Assert.AreEqual(a.things.Count, b.things.Count);
        for (int i = 0; i < a.things.Count; i++)
        {
            Assert.AreEqual(a.things[i].kind, b.things[i].kind);
            Assert.AreEqual(a.things[i].at, b.things[i].at);
            Assert.AreEqual(a.things[i].variation, b.things[i].variation);
        }
        Assert.AreEqual(a.ways.Count, b.ways.Count);
        for (int i = 0; i < a.ways.Count; i++) Assert.AreEqual(a.ways[i].line, b.ways[i].line);
        Assert.AreEqual(a.huts.Count, b.huts.Count);
        for (int i = 0; i < a.huts.Count; i++) Assert.AreEqual(a.huts[i].floor, b.huts[i].floor);
    }
}
