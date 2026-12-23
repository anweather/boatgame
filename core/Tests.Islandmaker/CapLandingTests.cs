// The cap landing, the mushroom town's landing quarter (docs/design/studies/city-from-ground/quarters/cap/): 25 to 45 buildings of its five kinds on dry ground, none on another, in a way or against a great cap's stem; every door on a way and every way walked to from the quay but by no cliff; its bridges clear of every cap and roof and no steeper than a walk; nothing left lying in a way or a doorway; every room entered by a real door and clear; the grown skins facing outward; the same twice; and its triangles counted, whole and plain.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CapLandingTests
{
    static readonly CapLandingPlan plan = CapLanding.Plan;
    static readonly SettlementPlan settlement = TestGroundVillages.Plan(CapLanding.Key);

    static float Ground(float x, float z) => CapLandingGround.HeightAt(x, z);

    static float Ground(Vector2 p) => Ground(p.x, p.y);

    static KitRecipe Made(SettlementBuilding b) => CapLandingKit.Make(b, CottageDress.Below(b, Ground));

    static IEnumerable<SettlementBuilding> Of(string kind) => plan.buildings.Where(b => b.kit == kind);

    [Test]
    public void ItIsAQuarterOfItsFiveKinds()
    {
        foreach (var kind in CapLandingKit.Kinds) TestContext.Out?.WriteLine($"{kind}: {Of(kind).Count()}");
        Assert.That(plan.buildings.Count, Is.InRange(25, 45));
        foreach (var kind in CapLandingKit.Kinds) Assert.IsNotEmpty(Of(kind), kind);
        Assert.AreEqual(1, Of(CapLandingKit.QueenHall).Count());
        Assert.AreEqual(plan.buildings.Count, plan.buildings.Select(b => b.household.name).Distinct().Count(), "each building its own name");
    }

    [Test]
    public void NothingStandsOnAnotherInAWayOrAgainstAStem() => Assert.IsEmpty(CapLanding.Faults(plan), string.Join("; ", CapLanding.Faults(plan)));

    [Test]
    public void EveryBuildingStandsOnDryGroundOnItsOwnFooting()
    {
        foreach (var b in plan.buildings)
        {
            Assert.Greater(b.floor, 1.2f, b.household.name);
            var below = CottageDress.Below(b, Ground);
            var r = Made(b);
            float deepest = r.near.Min(s => { s.Bounds(out var lo, out _); return lo.y; });
            for (int k = 0; k < 24; k++)
            {
                float a = 2f * Mathf.PI * k / 24f, wide = b.kit == CapLandingKit.QueenHall ? 10f : b.wide * 0.5f - 0.9f, deep = b.kit == CapLandingKit.QueenHall ? 10f : b.deep * 0.5f - 0.9f;
                Assert.LessOrEqual(deepest, below(new Vector2(b.wide * 0.5f + Mathf.Cos(a) * wide, b.deep * 0.5f + Mathf.Sin(a) * deep)) + 0.02f, $"{b.household.name}: its footing hangs over the ground");
            }
        }
    }

    [Test]
    public void EveryDoorAndEveryWayIsWalkedToFromTheQuay()
    {
        var reached = new HashSet<int> { plan.ways.FindIndex(w => w.name == CapLanding.QuayName) };
        for (bool more = true; more;)
        {
            more = false;
            for (int i = 0; i < plan.ways.Count; i++)
            {
                if (reached.Contains(i) || !reached.Any(k => Between(plan.ways[k].line, plan.ways[i].line) <= plan.ways[k].half + plan.ways[i].half + 0.1f)) continue;
                more = reached.Add(i);
            }
        }
        Assert.IsEmpty(plan.ways.Where((_, i) => !reached.Contains(i)).Select(w => w.name));
        foreach (var b in plan.buildings) Assert.Less(plan.Off(CapLanding.DoorOf(b)), 0.01f, $"{b.household.name}'s door is on no way");
    }

    static float Between(Vector2[] a, Vector2[] b)
    {
        float best = float.MaxValue;
        for (float s = 0f; s <= CapLanding.LengthOf(a); s += 0.25f) best = Mathf.Min(best, SettlementSums.Nearest(b, CapLanding.At(a, s, out _), out _));
        return Mathf.Min(best, SettlementSums.Nearest(a, b[0], out _), SettlementSums.Nearest(a, b[^1], out _));
    }

    [Test]
    public void NoWayRunsIntoTheWaterOrOffACliffAndTheMainStreetIsAnEasyClimb()
    {
        foreach (var w in plan.ways.Where(w => w.kind != CapWay.Quay))
        {
            for (float s = 0f; s <= CapLanding.LengthOf(w.line); s += 0.5f) Assert.Greater(Ground(CapLanding.At(w.line, s, out _)), 0.15f, $"{w.name} at {s:0} m");
            if (w.kind == CapWay.Door) continue;
            float worst = CapLanding.Steepest(w.line, out var where);
            Assert.Less(worst, w.kind == CapWay.Street ? 0.22f : 0.5f, $"{w.name} climbs 1 in {1f / worst:0.0} at {where}, steps or no");
        }
        Assert.Greater(plan.ways.Where(w => w.kind != CapWay.Door).Select(w => w.half).Distinct().Count(), 5, "ways of many widths");
    }

    [Test]
    public void EveryBridgeRunsClearOfTheCapsAndRoofsAndIsNoSteeperThanAWalk()
    {
        var caps = settlement.pieces.Where(p => p.recipe.canopies.Count > 0).SelectMany(p => p.recipe.canopies.Select(c => (p.recipe.type, at: p.corner + c.at, c.reach))).ToList();
        foreach (var s in plan.spans)
        {
            var to = s.b - s.a;
            Assert.Less(Mathf.Abs(to.y) / new Vector2(to.x, to.z).magnitude, 0.34f, $"{s.from} to {s.to}");
            float sag = 0.042f * to.magnitude;
            for (float t = 0.02f; t < 0.99f; t += 0.02f)
            {
                var p = s.a + to * t - Vector3.up * (4f * sag * t * (1f - t));
                foreach (var (type, at, reach) in caps)
                {
                    float off = new Vector2(p.x - at.x, p.z - at.z).magnitude;
                    if (off > reach * 0.97f) continue;
                    float roof = at.y + 0.75f * reach * Mathf.Sqrt(1f - off * off / (reach * reach)), under = at.y - 0.2f * reach;
                    Assert.IsTrue(p.y > roof - 0.2f * reach || p.y + 2f < under + 1.2f, $"the bridge from {s.from} to {s.to} runs through {type} at {p}");
                }
                foreach (var b in plan.buildings.Where(b => b.kit != CapLandingKit.QueenHall))
                    if (CapLanding.OffPlot(b, new Vector2(p.x, p.z)) < 1.2f) Assert.Greater(p.y, b.floor + b.eaves + b.rise + 0.3f, $"the bridge from {s.from} to {s.to} meets {b.household.name}'s roof");
            }
        }
    }

    [Test]
    public void NothingIsLeftLyingInAWayOrADoorway()
    {
        string[] lying = { "a yard thing", "spore stall", "a moss lamp", "a ring stone", "a street stone", "the drip basin", "a market cap" };
        foreach (var (recipe, corner, _) in settlement.pieces.Where(p => lying.Contains(p.recipe.type)))
        {
            var at = new Vector2(corner.x, corner.z);
            Assert.Greater(plan.Off(at), 0.02f, $"{recipe.type} at {at} stands in a way");
            foreach (var b in plan.buildings) Assert.Greater(Vector2.Distance(at, CapLanding.DoorOf(b)), 0.7f, $"{recipe.type} stands in {b.household.name}'s doorway");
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
            var door = CottageDress.World(b, new Vector3(r.doors[0].at.x, 0f, 0f));
            Assert.Less(Vector2.Distance(new Vector2(door.x, door.z), CapLanding.DoorOf(b)), 0.1f, name);
            Assert.AreEqual(b.kit == CapLandingKit.QueenHall ? 0 : 1, r.Leaves.Count, $"{name}: only the queen's hall stands open");
            foreach (var l in r.Leaves) Assert.GreaterOrEqual(l.opens, 75f, $"{name}: its door opens {l.opens:0} degrees, meeting {l.FirstHit(l.Near(r), 0f) ?? "nothing"}");
            foreach (var room in r.rooms)
            {
                Assert.IsTrue(KitShell.Reached(r, room), $"{name}: a room no threshold reaches");
                Assert.GreaterOrEqual(Mathf.Min(room.hi.x - room.lo.x, room.hi.z - room.lo.z), 0.6f, name);
                foreach (var g in r.grown)
                    foreach (var v in g.vertices)
                        Assert.IsFalse(v.x > room.lo.x && v.x < room.hi.x && v.z > room.lo.z && v.z < room.hi.z && v.y > room.lo.y + 0.1f && v.y < room.lo.y + KitRecipe.HeadRoom, $"{name}: {g.look} stands in its room at {v}");
            }
        }
    }

    [Test]
    public void AGrownSkinFacesOutwardWithOneNormalACorner()
    {
        var r = new KitRecipe("test", "a cap", BuildingRole.Street, true, 1f, 1f, 1);
        CapGrowth.Cap(new Grown(r), new CapForm { reach = 3f, high = 2f, inner = 0.3f, number = 4, sides = 20, rings = 8 });
        var middle = new Vector3(0f, 0.9f, 0f);
        foreach (var g in r.grown)
        {
            Assert.AreEqual(g.vertices.Count, g.normals.Count);
            for (int i = 0; i < g.triangles.Count; i += 3)
            {
                Vector3 a = g.vertices[g.triangles[i]], b = g.vertices[g.triangles[i + 1]], c = g.vertices[g.triangles[i + 2]];
                var face = Vector3.Cross(b - a, c - a);
                Assert.Greater(Vector3.Dot(face, g.normals[g.triangles[i]] + g.normals[g.triangles[i + 1]] + g.normals[g.triangles[i + 2]]), 0f);
                if (a.y > 0.2f && g.look != CityLooks.CapGill) Assert.Greater(Vector3.Dot(face, (a + b + c) / 3f - middle), 0f, "the skin over the cap faces out");
            }
        }
        var laid = KitMesh.Of(r);
        Assert.AreEqual(r.grown.Sum(g => g.triangles.Count / 3), laid.Triangles);
        var mirrored = new KitMesh();
        mirrored.Add(r, Vector3.zero, Quaternion.identity, true);
        Assert.AreEqual(laid.Triangles, mirrored.Triangles);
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
        foreach (var kind in CapLandingKit.Kinds)
        {
            var (whole, plain) = Count(Of(kind).Select(Made));
            TestContext.Out?.WriteLine($"{kind}: {Of(kind).Count()}, {whole} whole, {plain} plain");
            all += whole;
            far += plain;
        }
        foreach (var kind in settlement.pieces.GroupBy(p => p.recipe.type.StartsWith("the bridge") ? "a bridge" : plan.caps.Any(c => c.name == p.recipe.type) ? "a great cap" : p.recipe.type))
        {
            var (whole, plain) = Count(kind.Select(p => p.recipe));
            TestContext.Out?.WriteLine($"{kind.Key}: {kind.Count()}, {whole} whole, {plain} plain");
            all += whole;
            far += plain;
        }
        TestContext.Out?.WriteLine($"the quarter: {all} whole, {far} plain");
        Assert.Less(far, all / 2);
        int rooms = plan.buildings.Sum(b => Made(b).grown.Where(g => g.within).Sum(g => g.triangles.Count / 3));
        TestContext.Out?.WriteLine($"of them in its rooms, drawn only near: {rooms}");
        Assert.Less(all - rooms, 5000000);
    }

    [Test]
    public void TheSameQuarterIsMadeTwice()
    {
        var again = CapLanding.Settlement();
        Assert.AreEqual(settlement.pieces.Count, again.pieces.Count);
        for (int k = 0; k < again.pieces.Count; k += 37)
        {
            Assert.AreEqual(settlement.pieces[k].corner, again.pieces[k].corner);
            Assert.AreEqual(KindPicture.Fingerprint(KitMesh.Of(settlement.pieces[k].recipe)), KindPicture.Fingerprint(KitMesh.Of(again.pieces[k].recipe)));
        }
    }
}
