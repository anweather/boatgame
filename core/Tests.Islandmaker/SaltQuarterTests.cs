// The white salt city's landing quarter (docs/design/studies/city-from-ground/quarters/salt/plan.md) held to its own rules: 40 to 50 buildings of seven kinds, none in another, in a pan or in a way; a body 0.3 m wide and 1.7 m tall walked over everything that is DRAWN, from the quay head along every way, in at every door, up every stair and ladder to every bed, roof and look-out; every person standing where one can stand; a bed for everyone and one thing that is only theirs in every home; sweet water, a green and a lamp near enough; no blue but where sweet water is; and what it all costs in triangles, whole and plain.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SaltQuarterTests
{
    static SaltQuarterPlan Plan
    {
        get
        {
            _ = TestGroundVillages.Plan(SaltQuarter.Key);
            return TestGroundVillages.Salt;
        }
    }

    static KitRecipe Made(SettlementBuilding b) => SettlementKinds.Make(b, CottageDress.Below(b, SaltGround.HeightAt));

    static Vector3 World(SettlementBuilding b, Vector3 v) => CottageDress.World(b, new Vector3(b.mirrored ? b.wide - v.x : v.x, v.y, v.z));

    sealed class Body
    {
        const float Cell = 0.1f, FromX = 134f, FromZ = 58f, FromY = -1f;
        const int Wide = 2620, Deep = 3340, High = 512, Tall = 17, Up = 3, Down = 4, Tile = 10;
        readonly ulong[][] blocks = new ulong[Wide / Tile * (Deep / Tile) * (High / 64)][];
        readonly HashSet<long> stood = new();
        readonly Queue<(int i, int j, int k)> todo = new();

        static int Block(int i, int j, int k) => (j / Tile * (Wide / Tile) + i / Tile) * (High / 64) + k / 64;

        void Fill(int i, int j, int k)
        {
            if (i < 0 || j < 0 || k < 0 || i >= Wide || j >= Deep || k >= High) return;
            ref var b = ref blocks[Block(i, j, k)];
            if (b == null) System.Threading.Interlocked.CompareExchange(ref b, new ulong[Tile * Tile], null);
            System.Threading.Interlocked.Or(ref b[j % Tile * Tile + i % Tile], 1ul << (k % 64));
        }

        bool Full(int i, int j, int k)
        {
            if (i < 0 || j < 0 || i >= Wide || j >= Deep || k >= High) return true;
            if (k < 0) return false;
            var b = blocks[Block(i, j, k)];
            return b != null && (b[j % Tile * Tile + i % Tile] >> (k % 64) & 1ul) != 0;
        }

        static (int, int, int) At(Vector3 p) => (Mathf.FloorToInt((p.x - FromX) / Cell), Mathf.FloorToInt((p.z - FromZ) / Cell), Mathf.FloorToInt((p.y - FromY) / Cell));

        public Body(KitMesh mesh, Func<float, float, float> height)
        {
            System.Threading.Tasks.Parallel.For(0, Deep, j =>
            {
                for (int i = 0; i < Wide; i++) Fill(i, j, Mathf.FloorToInt((height(FromX + (i + 0.5f) * Cell, FromZ + (j + 0.5f) * Cell) - FromY) / Cell));
            });
            foreach (var skin in mesh.skins)
            {
                if (skin.look.StartsWith(SaltParts.Brine) || skin.look.StartsWith(SaltParts.Sweet)) continue;
                System.Threading.Tasks.Parallel.For(0, skin.triangles.Count / 3, t =>
                {
                    Vector3 a = skin.vertices[skin.triangles[t * 3]], u = skin.vertices[skin.triangles[t * 3 + 1]] - a, v = skin.vertices[skin.triangles[t * 3 + 2]] - a;
                    int n = Mathf.Max(1, Mathf.CeilToInt(Mathf.Max(u.magnitude, Mathf.Max(v.magnitude, (u - v).magnitude)) / 0.06f));
                    for (int p = 0; p <= n; p++)
                        for (int q = 0; q <= n - p; q++)
                        {
                            var (i, j, k) = At(a + u * (p / (float)n) + v * (q / (float)n) + Vector3.down * 0.004f);
                            Fill(i, j, k);
                        }
                });
            }
        }

        bool Room(int i, int j, int k)
        {
            for (int n = 1; n <= Tall; n++)
                if (Full(i, j, k + n)) return false;
            for (int a = -1; a <= 1; a++)
                for (int b = -1; b <= 1; b++)
                    if (a != 0 || b != 0)
                        for (int n = Up + 1; n <= Tall; n++)
                            if (Full(i + a, j + b, k + n)) return false;
            return true;
        }

        static long Key(int i, int j, int k) => ((long)j * Wide + i) * High + k;

        bool Step(int i, int j, int from)
        {
            for (int k = Mathf.Min(High - 1, from + Up); k >= Mathf.Max(0, from - Down); k--)
            {
                if (!Full(i, j, k)) continue;
                if (!Room(i, j, k)) continue;
                if (stood.Add(Key(i, j, k))) todo.Enqueue((i, j, k));
                return true;
            }
            return false;
        }

        public bool From(Vector3 at, float within = 0.3f)
        {
            var (i, j, k) = At(at + Vector3.down * 0.05f);
            int r = Mathf.CeilToInt(within / Cell);
            bool any = false;
            for (int a = -r; a <= r; a++)
                for (int b = -r; b <= r; b++) any |= Step(i + a, j + b, k);
            while (todo.Count > 0)
            {
                var (x, z, y) = todo.Dequeue();
                Step(x + 1, z, y);
                Step(x - 1, z, y);
                Step(x, z + 1, y);
                Step(x, z - 1, y);
            }
            return any;
        }

        public bool Come(Vector3 at, float within, float up = 0.35f)
        {
            var (i, j, k) = At(at + Vector3.down * 0.05f);
            int r = Mathf.CeilToInt(within / Cell), h = Mathf.CeilToInt(up / Cell);
            for (int a = -r; a <= r; a++)
                for (int b = -r; b <= r; b++)
                    if (a * a + b * b <= r * r)
                        for (int n = -h; n <= h; n++)
                            if (stood.Contains(Key(i + a, j + b, k + n))) return true;
            return false;
        }

        public string Hit(Vector3 foot, Vector3 head)
        {
            var way = head - foot;
            var back = new Vector3(-way.x, 0f, -way.z).normalized * 0.42f;
            for (float t = 0.08f; t < 0.93f; t += 0.04f)
                for (float y = 0.3f; y < 1.7f; y += 0.1f)
                {
                    var p = foot + way * t + back + Vector3.up * y;
                    var (i, j, k) = At(p);
                    if (Full(i, j, k)) return $"{y:0.0} m up a body at {p.x:0.0}, {p.y:0.0}, {p.z:0.0}";
                }
            return null;
        }

        public float Walked => stood.Count * Cell * Cell;
    }

    static readonly Lazy<(Body body, List<string> climbs)> Walker = new(() =>
    {
        var plan = Plan;
        var body = new Body(QuarterPieces.Village(TestGroundVillages.Plan(SaltQuarter.Key), SaltGround.HeightAt), SaltGround.HeightAt);
        var faults = new List<string>();
        Assert.IsTrue(body.From(new Vector3(240f, SaltQuarter.Quayside + 0.03f, 73f)), "nobody can stand on the quay head");
        var left = plan.climbs.ToList();
        for (bool more = true; more;)
        {
            more = false;
            foreach (var c in left.ToList())
            {
                if (!body.Come(c.foot, 0.5f)) continue;
                left.Remove(c);
                more = true;
                if (body.Hit(c.foot, c.head) is { } hit) faults.Add($"{c.name}: something is in the way {hit}");
                var on = new Vector3(c.head.x - c.foot.x, 0f, c.head.z - c.foot.z).normalized;
                if (!body.From(c.head + on * 0.55f, 0.2f)) faults.Add($"{c.name}: no room to stand at its head, {c.head.x:0.0}, {c.head.y:0.0}, {c.head.z:0.0}");
            }
        }
        faults.AddRange(left.Select(c => $"{c.name}: nobody comes to its foot at {c.foot.x:0.0}, {c.foot.y:0.0}, {c.foot.z:0.0}"));
        return (body, faults);
    });

    static void None(List<string> found) => Assert.IsEmpty(found, "\n" + string.Join("\n", found.OrderBy(f => f)));

    [Test]
    public void ItIsAQuarterOfSevenKindsWithAHouseholdInEveryHome()
    {
        var plan = Plan;
        Assert.That(plan.buildings.Count, Is.InRange(40, 50));
        foreach (var kind in SaltQuarterKit.Kinds) Assert.IsTrue(plan.buildings.Any(b => b.building.kit == kind), kind);
        Assert.AreEqual(plan.buildings.Count, plan.buildings.Select(b => b.building.household.name).Distinct().Count(), "every building has its own name");
        TestContext.Out?.WriteLine($"{plan.buildings.Count} buildings, {plan.buildings.Count(b => b.people > 0)} homes, {plan.People} people, {plan.lamps.Count} street lamps, {plan.folk.Count} people about");
    }

    [Test]
    public void NoBuildingStandsInAnotherInAPanOrInAWay() => None(SaltQuarter.Clashes(Plan));

    [Test]
    public void EveryWayIsWalkedFromTheQuayOnWhatIsDrawn()
    {
        var (body, _) = Walker.Value;
        var found = new List<string>();
        foreach (var w in Plan.ways)
            for (float s = 0.5f; s < w.Length; s += 1f)
            {
                var (at, _, level) = w.At(s);
                if (w.name == SaltQuarter.MarketPlace && Vector2.Distance(at, SaltGround.Dome) < 6f) continue;
                if (!body.Come(new Vector3(at.x, level + 0.03f, at.y), Mathf.Max(0.35f, w.half * 0.6f))) found.Add($"{w.name} at {at.x:0.0}, {at.y:0.0}");
            }
        TestContext.Out?.WriteLine($"{body.Walked:0} m2 of floor are come to from the quay");
        None(found);
    }

    [Test]
    public void EveryLadderStandsFreeAndLeadsToAFloor() => None(Walker.Value.climbs);

    [Test]
    public void EveryDoorRoomAndBedIsComeToFromTheQuay()
    {
        var (body, _) = Walker.Value;
        var found = new List<string>();
        foreach (var (b, _, _) in Plan.buildings)
        {
            var r = Made(b);
            void Come(string what, Vector3 v, float within)
            {
                if (!body.Come(World(b, v), within)) found.Add($"{b.household.name}: {what} at {v.x:0.0}, {v.y:0.0}, {v.z:0.0} is not come to");
            }
            Assert.Greater(r.doors.Count, 0, b.household.name);
            foreach (var t in r.thresholds) Come("a doorway", new Vector3((t.lo.x + t.hi.x) * 0.5f, t.lo.y, (t.lo.z + t.hi.z) * 0.5f), 0.45f);
            foreach (var q in r.rooms) Come("a room", new Vector3((q.lo.x + q.hi.x) * 0.5f, q.lo.y, (q.lo.z + q.hi.z) * 0.5f), Mathf.Max(0.5f, Mathf.Min(q.hi.x - q.lo.x, q.hi.z - q.lo.z) * 0.5f));
            foreach (var q in r.rests)
            {
                float floor = new[] { 0f, SaltRooms.Loft, SaltQuarterKit.Roof, SaltQuarterKit.GateRoom }.Where(f => f <= q.at.y + 0.02f).Max();
                Come(q.lying ? "a bed" : "a seat", new Vector3(q.at.x, floor, q.at.z), q.lying ? 1.3f : 1f);
            }
            if (b.kit is SaltQuarterKit.House or SaltQuarterKit.Shop) Come("its roof", new Vector3(new SaltQuarterKit.CourtPlan(b).stairX + 0.5f, SaltQuarterKit.Roof, new SaltQuarterKit.CourtPlan(b).back + 0.6f), 0.5f);
        }
        None(found);
    }

    [Test]
    public void EveryLookOutUpperFloorAndHallIsComeTo()
    {
        var (body, _) = Walker.Value;
        var found = new List<string>();
        void Come(string name, string what, Vector3 v, float within = 0.7f)
        {
            if (!body.Come(World(Plan.Named(name), v), within)) found.Add($"{name}: {what}");
        }
        var c = SaltStore.Middle;
        const string store = "the great salt store";
        Come(store, "the hall by the heap", c + new Vector3(0f, 0f, -10.5f));
        Come(store, "behind the heap", c + new Vector3(0f, 0f, 11f));
        Come(store, "the top of the heap's plank", c + new Vector3(-1.2f, SaltStore.HeapAt(2.6f), -2.6f), 1f);
        Come(store, "the first terrace", c + new Vector3(-7.6f, SaltStore.One, -SaltStore.HalfOne + 2.4f));
        Come(store, "the first terrace behind", c + new Vector3(0f, SaltStore.One, SaltStore.HalfOne - 2.6f), 1.2f);
        Come(store, "the second terrace", c + new Vector3(2.9f, SaltStore.Two, -SaltStore.HalfTwo + 2.4f));
        Come(store, "the third terrace", c + new Vector3(0.4f, SaltStore.Three, -SaltStore.HalfThree + 2.4f));
        foreach (var (x, z) in new[] { (0f, -3.5f), (3.5f, 0f), (0f, 3.5f) }) Come(store, $"the look-out at {x:0.0}, {z:0.0}", c + new Vector3(x, SaltStore.LookOut, z));
        Come("the sea gate", "the room over the gate", new Vector3(8.5f, SaltQuarterKit.GateRoom, 4f));
        Come("the salt barn", "its upper floor", new Vector3(5.7f, 3.4f, 4f), 1f);
        Come("the sweet cistern", "the water's edge", new Vector3(5.6f, -0.6f, 5.6f - SaltQuarterKit.CisternPool - 0.2f), 0.4f);
        None(found);
    }

    [Test]
    public void EveryPersonStandsWhereOneCanStand()
    {
        var (body, _) = Walker.Value;
        None(Plan.folk.Where(f => f.pose is not (SaltFolk.Pose.Rake or SaltFolk.Pose.Climb) && !body.Come(f.at + Vector3.up * 0.03f, 0.45f, 0.3f)).Select(f => $"{f.what} at {f.at.x:0.0}, {f.at.y:0.0}, {f.at.z:0.0}").ToList());
    }

    [Test]
    public void EveryoneHasABedAndEveryHomeItsOvenTableWaterWorkAndOwnThing()
    {
        var found = new List<string>();
        foreach (var (b, _, people) in Plan.buildings.Where(b => b.people > 0 && b.building.kit != SaltQuarterKit.Gate))
        {
            var r = Made(b);
            foreach (var p in r.placed.Where(p => p.StartsWith("left out: ") || p == "a sleeper with no bed")) found.Add($"{b.household.name}: {p}");
            int beds = r.rests.Where(q => q.lying).Sum(q => q.takes);
            if (beds < people) found.Add($"{b.household.name}: {beds} beds for {people}");
            foreach (var thing in new[] { "low tray", "water jar" }) if (!r.placed.Contains(thing)) found.Add($"{b.household.name}: no {thing}");
            if (SaltRooms.SaidOf(b) == null) found.Add($"{b.household.name}: nothing that is only theirs");
        }
        None(found);
    }

    [Test]
    public void NoTwoHomesAreLaidAlike()
    {
        static string Laid(SettlementBuilding b) => string.Join(";", Made(b).placedAt.Select(p => $"{p.type}{Mathf.RoundToInt(p.front.x * 2f)},{Mathf.RoundToInt(p.front.z * 2f)}"));
        None(Plan.buildings.Where(b => b.people > 0).GroupBy(b => Laid(b.building)).Where(g => g.Count() > 1).Select(g => string.Join(" and ", g.Select(b => b.building.household.name))).ToList());
    }

    [Test]
    public void SweetWaterAGreenAndALampAreNearEnough()
    {
        var plan = Plan;
        var found = new List<string>();
        foreach (var (b, _, people) in plan.buildings.Where(b => b.people > 0))
        {
            float water = plan.waters.Min(w => Vector2.Distance(w.at, b.at)), green = plan.plays.Min(g => Vector2.Distance(g.at, b.at));
            if (water > 75f) found.Add($"{b.household.name}: {water:0} m from sweet water");
            if (green > 110f) found.Add($"{b.household.name}: {green:0} m from a green");
        }
        foreach (var w in plan.ways)
        {
            float most = w.rank == SaltRank.Main ? 11f : 19f;
            if (w.rank is SaltRank.Dike or SaltRank.Lane or SaltRank.Thread) continue;
            for (float s = 0f; s <= w.Length; s += 2f)
            {
                var at = w.At(s).at;
                float lamp = plan.lamps.Min(l => Vector2.Distance(new Vector2(l.x, l.z), at));
                if (lamp > most) found.Add($"{w.name} at {at.x:0}, {at.y:0}: {lamp:0} m from a lamp");
            }
        }
        None(found);
    }

    [Test]
    public void BlueIsSweetWaterAndNothingElse()
    {
        static bool Blued(KitRecipe r) => r.near.Concat(r.within).Any(s => s.look == SaltParts.Blue) || r.grown.Any(g => g.look == SaltParts.Blue);
        var water = new[] { "the sweet cistern" };
        foreach (var (b, _, _) in Plan.buildings)
        {
            bool jars = b.kit is SaltQuarterKit.House or SaltQuarterKit.Shop or SaltQuarterKit.Vault or SaltQuarterKit.Gate;
            if (!jars) Assert.AreEqual(water.Contains(b.household.name), Blued(Made(b)), b.household.name);
            foreach (var look in Made(b).Looks) Assert.IsTrue(CityLooks.IsShared(look) || look.StartsWith("salt."), $"{b.household.name}: {look}");
        }
    }

    [Test]
    public void ItsTrianglesWholeAndPlainAreCounted()
    {
        var v = TestGroundVillages.Plan(SaltQuarter.Key);
        static int Of(IEnumerable<KitRecipe> some, bool plain)
        {
            var mesh = plain ? new KitMesh { plain = true, leavesWithin = true } : new KitMesh();
            foreach (var r in some) mesh.Add(r, Vector3.zero, Quaternion.identity);
            return mesh.Triangles;
        }
        int whole = 0, plain = 0;
        void Say(string what, int n, List<KitRecipe> some)
        {
            int w = Of(some, false), p = Of(some, true);
            whole += w;
            plain += p;
            TestContext.Out?.WriteLine($"| {what} | {n} | {w:N0} | {p:N0} |");
        }
        foreach (var g in v.buildings.GroupBy(b => b.kit)) Say(g.Key, g.Count(), g.Select(Made).ToList());
        foreach (var g in v.pieces.GroupBy(p => p.recipe.type).OrderByDescending(g => Of(g.Select(p => p.recipe), true))) Say(g.Key, g.Count(), g.Select(p => p.recipe).ToList());
        TestContext.Out?.WriteLine($"| the quarter | | {whole:N0} | {plain:N0} |");
        Assert.Less(plain, 300000);
        Assert.Less(whole, 1500000);
    }
}
