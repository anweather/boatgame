// The village raised on the new island (S09): on made islands of several kinds, on the near isle's ground, on the Evening Door in five worlds (#1625) and (long) on the new homes of seeds 1 to 5, the starting village's own households are all there with a home and a mat each, on dry ground over the storm's reach and off one another; the camp by the landing has a dry sleeping place for each of the 24 with their household round them; every home, the board, the stall and the loom's shelter are walked to from the landing on the ground as it lies; no way goes through a wall; a second laying is the same; and which works were paid for moves nothing but the ways.
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class NewVillageTests
{
    static readonly (string biome, int seed)[] Made = { ("palms", 4116), ("thorn", 4103), ("downs", 4117), ("jungle", 4110), ("mangrove", 4112), ("near isle", 1), ("evening door", 1), ("evening door", 2), ("evening door", 3), ("evening door", 4), ("evening door", 5) };
    static readonly Dictionary<string, (ISettlementGround ground, NewVillagePlan plan)> laid = new();

    static NewHome HomeOn(string biome, int seed)
    {
        var shape = IslandMaker.Fitted(IslandRecipe.Of(Biomes.Find(biome), seed, IslandScale.Large), out _);
        var home = NewHome.On(shape, null, seed);
        shape.kept = home.ground.Kept();
        return NewHome.On(shape, IslandMaker.Settle(shape, SiteGrant.None), seed);
    }

    static (ISettlementGround ground, NewVillagePlan plan) Laid(string biome, int seed)
    {
        lock (laid)
        {
            string key = $"{biome} {seed}";
            if (laid.TryGetValue(key, out var known)) return known;
            var ground = biome == "near isle" ? NearIsle.Isle.VillageGround(seed) : biome == "evening door" ? EveningDoorTests.Isle.VillageGround(seed) : NewVillage.Ground(HomeOn(biome, seed));
            return laid[key] = (ground, NewVillage.Lay(ground));
        }
    }

    static IEnumerable<(string, int)> Grounds => Made;

    static void Holds(string where, ISettlementGround ground, NewVillagePlan plan)
    {
        Assert.IsEmpty(plan.faults, $"{where}: {string.Join("; ", plan.faults)}");
        TheSameHouseholds(where, plan);
        DryAndApart(where, ground, plan);
        TheCamp(where, plan);
        NoWayThroughAWall(where, plan);
        Reached(where, plan);
    }

    static void TheSameHouseholds(string where, NewVillagePlan plan)
    {
        var v = plan.village;
        CollectionAssert.AreEqual(HomeVillageData.Huts.Select(h => (h.trade, h.grown, h.old, h.children, h.form)), v.huts.Select(h => (h.household.trade, h.household.grown, h.household.old, h.household.children, h.form)), where);
        Assert.AreEqual(Settlement.HomeVillagePeople, v.huts.Sum(h => h.household.People), where);
        foreach (var h in v.huts.Where(h => h.form != HomeForm.Shed)) Assert.AreEqual(h.household.Mats, v.Inside(h.index).Count(t => t.kind == ThingKind.SleepingMat && t.variation != 3), $"{where}: a mat for every sleeper of {h.name}");
        foreach (var kind in new[] { HomePieceKind.Fire, HomePieceKind.Landing, HomePieceKind.AskBoard, HomePieceKind.Stall, HomePieceKind.Shelter, HomePieceKind.Loom }) Assert.AreEqual(1, v.pieces.Count(p => p.kind == kind), $"{where}: {kind}");
        foreach (var t in v.things) Assert.IsTrue(HomeHouseholds.TheirOwn(t.kind), $"{where}: {t}");
    }

    static void DryAndApart(string where, ISettlementGround ground, NewVillagePlan plan)
    {
        var v = plan.village;
        foreach (var h in v.huts)
            foreach (var p in h.Footprint())
            {
                Assert.Greater(v.Ground(p), h.form == HomeForm.Shed ? 0.5f : HomeVillageRuin.SeaReach, $"{where}: {h.name} within the storm's reach");
                foreach (var o in v.huts)
                    if (o != h) Assert.Greater(o.Outside(p), 1f, $"{where}: {h.name} on {o.name}");
                foreach (var piece in v.pieces)
                    if (piece.keep > 0f) Assert.Greater(piece.Outside(p), 0f, $"{where}: {h.name} on {piece.name}");
            }
        foreach (var h in v.huts) Assert.Greater(ground.Marks.Has(SpotFinder.Taken) ? ground.Marks.FieldAt(SpotFinder.Taken, h.at.x, h.at.y) : float.MaxValue, Mathf.Min(h.wide, h.deep) * 0.5f, $"{where}: {h.name} on a site or a footpath of the island's own");
        foreach (var s in v.shore) Assert.Greater(v.Ground(s.at), 0.8f, $"{where}: {s.name} in the water");
    }

    static void TheCamp(string where, NewVillagePlan plan)
    {
        var camp = plan.camp;
        var v = plan.village;
        var sleepers = camp.Sleepers().ToList();
        Assert.AreEqual(Settlement.HomeVillagePeople, sleepers.Count, where);
        foreach (var h in v.huts)
        {
            var mine = sleepers.Where(s => s.hut == h.index).ToList();
            Assert.AreEqual(h.household.People, mine.Count, $"{where}: {h.name}");
            Assert.AreEqual(h.household.children, mine.Count(s => s.age == HomeAge.Child));
            Assert.LessOrEqual(camp.sails.Count(s => s.huts.Contains(h.index)), 1, "a household keeps under one sail");
        }
        for (int i = 0; i < sleepers.Count; i++)
        {
            Assert.Greater(v.Ground(sleepers[i].at), NewCamp.TideLine - 0.35f, $"{where}: a sleeper in the wash");
            Assert.IsTrue(camp.sails.Exists(s => s.Covers(sleepers[i].at)), $"{where}: a sleeper under no sail");
            for (int j = 0; j < i; j++) Assert.Greater((sleepers[i].at - sleepers[j].at).magnitude, 0.6f, $"{where}: two in one place");
        }
        foreach (var s in camp.sails)
            foreach (var o in camp.sails)
                if (s != o)
                    foreach (float a in new[] { -0.5f, 0f, 0.5f })
                        foreach (float b in new[] { -0.5f, 0f, 0.5f }) Assert.IsFalse(o.Covers(s.World(a * s.wide, b * s.deep), 0.3f), $"{where}: a sail on a sail");
        foreach (var s in camp.stacks) Assert.Greater(v.Ground(s.at), NewCamp.TideLine - 0.35f, $"{where}: {s.thing} below the tide line");
        foreach (var h in v.huts) Assert.Greater(h.Outside(camp.fire), NewCamp.Round - 0.5f, $"{where}: the camp on {h.name}");
        foreach (var w in v.ways.Where(w => w.kind != HomeWayKind.Shore)) Assert.Greater(w.Distance(camp.fire), NewCamp.SailsOut, $"{where}: {w.name} through the camp");
        Assert.Less((camp.fire - v.Piece(HomePieceKind.Landing).at).magnitude, 115f, $"{where}: the camp is by the landing");
    }

    static void NoWayThroughAWall(string where, NewVillagePlan plan)
    {
        var walls = NewVillage.Walls(plan.village).Select(w => (w.a, w.b, plan.village.huts[w.hut].name));
        var settled = plan.Settlement;
        var found = WaysThroughWalls.Crossings(where, settled.ways.Select(w => w.line).ToList(), walls.Concat(WaysThroughWalls.Bounds(settled)));
        Assert.IsEmpty(found, string.Join("\n", found));
        Assert.AreEqual(plan.village.huts.Count, settled.buildings.Count);
        Assert.AreEqual(8, settled.buildings.Count(b => b.household.lived));
    }

    const float Cell = 0.5f, Body = 0.3f, Climb = 0.7f;

    static void Reached(string where, NewVillagePlan plan)
    {
        var v = plan.village;
        var from = v.Piece(HomePieceKind.Landing).at;
        (int, int) Of(Vector2 p) => (Mathf.RoundToInt(p.x / Cell), Mathf.RoundToInt(p.y / Cell));
        Vector2 At((int x, int y) c) => new(c.x * Cell, c.y * Cell);
        var walls = NewVillage.Walls(v).Where(w => v.huts[w.hut].Outside(w.a) > 0.05f).ToList();
        float reach = (v.site.middle - from).magnitude + 90f;
        bool Free(Vector2 p)
        {
            if ((p - from).magnitude > reach || v.Ground(p) < 0.05f) return false;
            foreach (var h in v.huts)
                if (h.form != HomeForm.Shed && h.Outside(p) < (h.raise == HomeRaise.Stilts ? 0f : Body)) return false;
            foreach (var piece in v.pieces)
                if (piece.keep > 0f && piece.kind is not HomePieceKind.CanoeYard && piece.Outside(p) < 0.1f) return false;
            foreach (var (a, b, _) in walls)
                if (HomeWay.Segment(p, a, b) < Body) return false;
            return true;
        }
        var seen = new HashSet<(int, int)> { Of(from) };
        var next = new Queue<(int x, int y)>(seen);
        while (next.Count > 0)
        {
            var c = next.Dequeue();
            float g = v.Ground(At(c));
            foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                var n = (c.x + dx, c.y + dy);
                if (seen.Contains(n) || !Free(At(n)) || Mathf.Abs(v.Ground(At(n)) - g) > Climb * Cell) continue;
                seen.Add(n);
                next.Enqueue(n);
            }
        }
        bool Near(Vector2 p, float within) => seen.Any(c => (At(c) - p).magnitude < within);
        foreach (var h in v.huts.Where(h => h.form != HomeForm.Shed)) Assert.IsTrue(Near(h.DoorOut, 0.8f), $"{where}: {h.name} not reached");
        foreach (var kind in new[] { HomePieceKind.AskBoard, HomePieceKind.Stall, HomePieceKind.Shelter }) Assert.IsTrue(seen.Any(c => v.Piece(kind).Outside(At(c)) < 1.4f), $"{where}: {kind} not reached");
        Assert.IsTrue(Near(plan.camp.fire, 1f), $"{where}: the camp not reached");
        TestContext.Out?.WriteLine($"{where}: {seen.Count * Cell * Cell:0} m2 walked from the landing, {plan.tries} tries, {v.ways.Count} ways, {v.works.walls.Count} pad walls; left out: {string.Join("; ", plan.leftOut)}");
    }

    [Test]
    public void TheEightHouseholdsAreHomedOnIslandsItHasNeverSeen([ValueSource(nameof(Grounds))] (string biome, int seed) on) => Holds($"{on.biome} {on.seed}", Laid(on.biome, on.seed).ground, Laid(on.biome, on.seed).plan);

    [Test]
    public void ASecondLayingIsTheSameAndTheWorksPaidForMoveNothing()
    {
        var (ground, plan) = Laid("thorn", 4103);
        foreach (int works in new[] { 0, 0b111111 })
        {
            var again = NewVillage.Lay(ground, works);
            CollectionAssert.AreEqual(plan.village.huts.Select(h => (h.at, h.doorTo, h.floor)), again.village.huts.Select(h => (h.at, h.doorTo, h.floor)));
            CollectionAssert.AreEqual(plan.village.pieces.Select(p => (p.kind, p.at, p.turn)), again.village.pieces.Select(p => (p.kind, p.at, p.turn)));
            CollectionAssert.AreEqual(plan.camp.Sleepers().Select(s => s.at), again.camp.Sleepers().Select(s => s.at));
            if (works == 0) CollectionAssert.AreEqual(plan.village.things.Select(t => (t.kind, t.at, t.turn)), again.village.things.Select(t => (t.kind, t.at, t.turn)));
            else Assert.AreEqual(plan.village.ways.Count + 4, again.village.ways.Count, "a way worn to each of the works on foot");
        }
    }

    [Test, Category("Long")]
    public void SeedsOneToFiveEachHoldTheCampAndTheWholeVillage()
    {
        var plans = new NewVillagePlan[5];
        var grounds = new ISettlementGround[5];
        Parallel.For(0, 5, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k =>
        {
            var home = NewHome.Of(k + 1, IslandWorld.Current.HandMade(k + 1));
            plans[k] = NewVillage.Lay(grounds[k] = NewVillage.Ground(home), RisingDeeds.All);
            var again = NewVillage.Lay(NewVillage.Ground(home), RisingDeeds.All);
            CollectionAssert.AreEqual(plans[k].village.things.Select(t => (t.kind, t.at)), again.village.things.Select(t => (t.kind, t.at)), $"seed {k + 1}: a second run");
            foreach (var h in plans[k].village.huts.Where(h => h.form != HomeForm.Shed)) Assert.Less((h.at - home.ground.fire).magnitude, NewHomeRules.VillageRound + 15f, $"seed {k + 1}: {h.name} on the ground kept for it");
        });
        for (int k = 0; k < 5; k++) Holds($"seed {k + 1}", grounds[k], plans[k]);
    }
}
