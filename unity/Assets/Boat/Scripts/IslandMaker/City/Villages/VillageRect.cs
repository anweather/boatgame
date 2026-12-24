using System.Collections.Generic;
using UnityEngine;

// A rectangle turned on the ground, as a village plan gives a house, a pad or a yard, and the sums the village plans share: whether a point lies in an outline, how far it is from a stretch, whether two rectangles overlap, the ground's height smoothed over a step.
public readonly struct VillageRect
{
    public readonly Vector2 centre;
    public readonly float length, depth, turn;

    public VillageRect(float x, float z, float length, float depth, float turn)
    {
        centre = new Vector2(x, z);
        this.length = length;
        this.depth = depth;
        this.turn = turn;
    }

    public Vector2 Along => new(Mathf.Cos(turn * Mathf.Deg2Rad), Mathf.Sin(turn * Mathf.Deg2Rad));
    public Vector2 Across => new(-Along.y, Along.x);

    public Vector2[] Corners
    {
        get
        {
            Vector2 a = Along * (length * 0.5f), b = Across * (depth * 0.5f);
            return new[] { centre - a - b, centre + a - b, centre + a + b, centre - a + b };
        }
    }

    public Vector2 Local(Vector2 p)
    {
        var d = p - centre;
        return new Vector2(Vector2.Dot(d, Along), Vector2.Dot(d, Across));
    }

    public bool Holds(Vector2 p, float margin = 0f)
    {
        var l = Local(p);
        return Mathf.Abs(l.x) <= length * 0.5f + margin && Mathf.Abs(l.y) <= depth * 0.5f + margin;
    }

    public IEnumerable<Vector2> Points(float step)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt(length / step)), m = Mathf.Max(1, Mathf.CeilToInt(depth / step));
        for (int i = 0; i <= n; i++)
            for (int j = 0; j <= m; j++)
                yield return centre + Along * ((i / (float)n - 0.5f) * length) + Across * ((j / (float)m - 0.5f) * depth);
    }
}

public static class VillageShapes
{
    public static bool Inside(Vector2[] poly, Vector2 p)
    {
        bool inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
        {
            if ((poly[i].y > p.y) != (poly[j].y > p.y) && p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x) inside = !inside;
        }
        return inside;
    }

    public static float ToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = ab.sqrMagnitude < 1e-6f ? 0f : Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return Vector2.Distance(p, a + ab * t);
    }

    public static bool Overlap(VillageRect a, VillageRect b, float gap = 0f)
    {
        foreach (var axis in new[] { a.Along, a.Across, b.Along, b.Across })
        {
            float amin = float.MaxValue, amax = float.MinValue, bmin = float.MaxValue, bmax = float.MinValue;
            foreach (var c in a.Corners)
            {
                float d = Vector2.Dot(c, axis);
                amin = Mathf.Min(amin, d);
                amax = Mathf.Max(amax, d);
            }
            foreach (var c in b.Corners)
            {
                float d = Vector2.Dot(c, axis);
                bmin = Mathf.Min(bmin, d);
                bmax = Mathf.Max(bmax, d);
            }
            if (amax + gap <= bmin || bmax + gap <= amin) return false;
        }
        return true;
    }

    public static float Smoothed(ISettlementGround ground, Vector2 p)
    {
        float sum = 0f;
        for (int i = -1; i <= 1; i++)
            for (int j = -1; j <= 1; j++) sum += ground.Height(p.x + i * 1.5f, p.y + j * 1.5f);
        return sum / 9f;
    }
}
