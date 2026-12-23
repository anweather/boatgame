// A person walks all of the chalk quarter on what is drawn: a body 0.3 m across and 1.7 m tall goes from the landing stage up the quay's steps, along every way and square to every door over the ground, the steps and past everything stood in the street; then in at every door and over every floor, up every stair and ladder to its head with room to stand, to every bed; a rise of a stair's step at most at a time.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ChalkWalkTests
{
    const float Tall = 1.7f, Around = 0.15f;

    static KitRecipe Made(SettlementBuilding b) => SettlementKinds.Make(b, CottageDress.Below(b, ChalkQuarter.HeightAt));

    sealed class Rooms
    {
        const float Cell = 0.1f, Rise = 0.04f, Step = 0.27f;
        readonly Vector3 lo;
        readonly int nx, ny, nz;
        readonly bool[] full;
        readonly HashSet<int> stood = new();
        readonly List<Vector3> reached = new();

        int At(int i, int j, int k) => (j * nx + i) * ny + k;

        public Rooms(SettlementBuilding b, KitRecipe r)
        {
            var drawn = r.Restyled(l => l);
            foreach (var l in r.Leaves) drawn.near.AddRange(l.Open);
            float ground = b.kit == ChalkQuarterKit.Mill ? CottageDress.Below(b, ChalkQuarter.HeightAt)(new Vector2(b.wide * 0.5f, 0f)) : -ChalkQuarterPlan.FloorOver;
            drawn.near.Add(new KitSolid(SolidShape.Box, ChalkParts.White, -1, new Vector3(b.wide * 0.5f, ground - 0.1f, -0.35f), new Vector3(b.wide, 0.2f, 1.1f), Quaternion.identity, 0));
            float top = r.storeys.Max(l => l.hi.y);
            lo = new Vector3(-0.6f, ground - 0.3f, -0.9f);
            nx = Mathf.CeilToInt((b.wide + 1.2f) / Cell);
            nz = Mathf.CeilToInt((b.deep + 1.4f) / Cell);
            ny = Mathf.CeilToInt((top + 1f - lo.y) / Rise);
            full = new bool[nx * ny * nz];
            foreach (var s in drawn.All)
            {
                s.Bounds(out var a, out var q);
                int I(float v, float from, float cell, int most) => Mathf.Clamp(Mathf.FloorToInt((v - from) / cell), 0, most - 1);
                if (q.x < lo.x || q.z < lo.z || q.y < lo.y || a.x > lo.x + nx * Cell || a.z > lo.z + nz * Cell || a.y > lo.y + ny * Rise) continue;
                for (int j = I(a.z, lo.z, Cell, nz); j <= I(q.z, lo.z, Cell, nz); j++)
                    for (int i = I(a.x, lo.x, Cell, nx); i <= I(q.x, lo.x, Cell, nx); i++)
                        for (int k = I(a.y, lo.y, Rise, ny); k <= I(q.y, lo.y, Rise, ny); k++)
                        {
                            if (full[At(i, j, k)]) continue;
                            var p = new Vector3(Mathf.Clamp(lo.x + (i + 0.5f) * Cell, a.x + 1e-3f, Mathf.Max(a.x + 1e-3f, q.x - 1e-3f)), Mathf.Clamp(lo.y + (k + 0.5f) * Rise, a.y + 1e-3f, Mathf.Max(a.y + 1e-3f, q.y - 1e-3f)), Mathf.Clamp(lo.z + (j + 0.5f) * Cell, a.z + 1e-3f, Mathf.Max(a.z + 1e-3f, q.z - 1e-3f)));
                            if (KitLeaf.Holds(s, p)) full[At(i, j, k)] = true;
                        }
            }
            foreach (var g in r.grown.Where(g => g.shown != GrownShown.Plain))
                for (int t = 0; t < g.triangles.Count; t += 3)
                {
                    Vector3 a = g.vertices[g.triangles[t]], u = g.vertices[g.triangles[t + 1]] - a, v = g.vertices[g.triangles[t + 2]] - a;
                    if (Mathf.Abs(Vector3.Cross(u, v).normalized.y) > 0.99f && a.y < 0.05f) continue;
                    int n = Mathf.CeilToInt(Mathf.Max(u.magnitude, v.magnitude) / 0.08f);
                    for (int p = 0; p <= n; p++)
                        for (int q = 0; q <= n - p; q++)
                        {
                            var at = a + u * ((float)p / Mathf.Max(1, n)) + v * ((float)q / Mathf.Max(1, n));
                            int i = Mathf.FloorToInt((at.x - lo.x) / Cell), j = Mathf.FloorToInt((at.z - lo.z) / Cell), k = Mathf.FloorToInt((at.y - lo.y) / Rise);
                            if (i >= 0 && j >= 0 && k >= 0 && i < nx && j < nz && k < ny) full[At(i, j, k)] = true;
                        }
                }
            var todo = new Queue<(int i, int j, int k)>();
            bool Try(int i, int j, float y)
            {
                if (i < 2 || j < 2 || i >= nx - 2 || j >= nz - 2) return true;
                int from = Mathf.Min(ny - 1, Mathf.FloorToInt((y + Step - lo.y) / Rise)), to = Mathf.Max(0, Mathf.FloorToInt((y - Step - lo.y) / Rise));
                for (int k = from; k >= to; k--)
                {
                    if (!full[At(i, j, k)]) continue;
                    if (Clear(i, j, k) && stood.Add(At(i, j, k))) todo.Enqueue((i, j, k));
                    return true;
                }
                return false;
            }
            Try(Mathf.FloorToInt((r.doors[0].at.x - lo.x) / Cell), Mathf.FloorToInt((-0.45f - lo.z) / Cell), ground);
            while (todo.Count > 0)
            {
                var (i, j, k) = todo.Dequeue();
                float y = lo.y + (k + 1) * Rise;
                reached.Add(new Vector3(lo.x + (i + 0.5f) * Cell, y, lo.z + (j + 0.5f) * Cell));
                foreach (var (a, c) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                    if (!Try(i + a, j + c, y)) Try(i + a * 2, j + c * 2, y);
            }
        }

        bool Clear(int i, int j, int k)
        {
            int from = k + Mathf.CeilToInt((Step + 0.05f) / Rise), to = Mathf.Min(ny - 1, k + Mathf.FloorToInt(Tall / Rise)), wide = Mathf.CeilToInt(Around / Cell);
            for (int a = -wide; a <= wide; a++)
                for (int b = -wide; b <= wide; b++)
                {
                    if (Mathf.Sqrt(a * a + b * b) * Cell > Around + 0.01f || i + a < 0 || j + b < 0 || i + a >= nx || j + b >= nz) continue;
                    for (int n = from; n <= to; n++) if (full[At(i + a, j + b, n)]) return false;
                }
            return true;
        }

        public float Floor(float y) => reached.Count(p => Mathf.Abs(p.y - y) < 0.16f) * Cell * Cell;

        public bool Near(Vector3 at, float within) => reached.Any(p => Mathf.Abs(p.y - at.y) < 0.4f && new Vector2(p.x - at.x, p.z - at.z).magnitude < within);

        public string Highest => reached.Count == 0 ? "never got in" : $"got no higher than {reached.OrderByDescending(p => p.y).First()}";
    }

    static IEnumerable<(float y, float least)> Floors(SettlementBuilding b) => b.kit switch
    {
        ChalkQuarterKit.House => Enumerable.Range(0, ChalkQuarterKit.Floors(b)).Select(k => (k * ChalkQuarterKit.Storey, k == 0 ? 7f : 5f)),
        ChalkQuarterKit.Cottage => new[] { (0f, 3.5f), (2.38f, 1.8f) },
        ChalkQuarterKit.Store => new[] { (0.72f, 20f), (3.67f, 25f) },
        ChalkQuarterKit.Works => new[] { (0f, 18f), (3.1f, 16f) },
        ChalkQuarterKit.Loft => new[] { (0f, 60f), (ChalkYardKit.LoftUp, 70f) },
        ChalkQuarterKit.Hall => new[] { (0f, 280f), (ChalkHall.GalleryUp, 45f) },
        ChalkQuarterKit.Mill => new[] { (ChalkYardKit.MillUp, 1.5f) },
        ChalkQuarterKit.Tower => new[] { (0f, 6f), (b.eaves, 8f) },
        _ => new[] { (0f, 10f) },
    };

    [Test]
    public void EveryRoomIsEnteredEveryStairClimbedAndEveryBedReached([ValueSource(typeof(ChalkQuarterKit), nameof(ChalkQuarterKit.Kinds))] string kind)
    {
        var found = new List<string>();
        System.Threading.Tasks.Parallel.ForEach(ChalkQuarter.Plan.buildings.Select(b => b.building).Where(b => b.kit == kind), b =>
        {
            var r = Made(b);
            var w = new Rooms(b, r);
            void Say(string what) { lock (found) found.Add($"{b.household.name}: {what}"); }
            foreach (var (y, least) in Floors(b)) if (w.Floor(y) < least) Say($"{w.Floor(y):0.0} m2 walked of its floor at {y:0.0} m; {w.Highest}");
            foreach (var q in r.rests.Where(q => q.lying))
            {
                float floor = Floors(b).Select(f => f.y).Where(y => y < q.at.y).DefaultIfEmpty(0f).Max();
                if (!w.Near(new Vector3(q.at.x, floor, q.at.z), 1.45f)) Say($"no way to its {q.piece} at {q.at}");
            }
        });
        Assert.IsEmpty(found, string.Join("\n", found.OrderBy(f => f)));
    }

    [Test]
    public void EveryDoorSwingsOpen()
    {
        var shut = new List<string>();
        foreach (var b in ChalkQuarter.Plan.buildings.Select(b => b.building))
        {
            var r = Made(b);
            foreach (var l in r.Leaves.Where(l => l.opens < 80f)) shut.Add($"{b.household.name}: its door opens {l.opens:0} degrees; it could swing {l.ClearTo(r):0} from {l.hinge}, there {l.FirstHit(KitLeaf.Near(r, l.hinge - Vector3.one * 4f, l.hinge + Vector3.one * 4f), l.ClearTo(r) + KitLeaf.Step)}");
        }
        Assert.IsEmpty(shut, string.Join("\n", shut));
    }

    sealed class Streets
    {
        const float Cell = 0.25f, Step = 0.32f, Bin = 4f;
        readonly Dictionary<(int, int), List<(KitLeaf.Boxed box, Quaternion back, Vector3 corner, Vector3 lo, Vector3 hi, string of)>> bins = new();
        public readonly HashSet<(int, int)> stood = new();
        public readonly Dictionary<string, int> stopped = new();

        void Add(KitRecipe r, Vector3 corner, float turn, string of, bool mirrored = false, float wide = 0f)
        {
            var by = Quaternion.Euler(0f, turn, 0f);
            var back = Quaternion.Euler(0f, -turn, 0f);
            foreach (var s in r.near.Concat(r.within))
            {
                s.Bounds(out var a, out var b);
                Vector3 lo = Vector3.one * float.MaxValue, hi = -lo;
                for (int k = 0; k < 8; k++)
                {
                    var p = corner + by * new Vector3((k & 1) == 0 ? a.x : b.x, (k & 2) == 0 ? a.y : b.y, (k & 4) == 0 ? a.z : b.z);
                    lo = Vector3.Min(lo, p);
                    hi = Vector3.Max(hi, p);
                }
                for (int i = Mathf.FloorToInt(lo.x / Bin); i <= Mathf.FloorToInt(hi.x / Bin); i++)
                    for (int j = Mathf.FloorToInt(lo.z / Bin); j <= Mathf.FloorToInt(hi.z / Bin); j++)
                    {
                        if (!bins.TryGetValue((i, j), out var l)) bins[(i, j)] = l = new();
                        l.Add((new KitLeaf.Boxed(s), back, corner, lo, hi, of));
                    }
            }
        }

        public Streets()
        {
            foreach (var (recipe, corner, turn) in TestGroundVillages.Plan(ChalkQuarter.Key).pieces) Add(recipe, corner, turn, recipe.type);
            foreach (var h in ChalkQuarter.Plan.buildings)
            {
                var c = CottageDress.Corner(h.building);
                Add(h.building.mirrored ? Flipped(Made(h.building), h.building.wide) : Made(h.building), new Vector3(c.x, h.building.floor, c.y), h.building.Turn, h.building.household.name);
            }
        }

        static KitRecipe Flipped(KitRecipe r, float wide)
        {
            var f = new KitRecipe(r.city, r.type, r.role, r.open, r.frontage, r.depth, r.seed);
            foreach (var s in r.near) f.near.Add(new KitSolid(s.shape, s.look, s.part, new Vector3(wide - s.at.x, s.at.y, s.at.z), s.size, new Quaternion(s.turn.x, -s.turn.y, -s.turn.z, s.turn.w), s.tris, s.course, s.bone));
            return f;
        }

        string Hit(Vector3 p)
        {
            if (!bins.TryGetValue((Mathf.FloorToInt(p.x / Bin), Mathf.FloorToInt(p.z / Bin)), out var l)) return null;
            foreach (var (box, back, corner, lo, hi, of) in l)
                if (p.x >= lo.x && p.x <= hi.x && p.y >= lo.y && p.y <= hi.y && p.z >= lo.z && p.z <= hi.z && box.Holds(back * (p - corner))) return of;
            return null;
        }

        float? Floor(float x, float z, float y)
        {
            float g = ChalkQuarter.HeightAt(x, z);
            for (float h = y + Step; h > Mathf.Max(g, y - Step); h -= 0.04f) if (Hit(new Vector3(x, h, z)) != null) return h;
            return Mathf.Abs(g - y) <= Step && g > -0.2f ? g : null;
        }

        string Blocked(float x, float z, float y)
        {
            for (float h = Step + 0.06f; h <= Tall; h += 0.12f)
                foreach (var (a, b) in new[] { (0f, 0f), (Around, 0f), (-Around, 0f), (0f, Around), (0f, -Around) })
                    if (Hit(new Vector3(x + a, y + h, z + b)) is { } of) return of;
            return null;
        }

        public void Walk(Vector3 from)
        {
            var todo = new Queue<(int i, int j, float y)>();
            var town = ChalkQuarter.Plan;
            void Try(int i, int j, float y)
            {
                if (stood.Contains((i, j))) return;
                float x = i * Cell, z = j * Cell;
                var p = new Vector2(x, z);
                bool stage = x > 297f && x < 302f && z > 199.5f && z < 214.5f;
                bool yard = ChalkQuarterGround.Slip(p) is var (u, v) && u > 2f && u < 66f && Mathf.Abs(v) < ChalkQuarterGround.YardHalf;
                if (!stage && !yard && !town.ways.Any(w => w.Nearest(p, out _) < w.half + 1f) && !town.squares.Concat(town.greens).Any(s => s.Off(p) < 1f) && !town.buildings.Any(b => ChalkQuarterPlan.Outside(b.building, p) < 1.3f)) return;
                if (Floor(x, z, y) is not { } f) return;
                if (Blocked(x, z, f) is { } of)
                {
                    stopped[of] = stopped.GetValueOrDefault(of) + 1;
                    return;
                }
                stood.Add((i, j));
                todo.Enqueue((i, j, f));
            }
            Try(Mathf.RoundToInt(from.x / Cell), Mathf.RoundToInt(from.z / Cell), from.y);
            while (todo.Count > 0)
            {
                var (i, j, y) = todo.Dequeue();
                foreach (var (a, b) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) Try(i + a, j + b, y);
            }
        }

        public bool Near(Vector2 p, float within)
        {
            int n = Mathf.CeilToInt(within / Cell), ci = Mathf.RoundToInt(p.x / Cell), cj = Mathf.RoundToInt(p.y / Cell);
            for (int i = -n; i <= n; i++) for (int j = -n; j <= n; j++) if (stood.Contains((ci + i, cj + j)) && new Vector2(i, j).magnitude * Cell <= within) return true;
            return false;
        }
    }

    [Test]
    public void FromTheLandingAPersonWalksEveryWayToEveryDoor()
    {
        var s = new Streets();
        s.Walk(new Vector3(299.5f, 0.62f, 203f));
        var found = new List<string>();
        foreach (var w in ChalkQuarter.Plan.ways)
            for (float at = 0.5f; at < w.Length - 0.5f; at += 1f)
                if (!s.Near(w.At(at).at, Mathf.Min(1f, w.half + 0.2f))) found.Add($"{w.name} is not walked at {at:0} m {w.At(at).at}");
        foreach (var h in ChalkQuarter.Plan.buildings)
        {
            var b = h.building;
            var r = Made(b);
            var d = CottageDress.World(b, new Vector3(b.mirrored ? b.wide - r.doors[0].at.x : r.doors[0].at.x, 0f, -0.45f));
            if (!s.Near(new Vector2(d.x, d.z), 0.5f)) found.Add($"{b.household.name}: its door is not come to at ({d.x:0.0}, {d.z:0.0})");
        }
        foreach (var g in ChalkQuarter.Plan.greens) if (!s.Near(g.at, 2f)) found.Add($"{g.name} is not come to");
        TestContext.Out?.WriteLine($"{s.stood.Count * 0.0625f:0} m2 walked; stopped by {string.Join(", ", s.stopped.OrderByDescending(k => k.Value).Take(14).Select(k => $"{k.Key} {k.Value}"))}");
        Assert.IsEmpty(found, string.Join("\n", found.Take(60)));
    }
}
