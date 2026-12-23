// The issue's measures of a face in one state (#1661): how much of it is flat cracks, the spread of the falls' and the pieces' sizes as the slope of a line through how many are larger than each, the heap's steepness, where the fallen rock went, whether anything hangs or lies in another, a person walking up from the water, and the triangles at each distance.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Measured
{
    public static float Line(IEnumerable<float> sizes, float least, float most)
    {
        var all = sizes.Where(v => v >= least).OrderByDescending(v => v).ToArray();
        double n = 0, x = 0, y = 0, xx = 0, xy = 0;
        for (float at = least; at <= most; at *= 1.5f)
        {
            int more = all.Count(v => v >= at);
            if (more < 4) break;
            double u = Math.Log10(at), w = Math.Log10(more);
            n++;
            x += u;
            y += w;
            xx += u * u;
            xy += u * w;
        }
        return n < 3 ? 0f : (float)(-(n * xy - x * y) / (n * xx - x * x));
    }

    public static float FlatShare(CliffState c)
    {
        double flat = 0, all = 0;
        var s = c.skin;
        for (int t = 0; t < s.tris.Count; t += 3)
        {
            Vector3 a = s.at[s.tris[t]], b = s.at[s.tris[t + 1]], d = s.at[s.tris[t + 2]], m = (a + b + d) / 3f, g = Vector3.Cross(b - a, d - a);
            float area = 0.5f * g.magnitude;
            if (area < 1e-6f || c.place.Spared(m)) continue;
            all += area;
            var n = g / (2f * area);
            if (c.falls != null && (c.falls.gone[c.tree.LeafAt(m + n * 0.15f)] || c.falls.gone[c.tree.LeafAt(m - n * 0.15f)])) flat += area;
        }
        return all > 0 ? (float)(flat / all) : 0f;
    }

    static float Top(CliffState c, Vector2 p, float from, out int mark)
    {
        float far = from + 40f;
        int hit = c.rays.Hit(new Vector3(p.x, from, p.y), Vector3.down, ref far);
        mark = hit < 0 ? -1 : c.rays.mark[hit];
        return hit < 0 ? -99f : from - far;
    }

    public static (float degrees, float high) HeapSlope(CliffState c)
    {
        var some = new List<(float degrees, float high)>();
        var way = (c.place.to - c.place.from).normalized;
        for (float s = 6f; s < c.place.Long - 6f; s += 3f)
        {
            var rows = new List<(float x, float y)>();
            var at = c.place.from + way * s;
            for (float o = 90f; o > -70f; o -= 0.5f)
            {
                float y = Top(c, at + c.place.outward * o, 45f, out int mark);
                if (rows.Count > 6 && y > rows[^1].y + 5f) break;
                if (mark >= CliffState.FirstPiece) rows.Add((o, y));
            }
            rows.Reverse();
            if (rows.Count < 12) continue;
            float top = rows.Max(r => r.y), foot = rows.Min(r => r.y);
            if (top - foot < 7f) continue;
            float from = rows.First(r => r.y > top - 0.5f).x;
            var down = rows.Where(r => r.x >= from).TakeWhile(r => r.y > foot + 0.12f * (top - foot)).ToList();
            float x = down.Average(r => r.x), h = down.Average(r => r.y), xx = down.Sum(r => (r.x - x) * (r.x - x)), xy = down.Sum(r => (r.x - x) * (r.y - h));
            if (down.Count < 12 || xy >= 0f) continue;
            some.Add((Mathf.Atan(-xy / xx) * Mathf.Rad2Deg, top - foot));
        }
        if (some.Count == 0) return (0f, 0f);
        some.Sort((a, b) => a.degrees.CompareTo(b.degrees));
        return (some[some.Count / 2].degrees, some.Max(v => v.high));
    }

    public static (int hanging, float inside, float deepest) Lying(CliffState c)
    {
        int hanging = 0, deep = 0;
        float deepest = 0f;
        var all = c.settled.lying;
        var cells = new Dictionary<(int, int, int), List<RockPiece>>();
        static int At(float v) => Mathf.FloorToInt(v / 6f);
        foreach (var p in all)
            for (int i = At(p.at.x - p.round); i <= At(p.at.x + p.round); i++)
                for (int j = At(p.at.y - p.round); j <= At(p.at.y + p.round); j++)
                    for (int k = At(p.at.z - p.round); k <= At(p.at.z + p.round); k++)
                    {
                        if (!cells.TryGetValue((i, j, k), out var some)) cells[(i, j, k)] = some = new List<RockPiece>();
                        some.Add(p);
                    }
        foreach (var p in all)
        {
            bool touches = false;
            float worst = 0f;
            foreach (var q in p.stood)
            {
                for (int k = 0; k < 6 && !touches; k++) touches = c.skin.Solid(q + new Vector3(k == 0 ? 0.2f : k == 1 ? -0.2f : 0f, k == 2 ? 0.1f : k == 3 ? -0.2f : 0f, k == 4 ? 0.2f : k == 5 ? -0.2f : 0f));
                if (!cells.TryGetValue((At(q.x), At(q.y), At(q.z)), out var near)) continue;
                foreach (var o in near)
                {
                    if (o == p) continue;
                    float d = o.Deep(q, out _);
                    if (d > -0.2f) touches = true;
                    worst = Mathf.Max(worst, d);
                }
            }
            if (!touches)
                for (int i = 0; i < 27 && !touches; i++)
                    if (cells.TryGetValue((At(p.at.x) + i % 3 - 1, At(p.at.y) + i / 3 % 3 - 1, At(p.at.z) + i / 9 - 1), out var round))
                        foreach (var o in round)
                            if (o != p)
                                foreach (var q in o.stood)
                                    if (p.Deep(q, out _) > -0.2f) touches = true;
            if (!touches) hanging++;
            if (worst > 0.15f) deep++;
            deepest = Mathf.Max(deepest, worst);
        }
        return (hanging, deep / (float)Mathf.Max(1, all.Count), deepest);
    }

    public static (float up, float heapTop, float share) Walk(CliffState c)
    {
        const float Cell = 0.5f, Step = 0.75f;
        var way = (c.place.to - c.place.from).normalized;
        int wide = Mathf.FloorToInt((c.place.Long - 20f) / Cell), deep = 280;
        var high = new float[wide * deep];
        var heap = new bool[wide * deep];
        System.Threading.Tasks.Parallel.For(0, wide, i =>
        {
            for (int j = 0; j < deep; j++)
            {
                high[i * deep + j] = Top(c, c.place.from + way * (10f + i * Cell) + c.place.outward * (90f - j * Cell), 40f, out int mark);
                heap[i * deep + j] = mark >= CliffState.FirstPiece;
            }
        });
        var been = new bool[high.Length];
        var line = new Queue<int>();
        for (int k = 0; k < high.Length; k++)
            if (high[k] < 0.4f && high[k] > -1.2f)
            {
                been[k] = true;
                line.Enqueue(k);
            }
        float up = 0f, top = 0f;
        int reached = 0, whole = 0;
        while (line.TryDequeue(out int k))
        {
            if (heap[k]) up = Mathf.Max(up, high[k]);
            int i = k / deep, j = k % deep;
            for (int w = 0; w < 4; w++)
            {
                int a = i + (w == 0 ? 1 : w == 1 ? -1 : 0), b = j + (w == 2 ? 1 : w == 3 ? -1 : 0);
                if (a < 0 || b < 0 || a >= wide || b >= deep) continue;
                int o = a * deep + b;
                if (been[o] || high[o] < -1.2f || high[o] > high[k] + Step || high[o] < high[k] - 2.5f) continue;
                been[o] = true;
                line.Enqueue(o);
            }
        }
        for (int k = 0; k < high.Length; k++)
        {
            if (!heap[k] || high[k] < 0.5f || high[k] > 38f) continue;
            whole++;
            top = Mathf.Max(top, high[k]);
            if (been[k]) reached++;
        }
        return (up, top, reached / (float)Mathf.Max(1, whole));
    }

    public static ulong Print(CliffState c)
    {
        ulong h = 1469598103934665603ul;
        void Add(float v)
        {
            unchecked { h = (h ^ (uint)BitConverter.SingleToInt32Bits(v)) * 1099511628211ul; }
        }
        foreach (var p in c.skin.at)
        {
            Add(p.x);
            Add(p.y);
            Add(p.z);
        }
        if (c.settled != null)
            foreach (var p in c.settled.lying)
                foreach (var q in p.stood)
                {
                    Add(q.x);
                    Add(q.y);
                    Add(q.z);
                }
        return h;
    }

    public static string Say(CliffState c)
    {
        string say = $"flat cracks {FlatShare(c):P0} of the face; print {Print(c):x}";
        if (c.settled == null) return say;
        float lies = c.settled.lying.Sum(p => p.volume);
        var (degrees, high) = HeapSlope(c);
        var (hanging, inside, deepest) = Lying(c);
        var (up, top, share) = Walk(c);
        var falls = c.falls.falls.Select(f => f.volume).ToList();
        var pieces = c.settled.lying.Select(p => p.volume).ToList();
        return say + $"\n  falls over 1 m3 {falls.Count(v => v > 1f)}, line {Line(falls, 1f, 2000f):0.00}, greatest {falls.Max():0}; pieces line {Line(pieces, 0.5f, 200f):0.00}, greatest {pieces.Max():0}, middle {pieces.OrderBy(v => v).ElementAt(pieces.Count / 2):0.00} m3\n  fell {c.took:0}, of it let go again as pieces {c.let:0}: lying {lies:0} + fine {c.fine:0} + lost {c.settled.lost:0} m3\n  heap {degrees:0} degrees, {high:0} m high; hanging {hanging}, in another by over 0.15 m {inside:P1}, deepest {deepest:0.00} m\n  a person climbs to {up:0.0} of {top:0.0} m, on {share:P0} of the heap";
    }
}
