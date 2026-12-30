using System.Collections.Generic;
using UnityEngine;

// A line on the ground of the castle town (#1824): where one is after so many metres, which way it runs there, and how far a place lies from it. Its points are east and north.
public sealed class CastleLine
{
    public readonly Vector2[] points;
    public readonly float[] along;

    public CastleLine(IReadOnlyList<Vector2> of)
    {
        points = new Vector2[of.Count];
        along = new float[of.Count];
        for (int k = 0; k < of.Count; k++)
        {
            points[k] = of[k];
            if (k > 0) along[k] = along[k - 1] + (of[k] - of[k - 1]).magnitude;
        }
    }

    public float Length => along[along.Length - 1];
    public Vector2 First => points[0];
    public Vector2 Last => points[points.Length - 1];

    public static Vector2[] Pairs(float[] of)
    {
        var made = new Vector2[of.Length / 2];
        for (int k = 0; k < made.Length; k++) made[k] = new Vector2(of[k * 2], of[k * 2 + 1]);
        return made;
    }

    public static CastleLine Bent(IReadOnlyList<Vector2> through, float step)
    {
        var made = new List<Vector2> { through[0] };
        for (int k = 0; k + 1 < through.Count; k++)
        {
            Vector2 a = through[Mathf.Max(k - 1, 0)], b = through[k], c = through[k + 1], d = through[Mathf.Min(k + 2, through.Count - 1)];
            int cuts = Mathf.Max(1, Mathf.RoundToInt((c - b).magnitude / step));
            for (int i = 1; i <= cuts; i++)
            {
                float t = i / (float)cuts, t2 = t * t, t3 = t2 * t;
                made.Add((b * 2f + (c - a) * t + (a * 2f - b * 5f + c * 4f - d) * t2 + (b * 3f - a - c * 3f + d) * t3) * 0.5f);
            }
        }
        return new CastleLine(made);
    }

    int SideAt(float metres)
    {
        int k = 0;
        while (k + 2 < points.Length && along[k + 1] < metres) k++;
        return k;
    }

    public Vector2 At(float metres)
    {
        int k = SideAt(metres);
        float l = along[k + 1] - along[k];
        return Vector2.LerpUnclamped(points[k], points[k + 1], l > 1e-5f ? Mathf.Clamp((metres - along[k]) / l, metres < 0f ? -99f : 0f, 1f) : 0f);
    }

    public Vector2 Way(float metres)
    {
        int k = SideAt(metres);
        return (points[k + 1] - points[k]).normalized;
    }

    public Vector2 WayAbout(float metres, float reach) => (At(Mathf.Min(metres + reach, Length)) - At(Mathf.Max(metres - reach, 0f))).normalized;

    public static Vector2 Left(Vector2 way) => new(-way.y, way.x);

    public float Off(Vector2 p, out float metres, out float left)
    {
        float least = float.MaxValue;
        metres = left = 0f;
        for (int k = 0; k + 1 < points.Length; k++)
        {
            Vector2 a = points[k], d = points[k + 1] - a;
            float l2 = d.sqrMagnitude, t = l2 > 1e-9f ? Mathf.Clamp01(Vector2.Dot(p - a, d) / l2) : 0f;
            Vector2 by = p - a - d * t;
            float off = by.sqrMagnitude;
            if (off >= least) continue;
            least = off;
            metres = along[k] + Mathf.Sqrt(l2) * t;
            left = d.x * by.y - d.y * by.x;
        }
        return Mathf.Sqrt(least);
    }

    public float Off(Vector2 p) => Off(p, out _, out _);

    public static bool Holds(Vector2[] ring, Vector2 p)
    {
        bool inside = false;
        for (int i = 0, j = ring.Length - 1; i < ring.Length; j = i++)
            if (ring[i].y > p.y != ring[j].y > p.y && p.x < (ring[j].x - ring[i].x) * (p.y - ring[i].y) / (ring[j].y - ring[i].y) + ring[i].x) inside = !inside;
        return inside;
    }
}
