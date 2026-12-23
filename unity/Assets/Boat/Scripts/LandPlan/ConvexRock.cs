// A convex block of rock (#1661): its flat faces as rings of points, each face with the crack it lies on, cut in two by a plane with both halves closed again; its volume, middle and spread for a body that falls. Every block, piece and scar of the experiment is one of these, so all of them are flat where a crack was flat.
using System.Collections.Generic;
using UnityEngine;

public readonly struct RockCut
{
    public readonly Vector3 n;
    public readonly float d;

    public RockCut(Vector3 n, float d)
    {
        this.n = n;
        this.d = d;
    }

    public static RockCut Through(Vector3 n, Vector3 p) => new(n, Vector3.Dot(n, p));
    public float Over(Vector3 p) => n.x * p.x + n.y * p.y + n.z * p.z - d;
    public RockCut Turned => new(-n, -d);
}

public sealed class ConvexRock
{
    const float Near = 1e-4f;

    public readonly List<Vector3[]> rings = new();
    public readonly List<RockCut> cuts = new();

    public static ConvexRock Box(Vector3 lo, Vector3 hi)
    {
        var b = new ConvexRock();
        Vector3 C(int k) => new((k & 1) != 0 ? hi.x : lo.x, (k & 2) != 0 ? hi.y : lo.y, (k & 4) != 0 ? hi.z : lo.z);
        void Face(Vector3 n, int a, int c, int d, int e)
        {
            b.rings.Add(new[] { C(a), C(c), C(d), C(e) });
            b.cuts.Add(RockCut.Through(n, C(a)));
        }
        Face(Vector3.left, 0, 4, 6, 2);
        Face(Vector3.right, 1, 3, 7, 5);
        Face(Vector3.down, 0, 1, 5, 4);
        Face(Vector3.up, 2, 6, 7, 3);
        Face(Vector3.back, 0, 2, 3, 1);
        Face(Vector3.forward, 4, 5, 7, 6);
        return b;
    }

    public void Reach(Vector3 n, out float lo, out float hi)
    {
        lo = float.MaxValue;
        hi = float.MinValue;
        foreach (var r in rings)
            foreach (var p in r)
            {
                float v = Vector3.Dot(n, p);
                if (v < lo) lo = v;
                if (v > hi) hi = v;
            }
    }

    public ConvexRock Under(RockCut c)
    {
        Reach(c.n, out float lo, out float hi);
        if (hi <= c.d + Near) return this;
        if (lo >= c.d - Near) return null;
        var kept = new ConvexRock();
        var open = new List<Vector3>();
        var ring = new List<Vector3>();
        for (int f = 0; f < rings.Count; f++)
        {
            var r = rings[f];
            ring.Clear();
            for (int i = 0; i < r.Length; i++)
            {
                Vector3 a = r[i], b = r[(i + 1) % r.Length];
                float u = c.Over(a), v = c.Over(b);
                if (u <= Near) ring.Add(a);
                if (Mathf.Abs(u) <= Near) open.Add(a);
                if ((u > Near && v < -Near) || (u < -Near && v > Near))
                {
                    var at = a.x < b.x || (a.x == b.x && a.y < b.y) || (a.x == b.x && a.y == b.y && a.z < b.z) ? a + (b - a) * (u / (u - v)) : b + (a - b) * (v / (v - u));
                    ring.Add(at);
                    open.Add(at);
                }
            }
            if (ring.Count < 3) continue;
            kept.rings.Add(ring.ToArray());
            kept.cuts.Add(cuts[f]);
        }
        var cap = Ringed(open, c.n);
        if (cap == null) return kept.rings.Count >= 4 ? kept : null;
        kept.rings.Add(cap);
        kept.cuts.Add(c);
        return kept;
    }

    static Vector3[] Ringed(List<Vector3> all, Vector3 n)
    {
        var some = new List<Vector3>();
        foreach (var p in all)
        {
            bool had = false;
            foreach (var q in some)
                if ((p - q).sqrMagnitude < 4f * Near * Near) had = true;
            if (!had) some.Add(p);
        }
        if (some.Count < 3) return null;
        var middle = Vector3.zero;
        foreach (var p in some) middle += p;
        middle /= some.Count;
        Vector3 u = (some[0] - middle).normalized, v = Vector3.Cross(n, u);
        some.Sort((a, b) => Mathf.Atan2(Vector3.Dot(a - middle, v), Vector3.Dot(a - middle, u)).CompareTo(Mathf.Atan2(Vector3.Dot(b - middle, v), Vector3.Dot(b - middle, u))));
        return some.ToArray();
    }

    public float Volume(out Vector3 middle)
    {
        var o = rings[0][0];
        float sum = 0f;
        middle = Vector3.zero;
        for (int f = 0; f < rings.Count; f++)
        {
            var r = rings[f];
            for (int i = 1; i + 1 < r.Length; i++)
            {
                Vector3 a = r[0] - o, b = r[i] - o, c = r[i + 1] - o;
                float v = Mathf.Abs(Vector3.Dot(a, Vector3.Cross(b, c))) / 6f;
                sum += v;
                middle += (a + b + c) * (v * 0.25f);
            }
        }
        middle = sum > 0f ? o + middle / sum : o;
        return sum;
    }

    public static float Area(Vector3[] r)
    {
        var s = Vector3.zero;
        for (int i = 1; i + 1 < r.Length; i++) s += Vector3.Cross(r[i] - r[0], r[i + 1] - r[0]);
        return 0.5f * s.magnitude;
    }

    public void Bounds(out Vector3 lo, out Vector3 hi)
    {
        lo = Vector3.one * float.MaxValue;
        hi = Vector3.one * float.MinValue;
        foreach (var r in rings)
            foreach (var p in r)
            {
                lo = Vector3.Min(lo, p);
                hi = Vector3.Max(hi, p);
            }
    }

    public List<Vector3> Corners()
    {
        var some = new List<Vector3>();
        foreach (var r in rings)
            foreach (var p in r)
            {
                bool had = false;
                foreach (var q in some)
                    if ((p - q).sqrMagnitude < 1e-5f) had = true;
                if (!had) some.Add(p);
            }
        return some;
    }
}
