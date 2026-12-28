using System.Collections.Generic;
using UnityEngine;

// Plain sums on lines for the fresh city (#1792): eased, walked at an even step, crossed.
public static class FreshLines
{
    public static List<Vector2> Eased(List<Vector2> line, int passes)
    {
        var a = new List<Vector2>(line);
        for (int pass = 0; pass < passes; pass++)
        {
            var b = new List<Vector2>(a);
            for (int k = 1; k < a.Count - 1; k++) b[k] = (a[k - 1] + a[k] * 2f + a[k + 1]) * 0.25f;
            a = b;
        }
        return a;
    }

    public static List<Vector2> Even(List<Vector2> line, float every)
    {
        float all = 0f;
        for (int k = 1; k < line.Count; k++) all += (line[k] - line[k - 1]).magnitude;
        int n = Mathf.Max(1, Mathf.RoundToInt(all / every));
        var to = new List<Vector2> { line[0] };
        float step = all / n, left = step;
        for (int k = 1; k < line.Count && to.Count < n; k++)
        {
            Vector2 a = line[k - 1], b = line[k];
            float far = (b - a).magnitude, gone = 0f;
            while (far - gone >= left && to.Count < n)
            {
                gone += left;
                to.Add(Vector2.Lerp(a, b, gone / far));
                left = step;
            }
            left -= far - gone;
        }
        to.Add(line[line.Count - 1]);
        return to;
    }

    public static bool Cross(Vector2 a, Vector2 b, Vector2 c, Vector2 d, out float along)
    {
        Vector2 r = b - a, s = d - c, q = c - a;
        float under = r.x * s.y - r.y * s.x;
        along = 0f;
        if (Mathf.Abs(under) < 1e-9f) return false;
        along = (q.x * s.y - q.y * s.x) / under;
        float other = (q.x * r.y - q.y * r.x) / under;
        return along >= 0f && along <= 1f && other >= 0f && other <= 1f;
    }

    public static float Off(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        return (a + ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)) - p).magnitude;
    }
}
