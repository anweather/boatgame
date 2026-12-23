using System;
using System.Collections.Generic;
using UnityEngine;

// One connected skin with fewer triangles and the same shape: points are drawn onto their neighbours, the least missed first, for as long as no point of the old skin is left farther than a tolerance from the new one; the skin's open edges and the borders between its looks hold their line, no face turns over, and every point kept is one of the old ones, so what was laid once can be laid again on any skin of the same net.
public static class KitCollapse
{
    const int Remembered = 24;
    const float Bulge = 1f, Broad = 40f, AsFaced = 0.65f;

    struct Quadric
    {
        public double xx, xy, xz, xw, yy, yz, yw, zz, zw, ww;

        public static Quadric Plane(Vector3 n, float d, double weight) => new()
        {
            xx = weight * n.x * n.x, xy = weight * n.x * n.y, xz = weight * n.x * n.z, xw = weight * n.x * d,
            yy = weight * n.y * n.y, yz = weight * n.y * n.z, yw = weight * n.y * d,
            zz = weight * n.z * n.z, zw = weight * n.z * d, ww = weight * d * d,
        };

        public void Join(in Quadric o)
        {
            xx += o.xx; xy += o.xy; xz += o.xz; xw += o.xw; yy += o.yy;
            yz += o.yz; yw += o.yw; zz += o.zz; zw += o.zw; ww += o.ww;
        }

        public double At(Vector3 p) => xx * p.x * p.x + 2 * xy * p.x * p.y + 2 * xz * p.x * p.z + 2 * xw * p.x + yy * p.y * p.y + 2 * yz * p.y * p.z + 2 * yw * p.y + zz * p.z * p.z + 2 * zw * p.z + ww;
    }

    struct Draw
    {
        public double cost;
        public int from, to, fromAge, toAge;
    }

    sealed class Heap
    {
        readonly List<Draw> items = new();

        public int Count => items.Count;

        public void Push(Draw d)
        {
            int i = items.Count;
            items.Add(d);
            while (i > 0 && items[(i - 1) / 2].cost > d.cost)
            {
                items[i] = items[(i - 1) / 2];
                i = (i - 1) / 2;
            }
            items[i] = d;
        }

        public Draw Pop()
        {
            var least = items[0];
            var last = items[^1];
            items.RemoveAt(items.Count - 1);
            if (items.Count == 0) return least;
            int i = 0;
            for (int k = 1; k < items.Count; k = 2 * i + 1)
            {
                if (k + 1 < items.Count && items[k + 1].cost < items[k].cost) k++;
                if (items[k].cost >= last.cost) break;
                items[i] = items[k];
                i = k;
            }
            items[i] = last;
            return least;
        }
    }

    public static float Off(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 ab = b - a, ac = c - a, ap = p - a;
        float d1 = Vector3.Dot(ab, ap), d2 = Vector3.Dot(ac, ap);
        if (d1 <= 0f && d2 <= 0f) return ap.magnitude;
        var bp = p - b;
        float d3 = Vector3.Dot(ab, bp), d4 = Vector3.Dot(ac, bp);
        if (d3 >= 0f && d4 <= d3) return bp.magnitude;
        float vc = d1 * d4 - d3 * d2;
        if (vc <= 0f && d1 >= 0f && d3 <= 0f) return (ap - ab * (d1 / (d1 - d3))).magnitude;
        var cp = p - c;
        float d5 = Vector3.Dot(ab, cp), d6 = Vector3.Dot(ac, cp);
        if (d6 >= 0f && d5 <= d6) return cp.magnitude;
        float vb = d5 * d2 - d1 * d6;
        if (vb <= 0f && d2 >= 0f && d6 <= 0f) return (ap - ac * (d2 / (d2 - d6))).magnitude;
        float va = d3 * d6 - d5 * d4;
        if (va <= 0f && d4 - d3 >= 0f && d5 - d6 >= 0f) return (bp - (c - b) * ((d4 - d3) / (d4 - d3 + (d5 - d6)))).magnitude;
        float sum = va + vb + vc;
        return sum > 1e-20f ? (ap - ab * (vb / sum) - ac * (vc / sum)).magnitude : ap.magnitude;
    }

    static float OffLine(Vector3 p, Vector3 a, Vector3 b)
    {
        var ab = b - a;
        float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-12f));
        return (p - a - ab * t).magnitude;
    }

    static long Edge(int a, int b) => a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;

    public static (List<int> triangles, List<int> looks) Filled(Vector3[] points, IReadOnlyList<int> triangles, IReadOnlyList<int> looks, float widest)
    {
        var whole = new List<int>(triangles);
        var painted = new List<int>(looks);
        var open = new Dictionary<(int, int), int>();
        for (int f = 0; f < looks.Count; f++)
            for (int k = 0; k < 3; k++)
            {
                int u = triangles[3 * f + k], v = triangles[3 * f + (k + 1) % 3];
                if (!open.Remove((v, u))) open[(u, v)] = f;
            }
        var next = new Dictionary<int, (int to, int face)>();
        var forked = new HashSet<int>();
        foreach (var ((u, v), f) in open)
            if (!next.TryAdd(u, (v, f))) forked.Add(u);
        var done = new HashSet<int>();
        foreach (int start in new List<int>(next.Keys))
        {
            if (done.Contains(start)) continue;
            var loop = new List<int>();
            int at = start;
            bool closed = false;
            while (next.TryGetValue(at, out var on) && !forked.Contains(at) && done.Add(at))
            {
                loop.Add(at);
                at = on.to;
                closed = at == start;
                if (closed) break;
            }
            if (!closed || loop.Count < 3) continue;
            Vector3 lo = points[loop[0]], hi = lo;
            foreach (int v in loop)
            {
                lo = Vector3.Min(lo, points[v]);
                hi = Vector3.Max(hi, points[v]);
            }
            if ((hi - lo).magnitude > widest) continue;
            for (int k = 1; k + 1 < loop.Count; k++)
            {
                whole.Add(loop[0]);
                whole.Add(loop[k + 1]);
                whole.Add(loop[k]);
                painted.Add(looks[next[loop[0]].face]);
            }
        }
        return (whole, painted);
    }

    public static List<int> Repainted(Vector3[] points, IReadOnlyList<int> triangles, IReadOnlyList<int> looks, float narrowest)
    {
        var now = new List<int>(looks);
        var pairs = new Dictionary<long, int>();
        var beside = new List<(int f, int g, float length)>();
        var area = new Dictionary<int, float>();
        for (int f = 0; f < now.Count; f++)
        {
            Vector3 a = points[triangles[3 * f]], b = points[triangles[3 * f + 1]], c = points[triangles[3 * f + 2]];
            area[now[f]] = (area.TryGetValue(now[f], out float was) ? was : 0f) + Vector3.Cross(b - a, c - a).magnitude * 0.5f;
            for (int k = 0; k < 3; k++)
            {
                int u = triangles[3 * f + k], v = triangles[3 * f + (k + 1) % 3];
                if (pairs.TryGetValue(Edge(u, v), out int g)) beside.Add((f, g, (points[u] - points[v]).magnitude));
                else pairs[Edge(u, v)] = f;
            }
        }
        while (area.Count > 1)
        {
            var borders = new Dictionary<(int, int), float>();
            foreach (var (f, g, length) in beside)
            {
                if (now[f] == now[g]) continue;
                foreach (var key in new[] { (now[f], now[g]), (now[g], now[f]) }) borders[key] = (borders.TryGetValue(key, out float was) ? was : 0f) + length;
            }
            int thin = -1, into = -1;
            float least = narrowest;
            foreach (var (look, size) in area)
            {
                float line = 0f, most = 0f;
                int beyond = -1;
                foreach (var ((one, other), length) in borders)
                {
                    if (one != look) continue;
                    line += length;
                    if (length > most) (most, beyond) = (length, other);
                }
                if (beyond < 0 || 2f * size / line >= least) continue;
                (thin, into, least) = (look, beyond, 2f * size / line);
            }
            if (thin < 0) break;
            if (area[thin] > area[into]) (thin, into) = (into, thin);
            for (int f = 0; f < now.Count; f++)
                if (now[f] == thin) now[f] = into;
            area[into] += area[thin];
            area.Remove(thin);
        }
        return now;
    }

    public static (List<int> triangles, List<int> looks) Of(Vector3[] points, IReadOnlyList<int> triangles, IReadOnlyList<int> looks, float tolerance)
    {
        int faces = triangles.Count / 3;
        var t = new int[triangles.Count];
        for (int i = 0; i < t.Length; i++) t[i] = triangles[i];
        var gone = new bool[faces];
        var faced = new Vector3[faces];
        var round = new List<int>[points.Length];
        var quadrics = new Quadric[points.Length];
        var stoodFor = new List<int>[points.Length];
        var age = new int[points.Length];
        var sides = new Dictionary<long, (int face, int count, bool border)>();
        for (int f = 0; f < faces; f++)
        {
            Vector3 a = points[t[3 * f]], b = points[t[3 * f + 1]], c = points[t[3 * f + 2]];
            var n = Vector3.Cross(b - a, c - a);
            float twice = n.magnitude;
            if (twice > 1e-12f) n /= twice;
            faced[f] = n;
            var q = Quadric.Plane(n, -Vector3.Dot(n, a), twice * 0.5f);
            for (int k = 0; k < 3; k++)
            {
                int v = t[3 * f + k];
                (round[v] ??= new List<int>(8)).Add(f);
                quadrics[v].Join(q);
                long e = Edge(v, t[3 * f + (k + 1) % 3]);
                sides[e] = sides.TryGetValue(e, out var was) ? (f, was.count + 1, was.count == 1 && looks[was.face] != looks[f]) : (f, 1, true);
            }
        }
        var first = new int[points.Length][];
        for (int v = 0; v < first.Length; v++) first[v] = round[v]?.ToArray();
        var edging = new List<int>[points.Length];
        foreach (var (e, side) in sides)
        {
            if (!side.border) continue;
            int u = (int)(e >> 32), v = (int)(e & 0xffffffff);
            (edging[u] ??= new List<int>(2)).Add(v);
            (edging[v] ??= new List<int>(2)).Add(u);
            Vector3 a = points[u], b = points[v], along = b - a;
            Vector3 face = Vector3.Cross(points[t[3 * side.face + 1]] - points[t[3 * side.face]], points[t[3 * side.face + 2]] - points[t[3 * side.face]]);
            var n = Vector3.Cross(along, face).normalized;
            var q = Quadric.Plane(n, -Vector3.Dot(n, a), along.sqrMagnitude);
            quadrics[u].Join(q);
            quadrics[v].Join(q);
        }
        var heap = new Heap();
        void Ask(int u, int v)
        {
            var q = quadrics[u];
            q.Join(quadrics[v]);
            double toV = q.At(points[v]), toU = q.At(points[u]);
            bool uHeld = edging[u] != null, vHeld = edging[v] != null;
            bool down = uHeld == vHeld ? toV <= toU : vHeld;
            heap.Push(new Draw { cost = (down ? toV : toU) + 1e-9 * (points[u] - points[v]).sqrMagnitude, from = down ? u : v, to = down ? v : u, fromAge = age[down ? u : v], toAge = age[down ? v : u] });
            if (uHeld == vHeld) heap.Push(new Draw { cost = (down ? toU : toV) + 1e-9 * (points[u] - points[v]).sqrMagnitude, from = down ? v : u, to = down ? u : v, fromAge = age[down ? v : u], toAge = age[down ? u : v] });
        }
        foreach (long e in sides.Keys) Ask((int)(e >> 32), (int)(e & 0xffffffff));
        var rim = new bool[points.Length];
        for (int v = 0; v < rim.Length; v++) rim[v] = edging[v] != null;
        var fan = new List<(Vector3 a, Vector3 b, Vector3 c)>();
        var old = new List<(Vector3, Vector3, Vector3)>();
        var near = new List<int>();
        var nearBy = new int[points.Length];
        var sharedBy = new int[points.Length];
        int asked = 0;
        float Missed(int u, int v)
        {
            int both = 0;
            asked++;
            foreach (int f in round[u])
            {
                bool has = false;
                for (int k = 0; k < 3; k++) has |= t[3 * f + k] == v;
                for (int k = 0; k < 3; k++)
                    if (t[3 * f + k] is var w && w != u && w != v)
                    {
                        nearBy[w] = asked;
                        if (has) sharedBy[w] = asked;
                    }
                if (has) both++;
            }
            if (both == 0) return float.MaxValue;
            foreach (int f in round[v])
                for (int k = 0; k < 3; k++)
                    if (t[3 * f + k] is var w && w != u && w != v && nearBy[w] == asked && sharedBy[w] != asked) return float.MaxValue;
            fan.Clear();
            if (edging[u] is { } held)
            {
                if (held.Count != 2 || !held.Contains(v) || held[0] == held[1]) return float.MaxValue;
                int other = held[0] == v ? held[1] : held[0];
                float line = OffLine(points[u], points[other], points[v]);
                if (line > tolerance) return float.MaxValue;
                if (stoodFor[u] is { } others)
                    foreach (int w in others)
                        if (rim[w] && OffLine(points[w], points[other], points[v]) > tolerance) return float.MaxValue;
            }
            foreach (int f in round[u])
            {
                int a = t[3 * f], b = t[3 * f + 1], c = t[3 * f + 2];
                if (a == v || b == v || c == v) continue;
                var before = Vector3.Cross(points[b] - points[a], points[c] - points[a]);
                Vector3 pa = points[a == u ? v : a], pb = points[b == u ? v : b], pc = points[c == u ? v : c];
                var after = Vector3.Cross(pb - pa, pc - pa);
                float most = Mathf.Max((pb - pa).sqrMagnitude, Mathf.Max((pc - pa).sqrMagnitude, (pc - pb).sqrMagnitude));
                if (after.magnitude < 0.004f * most) return float.MaxValue;
                bool broad = after.magnitude > Broad * tolerance * tolerance;
                float level = Vector3.Dot(before, after), sizes = before.magnitude * after.magnitude;
                if (level < (broad ? 0.8f : 0.2f) * sizes) return float.MaxValue;
                if (broad && !(Faced(a == u ? v : a, after) && Faced(b == u ? v : b, after) && Faced(c == u ? v : c, after))) return float.MaxValue;
                fan.Add((pa, pb, pc));
            }
            if (fan.Count == 0) return float.MaxValue;
            old.Clear();
            foreach (int f in round[u]) old.Add((points[t[3 * f]], points[t[3 * f + 1]], points[t[3 * f + 2]]));
            foreach (var (a, b, c) in fan)
                if (Past((a + b + c) / 3f) || Past((a + b) * 0.5f) || Past((b + c) * 0.5f) || Past((c + a) * 0.5f)) return float.MaxValue;
            float off = Fanned(points[u]);
            if (off > tolerance || stoodFor[u] is not { } gone) return off;
            foreach (int f in round[v]) fan.Add((points[t[3 * f]], points[t[3 * f + 1]], points[t[3 * f + 2]]));
            foreach (int w in gone)
            {
                off = Mathf.Max(off, Fanned(points[w]));
                if (off > tolerance) return off;
            }
            return off;
        }
        bool Faced(int w, Vector3 way)
        {
            float least = AsFaced * way.magnitude;
            foreach (int f in first[w])
                if (Vector3.Dot(faced[f], way) >= least) return true;
            return false;
        }
        bool Past(Vector3 p)
        {
            foreach (var (a, b, c) in old)
                if (Off(p, a, b, c) <= tolerance * Bulge) return false;
            return true;
        }
        float Fanned(Vector3 p)
        {
            float least = float.MaxValue;
            foreach (var (a, b, c) in fan) least = Mathf.Min(least, Off(p, a, b, c));
            return least;
        }
        while (heap.Count > 0)
        {
            var d = heap.Pop();
            int u = d.from, v = d.to;
            if (round[u] == null || round[v] == null || age[u] != d.fromAge || age[v] != d.toAge) continue;
            if (Missed(u, v) > tolerance) continue;
            var stands = stoodFor[v] ??= new List<int>();
            stands.Add(u);
            if (stoodFor[u] is { } before) stands.AddRange(before);
            if (stands.Count > Remembered)
            {
                int every = stands.Count / Remembered + 1, n = 0;
                stands.RemoveAll(_ => n++ % every != 0);
            }
            stoodFor[u] = null;
            quadrics[v].Join(quadrics[u]);
            foreach (int f in round[u])
            {
                bool has = t[3 * f] == v || t[3 * f + 1] == v || t[3 * f + 2] == v;
                if (has)
                {
                    gone[f] = true;
                    for (int k = 0; k < 3; k++)
                        if (t[3 * f + k] is var w && w != u) round[w].Remove(f);
                    continue;
                }
                for (int k = 0; k < 3; k++)
                    if (t[3 * f + k] == u) t[3 * f + k] = v;
                round[v].Add(f);
            }
            if (edging[u] is { } line)
            {
                int other = line[0] == v ? line[1] : line[0];
                edging[v].Remove(u);
                edging[v].Add(other);
                edging[other].Remove(u);
                edging[other].Add(v);
            }
            round[u] = null;
            age[v]++;
            near.Clear();
            foreach (int f in round[v])
                for (int k = 0; k < 3; k++)
                    if (t[3 * f + k] is var w && w != v && nearBy[w] != -asked)
                    {
                        nearBy[w] = -asked;
                        near.Add(w);
                    }
            foreach (int w in near) Ask(v, w);
        }
        var kept = new List<int>();
        var keptLooks = new List<int>();
        for (int f = 0; f < faces; f++)
        {
            if (gone[f]) continue;
            for (int k = 0; k < 3; k++) kept.Add(t[3 * f + k]);
            keptLooks.Add(looks[f]);
        }
        return (kept, keptLooks);
    }
}
