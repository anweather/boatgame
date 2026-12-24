// A tree of boxes over all the hollow's triangles, asked whether a straight line between two places is free and what a line meets first.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;

public sealed class Tree
{
    struct Node
    {
        public Vector3 lo, hi;
        public int left, count;
    }

    readonly Node[] nodes;
    readonly Vector3[] a, ab, ac;
    public readonly int[] order;
    int used = 1;

    public Tree(UnityEngine.Vector3[] at, List<int> tris)
    {
        int n = tris.Count / 3;
        nodes = new Node[Math.Max(2, n * 2)];
        order = new int[n];
        var lo = new Vector3[n];
        var hi = new Vector3[n];
        var mid = new Vector3[n];
        static Vector3 V(UnityEngine.Vector3 v) => new(v.x, v.y, v.z);
        for (int i = 0; i < n; i++)
        {
            Vector3 p = V(at[tris[i * 3]]), q = V(at[tris[i * 3 + 1]]), r = V(at[tris[i * 3 + 2]]);
            lo[i] = Vector3.Min(p, Vector3.Min(q, r));
            hi[i] = Vector3.Max(p, Vector3.Max(q, r));
            mid[i] = (lo[i] + hi[i]) * 0.5f;
            order[i] = i;
        }
        Split(0, 0, n, lo, hi, mid);
        a = new Vector3[n];
        ab = new Vector3[n];
        ac = new Vector3[n];
        for (int i = 0; i < n; i++)
        {
            int t = order[i] * 3;
            a[i] = V(at[tris[t]]);
            ab[i] = V(at[tris[t + 1]]) - a[i];
            ac[i] = V(at[tris[t + 2]]) - a[i];
        }
    }

    void Split(int node, int from, int to, Vector3[] lo, Vector3[] hi, Vector3[] mid)
    {
        Vector3 l = new(float.MaxValue), h = new(float.MinValue), ml = l, mh = h;
        for (int i = from; i < to; i++)
        {
            int t = order[i];
            l = Vector3.Min(l, lo[t]);
            h = Vector3.Max(h, hi[t]);
            ml = Vector3.Min(ml, mid[t]);
            mh = Vector3.Max(mh, mid[t]);
        }
        nodes[node].lo = l;
        nodes[node].hi = h;
        int n = to - from;
        var d = mh - ml;
        int axis = d.X >= d.Y && d.X >= d.Z ? 0 : d.Y >= d.Z ? 1 : 2;
        float wide = axis == 0 ? d.X : axis == 1 ? d.Y : d.Z, start = axis == 0 ? ml.X : axis == 1 ? ml.Y : ml.Z;
        if (n <= 4 || wide < 1e-6f)
        {
            nodes[node].left = from;
            nodes[node].count = n;
            return;
        }
        const int Bins = 16;
        Span<int> many = stackalloc int[Bins];
        var bl = new Vector3[Bins];
        var bh = new Vector3[Bins];
        Array.Fill(bl, new Vector3(float.MaxValue));
        Array.Fill(bh, new Vector3(float.MinValue));
        int Bin(int t)
        {
            float v = axis == 0 ? mid[t].X : axis == 1 ? mid[t].Y : mid[t].Z;
            return Math.Min(Bins - 1, (int)((v - start) / wide * Bins));
        }
        for (int i = from; i < to; i++)
        {
            int t = order[i], b = Bin(t);
            many[b]++;
            bl[b] = Vector3.Min(bl[b], lo[t]);
            bh[b] = Vector3.Max(bh[b], hi[t]);
        }
        static float Area(Vector3 p, Vector3 q)
        {
            var e = q - p;
            return e.X < 0f ? 0f : e.X * e.Y + e.Y * e.Z + e.Z * e.X;
        }
        float best = float.MaxValue;
        int cut = 0;
        for (int c = 1; c < Bins; c++)
        {
            Vector3 pl = new(float.MaxValue), ph = new(float.MinValue), ql = pl, qh = ph;
            int p = 0, q = 0;
            for (int b = 0; b < Bins; b++)
                if (b < c)
                {
                    p += many[b];
                    pl = Vector3.Min(pl, bl[b]);
                    ph = Vector3.Max(ph, bh[b]);
                }
                else
                {
                    q += many[b];
                    ql = Vector3.Min(ql, bl[b]);
                    qh = Vector3.Max(qh, bh[b]);
                }
            float cost = p * Area(pl, ph) + q * Area(ql, qh);
            if (p > 0 && q > 0 && cost < best)
            {
                best = cost;
                cut = c;
            }
        }
        int mark = from;
        for (int i = from; i < to; i++)
            if (Bin(order[i]) < cut)
            {
                (order[i], order[mark]) = (order[mark], order[i]);
                mark++;
            }
        if (mark == from || mark == to) mark = (from + to) / 2;
        int left = System.Threading.Interlocked.Add(ref used, 2) - 2;
        nodes[node].left = left;
        nodes[node].count = 0;
        if (n > 20000) Parallel.Invoke(() => Split(left, from, mark, lo, hi, mid), () => Split(left + 1, mark, to, lo, hi, mid));
        else
        {
            Split(left, from, mark, lo, hi, mid);
            Split(left + 1, mark, to, lo, hi, mid);
        }
    }

    public int Met(Vector3 from, Vector3 way, float reach, bool any, out float far, out float u, out float v)
    {
        far = reach;
        u = v = 0f;
        int met = -1, top = 0;
        Span<int> stack = stackalloc int[64];
        stack[top++] = 0;
        var back = new Vector3(1f / (MathF.Abs(way.X) < 1e-9f ? 1e-9f : way.X), 1f / (MathF.Abs(way.Y) < 1e-9f ? 1e-9f : way.Y), 1f / (MathF.Abs(way.Z) < 1e-9f ? 1e-9f : way.Z));
        while (top > 0)
        {
            ref var n = ref nodes[stack[--top]];
            if (!Hits(n.lo, n.hi, from, back, far)) continue;
            if (n.count == 0)
            {
                stack[top++] = n.left + 1;
                stack[top++] = n.left;
                continue;
            }
            for (int i = n.left; i < n.left + n.count; i++)
            {
                var p = Vector3.Cross(way, ac[i]);
                float det = Vector3.Dot(ab[i], p);
                if (det > -1e-12f && det < 1e-12f) continue;
                float inv = 1f / det;
                var s = from - a[i];
                float x = Vector3.Dot(s, p) * inv;
                if (x < 0f || x > 1f) continue;
                var q = Vector3.Cross(s, ab[i]);
                float y = Vector3.Dot(way, q) * inv;
                if (y < 0f || x + y > 1f) continue;
                float t = Vector3.Dot(ac[i], q) * inv;
                if (t <= 1e-4f || t >= far) continue;
                met = order[i];
                far = t;
                u = x;
                v = y;
                if (any) return met;
            }
        }
        return met;
    }

    static bool Hits(Vector3 lo, Vector3 hi, Vector3 from, Vector3 back, float far)
    {
        Vector3 p = (lo - from) * back, q = (hi - from) * back, near = Vector3.Min(p, q), last = Vector3.Max(p, q);
        float a = MathF.Max(MathF.Max(near.X, near.Y), MathF.Max(near.Z, 0f)), b = MathF.Min(MathF.Min(last.X, last.Y), MathF.Min(last.Z, far));
        return a <= b * 1.0000004f;
    }
}
