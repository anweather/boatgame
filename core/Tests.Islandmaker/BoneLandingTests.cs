// The bone city's landing quarter (its study docs/design/studies/city-from-ground/quarters/bone/): 25 to 45 buildings of its six kinds on its hand-shaped ground, none in another, in the sea or cut or filled past what its walls hold; every way within its kind's grade, on dry ground, its bed left as graded by the yards beside it, both its ends at another way or a place, so none ends at a cliff; every door walked to from the quay; nothing standing in a way below a walker's head; the rib hall seen from a boat 300 m out and from the landing, and hidden and shown again on the walk up; every building entered by a real door into a room clear to a figure's head; the same on a second making; its triangles counted whole and plain.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BoneLandingTests
{
    static readonly SettlementPlan plan = TestGroundVillages.Plan(BoneLanding.Key);
    static readonly WorkedGround worked = (WorkedGround)TestGrounds.Of(BoneLanding.Key);

    static KitRecipe Made(SettlementBuilding b) => BoneLandingKit.Make(b);

    static List<SettlementBuilding> Of(string kind) => plan.buildings.Where(b => b.kit == kind).ToList();

    static string Named(SettlementBuilding b) => $"{b.household.name} ({b.household.use})";

    [Test]
    public void TheQuarterIsTwentyFiveToFortyFiveBuildingsOfItsSixKinds()
    {
        Assert.That(plan.buildings.Count, Is.InRange(25, 45));
        foreach (var kind in BoneLandingKit.Kinds)
        {
            TestContext.Out?.WriteLine($"{kind}: {Of(kind).Count}");
            Assert.Greater(Of(kind).Count, 0, kind);
        }
        Assert.AreEqual(plan.buildings.Count, plan.buildings.Select(b => b.household.name).Distinct().Count(), "each its own name");
    }

    [Test]
    public void NoBuildingStandsInAnotherOrTheSeaAndNoneIsCutOrFilledPastItsBounds()
    {
        var pads = BoneLanding.Houses.Select(h => new EarthPad(h.at, h.wide, h.deep, FishingQuarter.Bearing(h.Front), 0f)).ToList();
        for (int i = 0; i < pads.Count; i++)
        {
            var h = BoneLanding.Houses[i];
            float low = float.MaxValue, high = float.MinValue;
            for (float a = -0.5f; a <= 0.51f; a += 0.125f)
                for (float b = -0.5f; b <= 0.51f; b += 0.125f)
                {
                    var p = pads[i].World(new Vector2(a * h.wide, b * h.deep));
                    low = Mathf.Min(low, BoneLanding.Ground.Height(p.x, p.y));
                    high = Mathf.Max(high, BoneLanding.Ground.Height(p.x, p.y));
                    for (int k = 0; k < pads.Count; k++)
                        if (k != i) Assert.IsFalse(pads[k].Holds(p), $"{h.name} stands in {BoneLanding.Houses[k].name}");
                }
            float floor = BoneLanding.FloorOf(h);
            Assert.Greater(floor, 1.2f, h.name);
            Assert.LessOrEqual(high - floor, BoneLanding.CutMost + 0.4f, $"{h.name} is cut {high - floor:0.0} m into the hill");
            Assert.LessOrEqual(floor - low, BoneLanding.FillMost + 0.9f, $"{h.name} stands {floor - low:0.0} m over its ground");
        }
    }

    static float Steepest(BoneWayKind kind) => kind switch
    {
        BoneWayKind.Spine => 0.12f,
        BoneWayKind.Road => 0.16f,
        BoneWayKind.Strand => 0.08f,
        BoneWayKind.Stair => 0.42f,
        BoneWayKind.Path => 0.2f,
        _ => 0.2f,
    };

    [Test]
    public void EveryWayIsNoSteeperThanItsKindOnDryGroundAndItsBedIsLeftAsGraded()
    {
        var found = new List<string>();
        foreach (var w in BoneLandingWays.All)
        {
            float worst = 0f;
            for (float s = 0f; s < w.Length - 0.5f; s += 0.5f)
            {
                var p = w.At(s, out var along, out float h);
                w.At(s + 0.5f, out _, out float next);
                worst = Mathf.Max(worst, Mathf.Abs(next - h) / 0.5f);
                foreach (float side in new[] { -0.8f, 0f, 0.8f })
                {
                    var q = p + new Vector2(along.y, -along.x) * (side * w.half);
                    float lies = worked.Height(q.x, q.y);
                    if (Mathf.Abs(lies - h) > 0.45f) found.Add($"{w.name} at {q}: its bed lies {lies - h:0.00} m off");
                    Assert.Greater(lies, 1f, $"{w.name} at {q} is wet");
                }
            }
            TestContext.Out?.WriteLine($"{w.name}, {w.kind}: {w.Length:0} m, {w.half * 2f:0.0} m wide, steepest 1 in {1f / Mathf.Max(worst, 1e-3f):0.0}: {w.why}");
            Assert.LessOrEqual(worst, Steepest(w.kind), w.name);
        }
        Assert.IsEmpty(found, string.Join("; ", found.Take(20)));
    }

    static bool Meets(BoneWay w, Vector2 end) => BoneLandingWays.Levels.Any(l => l.Outside(end) < 1.5f) || BoneLandingWays.All.Any(o => o != w && o.Off(end, out _, out _) < o.half + w.half + 0.3f);

    [Test]
    public void EveryWayLeadsSomewhereAndEveryDoorIsWalkedToFromTheQuay()
    {
        foreach (var w in BoneLandingWays.All)
            foreach (var end in new[] { w.line[0], w.line[w.line.Length - 1] }) Assert.IsTrue(Meets(w, end), $"{w.name} ends at {end}, at nothing");
        var places = BoneLandingWays.Levels;
        var ways = BoneLandingWays.All;
        var reached = new HashSet<object> { BoneLandingWays.Quay };
        for (bool more = true; more;)
        {
            more = false;
            foreach (var w in ways.Where(w => !reached.Contains(w)))
                if (places.Any(l => reached.Contains(l) && w.line.Any(p => l.Outside(p) < 0.5f)) || ways.Any(o => reached.Contains(o) && (w.line.Any(p => o.Off(p, out _, out _) < o.half + w.half) || o.line.Any(p => w.Off(p, out _, out _) < o.half + w.half)))) more |= reached.Add(w);
            foreach (var l in places.Where(l => !reached.Contains(l)))
                if (ways.Any(w => reached.Contains(w) && w.line.Any(p => l.Outside(p) < 0.5f))) more |= reached.Add(l);
        }
        Assert.IsEmpty(ways.Where(w => !reached.Contains(w)).Select(w => w.name));
        foreach (var h in BoneLanding.Houses)
        {
            var (line, from, to) = BoneLanding.DoorPath(h);
            var end = line[line.Length - 1];
            Assert.IsTrue(places.Any(l => reached.Contains(l) && l.Outside(end) < 0.5f) || ways.Any(w => w.Off(end, out _, out _) < w.half + 0.1f), $"{h.name}'s path ends at {end}, off every way");
            float length = 0f;
            for (int i = 1; i < line.Length; i++) length += Vector2.Distance(line[i - 1], line[i]);
            Assert.Less(length, 14f, $"{h.name}'s door is {length:0.0} m from its way");
            Assert.Less(Mathf.Abs(from - to), 0.62f * length + 0.35f, $"{h.name}'s path climbs {from - to:0.0} m in {length:0.0} m");
        }
    }

    [Test]
    public void NothingStandsInAWayOrBeforeADoorBelowAWalkersHead()
    {
        var solids = new List<(string what, Vector3 lo, Vector3 hi, KitSolid solid, Vector3 corner, Quaternion turn)>();
        void Laid(string what, KitRecipe r, Vector3 corner, float turn, bool mirrored)
        {
            var by = Quaternion.Euler(0f, turn, 0f);
            foreach (var s in r.near)
            {
                var m = s;
                if (mirrored) m = new KitSolid(s.shape, s.look, s.part, new Vector3(r.frontage - s.at.x, s.at.y, s.at.z), s.size, new Quaternion(s.turn.x, -s.turn.y, -s.turn.z, s.turn.w), s.tris, s.course, s.bone);
                m = m.Moved(by, corner, -1);
                m.Bounds(out var lo, out var hi);
                solids.Add((what, lo, hi, m, corner, by));
            }
        }
        foreach (var (r, corner, turn) in plan.pieces)
            if (r.type is not ("vertebra steps" or "a door's steps")) Laid(r.type, r, corner, turn, false);
        foreach (var b in plan.buildings) Laid(b.household.name, Made(b), new Vector3(CottageDress.Corner(b).x, b.floor, CottageDress.Corner(b).y), b.Turn, b.mirrored);
        var found = new HashSet<string>();
        void Walk(string way, Vector2 p, float level)
        {
            foreach (var s in solids)
            {
                if (s.lo.x > p.x || s.hi.x < p.x || s.lo.z > p.y || s.hi.z < p.y || s.lo.y > level + 1.9f || s.hi.y < level + 0.3f) continue;
                foreach (float up in new[] { 0.35f, 0.7f, 1.1f, 1.5f, 1.85f })
                    if (KitLeaf.Holds(s.solid, new Vector3(p.x, level + up, p.y))) found.Add($"{s.what} ({s.solid.look}) in {way} at {p.x:0.0},{p.y:0.0}");
            }
        }
        foreach (var w in BoneLandingWays.All)
            for (float s = 0.5f; s < w.Length - 0.4f; s += 0.3f)
            {
                var p = w.At(s, out var along, out _);
                foreach (float side in new[] { -0.8f, -0.4f, 0f, 0.4f, 0.8f })
                {
                    var q = p + new Vector2(along.y, -along.x) * (side * w.half);
                    Walk(w.name, q, worked.Height(q.x, q.y));
                }
            }
        foreach (var h in BoneLanding.Houses)
        {
            var line = BoneLanding.DoorPath(h).line;
            for (int i = 1; i < line.Length; i++)
                for (float t = i == 1 ? 0.3f : 0f; t <= 1f; t += 0.1f)
                {
                    var p = Vector2.Lerp(line[i - 1], line[i], t);
                    Walk($"{h.name}'s path", p, Mathf.Max(worked.Height(p.x, p.y), i == 1 ? BoneLanding.FloorOf(h) - 0.1f : -9f));
                }
        }
        Assert.IsEmpty(found, string.Join("\n", found.Take(40)));
    }

    static bool SeesTheHall(Vector3 eye)
    {
        var hall = BoneLanding.Houses.Single(h => h.kit == BoneLandingKit.RibHall);
        float floor = BoneLanding.FloorOf(hall);
        int seen = 0;
        foreach (float along in new[] { -0.4f, -0.2f, 0f, 0.2f, 0.4f })
        {
            var at = hall.at + hall.Front * (along * hall.deep);
            var to = new Vector3(at.x, floor + 11f, at.y);
            bool clear = true;
            float length = Vector3.Distance(eye, to);
            for (float s = 1f; s < length - 12f && clear; s += 0.5f)
            {
                var p = Vector3.Lerp(eye, to, s / length);
                if (BoneLanding.Ground.Height(p.x, p.z) > p.y) clear = false;
                foreach (var h in BoneLanding.Houses)
                {
                    if (h.kit == BoneLandingKit.RibHall) continue;
                    var d = new Vector2(p.x, p.z) - h.at;
                    float x = Mathf.Abs(d.x * h.Front.y - d.y * h.Front.x), z = Mathf.Abs(Vector2.Dot(d, h.Front));
                    if (x < h.wide * 0.42f && z < h.deep * 0.5f && p.y < BoneLanding.FloorOf(h) + h.high * (1f - 0.7f * x / (h.wide * 0.5f))) clear = false;
                }
            }
            if (clear) seen++;
        }
        return seen >= 2;
    }

    [Test]
    public void TheRibHallIsSeenFromTheBoatAndTheLandingAndHiddenAndShownAgainOnTheWayUp()
    {
        Assert.IsTrue(SeesTheHall(new Vector3(206f, 2.4f, 580f)), "from a boat 300 m out");
        Assert.IsTrue(SeesTheHall(new Vector3(228.4f, 3.3f, 280.5f)), "from the landing");
        var seen = new List<bool>();
        foreach (var name in new[] { BoneLandingWays.Spine, BoneLandingWays.Well, BoneLandingWays.Stair, BoneLandingWays.Brow })
        {
            var w = BoneLandingWays.Of(name);
            for (float s = 1f; s < w.Length; s += 2f)
            {
                var p = w.At(s, out _, out float h);
                seen.Add(!BoneLandingWays.IsCovered(name, s) && SeesTheHall(new Vector3(p.x, h + 1.65f, p.y)));
            }
        }
        int turns = Enumerable.Range(1, seen.Count - 1).Count(i => seen[i] != seen[i - 1]);
        TestContext.Out?.WriteLine(string.Concat(seen.Select(s => s ? "O" : ".")));
        Assert.GreaterOrEqual(turns, 4);
        Assert.That(seen.Count(s => s) / (float)seen.Count, Is.InRange(0.3f, 0.9f));
    }

    [Test]
    public void EveryBuildingIsEnteredIntoARoomClearWithItsDoorOpenAndShut([ValueSource(typeof(BoneLandingKit), nameof(BoneLandingKit.Kinds))] string kind)
    {
        foreach (var b in Of(kind))
        {
            var r = Made(b);
            Assert.Greater(r.doors.Count, 0, Named(b));
            Assert.Greater(r.rooms.Count, 0, Named(b));
            foreach (var room in r.rooms) Assert.IsTrue(KitShell.Reached(r, room), $"{Named(b)}: a room no threshold reaches");
            if (!r.open)
            {
                Assert.GreaterOrEqual(r.Leaves.Count, r.doors.Count, Named(b));
                foreach (var l in r.Leaves) Assert.GreaterOrEqual(l.opens, 80f, $"{Named(b)}: its door opens {l.opens:0} degrees; shut it meets {l.FirstHit(l.Near(r), 0f) ?? "nothing"}, open {l.FirstHit(l.Near(r), l.ClearTo(r) + 3f) ?? "nothing"}");
            }
            foreach (var leaves in new[] { KitRoomTests.Leaves.Open, KitRoomTests.Leaves.ShutUnlocked })
            {
                var drawn = KitRoomTests.Drawn(r, leaves);
                foreach (var q in r.rooms)
                {
                    Assert.GreaterOrEqual(Mathf.Min(q.hi.x - q.lo.x, q.hi.z - q.lo.z), 0.6f, $"{Named(b)}: too small a room");
                    Assert.IsNull(KitRoomTests.FirstInTheWay(drawn, new Vector3(q.lo.x - KitRecipe.Body, q.lo.y + 0.1f, q.lo.z - KitRecipe.Body), new Vector3(q.hi.x + KitRecipe.Body, q.lo.y + KitRecipe.HeadRoom, q.hi.z + KitRecipe.Body), 0.15f), $"{Named(b)}: in its room, {leaves}");
                }
                if (leaves == KitRoomTests.Leaves.Open)
                    foreach (var t in r.thresholds) Assert.IsNull(KitRoomTests.FirstInTheWay(drawn, new Vector3(t.lo.x, t.lo.y + 0.1f, t.lo.z), new Vector3(t.hi.x, t.hi.y - 0.02f, t.hi.z), 0.1f), $"{Named(b)}: in its doorway");
            }
        }
    }

    [Test]
    public void EveryLookIsKnownAndTheSameQuarterIsMadeTwice()
    {
        foreach (var r in plan.buildings.Select(Made).Concat(plan.pieces.Select(p => p.recipe)))
            foreach (var s in r.All) Assert.IsTrue(CityLooks.Known(KitMesh.Unworn(KitMesh.Outdoors(s.look))), $"{r.type}: {s.look}");
        var again = BoneLanding.Settlement();
        Assert.AreEqual(plan.pieces.Count, again.pieces.Count);
        Assert.AreEqual(KindPicture.Fingerprint(QuarterPieces.Village(plan, worked.Height)), KindPicture.Fingerprint(QuarterPieces.Village(again, worked.Height)));
    }

    [Test]
    public void ItsTrianglesWholeAndPlainAreCounted()
    {
        int whole = 0, plain = 0;
        int Count(IEnumerable<KitRecipe> some, bool far)
        {
            var mesh = far ? new KitMesh { plain = true, leavesWithin = true } : new KitMesh();
            foreach (var r in some) mesh.Add(r, Vector3.zero, Quaternion.identity);
            return mesh.Triangles;
        }
        void Say(string what, List<KitRecipe> some)
        {
            int a = Count(some, false), b = Count(some, true);
            TestContext.Out?.WriteLine($"{what}: {some.Count}, {a} whole, {b} plain");
            whole += a;
            plain += b;
        }
        foreach (var kind in BoneLandingKit.Kinds) Say(kind, Of(kind).Select(Made).ToList());
        foreach (var g in plan.pieces.GroupBy(p => p.recipe.type).OrderBy(g => g.Key)) Say(g.Key, g.Select(p => p.recipe).ToList());
        TestContext.Out?.WriteLine($"the quarter: {whole} whole, {plain} plain");
        Assert.Less(plain, whole);
        Assert.Less(whole, 1500000);
    }
}
