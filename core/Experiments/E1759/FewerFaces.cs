// A shape with fewer triangles (#1759): the edge that costs least is drawn together again and again (Garland and Heckbert 1997, a quadric of every plane round a point), so flat sides give up their points first and the edges that make the outline last; none where a triangle would turn over or the skin would pinch.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class FewerFaces
{
    struct Planes
    {
        public double xx, xy, xz, xw, yy, yz, yw, zz, zw, ww;

        public static Planes Of(Vector3 n, float d, float much) => new() { xx = much * n.x * n.x, xy = much * n.x * n.y, xz = much * n.x * n.z, xw = much * n.x * d, yy = much * n.y * n.y, yz = much * n.y * n.z, yw = much * n.y * d, zz = much * n.z * n.z, zw = much * n.z * d, ww = much * d * d };

        public static Planes operator +(Planes a, Planes b) => new() { xx = a.xx + b.xx, xy = a.xy + b.xy, xz = a.xz + b.xz, xw = a.xw + b.xw, yy = a.yy + b.yy, yz = a.yz + b.yz, yw = a.yw + b.yw, zz = a.zz + b.zz, zw = a.zw + b.zw, ww = a.ww + b.ww };

        public double Off(Vector3 p) => xx * p.x * p.x + 2 * xy * p.x * p.y + 2 * xz * p.x * p.z + 2 * xw * p.x + yy * p.y * p.y + 2 * yz * p.y * p.z + 2 * yw * p.y + zz * p.z * p.z + 2 * zw * p.z + ww;

        public Vector3? Best()
        {
            double a = yy * zz - yz * yz, b = xz * yz - xy * zz, c = xy * yz - xz * yy, det = xx * a + xy * b + xz * c, most = xx + yy + zz;
            if (System.Math.Abs(det) < 1e-4 * most * most * most) return null;
            double e = xx * zz - xz * xz, f = xy * xz - xx * yz, g = xx * yy - xy * xy;
            return new Vector3((float)(-(a * xw + b * yw + c * zw) / det), (float)(-(b * xw + e * yw + f * zw) / det), (float)(-(c * xw + f * yw + g * zw) / det));
        }
    }

    public static (Vector3[] at, int[] tris) To(Vector3[] at, int[] tris, int most)
    {
        var p = (Vector3[])at.Clone();
        var t = (int[])tris.Clone();
        int m = t.Length / 3, left = m;
        var dead = new bool[m];
        var round = new List<int>[p.Length];
        var q = new Planes[p.Length];
        for (int k = 0; k < p.Length; k++) round[k] = new List<int>();
        for (int k = 0; k < m; k++)
        {
            var n = Vector3.Cross(p[t[3 * k + 1]] - p[t[3 * k]], p[t[3 * k + 2]] - p[t[3 * k]]);
            float area = n.magnitude;
            n = n.normalized;
            for (int c = 0; c < 3; c++)
            {
                round[t[3 * k + c]].Add(k);
                q[t[3 * k + c]] += Planes.Of(n, -Vector3.Dot(n, p[t[3 * k]]), area);
            }
        }
        var stamp = new int[p.Length];
        var queue = new PriorityQueue<(int a, int b, int at, Vector3 to), double>();
        void Offer(int a, int b)
        {
            var sum = q[a] + q[b];
            var middle = (p[a] + p[b]) * 0.5f;
            float wide = (p[a] - p[b]).magnitude;
            Vector3 to = middle;
            double least = sum.Off(middle);
            foreach (var other in new[] { sum.Best(), p[a], p[b] })
                if (other is { } o && (o - middle).magnitude < wide * 1.2f && sum.Off(o) is var off && off < least) (to, least) = (o, off);
            queue.Enqueue((a, b, stamp[a] + stamp[b], to), System.Math.Max(0, least) + 1e-7 * wide);
        }
        IEnumerable<int> Beside(int v) => round[v].Where(k => !dead[k]).SelectMany(k => new[] { t[3 * k], t[3 * k + 1], t[3 * k + 2] }).Where(u => u != v).Distinct();
        for (int v = 0; v < p.Length; v++) foreach (int u in Beside(v)) if (u > v) Offer(v, u);
        float slack = 0.25f;
        bool Turns(int v, int other, Vector3 to)
        {
            foreach (int k in round[v])
            {
                if (dead[k] || t[3 * k] == other || t[3 * k + 1] == other || t[3 * k + 2] == other) continue;
                Vector3 a = p[t[3 * k]], b = p[t[3 * k + 1]], c = p[t[3 * k + 2]], was = Vector3.Cross(b - a, c - a);
                if (t[3 * k] == v) a = to;
                else if (t[3 * k + 1] == v) b = to;
                else c = to;
                var now = Vector3.Cross(b - a, c - a);
                if (was.sqrMagnitude > 1e-9f && Vector3.Dot(was.normalized, now.normalized) < slack) return true;
            }
            return false;
        }
        while (left > most)
        {
            if (!queue.TryDequeue(out var e, out _))
            {
                if (slack < -0.5f) break;
                slack -= 0.4f;
                for (int v = 0; v < p.Length; v++) if (stamp[v] >= 0) foreach (int u in Beside(v).ToList()) if (u > v) Offer(v, u);
                continue;
            }
            var (a, b, when, to) = e;
            if (stamp[a] < 0 || stamp[b] < 0 || stamp[a] + stamp[b] != when) continue;
            if (Beside(a).Intersect(Beside(b)).Count() > 2 || Turns(a, b, to) || Turns(b, a, to)) continue;
            foreach (int k in round[b])
            {
                if (dead[k]) continue;
                bool both = t[3 * k] == a || t[3 * k + 1] == a || t[3 * k + 2] == a;
                if (both)
                {
                    dead[k] = true;
                    left--;
                    continue;
                }
                for (int c = 0; c < 3; c++) if (t[3 * k + c] == b) t[3 * k + c] = a;
                round[a].Add(k);
            }
            round[a].RemoveAll(k => dead[k]);
            p[a] = to;
            q[a] += q[b];
            stamp[b] = int.MinValue / 4;
            stamp[a] += 100000;
            foreach (int u in Beside(a).ToList()) Offer(a, u);
        }
        var place = new Dictionary<int, int>();
        var kept = new List<Vector3>();
        var final = new List<int>();
        for (int k = 0; k < 3 * m; k++)
        {
            if (dead[k / 3]) continue;
            if (!place.TryGetValue(t[k], out int v))
            {
                place[t[k]] = v = kept.Count;
                kept.Add(p[t[k]]);
            }
            final.Add(v);
        }
        return (kept.ToArray(), final.ToArray());
    }
}
