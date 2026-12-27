// Whether an island's ground is whole where its broken cliffs take squares of it out (451): a straight look down at sixteen places of every square left out, and at what the rock's skin of one fineness puts there. Bare is a place with no skin at all, where one falls through the island; Slit is a place of old, whole ground on the line between a square left out and the grid's own where the skin stands lower than the ground does, so that a dark line shows between them.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public sealed class GroundWhole
{
    public const int Across = 4;
    public const float SlitFrom = 0.03f, SameTop = 0.1f, Beside = 0.01f, Round = 1f;

    public int places, bare, line, slits;
    public float slitSum, slitMost, square, widest;
    public Vector3 at, slitAt;

    readonly BrokenCliffs of;
    readonly float[] top;
    readonly int wide;

    public float BareArea => bare * square * square / (Across * Across);

    public static GroundWhole Of(BrokenCliffs of, int level) => new(of, level);

    GroundWhole(BrokenCliffs of, int level)
    {
        this.of = of;
        square = of.step;
        wide = (of.n - 1) * Across;
        top = new float[wide * wide];
        Array.Fill(top, float.MinValue);
        var keys = BrokenSkin.Chunks(of, CliffKey.CellOf(level));
        var skins = new (Vector3[] at, int[] tris)[keys.Count];
        Parallel.For(0, keys.Count, k =>
        {
            var (points, tris, _) = CliffPiece.Skin(of, new CliffKey(level, keys[k].x, keys[k].y, keys[k].z), out _);
            skins[k] = (points, tris);
        });
        var lines = Lines();
        foreach (var (points, tris) in skins)
            for (int t = 0; t < tris.Length; t += 3) Laid(points[tris[t]], points[tris[t + 1]], points[tris[t + 2]], lines);
        LookDown();
        AlongTheLines(lines);
    }

    float Place(int k) => (k + 0.5f) * square / Across - of.half;

    static bool Under(Vector3 a, Vector3 b, Vector3 c, float x, float z, out float y)
    {
        const float Rounded = -1e-3f;
        float area = (b.x - a.x) * (c.z - a.z) - (c.x - a.x) * (b.z - a.z);
        y = 0f;
        if (Mathf.Abs(area) < 1e-6f) return false;
        float v = ((x - a.x) * (c.z - a.z) - (c.x - a.x) * (z - a.z)) / area, w = ((b.x - a.x) * (z - a.z) - (x - a.x) * (b.z - a.z)) / area;
        y = a.y + (b.y - a.y) * v + (c.y - a.y) * w;
        return v >= Rounded && w >= Rounded && v + w <= 1f - Rounded;
    }

    void Laid(Vector3 a, Vector3 b, Vector3 c, Dictionary<(int, int), List<Edge>> lines)
    {
        Vector3 lo = Vector3.Min(a, Vector3.Min(b, c)), hi = Vector3.Max(a, Vector3.Max(b, c));
        int First(float v) => Mathf.Max(0, Mathf.FloorToInt((v + of.half) / square * Across - 0.5f));
        int Last(float v) => Mathf.Min(wide - 1, Mathf.CeilToInt((v + of.half) / square * Across - 0.5f));
        for (int j = First(lo.z); j <= Last(hi.z); j++)
            for (int i = First(lo.x); i <= Last(hi.x); i++)
                if (Under(a, b, c, Place(i), Place(j), out float y)) top[j * wide + i] = Mathf.Max(top[j * wide + i], y);
        for (int j = First(lo.z) / Across; j <= Last(hi.z) / Across; j++)
            for (int i = First(lo.x) / Across; i <= Last(hi.x) / Across; i++)
                if (lines.TryGetValue((i, j), out var some))
                    foreach (var e in some)
                        if (Under(a, b, c, e.x, e.z, out float y)) e.top = Mathf.Max(e.top, y);
    }

    void LookDown()
    {
        int q = of.n - 1;
        for (int k = 0; k < top.Length; k++)
        {
            int i = k % wide, j = k / wide;
            if (!of.hole[j / Across * q + i / Across]) continue;
            places++;
            if (top[k] == float.MinValue) bare++;
        }
        Widest(q);
    }

    bool Bare(int k, int q) => top[k] == float.MinValue && of.hole[k / wide / Across * q + k % wide / Across];

    void Widest(int q)
    {
        var known = new bool[top.Length];
        var line = new List<int>();
        for (int from = 0; from < top.Length; from++)
        {
            if (known[from] || !Bare(from, q)) continue;
            line.Clear();
            line.Add(from);
            known[from] = true;
            for (int n = 0; n < line.Count; n++)
                foreach (int o in new[] { line[n] - 1, line[n] + 1, line[n] - wide, line[n] + wide })
                {
                    if (o < 0 || o >= top.Length || known[o] || !Bare(o, q)) continue;
                    known[o] = true;
                    line.Add(o);
                }
            float area = line.Count * square * square / (Across * Across);
            if (area <= widest) continue;
            widest = area;
            int k = line[line.Count / 2];
            at = new Vector3(Place(k % wide), of.Drawn(Place(k % wide), Place(k / wide)), Place(k / wide));
        }
    }

    sealed class Edge
    {
        public float x, z, top = float.MinValue;
    }

    Dictionary<(int, int), List<Edge>> Lines()
    {
        int q = of.n - 1;
        var all = new Dictionary<(int, int), List<Edge>>();
        for (int k = 0; k < q * q; k++)
        {
            if (!of.hole[k]) continue;
            int i = k % q, j = k / q;
            for (int e = 0; e < 4; e++)
            {
                int a = i + (e == 0 ? 1 : e == 1 ? -1 : 0), b = j + (e == 2 ? 1 : e == 3 ? -1 : 0);
                if (a < 0 || b < 0 || a >= q || b >= q || of.hole[b * q + a]) continue;
                for (int s = 0; s < Across; s++)
                {
                    float along = (s + 0.5f) / Across, u = e == 0 ? 1f - Beside : e == 1 ? Beside : along, v = e == 2 ? 1f - Beside : e == 3 ? Beside : along;
                    if (!all.TryGetValue((i, j), out var some)) all[(i, j)] = some = new List<Edge>();
                    some.Add(new Edge { x = (i + u) * square - of.half, z = (j + v) * square - of.half });
                }
            }
        }
        return all;
    }

    bool Old(float x, float z)
    {
        for (int k = 0; k < 9; k++)
        {
            float a = x + (k % 3 - 1) * Round, b = z + (k / 3 - 1) * Round;
            if (Mathf.Abs(of.TopAt(a, b) - of.Drawn(a, b)) > SameTop) return false;
        }
        return true;
    }

    void AlongTheLines(Dictionary<(int, int), List<Edge>> lines)
    {
        foreach (var some in lines.Values)
            foreach (var e in some)
            {
                float ground = of.Drawn(e.x, e.z), by = ground - e.top;
                if (e.top == float.MinValue || !Old(e.x, e.z)) continue;
                line++;
                if (by <= SlitFrom) continue;
                slits++;
                slitSum += by;
                if (by <= slitMost) continue;
                slitMost = by;
                slitAt = new Vector3(e.x, ground, e.z);
            }
    }

    public override string ToString() => $"bare {BareArea:0.0} m2 ({bare} of {places}, the widest {widest:0.0} m2 at {at}), slits {slits} of {line} along the line, {(slits > 0 ? slitSum / slits : 0f):0.00} m on average, {slitMost:0.00} at most at {slitAt}";
}
