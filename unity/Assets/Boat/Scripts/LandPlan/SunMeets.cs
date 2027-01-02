// Which triangles of what throws a shade the light meets first (602): a shadow's picture keeps at each of its dots only what the light meets first, so a face that never comes first, for a roof lies over it or it is a thing's far side, can be left out and no dot of the shadow changes. Looked for from every way the light comes in a stretch of its path, in a depth of Dot metres laid over all of it a strip at a time; a face too thin for the dots to tell is asked at its corners and all along its middle and kept in doubt, and one whose corners have no way they face (a leaf, ShadeCells) is met from both sides. A square of the place may be thrown whole while its neighbours are thrown light (ShadeCells), so what hides a face must be of its own square, or among what is thrown however far off (always). Plain, made on a worker.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class SunMeets
{
    public const float Dot = 0.02f, Behind = 0.003f;
    const int StripDots = 512;
    const float Lean = 6f;

    public readonly struct Part
    {
        public readonly Vector3[] at, ways;
        public readonly int[] tris;
        public readonly int square;

        public Part(Vector3[] at, Vector3[] ways, int[] tris, int square = 0) => (this.at, this.ways, this.tris, this.square) = (at, ways, tris, square);

        public bool Open(int tri) => ways[tris[tri]] == Vector3.zero;
    }

    sealed class Laid
    {
        public readonly IReadOnlyList<Part> parts;
        public readonly Vector3[][] on;
        public readonly List<List<(int part, int tri)>> crossing = new();
        public int strips;

        public Laid(IReadOnlyList<Part> parts)
        {
            this.parts = parts;
            on = new Vector3[parts.Count][];
            for (int p = 0; p < on.Length; p++) on[p] = new Vector3[parts[p].at.Length];
        }

        public void Begin(int strips)
        {
            this.strips = strips;
            foreach (var one in crossing) one.Clear();
            while (crossing.Count < strips) crossing.Add(new());
        }

        public (Vector3, Vector3, Vector3) At(int p, int t)
        {
            var tris = parts[p].tris;
            return (on[p][tris[t]], on[p][tris[t + 1]], on[p][tris[t + 2]]);
        }
    }

    sealed class Way
    {
        readonly Vector3 right, up, light;
        Vector3 shift;
        public int wide, high;

        public Way(Vector3 toLight, IReadOnlyList<Part> parts)
        {
            light = toLight.normalized;
            right = Vector3.Cross(Mathf.Abs(light.y) > 0.99f ? Vector3.forward : Vector3.up, light).normalized;
            up = Vector3.Cross(light, right);
            float left = float.MaxValue, foot = float.MaxValue, most = float.MinValue, top = float.MinValue;
            foreach (var part in parts)
                foreach (var p in part.at)
                {
                    var q = On(p);
                    (left, foot, most, top) = (Mathf.Min(left, q.x), Mathf.Min(foot, q.y), Mathf.Max(most, q.x), Mathf.Max(top, q.y));
                }
            if (left > most) return;
            wide = Mathf.CeilToInt(most - left) + 2;
            high = Mathf.CeilToInt(top - foot) + 2;
            shift = new Vector3(1f - left, 1f - foot, 0f);
        }

        Vector3 On(Vector3 p) => new Vector3(Vector3.Dot(p, right) / Dot, Vector3.Dot(p, up) / Dot, Vector3.Dot(p, light)) + shift;

        public void Lay(Laid laid)
        {
            var (parts, on) = (laid.parts, laid.on);
            for (int p = 0; p < on.Length; p++)
            {
                var at = parts[p].at;
                for (int v = 0; v < at.Length; v++) on[p][v] = On(at[v]);
            }
            laid.Begin((high + StripDots - 1) / StripDots);
            for (int p = 0; p < on.Length; p++)
                for (int t = 0; t < parts[p].tris.Length; t += 3) Cross(laid, p, t);
        }

        static void Cross(Laid laid, int p, int t)
        {
            var (a, b, c) = laid.At(p, t);
            if (Area(a, b, c) <= 0f && !laid.parts[p].Open(t)) return;
            int last = laid.strips - 1, from = Mathf.Clamp((int)Mathf.Min(a.y, Mathf.Min(b.y, c.y)) / StripDots, 0, last), to = Mathf.Clamp((int)Mathf.Max(a.y, Mathf.Max(b.y, c.y)) / StripDots, 0, last);
            for (int s = from; s <= to; s++) laid.crossing[s].Add((p, t));
        }
    }

    sealed class Depth
    {
        public float[] always, near;
        public int[] whose;

        public Depth(int dots) => (always, near, whose) = (new float[dots], new float[dots], new int[dots]);

        public bool Meets(int at, float z, int square) => z >= always[at] && (z >= near[at] || whose[at] != square);
    }

    public static bool[][] First(IReadOnlyList<Part> parts, IReadOnlyList<Vector3> toLight, IReadOnlyList<Part> always = null)
    {
        var met = new bool[parts.Count][];
        for (int p = 0; p < met.Length; p++) met[p] = new bool[parts[p].tris.Length / 3];
        Laid own = new(parts), hides = always == null ? own : new(always);
        int widest = Widest(parts);
        foreach (var light in toLight)
        {
            var way = new Way(light, parts);
            if (way.high == 0) return met;
            way.Lay(own);
            if (hides != own) way.Lay(hides);
            LowWork.For(0, own.strips, s => Strip(own, hides, s, way.wide, Math.Max(way.wide, widest), met));
        }
        return met;
    }

    static int Widest(IReadOnlyList<Part> parts)
    {
        Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
        foreach (var part in parts)
            foreach (var p in part.at) (lo, hi) = (Vector3.Min(lo, p), Vector3.Max(hi, p));
        return hi.x < lo.x ? 0 : Mathf.CeilToInt(new Vector2(hi.x - lo.x, hi.z - lo.z).magnitude / Dot) + 3;
    }

    static readonly Stack<Depth> kept = new();

    public static int Kept
    {
        get
        {
            lock (kept) return kept.Count;
        }
    }

    static Depth Taken(int dots)
    {
        Depth one;
        lock (kept) one = kept.Count > 0 ? kept.Pop() : null;
        return one != null && one.near.Length >= dots ? one : new Depth(dots);
    }

    static void Back(Depth one)
    {
        lock (kept) kept.Push(one);
    }

    public static void LetGo()
    {
        lock (kept) kept.Clear();
    }

    static void Strip(Laid own, Laid hides, int strip, int wide, int widest, bool[][] met)
    {
        if (own.crossing[strip].Count == 0) return;
        var depth = Taken(widest * StripDots);
        Array.Fill(depth.always, float.MinValue, 0, wide * StripDots);
        Array.Fill(depth.near, float.MinValue, 0, wide * StripDots);
        int foot = strip * StripDots;
        foreach (var (p, t) in hides.crossing[strip]) Dots(hides.At(p, t), foot, wide, depth.always, null, 0);
        if (own != hides)
            foreach (var (p, t) in own.crossing[strip]) Dots(own.At(p, t), foot, wide, depth.near, depth.whose, own.parts[p].square);
        foreach (var (p, t) in own.crossing[strip])
            if (!met[p][t / 3] && Meets(own.At(p, t), foot, wide, depth, own.parts[p].square)) met[p][t / 3] = true;
        Back(depth);
    }

    static bool Small((Vector3 a, Vector3 b, Vector3 c) of, int foot, int wide, Depth depth, int square)
    {
        var (a, b, c) = of;
        float area = Mathf.Abs(Area(a, b, c));
        float lean = area < 1e-6f ? Lean : Mathf.Min(Lean, (Mathf.Abs((b.z - a.z) * (c.y - a.y) - (c.z - a.z) * (b.y - a.y)) + Mathf.Abs((c.z - a.z) * (b.x - a.x) - (b.z - a.z) * (c.x - a.x))) / area);
        if (Open((a + b + c) / 3f) || Open(a) || Open(b) || Open(c)) return true;
        var (from, to, off) = Longest(a, b, c);
        float length = new Vector2(to.x - from.x, to.y - from.y).magnitude;
        if (length < 1f || area > length * Thin) return false;
        float beside = Mathf.Clamp01(((off.x - from.x) * (to.x - from.x) + (off.y - from.y) * (to.y - from.y)) / (length * length));
        int asked = Mathf.Min(MostAsked, Mathf.CeilToInt(length));
        for (int k = 0; k < asked; k++)
        {
            float along = (k + 0.5f) / asked;
            var over = along < beside ? Vector3.Lerp(from, off, along / beside) : Vector3.Lerp(off, to, (along - beside) / Mathf.Max(1f - beside, 1e-6f));
            if (Open((Vector3.Lerp(from, to, along) + over) * 0.5f)) return true;
        }
        return false;

        bool Open(Vector3 q)
        {
            int x = (int)q.x, y = (int)q.y - foot;
            return x >= 0 && x < wide && y >= 0 && y < StripDots && depth.Meets(y * wide + x, q.z + lean * Dot * 0.5f + Behind, square);
        }
    }

    const float Thin = 2f;
    const int MostAsked = 256;

    static (Vector3 from, Vector3 to, Vector3 off) Longest(Vector3 a, Vector3 b, Vector3 c)
    {
        float ab = (new Vector2(a.x, a.y) - new Vector2(b.x, b.y)).sqrMagnitude, bc = (new Vector2(b.x, b.y) - new Vector2(c.x, c.y)).sqrMagnitude, ca = (new Vector2(c.x, c.y) - new Vector2(a.x, a.y)).sqrMagnitude;
        return ab >= bc && ab >= ca ? (a, b, c) : bc >= ca ? (b, c, a) : (c, a, b);
    }

    ref struct Rows
    {
        readonly Vector3 a, b, c;
        readonly float per;
        readonly int foot, wide, last;
        int y;
        public readonly float zx;
        public int from, to;
        readonly bool few;
        public float z;

        public Rows((Vector3 a, Vector3 b, Vector3 c) of, int foot, int wide)
        {
            (a, b, c) = of;
            (this.foot, this.wide) = (foot, wide);
            float area = Area(a, b, c);
            per = Math.Abs(area) < 1e-6f ? 0f : 1f / area;
            y = Math.Max(foot, (int)MathF.Ceiling(MathF.Min(a.y, MathF.Min(b.y, c.y)) - 0.5f)) - 1;
            last = per == 0f ? int.MinValue : Math.Min(foot + StripDots - 1, (int)MathF.Floor(MathF.Max(a.y, MathF.Max(b.y, c.y)) - 0.5f));
            zx = ((b.y - c.y) * (a.z - c.z) + (c.y - a.y) * (b.z - c.z)) * per;
            var (one, two, _) = Longest(a, b, c);
            few = Math.Abs(area) <= Thin * new Vector2(two.x - one.x, two.y - one.y).magnitude;
            from = to = 0;
            z = 0f;
        }

        public bool Few => few;

        public bool Next()
        {
            while (++y <= last)
            {
                float py = y + 0.5f, left = float.MaxValue, right = float.MinValue;
                Crossed(a, b, py, ref left, ref right);
                Crossed(b, c, py, ref left, ref right);
                Crossed(c, a, py, ref left, ref right);
                int x0 = Math.Max(0, (int)MathF.Ceiling(left - 0.5f)), x1 = Math.Min(wide - 1, (int)MathF.Floor(right - 0.5f));
                if (x1 < x0) continue;
                float px = x0 + 0.5f, u = ((c.x - b.x) * (py - b.y) - (c.y - b.y) * (px - b.x)) * per, v = ((a.x - c.x) * (py - c.y) - (a.y - c.y) * (px - c.x)) * per;
                z = u * a.z + v * b.z + (1f - u - v) * c.z;
                from = (y - foot) * wide + x0;
                to = (y - foot) * wide + x1;
                return true;
            }
            return false;
        }
    }

    static void Dots((Vector3, Vector3, Vector3) of, int foot, int wide, float[] nearest, int[] whose, int square)
    {
        var rows = new Rows(of, foot, wide);
        while (rows.Next())
        {
            float z = rows.z;
            for (int at = rows.from; at <= rows.to; at++, z += rows.zx)
            {
                if (z <= nearest[at]) continue;
                nearest[at] = z;
                if (whose != null) whose[at] = square;
            }
        }
    }

    static bool Meets((Vector3, Vector3, Vector3) of, int foot, int wide, Depth depth, int square)
    {
        var rows = new Rows(of, foot, wide);
        while (rows.Next())
        {
            float z = rows.z + Behind;
            for (int at = rows.from; at <= rows.to; at++, z += rows.zx)
                if (depth.Meets(at, z, square)) return true;
        }
        return rows.Few && Small(of, foot, wide, depth, square);
    }

    static float Area(in Vector3 a, in Vector3 b, in Vector3 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);

    static void Crossed(in Vector3 a, in Vector3 b, float y, ref float from, ref float to)
    {
        if (a.y < y == b.y < y) return;
        float x = a.x + (b.x - a.x) * (y - a.y) / (b.y - a.y);
        if (x < from) from = x;
        if (x > to) to = x;
    }
}
