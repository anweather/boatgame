using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands for a wall of boards, a roof of slates or a crown of leaves from some way off, for the walk page's maker: the strips and bits that lie in one plane are found (the plane most of them lie in, then the next), and each such plane is told as a few flat panels where the strips covered it, its windows left open; the strips a panel covers are left out. Leaves lie in no plane: one in a few is kept and grown to the room of those left out. Without this a board house 20 m off loses its walls, as each board alone is too small to be sent.
public static class Panels
{
    const float Wide = 0.95f, Alike = 0.88f, LeastPlane = 1.2f, Covered = 0.45f, Behind = 0.05f, Deepest = 0.12f;
    const float GlowDrops = 0.45f;
    const int Planes = 26, Tries = 90;

    struct Bit
    {
        public Vector3 at, n;
        public float area;
        public int t, piece;
    }

    public static Soup Of(Soup near, float drops, Func<int, bool> leafy, Func<int, bool> glows, bool far = false)
    {
        float cell = far ? 0.6f : 0.3f, off = far ? 0.2f : 0.11f;
        var piece = near.Pieces(out var sizes);
        var second = Second(near, piece, sizes.Length);
        var bits = new List<Bit>();
        for (int t = 0; t < near.Triangles; t++)
        {
            int own = piece[near.triangles[t * 3]];
            if ((near.kinds[t] & Soup.Indoors) != 0 || glows(near.looks[t]) || leafy(near.looks[t]) || second[own] > Wide) continue;
            Vector3 a = Corner(near, t, 0), b = Corner(near, t, 1), c = Corner(near, t, 2), n = Vector3.Cross(b - a, c - a);
            float area = n.magnitude * 0.5f;
            if (area > 1e-5f) bits.Add(new Bit { at = (a + b + c) / 3f, n = n.normalized, area = area, t = t, piece = own });
        }
        var made = new Soup();
        var whole = new float[sizes.Length];
        var hid = new float[sizes.Length];
        foreach (var b in bits) whole[b.piece] += b.area;
        var middle = bits.Count == 0 ? Vector3.zero : new Vector3((bits.Min(b => b.at.x) + bits.Max(b => b.at.x)) * 0.5f, 0f, (bits.Min(b => b.at.z) + bits.Max(b => b.at.z)) * 0.5f);
        var left = bits.Where(b => b.n.y > -0.3f && (b.n.y > 0.3f || Vector3.Dot(b.n, new Vector3(b.at.x, 0f, b.at.z) - middle) > -0.3f)).ToList();
        for (int k = 0; k < Planes && left.Count > 5; k++)
        {
            if (!Best(left, k, off, out var n, out float d)) break;
            var on = left.Where(b => On(b, n, d, off)).ToList();
            left = left.Where(b => !On(b, n, d, off)).ToList();
            Laid(near, on, n, Under(on, n), cell, far, made);
        }
        var panels = Lookup(made, off * 2f + 0.06f);
        foreach (var b in bits)
            if (panels(b.at)) hid[b.piece] += b.area;
        var kept = near.Where(t =>
        {
            int own = piece[near.triangles[t * 3]];
            if ((near.kinds[t] & Soup.Indoors) != 0 || leafy(near.looks[t])) return false;
            if (whole[own] > 0f && hid[own] > whole[own] * 0.8f) return false;
            return sizes[own] >= (glows(near.looks[t]) ? drops * GlowDrops : drops);
        });
        kept.Add(made);
        Leaves(near, piece, sizes, leafy, kept, far ? 14 : 5, far ? 3.5f : 2.25f);
        return kept;
    }

    static float Under(List<Bit> on, Vector3 n)
    {
        float whole = on.Sum(b => b.area), sum = 0f;
        foreach (var b in on.OrderBy(b => Vector3.Dot(b.at, n)))
            if ((sum += b.area) >= whole * Deepest) return Vector3.Dot(b.at, n);
        return Vector3.Dot(on[^1].at, n);
    }

    static Vector3 Corner(Soup s, int t, int k) => s.corners[s.triangles[t * 3 + k]];

    static float[] Second(Soup s, int[] piece, int many)
    {
        var longest = new (Vector3 a, float l)[many];
        for (int t = 0; t < s.Triangles; t++)
            for (int k = 0; k < 3; k++)
            {
                var along = Corner(s, t, (k + 1) % 3) - Corner(s, t, k);
                int own = piece[s.triangles[t * 3]];
                if (along.sqrMagnitude > longest[own].l) longest[own] = (along, along.sqrMagnitude);
            }
        var lo = Enumerable.Repeat(float.PositiveInfinity, many).ToArray();
        var hi = Enumerable.Repeat(float.NegativeInfinity, many).ToArray();
        var first = new Vector3[many];
        var seen = new bool[many];
        var wide = new float[many];
        for (int c = 0; c < s.corners.Count; c++)
        {
            int own = piece[c];
            if (!seen[own]) (seen[own], first[own]) = (true, s.corners[c]);
            var along = longest[own].a.normalized;
            var off = s.corners[c] - first[own];
            wide[own] = Mathf.Max(wide[own], (off - along * Vector3.Dot(off, along)).magnitude);
        }
        return wide;
    }

    static bool On(Bit b, Vector3 n, float d, float off) => Vector3.Dot(b.n, n) > Alike && Mathf.Abs(Vector3.Dot(b.at, n) - d) < off;

    static uint Next(ref uint u)
    {
        u ^= u << 13;
        u ^= u >> 17;
        return u ^= u << 5;
    }

    static bool Best(List<Bit> left, int salt, float reach, out Vector3 n, out float d)
    {
        (n, d) = (Vector3.up, 0f);
        float most = LeastPlane;
        uint u = 2463534242u + (uint)salt * 7919u;
        void Tried(Vector3 way, Vector3 at, ref Vector3 n, ref float d)
        {
            float off = Vector3.Dot(at, way), sum = 0f;
            foreach (var b in left) if (On(b, way, off, reach)) sum += b.area;
            if (sum > most * 1.02f) (most, n, d) = (sum, way, off);
        }
        for (int k = 0; k < Tries; k++)
        {
            var a = left[(int)(Next(ref u) % (uint)left.Count)];
            if (Mathf.Abs(a.n.y) < 0.35f)
            {
                var level = new Vector3(a.n.x, 0f, a.n.z).normalized;
                Tried(level, a.at, ref n, ref d);
                continue;
            }
            var b = left[(int)(Next(ref u) % (uint)left.Count)];
            var c = left[(int)(Next(ref u) % (uint)left.Count)];
            Tried(a.n, a.at, ref n, ref d);
            if (Vector3.Dot(a.n, b.n) < Alike || Vector3.Dot(a.n, c.n) < Alike) continue;
            var over = Vector3.Cross(b.at - a.at, c.at - a.at);
            if (over.magnitude < 0.4f) continue;
            over = over.normalized;
            if (Vector3.Dot(over, a.n) < 0f) over = -over;
            if (Vector3.Dot(over, a.n) > Alike) Tried(over, a.at, ref n, ref d);
        }
        return most > LeastPlane;
    }

    static void Laid(Soup s, List<Bit> on, Vector3 n, float d, float cell, bool plain, Soup made)
    {
        var u = Mathf.Abs(n.y) > 0.95f ? Vector3.right : Vector3.Cross(Vector3.up, n).normalized;
        var v = Vector3.Cross(n, u);
        var cells = new Dictionary<(int, int), Dictionary<int, HashSet<int>>>();
        const int fine = 3;
        float each = cell / fine;
        foreach (var b in on)
        {
            Vector3 p = Corner(s, b.t, 0), q = Corner(s, b.t, 1), r = Corner(s, b.t, 2);
            int many = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max((q - p).magnitude, Mathf.Max((r - p).magnitude, (r - q).magnitude)) / (each * 0.8f)), 1, 160);
            for (int i = 0; i <= many; i++)
                for (int j = 0; j <= many - i; j++)
                {
                    var at = p + (q - p) * ((float)i / many) + (r - p) * ((float)j / many);
                    int x = Mathf.FloorToInt(Vector3.Dot(at, u) / each), y = Mathf.FloorToInt(Vector3.Dot(at, v) / each);
                    var key = (Mathf.FloorToInt((float)x / fine), Mathf.FloorToInt((float)y / fine));
                    if (!cells.TryGetValue(key, out var looks)) cells[key] = looks = new Dictionary<int, HashSet<int>>();
                    int look = s.looks[b.t];
                    if (!looks.TryGetValue(look, out var spots)) looks[look] = spots = new HashSet<int>();
                    spots.Add((x - key.Item1 * fine) * fine + y - key.Item2 * fine);
                }
        }
        var filled = new Dictionary<(int, int), int>();
        foreach (var (key, looks) in cells)
            if (looks.Values.SelectMany(h => h).Distinct().Count() >= fine * fine * Covered) filled[key] = looks.OrderByDescending(l => l.Value.Count).ThenBy(l => l.Key).First().Key;
        if (plain && filled.Count > 0)
        {
            int most = filled.Values.GroupBy(l => l).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).First().Key;
            foreach (var key in filled.Keys.ToArray()) filled[key] = most;
        }
        foreach (var key in filled.Keys.OrderBy(k => k.Item2).ThenBy(k => k.Item1).ToArray())
        {
            if (!filled.TryGetValue(key, out int look)) continue;
            int wide = 1, high = 1;
            while (filled.TryGetValue((key.Item1 + wide, key.Item2), out int o) && o == look) wide++;
            while (Enumerable.Range(0, wide).All(i => filled.TryGetValue((key.Item1 + i, key.Item2 + high), out int o) && o == look)) high++;
            for (int i = 0; i < wide; i++) for (int j = 0; j < high; j++) filled.Remove((key.Item1 + i, key.Item2 + j));
            if (wide * high < 2) continue;
            Vector3 At(int i, int j) => u * ((key.Item1 + i) * cell) + v * ((key.Item2 + j) * cell) + n * (d - Behind);
            Vector3 a = At(0, 0), b = At(wide, 0), c = At(wide, high), e = At(0, high);
            if (Vector3.Dot(Vector3.Cross(b - a, c - a), n) < 0f) (b, e) = (e, b);
            made.Add(a, b, c, look, 0);
            made.Add(a, c, e, look, 0);
        }
    }

    static Func<Vector3, bool> Lookup(Soup made, float thick)
    {
        var over = new List<(Vector3 a, Vector3 u, Vector3 v, float wide, float high, Vector3 n)>();
        for (int t = 0; t < made.Triangles; t += 2)
        {
            Vector3 a = Corner(made, t, 0), b = Corner(made, t, 1), c = Corner(made, t, 2);
            over.Add((a, (b - a).normalized, (c - b).normalized, (b - a).magnitude, (c - b).magnitude, Vector3.Cross(b - a, c - a).normalized));
        }
        return p => over.Any(o =>
        {
            var off = p - o.a;
            float x = Vector3.Dot(off, o.u), y = Vector3.Dot(off, o.v), z = Vector3.Dot(off, o.n);
            return x > -0.05f && x < o.wide + 0.05f && y > -0.05f && y < o.high + 0.05f && z > -thick && z < thick;
        });
    }

    static void Leaves(Soup s, int[] piece, float[] sizes, Func<int, bool> leafy, Soup kept, int oneIn, float grown)
    {
        var sums = new (Vector3 at, int many)[sizes.Length];
        var turn = new Dictionary<int, int>();
        for (int c = 0; c < s.corners.Count; c++) sums[piece[c]] = (sums[piece[c]].at + s.corners[c], sums[piece[c]].many + 1);
        for (int t = 0; t < s.Triangles; t++)
        {
            if ((s.kinds[t] & Soup.Indoors) != 0 || !leafy(s.looks[t])) continue;
            int own = piece[s.triangles[t * 3]];
            bool small = sizes[own] < 1f;
            if (!turn.TryGetValue(own, out int k)) turn[own] = k = turn.Count;
            if (small && k % oneIn != 0) continue;
            var at = sums[own].at / Mathf.Max(1, sums[own].many);
            Vector3 Grown(int i) => small ? at + (Corner(s, t, i) - at) * grown : Corner(s, t, i);
            kept.Add(Grown(0), Grown(1), Grown(2), s.looks[t], s.kinds[t]);
        }
    }
}
