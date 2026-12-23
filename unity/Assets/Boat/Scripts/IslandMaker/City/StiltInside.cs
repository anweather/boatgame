using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Where everything stands in the stilt quarter's rooms (docs/design/studies/city-from-ground/quarters/stilt/inside/): a room as a rectangle of floor with its doorways, windows and the roof over it (StiltRoom), in which each thing is stood against a wall or free, at the nearest place to where its household wants it that overlaps nothing, keeps clear of the doors' swing, the windows and the slope of the roof, and leaves a person a way from the door to the front of everything stood before it; and the homes laid so by who lives in them (StiltInside): a loft under the ridge with its steep stair when there are more than two sleepers to a room deep enough, a bed for each of them, the hearth clear of the loft, the trade by the light, the table by the fire, water, stores, clothes, and the one thing that is only theirs. The raft hut's, the shops' and the store's rooms too. All of it goes into the recipe's inside list, which is drawn only near, and its light into its lits.
public sealed class StiltRoom
{
    public const int Front = 0, Right = 1, Back = 2, Left = 3;
    public const float Cell = 0.1f, Body = 0.22f, UseReach = 0.45f;

    readonly struct Taken
    {
        public readonly Vector3 lo, hi;

        public Taken(Vector3 lo, Vector3 hi)
        {
            this.lo = lo;
            this.hi = hi;
        }
    }

    public readonly KitRecipe r;
    public readonly float x0, z0, x1, z1, y;
    readonly Func<float, float, float> ceiling;
    readonly List<Taken> taken = new(), keep = new();
    readonly List<(int wall, float from, float to, float sill, float top)> windows = new();
    readonly List<(Vector2 lo, Vector2 hi)> fronts = new();
    readonly List<Vector2> from = new();
    public readonly List<string> left = new();
    public float Turned { get; private set; }

    public StiltRoom(KitRecipe r, float x0, float z0, float x1, float z1, float y, Func<float, float, float> ceiling)
    {
        this.r = r;
        this.x0 = x0;
        this.z0 = z0;
        this.x1 = x1;
        this.z1 = z1;
        this.y = y;
        this.ceiling = ceiling;
    }

    public Vector2 Middle => new((x0 + x1) * 0.5f, (z0 + z1) * 0.5f);

    public void Door(int wall, float middle, float wide, float deep)
    {
        float a = middle - wide * 0.5f, b = middle + wide * 0.5f;
        var (lo, hi) = wall switch
        {
            Front => (new Vector2(a, z0), new Vector2(b, z0 + deep)),
            Back => (new Vector2(a, z1 - deep), new Vector2(b, z1)),
            Left => (new Vector2(x0, a), new Vector2(x0 + deep, b)),
            _ => (new Vector2(x1 - deep, a), new Vector2(x1, b)),
        };
        Keep(lo, hi);
        fronts.Add((lo - Vector2.one * 0.05f, hi + Vector2.one * 0.05f));
        if (from.Count == 0) from.Add(wall switch { Front => new Vector2(middle, z0 + 0.3f), Back => new Vector2(middle, z1 - 0.3f), Left => new Vector2(x0 + 0.3f, middle), _ => new Vector2(x1 - 0.3f, middle) });
    }

    public void Keep(Vector2 lo, Vector2 hi, float up = 0f, float high = 1.95f) => keep.Add(new Taken(new Vector3(lo.x, up, lo.y), new Vector3(hi.x, high, hi.y)));

    public void Block(Vector2 lo, Vector2 hi, float up = 0f, float high = 2f) => taken.Add(new Taken(new Vector3(lo.x, up, lo.y), new Vector3(hi.x, high, hi.y)));

    public void Must(Vector2 lo, Vector2 hi) => fronts.Add((lo, hi));

    public void Window(int wall, float middle, float wide, float sill, float high) => windows.Add((wall, middle - wide * 0.5f, middle + wide * 0.5f, sill, sill + high));

    public Vector2? Light()
    {
        if (windows.Count == 0) return null;
        var w = windows.OrderByDescending(v => v.to - v.from - (v.wall == Back ? 0.3f : 0f)).First();
        float m = (w.from + w.to) * 0.5f;
        return w.wall switch { Front => new Vector2(m, z0), Back => new Vector2(m, z1), Left => new Vector2(x0, m), _ => new Vector2(x1, m) };
    }

    static bool Over(Vector3 alo, Vector3 ahi, Vector3 blo, Vector3 bhi, float gap) => alo.x < bhi.x + gap && ahi.x > blo.x - gap && alo.z < bhi.z + gap && ahi.z > blo.z - gap && alo.y < bhi.y && ahi.y > blo.y;

    static (Vector3 lo, Vector3 hi) BoundsOf(KitRecipe piece)
    {
        var lo = new Vector3(0f, float.MaxValue, 0f);
        var hi = new Vector3(piece.frontage, float.MinValue, piece.depth);
        foreach (var s in piece.near)
        {
            s.Bounds(out var a, out var b);
            lo.y = Mathf.Min(lo.y, a.y);
            hi.y = Mathf.Max(hi.y, b.y);
        }
        return (lo, hi);
    }

    bool Fits(Vector3 lo, Vector3 hi, int wall, float gap)
    {
        if (lo.x < x0 - 0.001f || hi.x > x1 + 0.001f || lo.z < z0 - 0.001f || hi.z > z1 + 0.001f) return false;
        foreach (var k in keep) if (Over(lo, hi, k.lo, k.hi, 0f)) return false;
        foreach (var t in taken) if (Over(lo, hi, t.lo, t.hi, gap)) return false;
        foreach (var w in windows)
        {
            bool at = w.wall switch { Front => lo.z < z0 + 0.2f, Back => hi.z > z1 - 0.2f, Left => lo.x < x0 + 0.2f, _ => hi.x > x1 - 0.2f };
            float a = w.wall is Front or Back ? lo.x : lo.z, b = w.wall is Front or Back ? hi.x : hi.z;
            if (at && a < w.to && b > w.from && hi.y > w.sill + 0.06f && lo.y < w.top) return false;
        }
        if (ceiling != null)
            foreach (float x in new[] { lo.x, (lo.x + hi.x) * 0.5f, hi.x })
                foreach (float z in new[] { lo.z, (lo.z + hi.z) * 0.5f, hi.z })
                    if (hi.y > ceiling(x, z) - y) return false;
        return true;
    }

    public bool Free(Vector2 at, float half) => Fits(new Vector3(at.x - half, 0.001f, at.y - half), new Vector3(at.x + half, 0.05f, at.y + half), -1, 0f);

    int nx, nz;
    bool[] shut;

    void Grid(Taken? more)
    {
        nx = Mathf.CeilToInt((x1 - x0) / Cell);
        nz = Mathf.CeilToInt((z1 - z0) / Cell);
        shut = new bool[nx * nz];
        for (int j = 0; j < nz; j++)
            for (int i = 0; i < nx; i++)
            {
                float x = x0 + (i + 0.5f) * Cell, z = z0 + (j + 0.5f) * Cell;
                shut[j * nx + i] = x < x0 + Body || x > x1 - Body || z < z0 + Body || z > z1 - Body || ceiling != null && ceiling(x, z) - y < 1.75f;
            }
        void Lay(Taken t)
        {
            if (t.lo.y > 1.85f || t.hi.y < 0.06f) return;
            for (int j = Mathf.Max(0, Mathf.FloorToInt((t.lo.z - Body - z0) / Cell)); j < nz && z0 + (j + 0.5f) * Cell < t.hi.z + Body; j++)
                for (int i = Mathf.Max(0, Mathf.FloorToInt((t.lo.x - Body - x0) / Cell)); i < nx && x0 + (i + 0.5f) * Cell < t.hi.x + Body; i++)
                {
                    float x = x0 + (i + 0.5f) * Cell, z = z0 + (j + 0.5f) * Cell, dx = Mathf.Max(0f, Mathf.Max(t.lo.x - x, x - t.hi.x)), dz = Mathf.Max(0f, Mathf.Max(t.lo.z - z, z - t.hi.z));
                    if (dx * dx + dz * dz < Body * Body) shut[j * nx + i] = true;
                }
        }
        foreach (var t in taken) Lay(t);
        if (more is { } m) Lay(m);
    }

    bool Walked(Taken? more, (Vector2 lo, Vector2 hi)? also)
    {
        Grid(more);
        var seen = new bool[nx * nz];
        var todo = new Queue<int>();
        foreach (var f in from)
        {
            int i = Mathf.Clamp(Mathf.FloorToInt((f.x - x0) / Cell), 0, nx - 1), j = Mathf.Clamp(Mathf.FloorToInt((f.y - z0) / Cell), 0, nz - 1);
            if (shut[j * nx + i]) return false;
            seen[j * nx + i] = true;
            todo.Enqueue(j * nx + i);
        }
        while (todo.Count > 0)
        {
            int k = todo.Dequeue(), i = k % nx, j = k / nx;
            void Step(int a, int b)
            {
                if (a < 0 || b < 0 || a >= nx || b >= nz) return;
                int n = b * nx + a;
                if (shut[n] || seen[n]) return;
                seen[n] = true;
                todo.Enqueue(n);
            }
            Step(i + 1, j);
            Step(i - 1, j);
            Step(i, j + 1);
            Step(i, j - 1);
        }
        bool Reached((Vector2 lo, Vector2 hi) f)
        {
            for (int j = Mathf.Max(0, Mathf.FloorToInt((f.lo.y - z0) / Cell)); j < nz && z0 + (j + 0.5f) * Cell <= f.hi.y; j++)
                for (int i = Mathf.Max(0, Mathf.FloorToInt((f.lo.x - x0) / Cell)); i < nx && x0 + (i + 0.5f) * Cell <= f.hi.x; i++)
                    if (seen[j * nx + i]) return true;
            return false;
        }
        foreach (var f in fronts) if (!Reached(f)) return false;
        return also is not { } o || Reached(o);
    }

    static (Vector3 at, float turn) Against(int wall, StiltRoom o, float along, float deep, float off) => wall switch
    {
        Front => (new Vector3(along, 0f, o.z0 + deep * 0.5f + off), 180f),
        Back => (new Vector3(along, 0f, o.z1 - deep * 0.5f - off), 0f),
        Left => (new Vector3(o.x0 + deep * 0.5f + off, 0f, along), 270f),
        _ => (new Vector3(o.x1 - deep * 0.5f - off, 0f, along), 90f),
    };

    public Vector3? Stand(KitRecipe piece, Vector2 wish, int[] walls = null, float up = 0f, bool must = false, float gap = 0.03f, bool reached = true, float askew = 0f)
    {
        if (piece == null) return null;
        var (blo, bhi) = BoundsOf(piece);
        var tries = new List<(float score, Vector3 at, float turn, int wall)>();
        if (walls != null)
            foreach (int wall in walls)
            {
                bool flat = wall is Front or Back;
                float a = (flat ? x0 : z0) + piece.frontage * 0.5f, b = (flat ? x1 : z1) - piece.frontage * 0.5f, off = askew > 0f ? 0.05f : 0.012f;
                for (float s = a; s <= b + 1e-4f; s += 0.08f)
                {
                    var (at, turn) = Against(wall, this, s, piece.depth, off);
                    tries.Add((Vector2.Distance(new Vector2(at.x, at.z), wish), at, turn, wall));
                }
            }
        else
            for (float x = x0 + 0.3f; x < x1 - 0.3f; x += 0.1f)
                for (float z = z0 + 0.3f; z < z1 - 0.3f; z += 0.1f)
                    foreach (float turn in new[] { 0f, 90f }) tries.Add((Vector2.Distance(new Vector2(x, z), wish) + (turn > 0f ? 0.04f : 0f), new Vector3(x, 0f, z), turn, -1));
        tries.Sort((p, q) => p.score != q.score ? p.score.CompareTo(q.score) : p.turn != q.turn ? p.turn.CompareTo(q.turn) : p.at.x != q.at.x ? p.at.x.CompareTo(q.at.x) : p.at.z.CompareTo(q.at.z));
        int walked = 0;
        foreach (var (_, at, turn, wall) in tries)
        {
            bool across = turn is 90f or 270f;
            float hw = (across ? piece.depth : piece.frontage) * 0.5f, hd = (across ? piece.frontage : piece.depth) * 0.5f;
            Vector3 lo = new(at.x - hw, up + blo.y, at.z - hd), hi = new(at.x + hw, up + bhi.y, at.z + hd);
            if (!Fits(lo, hi, wall, gap)) continue;
            bool floor = lo.y < 1.85f && hi.y > 0.06f;
            (Vector2, Vector2)? front = null;
            if (reached)
            {
                var f = turn switch { 180f => (new Vector2(lo.x, hi.z), new Vector2(hi.x, hi.z + UseReach)), 0f => (new Vector2(lo.x, lo.z - UseReach), new Vector2(hi.x, lo.z)), 270f => (new Vector2(hi.x, lo.z), new Vector2(hi.x + UseReach, hi.z)), _ => (new Vector2(lo.x - UseReach, lo.z), new Vector2(lo.x, hi.z)) };
                front = f;
            }
            if (floor || reached)
            {
                if (++walked > 60) break;
                if (!Walked(floor ? new Taken(lo, hi) : null, front)) continue;
            }
            taken.Add(new Taken(lo, hi));
            if (front is { } kept) fronts.Add(kept);
            Turned = turn;
            Set(piece, at.x, at.z, turn + askew * (U(piece.seed, 3, 7301) - 0.5f), up);
            return new Vector3(at.x, up, at.z);
        }
        if (must) left.Add(piece.type);
        return null;
    }

    static float U(int seed, int k, int salt) => StiltParts.U(seed, k, salt);

    public Vector3 Set(KitRecipe piece, float x, float z, float turn, float up = 0f)
    {
        bool was = r.Inside;
        r.Inside = true;
        r.Place(piece, x, z, turn, y + up);
        r.Inside = was;
        return new Vector3(x, y + up, z);
    }

    public static Vector3 FireOf(KitRecipe piece, Vector3 at, float turn) => at + Quaternion.Euler(0f, turn, 0f) * (piece.fire.Value - new Vector3(piece.frontage * 0.5f, 0f, piece.depth * 0.5f));
}

public static class StiltInside
{
    const string Mangrove = StiltParts.Mangrove, Black = StiltParts.Black, Mud = StiltParts.Mud, Shell = StiltParts.Shell, Tannin = StiltParts.Tannin, Wax = StiltParts.Wax, Grey = StiltParts.GreyPole, Pale = StiltParts.Pale;
    public const float LoftUp = 0.1f, StairRun = 0.16f, StairWide = 0.86f, StairClear = 0.45f, Joist = 0.14f, Window = 0.85f, WindowOut = 0.15f, DoorOut = 0.3f, PlatformUp = 0.34f;
    static readonly int[] AnyWall = { StiltRoom.Front, StiltRoom.Right, StiltRoom.Back, StiltRoom.Left };

    static float U(int seed, int k, int salt) => StiltParts.U(seed, k, salt);

    sealed class Kept
    {
        public List<KitSolid> solids;
        public List<KitPart> parts;
        public List<string> looks;
        public List<KitRest> rests;
        public List<string> placed;
        public List<(string, Vector3, Vector3)> placedAt;
        public List<KitStorey> storeys;
        public List<KitSolid> glows;
        public List<string> left;
        public List<KitMark> marks;
        public List<GrownSkin> grown;
        public List<KitSolid> within;
        public List<(string, int, int)> placedInside;
        public bool hungFirst;
    }

    static List<GrownSkin> GrownSince(KitRecipe r, Dictionary<GrownSkin, (int vertices, int triangles)> before)
    {
        var added = new List<GrownSkin>();
        foreach (var g in r.grown)
        {
            var (v, t) = before.TryGetValue(g, out var was) ? was : (0, 0);
            if (g.triangles.Count == t && g.vertices.Count == v) continue;
            var part = new GrownSkin(g.look, g.shown, g.within);
            part.vertices.AddRange(g.vertices.Skip(v));
            part.normals.AddRange(g.normals.Skip(v));
            part.uvs.AddRange(g.uvs.Skip(v));
            part.triangles.AddRange(g.triangles.Skip(t).Select(i => i - v));
            added.Add(part);
        }
        return added;
    }

    static void GrowAgain(KitRecipe r, List<GrownSkin> added)
    {
        foreach (var part in added)
        {
            var g = r.grown.Find(o => o.look == part.look && o.shown == part.shown && o.within == part.within);
            if (g == null) r.grown.Add(g = new GrownSkin(part.look, part.shown, part.within));
            int v = g.vertices.Count;
            g.vertices.AddRange(part.vertices);
            g.normals.AddRange(part.normals);
            for (int i = 0; i < part.uvs.Count; i++) GrownSkin.Lay(g.uvs, v + i, part.uvs[i]);
            g.triangles.AddRange(part.triangles.Select(i => i + v));
        }
    }

    static readonly ConcurrentDictionary<string, Kept> kept = new();

    public static IReadOnlyList<string> LeftOut(SettlementBuilding h)
    {
        SettlementKinds.Make(h);
        return kept.TryGetValue(KeyOf(h), out var k) ? k.left : new List<string>();
    }

    static string KeyOf(SettlementBuilding h) => $"{h.kit}|{h.seed}|{h.household.name}|{h.wide}|{h.deep}|{h.household.people}";

    public static void Furnish(KitRecipe r, SettlementBuilding h, Func<List<string>> lay)
    {
        int parts = r.parts.Count, rests = r.rests.Count, placed = r.placed.Count, at = r.placedAt.Count, glows = r.glows.Count, marks = r.marks.Count, within = r.within.Count, placedInside = r.placedInside.Count;
        if (kept.TryGetValue(KeyOf(h), out var k))
        {
            if (k.hungFirst) _ = r.Leaves;
            foreach (var s in k.solids) r.inside.Add(s.Moved(Quaternion.identity, Vector3.zero, s.part < 0 ? -1 : s.part + parts));
            r.parts.AddRange(k.parts);
            r.partLooks.AddRange(k.looks);
            r.rests.AddRange(k.rests);
            r.placed.AddRange(k.placed);
            r.placedAt.AddRange(k.placedAt);
            r.storeys.AddRange(k.storeys);
            r.glows.AddRange(k.glows);
            r.marks.AddRange(k.marks);
            foreach (var s in k.within) r.within.Add(s.Moved(Quaternion.identity, Vector3.zero, s.part < 0 ? -1 : s.part + parts));
            r.placedInside.AddRange(k.placedInside);
            GrowAgain(r, k.grown);
            return;
        }
        var skins = r.grown.ToDictionary(g => g, g => (g.vertices.Count, g.triangles.Count));
        var left = lay();
        kept[KeyOf(h)] = new Kept
        {
            solids = r.inside.Select(s => s.Moved(Quaternion.identity, Vector3.zero, s.part < 0 ? -1 : s.part - parts)).ToList(),
            parts = r.parts.Skip(parts).ToList(),
            looks = r.partLooks.Skip(parts).ToList(),
            rests = r.rests.Skip(rests).ToList(),
            placed = r.placed.Skip(placed).ToList(),
            placedAt = r.placedAt.Skip(at).ToList(),
            storeys = r.storeys.ToList(),
            glows = r.glows.Skip(glows).ToList(),
            marks = r.marks.Skip(marks).ToList(),
            within = r.within.Skip(within).Select(s => s.Moved(Quaternion.identity, Vector3.zero, s.part < 0 ? -1 : s.part - parts)).ToList(),
            placedInside = r.placedInside.Skip(placedInside).ToList(),
            grown = GrownSince(r, skins),
            hungFirst = r.AllHung,
            left = left,
        };
    }

    public static void Poles(KitRecipe r, StiltParts.Roof f, float l0, float l1, float inner0, float inner1, float every = 0.95f)
    {
        bool was = r.Within;
        r.Within = true;
        r.Begin(KitPart.Beam, Grey);
        Vector3 On(int side, float v, float l)
        {
            var p = f.At(side, v, f.TAt(l));
            return f.alongZ ? new Vector3(p.x, p.y - 0.17f, l) : new Vector3(l, p.y - 0.17f, p.z);
        }
        float low = 1f - ((inner1 - inner0) * 0.5f + 0.06f) / f.Half;
        int n = Mathf.Max(2, Mathf.RoundToInt((l1 - l0) / every));
        for (int side = -1; side <= 1; side += 2)
        {
            for (int k = 0; k <= n; k++)
            {
                float l = Mathf.Lerp(l0 + 0.08f, l1 - 0.08f, (float)k / n);
                for (int j = 0; j < 3; j++) StiltParts.Bar(r, k % 2 == 0 ? Grey : Mangrove, On(side, Mathf.Lerp(low, 0.985f, j / 3f), l), On(side, Mathf.Lerp(low, 0.985f, (j + 1f) / 3f), l), 0.075f);
            }
            for (int j = 1; j < 5; j++)
            {
                float v = Mathf.Lerp(low, 1f, j / 5f);
                for (int k = 0; k < 3; k++) StiltParts.Bar(r, Grey, On(side, v, Mathf.Lerp(l0, l1, k / 3f)) + Vector3.up * 0.06f, On(side, v, Mathf.Lerp(l0, l1, (k + 1f) / 3f)) + Vector3.up * 0.06f, 0.045f);
            }
        }
        var alongRidge = f.alongZ ? Vector3.forward : Vector3.right;
        foreach (float l in new[] { l0 + 0.02f, l1 - 0.02f })
            for (int side = -1; side <= 1; side += 2)
                for (int j = 0; j < 4; j++) StiltParts.Slat(r, Mangrove, On(side, Mathf.Lerp(low, 1f, j / 4f), l), On(side, Mathf.Lerp(low, 1f, (j + 1f) / 4f), l), 0.34f, 0.04f, alongRidge);
        for (int k = 0; k < 4; k++) StiltParts.Bar(r, Mangrove, On(1, 1f, Mathf.Lerp(l0, l1, k / 4f)), On(1, 1f, Mathf.Lerp(l0, l1, (k + 1f) / 4f)), 0.12f);
        r.Within = was;
    }

    public static Func<float, float, float> Under(StiltParts.Roof f) => (x, z) =>
    {
        float a = f.alongZ ? x : z, l = f.alongZ ? z : x, v = Mathf.Clamp01(1f - Mathf.Abs(a - (f.a0 + f.a1) * 0.5f) / f.Half);
        return f.High(v, f.TAt(l)) - 0.24f;
    };

    static float DoorSpan(KitRecipe r, float x0, float x1, float door, float wide, out float from, out float to)
    {
        from = door - wide * 0.5f - 0.02f;
        to = door + wide * 0.5f + 0.02f;
        float deep = 0.75f;
        foreach (var l in r.Leaves)
        {
            l.Reached(out var lo, out var hi);
            from = Mathf.Min(from, lo.x - 0.02f);
            to = Mathf.Max(to, hi.x + 0.02f);
            deep = Mathf.Max(deep, l.wide + 0.1f);
        }
        from = Mathf.Max(from, x0);
        to = Mathf.Min(to, x1);
        return deep;
    }

    public static void Lamped(KitRecipe r, KitStorey lit, StiltRoom room, Vector2 over, float hook, float hang, int seed)
    {
        var lamp = StiltThings.Lamp(seed, hook - hang);
        var at = room.Set(lamp, over.x, over.y, 0f, hook - StiltThings.Hook - room.y);
        lit.lamp = StiltRoom.FireOf(lamp, at, 0f);
        r.Glow(SolidShape.Round, CityLooks.Glow, lit.lamp.Value - Vector3.up * 0.02f, new Vector3(0.1f, 0.15f, 0.1f), Quaternion.identity);
    }

    static void Hearthed(KitRecipe r, KitStorey lit, StiltRoom room, Vector2 wish, int seed, string drying, int[] walls = null, bool small = false)
    {
        var fire = StiltThings.Hearth(seed, !small, drying, small);
        var at = room.Stand(fire, wish, walls, 0f, small);
        if (at == null && !small)
        {
            fire = StiltThings.Hearth(seed, false, drying, true);
            at = room.Stand(fire, wish, AnyWall, 0f, true, 0.01f);
        }
        if (at is not { } p) return;
        lit.fire = StiltRoom.FireOf(fire, new Vector3(p.x, room.y, p.z), room.Turned) + Vector3.up * 0.12f;
        lit.flame = lit.fire;
        lit.fireMost = 1f;
        room.Stand(StiltThings.Wood(seed + 1), new Vector2(p.x, p.z), walls ?? AnyWall, 0f, false, 0.02f, false);
    }

    readonly struct LoftPlan
    {
        public readonly bool low, near;
        public readonly float edge, start, top, end;

        public LoftPlan(bool low, bool near, float edge, float start, float top, float end)
        {
            this.low = low;
            this.near = near;
            this.edge = edge;
            this.start = start;
            this.top = top;
            this.end = end;
        }
    }

    public static void House(KitRecipe r, SettlementBuilding h, StiltParts.Roof f, float x0, float z0, float x1, float z1, float top, float door, float wide, float back, IReadOnlyList<(int wall, StiltParts.Hole hole)> windows)
    {
        const float t = 0.07f;
        (x0, z0, x1, z1) = (x0 + t, z0 + t, x1 - t, z1 - t);
        int seed = h.seed, people = Mathf.Max(1, h.household.people);
        bool inn = h.household.use == StiltQuarterKit.Inn, rich = h.household.standing == Standing.High, poor = h.household.standing == Standing.Low, alongZ = f.alongZ;
        var ceiling = Under(f);
        var room = new StiltRoom(r, x0, z0, x1, z1, 0f, ceiling);
        float deep = DoorSpan(r, x0, x1, door, wide, out float da, out float db);
        room.Door(StiltRoom.Front, (da + db) * 0.5f, db - da, deep);
        room.Keep(new Vector2(door - 0.32f, z0), new Vector2(door + 0.32f, z0 + 1.7f));
        room.Door(StiltRoom.Back, back, 0.9f, 0.5f);
        foreach (var (wall, hole) in windows) room.Window(wall, hole.Middle, hole.wide + 0.1f, hole.y, hole.high);
        var lit = new KitStorey { lo = new Vector3(x0, 0f, z0), hi = new Vector3(x1, f.High(1f, 0f) + 0.3f, z1), faces = true, doors = { new Vector3(door, 1f, z0 - t - DoorOut), new Vector3(back, 1f, z1 + t + DoorOut) } };
        foreach (var (wall, hole) in windows.Where(w => w.hole.y > 0.3f).OrderByDescending(w => w.hole.wide * w.hole.high).Take(4))
        {
            float m = hole.Middle, y = hole.y + hole.high * 0.5f;
            lit.Open(wall switch { StiltRoom.Front => (new Vector3(m, y, z0 - WindowOut), Window), StiltRoom.Left => (new Vector3(x0 - WindowOut, y, m), Window), _ => (new Vector3(x1 + WindowOut, y, m), Window) });
        }

        float l0 = alongZ ? z0 : x0, l1 = alongZ ? z1 : x1, a0 = alongZ ? x0 : z0, a1 = alongZ ? x1 : z1, mid = (a0 + a1) * 0.5f, up = top + LoftUp;
        Vector3 P(float a, float y, float l) => alongZ ? new Vector3(a, y, l) : new Vector3(l, y, a);
        LoftPlan? loft = null;
        if (people >= 4 && l1 - l0 >= (people > 4 ? 3.84f : 4.4f))
        {
            float run = StairRun * (Mathf.CeilToInt(up / 0.21f) - 1), best = float.MaxValue;
            foreach (bool low in new[] { false, true })
                foreach (bool near in new[] { false, true })
                    foreach (float length in new[] { 2.4f, 2.2f, 2f, 1.86f })
                    {
                        if (alongZ && low || l1 - l0 - length < 1.95f) continue;
                        float edge = low ? l0 + length : l1 - length, s0 = low ? edge : edge - StairWide, s1 = low ? edge + StairWide : edge, sign = near ? 1f : -1f;
                        float topAt = mid + sign * 0.05f, start = topAt - sign * run, end = topAt + sign * 0.66f;
                        if (near ? start < a0 + StairClear : start > a1 - StairClear) (start, topAt, end) = near ? (a0 + StairClear, a0 + StairClear + run, a0 + StairClear + 0.66f + run) : (a1 - StairClear, a1 - StairClear - run, a1 - StairClear - 0.66f - run);
                        float a = Mathf.Min(start - sign * 0.5f, topAt), b = Mathf.Max(start - sign * 0.5f, topAt), bad = 0f;
                        void Clash(float lo, float hi, float from, float to, bool wallLow)
                        {
                            if (alongZ)
                            {
                                if (lo < b && hi > a && from < s1 && to > s0) bad += 10f;
                            }
                            else if (lo < s1 && hi > s0 && (wallLow ? a < z0 + deep : b > z1 - 0.55f)) bad += 10f;
                        }
                        Clash(da, db, z0, z0 + deep, true);
                        Clash(back - 0.45f, back + 0.45f, z1 - 0.55f, z1, false);
                        if (!alongZ && (low ? door < edge : door > edge)) bad += 3f;
                        if (alongZ) bad += (near ? back < mid : back > mid) ? 0.5f : 0f;
                        bad += Mathf.Abs(length - 2.2f) * 0.6f + 0.2f * U(seed, (low ? 2 : 0) + (near ? 1 : 0), 7311);
                        if (bad < best) (best, loft) = (bad, new LoftPlan(low, near, edge, start, topAt, end));
                    }
            if (best >= 10f) loft = null;
        }

        int beds = people;
        if (loft is { } o)
        {
            float far = o.low ? l0 : l1, s0 = o.low ? o.edge : o.edge - StairWide, s1 = o.low ? o.edge + StairWide : o.edge, sign = o.near ? 1f : -1f;
            r.Inside = true;
            Loft(r, P, o, a0, a1, far, s0, s1, up, seed, alongZ ? (0f, 0f) : (da, db));
            r.Inside = false;
            Vector2 Q(float a, float l) => alongZ ? new Vector2(a, l) : new Vector2(l, a);
            void Rect(float a, float b, float c, float d, Action<Vector2, Vector2> lay) => lay(Vector2.Min(Q(a, c), Q(b, d)), Vector2.Max(Q(a, c), Q(b, d)));
            float past = Mathf.Lerp(o.start, o.top, 0.8f);
            Rect(o.start - sign * 0.44f, past, s0, s1, (lo, hi) => room.Block(lo, hi, 0f, 2.3f));
            Rect(o.start, o.end, s0, s1, (lo, hi) => room.Block(lo, hi, 2.05f, up + 1.95f));
            Rect(o.start - sign * 0.42f, o.start + sign * 0.1f, o.low ? s1 : s0 - 0.5f, o.low ? s1 + 0.5f : s0, (lo, hi) => room.Keep(lo, hi));
            Rect(o.start - sign * 0.36f, o.start - sign * 0.06f, o.low ? s1 + 0.1f : s0 - 0.4f, o.low ? s1 + 0.4f : s0 - 0.1f, (lo, hi) => room.Must(lo, hi));
            Rect(a0, a1, Mathf.Min(far, o.edge), Mathf.Max(far, o.edge), (lo, hi) => room.Block(lo, hi, up - Joist - 0.08f, up + 2f));
            float intoLoft = o.low ? -1f : 1f, stands = (o.low ? s1 : s0) + 0.05f * intoLoft, holds = o.edge + 0.08f * intoLoft;
            foreach (var (a, l) in new[] { (o.end - 0.04f * sign, stands), (a0 + 0.08f, holds), (a1 - 0.08f, holds) }) Rect(a - 0.07f, a + 0.07f, l - 0.07f, l + 0.07f, (lo, hi) => room.Block(lo, hi, 0f, 2.3f));
            float g0 = Mathf.Min(far, o.edge), g1 = Mathf.Max(far, o.edge);
            var over = alongZ ? new StiltRoom(r, x0, g0, x1, g1, up, ceiling) : new StiltRoom(r, g0, z0, g1, z1, up, ceiling);
            int mouth = alongZ ? StiltRoom.Front : o.low ? StiltRoom.Right : StiltRoom.Left;
            over.Door(mouth, (o.top + o.end) * 0.5f, 0.6f, 0.5f);
            int upstairs = Mathf.Min(people - 2, 5), first = Mathf.CeilToInt(upstairs / 2f);
            foreach (var (n, side) in new[] { (Mathf.Min(2, first), 0), (Mathf.Min(2, upstairs - first), 1) })
            {
                if (n <= 0) continue;
                int wall = alongZ ? side == 0 == o.near ? StiltRoom.Right : StiltRoom.Left : side == 0 == o.near ? StiltRoom.Back : StiltRoom.Front;
                float away = 0.42f, deepMat = 0.66f * n, l = (g0 + g1) * 0.5f, a = wall is StiltRoom.Right or StiltRoom.Back ? a1 - away - deepMat * 0.5f : a0 + away + deepMat * 0.5f;
                var q = Q(a, l);
                over.Set(StiltThings.MatOnBoards(n, seed + 61 + side), q.x, q.y, wall switch { StiltRoom.Right => 90f, StiltRoom.Left => 270f, StiltRoom.Back => 0f, _ => 180f });
                beds -= n;
                var e = Q(wall is StiltRoom.Right or StiltRoom.Back ? a1 - 0.2f : a0 + 0.2f, l);
                for (int k = 0; k < 3; k++)
                {
                    var w = e + (alongZ ? Vector2.up : Vector2.right) * (0.62f * (k - 1));
                    var box = StiltThings.New("kept under the eaves", 0.3f, 0.3f, seed + k);
                    if ((k + side) % 3 == 0) StiltThings.Folded(box, new Vector3(0.15f, 0f, 0.15f), 0.3f, 0.26f, 3, seed + k);
                    else StiltParts.Basket(box, new Vector3(0.15f, 0f, 0.15f), 0.27f, 0.17f, (k + side) % 3 == 1 ? CityLooks.Madder : null, seed + k + side * 5);
                    over.Set(box, w.x, w.y, 0f);
                }
            }
            var attic = new KitStorey { underfoot = 0.38f, lo = new Vector3(alongZ ? x0 : g0, up + 0.38f, alongZ ? g0 : z0), hi = new Vector3(alongZ ? x1 : g1, lit.hi.y, alongZ ? g1 : z1), faces = true };
            attic.Open(alongZ ? (new Vector3(mid, top + 1.3f, z1 + WindowOut), 1.5f) : (new Vector3(o.low ? x0 - WindowOut : x1 + WindowOut, top + 1.3f, mid), 1.5f));
            var open = Q((o.near ? a0 : a1) * 0.4f + mid * 0.6f, o.edge);
            attic.Open((new Vector3(open.x, up + 0.5f, open.y), 1.3f));
            var under = Q(mid, (g0 + g1) * 0.5f);
            Lamped(r, attic, over, Q(mid - sign * 0.25f, Mathf.Lerp(o.edge, far, 0.8f)), f.High(1f, 0.5f) - 0.3f, up + 1.35f, seed + 71);
            r.storeys.Add(attic);
            var mat = StiltThings.Rug(seed + 72, 0.8f, 1.1f);
            over.Set(mat, under.x, under.y, alongZ ? 0f : 90f);
        }
        r.storeys.Add(lit);

        var light = room.Light() ?? new Vector2(door, z0);
        var tables = inn ? 2 : 1;
        bool flip = U(seed, 1, 7321) < 0.5f;
        float open0 = loft is { low: true } lw ? lw.edge + StairWide : l0, open1 = loft is { low: false } hg ? hg.edge - StairWide : l1, openMid = (open0 + open1) * 0.5f;
        Vector2 R(float a, float l) => alongZ ? new Vector2(a, l) : new Vector2(l, a);
        var corner = loft is { } c1 ? R(back < (x0 + x1) * 0.5f == alongZ ? a1 : a0, c1.low ? l0 : l1) : new Vector2(back < (x0 + x1) * 0.5f ? x1 : x0, z1);
        var hearthAt = R(loft is { } c2 ? c2.near ? a1 : a0 : flip ? a0 + 0.8f : a1 - 0.8f, openMid);
        if (inn)
        {
            hearthAt = new Vector2((x0 + x1) * 0.5f, (z0 + z1) * 0.5f + 0.3f);
            for (int k = 0; k < 2; k++)
            {
                float bx = k == 0 ? x0 + 1.1f : x0 + 3.3f;
                var bed = StiltThings.Bed(2, seed + 80 + k, 2f);
                if (room.Stand(bed, new Vector2(bx, z1), new[] { StiltRoom.Back }) is { } b) Netted(r, room, new Vector2(b.x, b.z), 1.9f, 1.2f, 2.35f, k == 0, seed + k);
            }
        }
        if (beds > 0)
        {
            bool bunks = beds > 2;
            var bed = bunks ? StiltThings.Bunk(2, Mathf.Min(2, beds - 2), seed + 3) : StiltThings.Bed(Mathf.Min(2, beds), seed + 3);
            if (room.Stand(bed, corner, AnyWall, 0f, true) is { } at)
            {
                beds -= Mathf.Min(bunks ? 4 : 2, beds);
                if (!bunks) Netted(r, room, new Vector2(at.x, at.z), 1.72f, 1.02f, loft != null ? up - Joist - 0.05f : Mathf.Min(top + 0.05f, ceiling(at.x, at.z)), U(seed, 7, 7323) < 0.3f, seed);
            }
        }
        if (!inn && room.Stand(StiltTrades.Work(h.household.use, seed + 11), Vector2.Lerp(light, R(mid, openMid), 0.2f), AnyWall, 0f, false) == null) room.Stand(StiltTrades.Work(h.household.use, seed + 11), R(mid, openMid), null, 0f, true, 0.02f);
        Hearthed(r, lit, room, hearthAt, seed + 5, h.household.use == "smoker" ? Tannin : null);
        if (beds > 0) room.Stand(StiltThings.Cradle(seed + 9, 2.3f), corner, null, 0f, true, 0.05f, false);
        for (int k = 0; k < tables; k++)
        {
            var tableAt = lit.fire is { } fire ? Vector2.Lerp(new Vector2(fire.x, fire.z), k == 0 ? R(mid, openMid) : new Vector2(x1, z0), k == 0 ? 0.55f : 0.8f) : R(mid, openMid);
            if ((room.Stand(StiltThings.Table(seed + 13 + k, people, rich), tableAt, null, 0f, false, 0.08f) ?? room.Stand(StiltThings.Table(seed + 13 + k, 3, rich, 0.66f, 0.5f), tableAt, null, 0f, true, 0.02f)) is not { } at) continue;
            var faces = r.placedAt[^1].faces;
            Seats(r, room, new Vector2(at.x, at.z), Mathf.Abs(faces.x) > 0.5f, inn ? 4 : Mathf.Min(4, people), seed + k * 17, inn || rich);
            if (k == 0) Lamped(r, lit, room, new Vector2(at.x, at.z), loft != null && ceiling(at.x, at.z) > up ? Mathf.Min(ceiling(at.x, at.z), top + 1.1f) : Mathf.Min(ceiling(at.x, at.z), top + 0.9f), 1.8f, seed + 15);
        }
        room.Stand(StiltThings.Water(seed + 17), new Vector2(back, z1), AnyWall, 0f, true);
        room.Stand(StiltTrades.Own(h.household.name, seed + 19), Vector2.Lerp(new Vector2(door, z0), R(mid, openMid), 1.4f), AnyWall, 0f, true, 0.03f, false);
        foreach (var more in StiltTrades.Extras(h.household.use, seed + 21)) room.Stand(more, light, AnyWall, 0f, false, 0.03f, false);
        room.Stand(StiltThings.Pegs(seed + 23, Mathf.Min(1.3f, 0.3f * people), Mathf.Min(5, people)), new Vector2(door, z0), AnyWall, 0f, false, 0.03f, false);
        room.Stand(StiltThings.Shelf(seed + 25, 1.15f), lit.fire is { } burning ? new Vector2(burning.x, burning.z) : corner, AnyWall, 0f, false, 0.03f, false);
        room.Stand(StiltThings.Chest(seed + 27, rich), corner, AnyWall, 0f, false, 0.03f);
        room.Stand(StiltThings.Stores(seed + 29, 1.2f), R(a0, l1), AnyWall, 0f, false, 0.03f, false);
        if (!poor) room.Stand(StiltThings.Hanging(seed + 31, 1.1f, 1.25f), R(mid, l0), AnyWall, 0.15f, false, 0.02f, false);
        if (!poor) room.Stand(StiltThings.Shelf(seed + 33, 0.8f), corner, AnyWall, 0f, false, 0.03f, false);
        room.Stand(StiltThings.Stores(seed + 35, 0.7f), new Vector2(door, z0), AnyWall, 0f, false, 0.03f, false);
        if (inn)
        {
            room.Stand(StiltThings.Counter(seed + 37, 1.5f, new[] { Wax, Shell, CityLooks.Cob }, true), new Vector2(x1, z0 + 1.5f), AnyWall);
            room.Stand(StiltThings.Stowed(seed + 39, 1.3f), new Vector2(x1, z0 + 1f), AnyWall);
            room.Stand(StiltThings.Pile(seed + 41, 1.4f, 0.5f, 0), new Vector2(x1, z0), AnyWall);
        }
        Lined(r, x0, z0, x1, z1, back, seed);
        Beamed(r, f, room, l0, l1, a0, a1, top, loft is { } c3 ? (Mathf.Min(c3.low ? l0 : l1, c3.edge) - (c3.low ? 0f : StairWide), Mathf.Max(c3.low ? l0 : l1, c3.edge) + (c3.low ? StairWide : 0f)) : (l1, l1), seed, h.household.use, poor, door);
        left = room.left;
    }

    [ThreadStatic] static List<string> left;

    public static List<string> Left()
    {
        var was = left ?? new List<string>();
        left = null;
        return was;
    }

    static void Netted(KitRecipe r, StiltRoom room, Vector2 at, float wide, float deep, float hook, bool down, int seed)
    {
        var net = StiltThings.New("bed net", 0.4f, 0.4f, seed);
        var faces = r.placedAt[^1].faces;
        bool across = Mathf.Abs(faces.x) > 0.5f;
        StiltThings.Net(net, new Vector3(0.2f, hook, 0.2f), new Vector3(0.2f, PlatformUp + 0.02f, 0.2f), across ? deep : wide, across ? wide : deep, down, seed);
        room.Set(net, at.x, at.y, 0f);
    }

    static void Seats(KitRecipe r, StiltRoom room, Vector2 at, bool across, int count, int seed, bool stools)
    {
        for (int k = 0; k < count; k++)
        {
            float side = k % 2 == 0 ? 1f : -1f, along = count > 2 ? k / 2 == 0 ? -0.26f : 0.26f : 0f;
            var p = across ? at + new Vector2(side * 0.62f, along) : at + new Vector2(along, side * 0.62f);
            if (!room.Free(p, 0.24f)) continue;
            room.Set(StiltThings.SeatMat(seed + k), p.x, p.y, (across ? 90f : 0f) + 24f * (U(seed, k, 7331) - 0.5f));
        }
        if (stools) room.Stand(StiltThings.Stool(seed + 9), at + new Vector2(0.7f, 0.7f), null, 0f, false, 0.05f, false);
    }

    static void Lined(KitRecipe r, float x0, float z0, float x1, float z1, float back, int seed)
    {
        if (U(seed, 9, 7345) < 0.35f) return;
        string look = U(seed, 10, 7345) < 0.5f ? StiltParts.Mat : CityLooks.Plait;
        float high = 0.62f + 0.16f * U(seed, 11, 7345);
        r.Within = true;
        r.Begin(KitPart.Panel, look);
        foreach (var (lo, hi) in new[] { (new Vector3(x0, 0f, z0), new Vector3(x0 + 0.012f, high, z1)), (new Vector3(x1 - 0.012f, 0f, z0), new Vector3(x1, high, z1)), (new Vector3(x0, 0f, z1 - 0.012f), new Vector3(back - 0.55f, high, z1)), (new Vector3(back + 0.55f, 0f, z1 - 0.012f), new Vector3(x1, high, z1)) })
        {
            r.Box(look, lo, hi);
            r.Box(Grey, new Vector3(lo.x, high, lo.z) - new Vector3(0.01f, 0.02f, 0.01f), hi + new Vector3(0.01f, 0.025f, 0.01f));
        }
        r.Within = false;
    }

    static void Beamed(KitRecipe r, StiltParts.Roof f, StiltRoom room, float l0, float l1, float a0, float a1, float top, (float from, float to) taken, int seed, string use, bool poor, float door)
    {
        r.Within = true;
        r.Begin(KitPart.Beam, Mangrove);
        int n = Mathf.Max(2, Mathf.RoundToInt((l1 - l0) / 1.4f)), hung = 0;
        Vector3 P(float a, float y, float l) => f.alongZ ? new Vector3(a, y, l) : new Vector3(l, y, a);
        for (int k = 1; k < n; k++)
        {
            float l = Mathf.Lerp(l0, l1, (float)k / n);
            if (l > taken.from - 0.3f && l < taken.to + 0.3f) continue;
            r.Within = true;
            StiltParts.Bar(r, Mangrove, P(a0 - 0.02f, top + 0.02f, l), P(a1 + 0.02f, top + 0.02f, l), 0.13f);
            r.Within = false;
            int kind = use switch { "smoker" => 3, "midwife" or "dyer" or "bark cutter" => 1, "basket maker" or "net maker" => 2, _ => (seed + k) % 4 };
            foreach (float s in new[] { 0.24f, 0.78f })
            {
                if (hung >= (poor ? 2 : 3) || U(seed, k * 3 + (int)(s * 9f), 7341) < 0.25f) continue;
                var p = P(Mathf.Lerp(a0, a1, s), 0f, l);
                if (p.z < room.z0 + 1.5f && Mathf.Abs(p.x - door) < 1.75f) continue;
                hung++;
                room.Set(StiltThings.Overhead(seed + k * 7 + hung, 0.95f, kind + hung), p.x, p.z, f.alongZ ? 0f : 90f, top - 0.03f - StiltThings.Hook);
            }
        }
        r.Within = false;
        Poles(r, f, l0, l1, a0, a1);
    }

    static void Loft(KitRecipe r, Func<float, float, float, Vector3> P, LoftPlan o, float a0, float a1, float far, float s0, float s1, float up, int seed, (float from, float to) door)
    {
        float g0 = Mathf.Min(far, o.edge), g1 = Mathf.Max(far, o.edge), under = up - 0.05f, sign = o.near ? 1f : -1f, lip = o.low ? g1 : g0, into = o.low ? -1f : 1f;
        void Box(string look, float a, float b, float y0, float y1, float c, float d)
        {
            Vector3 p = P(a, y0, c), q = P(b, y1, d);
            r.Box(look, Vector3.Min(p, q), Vector3.Max(p, q));
        }
        r.Begin(KitPart.Decking, Pale);
        int n = Mathf.RoundToInt((a1 - a0 - 0.1f) / 0.24f);
        for (int k = 0; k < n; k++)
        {
            float a = Mathf.Lerp(a0 + 0.05f, a1 - 0.05f, (float)k / n), b = Mathf.Lerp(a0 + 0.05f, a1 - 0.05f, (k + 1f) / n);
            Box(StiltParts.BoardLook(seed, k + 300, 0.5f), a + 0.004f, b - 0.004f, under, up, g0, g1);
        }
        int joists = Mathf.RoundToInt((g1 - g0) / 0.55f);
        for (int k = 0; k <= joists; k++)
        {
            float l = Mathf.Lerp(g0 + 0.06f, g1 - 0.06f, (float)k / joists);
            StiltParts.Bar(r, Mangrove, P(a0 - 0.02f, under - Joist * 0.5f, l), P(a1 + 0.02f, under - Joist * 0.5f, l), k == 0 || k == joists ? 0.15f : 0.11f);
        }
        float t0 = Mathf.Min(o.top, o.end), t1 = Mathf.Max(o.top, o.end);
        for (int k = 0; k < 3; k++) Box(StiltParts.BoardLook(seed, k + 340, 0.5f), Mathf.Lerp(t0, t1, k / 3f) + 0.004f, Mathf.Lerp(t0, t1, (k + 1f) / 3f) - 0.004f, under, up, s0, s1);
        float outer = o.low ? s1 : s0;
        StiltParts.Bar(r, Mangrove, P(t0 - 0.05f, under - 0.05f, outer - into * -0.05f), P(t1 + 0.05f, under - 0.05f, outer - into * -0.05f), 0.1f);
        r.Begin(KitPart.Post, Mangrove);
        StiltParts.Bar(r, Mangrove, P(o.end - sign * 0.04f, 0f, outer + into * 0.05f), P(o.end - sign * 0.04f, up + 0.95f, outer + into * 0.05f), 0.11f);
        foreach (float a in new[] { a0 + 0.08f, a1 - 0.08f })
            if (a > a0 + 0.1f || lip + into * 0.08f < door.from - 0.1f || lip + into * 0.08f > door.to + 0.1f) StiltParts.Bar(r, Mangrove, P(a, 0f, lip + into * 0.08f), P(a, under, lip + into * 0.08f), 0.12f);
        r.Begin(KitPart.Stair, Black);
        int risers = Mathf.CeilToInt(up / 0.21f);
        for (int k = 1; k < risers; k++)
        {
            float y = up * k / risers, a = Mathf.Lerp(o.start, o.top, (k - 1f) / (risers - 1f)), b = Mathf.Lerp(o.start, o.top, k / (risers - 1f));
            Box(StiltParts.BoardLook(seed, k + 360, 0.6f), a - sign * 0.035f, b, y - 0.045f, y, s0 + 0.03f, s1 - 0.03f);
        }
        foreach (float l in new[] { s0 + 0.02f, s1 - 0.02f }) StiltParts.Slat(r, Mangrove, P(o.start - sign * 0.06f, 0.02f, l), P(o.top, up - 0.06f, l), 0.055f, 0.2f, P(0f, 0f, 1f));
        float railAt = outer + into * 0.03f;
        StiltParts.Bar(r, Grey, P(o.start + sign * 0.1f, 0f, railAt), P(o.start + sign * 0.1f, 1.05f, railAt), 0.065f);
        StiltParts.Bar(r, Grey, P(o.start + sign * 0.1f, 1f, railAt), P(o.top, up + 0.9f, railAt), 0.05f);
        StiltParts.Bar(r, Grey, P(o.top, up + 0.9f, railAt), P(o.end, up + 0.9f, railAt), 0.05f);
        StiltParts.Bar(r, Grey, P(o.end, up + 0.9f, outer), P(o.end, up + 0.9f, lip), 0.05f);
        StiltParts.Bar(r, Grey, P(o.end, up + 0.45f, outer), P(o.end, up + 0.45f, lip), 0.04f);
        foreach (var (a, b) in new[] { (a0 + 0.75f, Mathf.Min(o.start, o.top) < t0 ? o.top : t0), (t1, a1 - 0.75f) })
        {
            float from = a, to = b;
            if (o.near && a < o.top || !o.near && b > o.top) (from, to) = o.near ? (a0 + 0.75f, o.top - 0.04f) : (o.top + 0.04f, a1 - 0.75f);
            if (to - from < 0.4f) continue;
            foreach (float y in new[] { 0.42f, 0.85f }) StiltParts.Bar(r, Grey, P(from, up + y, lip + into * 0.05f), P(to, up + y, lip + into * 0.05f), 0.05f);
            int posts = Mathf.Max(1, Mathf.RoundToInt((to - from) / 0.7f));
            for (int k = 0; k <= posts; k++) StiltParts.Bar(r, Grey, P(Mathf.Lerp(from, to, (float)k / posts), up, lip + into * 0.05f), P(Mathf.Lerp(from, to, (float)k / posts), up + 0.9f, lip + into * 0.05f), 0.055f);
            if (U(seed, 5, 7351) < 0.7f) StiltThings.Draped(r, U(seed, 6, 7351) < 0.6f ? Tannin : CityLooks.Madder, P(from + 0.05f, up + 0.87f, lip + into * 0.02f), P(Mathf.Lerp(from, to, 0.75f), up + 0.87f, lip + into * 0.02f), 0.62f, seed + 8, 0f);
        }
    }

    public static void Raft(KitRecipe r, SettlementBuilding h, StiltParts.Roof f, float x0, float z0, float x1, float z1, float wall, float door, float wide)
    {
        int seed = h.seed, people = h.household.people;
        var under = Under(f);
        var room = new StiltRoom(r, x0, z0, x1, z1, 0f, (x, z) => under(x, z) + 0.06f);
        room.Door(StiltRoom.Front, door, wide, z1 - z0 < 2.6f ? 0.5f : 0.7f);
        var lit = new KitStorey { lo = new Vector3(x0, 0f, z0), hi = new Vector3(x1, f.High(1f, 0f), z1), faces = true, doors = { new Vector3(door, 1f, z0 - DoorOut) } };
        r.storeys.Add(lit);
        float across = x1 - x0;
        int lie = Mathf.Min(people, z1 - z0 < 2.6f ? 2 : Mathf.FloorToInt(across / 0.72f));
        room.Stand(z1 - z0 < 2.6f ? StiltThings.Bed(lie, seed + 3) : StiltThings.Shared(lie, across - 0.03f, seed + 3), new Vector2((x0 + x1) * 0.5f, z1), new[] { StiltRoom.Back }, 0f, true, 0.01f);
        r.Inside = true;
        float hook = 1.5f;
        for (int k = 0; k < people - lie; k++)
        {
            var bed = StiltThings.Hammock(seed + 5 + k, across - 0.08f, 0.94f + 0.16f * k, hook + 0.05f);
            r.Place(bed, (x0 + x1) * 0.5f, z1 - 0.45f - 0.62f * k, 0f, 0f);
        }
        r.Inside = false;
        float left0 = door - wide * 0.5f - x0;
        bool firstLeft = U(seed, 1, 7361) < 0.5f;
        Hearthed(r, lit, room, new Vector2(firstLeft ? x0 : x1, z0), seed + 7, null, new[] { StiltRoom.Left, StiltRoom.Right, StiltRoom.Front }, true);
        var stowAt = new Vector2(firstLeft ? x1 : x0, z0);
        if (room.Stand(StiltThings.Stowed(seed + 9, Mathf.Min(0.92f, left0 - 0.05f)), stowAt, new[] { StiltRoom.Front, StiltRoom.Left, StiltRoom.Right }, 0f, false, 0.02f) == null) room.Stand(StiltThings.Stowed(seed + 9, 0.5f), stowAt, new[] { StiltRoom.Left, StiltRoom.Right, StiltRoom.Front }, 0f, true, 0.01f, false);
        room.Stand(StiltTrades.Work(h.household.use, seed + 11), new Vector2(firstLeft ? x1 : x0, z0 + 0.9f), new[] { StiltRoom.Left, StiltRoom.Right }, 0f, false, 0.02f, false);
        var own = StiltTrades.Own(h.household.name, seed + 13);
        var ownAt = new Vector2(firstLeft ? x1 - 0.2f : x0 + 0.2f, z1 - 0.9f);
        room.Set(own, ownAt.x, ownAt.y, firstLeft ? 90f : 270f, -0.02f);
        r.Inside = true;
        r.Begin(KitPart.Plank, Pale);
        foreach (float s in new[] { 0f, 1f })
        {
            float x = Mathf.Lerp(x0 + 0.13f, x1 - 0.13f, s);
            if (firstLeft == (s > 0.5f)) continue;
            r.Box(Pale, new Vector3(x - 0.12f, 1.24f, z0 + 1.35f), new Vector3(x + 0.12f, 1.27f, z1 - 0.1f));
            r.Box(Black, new Vector3(x + (s > 0.5f ? -0.13f : 0.11f), 1.27f, z0 + 1.35f), new Vector3(x + (s > 0.5f ? -0.11f : 0.13f), 1.35f, z1 - 0.1f));
            for (int k = 0; k < 6; k++)
            {
                var p = new Vector3(x, 1.27f, Mathf.Lerp(z0 + 1.5f, z1 - 0.25f, k / 5f));
                if (k % 3 == 0) StiltThings.Folded(r, p, 0.2f, 0.22f, 2, seed + k);
                else if (k % 3 == 1) StiltParts.Basket(r, p, 0.2f, 0.14f, Shell, seed + k);
                else StiltThings.Pot(r, p, 0.15f, 0.18f, Wax, seed + k);
            }
        }
        for (int k = 0; k < 3; k++) StiltParts.Bar(r, k == 1 ? Tannin : Mangrove, new Vector3(x0 + 0.3f + 0.12f * k, 1.68f + 0.05f * k, z0 + 0.1f), new Vector3(x0 + 0.34f + 0.12f * k, 1.7f + 0.05f * k, z1 - 0.1f), 0.04f);
        foreach (float z in new[] { z0 + 0.5f, z1 - 0.5f })
            for (int j = 0; j < 4; j++) StiltParts.Bar(r, CityLooks.Rope, new Vector3(x0 + 0.24f + 0.1f * j, 1.62f + 0.05f * j, z), new Vector3(x0 + 0.34f + 0.1f * j, 1.68f + 0.05f * j, z), 0.018f);
        r.Inside = false;
        var middle = new Vector2((x0 + x1) * 0.5f, z0 + 0.95f);
        room.Set(StiltThings.Rug(seed + 15, 1.05f, 0.7f, Tannin), middle.x, middle.y, 0f);
        Lamped(r, lit, room, new Vector2((x0 + x1) * 0.5f + 0.38f, z0 + 0.95f), Mathf.Min(under((x0 + x1) * 0.5f, z0 + 1f), 2.7f), 1.55f, seed + 17);
        Poles(r, f, z0, z1, x0, x1, 0.8f);
        left = room.left;
    }

    public static void Shop(KitRecipe r, SettlementBuilding h, float x0, float z0, float x1, float z1, float door, float wide, Func<float, float, float> ceiling, float high, IReadOnlyList<(int wall, StiltParts.Hole hole)> windows)
    {
        const float t = 0.07f;
        (x0, z0, x1, z1) = (x0 + t, z0 + t, x1 - t, z1 - t);
        int seed = h.seed, people = h.household.people;
        string use = h.household.use;
        var room = new StiltRoom(r, x0, z0, x1, z1, 0f, ceiling);
        float deep = DoorSpan(r, x0, x1, door, wide, out float da, out float db);
        room.Door(StiltRoom.Front, (da + db) * 0.5f, db - da, deep);
        foreach (var (wall, hole) in windows) room.Window(wall, hole.Middle, hole.wide + 0.1f, hole.y, hole.high);
        var lit = new KitStorey { lo = new Vector3(x0, 0f, z0), hi = new Vector3(x1, high, z1), faces = true, doors = { new Vector3(door, 1f, z0 - t - DoorOut) } };
        foreach (var (wall, hole) in windows.Take(4))
        {
            float m = hole.Middle, y = hole.y + hole.high * 0.5f;
            lit.Open(wall switch { StiltRoom.Front => (new Vector3(m, y, z0 - WindowOut), Window), StiltRoom.Left => (new Vector3(x0 - WindowOut, y, m), Window), _ => (new Vector3(x1 + WindowOut, y, m), Window) });
        }
        r.storeys.Add(lit);
        var far = new Vector2(door > (x0 + x1) * 0.5f ? x0 : x1, z1);
        var other = new Vector2(door > (x0 + x1) * 0.5f ? x1 : x0, z1);
        var middle = room.Middle;
        room.Stand(StiltThings.Bunk(2, Mathf.Min(2, people - 2), seed + 3), far, AnyWall, 0f, true);
        if (people > 4) room.Stand(StiltThings.Cradle(seed + 9, 2.4f), far, null, 0f, true, 0.04f, false);
        Hearthed(r, lit, room, other, seed + 5, use == StiltQuarterKit.Crab ? Tannin : use == StiltQuarterKit.Fishmonger ? CityLooks.Stockfish : null, AnyWall);
        if (room.Stand(StiltThings.Table(seed + 15, people, true), lit.fire is { } fire ? Vector2.Lerp(new Vector2(fire.x, fire.z), middle, 0.6f) : middle, null, 0f, true, 0.05f) is { } table)
        {
            Seats(r, room, new Vector2(table.x, table.z), Mathf.Abs(r.placedAt[^1].faces.x) > 0.5f, 3, seed, false);
            Lamped(r, lit, room, new Vector2(table.x, table.z), Mathf.Min(ceiling(table.x, table.z), 3.4f), 1.8f, seed + 17);
        }
        room.Stand(StiltTrades.Own(h.household.name, seed + 21), new Vector2(door, z1), AnyWall, 0f, true, 0.02f, false);
        switch (use)
        {
            case StiltQuarterKit.Honey:
                room.Stand(StiltThings.Counter(seed + 11, 1.3f, new[] { Wax, CityLooks.Cob, Wax }, true), new Vector2(x0, z0), AnyWall, 0f, true);
                foreach (var (w, at) in new[] { (1.15f, new Vector2(x0, z0)), (1.1f, new Vector2(x1, z0)), (0.9f, other) }) room.Stand(StiltThings.Shelf(seed + (int)(w * 40f), w, Wax), at, AnyWall, 0f, false, 0.02f, false);
                room.Stand(StiltThings.Stores(seed + 13, 1.2f, true), other, AnyWall, 0f, false, 0.02f, false);
                room.Stand(StiltThings.Stores(seed + 14, 0.8f, true), new Vector2(x1, z0), AnyWall, 0f, false, 0.02f, false);
                break;
            case StiltQuarterKit.Tanner:
                room.Stand(StiltThings.Bolts(seed + 11, 1.1f), other, AnyWall, 0f, true);
                room.Stand(StiltThings.Bolts(seed + 12, 0.8f), middle, AnyWall, 0f);
                room.Stand(StiltThings.Leaned(seed + 13, 3, Mangrove, 1.8f, false), middle, AnyWall, 0f, false, 0.02f, false);
                break;
            case StiltQuarterKit.Crab:
                room.Stand(StiltThings.LiveCrabs(seed + 11), new Vector2(door, z0), AnyWall, 0f, true);
                room.Stand(StiltThings.Pots(seed + 12, 6), middle, AnyWall, 0f);
                room.Stand(StiltThings.Coils(seed + 13, 4), middle, AnyWall, 0f, false, 0.02f, false);
                break;
            default:
                room.Stand(StiltThings.Counter(seed + 11, 1.2f, new[] { CityLooks.Stockfish, CityLooks.Smoked, Shell }, false), middle, AnyWall, 0f, true);
                room.Stand(StiltThings.WallNet(seed + 12, 1.5f), middle, AnyWall, 0f, false, 0.02f, false);
                room.Stand(StiltThings.Leaned(seed + 13, 3, Mangrove, 1.7f, true), other, AnyWall, 0f, false, 0.02f, false);
                break;
        }
        room.Stand(StiltThings.Water(seed + 19), other, AnyWall, 0f, true);
        room.Stand(StiltThings.Pegs(seed + 23, 1f, 4), far, AnyWall, 0f, false, 0.02f, false);
        room.Stand(StiltThings.Shelf(seed + 25, 0.9f), other, AnyWall, 0f, false, 0.02f, false);
        room.Stand(StiltThings.Chest(seed + 27, false), far, AnyWall, 0f, false, 0.02f);
        room.Stand(StiltThings.Stores(seed + 29, 0.8f), middle, AnyWall, 0f, false, 0.02f, false);
        left = room.left;
    }

    public static void Long(KitRecipe r, SettlementBuilding h, float x0, float z0, float x1, float z1, float door, float wide, float top, IReadOnlyList<(int wall, StiltParts.Hole hole)> windows)
    {
        const float t = 0.07f;
        (x0, z0, x1, z1) = (x0 + t, z0 + t, x1 - t, z1 - t);
        int seed = h.seed, people = h.household.people;
        var room = new StiltRoom(r, x0, z0, x1, z1, 0f, (_, _) => top);
        float deep = DoorSpan(r, x0, x1, door, wide, out float da, out float db);
        room.Door(StiltRoom.Front, (da + db) * 0.5f, db - da, deep);
        foreach (var (wall, hole) in windows) room.Window(wall, hole.Middle, hole.wide + 0.1f, hole.y, hole.high);
        var lit = new KitStorey { lo = new Vector3(x0, 0f, z0), hi = new Vector3(x1, top + 1.2f, z1), faces = true, doors = { new Vector3(door, 1f, z0 - t - DoorOut) } };
        foreach (var (wall, hole) in windows.Where(w => w.hole.y > 0.3f).OrderByDescending(w => w.hole.wide * w.hole.high).Take(4))
        {
            float m = hole.Middle, y = hole.y + hole.high * 0.5f;
            lit.Open(wall switch { StiltRoom.Front => (new Vector3(m, y, z0 - WindowOut), Window), StiltRoom.Back => (new Vector3(m, y, z1 + WindowOut), Window), StiltRoom.Left => (new Vector3(x0 - WindowOut, y, m), Window), _ => (new Vector3(x1 + WindowOut, y, m), Window) });
        }
        r.storeys.Add(lit);
        bool left_ = U(seed, 1, 7367) < 0.5f;
        float sleep = left_ ? x0 : x1, eat = left_ ? x1 : x0, middle = (z0 + z1) * 0.5f;
        for (int k = 0; k * 4 < people; k++) room.Stand(StiltThings.Bunk(2, Mathf.Min(2, people - 4 * k - 2), seed + 3 + k), new Vector2(sleep, k % 2 == 0 ? z1 : z0), AnyWall, 0f, true);
        Hearthed(r, lit, room, new Vector2(Mathf.Lerp(door, eat, 0.55f), z1), seed + 5, h.household.use == "tannery crew" ? Tannin : CityLooks.Smoked);
        for (int k = 0; k < 2; k++)
        {
            var at = new Vector2(Mathf.Lerp(door, eat, 0.3f + 0.45f * k), middle);
            if ((room.Stand(StiltThings.Table(seed + 13 + k, 6, false), at, null, 0f, k == 0, 0.08f) ?? room.Stand(StiltThings.Table(seed + 13 + k, 3, false, 0.66f, 0.5f), at, null, 0f, false, 0.02f)) is not { } table) continue;
            Seats(r, room, new Vector2(table.x, table.z), Mathf.Abs(r.placedAt[^1].faces.x) > 0.5f, 4, seed + k * 17, k == 0);
            if (k == 0) Lamped(r, lit, room, new Vector2(table.x, table.z), top, 1.8f, seed + 15);
        }
        room.Stand(StiltThings.Water(seed + 17), new Vector2(eat, z0), AnyWall, 0f, true);
        room.Stand(StiltTrades.Work(h.household.use, seed + 11), new Vector2(eat, middle), AnyWall, 0f, true);
        room.Stand(StiltTrades.Own(h.household.name, seed + 19), new Vector2(door, z1), AnyWall, 0f, true, 0.03f, false);
        for (int k = 0; k < 3; k++) room.Stand(StiltThings.Pegs(seed + 23 + k, 1.2f, 4), new Vector2(Mathf.Lerp(sleep, eat, 0.4f * k), z0), AnyWall, 0f, false, 0.03f, false);
        for (int k = 0; k < 3; k++) room.Stand(StiltThings.Chest(seed + 27 + k, false), new Vector2(sleep, middle), AnyWall, 0f, false, 0.03f);
        room.Stand(StiltThings.Stores(seed + 29, 1.2f), new Vector2(eat, z1), AnyWall, 0f, false, 0.03f, false);
        room.Stand(StiltThings.Shelf(seed + 25, 1.15f), new Vector2(eat, z1), AnyWall, 0f, false, 0.03f, false);
        room.Stand(StiltThings.Hanging(seed + 31, 1.1f, 1.25f), new Vector2(sleep, middle), AnyWall, 0.15f, false, 0.02f, false);
        left = room.left;
    }

    public const float StoreRun = 0.235f, StoreWide = 1.05f;

    public static (float from, float to, float holeFrom) StoreStair(float z0, float z1, float up)
    {
        float run = StoreRun * (Mathf.CeilToInt(up / 0.19f) - 1), to = z1 - 1.1f, from = to - run;
        return (from, to, from + run * Mathf.Max(0f, (up - 0.16f - 1.95f) / up) - 0.1f);
    }

    public static void Store(KitRecipe r, SettlementBuilding h, StiltParts.Roof f, float x0, float z0, float x1, float z1, float low, float door, float wide, IReadOnlyList<(int wall, StiltParts.Hole hole)> lower, IReadOnlyList<(int wall, StiltParts.Hole hole)> upper)
    {
        const float t = 0.07f;
        (x0, z0, x1, z1) = (x0 + t, z0 + t, x1 - t, z1 - t);
        int seed = h.seed;
        float up = low + 0.06f;
        var (from, to, hole) = StoreStair(z0, z1, up);
        var room = new StiltRoom(r, x0, z0, x1, z1, 0f, (_, _) => low - 0.16f);
        float deep = DoorSpan(r, x0, x1, door, wide, out float da, out float db);
        room.Door(StiltRoom.Front, (da + db) * 0.5f, db - da, deep);
        foreach (var (wall, w) in lower) room.Window(wall, w.Middle, w.wide + 0.1f, w.y, w.high);
        var lit = new KitStorey { lo = new Vector3(x0, 0f, z0), hi = new Vector3(x1, low, z1), faces = true, doors = { new Vector3(door, 1.1f, z0 - t - DoorOut) } };
        void Panes(KitStorey l, IReadOnlyList<(int wall, StiltParts.Hole hole)> holes, float side)
        {
            foreach (var (wall, w) in holes.OrderByDescending(v => v.hole.wide * v.hole.high).Take(4))
            {
                float m = w.Middle, y = w.y + w.high * 0.5f;
                l.Open(wall switch { StiltRoom.Front => (new Vector3(m, y, z0 - WindowOut - side), 1.5f), StiltRoom.Back => (new Vector3(m, y, z1 + WindowOut + side), 1.5f), StiltRoom.Left => (new Vector3(x0 - WindowOut - side, y, m), 1.5f), _ => (new Vector3(x1 + WindowOut + side, y, m), 1.5f) });
            }
        }
        lit.Open((new Vector3(door, 1.2f, z0 - WindowOut), 2.6f));
        Panes(lit, lower.OrderByDescending(w => w.hole.wide).Take(3).ToList(), 0f);
        lit.doors.Add(new Vector3(x0 + StoreWide * 0.5f, low - 0.1f, (hole + to) * 0.5f));
        r.storeys.Add(lit);
        room.Block(new Vector2(x0, from), new Vector2(x0 + StoreWide + 0.1f, to + 0.9f), 0f, 2.6f);
        room.Keep(new Vector2(x0, from - 0.9f), new Vector2(x0 + StoreWide, from));
        room.Must(new Vector2(x0 + 0.2f, from - 0.7f), new Vector2(x0 + StoreWide - 0.2f, from - 0.2f));
        r.Inside = true;
        r.Begin(KitPart.Stair, Black);
        int risers = Mathf.CeilToInt(up / 0.19f);
        for (int k = 1; k < risers; k++)
        {
            float y = up * k / risers, a = Mathf.Lerp(from, to, (k - 1f) / (risers - 1f)), b = Mathf.Lerp(from, to, k / (risers - 1f));
            r.Box(StiltParts.BoardLook(seed, k + 400, 0.6f), new Vector3(x0 + 0.05f, y - 0.05f, a - 0.03f), new Vector3(x0 + StoreWide, y, b));
        }
        foreach (float x in new[] { x0 + 0.03f, x0 + StoreWide + 0.02f }) StiltParts.Slat(r, Mangrove, new Vector3(x, 0.02f, from - 0.08f), new Vector3(x, up - 0.05f, to), 0.07f, 0.24f, Vector3.right);
        float rail = x0 + StoreWide + 0.03f;
        StiltParts.Bar(r, Grey, new Vector3(rail, 0f, from + 0.1f), new Vector3(rail, 1.1f, from + 0.1f), 0.09f);
        StiltParts.Bar(r, Grey, new Vector3(rail, 1.05f, from + 0.1f), new Vector3(rail, up + 0.95f, to), 0.065f);
        foreach (float y in new[] { 0.5f, 0.95f }) StiltParts.Bar(r, Grey, new Vector3(rail + 0.05f, up + y, hole), new Vector3(rail + 0.05f, up + y, to), 0.065f);
        foreach (float y in new[] { 0.5f, 0.95f }) StiltParts.Bar(r, Grey, new Vector3(x0, up + y, hole - 0.05f), new Vector3(rail + 0.05f, up + y, hole - 0.05f), 0.065f);
        for (int k = 0; k < 4; k++) StiltParts.Bar(r, Grey, new Vector3(rail + 0.05f, up, Mathf.Lerp(hole, to, k / 3f)), new Vector3(rail + 0.05f, up + 1f, Mathf.Lerp(hole, to, k / 3f)), 0.08f);
        r.Begin(KitPart.Beam, Mangrove);
        int beams = Mathf.RoundToInt((z1 - z0) / 1.5f);
        for (int k = 1; k < beams; k++)
        {
            float z = Mathf.Lerp(z0, z1, (float)k / beams);
            bool cut = z > hole - 0.35f && z < to + 0.1f;
            StiltParts.Bar(r, Mangrove, new Vector3(cut ? rail : x0, low - 0.09f, z), new Vector3(x1, low - 0.09f, z), 0.17f);
        }
        float m0 = (x0 + x1) * 0.5f;
        foreach (float z in new[] { Mathf.Lerp(z0, z1, 0.36f), Mathf.Lerp(z0, z1, 0.7f) })
            foreach (float x in new[] { m0 - 1.35f, m0 + 1.35f })
            {
                StiltParts.Bar(r, Mangrove, new Vector3(x, 0f, z), new Vector3(x, low - 0.1f, z), 0.24f);
                foreach (float s in new[] { -1f, 1f }) StiltParts.Bar(r, Mangrove, new Vector3(x, low - 0.75f, z), new Vector3(x + 0.6f * s, low - 0.12f, z), 0.1f);
                room.Block(new Vector2(x - 0.13f, z - 0.13f), new Vector2(x + 0.13f, z + 0.13f));
            }
        r.Inside = false;
        room.Keep(new Vector2(m0 - 0.7f, z0), new Vector2(m0 + 0.7f, z1 - 0.9f));
        room.Must(new Vector2(m0 - 0.3f, z1 - 1.3f), new Vector2(m0 + 0.3f, z1 - 0.9f));
        room.Stand(StiltTrades.Work("harbour keeper", seed + 3), new Vector2(x1, z0 + 0.8f), new[] { StiltRoom.Right, StiltRoom.Front }, 0f, true);
        room.Stand(StiltThings.Stool(seed + 5), new Vector2(x1 - 1f, z0 + 1f), null, 0f, false, 0.03f, false);
        for (int k = 0; k < 14; k++)
        {
            var wish = new Vector2(k % 2 == 0 ? x1 : x0, Mathf.Lerp(z0 + 1.6f, z1, k / 13f));
            room.Stand(StiltThings.Pile(seed + 20 + k, new[] { 1.45f, 1.8f, 2.4f, 1.7f }[k % 4], new[] { 0.95f, 0.62f, 0.62f, 1.12f }[k % 4], k), wish, new[] { StiltRoom.Left, StiltRoom.Right, StiltRoom.Back }, 0f, false, 0.12f);
        }
        room.Stand(StiltThings.Coils(seed + 31, 6), new Vector2(x0, z0), AnyWall, 0f, false, 0.05f, false);
        room.Stand(StiltThings.Pots(seed + 32, 6), new Vector2(x0, z0 + 1f), AnyWall, 0f, false, 0.05f, false);
        Lamped(r, lit, room, new Vector2(m0, Mathf.Lerp(z0, z1, 0.36f)), low - 0.17f, 1.95f, seed + 33);

        const float jut = 0.25f;
        var above = Under(f);
        var loft = new StiltRoom(r, x0 - jut, z0 - 0.35f, x1 + jut, z1 + 0.2f, up, above);
        loft.Door(StiltRoom.Back, x0 + StoreWide * 0.5f, StoreWide, 0.95f);
        loft.Block(new Vector2(x0 - jut, hole - 0.12f), new Vector2(rail + 0.12f, to), 0f, 1.1f);
        foreach (var (wall, w) in upper) loft.Window(wall, w.Middle, w.wide + 0.1f, w.y - up, w.high);
        loft.Keep(new Vector2(m0 - 0.95f, z0 - 0.35f), new Vector2(m0 + 0.95f, z0 + 1.2f));
        loft.Keep(new Vector2(m0 - 0.75f, z0), new Vector2(m0 + 0.75f, z1 + 0.2f));
        loft.Must(new Vector2(m0 - 0.3f, z0 + 0.1f), new Vector2(m0 + 0.3f, z0 + 0.6f));
        var attic = new KitStorey { underfoot = 0.38f, lo = new Vector3(x0 - jut, up + 0.38f, z0 - 0.35f), hi = new Vector3(x1 + jut, f.High(1f, 0f) + 0.3f, z1 + 0.2f), faces = true, doors = { new Vector3(m0, up + 1.1f, z0 - 0.35f - DoorOut), new Vector3(m0, up + 1f, z1 + 0.2f + DoorOut) } };
        attic.Open((new Vector3(m0, up + 1.1f, z0 - 0.35f - WindowOut), 3f));
        Panes(attic, upper.Where(w => w.wall is StiltRoom.Left or StiltRoom.Right).Take(3).ToList(), jut);
        r.storeys.Insert(r.storeys.Count - 1, attic);
        for (int k = 0; k < 14; k++)
        {
            var wish = new Vector2(k % 2 == 0 ? x0 : x1, Mathf.Lerp(z0 + 0.6f, z1, k / 13f));
            loft.Stand(StiltThings.Pile(seed + 40 + k, new[] { 1.8f, 1.7f, 1.45f, 2.4f }[k % 4], new[] { 0.62f, 1.12f, 0.95f, 0.62f }[k % 4], new[] { 1, 3, 0, 2 }[k % 4]), wish, new[] { StiltRoom.Left, StiltRoom.Right }, 0f, false, 0.12f);
        }
        loft.Stand(StiltThings.Coils(seed + 51, 7), new Vector2(m0 + 1.4f, z0), new[] { StiltRoom.Front }, 0f, false, 0.05f, false);
        Lamped(r, attic, loft, new Vector2(m0, (z0 + z1) * 0.5f), f.High(1f, 0.5f) - 0.3f, up + 2f, seed + 53);
        Poles(r, f, z0 - 0.3f, z1 + 0.15f, x0 - jut, x1 + jut, 1.3f);
        left = room.left;
    }
}
