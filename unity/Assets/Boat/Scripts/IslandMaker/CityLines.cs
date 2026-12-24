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

    internal static float Segment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-4f));
        return (a + ab * t - p).magnitude;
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
}
