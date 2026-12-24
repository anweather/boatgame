// Triangles in a tree of boxes, and the first thing a ray meets among them (#1661): what the experiment's own pictures are drawn with, on the processor, with no graphics card or driver.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public sealed class Rays
{
    public readonly Vector3[] a, e1, e2;
    public readonly int[] mark;
    readonly float[] boxes;
    readonly int[] first, count;
    int used;

    public Rays(List<Vector3> at, List<int> tris, List<int> marks)
    {
        int n = tris.Count / 3;
        var order = new int[n];
        var lo = new Vector3[n];
        var hi = new Vector3[n];
        for (int i = 0; i < n; i++)
        {
            Vector3 p = at[tris[3 * i]], q = at[tris[3 * i + 1]], r = at[tris[3 * i + 2]];
            order[i] = i;
            lo[i] = Vector3.Min(p, Vector3.Min(q, r));
            hi[i] = Vector3.Max(p, Vector3.Max(q, r));
        }
        boxes = new float[12 * Math.Max(n, 1)];
        first = new int[2 * Math.Max(n, 1)];
        count = new int[2 * Math.Max(n, 1)];
        used = 1;
        Split(0, 0, n, order, lo, hi, 0);
        a = new Vector3[n];
        e1 = new Vector3[n];
        e2 = new Vector3[n];
        mark = new int[n];
        for (int i = 0; i < n; i++)
        {
            int t = order[i];
            a[i] = at[tris[3 * t]];
            e1[i] = at[tris[3 * t + 1]] - a[i];
            e2[i] = at[tris[3 * t + 2]] - a[i];
            mark[i] = marks[t];
        }
    }

    void Split(int node, int from, int n, int[] order, Vector3[] lo, Vector3[] hi, int depth)
    {
        Vector3 l = Vector3.one * float.MaxValue, h = Vector3.one * float.MinValue, cl = l, ch = h;
        for (int i = from; i < from + n; i++)
        {
            int t = order[i];
            l = Vector3.Min(l, lo[t]);
            h = Vector3.Max(h, hi[t]);
            var c = (lo[t] + hi[t]) * 0.5f;
            cl = Vector3.Min(cl, c);
            ch = Vector3.Max(ch, c);
        }
        int b = 6 * node;
        (boxes[b], boxes[b + 1], boxes[b + 2], boxes[b + 3], boxes[b + 4], boxes[b + 5]) = (l.x, l.y, l.z, h.x, h.y, h.z);
        first[node] = from;
        count[node] = n;
        if (n <= 4) return;
        var wide = ch - cl;
        int axis = wide.x > wide.y ? wide.x > wide.z ? 0 : 2 : wide.y > wide.z ? 1 : 2;
        float w = Of(wide, axis), low = Of(cl, axis);
        if (w < 1e-6f) return;
        const int Bins = 12;
        Span<int> tally = stackalloc int[Bins];
        Span<Vector3> bl = stackalloc Vector3[Bins], bh = stackalloc Vector3[Bins];
        tally.Clear();
        for (int k = 0; k < Bins; k++) (bl[k], bh[k]) = (Vector3.one * float.MaxValue, Vector3.one * float.MinValue);
        int Bin(int t) => Math.Min(Bins - 1, (int)((Of(lo[t], axis) + Of(hi[t], axis)) * 0.5f * Bins / w - low * Bins / w));
        for (int i = from; i < from + n; i++)
        {
            int k = Math.Max(0, Bin(order[i]));
            tally[k]++;
            bl[k] = Vector3.Min(bl[k], lo[order[i]]);
            bh[k] = Vector3.Max(bh[k], hi[order[i]]);
        }
        Span<float> right = stackalloc float[Bins];
        Vector3 rl = Vector3.one * float.MaxValue, rh = Vector3.one * float.MinValue;
        int sum = 0;
        for (int k = Bins - 1; k > 0; k--)
        {
            rl = Vector3.Min(rl, bl[k]);
            rh = Vector3.Max(rh, bh[k]);
            sum += tally[k];
            right[k] = sum == 0 ? 0f : sum * Half(rh - rl);
        }
        rl = Vector3.one * float.MaxValue;
        rh = Vector3.one * float.MinValue;
        sum = 0;
        float least = float.MaxValue;
        int best = -1;
        for (int k = 0; k + 1 < Bins; k++)
        {
            rl = Vector3.Min(rl, bl[k]);
            rh = Vector3.Max(rh, bh[k]);
            sum += tally[k];
            if (sum == 0 || sum == n) continue;
            float cost = sum * Half(rh - rl) + right[k + 1];
            if (cost >= least) continue;
            least = cost;
            best = k;
        }
        if (best < 0) return;
        int i0 = from, i1 = from + n - 1;
        while (i0 <= i1)
        {
            if (Math.Max(0, Bin(order[i0])) <= best) i0++;
            else
            {
                (order[i0], order[i1]) = (order[i1], order[i0]);
                i1--;
            }
        }
        int left = System.Threading.Interlocked.Add(ref used, 2) - 2, m = i0 - from;
        first[node] = left;
        count[node] = 0;
        if (n > 20000) Parallel.Invoke(() => Split(left, from, m, order, lo, hi, depth + 1), () => Split(left + 1, i0, n - m, order, lo, hi, depth + 1));
        else
        {
            Split(left, from, m, order, lo, hi, depth + 1);
            Split(left + 1, i0, n - m, order, lo, hi, depth + 1);
        }
    }

    static float Half(Vector3 v) => v.x * v.y + v.y * v.z + v.z * v.x;
    static float Of(Vector3 v, int axis) => axis == 0 ? v.x : axis == 1 ? v.y : v.z;

    float Enters(int node, Vector3 o, Vector3 inv, float far)
    {
        int b = 6 * node;
        float x0 = (boxes[b] - o.x) * inv.x, x1 = (boxes[b + 3] - o.x) * inv.x, y0 = (boxes[b + 1] - o.y) * inv.y, y1 = (boxes[b + 4] - o.y) * inv.y, z0 = (boxes[b + 2] - o.z) * inv.z, z1 = (boxes[b + 5] - o.z) * inv.z;
        float near = MathF.Max(MathF.Max(MathF.Min(x0, x1), MathF.Min(y0, y1)), MathF.Max(MathF.Min(z0, z1), 0f)), end = MathF.Min(MathF.Min(MathF.Max(x0, x1), MathF.Max(y0, y1)), MathF.Min(MathF.Max(z0, z1), far));
        return near <= end ? near : float.MaxValue;
    }

    public int Hit(Vector3 o, Vector3 d, ref float far, bool any = false)
    {
        if (a.Length == 0) return -1;
        Vector3 inv = new(1f / (MathF.Abs(d.x) < 1e-9f ? 1e-9f : d.x), 1f / (MathF.Abs(d.y) < 1e-9f ? 1e-9f : d.y), 1f / (MathF.Abs(d.z) < 1e-9f ? 1e-9f : d.z));
        Span<int> wait = stackalloc int[128];
        int depth = 0, node = 0, hit = -1;
        if (Enters(0, o, inv, far) == float.MaxValue) return -1;
        while (true)
        {
            int n = count[node];
            if (n > 0)
            {
                for (int i = first[node]; i < first[node] + n; i++)
                {
                    Vector3 u = e1[i], v = e2[i];
                    float px = d.y * v.z - d.z * v.y, py = d.z * v.x - d.x * v.z, pz = d.x * v.y - d.y * v.x, det = u.x * px + u.y * py + u.z * pz;
                    if (MathF.Abs(det) < 1e-12f) continue;
                    float r = 1f / det, tx = o.x - a[i].x, ty = o.y - a[i].y, tz = o.z - a[i].z, s = (tx * px + ty * py + tz * pz) * r;
                    if (s < 0f || s > 1f) continue;
                    float qx = ty * u.z - tz * u.y, qy = tz * u.x - tx * u.z, qz = tx * u.y - ty * u.x, w = (d.x * qx + d.y * qy + d.z * qz) * r;
                    if (w < 0f || s + w > 1f) continue;
                    float t = (v.x * qx + v.y * qy + v.z * qz) * r;
                    if (t <= 1e-4f || t >= far) continue;
                    far = t;
                    hit = i;
                    if (any) return i;
                }
                if (depth == 0) return hit;
                node = wait[--depth];
                continue;
            }
            int l = first[node];
            float el = Enters(l, o, inv, far), er = Enters(l + 1, o, inv, far);
            if (el == float.MaxValue && er == float.MaxValue)
            {
                if (depth == 0) return hit;
                node = wait[--depth];
                continue;
            }
            if (el <= er)
            {
                if (er != float.MaxValue) wait[depth++] = l + 1;
                node = l;
            }
            else
            {
                if (el != float.MaxValue) wait[depth++] = l;
                node = l + 1;
            }
        }
    }
}
