// Broken rock laid on an island's steep ground (#1660): how far each place lies behind the old face (the exact distance to the drawn grid's steep triangles, kept on a lattice made a block at a time), which piece of wall it falls in (cells of about 40 m, each facing its own way, a gully or a step between them), what is spared, the fan of stone at the foot, and so whether a place is rock or air. Nothing here moves the height map: what is not steep, or is spared, is the grid's own ground. Places are whole numbers of 1/256 m; only + - x / and square roots are used.
using System;
using System.Collections.Generic;
using UnityEngine;

public enum RockSide { Air, Ground, Heap, Wall }

public readonly struct KeptRound
{
    public readonly float x, y, z, whole, fades;

    public KeptRound(Vector3 at, float whole, float fades)
    {
        x = Snapped(at.x);
        y = Snapped(at.y);
        z = Snapped(at.z);
        this.whole = Snapped(whole);
        this.fades = fades;
    }

    static float Snapped(float v) => Mathf.Floor(v * 64f + 0.5f) / 64f;

    public float Wide => whole + fades;
}

public struct KeptHere
{
    public const float SameHeight = 2f;
    public const int Most = 4;

    Vector3 a, b, c, d;
    int count;

    Vector3 this[int k]
    {
        get => k == 0 ? a : k == 1 ? b : k == 2 ? c : d;
        set
        {
            if (k == 0) a = value;
            else if (k == 1) b = value;
            else if (k == 2) c = value;
            else d = value;
        }
    }

    public void Take(Vector3 one)
    {
        int at = 0;
        while (at < count && this[at].x <= one.x)
            if (Mathf.Abs(this[at++].y - one.y) < SameHeight) return;
        if (at >= Most) return;
        int until = at;
        while (until < count && Mathf.Abs(this[until].y - one.y) >= SameHeight) until++;
        if (until == count) count = Mathf.Min(Most, count + 1);
        for (int k = Mathf.Min(until, Most - 1); k > at; k--) this[k] = this[k - 1];
        this[at] = one;
    }

    public bool Any => count > 0;

    public float Holds(float y)
    {
        float most = 0f;
        for (int k = 0; k < count; k++) most = Mathf.Max(most, BrokenCliffs.Holds(this[k], y));
        return most;
    }
}

public sealed class BrokenCliffs
{
    public const int Unit = WallPiece.Unit;
    public const float Steep = 1.43f, Joins = 1.1f, Gentle = 0.85f, Least = 6f, Under = -4f, CutsTo = 12f, Lattice = 4f, Far = 17f, LiesAt = 0.675f, Sunk = 0.12f, Gully = 4f, HeldDown = 16f, HeldFades = 4f, HeldSpread = 0.5f, HeldBed = 5.3f, HeldOver = 3f, CalmMost = 4.5f, CrestWide = 11f, CrestHeld = 13f, NoHeap = -1e6f, RisesIn = 0.32f, PitLeft = 0.5f, KeptWide = 16f, FanWide = 14f;
    const int Block = 8, CellWide = 40, Fine = 128;
    const int Salt = 16620;

    public readonly int n, seed;
    public readonly float step, half;
    public readonly float[] heights;
    public readonly bool[] hole;
    public readonly int holes;
    public readonly float[] heap;
    readonly float[] crest;
    readonly float[] reach;
    readonly Dictionary<long, List<KeptRound>> kept = new();
    readonly float back;
    readonly bool[] steep;
    readonly WallPiece[] pieces;
    readonly Dictionary<long, short[]> blocks = new();
    readonly Dictionary<long, Cell> cells = new();
    readonly Vector2 weather;

    internal struct Cell
    {
        public int x, z;
        public int ox, oz;
        public int pick, wide, lift, mirror, scale, large;
    }

    public BrokenCliffs(float[] heights, int n, float step, float half, int seed, WallPiece[] pieces, List<KeptRound> keeps = null, Vector2 weatherFrom = default)
    {
        this.n = n;
        this.step = step;
        this.half = half;
        this.seed = seed;
        back = 0.3f + 0.5f * step;
        this.pieces = pieces;
        weather = weatherFrom;
        this.heights = new float[n * n];
        for (int k = 0; k < heights.Length; k++) this.heights[k] = Mathf.Floor(heights[k] * 64f + 0.5f) / 64f;
        int q = n - 1;
        steep = new bool[q * q * 2];
        reach = new float[q * q];
        FindSteep();
        if (keeps != null)
            foreach (var r in keeps) Keep(r);
        heap = new float[n * n];
        var near = Feet();
        crest = Crests(near);
        hole = new bool[q * q];
        for (int j = 0; j < q; j++)
            for (int i = 0; i < q; i++)
            {
                int k = j * n + i;
                hole[j * q + i] = Mathf.Min(Mathf.Min(near[k], near[k + 1]), Mathf.Min(near[k + n], near[k + n + 1])) < 1f || Heaped(k) || Heaped(k + 1) || Heaped(k + n) || Heaped(k + n + 1);
                if (hole[j * q + i]) holes++;
            }
        if (holes > 0) FillPits();
    }

    void FillPits()
    {
        var tops = new float[n * n];
        var level = new float[n * n];
        var line = new SortedLevels();
        bool Inner(int k)
        {
            int i = k % n, j = k / n;
            return i > 0 && j > 0 && i < n - 1 && j < n - 1 && hole[j * (n - 1) + i] && hole[(j - 1) * (n - 1) + i - 1] && hole[j * (n - 1) + i - 1] && hole[(j - 1) * (n - 1) + i];
        }
        LowWork.For(0, n, j =>
        {
            for (int k = j * n; k < (j + 1) * n; k++) tops[k] = Mathf.Max(0f, Inner(k) ? TopAt(k % n * step - half, j * step - half) : heights[k]);
        });
        for (int k = 0; k < tops.Length; k++)
        {
            int i = k % n, j = k / n;
            bool inner = Inner(k);
            level[k] = inner ? float.MaxValue : tops[k];
            if (inner) continue;
            bool beside = false;
            for (int e = 0; e < 4 && !beside; e++)
            {
                int a = i + (e == 0 ? 1 : e == 1 ? -1 : 0), b = j + (e == 2 ? 1 : e == 3 ? -1 : 0);
                beside = a > 0 && b > 0 && a < n - 1 && b < n - 1 && hole[b * (n - 1) + a];
            }
            if (beside) line.Add(tops[k], k);
        }
        while (line.Take(out float from, out int k))
        {
            if (from > level[k]) continue;
            int i = k % n, j = k / n;
            for (int e = 0; e < 4; e++)
            {
                int a = i + (e == 0 ? 1 : e == 1 ? -1 : 0), b = j + (e == 2 ? 1 : e == 3 ? -1 : 0), o = b * n + a;
                if (a < 0 || b < 0 || a >= n || b >= n) continue;
                float to = Mathf.Max(from, tops[o]);
                if (to >= level[o]) continue;
                level[o] = to;
                line.Add(to, o);
            }
        }
        for (int j = 1; j < n - 1; j++)
            for (int i = 1; i < n - 1; i++)
            {
                int k = j * n + i;
                if (level[k] >= float.MaxValue || level[k] - tops[k] < 1f) continue;
                for (int c = 0; c < 9; c++)
                {
                    int o = k + (c / 3 - 1) * n + c % 3 - 1;
                    if (tops[o] >= level[k] - PitLeft || o == k) heap[o] = Mathf.Max(heap[o], level[k] - PitLeft);
                }
            }
    }

    public bool Any => holes > 0;

    bool Heaped(int k) => heap[k] > heights[k] + 0.02f;

    public Vector3 Point(int i, int j) => new(i * step - half, heights[j * n + i], j * step - half);

    void Corners(int quad, bool far, out Vector3 a, out Vector3 b, out Vector3 c)
    {
        int q = n - 1, i = quad % q, j = quad / q;
        b = Point(i + 1, j);
        c = Point(i, j + 1);
        a = far ? Point(i + 1, j + 1) : Point(i, j);
    }

    void FindSteep()
    {
        int q = n - 1;
        for (int k = 0; k < q * q; k++)
        {
            float rise = Rise(k), high = Mathf.Max(Mathf.Max(heights[k / q * n + k % q], heights[k / q * n + k % q + 1]), Mathf.Max(heights[(k / q + 1) * n + k % q], heights[(k / q + 1) * n + k % q + 1]));
            steep[2 * k] = steep[2 * k + 1] = rise > Joins * Joins && high > Under;
        }
        var seen = new bool[q * q];
        var line = new List<int>();
        for (int from = 0; from < q * q; from++)
        {
            if (seen[from] || !(steep[2 * from] || steep[2 * from + 1])) continue;
            line.Clear();
            line.Add(from);
            seen[from] = true;
            float lo = float.MaxValue, hi = float.MinValue, steepest = 0f;
            for (int at = 0; at < line.Count; at++)
            {
                int k = line[at], i = k % q, j = k / q;
                Range(i, j, ref lo, ref hi);
                steepest = Mathf.Max(steepest, Rise(k));
                for (int b = Mathf.Max(0, j - 1); b <= Mathf.Min(q - 1, j + 1); b++)
                    for (int a = Mathf.Max(0, i - 1); a <= Mathf.Min(q - 1, i + 1); a++)
                    {
                        int o = b * q + a;
                        if (seen[o] || !(steep[2 * o] || steep[2 * o + 1])) continue;
                        seen[o] = true;
                        line.Add(o);
                    }
            }
            bool stays = hi - Mathf.Max(lo, Under) >= Least && steepest > Steep * Steep;
            int around = Mathf.CeilToInt(20f / step);
            foreach (int k in line)
            {
                if (!stays)
                {
                    steep[2 * k] = steep[2 * k + 1] = false;
                    continue;
                }
                float l = float.MaxValue, h = float.MinValue;
                for (int b = Mathf.Max(0, k / q - around); b <= Mathf.Min(q - 1, k / q + around); b++)
                    for (int a = Mathf.Max(0, k % q - around); a <= Mathf.Min(q - 1, k % q + around); a++)
                        if (seen[b * q + a] && (steep[2 * (b * q + a)] || steep[2 * (b * q + a) + 1])) Range(a, b, ref l, ref h);
                reach[k] = Mathf.Min(1f, Mathf.Max(0.4f, 0.3f + (h - Mathf.Max(l, Under)) / 45f));
            }
        }
    }

    float Rise(int quad)
    {
        int q = n - 1, k = quad / q * n + quad % q;
        float u = (heights[k + 1] - heights[k] + heights[k + n + 1] - heights[k + n]) * 0.5f, v = (heights[k + n] - heights[k] + heights[k + n + 1] - heights[k + 1]) * 0.5f;
        return (u * u + v * v) / (step * step);
    }

    void Keep(KeptRound r)
    {
        for (int j = Mathf.FloorToInt((r.z - r.Wide - HeldSpread * HeldDown) / KeptWide); j <= Mathf.FloorToInt((r.z + r.Wide + HeldSpread * HeldDown) / KeptWide); j++)
            for (int i = Mathf.FloorToInt((r.x - r.Wide - HeldSpread * HeldDown) / KeptWide); i <= Mathf.FloorToInt((r.x + r.Wide + HeldSpread * HeldDown) / KeptWide); i++)
            {
                long key = Key(i, 0, j);
                if (!kept.TryGetValue(key, out var some)) kept[key] = some = new List<KeptRound>();
                some.Add(r);
            }
    }

    public KeptHere Spare(float x, float z)
    {
        var here = new KeptHere();
        if (!kept.TryGetValue(Key(Mathf.FloorToInt(x / KeptWide), 0, Mathf.FloorToInt(z / KeptWide)), out var some)) return here;
        foreach (var r in some)
        {
            float dx = x - r.x, dz = z - r.z, d = dx * dx + dz * dz, wide = r.Wide + HeldSpread * HeldDown;
            if (d >= wide * wide) continue;
            float past = ((r.fades < 1f ? Mathf.Max(Mathf.Abs(0.8f * dx + 0.6f * dz), Mathf.Abs(0.8f * dz - 0.6f * dx)) : Mathf.Sqrt(d)) - r.whole) / r.fades;
            here.Take(new Vector3(past, r.y, r.fades));
        }
        return here;
    }

    public static float Holds(Vector3 kept, float y)
    {
        float under = kept.y - y;
        return Mathf.Clamp01(1f - kept.x + HeldSpread * HeldBed * Mathf.Floor(Mathf.Clamp(under - 0.6f, 0f, HeldDown) / HeldBed) / kept.z) * Mathf.Clamp01((HeldDown + HeldFades - under) / HeldFades) * Mathf.Clamp01((HeldOver + 2f + under) / 2f);
    }

    void Range(int i, int j, ref float lo, ref float hi)
    {
        int k = j * n + i;
        lo = Mathf.Min(lo, Mathf.Min(Mathf.Min(heights[k], heights[k + 1]), Mathf.Min(heights[k + n], heights[k + n + 1])));
        hi = Mathf.Max(hi, Mathf.Max(Mathf.Max(heights[k], heights[k + 1]), Mathf.Max(heights[k + n], heights[k + n + 1])));
    }

    float[] Feet()
    {
        int q = n - 1;
        float[] near = new float[n * n], nearest = new float[n * n];
        bool[] before = new bool[n * n], brink = new bool[n * n];
        for (int k = 0; k < near.Length; k++)
        {
            near[k] = nearest[k] = 99f;
            heap[k] = NoHeap;
        }
        for (int quad = 0; quad < q * q; quad++)
        {
            if (!steep[2 * quad] && !steep[2 * quad + 1]) continue;
            int i = quad % q, j = quad / q;
            float lo = float.MaxValue, hi = float.MinValue, cuts = Mathf.Min(1f, reach[quad] + 0.2f) * (CutsTo + 2f);
            Range(i, j, ref lo, ref hi);
            for (int c = 0; c < 4; c++)
            {
                int o = (j + c / 2) * n + i + c % 2;
                brink[o] |= lo < heights[o] - 2f;
            }
            int around = Mathf.CeilToInt(cuts / step);
            for (int b = Mathf.Max(0, j - around); b <= Mathf.Min(n - 1, j + 1 + around); b++)
                for (int a = Mathf.Max(0, i - around); a <= Mathf.Min(n - 1, i + 1 + around); a++)
                {
                    float dx = Mathf.Max(0f, Mathf.Max(i - a, a - i - 1)) * step, dz = Mathf.Max(0f, Mathf.Max(j - b, b - j - 1)) * step, d = Mathf.Sqrt(dx * dx + dz * dz);
                    int k = b * n + a;
                    if (d > 0f && (d < nearest[k] || d == nearest[k] && heights[k] * 2f >= lo + hi)) before[k] = heights[k] * 2f < lo + hi;
                    if (d < nearest[k]) nearest[k] = d;
                    if (heights[k] > lo - 0.5f) near[k] = Mathf.Min(near[k], d / cuts);
                }
        }
        for (int k = 0; k < near.Length; k++)
            if (before[k] && nearest[k] > 0f) heap[k] = heights[k] - 0.02f;
        for (int k = 0; k < near.Length; k++)
            if (Foot(k, out float rises)) Fan(k, rises, brink);
        return near;
    }

    float[] Crests(float[] near)
    {
        var tops = new float[n * n];
        int around = Mathf.Max(2, Mathf.RoundToInt(CrestWide / step));
        for (int j = around; j < n - around; j++)
            for (int i = around; i < n - around; i++)
            {
                int k = j * n + i;
                if (near[k] > 1.5f || heights[k] < Least) continue;
                float falls = 0f;
                for (int w = 0; w < 4; w++)
                {
                    int d = w == 0 ? around : w == 1 ? around * n : w == 2 ? around * 7 / 10 * (n + 1) : around * 7 / 10 * (n - 1);
                    falls = Mathf.Max(falls, Mathf.Min(heights[k] - heights[k - d], heights[k] - heights[k + d]));
                }
                tops[k] = Mathf.Clamp01((falls - 1.5f) / 5f);
            }
        return tops;
    }

    float Crest(float x, float z)
    {
        return CrestHeld * Read(crest, x, z);
    }

    bool Foot(int k, out float rises)
    {
        int q = n - 1, i = k % n, j = k / n;
        rises = 0f;
        bool gentle = false;
        for (int b = j - 1; b <= j; b++)
            for (int a = i - 1; a <= i; a++)
            {
                if (a < 0 || b < 0 || a >= q || b >= q) return false;
                int o = b * q + a;
                float lo = float.MaxValue, hi = float.MinValue;
                Range(a, b, ref lo, ref hi);
                if (!steep[2 * o] && !steep[2 * o + 1]) gentle |= hi < heights[k] + 1.5f && Rise(o) < Gentle * Gentle;
                else if (lo < heights[k] - 2f) return false;
                else rises = Mathf.Max(rises, (reach[o] - 0.3f) * 45f);
            }
        return gentle && rises > 0f;
    }

    void Fan(int foot, float rises, bool[] brink)
    {
        int i = foot % n, j = foot / n, around = Mathf.CeilToInt(FanWide / step);
        float x = i * step - half, z = j * step - half, fan = Noise(x / 27f, z / 27f, 1) + 0.6f * Noise(x / 10f, z / 10f, 2);
        float tall = Mathf.Min(7.5f, 0.21f * rises) * Mathf.Clamp01(0.5f + 0.9f * fan), from = Mathf.Max(heights[foot], Under);
        for (int b = Mathf.Max(0, j - around); b <= Mathf.Min(n - 1, j + around); b++)
            for (int a = Mathf.Max(0, i - around); a <= Mathf.Min(n - 1, i + around); a++)
            {
                float d = Mathf.Sqrt((a - i) * (a - i) + (b - j) * (b - j)) * step;
                int k = b * n + a;
                bool before = heights[k] < heights[foot] + 0.7f;
                if (before && brink[k]) continue;
                if (!before) heap[k] = Mathf.Max(heap[k], Mathf.Min(heights[k], from - 0.1f + RisesIn * d));
                if (tall > 0.5f && (!before || from + tall - LiesAt * d < heights[k] + tall + 1f) && Spare(a * step - half, b * step - half).Holds(heights[k]) < 0.05f) heap[k] = Mathf.Max(heap[k], before ? from + tall - LiesAt * d : Mathf.Min(heights[k] + 0.5f, from + tall + RisesIn * d));
            }
    }

    public static float Noise(float x, float y, int salt)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        float u = x - i, v = y - j;
        u = u * u * (3f - 2f * u);
        v = v * v * (3f - 2f * v);
        float N(int a, int b) => Seeded.Unit(salt, a, b, Salt) * 2f - 1f;
        float low = N(i, j) + (N(i + 1, j) - N(i, j)) * u, up = N(i, j + 1) + (N(i + 1, j + 1) - N(i, j + 1)) * u;
        return low + (up - low) * v;
    }

    float Read(float[] on, float x, float z)
    {
        float u = Mathf.Clamp((x + half) / step, 0f, n - 1.001f), v = Mathf.Clamp((z + half) / step, 0f, n - 1.001f);
        int i = (int)u, j = (int)v, k = j * n + i;
        return IslandPlan.Between(on[k], on[k + 1], on[k + n], on[k + n + 1], u - i, v - j);
    }

    public float Drawn(float x, float z) => Read(heights, x, z);
    public float Heap(float x, float z)
    {
        float h = Read(heap, x, z);
        if (h < NoHeap * 0.5f) return NoHeap;
        float ground = Drawn(x, z), over = Mathf.Clamp01((h - ground) * 1.5f);
        if (over <= 0f) return h;
        float clear = 1f - Spare(x, z).Holds(ground);
        if (clear < 1f) return ground + (h - ground) * clear;
        return h + over * (0.55f * Noise(x / 3.7f, z / 3.7f, 3) + 0.22f * Noise(x / 1.3f, z / 1.3f, 4));
    }

    public bool InHole(float x, float z)
    {
        int i = Mathf.FloorToInt((x + half) / step), j = Mathf.FloorToInt((z + half) / step), q = n - 1;
        return i >= 0 && j >= 0 && i < q && j < q && hole[j * q + i];
    }

    public bool Wall(float x, float z)
    {
        int q = n - 1, i = Mathf.Clamp(Mathf.FloorToInt((x + half) / step), 0, q - 1), j = Mathf.Clamp(Mathf.FloorToInt((z + half) / step), 0, q - 1), k = j * q + i;
        return steep[2 * k] && steep[2 * k + 1];
    }

    static long Key(int x, int y, int z) => ((long)(x + (1 << 20)) << 42) | ((long)(y + (1 << 20)) << 21) | (long)(z + (1 << 20));

    static int Down(int v, int by) => v >= 0 ? v / by : -((by - 1 - v) / by);

    short[] BlockAt(int bx, int by, int bz)
    {
        long key = Key(bx, by, bz);
        lock (blocks)
            if (blocks.TryGetValue(key, out var known)) return known;
        var made = MakeBlock(bx, by, bz);
        lock (blocks) blocks[key] = made;
        return made;
    }

    static readonly short[] Nothing = new short[0];

    short[] MakeBlock(int bx, int by, int bz)
    {
        const int S = Block + 1, L = S + 2;
        int q = n - 1;
        float wide = Block * Lattice, x0 = bx * wide, y0 = by * wide, z0 = bz * wide;
        int i0 = Mathf.Max(0, Mathf.FloorToInt((x0 - Lattice - Far + half) / step)), i1 = Mathf.Min(q - 1, Mathf.FloorToInt((x0 + wide + Lattice + Far + half) / step));
        int j0 = Mathf.Max(0, Mathf.FloorToInt((z0 - Lattice - Far + half) / step)), j1 = Mathf.Min(q - 1, Mathf.FloorToInt((z0 + wide + Lattice + Far + half) / step));
        var some = new List<Face>();
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
                for (int t = 0; t < 2; t++)
                {
                    int k = j * q + i;
                    if (!steep[2 * k + t]) continue;
                    Corners(k, t == 1, out var a, out var b, out var c);
                    var f = new Face(a, b, c, reach[k]);
                    if (f.lo.y > y0 + wide + Lattice + Far || f.hi.y < y0 - Lattice - Far) continue;
                    some.Add(f);
                }
        if (some.Count == 0) return Nothing;
        var faces = some.ToArray();
        var v = new int[L * L * L * 2];
        for (int z = 0; z < L; z++)
            for (int x = 0; x < L; x++)
                for (int y = 0; y < L; y++)
                {
                    double px = x0 + (x - 1) * Lattice, py = y0 + (y - 1) * Lattice, pz = z0 + (z - 1) * Lattice, best = Far * Far, dot = 1.0;
                    float room = 0f;
                    bool any = false;
                    foreach (var f in faces)
                    {
                        double ex = Math.Max(0.0, Math.Max(f.lo.x - px, px - f.hi.x)), ey = Math.Max(0.0, Math.Max(f.lo.y - py, py - f.hi.y)), ez = Math.Max(0.0, Math.Max(f.lo.z - pz, pz - f.hi.z));
                        if (ex * ex + ey * ey + ez * ez > best + 1e-6) continue;
                        double d = f.From(px, py, pz, out double side);
                        if (d > best + 1e-6 || (d > best - 1e-6 && any && Math.Abs(side) <= Math.Abs(dot))) continue;
                        best = Math.Min(d, best);
                        dot = side;
                        room = f.reach;
                        any = true;
                    }
                    double far = any ? Math.Sqrt(best) : Far;
                    int o = ((z * L + y) * L + x) * 2;
                    v[o] = (int)Math.Floor((any && dot > 0.0 ? -far : far) * Fine + 0.5);
                    v[o + 1] = (int)Math.Floor((any ? room : 0f) * Fine + 0.5f);
                }
        var soft = new short[S * S * S * 2];
        for (int z = 0; z < S; z++)
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                    for (int e = 0; e < 2; e++)
                    {
                        long sum = 0;
                        for (int c = 0; c < 27; c++)
                        {
                            int a = c % 3, b = c / 3 % 3, d = c / 9;
                            sum += (long)v[(((z + d) * L + y + b) * L + x + a) * 2 + e] * ((a == 1 ? 2 : 1) * (b == 1 ? 2 : 1) * (d == 1 ? 2 : 1));
                        }
                        soft[((z * S + y) * S + x) * 2 + e] = (short)(sum / 64);
                    }
        return soft;
    }

    readonly struct Face
    {
        public readonly Vector3 a, b, c, lo, hi;
        public readonly float reach;
        readonly double nx, ny, nz;

        public Face(Vector3 a, Vector3 b, Vector3 c, float reach)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.reach = reach;
            lo = Vector3.Min(a, Vector3.Min(b, c));
            hi = Vector3.Max(a, Vector3.Max(b, c));
            double ux = b.x - a.x, uy = b.y - a.y, uz = b.z - a.z, vx = c.x - a.x, vy = c.y - a.y, vz = c.z - a.z;
            double x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx, l = Math.Sqrt(x * x + y * y + z * z) * (y < 0.0 ? -1.0 : 1.0);
            nx = x / l;
            ny = y / l;
            nz = z / l;
        }

        public double From(double px, double py, double pz, out double side)
        {
            double abx = b.x - a.x, aby = b.y - a.y, abz = b.z - a.z, acx = c.x - a.x, acy = c.y - a.y, acz = c.z - a.z;
            double apx = px - a.x, apy = py - a.y, apz = pz - a.z;
            side = apx * nx + apy * ny + apz * nz;
            double d1 = abx * apx + aby * apy + abz * apz, d2 = acx * apx + acy * apy + acz * apz;
            double u, v;
            double bpx = px - b.x, bpy = py - b.y, bpz = pz - b.z, d3 = abx * bpx + aby * bpy + abz * bpz, d4 = acx * bpx + acy * bpy + acz * bpz;
            double cpx = px - c.x, cpy = py - c.y, cpz = pz - c.z, d5 = abx * cpx + aby * cpy + abz * cpz, d6 = acx * cpx + acy * cpy + acz * cpz;
            double vc = d1 * d4 - d3 * d2, vb = d5 * d2 - d1 * d6, va = d3 * d6 - d5 * d4;
            if (d1 <= 0.0 && d2 <= 0.0) (u, v) = (0.0, 0.0);
            else if (d3 >= 0.0 && d4 <= d3) (u, v) = (1.0, 0.0);
            else if (vc <= 0.0 && d1 >= 0.0 && d3 <= 0.0) (u, v) = (d1 / (d1 - d3), 0.0);
            else if (d6 >= 0.0 && d5 <= d6) (u, v) = (0.0, 1.0);
            else if (vb <= 0.0 && d2 >= 0.0 && d6 <= 0.0) (u, v) = (0.0, d2 / (d2 - d6));
            else if (va <= 0.0 && d4 - d3 >= 0.0 && d5 - d6 >= 0.0)
            {
                double w = (d4 - d3) / (d4 - d3 + (d5 - d6));
                (u, v) = (1.0 - w, w);
            }
            else
            {
                double w = 1.0 / (va + vb + vc);
                (u, v) = (vb * w, vc * w);
            }
            double x = a.x + abx * u + acx * v - px, y = a.y + aby * u + acy * v - py, z = a.z + abz * u + acz * v - pz;
            return x * x + y * y + z * z;
        }
    }

    public sealed class Seen
    {
        long key = long.MinValue;
        short[] block;
        long cellKey = long.MinValue;
        readonly Cell[] nine = new Cell[9];

        public int DeepAt(BrokenCliffs of, int x, int y, int z, out int room)
        {
            const int Every = (int)Lattice * Unit, Wide = Block * Every, S = Block + 1;
            int bx = Down(x, Wide), by = Down(y, Wide), bz = Down(z, Wide);
            long k = Key(bx, by, bz);
            if (k != key)
            {
                block = of.BlockAt(bx, by, bz);
                key = k;
            }
            room = 0;
            if (block.Length == 0) return (int)Far * Unit;
            int u = x - bx * Wide, v = y - by * Wide, w = z - bz * Wide, i = u / Every, j = v / Every, l = w / Every;
            u -= i * Every;
            v -= j * Every;
            w -= l * Every;
            int o = ((l * S + j) * S + i) * 2;
            var b = block;
            long Mix(int e)
            {
                long c00 = b[o + e] * (Every - u) + b[o + 2 + e] * u, c10 = b[o + 2 * S + e] * (Every - u) + b[o + 2 * S + 2 + e] * u;
                int p = o + 2 * S * S;
                long c01 = b[p + e] * (Every - u) + b[p + 2 + e] * u, c11 = b[p + 2 * S + e] * (Every - u) + b[p + 2 * S + 2 + e] * u;
                return ((c00 * (Every - v) + c10 * v) / Every * (Every - w) + (c01 * (Every - v) + c11 * v) / Every * w) / ((long)Every * Every / (Unit / Fine));
            }
            room = (int)Mix(1);
            return (int)Mix(0);
        }

        internal ref Cell CellAt(BrokenCliffs of, int x, int z, out int edge, out int other)
        {
            const int Wide = CellWide * Unit;
            int i = Down(x, Wide), j = Down(z, Wide);
            long k = Key(i, 0, j);
            if (k != cellKey)
            {
                for (int c = 0; c < 9; c++) nine[c] = of.CellOf(i + c % 3 - 1, j + c / 3 - 1);
                cellKey = k;
            }
            long least = long.MaxValue, second = long.MaxValue;
            int best = 0, next = 0;
            for (int c = 0; c < 9; c++)
            {
                long dx = x - nine[c].x, dz = z - nine[c].z, d = dx * dx + dz * dz;
                if (d < least)
                {
                    second = least;
                    next = best;
                    least = d;
                    best = c;
                }
                else if (d < second)
                {
                    second = d;
                    next = c;
                }
            }
            long ax = nine[best].x - nine[next].x, az = nine[best].z - nine[next].z;
            edge = (int)((second - least) / Math.Max(1L, 2L * (long)Math.Sqrt((double)(ax * ax + az * az))));
            other = nine[next].pick;
            return ref nine[best];
        }
    }

    Cell CellOf(int i, int j)
    {
        long key = Key(i, 0, j);
        lock (cells)
            if (cells.TryGetValue(key, out var known)) return known;
        float U(int k) => Seeded.Unit(seed, i, j, Salt + k);
        float x = (i + 0.5f + 0.6f * (U(1) - 0.5f)) * CellWide, z = (j + 0.5f + 0.6f * (U(2) - 0.5f)) * CellWide;
        double sx = 0.0, sz = 0.0;
        float scale = 0f, low = float.MaxValue, top = float.MinValue;
        int q = n - 1, around = Mathf.CeilToInt(40f / step), ci = Mathf.FloorToInt((x + half) / step), cj = Mathf.FloorToInt((z + half) / step);
        for (int b = Mathf.Max(0, cj - around); b <= Mathf.Min(q - 1, cj + around); b++)
            for (int a = Mathf.Max(0, ci - around); a <= Mathf.Min(q - 1, ci + around); a++)
                for (int t = 0; t < 2; t++)
                {
                    int k = b * q + a;
                    if (!steep[2 * k + t]) continue;
                    Range(a, b, ref low, ref top);
                    if (Mathf.Abs(a - ci) * step < 26f && Mathf.Abs(b - cj) * step < 26f) scale = Mathf.Max(scale, reach[k]);
                    Corners(k, t == 1, out var p, out var u, out var v);
                    double dx = (p.x + u.x + v.x) / 3.0 - x, dz = (p.z + u.z + v.z) / 3.0 - z, w = Math.Max(0.0, 1.0 - (dx * dx + dz * dz) / 676.0);
                    sx -= (t == 1 ? p.y - v.y : u.y - p.y) * w * w;
                    sz -= (t == 1 ? p.y - u.y : v.y - p.y) * w * w;
                }
        double l = Math.Sqrt(sx * sx + sz * sz);
        if (l < 1e-6) (sx, sz, l) = (1.0, 0.0, 1.0);
        float large = Mathf.Max(0.4f, scale) * (scale < 1f ? 1f : 1f + 0.9f * Mathf.Clamp01((top - Mathf.Max(low, Under) - 45f) / 90f)) * (0.85f + 0.4f * U(7));
        int pick = ((i * 5 + j * 7 + (int)(U(3) * 2f) * 6) % 12 + 12) % 12;
        var cell = new Cell
        {
            x = Mathf.FloorToInt(x * Unit), z = Mathf.FloorToInt(z * Unit), ox = (int)Math.Floor(sx / l * 1024.0 + 0.5), oz = (int)Math.Floor(sz / l * 1024.0 + 0.5),
            pick = pick, scale = Mathf.Max(410, Mathf.FloorToInt(scale * 1024f)), wide = Mathf.FloorToInt((0.85f + 0.3f * U(4)) * large * 1024f), large = Mathf.FloorToInt(large * 1024f), lift = Mathf.FloorToInt(U(5) * WallPiece.Tall) * Unit, mirror = U(6) < 0.5f ? -1 : 1,
        };
        lock (cells) cells[key] = cell;
        return cell;
    }

    public struct Place
    {
        public RockSide side;
        public WallPiece piece;
        public int leaf, s, y, deep, calm, ox, oz, turn, wide, scale, large;
        public long cell;
        public int cx, cz;
    }

    public RockSide At(Vector3 p, Seen seen, out Place place) => At(p, Ground(p.x, p.z), Heap(p.x, p.z), Spare(p.x, p.z), seen, out place);

    public RockSide At(Vector3 p, float ground, float heaped, in KeptHere spares, Seen seen, out Place place) => At(Mathf.FloorToInt(p.x * Unit + 0.5f), Mathf.FloorToInt(p.y * Unit + 0.5f), Mathf.FloorToInt(p.z * Unit + 0.5f), ground, heaped, spares, seen, out place);

    public float Ground(float x, float z) => InHole(x, z) ? Drawn(x, z) : Drawn(x, z) - Sunk;

    public RockSide At(int x, int y, int z, float ground, float heaped, in KeptHere spares, Seen seen, out Place place)
    {
        place = default;
        float up = y / (float)Unit;
        if (up < heaped) return place.side = heaped < ground + 0.03f && up > heaped - 0.6f && up > ground - 0.6f ? RockSide.Ground : RockSide.Heap;
        if (up >= ground) return place.side = RockSide.Air;
        float holds = spares.Holds(up);
        if (holds > 0.93f) return place.side = RockSide.Ground;
        int deep = seen.DeepAt(this, x, y, z, out _);
        deep += (int)((holds * (CutsTo + Gully + back + 1f) + Crest(x / (float)Unit, z / (float)Unit)) * Unit) - (int)(back * Unit);
        int calm = (int)(Calm(x, y, z) * Unit);
        deep += calm;
        if (deep >= (int)((CutsTo + Gully) * Unit)) return place.side = RockSide.Ground;
        ref var c = ref seen.CellAt(this, x, z, out int edge, out int other);
        long dx = x - c.x, dz = z - c.z;
        int s = (int)((dx * -c.oz + dz * c.ox) / c.wide) * c.mirror, tall = (int)((long)y * 1024 / c.large) + c.lift + 1024 * Unit, stack = tall / (WallPiece.Tall * Unit);
        int both = c.pick + other + stack * 5;
        int gully = both % 3 == 0 ? 0 : (both % 7 + 2) * (int)Gully * Unit / 8, across = (3 + both % 5) * Unit;
        if (edge < across) deep -= (int)((long)gully * (across - edge) / across * (across - edge) / across);
        deep = (int)((long)deep * 1024 / c.scale);
        if (deep >= (int)(CutsTo * Unit)) return place.side = RockSide.Ground;
        var piece = pieces[(c.pick + stack * 5) % pieces.Length];
        const int Side = WallPiece.Wide * Unit / 2;
        s = s > Side ? 2 * Side - s : s < -Side ? -2 * Side - s : s;
        place.piece = piece;
        place.s = s;
        place.y = tall - stack * WallPiece.Tall * Unit;
        place.deep = deep;
        place.calm = (int)((long)calm * 1024 / c.scale);
        place.ox = c.ox;
        place.oz = c.oz;
        place.turn = c.mirror;
        place.wide = c.wide;
        place.scale = c.scale;
        place.large = c.large;
        (place.cx, place.cz) = (c.x, c.z);
        place.cell = Key(c.x, stack, c.z);
        place.leaf = piece.LeafAt(s, place.y, deep);
        return place.side = Gone(place) ? RockSide.Air : RockSide.Wall;
    }

    float Calm(int x, int y, int z)
    {
        float along = (x + 0.7f * z) / (Unit * 70f), up = (y - 0.3f * x + 0.2f * z) / (Unit * 55f);
        return CalmMost * Mathf.Clamp01(1.7f * Noise(along + seed % 997, up, 5) + 0.7f * Noise(along * 2.7f, up * 2.7f, 6) - 0.1f);
    }

    static bool Gone(in Place p)
    {
        ref readonly var l = ref p.piece.Leaf(p.leaf);
        return l.gone || Off(p, l) + p.calm >= 0;
    }

    static int Off(in Place p, in WallLeaf l)
    {
        int f = p.piece.HollowAt(p.s, p.y) - p.deep;
        if (!l.worn) return f;
        long plane = ((long)l.nx * p.s + (long)l.ny * p.y + (long)l.nz * p.deep) / 127 - l.off * Unit / 100;
        long drawn = Math.Min(Math.Max(plane - f, -Unit * 3 / 2), Unit * 3 / 2) * 87 / 100;
        return (int)(f + (l.tone & 3) * (drawn + l.back * Unit / 60) / 3);
    }

    public float Top(float x, float z, Seen seen, float from = float.MaxValue)
    {
        float ground = Ground(x, z), heaped = Heap(x, z), y = Mathf.Min(from, Mathf.Max(ground, heaped)), least = y - 60f;
        if (!InHole(x, z)) return Mathf.Min(from, Drawn(x, z));
        var spares = Spare(x, z);
        bool Rock(float at) => At(new Vector3(x, at, z), ground, heaped, spares, seen, out _) != RockSide.Air;
        if (Rock(y - 0.02f)) return y;
        while (y > least && !Rock(y)) y -= 0.25f;
        float air = y + 0.25f;
        for (int k = 0; k < 6; k++)
        {
            float half = (y + air) * 0.5f;
            if (Rock(half)) y = half;
            else air = half;
        }
        return y;
    }

    [ThreadStatic] static (BrokenCliffs of, Seen seen) here;

    public float TopAt(float x, float z, float from = float.MaxValue)
    {
        if (here.of != this) here = (this, new Seen());
        return Top(x, z, here.seen, from);
    }

    public bool Changed(float x, float z) => InHole(x, z) && Mathf.Abs(TopAt(x, z) - Drawn(x, z)) > ChangedBy;

    public const float ChangedBy = 0.15f;

    public Vector3 InWorld(in Place p, Vector3 n, Vector3 inward)
    {
        float s = n.x * p.turn * 1024f / p.wide;
        return new Vector3(-p.oz / 1024f * s, n.y * 1024f / p.large, p.ox / 1024f * s) + inward * (n.z * 1024f / p.scale);
    }

    public Vector3 Inward(int x, int y, int z, Seen seen)
    {
        const int E = Unit;
        var g = new Vector3(seen.DeepAt(this, x + E, y, z, out _) - seen.DeepAt(this, x - E, y, z, out _), seen.DeepAt(this, x, y + E, z, out _) - seen.DeepAt(this, x, y - E, z, out _), seen.DeepAt(this, x, y, z + E, out _) - seen.DeepAt(this, x, y, z - E, out _));
        return g.sqrMagnitude > 0f ? g.normalized : Vector3.zero;
    }

    public Vector3 WornSlope(in Place p, Vector3 inward)
    {
        const int E = 24;
        var at = p;
        int F(int s, int y, int d)
        {
            var o = at;
            o.s += s;
            o.y += y;
            o.deep += d;
            return Off(o, at.piece.Leaf(at.leaf));
        }
        return InWorld(p, new Vector3(F(E, 0, 0) - F(-E, 0, 0), F(0, E, 0) - F(0, -E, 0), F(0, 0, E) - F(0, 0, -E)) / (2f * E), inward).normalized;
    }

    public Vector3 DrawnSlope(float x, float z, bool heaped)
    {
        const float e = 0.25f;
        float H(float a, float b) => heaped ? Mathf.Max(Heap(a, b), Drawn(a, b)) : Drawn(a, b);
        return new Vector3(H(x - e, z) - H(x + e, z), 2f * e, H(x, z - e) - H(x, z + e)).normalized;
    }
}
