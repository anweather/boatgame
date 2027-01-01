// Which triangles of what throws a shade a light that stands still meets first (614), SunMeets' rule from a point: seen from the light the place is six sides of a cube, as its shadow is drawn, and each side keeps only what is nearest it at one dot at least, of Dots a side, twice as fine as the shadow itself. A thing's far side is left out when it is shut, and the back of a sheet, for the light meets the front; a face too thin for the dots to tell is asked all along its middle and kept in doubt, and so is one that comes nearer than the shadow begins (Near). What is kept is laid in pieces, a side and a block of Cell metres each, so that a side is handed little that is not its own. A triangle that crosses from one side to the next is in both. Plain, made on a worker.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class FireMeets
{
    public const int Sides = 6, Dots = 1024;
    public const float Wide = 1.05f, Near = 0.2f, Behind = 0.004f, BesideTheLight = 1f, Cell = 9f;
    const float Thin = 2f, ThinBehind = 0.01f;
    const int MostAsked = 512;

    public static readonly Vector3[] Ahead = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };

    public static (Vector3 right, Vector3 up) Across(int side)
    {
        var ahead = Ahead[side];
        var right = Mathf.Abs(ahead.y) > 0.5f ? Vector3.right : Vector3.up;
        return (right, Vector3.Cross(ahead, right));
    }

    public sealed class Piece
    {
        public int side;
        public Vector3 lo, hi;
        public Vector3[] at, ways;
        public int[] tris;
    }

    readonly struct Face
    {
        public readonly int part, tri;
        public readonly Vector3 a, b, c;
        public readonly bool surely;

        public Face(int part, int tri, Vector3 a, Vector3 b, Vector3 c, bool surely) => (this.part, this.tri, this.a, this.b, this.c, this.surely) = (part, tri, a, b, c, surely);
    }

    public static List<Piece> First(IReadOnlyList<SunMeets.Part> parts, Vector3 light, float reach)
    {
        var laid = new List<Piece>[Sides];
        LowWork.For(0, Sides, side => laid[side] = Pieces(parts, Met(parts, light, reach, side), light, side));
        var all = new List<Piece>();
        foreach (var some in laid) all.AddRange(some);
        return all;
    }

    public static List<(int part, int tri)> Met(IReadOnlyList<SunMeets.Part> parts, Vector3 light, float reach, int side)
    {
        var faces = Faced(parts, light, reach, side);
        var nearest = new float[Dots * Dots];
        foreach (var f in faces)
            if (!f.surely) Lay(f, nearest);
        var met = new List<(int, int)>();
        foreach (var f in faces)
            if (f.surely || Meets(f, nearest)) met.Add((f.part, f.tri));
        return met;
    }

    static List<Face> Faced(IReadOnlyList<SunMeets.Part> parts, Vector3 light, float reach, int side)
    {
        var faces = new List<Face>();
        int most = 0;
        foreach (var part in parts) most = Math.Max(most, part.at.Length);
        var off = new Vector3[most];
        var ahead = Ahead[side];
        var (right, up) = Across(side);
        for (int p = 0; p < parts.Count; p++)
        {
            var part = parts[p];
            for (int v = 0; v < part.at.Length; v++)
            {
                var q = part.at[v] - light;
                off[v] = new Vector3(Vector3.Dot(q, right), Vector3.Dot(q, up), Vector3.Dot(q, ahead));
            }
            for (int t = 0; t < part.tris.Length; t += 3)
            {
                Vector3 a = off[part.tris[t]], b = off[part.tris[t + 1]], c = off[part.tris[t + 2]];
                if (Outside(a, b, c) || PastReach(a, b, c, reach)) continue;
                bool beside = Mathf.Min(a.sqrMagnitude, Mathf.Min(b.sqrMagnitude, c.sqrMagnitude)) < BesideTheLight * BesideTheLight;
                if (!beside && !part.Open(t) && Vector3.Dot(Vector3.Cross(part.at[part.tris[t + 1]] - part.at[part.tris[t]], part.at[part.tris[t + 2]] - part.at[part.tris[t]]), light - part.at[part.tris[t]]) <= 0f) continue;
                bool surely = Mathf.Min(a.z, Mathf.Min(b.z, c.z)) < Near;
                faces.Add(surely ? new Face(p, t, a, b, c, true) : new Face(p, t, On(a), On(b), On(c), false));
            }
        }
        return faces;
    }

    static Vector3 On(Vector3 q)
    {
        float over = 1f / q.z, dots = Dots * 0.5f / Wide;
        return new Vector3(q.x * over * dots + Dots * 0.5f, q.y * over * dots + Dots * 0.5f, over);
    }

    static bool Outside(Vector3 a, Vector3 b, Vector3 c)
    {
        if (a.z < Near && b.z < Near && c.z < Near) return true;
        return Past(a.x, b.x, c.x) || Past(-a.x, -b.x, -c.x) || Past(a.y, b.y, c.y) || Past(-a.y, -b.y, -c.y);

        bool Past(float i, float j, float k) => i > a.z * Wide && j > b.z * Wide && k > c.z * Wide;
    }

    static bool PastReach(Vector3 a, Vector3 b, Vector3 c, float reach)
    {
        var middle = (a + b + c) / 3f;
        float round = Mathf.Sqrt(Mathf.Max((a - middle).sqrMagnitude, Mathf.Max((b - middle).sqrMagnitude, (c - middle).sqrMagnitude)));
        return middle.magnitude - round > reach;
    }

    static float Area(in Vector3 a, in Vector3 b, in Vector3 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);

    ref struct Rows
    {
        readonly Vector3 a, b, c;
        readonly float per;
        readonly int last;
        int y;
        public readonly float zx;
        public int from, to;
        public float z;

        public Rows(in Face f)
        {
            (a, b, c) = (f.a, f.b, f.c);
            float area = Area(a, b, c);
            per = Math.Abs(area) < 1e-9f ? 0f : 1f / area;
            y = Math.Max(0, (int)MathF.Ceiling(MathF.Min(a.y, MathF.Min(b.y, c.y)) - 0.5f)) - 1;
            last = per == 0f ? int.MinValue : Math.Min(Dots - 1, (int)MathF.Floor(MathF.Max(a.y, MathF.Max(b.y, c.y)) - 0.5f));
            zx = ((b.y - c.y) * (a.z - c.z) + (c.y - a.y) * (b.z - c.z)) * per;
            from = to = 0;
            z = 0f;
        }

        public bool Next()
        {
            while (++y <= last)
            {
                float py = y + 0.5f, left = float.MaxValue, right = float.MinValue;
                Crossed(a, b, py, ref left, ref right);
                Crossed(b, c, py, ref left, ref right);
                Crossed(c, a, py, ref left, ref right);
                if (left > right) continue;
                int x0 = (int)MathF.Ceiling(MathF.Max(left, 0f) - 0.5f), x1 = (int)MathF.Floor(MathF.Min(right, Dots) - 0.5f);
                if (x1 < x0) continue;
                float px = x0 + 0.5f, u = ((c.x - b.x) * (py - b.y) - (c.y - b.y) * (px - b.x)) * per, v = ((a.x - c.x) * (py - c.y) - (a.y - c.y) * (px - c.x)) * per;
                z = u * a.z + v * b.z + (1f - u - v) * c.z;
                from = y * Dots + x0;
                to = y * Dots + x1;
                return true;
            }
            return false;
        }

        static void Crossed(in Vector3 a, in Vector3 b, float y, ref float from, ref float to)
        {
            if (a.y < y == b.y < y) return;
            float x = a.x + (b.x - a.x) * (y - a.y) / (b.y - a.y);
            if (x < from) from = x;
            if (x > to) to = x;
        }
    }

    static void Lay(in Face f, float[] nearest)
    {
        var rows = new Rows(f);
        while (rows.Next())
        {
            float z = rows.z;
            for (int at = rows.from; at <= rows.to; at++, z += rows.zx)
                if (z > nearest[at]) nearest[at] = z;
        }
    }

    static bool Meets(in Face f, float[] nearest)
    {
        var rows = new Rows(f);
        while (rows.Next())
        {
            float z = rows.z;
            for (int at = rows.from; at <= rows.to; at++, z += rows.zx)
                if (z + Behind * z * z >= nearest[at]) return true;
        }
        return Slim(f, nearest);
    }

    static bool Slim(in Face f, float[] nearest)
    {
        var (from, to, off) = Longest(f.a, f.b, f.c);
        float length = new Vector2(to.x - from.x, to.y - from.y).magnitude, area = Mathf.Abs(Area(f.a, f.b, f.c));
        if (length >= 1f && area > length * Thin) return false;
        if (Open(f.a) || Open(f.b) || Open(f.c) || Open((f.a + f.b + f.c) / 3f)) return true;
        float beside = length < 1f ? 0.5f : Mathf.Clamp01(((off.x - from.x) * (to.x - from.x) + (off.y - from.y) * (to.y - from.y)) / (length * length));
        int asked = Mathf.Clamp(Mathf.CeilToInt(length), 1, MostAsked);
        for (int k = 0; k < asked; k++)
        {
            float along = (k + 0.5f) / asked;
            var over = along < beside ? Vector3.Lerp(from, off, along / beside) : Vector3.Lerp(off, to, (along - beside) / Mathf.Max(1f - beside, 1e-6f));
            if (Open((Vector3.Lerp(from, to, along) + over) * 0.5f)) return true;
        }
        return false;

        bool Open(Vector3 q)
        {
            int x = Mathf.FloorToInt(q.x), y = Mathf.FloorToInt(q.y);
            return x >= 0 && x < Dots && y >= 0 && y < Dots && q.z + (ThinBehind + 2f * Wide / (Dots * 0.5f * q.z)) * q.z * q.z >= nearest[y * Dots + x];
        }
    }

    static (Vector3 from, Vector3 to, Vector3 off) Longest(Vector3 a, Vector3 b, Vector3 c)
    {
        float ab = Far(a, b), bc = Far(b, c), ca = Far(c, a);
        return ab >= bc && ab >= ca ? (a, b, c) : bc >= ca ? (b, c, a) : (c, a, b);

        static float Far(Vector3 i, Vector3 j) => (i.x - j.x) * (i.x - j.x) + (i.y - j.y) * (i.y - j.y);
    }

    static List<Piece> Pieces(IReadOnlyList<SunMeets.Part> parts, List<(int part, int tri)> met, Vector3 light, int side)
    {
        var cells = new Dictionary<(int, int, int), Laying>();
        var order = new List<Laying>();
        foreach (var (p, t) in met)
        {
            var part = parts[p];
            var off = (part.at[part.tris[t]] + part.at[part.tris[t + 1]] + part.at[part.tris[t + 2]]) / (3f * Cell) - light / Cell;
            var key = (Mathf.FloorToInt(off.x + 0.5f), Mathf.FloorToInt(off.y + 0.5f), Mathf.FloorToInt(off.z + 0.5f));
            if (!cells.TryGetValue(key, out var into)) order.Add(cells[key] = into = new Laying());
            for (int c = 0; c < 3; c++) into.Corner(p, part, part.tris[t + c]);
        }
        return order.ConvertAll(laid => laid.Done(side));
    }

    sealed class Laying
    {
        readonly Dictionary<(int, int), int> known = new();
        readonly List<Vector3> at = new(), ways = new();
        readonly List<int> tris = new();
        Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;

        public void Corner(int p, SunMeets.Part part, int v)
        {
            if (!known.TryGetValue((p, v), out int k))
            {
                known[(p, v)] = k = at.Count;
                at.Add(part.at[v]);
                ways.Add(part.ways[v]);
                lo = Vector3.Min(lo, part.at[v]);
                hi = Vector3.Max(hi, part.at[v]);
            }
            tris.Add(k);
        }

        public Piece Done(int side) => new() { side = side, lo = lo, hi = hi, at = at.ToArray(), ways = ways.ToArray(), tris = tris.ToArray() };
    }
}
