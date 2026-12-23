// The hulk landing, the city of lashed hulks' landing quarter (docs/design/studies/city-from-ground/quarters/hulks/): 25 to 45 dead ships of its six kinds, each with water enough under her and none on another or in a street; every door, deck and the lookout walked to from the finger where a boat ties up; nothing left lying in a walk or on a brow; every room entered by a real door that opens and clear; each hull at her own height and heel, her brows and deck planks still reaching on a swell's crest and in its trough; the grown skins with one normal a corner; the same twice; and its triangles counted, whole and plain.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HulkLandingTests
{
    static readonly HulkLandingPlan plan = HulkLanding.Plan;
    static readonly SettlementPlan settlement = TestGroundVillages.Plan(HulkLanding.Key);

    static IEnumerable<SettlementBuilding> Of(string kind) => plan.buildings.Where(b => b.kit == kind);

    static KitRecipe Made(SettlementBuilding b) => HulkLandingKit.Make(b);

    [Test]
    public void ItIsAQuarterOfItsSixKinds()
    {
        foreach (var kind in HulkLandingKit.Kinds) TestContext.Out?.WriteLine($"{kind}: {Of(kind).Count()}");
        Assert.That(plan.buildings.Count, Is.InRange(25, 45));
        foreach (var kind in HulkLandingKit.Kinds) Assert.IsNotEmpty(Of(kind), kind);
        Assert.AreEqual(1, Of(HulkLandingKit.Flagship).Count());
        Assert.AreEqual(plan.buildings.Count, plan.buildings.Select(b => b.household.name).Distinct().Count(), "each hull her own name");
    }

    [Test]
    public void NoHullLiesOnAnotherOrInAStreet() => Assert.IsEmpty(HulkLanding.Faults(plan), string.Join("; ", HulkLanding.Faults(plan)));

    [Test]
    public void EveryHullHasWaterEnoughAndTheHalfSunkLieOnTheBank()
    {
        foreach (var b in plan.buildings)
        {
            float shoalest = 99f, deepest = 0f;
            for (int i = -2; i <= 2; i++)
                for (int j = -2; j <= 2; j++)
                {
                    var at = b.at + b.Across * (b.wide * 0.24f * i) + b.front * (b.deep * 0.24f * j);
                    float deep = -HulkLandingGround.HeightAt(at.x, at.y);
                    (shoalest, deepest) = (Mathf.Min(shoalest, deep), Mathf.Max(deepest, deep));
                }
            if (b.kit == HulkLandingKit.HalfSunk) Assert.Less(shoalest, 2.2f, $"{b.household.name} would go down in {shoalest:0.0} m");
            else Assert.Greater(shoalest, b.kit == HulkLandingKit.Flagship ? CityPlans.FlagshipDepth : 1f, $"{b.household.name} has {shoalest:0.0} m under her");
        }
    }

    static float UpAt(HulkWay w, Vector2 p)
    {
        HulkLanding.Nearest(w.line, p, out float along);
        return HulkLandingWorks.Level(w, along);
    }

    static bool Joined(HulkWay a, HulkWay b)
    {
        float reach = a.half + b.half + 0.15f;
        foreach (var (p, q) in new[] { (a, b), (b, a) })
            for (float s = 0f, l = HulkLanding.LengthOf(p.line); s <= l + 0.2f; s += 0.25f)
            {
                var at = HulkLanding.Along(p.line, Mathf.Min(s, l), out _);
                var to = HulkLanding.Nearest(q.line, at, out _);
                if (Vector2.Distance(at, to) <= reach && Mathf.Abs(HulkLandingWorks.Level(p, Mathf.Min(s, l)) - UpAt(q, to)) < 0.75f) return true;
            }
        return false;
    }

    [Test]
    public void EveryDoorEveryDeckAndTheMarketAreWalkedToFromTheFinger()
    {
        var reached = new HashSet<HulkWay> { plan.Way(HulkLanding.FingerName) };
        var edge = new Queue<HulkWay>(reached);
        while (edge.Count > 0)
        {
            var from = edge.Dequeue();
            foreach (var w in plan.ways.Where(w => !reached.Contains(w) && Joined(from, w)).ToList())
            {
                reached.Add(w);
                edge.Enqueue(w);
            }
        }
        Assert.IsEmpty(plan.ways.Where(w => !reached.Contains(w)).Select(w => w.name));
        foreach (var b in plan.buildings.Where(b => b.kit != HulkLandingKit.Flagship)) Assert.IsNotNull(plan.Way($"{b.household.name}'s brow"), $"{b.household.name}'s door is on no way");
        Assert.IsNotNull(plan.Way($"{HulkLanding.Flag}'s deck"));
        Assert.Greater(plan.ways.Where(w => w.Afloat).Select(w => w.half).Distinct().Count(), 6, "streets of many widths");
    }

    [Test]
    public void EveryHullRidesAtHerOwnHeightAndHeel()
    {
        var heels = new List<float>();
        foreach (var b in plan.buildings)
        {
            var s = HulkLanding.Stand(b, HulkSwell.Calm);
            float tilt = Vector3.Angle(s.turn * Vector3.up, Vector3.up);
            Assert.Less(tilt, b.kit == HulkLandingKit.HalfSunk ? 5f : 2.6f, b.household.name);
            heels.Add(Mathf.Round(tilt * 100f) * 0.01f + b.floor);
        }
        Assert.Greater(heels.Distinct().Count(), plan.buildings.Count - 4);
        Assert.Greater(plan.buildings.Count(b => b.kit is HulkLandingKit.Broadside or HulkLandingKit.HighStern && Vector3.Angle(HulkLanding.Stand(b, HulkSwell.Calm).turn * Vector3.up, Vector3.up) > 1f), 12);
    }

    [Test]
    public void TheBrowsAndDeckPlanksReachOnACrestAndInATrough()
    {
        foreach (var key in new[] { HulkLanding.Key, HulkLanding.Crest, HulkLanding.Trough })
        {
            var swell = HulkLanding.SwellOf(key);
            foreach (var w in plan.ways.Where(w => w.kind == HulkWayKind.Door))
            {
                var (door, street) = HulkLandingWorks.BrowEnds(plan, w, swell);
                float run = new Vector2(door.x - street.x, door.z - street.z).magnitude, rise = Mathf.Abs(door.y - street.y);
                Assert.Less(rise, Mathf.Max(0.62f, 0.45f * run), $"{key}: {w.name} rises {rise:0.00} m over {run:0.0} m");
            }
            foreach (var (from, to, _) in plan.spans)
            {
                Vector3 a = HulkLanding.Gate(plan, from, swell), b = HulkLanding.Gate(plan, to, swell);
                float run = new Vector2(a.x - b.x, a.z - b.z).magnitude, rise = Mathf.Abs(a.y - b.y);
                Assert.Less(run, 15f, $"{from.hull} to {to.hull}");
                Assert.Less(rise, Mathf.Max(1.05f, 0.4f * run), $"{key}: the plank from {from.hull} to {to.hull} rises {rise:0.00} m over {run:0.0} m");
            }
        }
        float on = HulkLanding.Stand(plan.Hull("the lasher's hull"), HulkLanding.SwellOf(HulkLanding.Crest)).corner.y, under = HulkLanding.Stand(plan.Hull("the lasher's hull"), HulkLanding.SwellOf(HulkLanding.Trough)).corner.y;
        Assert.Greater(on - under, 0.6f, "the whole street rises on the crest");
    }

    [Test]
    public void NothingIsLeftLyingInAWalkOrOnABrow()
    {
        foreach (var (recipe, corner, _) in settlement.pieces.Where(p => HulkLandingWorks.Lying.Contains(p.recipe.type)))
        {
            var at = new Vector2(corner.x, corner.z);
            Assert.Greater(plan.OffClear(at), 0.1f, $"{recipe.type} at {at} stands in a walk");
            Assert.Less(plan.OffDeck(at), 0f, $"{recipe.type} at {at} stands on no street");
            foreach (var b in plan.buildings.Where(b => b.kit != HulkLandingKit.Flagship)) Assert.Greater(Vector2.Distance(at, HulkLanding.DoorOf(b)), 0.8f, $"{recipe.type} stands in {b.household.name}'s doorway");
        }
    }

    static bool Holds(KitRoom room, Vector3 v) => v.x > room.lo.x && v.x < room.hi.x && v.z > room.lo.z && v.z < room.hi.z && v.y > room.lo.y + 0.12f && v.y < room.lo.y + KitRecipe.HeadRoom;

    [Test]
    public void EveryBuildingIsEnteredByARealDoorIntoAClearRoom([ValueSource(typeof(HulkLandingKit), nameof(HulkLandingKit.Kinds))] string kind)
    {
        foreach (var b in Of(kind))
        {
            var r = Made(b);
            string name = $"{b.household.name} ({b.kit})";
            Assert.AreEqual(1, r.doors.Count, name);
            Assert.GreaterOrEqual(r.doors[0].high, KitRecipe.HeadRoom, name);
            Assert.AreEqual(HulkLandingKit.DoorAt(b).x, r.doors[0].at.x, 0.05f, name);
            Assert.AreEqual(b.kit == HulkLandingKit.Flagship ? 2 : 1, r.Leaves.Count, name);
            foreach (var l in r.Leaves) Assert.GreaterOrEqual(l.opens, 75f, $"{name}: its door opens {l.opens:0} degrees, meeting {l.FirstHit(l.Near(r), 0f) ?? "nothing shut"}; {l.FirstHit(l.Near(r), 60f)}");
            foreach (var room in r.rooms)
            {
                Assert.IsTrue(KitShell.Reached(r, room), $"{name}: a room no threshold reaches");
                Assert.GreaterOrEqual(Mathf.Min(room.hi.x - room.lo.x, room.hi.z - room.lo.z), 0.6f, name);
                foreach (var g in r.grown)
                    foreach (var v in g.vertices) Assert.IsFalse(Holds(room, v), $"{name}: {g.look} stands in its room at {v}");
                foreach (var s in r.near.Concat(r.within))
                    foreach (var v in s.Points()) Assert.IsFalse(Holds(room, v), $"{name}: a {s.look} {s.shape} stands in its room at {v}");
            }
        }
    }

    [Test]
    public void AHullsSkinFacesOutAndIsCutAtHerDoor()
    {
        var b = Of(HulkLandingKit.Broadside).First();
        var h = HulkLandingKit.FormOf(b);
        foreach (float hand in new[] { -1f, 1f })
            for (float s = 1f; s < h.length; s += 2f) Assert.Greater(Vector3.Dot(h.Out(s, 2f, hand), h.abeam * hand), 0f, $"at {s} on {hand}");
        var r = Made(b);
        foreach (var g in r.grown)
        {
            Assert.AreEqual(g.vertices.Count, g.normals.Count, g.look);
            foreach (int i in g.triangles) Assert.Less(i, g.vertices.Count);
        }
        var door = r.doors[0];
        foreach (var g in r.grown.Where(g => g.shown == GrownShown.Whole && !g.within))
            for (int i = 0; i < g.triangles.Count; i += 3)
            {
                var mid = (g.vertices[g.triangles[i]] + g.vertices[g.triangles[i + 1]] + g.vertices[g.triangles[i + 2]]) / 3f;
                Assert.IsFalse(Mathf.Abs(mid.x - door.at.x) < door.wide * 0.4f && mid.y > 0.15f && mid.y < door.high - 0.15f && mid.z > door.at.z - 0.3f && mid.z < door.at.z + 0.5f, $"{g.look} across the doorway at {mid}");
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
        foreach (var (what, count, some) in HulkLandingKit.Kinds.Select(k => (k, Of(k).Count(), Of(k).Select(Made))).Concat(settlement.pieces.GroupBy(p => p.recipe.type.StartsWith("a raft") ? "a street's raft" : p.recipe.type).Select(k => (k.Key, k.Count(), k.Select(p => p.recipe)))))
        {
            var (whole, plain) = Count(some);
            TestContext.Out?.WriteLine($"{what}: {count}, {whole} whole, {plain} plain");
            all += whole;
            far += plain;
        }
        TestContext.Out?.WriteLine($"the quarter: {all} whole, {far} plain");
        Assert.Less(far, all / 2);
        Assert.Less(all, 4000000);
    }

    [Test]
    public void TheSameQuarterIsMadeTwice()
    {
        var again = HulkLanding.Settlement(HulkLanding.Key);
        Assert.AreEqual(settlement.pieces.Count, again.pieces.Count);
        for (int k = 0; k < again.pieces.Count; k += 29)
        {
            Assert.AreEqual(settlement.pieces[k].corner, again.pieces[k].corner);
            Assert.AreEqual(KindPicture.Fingerprint(KitMesh.Of(settlement.pieces[k].recipe)), KindPicture.Fingerprint(KitMesh.Of(again.pieces[k].recipe)));
        }
    }

    static IEnumerable<SettlementBuilding> Companioned => plan.buildings.Where(b => b.kit is HulkLandingKit.Broadside or HulkLandingKit.HighStern or HulkLandingKit.Loft);

    static List<(Vector3 a, Vector3 b, Vector3 c)> Faces(KitRecipe r, Func<GrownSkin, bool> of)
    {
        var all = new List<(Vector3, Vector3, Vector3)>();
        foreach (var g in r.grown.Where(of))
            for (int i = 0; i < g.triangles.Count; i += 3) all.Add((g.vertices[g.triangles[i]], g.vertices[g.triangles[i + 1]], g.vertices[g.triangles[i + 2]]));
        return all;
    }

    static bool Meets((Vector3 a, Vector3 b, Vector3 c) t, Vector3 from, Vector3 way, float reach)
    {
        Vector3 u = t.b - t.a, v = t.c - t.a, p = Vector3.Cross(way, v);
        float d = Vector3.Dot(u, p);
        if (Mathf.Abs(d) < 1e-9f) return false;
        var s = from - t.a;
        float x = Vector3.Dot(s, p) / d;
        if (x < -1e-4f || x > 1.0001f) return false;
        var q = Vector3.Cross(s, u);
        float y = Vector3.Dot(way, q) / d;
        if (y < -1e-4f || x + y > 1.0001f) return false;
        float at = Vector3.Dot(v, q) / d;
        return at > 0f && at < reach;
    }

    static (Vector3 foot, Vector3 head) StairOf(SettlementBuilding b)
    {
        if (b.kit != HulkLandingKit.Loft) return HulkHomes.StairOf(b, HulkLandingKit.FormOf(b));
        var (x, foot, up) = HulkHomes.LoftStair;
        return (new Vector3(x, 0f, foot), new Vector3(x, up, foot + 0.72f * up));
    }

    [Test]
    public void EveryShipsUpperRoomIsClimbedToByAStairWithHeadroom()
    {
        var struck = new List<string>();
        foreach (var b in Companioned)
        {
            var (foot, head) = StairOf(b);
            var faces = Faces(Made(b), g => g.shown != GrownShown.Plain);
            Assert.Greater(head.y - foot.y, 2.2f, b.household.name);
            var way = new Vector3(head.x - foot.x, 0f, head.z - foot.z).normalized;
            for (int k = 0; k <= 9; k++)
            {
                float t = k / 7f;
                var at = t <= 1f ? Vector3.Lerp(foot, head, t) : head + way * (0.25f * (k - 7));
                var near = faces.Where(f => Vector3.Distance(f.a, at) < 5f).ToList();
                foreach (float side in new[] { -0.2f, 0f, 0.2f })
                {
                    var from = at + Vector3.Cross(Vector3.up, way) * side + Vector3.up * 0.24f;
                    if (near.Any(f => Meets(f, from, Vector3.up, 1.5f))) struck.Add($"{b.household.name}: something hangs over her stair {t:0.0} of the way up");
                }
            }
        }
        Assert.IsEmpty(struck.Distinct(), string.Join("; ", struck.Distinct()));
    }

    [Test]
    public void NoSlitOfDaylightShowsInARoom()
    {
        var open = new List<string>();
        foreach (var b in plan.buildings.Where(b => b.kit is not (HulkLandingKit.HalfSunk or HulkLandingKit.Loft)))
        {
            var r = Made(b);
            var h = HulkLandingKit.FormOf(b);
            var door = r.doors[0];
            var room = r.rooms[0];
            var eyes = new List<Vector3> { new((room.lo.x + room.hi.x) * 0.5f, 1.55f, (room.lo.z + room.hi.z) * 0.5f) };
            if (b.kit is HulkLandingKit.HighStern or HulkLandingKit.Broadside)
            {
                var head = StairOf(b).head;
                eyes.Add(head + Vector3.up * 1.4f + (b.kit == HulkLandingKit.HighStern ? new Vector3((b.wide * 0.5f - head.x) * 0.8f, 0f, -0.6f) : new Vector3(0f, 0f, 0.35f)));
            }
            var shell = Faces(r, g => g.shown != GrownShown.Plain);
            foreach (var eye in eyes)
            {
                int slits = 0;
                Vector3 seen = default;
                const int rays = 700;
                for (int k = 0; k < rays; k++)
                {
                    float y = 1f - 2f * (k + 0.5f) / rays, w = Mathf.Sqrt(1f - y * y), a = 2.399963f * k;
                    var way = new Vector3(w * Mathf.Cos(a), y, w * Mathf.Sin(a));
                    var out_ = Mathf.Abs(way.z) < 1e-4f ? default : eye + way * ((door.at.z - eye.z) / way.z);
                    if (eye.y < 2.2f && way.z * (door.at.z - eye.z) > 0f && Mathf.Abs(out_.x - door.at.x) < door.wide * 0.5f + 0.3f && out_.y > -0.4f && out_.y < 2.6f) continue;
                    if (shell.Any(f => Meets(f, eye, way, 14f))) continue;
                    slits++;
                    seen = way;
                }
                if (slits > 0) open.Add($"{b.household.name} from {eye}: {slits} rays get out, one by {seen}");
            }
        }
        Assert.IsEmpty(open, string.Join("; ", open));
    }

    [Test]
    public void EveryoneLivesInTheirOwnWay()
    {
        var lived = plan.buildings.Where(b => b.kit is HulkLandingKit.Broadside or HulkLandingKit.HighStern or HulkLandingKit.HalfSunk).Select(b => b.household.name).ToList();
        Assert.That(HulkHomes.Named, Is.EquivalentTo(lived));
        var ways = lived.Select(n => HulkHomes.Of(n)).ToList();
        Assert.AreEqual(ways.Count, ways.Select(w => w.trade).Distinct().Count(), "each its own trade's things");
        Assert.AreEqual(ways.Count, ways.Select(w => (w.paint, w.hearth, w.table, w.bed, w.order, w.upper, w.trade)).Distinct().Count());
        Assert.Greater(ways.Select(w => (w.paint, w.hearth, w.table, w.bed, w.upper)).Distinct().Count(), ways.Count - 4, "even with their trades set aside");
    }

    [Test]
    public void ItWorksAsATown()
    {
        var town = new HulkTown(plan);
        Assert.That(HulkTown.Homes, Is.EquivalentTo(HulkHomes.Named));
        foreach (var w in town.Walks())
        {
            Assert.Less(w.water, 100f, $"{w.home} carries water {w.water:0} m");
            Assert.Less(w.raft, 100f, $"{w.home} is {w.raft:0} m from a children's raft");
            Assert.Less(w.market, 160f, $"{w.home} is {w.market:0} m from the market");
            Assert.Less(w.work, 200f, $"{w.home} is {w.work:0} m from its work");
        }
        Assert.Less(HulkTown.Homes.Count(h => HulkTown.Of(h).work == "home"), HulkTown.Homes.Count() / 3f, "fewer than a third work at home");
        Assert.Less(town.Light(w => w.kind == HulkWayKind.Street || w.name == HulkLanding.QuayName, 7.5f).farthest, 8f, "the main street is lit from lamp to lamp");
        Assert.Greater(town.Light(w => w.Afloat && w.name != "the island causeway", 12.5f).lit, 0.95f);
        Assert.Greater(town.Seen().sail, 0.75f, "the flagship's mark sail is seen from most of the ways");
        var worth = new[] { HulkLanding.FingerName, "the pickers' planks", "the fire float", "the island causeway", HulkLanding.SwingRaft, HulkLanding.PoolRaft, HulkLanding.NorthRaft };
        Assert.IsEmpty(town.DeadEnds().Where(e => !worth.Any(e.StartsWith)), "a way ends at nothing");
        var noon = town.Flow("noon");
        int Most(string way) => noon.Where(f => town.on[f.Key.Item1].name == way).Select(f => f.Value).DefaultIfEmpty().Max();
        Assert.Greater(Most(HulkLanding.StreetName), Most(HulkLanding.SqueezeName), "the main street is the way most go");
        Assert.Greater(Most(HulkLanding.StreetName), Most(HulkLanding.LowName));
    }

    [Test]
    public void SharedThingsStandClearOfEachOtherOnTheirOwnWays()
    {
        foreach (var o in plan.places)
        {
            Assert.Less(SettlementSums.Nearest(plan.Way(o.way).line, o.at, out _), plan.Way(o.way).half, $"{o.kind} at {o.at} stands off {o.way}");
            foreach (var other in plan.places)
                if (other.at != o.at) Assert.Greater(Vector2.Distance(o.at, other.at), 0.8f * Mathf.Max(o.room, other.room), $"{o.kind} at {o.at} and {other.kind} at {other.at}");
        }
    }
}
