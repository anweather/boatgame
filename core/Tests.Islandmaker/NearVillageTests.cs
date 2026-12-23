// The near village (#1571, D61) over seeds 1 to 60: five homes and the plan's people with trades none of home's, no fault and nothing left unlaid, only the island people's own things, every home walked to from the landing on the ground as it lies round every hut, fence, stall and pan, every way clear of every hut, pad wall and fence but by the plot's gate, every hut and canoe on dry ground inside the kept ground, the same plan for the same seed and another for another; and its one settlement plan.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class NearVillageTests
{
    static readonly Dictionary<int, HomeVillagePlan> laid = new();

    static HomeVillagePlan Plan(int seed)
    {
        lock (laid) return laid.TryGetValue(seed, out var p) ? p : laid[seed] = NearIsle.Isle.Village(seed);
    }

    static IEnumerable<int> Seeds => Enumerable.Range(1, 60);

    [Test]
    public void FiveHomesOfThePlansPeopleWithTradesOfTheirOwn()
    {
        var plan = Plan(1);
        Assert.AreEqual(5, plan.huts.Count);
        Assert.AreEqual(Settlement.NearVillagePeople, plan.huts.Sum(h => h.household.People));
        Assert.That(plan.huts.Sum(h => h.household.People), Is.InRange(10, 14));
        var home = HomeVillageData.Huts.Select(h => h.trade).ToHashSet();
        foreach (var h in plan.huts) Assert.IsFalse(home.Contains(h.household.trade), $"{h.name}'s trade is home's too");
        var trades = plan.huts.Select(h => h.household.trade).ToList();
        CollectionAssert.AllItemsAreUnique(trades);
        CollectionAssert.Contains(trades, HomeTrade.Salter);
        CollectionAssert.Contains(trades, HomeTrade.FlaxGrower);
        Assert.AreEqual(3, plan.huts.Count(h => h.Round && h.walls == HomeWalls.Reed), "round reed huts");
        Assert.AreEqual(2, plan.huts.Count(h => h.form == HomeForm.Long), "long houses");
        foreach (var kind in new[] { HomePieceKind.Fire, HomePieceKind.Landing, HomePieceKind.AskBoard, HomePieceKind.Stall, HomePieceKind.SaltPans, HomePieceKind.FlaxPlot }) Assert.AreEqual(1, plan.pieces.Count(p => p.kind == kind), $"{kind}");
    }

    [Test]
    public void NoFaultOnAnySeedAndOnlyTheirOwnThings()
    {
        foreach (int seed in Seeds)
        {
            var plan = Plan(seed);
            Assert.IsEmpty(plan.Faults(), $"seed {seed}: {string.Join("; ", plan.Faults())}");
            foreach (var t in plan.things) Assert.IsTrue(HomeHouseholds.TheirOwn(t.kind), $"seed {seed}: {t}");
            foreach (var h in plan.huts) Assert.AreEqual(h.household.Mats, plan.Inside(h.index).Count(t => t.kind == ThingKind.SleepingMat && t.variation != 3), $"seed {seed}: a mat for every sleeper of {h.name}");
        }
    }

    [Test]
    public void EveryHutPieceAndCanoeStandsDryInsideTheKeptGroundAndOffTheOthers()
    {
        var site = NearIsle.Isle.site;
        foreach (int seed in Seeds)
        {
            var plan = Plan(seed);
            foreach (var h in plan.huts)
                foreach (var p in h.Footprint())
                {
                    Assert.Less(site.Outside(p), -1f, $"seed {seed}: {h.name}");
                    Assert.Greater(plan.Ground(p), 1f, $"seed {seed}: {h.name} in the wet");
                    foreach (var o in plan.huts)
                        if (o != h) Assert.Greater(o.Outside(p), 1f, $"seed {seed}: {h.name} on {o.name}");
                    foreach (var piece in plan.pieces)
                        if (piece.keep > 0f) Assert.Greater(piece.Outside(p), piece.keep, $"seed {seed}: {h.name} on {piece.name}");
                }
            foreach (var piece in plan.pieces)
                foreach (float a in new[] { -1f, 1f })
                    foreach (float b in new[] { -1f, 1f }) Assert.Less(site.Outside(piece.at + piece.Across * (a * piece.half.x) + piece.Along * (b * piece.half.y)), 0f, $"seed {seed}: {piece.name}");
            foreach (var s in plan.shore)
            {
                Assert.Greater(plan.Ground(s.at + s.Along * (s.lng * 0.5f)), 1f, $"seed {seed}: {s.name}'s bow in the water");
                foreach (var piece in plan.pieces) Assert.Greater(piece.Outside(s.at), s.lng * 0.5f, $"seed {seed}: {s.name} on {piece.name}");
            }
        }
    }

    const float Cell = 0.25f, Body = 0.3f, StepUp = 0.35f;

    static HashSet<(int, int)> WalkedFrom(HomeVillagePlan plan, SettlementPlan settled, Vector2 from)
    {
        (int, int) Of(Vector2 p) => (Mathf.RoundToInt(p.x / Cell), Mathf.RoundToInt(p.y / Cell));
        Vector2 At((int x, int y) c) => new(c.x * Cell, c.y * Cell);
        var fences = WaysThroughWalls.Bounds(settled).ToList();
        bool Free(Vector2 p)
        {
            if (NearIsle.Isle.site.Outside(p) > 0f || plan.Ground(p) < 0.05f) return false;
            foreach (var h in plan.huts)
                if (h.Outside(p) < (h.raise == HomeRaise.Stilts ? 0f : Body)) return false;
            foreach (var piece in plan.pieces)
                if (piece.kind is not (HomePieceKind.Landing or HomePieceKind.FlaxPlot) && piece.Outside(p) < Body) return false;
            foreach (var s in plan.shore)
                if (s.Outside(p) < 0f) return false;
            foreach (var t in plan.things)
                if (!t.inside && !t.under && t.kind is ThingKind.Woodpile or ThingKind.FishRack or ThingKind.NetFrame && t.Past(p) < Body) return false;
            foreach (var (a, b, _) in fences)
                if (HomeWay.Segment(p, a, b) < Body) return false;
            return true;
        }
        var seen = new HashSet<(int, int)> { Of(from) };
        var next = new Queue<(int x, int y)>();
        next.Enqueue(Of(from));
        while (next.Count > 0)
        {
            var c = next.Dequeue();
            float g = plan.Ground(At(c));
            foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                var n = (c.x + dx, c.y + dy);
                if (seen.Contains(n) || !Free(At(n)) || Mathf.Abs(plan.Ground(At(n)) - g) > StepUp) continue;
                seen.Add(n);
                next.Enqueue(n);
            }
        }
        return seen;
    }

    [Test]
    public void EveryHomeAndWorkingPlaceIsWalkedToFromTheLanding()
    {
        foreach (int seed in Seeds.Take(20))
        {
            var plan = Plan(seed);
            var walked = WalkedFrom(plan, NearVillage.Settlement(plan), plan.Piece(HomePieceKind.Landing).at);
            bool Reached(Vector2 p, float within) => walked.Any(c => (new Vector2(c.Item1 * Cell, c.Item2 * Cell) - p).magnitude < within);
            foreach (var h in plan.huts) Assert.IsTrue(Reached(h.DoorOut, 0.4f), $"seed {seed}: {h.name} not reached");
            foreach (var kind in new[] { HomePieceKind.AskBoard, HomePieceKind.Stall, HomePieceKind.SaltPans, HomePieceKind.FlaxPlot })
            {
                var p = plan.Piece(kind);
                Assert.IsTrue(walked.Any(c => p.Outside(new Vector2(c.Item1 * Cell, c.Item2 * Cell)) < 0.8f), $"seed {seed}: {p.name} not reached");
            }
            var plot = plan.Piece(HomePieceKind.FlaxPlot);
            Assert.IsTrue(Reached(plot.at, 0.4f), $"seed {seed}: in at the plot's gate");
            if (seed == 1) TestContext.Out?.WriteLine($"seed 1: {walked.Count * Cell * Cell:0} m2 walked from the landing, all {plan.huts.Count} homes and the working places reached");
        }
    }

    [Test]
    public void NoWayGoesThroughAWall()
    {
        foreach (int seed in Seeds)
        {
            var plan = Plan(seed);
            var v = NearVillage.Settlement(plan);
            var walls = WaysThroughWalls.Bounds(v).ToList();
            foreach (var w in plan.works.walls) walls.Add((w.from, w.to, "a pad's wall"));
            foreach (var h in plan.huts)
            {
                var ring = h.Round
                    ? Enumerable.Range(0, 33).Select(k => h.at + HomeVillageSite.Compass(k * 11.25f) * h.Radius).ToArray()
                    : new[] { new Vector2(-0.5f, -0.5f), new Vector2(0.5f, -0.5f), new Vector2(0.5f, 0.5f), new Vector2(-0.5f, 0.5f), new Vector2(-0.5f, -0.5f) }.Select(c => h.World(new Vector2(c.x * h.wide, c.y * h.deep))).ToArray();
                for (int k = 1; k < ring.Length; k++) walls.Add((ring[k - 1], ring[k], h.name));
            }
            var found = WaysThroughWalls.Crossings($"seed {seed}", v.ways.Select(w => w.line).ToList(), walls);
            if (seed == 1) TestContext.Out?.WriteLine($"seed 1: {v.ways.Count} ways, {walls.Count} pieces of wall, {plan.works.walls.Count} of them a pad's, {found.Count} crossings, {v.gates.Count} gate");
            Assert.IsEmpty(found, string.Join("\n", found));
            Assert.AreEqual(1, v.gates.Count, $"seed {seed}: the plot's one gate");
        }
    }

    [Test]
    public void NoWayToADoorIsSteeperThanAVillageLaidByRulesAllows()
    {
        float doors = 0f, works = 0f;
        foreach (int seed in Seeds.Take(20))
        {
            var plan = Plan(seed);
            foreach (var w in plan.ways)
            {
                float steepest = WornNet.Steepest(w.line, (x, z) => plan.Ground(new Vector2(x, z)));
                if (w.kind == HomeWayKind.Work) works = Mathf.Max(works, steepest);
                else doors = Mathf.Max(doors, steepest);
                if (w.kind != HomeWayKind.Work) Assert.LessOrEqual(steepest, FjordVillage.PathSteepest, $"seed {seed}: {w.name}");
            }
        }
        TestContext.Out?.WriteLine($"the steepest metre: {doors:0.00} on the ways to the homes, the landing and the shore, {works:0.00} on those to the working places");
    }

    [Test]
    public void ItsSettlementPlanHoldsItsHomesTheirTradesAndTheirWays()
    {
        var plan = Plan(1);
        var v = NearVillage.Settlement(NearIsle.Isle.VillageGround(1));
        Assert.AreEqual(NearVillage.Key, v.key);
        Assert.AreEqual(plan.huts.Count, v.buildings.Count);
        CollectionAssert.AreEqual(plan.huts.Select(h => h.name), v.buildings.Select(b => b.household.name));
        Assert.IsTrue(v.buildings.All(b => b.household.lived));
        Assert.AreEqual(plan.ways.Count + 1, v.ways.Count, "every way and the one in at the plot's gate");
        Assert.AreEqual(2, v.boats.Count);
        Assert.AreEqual(plan.pads.Count, v.pads.Count);
        Assert.Greater(v.things.Count, 10);
    }

    [Test]
    public void TheSeedPeoplesAndTurnsItAndTheSameSeedLaysTheSame()
    {
        var again = NearIsle.Isle.Village(1);
        var plan = Plan(1);
        Assert.AreEqual(plan.things.Count, again.things.Count);
        for (int i = 0; i < plan.things.Count; i++)
        {
            Assert.AreEqual(plan.things[i].at, again.things[i].at);
            Assert.AreEqual(plan.things[i].variation, again.things[i].variation);
        }
        int turned = Seeds.Skip(1).Count(s => Plan(s).huts.Where((h, i) => Mathf.Abs(Mathf.DeltaAngle(h.doorTo, plan.huts[i].doorTo)) > 1f).Any());
        Assert.AreEqual(59, turned, "every other seed turns a door another way");
    }
}
