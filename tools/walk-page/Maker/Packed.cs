using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// The page's shapes as few bytes: corners (with their place on a painting, where they have one) on a lattice as fine as the shape needs, each said as how far it lies from where the triangles before it would put it; triangles ordered so that each shares an edge with one before, their corners said as how far back they were first named. The two halves of every number lie apart, so that gzip finds what repeats. town.js reads it back.
public sealed class Packed
{
    readonly MemoryStream heads = new(), names = new();
    readonly MemoryStream[] low = { new(), new(), new(), new(), new() }, high = { new(), new(), new(), new(), new() };
    public int corners, triangles;

    static void Count(Stream s, uint v)
    {
        while (v > 127)
        {
            s.WriteByte((byte)(v | 128));
            v >>= 7;
        }
        s.WriteByte((byte)v);
    }

    static uint Folded(int v) => (uint)((v << 1) ^ (v >> 31));

    public static float StepOf(Soup s)
    {
        var lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        var hi = -lo;
        foreach (var p in s.corners)
        {
            lo = Vector3.Min(lo, p);
            hi = Vector3.Max(hi, p);
        }
        return Mathf.Clamp((hi - lo).magnitude / 480f, 0.0035f, 0.015f);
    }

    public void Add(Soup s, float step)
    {
        var groups = Enumerable.Range(0, s.Triangles).GroupBy(t => (s.looks[t], s.kinds[t])).OrderBy(g => g.Key.Item2 & Soup.Indoors).ThenBy(g => g.Key.Item1).ThenBy(g => g.Key.Item2).ToList();
        Count(heads, (uint)groups.Count);
        foreach (var g in groups)
        {
            var (order, of) = Ordered(s, g.ToList());
            Count(heads, (uint)g.Key.Item1);
            Count(heads, g.Key.Item2);
            Count(heads, (uint)of.Count);
            Count(heads, (uint)(order.Count / 3));
            Laid(order, of.Select(v => s.corners[v]).ToList(), step, (g.Key.Item2 & Soup.Painted) != 0 ? of.Select(v => s.places[v]).ToList() : null);
        }
    }

    static (List<int> order, List<int> of) Ordered(Soup s, List<int> tris)
    {
        var beside = new Dictionary<(int, int), List<int>>();
        foreach (int t in tris)
            for (int k = 0; k < 3; k++)
            {
                int a = s.triangles[t * 3 + k], b = s.triangles[t * 3 + (k + 1) % 3];
                var key = (Math.Min(a, b), Math.Max(a, b));
                if (!beside.TryGetValue(key, out var l)) beside[key] = l = new List<int>(2);
                l.Add(t);
            }
        var done = new HashSet<int>();
        var first = new Dictionary<int, int>();
        var of = new List<int>();
        var order = new List<int>();
        void Name(int v)
        {
            if (!first.TryGetValue(v, out int i))
            {
                first[v] = i = of.Count;
                of.Add(v);
            }
            order.Add(i);
        }
        var open = new Stack<(int t, int a, int b)>();
        foreach (int start in tris)
        {
            if (done.Contains(start)) continue;
            open.Push((start, s.triangles[start * 3], s.triangles[start * 3 + 1]));
            while (open.Count > 0)
            {
                var (t, a, b) = open.Pop();
                if (!done.Add(t)) continue;
                int k = 0;
                while (k < 2 && !(Same(s, t, k, a, b))) k++;
                int p = s.triangles[t * 3 + k], q = s.triangles[t * 3 + (k + 1) % 3], r = s.triangles[t * 3 + (k + 2) % 3];
                Name(p);
                Name(q);
                Name(r);
                foreach (var (x, y) in new[] { (r, p), (q, r) })
                    foreach (int o in beside[(Math.Min(x, y), Math.Max(x, y))])
                        if (!done.Contains(o)) open.Push((o, x, y));
            }
        }
        return (order, of);
    }

    static bool Same(Soup s, int t, int k, int a, int b)
    {
        int p = s.triangles[t * 3 + k], q = s.triangles[t * 3 + (k + 1) % 3];
        return p == a && q == b || p == b && q == a;
    }

    void Laid(List<int> order, List<Vector3> at, float step, List<Vector2> places)
    {
        int told = 0;
        int many = places == null ? 3 : 5;
        var p = new int[at.Count, 5];
        for (int i = 0; places != null && i < at.Count; i++) (p[i, 3], p[i, 4]) = (Mathf.RoundToInt(places[i].x * Soup.PlaceStep), Mathf.RoundToInt(places[i].y * Soup.PlaceStep));
        if (places != null) Nearest(order, p, at.Count);
        for (int i = 0; i < at.Count; i++)
            for (int c = 0; c < 3; c++) p[i, c] = Mathf.RoundToInt(at[i][c] / step);
        for (int t = 0; t < order.Count; t += 3)
        {
            for (int k = 0; k < 3; k++)
            {
                int v = order[t + k];
                Count(names, (uint)(told - v));
                if (v < told) continue;
                told++;
                int opposite = k == 2 && t >= 3 ? Opposite(order, t) : -1;
                for (int c = 0; c < many; c++)
                {
                    int guess = opposite >= 0 ? p[order[t], c] + p[order[t + 1], c] - p[opposite, c] : k > 0 ? p[order[t + k - 1], c] : v > 0 ? p[v - 1, c] : 0;
                    uint off = Folded(p[v, c] - guess);
                    if (off > 65535) throw new InvalidOperationException("a corner lies too far from the last");
                    low[c].WriteByte((byte)off);
                    high[c].WriteByte((byte)(off >> 8));
                }
            }
        }
        corners += at.Count;
        triangles += order.Count / 3;
    }

    static void Nearest(List<int> order, int[,] p, int many)
    {
        var root = Enumerable.Range(0, many).ToArray();
        int Root(int i)
        {
            while (root[i] != i) i = root[i] = root[root[i]];
            return i;
        }
        for (int t = 0; t < order.Count; t += 3) for (int k = 1; k < 3; k++) root[Root(order[t + k])] = Root(order[t]);
        foreach (var piece in Enumerable.Range(0, many).GroupBy(Root))
            for (int c = 3; c < 5; c++)
            {
                int column = c;
                while (piece.Max(i => p[i, column]) - piece.Min(i => p[i, column]) > 32000) foreach (int i in piece) p[i, column] /= 2;
                int by = Mathf.FloorToInt((piece.Min(i => p[i, column]) + piece.Max(i => p[i, column])) * 0.5f / Soup.PlaceStep) * (int)Soup.PlaceStep;
                foreach (int i in piece) p[i, column] = p[i, column] - by;
            }
    }

    static int Opposite(List<int> order, int t)
    {
        int a = order[t], b = order[t + 1];
        for (int back = 3; back <= 6 && back <= t; back += 3)
        {
            int p = order[t - back], q = order[t - back + 1], r = order[t - back + 2];
            if ((p == a || q == a || r == a) && (p == b || q == b || r == b)) return p != a && p != b ? p : q != a && q != b ? q : r;
        }
        return -1;
    }

    public IEnumerable<(string name, byte[] bytes)> Parts()
    {
        yield return ("heads", heads.ToArray());
        yield return ("names", names.ToArray());
        for (int c = 0; c < 5; c++)
        {
            yield return ($"low{c}", low[c].ToArray());
            yield return ($"high{c}", high[c].ToArray());
        }
    }
}
