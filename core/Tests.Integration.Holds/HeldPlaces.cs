// Whether any place holds a player (brief 601): the ground, everything solid and the water of a piece of the world laid into columns, and the player's own body sent over them by its own measures (Play/BodyNumbers, TownStride): it steps, jumps, falls, swims, hauls itself out of the water and climbs what hangs there. A place holds when it can be got into from outside and not left again. The same columns say where one drops through the ground and which water has no way out near by.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class HeldPlaces
{
    public const float Jumps = 1.25f, TownJumps = 1f, Head = 1.6f, TownHead = 1.7f, TooDeepToJump = 0.5f, Swims = 1.25f, Hauls = 1.9f, Steep = 0.3f, Slides = 0.03f, WallFrom = 0.5f, Afloat = 0.3f, Dry = -1000f, Open = 1e6f;

    public sealed class Solid
    {
        public string name;
        public List<Vector3> triangles = new();

        public Solid(string name) => this.name = name;

        public void Face(Vector3 a, Vector3 b, Vector3 c)
        {
            triangles.Add(a);
            triangles.Add(b);
            triangles.Add(c);
        }

        public void Mesh(IReadOnlyList<Vector3> at, IReadOnlyList<int> tris, Vector3 moved = default)
        {
            for (int t = 0; t + 2 < tris.Count; t += 3) Face(at[tris[t]] + moved, at[tris[t + 1]] + moved, at[tris[t + 2]] + moved);
        }

        public void Box(Vector3 middle, Vector3 size, Quaternion turn)
        {
            Vector3 P(int x, int y, int z) => middle + turn * new Vector3(size.x * 0.5f * x, size.y * 0.5f * y, size.z * 0.5f * z);
            void Quad(Vector3 p, Vector3 q, Vector3 r, Vector3 s)
            {
                if (Vector3.Dot(Vector3.Cross(q - p, r - p), (p + r) * 0.5f - middle) < 0f) (q, s) = (s, q);
                Face(p, q, r);
                Face(p, r, s);
            }
            foreach (int e in new[] { -1, 1 })
            {
                Quad(P(e, -1, -1), P(e, 1, -1), P(e, 1, 1), P(e, -1, 1));
                Quad(P(-1, e, -1), P(1, e, -1), P(1, e, 1), P(-1, e, 1));
                Quad(P(-1, -1, e), P(1, -1, e), P(1, 1, e), P(-1, 1, e));
            }
        }
    }

    public sealed class Asked
    {
        public string name;
        public Vector2 lo, hi;
        public float cell = 0.25f;
        public Func<float, float, float> ground = (_, _) => float.NaN, water = (_, _) => 0f;
        public Func<float, float, bool> town = (_, _) => false;
        public List<Solid> solids = new();
        public List<(Vector3 foot, Vector3 head)> climbs = new();
        public List<Vector3> from = new();
        public bool edgeIsFree = true;
        public Func<Vector3, bool> free, comeTo;
    }

    public sealed class Held
    {
        public Vector3 at;
        public float area, short_, wide;
        public bool wet;
        public string by;
        public Vector3 lo, hi;
        public (Vector3 from, Vector3 to)? enters, lip;
        public List<Vector3> cells = new();
    }

    public readonly Asked asked;
    public readonly int wide, deep;
    readonly int[] first;
    readonly float[] floor, roof, water;
    readonly short[] on;
    readonly bool[] fits, swims, inTown;
    readonly int[] wallFirst;
    readonly float[] wallLo, wallHi;
    readonly short[] wallOn;
    readonly int[] cellOf;
    public bool[] into, outOf;
    readonly Dictionary<int, List<int>> up = new(), down = new();
    public readonly List<Vector3> through = new();

    public int Floors => floor.Length;

    struct Mark
    {
        public int cell;
        public float lo, hi;
        public short on;
        public sbyte kind;
    }

    int CellAt(float x, float z)
    {
        int i = Mathf.FloorToInt((x - asked.lo.x) / asked.cell), j = Mathf.FloorToInt((z - asked.lo.y) / asked.cell);
        return i < 0 || j < 0 || i >= wide || j >= deep ? -1 : j * wide + i;
    }

    float X(int c) => asked.lo.x + (c % wide + 0.5f) * asked.cell;

    float Z(int c) => asked.lo.y + (c / wide + 0.5f) * asked.cell;

    public HeldPlaces(Asked asked)
    {
        this.asked = asked;
        (wide, deep) = (Mathf.CeilToInt((asked.hi.x - asked.lo.x) / asked.cell), Mathf.CeilToInt((asked.hi.y - asked.lo.y) / asked.cell));
        int cells = wide * deep;
        var ground = new float[cells];
        water = new float[cells];
        inTown = new bool[cells];
        Parallel.For(0, deep, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                int c = j * wide + i;
                ground[c] = asked.ground(X(c), Z(c));
                water[c] = asked.water(X(c), Z(c));
                inTown[c] = asked.town(X(c), Z(c));
            }
        });
        var marks = Marked();
        var count = new int[cells + 1];
        var walls = new int[cells + 1];
        foreach (var m in marks) if (m.kind == 0) walls[m.cell + 1]++;
            else count[m.cell + 1]++;
        for (int c = 0; c < cells; c++)
        {
            if (!float.IsNaN(ground[c])) count[c + 1]++;
            count[c + 1] += count[c];
            walls[c + 1] += walls[c];
        }
        wallFirst = walls;
        (wallLo, wallHi, wallOn) = (new float[walls[cells]], new float[walls[cells]], new short[walls[cells]]);
        var faces = new Mark[count[cells]];
        int[] at = (int[])count.Clone(), wallAt = (int[])walls.Clone();
        for (int c = 0; c < cells; c++) if (!float.IsNaN(ground[c])) faces[at[c]++] = new Mark { cell = c, lo = ground[c], on = -1, kind = 1 };
        foreach (var m in marks)
            if (m.kind == 0) (wallLo[wallAt[m.cell]], wallHi[wallAt[m.cell]], wallOn[wallAt[m.cell]++]) = (m.lo, m.hi, m.on);
            else faces[at[m.cell]++] = m;
        first = new int[cells + 1];
        List<float> floors = new(), roofs = new();
        List<short> ons = new();
        for (int c = 0; c < cells; c++)
        {
            first[c] = floors.Count;
            int a = count[c], n = count[c + 1] - a;
            if (n > 1) Array.Sort(faces, a, n, ByHeight.One);
            for (int k = a; k < a + n; k++)
            {
                if (faces[k].kind < 0) continue;
                int next = k + 1;
                while (next < a + n && faces[next].lo - faces[k].lo < 0.02f && faces[next].kind > 0) next++;
                if (next > k + 1) continue;
                if (next < a + n && faces[next].kind > 0) continue;
                floors.Add(faces[k].lo);
                roofs.Add(next < a + n ? faces[next].lo : Open);
                ons.Add(faces[k].on);
            }
        }
        first[cells] = floors.Count;
        (floor, roof, on) = (floors.ToArray(), roofs.ToArray(), ons.ToArray());
        cellOf = new int[floor.Length];
        fits = new bool[floor.Length];
        swims = new bool[floor.Length];
        Parallel.For(0, deep, j =>
        {
            for (int c = j * wide; c < (j + 1) * wide; c++)
                for (int k = first[c]; k < first[c + 1]; k++)
                {
                    cellOf[k] = c;
                    swims[k] = water[c] - floor[k] > Swims && roof[k] > water[c] + Afloat;
                    fits[k] = swims[k] || water[c] - floor[k] <= Swims && Fits(c, k);
                }
        });
        foreach (var (foot, head) in asked.climbs)
        {
            if (Near(foot, 0.9f, 1.1f) is not { } a || Near(head, 0.9f, 0.7f) is not { } b) continue;
            foreach (int a0 in a) foreach (int b0 in b)
            {
                Link(up, a0, b0);
                Link(down, b0, a0);
            }
        }
        Gaps();
        Parallel.Invoke(() => outOf = Reached(true), () => into = Reached(false));
        LeapsOut();
        Dropped();
    }

    public bool ComeTo(Vector3 p)
    {
        for (int d = 0; d < 9; d++)
        {
            int c = CellAt(p.x + (d % 3 - 1) * asked.cell, p.z + (d / 3 - 1) * asked.cell);
            if (c < 0) continue;
            for (int k = first[c]; k < first[c + 1]; k++) if (into[k] && Mathf.Abs(High(k) - p.y) < 1f) return true;
        }
        return false;
    }

    static void Link(Dictionary<int, List<int>> links, int a, int b)
    {
        if (!links.TryGetValue(a, out var l)) links[a] = l = new List<int>();
        l.Add(b);
        if (!links.TryGetValue(b, out l)) links[b] = l = new List<int>();
        l.Add(a);
    }

    sealed class ByHeight : IComparer<Mark>
    {
        public static readonly ByHeight One = new();

        public int Compare(Mark a, Mark b) => a.lo != b.lo ? a.lo.CompareTo(b.lo) : a.kind.CompareTo(b.kind);
    }

    List<int> Near(Vector3 p, float within, float by)
    {
        var found = new List<int>();
        int r = Mathf.CeilToInt(within / asked.cell);
        for (int j = -r; j <= r; j++)
            for (int i = -r; i <= r; i++)
            {
                int c = CellAt(p.x + i * asked.cell, p.z + j * asked.cell);
                if (c < 0) continue;
                for (int k = first[c]; k < first[c + 1]; k++)
                    if (fits[k] && Mathf.Abs(High(k) - p.y) <= by) found.Add(k);
            }
        return found.Count == 0 ? null : found;
    }

    List<Mark> Marked()
    {
        var all = new List<Mark>();
        Parallel.ForEach(Enumerable.Range(0, asked.solids.Count), () => new List<Mark>(), (s, _, mine) =>
        {
            var v = asked.solids[s].triangles;
            for (int t = 0; t + 2 < v.Count; t += 3) Lay(v[t], v[t + 1], v[t + 2], (short)s, mine);
            return mine;
        }, mine =>
        {
            lock (all) all.AddRange(mine);
        });
        return all;
    }

    void Lay(Vector3 p, Vector3 q, Vector3 r, short s, List<Mark> into)
    {
        float cell = asked.cell;
        var n = Vector3.Cross(q - p, r - p);
        float size = n.magnitude;
        if (size < 1e-9f) return;
        n /= size;
        Vector3 lo = Vector3.Min(p, Vector3.Min(q, r)), hi = Vector3.Max(p, Vector3.Max(q, r));
        int i0 = Mathf.Max(0, Mathf.FloorToInt((lo.x - asked.lo.x) / cell)), i1 = Mathf.Min(wide - 1, Mathf.FloorToInt((hi.x - asked.lo.x) / cell)), j0 = Mathf.Max(0, Mathf.FloorToInt((lo.z - asked.lo.y) / cell)), j1 = Mathf.Min(deep - 1, Mathf.FloorToInt((hi.z - asked.lo.y) / cell));
        if (i0 > i1 || j0 > j1) return;
        if (n.y >= Slides || n.y <= -Steep)
        {
            float area = (q.x - p.x) * (r.z - p.z) - (r.x - p.x) * (q.z - p.z);
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    float x = asked.lo.x + (i + 0.5f) * cell, z = asked.lo.y + (j + 0.5f) * cell;
                    float u = ((q.x - x) * (r.z - z) - (r.x - x) * (q.z - z)) / area, w = ((r.x - x) * (p.z - z) - (p.x - x) * (r.z - z)) / area, o = 1f - u - w;
                    if (u < -1e-5f || w < -1e-5f || o < -1e-5f) continue;
                    into.Add(new Mark { cell = j * wide + i, lo = u * p.y + w * q.y + o * r.y, on = s, kind = (sbyte)(n.y > 0f ? 1 : -1) });
                }
            if (Mathf.Abs(n.y) >= Steep) return;
        }
        Span<Vector3> a = stackalloc Vector3[10], b = stackalloc Vector3[10], strip = stackalloc Vector3[10];
        for (int i = i0; i <= i1; i++)
        {
            float x = asked.lo.x + i * cell;
            (a[0], a[1], a[2]) = (p, q, r);
            int m = Cut(a, 3, b, true, x, true);
            m = Cut(b, m, strip, true, x + cell, false);
            if (m < 3) continue;
            for (int j = j0; j <= j1; j++)
            {
                float z = asked.lo.y + j * cell;
                int k = Cut(strip, m, b, false, z, true);
                k = Cut(b, k, a, false, z + cell, false);
                if (k < 3) continue;
                float least = float.MaxValue, most = float.MinValue;
                for (int e = 0; e < k; e++) (least, most) = (Mathf.Min(least, a[e].y), Mathf.Max(most, a[e].y));
                into.Add(new Mark { cell = j * wide + i, lo = least, hi = most, on = s, kind = 0 });
            }
        }
    }

    static int Cut(ReadOnlySpan<Vector3> from, int n, Span<Vector3> to, bool byX, float at, bool above)
    {
        int m = 0;
        for (int i = 0; i < n; i++)
        {
            Vector3 p = from[i], q = from[(i + 1) % n];
            float dp = (byX ? p.x : p.z) - at, dq = (byX ? q.x : q.z) - at;
            if (!above) (dp, dq) = (-dp, -dq);
            if (dp >= 0f) to[m++] = p;
            if (dp >= 0f != dq >= 0f) to[m++] = p + (q - p) * (dp / (dp - dq));
        }
        return m;
    }

    Vector3 Spot(int k) => new(X(cellOf[k]), High(k), Z(cellOf[k]));

    float HeadOf(int c) => inTown[c] ? TownHead : Head;

    bool Fits(int c, int k)
    {
        if (roof[k] - floor[k] < HeadOf(c)) return false;
        if (!inTown[c]) return !WalledIn(c, floor[k] + Jumps, floor[k] + Head);
        int r = Mathf.CeilToInt(0.18f / asked.cell), x = c % wide, z = c / wide;
        for (int j = -r; j <= r; j++)
            for (int i = -r; i <= r; i++)
                if (Mathf.Sqrt(i * i + j * j) * asked.cell <= 0.18f && x + i >= 0 && z + j >= 0 && x + i < wide && z + j < deep && WalledIn(c + j * wide + i, floor[k] + WallFrom, floor[k] + TownHead)) return false;
        return true;
    }

    bool WalledIn(int c, float from, float to)
    {
        for (int w = wallFirst[c]; w < wallFirst[c + 1]; w++)
            if (wallHi[w] > from && wallLo[w] < to) return true;
        return false;
    }

    float High(int k) => swims[k] ? water[cellOf[k]] - 0.1f : floor[k];

    float Rises(int k)
    {
        int c = cellOf[k];
        if (swims[k]) return Hauls;
        float deep = water[c] - floor[k];
        return deep > TooDeepToJump ? deep + Hauls : inTown[c] ? TownJumps : Jumps;
    }

    const float Drops = 1f, Under = 0.6f, Over = 0.05f;

    bool Wide(int c, float low, float high)
    {
        if (!inTown[c]) return true;
        for (int k = 0; k < 4; k++)
        {
            int i = c % wide - k % 2, j = c / wide - k / 2;
            if (i >= 0 && j >= 0 && i + 1 < wide && j + 1 < deep && Falls(j * wide + i) && Falls(j * wide + i + 1) && Falls((j + 1) * wide + i) && Falls((j + 1) * wide + i + 1)) return true;
        }
        return false;

        bool Falls(int o)
        {
            for (int g = first[o]; g < first[o + 1]; g++) if (floor[g] > low + Under && floor[g] <= high + Over) return false;
            return true;
        }
    }

    bool Goes(int a, int b)
    {
        if (!fits[b]) return false;
        float from = High(a), to = High(b);
        if (from - to > Drops && !Wide(cellOf[b], to, from)) return false;
        if (swims[a] && swims[b]) return to - from < Hauls;
        if (swims[b] && water[cellOf[b]] - from <= Swims + 0.5f) return roof[b] >= Mathf.Max(from, to) + (from > water[cellOf[b]] ? HeadOf(cellOf[b]) : Afloat);
        if (to - from > Rises(a)) return false;
        return roof[b] >= Mathf.Max(from, to) + (swims[a] || swims[b] ? Afloat : HeadOf(cellOf[b]));
    }

    const float Leaps = 1.1f;
    bool[] byGap;
    (int x, int z, (int x, int z)[] over)[] far;

    void Gaps()
    {
        byGap = new bool[wide * deep];
        Parallel.For(0, deep, j =>
        {
            for (int i = 0; i < wide; i++)
                for (int d = 0; d < 9 && !byGap[j * wide + i]; d++)
                {
                    int a = i + d % 3 - 1, b = j + d / 3 - 1, o = b * wide + a;
                    if (a < 0 || b < 0 || a >= wide || b >= deep) continue;
                    bool any = false;
                    for (int g = first[o]; g < first[o + 1]; g++) any |= fits[g];
                    byGap[j * wide + i] = !any;
                }
        });
        var all = new List<(int, int, (int, int)[])>();
        int r = Mathf.FloorToInt(Leaps / asked.cell);
        for (int z = -r; z <= r; z++)
            for (int x = -r; x <= r; x++)
            {
                if (Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) < 2 || (x * x + z * z) * asked.cell * asked.cell > Leaps * Leaps) continue;
                int steps = 2 * Mathf.Max(Mathf.Abs(x), Mathf.Abs(z));
                all.Add((x, z, Enumerable.Range(1, steps - 1).Select(k => (Mathf.RoundToInt(x * k / (float)steps), Mathf.RoundToInt(z * k / (float)steps))).Where(c => c != (0, 0) && c != (x, z)).Distinct().ToArray()));
            }
        far = all.ToArray();
    }

    bool Leapt(int a, int b, (int x, int z)[] over, int x, int z)
    {
        if (swims[a] || !Goes(a, b)) return false;
        float top = Mathf.Max(High(a), High(b));
        foreach (var (dx, dz) in over)
        {
            int o = (z + dz) * wide + x + dx;
            if (WalledIn(o, top + 0.1f, top + HeadOf(o))) return false;
            for (int g = first[o]; g < first[o + 1]; g++)
                if (floor[g] > top + 0.1f && floor[g] < top + HeadOf(o) || floor[g] <= top && roof[g] > top + 0.1f && roof[g] < top + HeadOf(o)) return false;
        }
        return true;
    }

    bool[] Reached(bool back)
    {
        var been = new bool[floor.Length];
        var todo = new Queue<int>();
        void Take(int k)
        {
            if (been[k]) return;
            been[k] = true;
            todo.Enqueue(k);
        }
        if (asked.edgeIsFree)
            for (int c = 0; c < wide * deep; c++)
                if (c < wide || c >= wide * (deep - 1) || c % wide == 0 || c % wide == wide - 1)
                    for (int k = first[c]; k < first[c + 1]; k++) if (fits[k] && (back || asked.comeTo == null || asked.comeTo(new Vector3(X(c), High(k), Z(c))))) Take(k);
        foreach (var p in asked.from) if (Near(p, 0.6f, 0.6f) is { } near) foreach (int k in near) Take(k);
        if (asked.free != null)
            for (int k = 0; k < floor.Length; k++) if (fits[k] && asked.free(new Vector3(X(cellOf[k]), High(k), Z(cellOf[k])))) Take(k);
        while (todo.TryDequeue(out int k))
        {
            int c = cellOf[k], x = c % wide, z = c / wide;
            for (int d = 0; d < 9; d++)
            {
                int i = x + d % 3 - 1, j = z + d / 3 - 1;
                if (d == 4 || i < 0 || j < 0 || i >= wide || j >= deep) continue;
                int o = j * wide + i;
                for (int g = first[o]; g < first[o + 1]; g++)
                    if (!been[g] && (back ? fits[g] && Goes(g, k) : Goes(k, g))) Take(g);
            }
            if (byGap[c]) foreach (var (dx, dz, over) in far)
            {
                int i = x + dx, j = z + dz;
                if (i < 0 || j < 0 || i >= wide || j >= deep || !byGap[j * wide + i]) continue;
                for (int g = first[j * wide + i]; g < first[j * wide + i + 1]; g++)
                    if (!been[g] && fits[g] && (back ? Leapt(g, k, over, x, z) : Leapt(k, g, over, x, z))) Take(g);
            }
            if (up.TryGetValue(k, out var ups)) foreach (int g in ups) Take(g);
            if (down.TryGetValue(k, out var downs)) foreach (int g in downs) Take(g);
        }
        return been;
    }

    void LeapsOut()
    {
        var todo = new Queue<int>();
        void Leaves(int k)
        {
            outOf[k] = true;
            todo.Enqueue(k);
        }
        while (true)
        {
            for (int k = 0; k < floor.Length; k++)
                if (into[k] && !outOf[k] && fits[k] && LeapsFrom(k)) Leaves(k);
            if (todo.Count == 0) return;
            while (todo.TryDequeue(out int k))
                for (int d = 0; d < 9; d++)
                {
                    int c = cellOf[k], i = c % wide + d % 3 - 1, j = c / wide + d / 3 - 1;
                    if (d == 4 || i < 0 || j < 0 || i >= wide || j >= deep) continue;
                    for (int g = first[j * wide + i]; g < first[j * wide + i + 1]; g++)
                        if (into[g] && !outOf[g] && fits[g] && Goes(g, k)) Leaves(g);
                }
        }
    }

    bool LeapsFrom(int k)
    {
        int c = cellOf[k], x = c % wide, z = c / wide;
        foreach (var (dx, dz, over) in far)
        {
            int i = x + dx, j = z + dz;
            if (i < 0 || j < 0 || i >= wide || j >= deep) continue;
            for (int g = first[j * wide + i]; g < first[j * wide + i + 1]; g++) if (outOf[g] && fits[g] && Leapt(k, g, over, x, z)) return true;
        }
        return false;
    }

    void Dropped()
    {
        for (int k = 0; k < floor.Length; k++)
        {
            if (!into[k] || swims[k]) continue;
            int c = cellOf[k], x = c % wide, z = c / wide;
            if (x < 2 || z < 2 || x > wide - 3 || z > deep - 3) continue;
            foreach (int o in new[] { c - 1, c + 1, c - wide, c + wide })
            {
                if (first[o] != first[o + 1] || WalledIn(o, Dry, floor[k] + Head) || WalledIn(o + o - c, Dry, floor[k] + Head) || first[o + o - c] != first[o + o - c + 1]) continue;
                through.Add(new Vector3(X(o), floor[k], Z(o)));
            }
        }
    }

    public List<Held> Places(int least = 4)
    {
        var all = new List<Held>();
        var seen = new bool[floor.Length];
        for (int s = 0; s < floor.Length; s++)
        {
            if (seen[s] || !into[s] || outOf[s]) continue;
            var some = new List<int> { s };
            seen[s] = true;
            float rim = float.MaxValue, drops = float.MaxValue;
            (Vector3, Vector3)? enters = null, lip = null;
            void Enters(int a, int b)
            {
                if (High(a) - High(b) >= drops) return;
                drops = High(a) - High(b);
                enters = (Spot(a), Spot(b));
            }
            for (int at = 0; at < some.Count; at++)
            {
                int c = cellOf[some[at]], x = c % wide, z = c / wide;
                for (int d = 0; d < 9; d++)
                {
                    int i = x + d % 3 - 1, j = z + d / 3 - 1;
                    if (i < 0 || j < 0 || i >= wide || j >= deep) continue;
                    int o = j * wide + i;
                    for (int g = first[o]; g < first[o + 1]; g++)
                        if (into[g] && !outOf[g])
                        {
                            if (seen[g] || !Goes(some[at], g) && !Goes(g, some[at])) continue;
                            seen[g] = true;
                            some.Add(g);
                        }
                        else if (outOf[g] && Goes(g, some[at]))
                        {
                            if (High(g) - High(some[at]) < rim) (rim, lip) = (High(g) - High(some[at]), (Spot(some[at]), Spot(g)));
                            if (into[g]) Enters(g, some[at]);
                        }
                }
                if (byGap[c]) foreach (var (dx, dz, over) in far)
                {
                    int i = x + dx, j = z + dz;
                    if (i < 0 || j < 0 || i >= wide || j >= deep || !byGap[j * wide + i]) continue;
                    for (int g = first[j * wide + i]; g < first[j * wide + i + 1]; g++)
                        if (into[g] && outOf[g] && High(g) - High(some[at]) < drops && Leapt(g, some[at], over.Select(o => (o.x - dx, o.z - dz)).ToArray(), i, j)) Enters(g, some[at]);
                }
            }
            if (some.Count < least || !Broad(some)) continue;
            var h = new Held { enters = enters, lip = lip, area = some.Count * asked.cell * asked.cell, short_ = rim, wet = some.Count(k => swims[k] || water[cellOf[k]] > floor[k] + TooDeepToJump) * 2 > some.Count, lo = Vector3.one * Open, hi = Vector3.one * -Open };
            foreach (int k in some)
            {
                var p = new Vector3(X(cellOf[k]), High(k), Z(cellOf[k]));
                h.cells.Add(p);
                h.lo = Vector3.Min(h.lo, p);
                h.hi = Vector3.Max(h.hi, p);
            }
            h.at = h.cells.OrderBy(p => (p - (h.lo + h.hi) * 0.5f).sqrMagnitude).First();
            h.by = string.Join(", ", some.GroupBy(k => Name(on[k])).OrderByDescending(g => g.Count()).Take(3).Select(g => g.Key));
            all.Add(h);
        }
        return all.OrderByDescending(h => h.area).ToList();
    }

    bool Broad(List<int> some)
    {
        var cells = some.Select(k => cellOf[k]).ToHashSet();
        return cells.Any(c => cells.Contains(c + 1) && cells.Contains(c + wide) && cells.Contains(c + wide + 1));
    }

    public string Name(int s) => s < 0 ? "ground" : asked.solids[s].name;

    public const float FarFromOut = 40f;

    public List<(Vector3 at, float away, int cells)> NoWayUp(float most = FarFromOut)
    {
        var far = new float[floor.Length];
        Array.Fill(far, float.MaxValue);
        var todo = new PriorityQueue<int, float>();
        IEnumerable<int> Round(int k)
        {
            int c = cellOf[k], x = c % wide, z = c / wide;
            for (int d = 0; d < 9; d++)
            {
                int i = x + d % 3 - 1, j = z + d / 3 - 1;
                if (d == 4 || i < 0 || j < 0 || i >= wide || j >= deep) continue;
                for (int g = first[j * wide + i]; g < first[j * wide + i + 1]; g++) yield return g;
            }
        }
        for (int k = 0; k < floor.Length; k++)
        {
            if (!swims[k] || !into[k] || !(Round(k).Any(g => !swims[g] && outOf[g] && Goes(k, g)) || up.ContainsKey(k) || down.ContainsKey(k))) continue;
            far[k] = 0f;
            todo.Enqueue(k, 0f);
        }
        while (todo.TryDequeue(out int k, out float so))
        {
            if (so > far[k]) continue;
            foreach (int g in Round(k))
            {
                float now = so + (cellOf[g] / wide != cellOf[k] / wide && cellOf[g] % wide != cellOf[k] % wide ? 1.4142f : 1f) * asked.cell;
                if (!swims[g] || !Goes(g, k) || now >= far[g]) continue;
                far[g] = now;
                todo.Enqueue(g, now);
            }
        }
        var bad = Enumerable.Range(0, floor.Length).Where(k => swims[k] && into[k] && far[k] > most && Round(k).Any(g => !swims[g] && into[g] && Goes(g, k))).ToHashSet();
        var list = new List<(Vector3, float, int)>();
        while (bad.Count > 0)
        {
            var some = new List<int> { bad.OrderByDescending(k => far[k]).First() };
            bad.Remove(some[0]);
            for (int at = 0; at < some.Count; at++)
            {
                var near = new List<int>();
                int c = cellOf[some[at]];
                for (int j = -8; j <= 8; j++)
                    for (int i = -8; i <= 8; i++)
                        if (c % wide + i >= 0 && c % wide + i < wide && c / wide + j >= 0 && c / wide + j < deep)
                            for (int g = first[c + j * wide + i]; g < first[c + j * wide + i + 1]; g++) if (bad.Remove(g)) near.Add(g);
                some.AddRange(near);
            }
            int w = some[0];
            list.Add((new Vector3(X(cellOf[w]), High(w), Z(cellOf[w])), far[w], some.Count));
        }
        return list;
    }

    public string Rim(int most = 1)
    {
        var said = new System.Text.StringBuilder();
        var rims = new List<(float rise, int held, int leaves)>();
        for (int k = 0; k < floor.Length; k++)
        {
            if (!into[k] || outOf[k]) continue;
            int c = cellOf[k], x = c % wide, z = c / wide;
            for (int d = 0; d < 9; d++)
            {
                int i = x + d % 3 - 1, j = z + d / 3 - 1;
                if (i < 0 || j < 0 || i >= wide || j >= deep) continue;
                for (int g = first[j * wide + i]; g < first[j * wide + i + 1]; g++) if (outOf[g]) rims.Add((High(g) - High(k), k, g));
            }
        }
        foreach (var (rise, held, leaves) in rims.OrderBy(r => r.rise).Take(most))
        {
            int c = cellOf[held], y0 = Mathf.RoundToInt(High(held));
            said.Append($"  rim {rise:0.00}: held ({X(c):0.0}, {High(held):0.00}, {Z(c):0.0}) under {roof[held]:0.00}, leaves {High(leaves):0.00} under {roof[leaves]:0.00}\n");
            for (int j = -5; j <= 5; j++)
            {
                for (int i = -7; i <= 7; i++)
                {
                    int o = c + j * wide + i, best = -1;
                    for (int g = first[o]; g < first[o + 1]; g++) if (best < 0 || Mathf.Abs(High(g) - High(held)) < Mathf.Abs(High(best) - High(held))) best = g;
                    said.Append(best < 0 ? "      ." : $"{High(best) - High(held),6:0.0}{(!fits[best] ? "x" : !into[best] ? "?" : outOf[best] ? "+" : "-")}");
                }
                said.Append('\n');
            }
        }
        return said.ToString();
    }

    public string Column(float x, float z)
    {
        int c = CellAt(x, z);
        if (c < 0) return "outside";
        string all = $"({x:0.0}, {z:0.0}) water {water[c]:0.0}:";
        for (int k = first[c]; k < first[c + 1]; k++) all += $" {floor[k]:0.00}{(roof[k] < Open ? $" under {roof[k]:0.00}" : "")} {Name(on[k])}{(fits[k] ? "" : " no room")}{(swims[k] ? " swims" : "")}{(into[k] ? " in" : "")}{(outOf[k] ? " out" : "")};";
        for (int w = wallFirst[c]; w < wallFirst[c + 1]; w++) all += $" wall {wallLo[w]:0.00}-{wallHi[w]:0.00}";
        return all;
    }

    public string Said()
    {
        int been = into.Count(b => b);
        return $"{asked.name}: {wide * asked.cell:0} x {deep * asked.cell:0} m, {floor.Length} floors, {been * asked.cell * asked.cell:0} m2 come to, {fits.Count(f => f) * asked.cell * asked.cell:0} m2 in all";
    }
}
