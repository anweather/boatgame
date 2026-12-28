using System.Collections.Generic;
using UnityEngine;

// The city under the sea's collision shapes as Unity gets them (DeepReady.metAt, metFaces, brief 361), asked with no Unity: how near a triangle lies to a place, and whether a line goes through one.
public sealed class DeepTriangles
{
    const float Cell = 1f;
    readonly List<Vector3> a = new(), b = new(), c = new();
    readonly Dictionary<(int, int, int), List<int>> by = new();

    public int Count => a.Count;

    public DeepTriangles(DeepOpened opened)
    {
        foreach (var p in opened.pieces)
        {
            if (p.metAt == null) continue;
            for (int i = 0; i + 2 < p.metFaces.Length; i += 3) Add(p.metAt[p.metFaces[i]], p.metAt[p.metFaces[i + 1]], p.metAt[p.metFaces[i + 2]]);
        }
    }

    static int On(float v) => Mathf.FloorToInt(v / Cell);

    void Add(Vector3 p, Vector3 q, Vector3 r)
    {
        if (Vector3.Cross(q - p, r - p).sqrMagnitude < 1e-12f) return;
        int n = a.Count;
        a.Add(p);
        b.Add(q);
        c.Add(r);
        Vector3 lo = Vector3.Min(p, Vector3.Min(q, r)), hi = Vector3.Max(p, Vector3.Max(q, r));
        for (int z = On(lo.z); z <= On(hi.z); z++)
            for (int y = On(lo.y); y <= On(hi.y); y++)
                for (int x = On(lo.x); x <= On(hi.x); x++)
                {
                    if (!by.TryGetValue((x, y, z), out var list)) by[(x, y, z)] = list = new List<int>();
                    list.Add(n);
                }
    }

    public float Off(Vector3 p, float most)
    {
        float best = most * most;
        for (int z = On(p.z - most); z <= On(p.z + most); z++)
            for (int y = On(p.y - most); y <= On(p.y + most); y++)
                for (int x = On(p.x - most); x <= On(p.x + most); x++)
                    if (by.TryGetValue((x, y, z), out var list))
                        foreach (int i in list) best = Mathf.Min(best, (Nearest(i, p) - p).sqrMagnitude);
        return Mathf.Sqrt(best);
    }

    Vector3 Nearest(int i, Vector3 p)
    {
        Vector3 ab = b[i] - a[i], ac = c[i] - a[i], ap = p - a[i];
        float d1 = Vector3.Dot(ab, ap), d2 = Vector3.Dot(ac, ap);
        if (d1 <= 0f && d2 <= 0f) return a[i];
        var bp = p - b[i];
        float d3 = Vector3.Dot(ab, bp), d4 = Vector3.Dot(ac, bp);
        if (d3 >= 0f && d4 <= d3) return b[i];
        float vc = d1 * d4 - d3 * d2;
        if (vc <= 0f && d1 >= 0f && d3 <= 0f) return a[i] + ab * (d1 / (d1 - d3));
        var cp = p - c[i];
        float d5 = Vector3.Dot(ab, cp), d6 = Vector3.Dot(ac, cp);
        if (d6 >= 0f && d5 <= d6) return c[i];
        float vb = d5 * d2 - d1 * d6;
        if (vb <= 0f && d2 >= 0f && d6 <= 0f) return a[i] + ac * (d2 / (d2 - d6));
        float va = d3 * d6 - d5 * d4;
        if (va <= 0f && d4 - d3 >= 0f && d5 - d6 >= 0f) return b[i] + (c[i] - b[i]) * ((d4 - d3) / (d4 - d3 + d5 - d6));
        float k = 1f / (va + vb + vc);
        return a[i] + ab * (vb * k) + ac * (vc * k);
    }

    public bool Crossed(Vector3 from, Vector3 to, out float at)
    {
        var way = to - from;
        float long_ = way.magnitude;
        at = float.MaxValue;
        for (float s = 0f; s <= long_ + Cell * 0.5f; s += Cell * 0.5f)
        {
            var p = from + way * (Mathf.Min(s, long_) / long_);
            for (int k = 0; k < 27; k++)
                if (by.TryGetValue((On(p.x) + k % 3 - 1, On(p.y) + k / 3 % 3 - 1, On(p.z) + k / 9 - 1), out var list))
                    foreach (int i in list) at = Mathf.Min(at, Met(i, from, way / long_, long_));
            if (at < s) return true;
        }
        return at <= long_;
    }

    float Met(int i, Vector3 from, Vector3 way, float most)
    {
        Vector3 ab = b[i] - a[i], ac = c[i] - a[i], h = Vector3.Cross(way, ac);
        float d = Vector3.Dot(ab, h);
        if (Mathf.Abs(d) < 1e-9f) return float.MaxValue;
        var s = from - a[i];
        float u = Vector3.Dot(s, h) / d;
        var q = Vector3.Cross(s, ab);
        float v = Vector3.Dot(way, q) / d, t = Vector3.Dot(ac, q) / d;
        return u >= 0f && v >= 0f && u + v <= 1f && t >= 0f && t <= most ? t : float.MaxValue;
    }
}
