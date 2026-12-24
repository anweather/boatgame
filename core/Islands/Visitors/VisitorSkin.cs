// What a visitor's body meets (brief 436): a city's solid triangles in boxes of a metre, asked for those near an upright capsule, how deep it is in the worst of them, which way is out and how steep that one is; and whether a line meets any.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class VisitorSkin
{
    const float Box = 1f;
    readonly Vector3[] a, b, c, face, least, most;
    readonly int[] first, held;
    readonly Vector3 lo;
    readonly int nx, ny, nz;

    public int Many => a.Length;
    public Vector3 Lo => lo;
    public Vector3 Hi => lo + new Vector3(nx, ny, nz) * Box;

    public VisitorSkin(List<Vector3> corners, float under)
    {
        var (pa, pb, pc) = (new List<Vector3>(), new List<Vector3>(), new List<Vector3>());
        Vector3 low = Vector3.one * float.MaxValue, high = Vector3.one * float.MinValue;
        for (int i = 0; i + 2 < corners.Count; i += 3)
        {
            Vector3 p = corners[i], q = corners[i + 1], r = corners[i + 2];
            if (Mathf.Max(p.y, Mathf.Max(q.y, r.y)) < under || Vector3.Cross(q - p, r - p).sqrMagnitude < 1e-14f) continue;
            pa.Add(p);
            pb.Add(q);
            pc.Add(r);
            low = Vector3.Min(low, Vector3.Min(p, Vector3.Min(q, r)));
            high = Vector3.Max(high, Vector3.Max(p, Vector3.Max(q, r)));
        }
        (a, b, c) = (pa.ToArray(), pb.ToArray(), pc.ToArray());
        face = new Vector3[a.Length];
        (least, most) = (new Vector3[a.Length], new Vector3[a.Length]);
        for (int i = 0; i < a.Length; i++) (least[i], most[i]) = (Vector3.Min(a[i], Vector3.Min(b[i], c[i])), Vector3.Max(a[i], Vector3.Max(b[i], c[i])));
        for (int i = 0; i < a.Length; i++) face[i] = Vector3.Cross((b[i] - a[i]) * 100f, (c[i] - a[i]) * 100f).normalized;
        low.y = Mathf.Max(low.y, under - 1f);
        lo = low - Vector3.one * Box;
        (nx, ny, nz) = (At(high.x - lo.x) + 2, At(high.y - lo.y) + 2, At(high.z - lo.z) + 2);
        first = new int[nx * ny * nz + 1];
        for (int t = 0; t < a.Length; t++) Boxed(t, true);
        for (int i = 1; i < first.Length; i++) first[i] += first[i - 1];
        held = new int[first[^1]];
        for (int t = a.Length - 1; t >= 0; t--) Boxed(t, false);
    }

    static int At(float v) => (int)Math.Floor(v / Box);

    static int Kept(int v, int n) => Math.Clamp(v, 0, n - 1);

    void Boxed(int t, bool counts)
    {
        Vector3 l = least[t] - lo, h = most[t] - lo;
        for (int x = Kept(At(l.x), nx); x <= Kept(At(h.x), nx); x++)
            for (int y = Kept(At(l.y), ny); y <= Kept(At(h.y), ny); y++)
                for (int z = Kept(At(l.z), nz); z <= Kept(At(h.z), nz); z++)
                {
                    int k = (x * ny + y) * nz + z;
                    if (counts) first[k]++;
                    else held[--first[k]] = t;
                }
    }

    public sealed class Near
    {
        readonly VisitorSkin of;
        readonly List<int> all = new();
        [ThreadStatic] static int[] had;
        [ThreadStatic] static int now;
        Vector3 from = Vector3.one, to;

        public float deep;
        public Vector3 outward, touched, side;

        public Near(VisitorSkin of) => this.of = of;

        void Gather(Vector3 l, Vector3 h)
        {
            if (l.x >= from.x && l.y >= from.y && l.z >= from.z && h.x <= to.x && h.y <= to.y && h.z <= to.z) return;
            (from, to) = (l - Vector3.one * 0.6f, h + Vector3.one * 0.6f);
            all.Clear();
            if (had == null || had.Length < of.a.Length) (had, now) = (new int[of.a.Length], 0);
            now++;
            Vector3 p = from - of.lo, q = to - of.lo;
            for (int x = Math.Max(0, At(p.x)); x <= Math.Min(of.nx - 1, At(q.x)); x++)
                for (int y = Math.Max(0, At(p.y)); y <= Math.Min(of.ny - 1, At(q.y)); y++)
                    for (int z = Math.Max(0, At(p.z)); z <= Math.Min(of.nz - 1, At(q.z)); z++)
                    {
                        int k = (x * of.ny + y) * of.nz + z;
                        for (int i = of.first[k]; i < of.first[k + 1]; i++)
                        {
                            int t = of.held[i];
                            if (had[t] == now) continue;
                            had[t] = now;
                            Vector3 l1 = of.least[t], h1 = of.most[t];
                            if (l1.x > to.x || l1.y > to.y || l1.z > to.z || h1.x < from.x || h1.y < from.y || h1.z < from.z) continue;
                            all.Add(t);
                        }
                    }
        }

        public bool Meets(Vector3 low, float high, float round)
        {
            Gather(low - Vector3.one * round, low + new Vector3(round, high + round, round));
            deep = 0f;
            Vector3 top = low + Vector3.up * high;
            foreach (int t in all)
            {
                Vector3 l = of.least[t], h = of.most[t];
                if (l.x > low.x + round || h.x < low.x - round || l.z > low.z + round || h.z < low.z - round || l.y > top.y + round || h.y < low.y - round) continue;
                Vector3 p = of.a[t], q = of.b[t], r = of.c[t], n = of.face[t];
                float d0 = Vector3.Dot(n, low - p), d1 = Vector3.Dot(n, top - p);
                if (d0 > round - deep && d1 > round - deep || d0 < deep - round && d1 < deep - round) continue;
                if (d0 * d1 < 0f)
                {
                    var x = Vector3.Lerp(low, top, d0 / (d0 - d1));
                    if ((Closest(x, p, q, r) - x).sqrMagnitude < 1e-8f)
                    {
                        float flat = new Vector2(n.x, n.z).magnitude;
                        deep = round;
                        side = n;
                        touched = x;
                        outward = flat > 0.3f ? new Vector3(n.x, 0f, n.z) / flat : Mathf.Abs(d0) < Mathf.Abs(d1) ? Vector3.up : Vector3.down;
                        continue;
                    }
                }
                Said(low, Closest(low, p, q, r), round, n);
                Said(top, Closest(top, p, q, r), round, n);
                Edge(low, high, p, q, round, n);
                Edge(low, high, q, r, round, n);
                Edge(low, high, r, p, round, n);
            }
            return deep > 0f;
        }

        void Edge(Vector3 low, float high, Vector3 p, Vector3 q, float round, Vector3 n)
        {
            float ex = q.x - p.x, ez = q.z - p.z, along = ex * ex + ez * ez;
            if (along < 1e-10f) return;
            float u = Mathf.Clamp01(((low.x - p.x) * ex + (low.z - p.z) * ez) / along);
            var on = p + (q - p) * u;
            if (on.y <= low.y || on.y >= low.y + high) return;
            Said(new Vector3(low.x, on.y, low.z), on, round, n);
        }

        void Said(Vector3 from, Vector3 on, float round, Vector3 n)
        {
            var d = from - on;
            float far = d.magnitude, into = round - far;
            if (into <= deep) return;
            deep = into;
            touched = on;
            side = n;
            outward = far > 1e-5f ? d / far : n;
        }

        public bool Crosses(Vector3 from, Vector3 to)
        {
            Gather(Vector3.Min(from, to), Vector3.Max(from, to));
            foreach (int t in all)
            {
                float d0 = Vector3.Dot(of.face[t], from - of.a[t]), d1 = Vector3.Dot(of.face[t], to - of.a[t]);
                if (d0 * d1 >= 0f) continue;
                var x = Vector3.Lerp(from, to, d0 / (d0 - d1));
                if ((Closest(x, of.a[t], of.b[t], of.c[t]) - x).sqrMagnitude < 1e-7f) return true;
            }
            return false;
        }

        public float Floor(Vector3 from, float far)
        {
            for (float d = 0f; d < far; d += 1f)
            {
                float best = float.MaxValue;
                Vector3 p = from + Vector3.down * d, e = from + Vector3.down * Mathf.Min(far, d + 1f);
                Gather(e, p);
                foreach (int t in all)
                {
                    float d0 = Vector3.Dot(of.face[t], p - of.a[t]), d1 = Vector3.Dot(of.face[t], e - of.a[t]);
                    if (d0 * d1 > 0f || d0 == d1) continue;
                    float k = d0 / (d0 - d1);
                    var x = Vector3.Lerp(p, e, k);
                    if (k * (p.y - e.y) < best && (Closest(x, of.a[t], of.b[t], of.c[t]) - x).sqrMagnitude < 1e-7f) best = k * (p.y - e.y);
                }
                if (best < float.MaxValue) return d + best;
            }
            return float.PositiveInfinity;
        }
    }

    static Vector3 Closest(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 ab = b - a, ac = c - a, ap = p - a;
        float d1 = Vector3.Dot(ab, ap), d2 = Vector3.Dot(ac, ap);
        if (d1 <= 0f && d2 <= 0f) return a;
        var bp = p - b;
        float d3 = Vector3.Dot(ab, bp), d4 = Vector3.Dot(ac, bp);
        if (d3 >= 0f && d4 <= d3) return b;
        float vc = d1 * d4 - d3 * d2;
        if (vc <= 0f && d1 >= 0f && d3 <= 0f) return a + ab * (d1 / (d1 - d3));
        var cp = p - c;
        float d5 = Vector3.Dot(ab, cp), d6 = Vector3.Dot(ac, cp);
        if (d6 >= 0f && d5 <= d6) return c;
        float vb = d5 * d2 - d1 * d6;
        if (vb <= 0f && d2 >= 0f && d6 <= 0f) return a + ac * (d2 / (d2 - d6));
        float va = d3 * d6 - d5 * d4;
        if (va <= 0f && d4 - d3 >= 0f && d5 - d6 >= 0f) return b + (c - b) * ((d4 - d3) / (d4 - d3 + (d5 - d6)));
        float s = 1f / (va + vb + vc);
        return a + ab * (vb * s) + ac * (vc * s);
    }
}
