// The giant landing, the quarter where a sailor steps onto the sleeping giant (docs/design/studies/city-from-ground/quarters/giant/): 25 to 45 buildings of its six kinds on dry hide, none on another, in a way or over a great rope; nothing cut or levelled; every door on a way and every way walked to from the pontoon but by no cliff; each house lashed at four points to a rope within reach, its posts down to the hide; nothing left lying in a way or a doorway; every room entered by a real door and clear; the brow the highest place; the same twice; and its triangles counted, whole and plain.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class GiantLandingTests
{
    static readonly GiantLandingPlan plan = TestGroundVillages.Giant;
    static readonly SettlementPlan settlement = TestGroundVillages.Plan(GiantLanding.Key);

    static float Ground(float x, float z) => GiantLandingGround.HeightAt(x, z);

    static float Ground(Vector2 p) => Ground(p.x, p.y);

    static KitRecipe Made(SettlementBuilding b) => GiantLandingKit.Make(b, CottageDress.Below(b, Ground));

    static IEnumerable<SettlementBuilding> Of(string kind) => plan.buildings.Where(b => b.kit == kind);

    [Test]
    public void ItIsAQuarterOfItsSixKinds()
    {
        foreach (var kind in GiantLandingKit.Kinds) TestContext.Out?.WriteLine($"{kind}: {Of(kind).Count()}");
        Assert.That(plan.buildings.Count, Is.InRange(25, 45));
        foreach (var kind in GiantLandingKit.Kinds) Assert.IsNotEmpty(Of(kind), kind);
        Assert.AreEqual(plan.buildings.Count, plan.buildings.Select(b => b.household.name).Distinct().Count(), "each building its own name");
        Assert.AreEqual(4, Of(GiantLandingKit.GirthHouse).Select(GiantLandingKit.Form).Distinct().Count(), "the girth house's four forms");
    }

    [Test]
    public void NothingStandsOnAnotherInAWayOrOverAGreatRope() => Assert.IsEmpty(GiantLanding.Faults(plan), string.Join("; ", GiantLanding.Faults(plan)));

    [Test]
    public void NothingIsCutIntoTheGiantAndEveryBuildingsFootingReachesTheHide()
    {
        Assert.IsEmpty(settlement.pads, "no pad is levelled");
        Assert.IsEmpty(settlement.heaps);
        foreach (var b in plan.buildings)
        {
            Assert.Greater(Ground(b.at), 2f, b.household.name);
            var below = CottageDress.Below(b, Ground);
            float lowest = float.MaxValue, highest = float.MinValue;
            for (int i = 0; i <= 8; i++)
                for (int j = 0; j <= 8; j++)
                {
                    if (b.kit == GiantLandingKit.WellHouse && new Vector2(b.wide * (i / 8f - 0.5f), b.deep * (j / 8f - 0.5f)).magnitude < 4.6f) continue;
                    float y = below(new Vector2(b.wide * i / 8f, b.deep * j / 8f));
                    (lowest, highest) = (Mathf.Min(lowest, y), Mathf.Max(highest, y));
                }
            Assert.Less(highest, b.kit == GiantLandingKit.BrowHouse || b.kit == GiantLandingKit.WellHouse ? 0.45f : -0.3f, $"the hide comes up through {b.household.name}'s floor");
            var feet = Made(b).grown.Where(g => !g.within && g.look.StartsWith(GiantGrowth.Barnacle)).SelectMany(g => g.vertices).Where(v => v.y < -0.1f).ToList();
            Assert.Less(feet.Min(v => v.y), lowest + 0.9f, $"{b.household.name}: no foot reaches the low side");
            foreach (var v in feet.Where((_, k) => k % 7 == 0)) Assert.Less(Mathf.Abs(v.y - below(new Vector2(v.x, v.z))), 0.75f, $"{b.household.name}: a foot hangs over the hide at {v}");
        }
    }

    [Test]
    public void EveryHouseIsLashedToARopeWithinReach()
    {
        foreach (var b in plan.buildings.Where(b => b.kit is GiantLandingKit.GirthHouse or GiantLandingKit.FlankHut))
        {
            var (tie, _) = GiantLandingWorks.Tie(plan, Ground, b.at + b.front * (b.deep * 0.5f));
            Assert.Less(Vector2.Distance(tie, b.at + b.front * (b.deep * 0.5f)), 7f, b.household.name);
        }
        Assert.AreEqual(plan.buildings.Count(b => b.kit != GiantLandingKit.WellHouse), settlement.pieces.Count(p => p.recipe.type == "a house's lashings"));
    }

    [Test]
    public void EveryDoorAndEveryWayIsWalkedToFromThePontoon()
    {
        var reached = new HashSet<int> { plan.ways.FindIndex(w => w.name == GiantLanding.QuayName) };
        for (bool more = true; more;)
        {
            more = false;
            for (int i = 0; i < plan.ways.Count; i++)
            {
                if (reached.Contains(i) || !reached.Any(k => Between(plan.ways[k].line, plan.ways[i].line) <= plan.ways[k].half + plan.ways[i].half + (plan.ways[i].kind == GiantWay.Door ? 0.1f : plan.ways.Any(w => w.kind == GiantWay.Quay) ? 0.5f : 0.1f)) && !AtTheMarket(plan.ways[i])) continue;
                more = reached.Add(i);
            }
        }
        Assert.IsEmpty(plan.ways.Where((_, i) => !reached.Contains(i)).Select(w => w.name));
        foreach (var b in plan.buildings) Assert.Less(plan.Off(plan.DoorOf(b)), 0.01f, $"{b.household.name}'s door is on no way");
    }

    static bool AtTheMarket(GiantStreet w) => w.kind != GiantWay.Door && w.line.Any(q => Vector2.Distance(q, plan.Market) < GiantLanding.MarketReach);

    static float Between(Vector2[] a, Vector2[] b)
    {
        float best = float.MaxValue;
        for (float s = 0f; s <= CapLanding.LengthOf(a); s += 0.25f) best = Mathf.Min(best, SettlementSums.Nearest(b, CapLanding.At(a, s, out _), out _));
        return Mathf.Min(best, SettlementSums.Nearest(a, b[0], out _), SettlementSums.Nearest(a, b[^1], out _));
    }

    [Test]
    public void NoWayRunsIntoTheWaterOrOffACliffAndTheArmIsAnEasyClimb()
    {
        foreach (var w in plan.ways.Where(w => w.kind != GiantWay.Quay))
        {
            for (float s = 0f; s <= CapLanding.LengthOf(w.line); s += 0.5f) Assert.Greater(Ground(CapLanding.At(w.line, s, out _)), 1f, $"{w.name} at {s:0} m");
            if (w.kind == GiantWay.Door) continue;
            float worst = GiantLanding.Steepest(plan, w.line, out var where);
            Assert.Less(worst, w.kind == GiantWay.Arm ? 0.31f : 0.62f, $"{w.name} climbs 1 in {1f / worst:0.0} at {where}, rungs or no");
        }
        Assert.Greater(plan.ways.Where(w => w.kind != GiantWay.Door).Select(w => w.half).Distinct().Count(), 6, "ways of many widths");
    }

    [Test]
    public void TheBrowHouseStandsHighestAndSeesTheQuay()
    {
        var brow = Of(GiantLandingKit.BrowHouse).Single();
        foreach (var b in plan.buildings.Where(b => b.kit != GiantLandingKit.BrowHouse)) Assert.Greater(brow.floor, b.floor + 5f, b.household.name);
        Vector3 eye = new(142f, Ground(142f, 256.5f) + 1.7f, 256.5f), quay = new(GiantLanding.QuayHead.x, 3f, GiantLanding.QuayHead.y);
        for (float t = 0.01f; t < 1f; t += 0.005f)
        {
            var p = Vector3.Lerp(eye, quay, t);
            Assert.Greater(p.y, Ground(p.x, p.z), $"the hide hides the quay from the Watch at {p}");
        }
    }

    [Test]
    public void NothingIsLeftLyingInAWayOrADoorway()
    {
        string[] lying = { "a yard thing", "a hung stall", "a pearl lamp", "a curing rack", "a turning drum", "a fish line", "a weed line", "a washing line", "a hammock", "a back goat", "a goat hurdle", "a play thing: swing", "a play thing: net", "a garland over the market", "a crust of barnacles" };
        var pontoon = plan.Way(GiantLanding.QuayName);
        foreach (var kind in lying) Assert.IsTrue(settlement.pieces.Any(p => p.recipe.type == kind), $"no {kind} is laid");
        foreach (var (recipe, corner, _) in settlement.pieces.Where(p => lying.Contains(p.recipe.type)))
        {
            var at = new Vector2(corner.x, corner.z);
            if (SettlementSums.Nearest(pontoon.line, at, out _) < pontoon.half) continue;
            Assert.Greater(plan.Off(at), 0.02f, $"{recipe.type} at {at} stands in a way");
            foreach (var b in plan.buildings) Assert.Greater(Vector2.Distance(at, plan.DoorOf(b)), 0.6f, $"{recipe.type} stands in {b.household.name}'s doorway");
        }
    }

    [Test]
    public void EveryBuildingIsEnteredByARealDoorIntoAClearRoom()
    {
        var faults = new List<string>();
        foreach (var b in plan.buildings)
        {
            var r = Made(b);
            string name = $"{b.household.name} ({b.kit})";
            Assert.AreEqual(1, r.doors.Count, name);
            Assert.GreaterOrEqual(r.doors[0].high, KitRecipe.HeadRoom, name);
            Assert.AreEqual(b.kit switch { GiantLandingKit.WellHouse => 0, GiantLandingKit.BrowHouse or GiantLandingKit.Store => 2, _ => 1 }, r.Leaves.Count, $"{name}: only the well stands open");
            foreach (var l in r.Leaves) Assert.GreaterOrEqual(l.opens, 75f, $"{name}: its door opens {l.opens:0} degrees, meeting {l.FirstHit(l.Near(r), 0f) ?? "nothing"}");
            foreach (var room in r.rooms)
            {
                Assert.IsTrue(KitShell.Reached(r, room), $"{name}: a room no threshold reaches");
                Assert.GreaterOrEqual(Mathf.Min(room.hi.x - room.lo.x, room.hi.z - room.lo.z), 0.6f, name);
                foreach (var g in r.grown)
                    foreach (var v in g.vertices)
                        if (v.x > room.lo.x && v.x < room.hi.x && v.z > room.lo.z && v.z < room.hi.z && v.y > room.lo.y + 0.1f && v.y < room.lo.y + KitRecipe.HeadRoom) faults.Add($"{name}, room at {room.lo}: {g.look} at {v}");
            }
        }
        Assert.IsEmpty(faults, $"{faults.Count} stand in a room's clear floor: " + string.Join("; ", faults.GroupBy(f => f.Split(" at (")[0] + f.Split(": ")[1].Split(" at ")[0]).Select(g => $"{g.First()} and {g.Count()}")));
    }

    [Test]
    public void TheQuartersTrianglesWholeAndPlainAreCounted()
    {
        (int whole, int plain) Count(IEnumerable<KitRecipe> some)
        {
            var whole = new KitMesh();
            var plain = new KitMesh { plain = true, leavesWithin = true };
            foreach (var r in some)
            {
                whole.Add(r, Vector3.zero, Quaternion.identity);
                plain.Add(r, Vector3.zero, Quaternion.identity);
            }
            return (whole.Triangles, plain.Triangles);
        }
        int all = 0, far = 0;
        foreach (var kind in GiantLandingKit.Kinds)
        {
            var (whole, plain) = Count(Of(kind).Select(Made));
            TestContext.Out?.WriteLine($"{kind}: {Of(kind).Count()}, {whole} whole, {plain} plain");
            all += whole;
            far += plain;
        }
        foreach (var kind in settlement.pieces.GroupBy(p => p.recipe.type))
        {
            var (whole, plain) = Count(kind.Select(p => p.recipe));
            TestContext.Out?.WriteLine($"{kind.Key}: {kind.Count()}, {whole} whole, {plain} plain");
            all += whole;
            far += plain;
        }
        TestContext.Out?.WriteLine($"the quarter: {all} whole, {far} plain");
        Assert.Less(all, 5000000);
        Assert.Less(far, 200000);
        foreach (var kind in plan.buildings.GroupBy(b => b.kit)) TestContext.Out?.WriteLine($"the rooms of {kind.Key}: {kind.Sum(b => Made(b).grown.Where(g => g.within).Sum(g => g.triangles.Count / 3)) / kind.Count()} each");
        int rooms = plan.buildings.Sum(b => Made(b).grown.Where(g => g.within).Sum(g => g.triangles.Count / 3));
        TestContext.Out?.WriteLine($"of the whole, {rooms} are in its rooms, drawn only near");
    }

    [Test]
    public void TheSameQuarterIsMadeTwice()
    {
        var again = GiantLanding.Settlement(GiantLanding.Make(SettlementGrounds.Giant));
        Assert.AreEqual(settlement.pieces.Count, again.pieces.Count);
        for (int k = 0; k < again.pieces.Count; k += 37)
        {
            Assert.AreEqual(settlement.pieces[k].corner, again.pieces[k].corner);
            Assert.AreEqual(KindPicture.Fingerprint(KitMesh.Of(settlement.pieces[k].recipe)), KindPicture.Fingerprint(KitMesh.Of(again.pieces[k].recipe)));
        }
    }
}
