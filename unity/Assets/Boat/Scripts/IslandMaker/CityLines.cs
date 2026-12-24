using System.Collections.Generic;
using UnityEngine;

// The plain sums on a line on the ground that a city's makers share: square to it, its middle, the place so far along it, the line beside it, and how far a place is from a piece of it.
public static class CityLines
{
    internal static Vector2 Perp(Vector2 v) => new Vector2(-v.y, v.x);

    internal static List<Vector2> Offset(Way way, float by)
    {
        var line = new List<Vector2>();
        var p = way.points;
        for (int k = 0; k < p.Count; k++)
        {
            var a = new Vector2(p[Mathf.Max(0, k - 1)].x, p[Mathf.Max(0, k - 1)].z);
            var b = new Vector2(p[Mathf.Min(p.Count - 1, k + 1)].x, p[Mathf.Min(p.Count - 1, k + 1)].z);
            var along = (b - a).sqrMagnitude > 1e-6f ? (b - a).normalized : Vector2.up;
            line.Add(new Vector2(p[k].x, p[k].z) + Perp(along) * by);
        }
        return line;
    }

    public static Vector2 Along(Way way, float at, out Vector2 dir)
    {
        float walked = 0f;
        var p = way.points;
        dir = Vector2.up;
        for (int k = 1; k < p.Count; k++)
        {
            var a = new Vector2(p[k - 1].x, p[k - 1].z);
            var b = new Vector2(p[k].x, p[k].z);
            float len = (b - a).magnitude;
            if (len < 1e-4f) continue;
            dir = (b - a) / len;
            if (walked + len >= at) return a + dir * (at - walked);
            walked += len;
        }
        return new Vector2(p[p.Count - 1].x, p[p.Count - 1].z);
    }

    public static Vector2 Mid(CityStreet s)
    {
        var p = s.way.points[s.way.points.Count / 2];
        return new Vector2(p.x, p.z);
    }

    public static bool Cross(Vector2 a, Vector2 b, Vector2 p, Vector2 q, out Vector2 at)
    {
        at = default;
        var r = b - a;
        var s = q - p;
        float den = r.x * s.y - r.y * s.x;
        if (Mathf.Abs(den) < 1e-6f) return false;
        float t = ((p.x - a.x) * s.y - (p.y - a.y) * s.x) / den;
        float u = ((p.x - a.x) * r.y - (p.y - a.y) * r.x) / den;
        if (t < 0f || t > 1f || u < 0f || u > 1f) return false;
        at = a + r * t;
        return true;
    }

    public static float Segment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
        return (a + ab * t - p).magnitude;
    }

    public static bool Within(List<Vector2> ring, Vector2 p)
    {
        bool odd = false;
        for (int i = 0, j = ring.Count - 1; i < ring.Count; j = i++)
            if ((ring[i].y > p.y) != (ring[j].y > p.y) && p.x < (ring[j].x - ring[i].x) * (p.y - ring[i].y) / (ring[j].y - ring[i].y) + ring[i].x) odd = !odd;
        return odd;
    }
}
