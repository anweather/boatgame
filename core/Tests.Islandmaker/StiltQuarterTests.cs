// The stilt city's landing quarter (docs/design/studies/city-from-ground/quarters/stilt/plan.md) held to its own rules, at high and at low water: 25 to 65 buildings of its six kinds and the town's six (StiltTownKit), none in another or in a way; every way walked to from the quay with no step a walker cannot take, every way with a place at each end; every building's door on its own way, by a step, a flight or a gangplank; every kind entered by a real door that swings clear into a clear room; nothing laid on a way's walked middle or before a door; every stilt in the mud; the tide moving only what floats; and its triangles counted whole and plain.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class StiltQuarterTests
{
    static readonly string[] Keys = { StiltQuarter.Key, StiltQuarter.LowKey };

    static readonly string[] Kinds = StiltQuarterKit.Kinds.Concat(StiltTownKit.Kinds).ToArray();

    static KitRecipe Made(SettlementBuilding b) => SettlementKinds.Make(b, CottageDress.Below(b, StiltGround.HeightAt));

    static string Named(SettlementBuilding b) => $"{b.household.name} ({b.kit}, {b.wide:0.0} x {b.deep:0.0})";

    static Vector3 Door(SettlementBuilding b, KitRecipe r, float out_)
    {
        float x = r.doors[0].at.x;
        return CottageDress.World(b, new Vector3(b.mirrored ? b.wide - x : x, 0f, -out_));
    }

    [Test]
    public void ItIsAQuarterOfTwelveKindsWithAHouseholdInEveryHome()
    {
        var plan = StiltGround.Plan;
        Assert.That(plan.buildings.Count, Is.InRange(25, 65));
        foreach (var kind in Kinds) Assert.IsTrue(plan.buildings.Any(b => b.building.kit == kind), kind);
        Assert.AreEqual(1, plan.buildings.Count(b => b.building.kit == StiltQuarterKit.Temple));
        Assert.AreEqual(1, plan.buildings.Count(b => b.building.kit == StiltQuarterKit.WaterMarket));
        Assert.AreEqual(plan.buildings.Count, plan.buildings.Select(b => b.building.household.name).Distinct().Count(), "every building has its own name");
        foreach (var (b, _, people) in plan.buildings) Assert.AreEqual(b.kit is StiltQuarterKit.House or StiltQuarterKit.Raft or StiltQuarterKit.Shop or StiltTownKit.LongHouse, people > 0, Named(b));
        TestContext.Out?.WriteLine($"{plan.buildings.Count} buildings, {plan.People} people");
    }

    [Test]
    public void NoBuildingStandsInAnotherOrInAWay([ValueSource(nameof(Keys))] string key) => Assert.IsEmpty(StiltQuarter.Clashes((key == StiltQuarter.Key ? StiltGround.Plan : StiltGround.PlanLow)));

    [Test]
    public void EveryWayIsWalkedToFromTheQuayAndEndsAtAPlace()
    {
        var plan = StiltGround.Plan;
        static bool Meet(StiltWay a, StiltWay b)
        {
            for (float s = 0f; s <= a.Length; s += 0.25f)
            {
                var (at, _, level) = a.At(s);
                if (b.Nearest(at, out float t) <= b.half && Mathf.Abs(b.At(t).level - level) <= 0.22f) return true;
            }
            return false;
        }
        var reached = new HashSet<StiltWay> { plan.Way(StiltQuarter.Quay) };
        for (bool more = true; more;)
        {
            more = false;
            foreach (var w in plan.ways)
                if (!reached.Contains(w) && reached.Any(o => Meet(w, o) || Meet(o, w))) more = reached.Add(w);
        }
        Assert.IsEmpty(plan.ways.Where(w => !reached.Contains(w)).Select(w => w.name), "ways no one can walk to");
        foreach (var w in plan.ways)
        {
            for (float s = 0f; s < w.Length - 0.3f; s += 0.3f) Assert.LessOrEqual(Mathf.Abs(w.At(s + 0.3f).level - w.At(s).level), 0.2f, $"{w.name} at {s:0.0} m");
            foreach (float end in new[] { 0f, w.Length })
            {
                var at = w.At(end).at;
                bool place = plan.ways.Any(o => o != w && o.Nearest(at, out _) < o.half + 0.05f) || plan.buildings.Any(b => Vector2.Distance(b.building.at, at) < b.building.deep * 0.5f + 1.2f);
                bool water = w.name is StiltQuarter.Jetty or StiltQuarter.Stage || w.name == StiltQuarter.GardenWalk && Vector2.Distance(at, StiltQuarter.Gardens) < 12f;
                Assert.IsTrue(place || water, $"{w.name} ends nowhere at ({at.x:0}, {at.y:0})");
            }
        }
    }

    [Test]
    public void EveryDoorOpensOnItsOwnWay([ValueSource(nameof(Keys))] string key)
    {
        var plan = (key == StiltQuarter.Key ? StiltGround.Plan : StiltGround.PlanLow);
        foreach (var (b, way, _) in plan.buildings)
        {
            var at = Door(b, Made(b), b.kit == StiltQuarterKit.Raft ? StiltQuarter.RaftOff : 0f);
            var w = plan.Way(way);
            Assert.LessOrEqual(w.Nearest(new Vector2(at.x, at.z), out float s), w.half + 0.45f, $"{Named(b)}: its door is off {way}");
            float up = b.floor - w.At(s).level;
            Assert.That(up, Is.InRange(b.kit == StiltQuarterKit.Raft ? -1.3f : -0.05f, b.kit == StiltQuarterKit.Temple ? 1.65f : 0.8f), $"{Named(b)}: {up:0.00} m over {way}");
        }
    }

    [Test]
    public void EveryKindIsEnteredByARealDoorIntoAClearRoom([ValueSource(nameof(Kinds))] string kind)
    {
        foreach (var (b, _, _) in StiltGround.Plan.buildings.Where(b => b.building.kit == kind))
        {
            var r = Made(b);
            Assert.AreEqual(1, r.doors.Count, Named(b));
            Assert.GreaterOrEqual(r.doors[0].high, kind == StiltQuarterKit.Raft ? 1.8f : KitRecipe.HeadRoom, Named(b));
            Assert.Greater(r.rooms.Count, 0, Named(b));
            foreach (var room in r.rooms) Assert.IsTrue(KitShell.Reached(r, room), $"{Named(b)}: a room no threshold reaches");
            bool hung = kind is StiltQuarterKit.House or StiltQuarterKit.Store or StiltQuarterKit.Shop or StiltTownKit.Smokehouse or StiltTownKit.LongHouse;
            if (hung) Assert.Greater(r.Leaves.Count, 0, Named(b));
            foreach (var l in r.Leaves) Assert.GreaterOrEqual(l.opens, 80f, $"{Named(b)}: its door opens {l.opens:0} degrees, shut it meets {l.FirstHit(l.Near(r), 0f) ?? "nothing"}, clear to {l.ClearTo(r):0}");
            var drawn = KitRoomTests.Drawn(r, KitRoomTests.Leaves.Open);
            float head = kind == StiltQuarterKit.Raft ? 1.6f : KitRecipe.HeadRoom, s = kind == StiltQuarterKit.Raft ? 0f : KitRecipe.Body;
            foreach (var q in r.rooms) Assert.IsNull(KitRoomTests.FirstInTheWay(drawn, new Vector3(q.lo.x - s, q.lo.y + 0.1f, q.lo.z - s), new Vector3(q.hi.x + s, q.lo.y + head, q.hi.z + s), 0.15f), $"{Named(b)}: in its room");
            foreach (var t in r.thresholds) Assert.IsNull(KitRoomTests.FirstInTheWay(drawn, new Vector3(t.lo.x, t.lo.y + 0.1f, t.lo.z), new Vector3(t.hi.x, t.lo.y + head - 0.05f, t.hi.z), 0.1f), $"{Named(b)}: in its doorway");
            foreach (var look in r.Looks) Assert.IsTrue(CityLooks.IsShared(look) || look.StartsWith("stilt."), $"{Named(b)}: {look}");
        }
    }

    static IEnumerable<(string of, KitSolid solid, Vector3 lo, Vector3 hi, Vector3 corner)> Laid(SettlementPlan v)
    {
        foreach (var (recipe, corner, turn) in v.pieces)
        {
            Assert.AreEqual(0f, turn);
            foreach (var s in recipe.near)
            {
                s.Bounds(out var lo, out var hi);
                yield return (recipe.type, s, lo + corner, hi + corner, corner);
            }
        }
    }

    [Test]
    public void NothingIsLaidOnAWaysWalkedMiddleOrBeforeADoor([ValueSource(nameof(Keys))] string key)
    {
        var plan = (key == StiltQuarter.Key ? StiltGround.Plan : StiltGround.PlanLow);
        var laid = Laid(TestGroundVillages.Plan(key)).Where(l => l.of != "gangplank").ToList();
        var found = new HashSet<string>();
        void Clear(Vector2 at, float floor, float half, string where, string but = null)
        {
            foreach (var (of, solid, lo, hi, corner) in laid)
            {
                if (of == but) continue;
                if (lo.x > at.x + half || hi.x < at.x - half || lo.z > at.y + half || hi.z < at.y - half || lo.y > floor + 1.9f || hi.y < floor + 0.3f) continue;
                for (float y = 0.32f; y < 1.9f; y += 0.05f)
                    for (int k = 0; k < 9; k++)
                    {
                        var p = new Vector3(at.x + (k % 3 - 1) * half, floor + y, at.y + (k / 3 - 1) * half);
                        if (p.x < lo.x || p.x > hi.x || p.y < lo.y || p.y > hi.y || p.z < lo.z || p.z > hi.z || !KitLeaf.Holds(solid, p - corner)) continue;
                        found.Add($"{of} on {where} at ({at.x:0.0}, {at.y:0.0})");
                    }
            }
        }
        foreach (var w in plan.ways)
            for (float s = 0.5f; s < w.Length - 0.8f; s += 0.5f) Clear(w.At(s).at, w.At(s).level, 0.3f, w.name);
        foreach (var (b, _, _) in plan.buildings)
        {
            if (b.kit is StiltQuarterKit.WaterMarket) continue;
            var at = Door(b, Made(b), 0.5f);
            Clear(new Vector2(at.x, at.z), b.floor, 0.3f, $"the door of {b.household.name}", b.kit == StiltQuarterKit.Raft ? "boardwalk" : null);
        }
        Assert.IsEmpty(found, string.Join("\n", found));
    }

    [Test]
    public void AHouseMadeASecondTimeDrawsWhatItDrewTheFirst()
    {
        static string Drawn(KitRecipe r) => $"{string.Join(", ", r.grown.Select(g => $"{g.look} {g.vertices.Count} {g.normals.Count} {g.uvs.Count} {g.triangles.Sum(t => (long)t)}"))}; {r.ladders.Count} ladders, {r.climbs.Count} climbs, {r.canopies.Count} canopies, {r.placedInside.Count} placed inside, {r.within.Count} within, {r.inside.Count} inside, {r.marks.Count} marks, doors to {string.Join(", ", r.Leaves.Select(l => l.opens))}";
        foreach (var (b, _, _) in StiltGround.Plan.buildings)
        {
            var first = Drawn(Made(b));
            Assert.AreEqual(first, Drawn(Made(b)), $"{b.kit} of {b.household.name}");
        }
    }

    [Test]
    public void EveryBuildingStandsInTheMudAndTheTideMovesOnlyWhatFloats()
    {
        var high = StiltGround.Plan.buildings;
        var low = StiltGround.PlanLow.buildings;
        for (int i = 0; i < high.Count; i++)
        {
            var (b, _, _) = high[i];
            Assert.AreEqual(b.at, low[i].building.at);
            if (b.kit == StiltQuarterKit.Raft)
            {
                Assert.Less(low[i].building.floor, b.floor - 0.3f, $"{Named(b)} goes down with the tide");
                continue;
            }
            Assert.AreEqual(b.floor, low[i].building.floor, Named(b));
            var below = CottageDress.Below(b, StiltGround.HeightAt);
            var made = Made(b);
            float deepest = Mathf.Min(made.near.Min(s => { s.Bounds(out var lo, out _); return lo.y; }), made.grown.SelectMany(g => g.vertices).Select(v => v.y).DefaultIfEmpty(0f).Min());
            Assert.LessOrEqual(deepest, below(new Vector2(b.wide * 0.5f, b.deep * 0.5f)) + 0.01f, $"{Named(b)} hangs over the mud");
        }
    }

    [Test]
    public void ItsTrianglesWholeAndPlainAreCounted()
    {
        var v = TestGroundVillages.Plan(StiltQuarter.Key);
        int Of(IEnumerable<SettlementBuilding> some, bool plain, bool pieces = false)
        {
            var mesh = plain ? new KitMesh { plain = true, leavesWithin = true } : new KitMesh();
            foreach (var b in some) mesh.Add(Made(b), Vector3.zero, Quaternion.identity);
            if (pieces) foreach (var (recipe, _, _) in v.pieces) mesh.Add(recipe, Vector3.zero, Quaternion.identity);
            return mesh.Triangles;
        }
        foreach (var g in v.buildings.GroupBy(b => b.kit)) TestContext.Out?.WriteLine($"{g.Key}: {g.Count()}, {Of(g, false)} whole, {Of(g, true)} plain");
        var none = new SettlementBuilding[0];
        int works = Of(none, false, true), far = Of(none, true, true), whole = Of(v.buildings, false, true), plain = Of(v.buildings, true, true);
        TestContext.Out?.WriteLine($"boardwalks, boats and what is laid on them: {works} whole, {far} plain; the quarter: {whole} whole, {plain} plain");
        Assert.Less(whole, 2300000);
        Assert.Less(plain, 460000);
        Assert.Less(plain, whole);
        Assert.AreEqual(KindPicture.Fingerprint(KitMesh.Of(Made(v.buildings[7]))), KindPicture.Fingerprint(KitMesh.Of(Made(v.buildings[7]))));
    }
}
