using System;
using System.Collections.Generic;
using UnityEngine;

// Fewer triangles for the same shape: edges drawn together to a point, the least error first (the sum of squared distances to the planes that met there, Garland and Heckbert's), until the next would move the surface farther than it may. How far is a share of the size of the piece it lies on, held between a least and a most, so a pebble keeps its shape beside a roof; the lines where two looks meet, or an open edge, hold as planes of their own; no face may turn over. A sheet seen from both sides (its two faces lying back to back) has its edge kept as an open one's is.
public sealed class Thinner
{
    readonly List<Vector3> at;
    readonly int[] tri, look;
    readonly byte[] kind;
    readonly bool[] gone;
    readonly List<int>[] round;
    readonly double[] q;
    readonly double[] weight, reach;
    readonly int[] made;
    readonly PriorityQueue<(int a, int b, int stamp, Vector3 to), double> open = new();
    const int Each = 10;
    const double EdgeHeld = 3.0, Tidy = 0.0004;
    const float MostTurned = 0.35f, Folded = -0.96f;

    Thinner(Soup s, float share, float least, float most)
    {
        at = new List<Vector3>(s.corners);
        tri = s.triangles.ToArray();
        look = s.looks.ToArray();
        kind = s.kinds.ToArray();
        gone = new bool[look.Length];
        round = new List<int>[at.Count];
        q = new double[at.Count * Each];
        weight = new double[at.Count];
        reach = new double[at.Count];
        made = new int[at.Count];
        var piece = s.Pieces(out var sizes);
        for (int i = 0; i < at.Count; i++)
        {
            round[i] = new List<int>(6);
            reach[i] = Math.Clamp(sizes[piece[i]] * share, Math.Min(least, most), most);
        }
        var facing = new Vector3[look.Length];
        for (int t = 0; t < look.Length; t++)
        {
            Vector3 a = at[tri[t * 3]], b = at[tri[t * 3 + 1]], c = at[tri[t * 3 + 2]], n = Vector3.Cross(b - a, c - a);
            float area = n.magnitude;
            for (int k = 0; k < 3; k++) round[tri[t * 3 + k]].Add(t);
            if (area < 1e-12f) continue;
            n /= area;
            facing[t] = n;
            for (int k = 0; k < 3; k++) Plane(tri[t * 3 + k], n, a, area * 0.5);
        }
        for (int t = 0; t < look.Length; t++)
            for (int k = 0; k < 3; k++)
            {
                int a = tri[t * 3 + k], b = tri[t * 3 + (k + 1) % 3], beside = 0;
                bool alike = true;
                foreach (int o in round[a])
                {
                    if (o == t || !Holds(o, b)) continue;
                    if (Vector3.Dot(facing[o], facing[t]) < Folded) continue;
                    beside++;
                    alike &= look[o] == look[t] && kind[o] == kind[t];
                }
                if (beside == 1 && alike) continue;
                Vector3 along = at[b] - at[a], n = Vector3.Cross(at[tri[t * 3 + 1]] - at[tri[t * 3]], at[tri[t * 3 + 2]] - at[tri[t * 3]]).normalized, held = Vector3.Cross(along, n).normalized;
                double much = along.sqrMagnitude * EdgeHeld;
                Plane(a, held, at[a], much);
                Plane(b, held, at[a], much);
            }
        for (int t = 0; t < look.Length; t++)
            for (int k = 0; k < 3; k++)
            {
                int a = tri[t * 3 + k], b = tri[t * 3 + (k + 1) % 3];
                if (a < b || !Paired(t, a, b)) Offer(a, b);
            }
    }

    bool Paired(int t, int a, int b)
    {
        foreach (int o in round[a])
            if (o != t && !gone[o] && Holds(o, b)) return true;
        return false;
    }

    bool Holds(int t, int v) => tri[t * 3] == v || tri[t * 3 + 1] == v || tri[t * 3 + 2] == v;

    void Plane(int v, Vector3 n, Vector3 on, double much)
    {
        double a = n.x, b = n.y, c = n.z, d = -Vector3.Dot(n, on);
        int i = v * Each;
        q[i] += much * a * a;
        q[i + 1] += much * a * b;
        q[i + 2] += much * a * c;
        q[i + 3] += much * a * d;
        q[i + 4] += much * b * b;
        q[i + 5] += much * b * c;
        q[i + 6] += much * b * d;
        q[i + 7] += much * c * c;
        q[i + 8] += much * c * d;
        q[i + 9] += much * d * d;
        weight[v] += much;
    }

    double Off(int a, int b, Vector3 p)
    {
        int i = a * Each, j = b * Each;
        double x = p.x, y = p.y, z = p.z;
        double S(int k) => q[i + k] + q[j + k];
        double e = S(0) * x * x + 2 * S(1) * x * y + 2 * S(2) * x * z + 2 * S(3) * x + S(4) * y * y + 2 * S(5) * y * z + 2 * S(6) * y + S(7) * z * z + 2 * S(8) * z + S(9);
        return Math.Max(0, e) / Math.Max(weight[a] + weight[b], 1e-12);
    }

    bool Best(int a, int b, out Vector3 p)
    {
        int i = a * Each, j = b * Each;
        double S(int k) => q[i + k] + q[j + k];
        double m00 = S(0), m01 = S(1), m02 = S(2), m11 = S(4), m12 = S(5), m22 = S(7), v0 = -S(3), v1 = -S(6), v2 = -S(8);
        double c0 = m11 * m22 - m12 * m12, c1 = m02 * m12 - m01 * m22, c2 = m01 * m12 - m02 * m11, det = m00 * c0 + m01 * c1 + m02 * c2, scale = (m00 + m11 + m22) / 3;
        p = default;
        if (Math.Abs(det) < 1e-3 * scale * scale * scale) return false;
        double x = (v0 * c0 + v1 * c1 + v2 * c2) / det;
        double y = (v0 * c1 + v1 * (m00 * m22 - m02 * m02) + v2 * (m01 * m02 - m00 * m12)) / det;
        double z = (v0 * c2 + v1 * (m01 * m02 - m00 * m12) + v2 * (m00 * m11 - m01 * m01)) / det;
        p = new Vector3((float)x, (float)y, (float)z);
        return (p - (at[a] + at[b]) * 0.5f).sqrMagnitude < (at[a] - at[b]).sqrMagnitude;
    }

    void Offer(int a, int b)
    {
        Vector3 to = at[a];
        double off = Off(a, b, to), other = Off(a, b, at[b]), long_ = (at[a] - at[b]).sqrMagnitude;
        if (other < off) (off, to) = (other, at[b]);
        var middle = (at[a] + at[b]) * 0.5f;
        other = Off(a, b, middle);
        if (other <= off) (off, to) = (other, middle);
        if (Best(a, b, out var p))
        {
            other = Off(a, b, p);
            if (other < off) (off, to) = (other, p);
        }
        double may = Math.Min(reach[a], reach[b]), cost = (off + Tidy * Tidy * long_) / (may * may);
        if (off <= may * may) open.Enqueue((a, b, made[a] + made[b], to), cost);
    }

    bool Turns(int v, int other, Vector3 to)
    {
        foreach (int t in round[v])
        {
            if (gone[t] || Holds(t, other)) continue;
            int k = tri[t * 3] == v ? 0 : tri[t * 3 + 1] == v ? 1 : 2;
            Vector3 b = at[tri[t * 3 + (k + 1) % 3]], c = at[tri[t * 3 + (k + 2) % 3]];
            Vector3 was = Vector3.Cross(b - at[v], c - at[v]), now = Vector3.Cross(b - to, c - to);
            float m = now.magnitude;
            if (m < 1e-10f || Vector3.Dot(was.normalized, now / m) < MostTurned) return true;
            if (m < 0.02f * Mathf.Max((b - to).sqrMagnitude, Mathf.Max((c - to).sqrMagnitude, (b - c).sqrMagnitude)) && m < was.magnitude * 0.5f) return true;
        }
        return false;
    }

    int Shared(int a, int b, out int both)
    {
        var near = new HashSet<int>();
        both = 0;
        foreach (int t in round[a])
        {
            if (gone[t]) continue;
            if (Holds(t, b)) both++;
            for (int k = 0; k < 3; k++) near.Add(tri[t * 3 + k]);
        }
        int n = 0;
        var seen = new HashSet<int>();
        foreach (int t in round[b])
        {
            if (gone[t]) continue;
            for (int k = 0; k < 3; k++)
            {
                int v = tri[t * 3 + k];
                if (v != a && v != b && near.Contains(v) && seen.Add(v)) n++;
            }
        }
        return n;
    }

    void Run()
    {
        while (open.TryDequeue(out var e, out _))
        {
            var (a, b, stamp, to) = e;
            if (made[a] < 0 || made[b] < 0 || stamp != made[a] + made[b]) continue;
            if (Shared(a, b, out int both) > both || both == 0) continue;
            if (Turns(a, b, to) || Turns(b, a, to)) continue;
            at[a] = to;
            for (int k = 0; k < Each; k++) q[a * Each + k] += q[b * Each + k];
            weight[a] += weight[b];
            reach[a] = Math.Min(reach[a], reach[b]);
            foreach (int t in round[b])
            {
                if (gone[t]) continue;
                if (Holds(t, a))
                {
                    gone[t] = true;
                    continue;
                }
                for (int k = 0; k < 3; k++) if (tri[t * 3 + k] == b) tri[t * 3 + k] = a;
                round[a].Add(t);
            }
            round[a].RemoveAll(t => gone[t]);
            made[a] += 1 + made[b];
            made[b] = int.MinValue / 2;
            var next = new HashSet<int>();
            foreach (int t in round[a])
                for (int k = 0; k < 3; k++) if (tri[t * 3 + k] != a) next.Add(tri[t * 3 + k]);
            foreach (int o in next) Offer(a, o);
        }
    }

    public static Soup Thinned(Soup s, float share, float least, float most)
    {
        if (s.Triangles < 3) return s;
        var t = new Thinner(s, share, least, most);
        t.Run();
        var made = new Soup();
        for (int i = 0; i < t.look.Length; i++)
            if (!t.gone[i]) made.Add(t.at[t.tri[i * 3]], t.at[t.tri[i * 3 + 1]], t.at[t.tri[i * 3 + 2]], t.look[i], t.kind[i]);
        return made;
    }
}
