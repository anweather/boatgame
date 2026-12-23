// The rookery landing, the cliff city's landing quarter (docs/design/studies/city-from-ground/quarters/rookery/): 25 to 45 buildings of its six kinds, none on another or in a way; every door and way walked to from the quay, no way over a drop; every room entered by a real door and clear, with neither the cliff nor the ground standing in it; every home furnished its own way; water, a green, the market and the landing within a walk of each home; nothing left lying in a way or doorway; the same twice; its triangles counted.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RookeryLandingTests
{
    static readonly RookPlan plan = RookeryLanding.Plan;
    static readonly SettlementPlan settlement = TestGroundVillages.Plan(RookeryLanding.Key);

    static KitRecipe Made(SettlementBuilding b) => RookeryLandingKit.Make(b, CottageDress.Below(b, RookeryLanding.Height));

    static IEnumerable<SettlementBuilding> Of(string kind) => plan.buildings.Where(b => b.kit == kind);

    static Vector3 World(SettlementBuilding b, Vector3 p) => CottageDress.World(b, b.mirrored ? new Vector3(b.wide - p.x, p.y, p.z) : p);

    [Test]
    public void ItIsAQuarterOfItsSixKinds()
    {
        foreach (var kind in RookeryLandingKit.Kinds) TestContext.Out?.WriteLine($"{kind}: {Of(kind).Count()}");
        Assert.That(plan.buildings.Count, Is.InRange(25, 45));
        foreach (var kind in RookeryLandingKit.Kinds) Assert.IsNotEmpty(Of(kind), kind);
        Assert.AreEqual(1, Of(RookeryLandingKit.GannetHall).Count());
        Assert.AreEqual(plan.buildings.Count, plan.buildings.Select(b => b.household.name).Distinct().Count(), "each building its own name");
    }

    [Test]
    public void NothingStandsOnAnotherOrInAWay() => Assert.IsEmpty(RookeryLanding.Faults(plan), string.Join("; ", RookeryLanding.Faults(plan)));

    [Test]
    public void EveryDoorAndEveryWayIsWalkedToFromTheQuay()
    {
        var walks = new RookeryWalks(plan);
        foreach (var w in plan.ways) Assert.Less(walks.From(RookeryLanding.QuayName, w.line[0]), 2000f, $"{w.name} is not walked to");
        foreach (var b in plan.buildings)
        {
            Assert.Less(walks.From(RookeryLanding.QuayName, RookeryLanding.DoorOf(b)), 2000f, b.household.name);
            Assert.Less(plan.Off(RookeryLanding.DoorOf(b)), 0.05f, $"{b.household.name}'s door is on no way");
        }
    }

    [Test]
    public void NoWayRunsIntoTheSeaOrOverADropAndTheyAreOfManyWidths()
    {
        foreach (var w in plan.ways.Where(w => w.kind != RookWay.Quay))
        {
            foreach (var q in w.line) Assert.Greater(q.y, 0.6f, w.name);
            if (w.kind != RookWay.Door) Assert.Less(w.Steepest, w.kind == RookWay.Stair ? 0.72f : 0.45f, w.name);
            if (w.kind is RookWay.Gallery or RookWay.Stair) Assert.Greater(w.Narrowest, 0.6f, w.name);
        }
        Assert.Greater(plan.ways.Where(w => w.kind != RookWay.Door).Select(w => Mathf.RoundToInt(w.Widest * 10f)).Distinct().Count(), 6);
    }

    [Test]
    public void EveryHomeHasWaterAGreenTheMarketAndTheLandingWithinAWalk()
    {
        var rows = new RookeryWalks(plan).Homes();
        foreach (var row in rows)
        {
            Assert.Less(row.water, 100f, $"{row.home}: water");
            Assert.Less(row.green, 260f, $"{row.home}: a green");
            Assert.Less(row.market, 300f, $"{row.home}: the market");
            Assert.Less(row.landing, 380f, $"{row.home}: the landing");
        }
    }

    [Test]
    public void EveryBuildingIsEnteredByARealDoorIntoAClearRoom()
    {
        foreach (var b in plan.buildings)
        {
            var r = Made(b);
            string name = $"{b.household.name} ({b.kit})";
            Assert.AreEqual(1, r.doors.Count, name);
            Assert.GreaterOrEqual(r.doors[0].high, KitRecipe.HeadRoom, name);
            Assert.AreEqual(b.kit == RookeryLandingKit.GannetHall ? 0 : b.kit is RookeryLandingKit.GalleryHouse or RookeryLandingKit.NestHut ? 1 : 2, r.Leaves.Count, $"{name}: only the hall stands open");
            foreach (var l in r.Leaves) Assert.GreaterOrEqual(l.opens, 75f, $"{name}: its door opens {l.opens:0} degrees, meeting {l.FirstHit(l.Near(r), 0f) ?? "nothing"}");
            foreach (var room in r.rooms)
            {
                Assert.IsTrue(KitShell.Reached(r, room), $"{name}: a room no threshold reaches");
                Assert.GreaterOrEqual(Mathf.Min(room.hi.x - room.lo.x, room.hi.z - room.lo.z), 0.6f, name);
                foreach (var g in r.grown)
                    foreach (var v in g.vertices)
                        Assert.IsFalse(v.x > room.lo.x && v.x < room.hi.x && v.z > room.lo.z && v.z < room.hi.z && v.y > room.lo.y + 0.12f && v.y < room.lo.y + KitRecipe.HeadRoom, $"{name}: {g.look} stands in its room at {v}");
            }
        }
    }

    [Test]
    public void NeitherTheCliffNorTheGroundStandsInARoom()
    {
        var ground = TestGrounds.Use(RookeryLanding.Key);
        var faces = settlement.pieces.Where(p => p.recipe.type == "the cliff").ToList();
        var said = new List<string>();
        foreach (var b in plan.buildings.Where(b => b.kit != RookeryLandingKit.NestHut))
        {
            float side = b.kit == RookeryLandingKit.GannetHall ? 2.1f : 0.75f, high = b.kit == RookeryLandingKit.GannetHall ? 6f : b.eaves - 0.5f;
            for (float x = side; x <= b.wide - side; x += 0.3f)
                for (float z = 1.3f; z < b.deep - 0.3f; z += 0.3f)
                {
                    var q = CottageDress.World(b, new Vector3(x, 0f, z));
                    if (ground.Height(q.x, q.z) > b.floor + 0.05f) said.Add($"the ground stands {ground.Height(q.x, q.z) - b.floor:0.0} m up in {b.household.name} at {x:0.0},{z:0.0}");
                }
            foreach (var (recipe, corner, _) in faces.Where(p => Vector2.Distance(new Vector2(p.corner.x, p.corner.z), b.at) < 40f))
                foreach (var g in recipe.grown.Where(g => g.shown != GrownShown.Plain))
                    foreach (var v in g.vertices)
                    {
                        var w = corner + v;
                        var d = new Vector2(w.x, w.z) - b.at;
                        float x = Vector2.Dot(d, b.Across), z = b.deep * 0.5f - Vector2.Dot(d, b.front);
                        if (Mathf.Abs(x) < b.wide * 0.5f - side && z > 1.2f && z < b.deep - 0.3f && w.y > b.floor + 0.1f && w.y < b.floor + high) said.Add($"the cliff stands in {b.household.name} at {x:0.0},{w.y - b.floor:0.0},{z:0.0}");
                    }
        }
        Assert.IsEmpty(said, string.Join("; ", said.Take(12)) + $" ({said.Count})");
    }

    [Test]
    public void EveryHomeIsFurnishedItsOwnWayAndEveryUpperRoomHasAStair()
    {
        var homes = plan.buildings.Where(b => b.kit == RookeryLandingKit.GalleryHouse).ToList();
        foreach (var b in homes) Assert.IsTrue(RookeryRooms.Households.ContainsKey(b.household.name), b.household.name);
        Assert.AreEqual(homes.Count, homes.Select(b => string.Join(",", Made(b).placed)).Distinct().Count(), "no two alike");
        foreach (var b in homes.Where(RookeryLandingKit.Tall))
        {
            int steps = Made(b).within.Count(s => s.shape == SolidShape.Box && Mathf.Abs(s.size.z - RookeryRooms.StairRun / 14f) < 0.02f && s.size.x > 0.8f);
            Assert.GreaterOrEqual(steps, 12, $"{b.household.name}: a stair to its upper room");
        }
    }

    [Test]
    public void NothingIsLeftLyingInAWayOrADoorway()
    {
        string[] lying = { RookeryLandingWorks.YardThing, RookeryLandingWorks.EggStall, RookeryLandingWorks.Lamp, "a drip cistern", "the weighing beam", "the rain basin", "the rope green", "the practice ledge", "the inn's fire" };
        foreach (var (recipe, corner, _) in settlement.pieces.Where(p => lying.Contains(p.recipe.type)))
        {
            Assert.Greater(plan.Off(corner), 0.02f, $"{recipe.type} at {corner} stands in {plan.Nearest(corner)}");
            foreach (var b in plan.buildings) Assert.Greater(Vector3.Distance(corner, RookeryLanding.DoorOf(b)), 0.8f, $"{recipe.type} stands in {b.household.name}'s doorway");
        }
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
        foreach (var group in RookeryLandingKit.Kinds.Select(k => (k, Of(k).Select(Made).ToList())).Concat(settlement.pieces.GroupBy(p => p.recipe.type).Select(g => (g.Key, g.Select(p => p.recipe).ToList()))))
        {
            var (whole, plain) = Count(group.Item2);
            TestContext.Out?.WriteLine($"{group.Item1}: {group.Item2.Count}, {whole} whole, {plain} plain");
            all += whole;
            far += plain;
        }
        TestContext.Out?.WriteLine($"the quarter: {all} whole, {far} plain");
        Assert.Less(far, all / 2);
        Assert.Less(all, 6000000);
    }

    [Test]
    public void TheSameQuarterIsMadeTwice()
    {
        var again = RookeryLanding.Settlement();
        Assert.AreEqual(settlement.pieces.Count, again.pieces.Count);
        for (int k = 0; k < again.pieces.Count; k += 41)
        {
            Assert.AreEqual(settlement.pieces[k].corner, again.pieces[k].corner);
            Assert.AreEqual(KindPicture.Fingerprint(KitMesh.Of(settlement.pieces[k].recipe)), KindPicture.Fingerprint(KitMesh.Of(again.pieces[k].recipe)));
        }
    }
}
