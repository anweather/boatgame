using System.Collections.Generic;
using UnityEngine;

// A line down the mountain test ground (the valley's axis, the stream) and the nearest point on it, found through strips of the line.
public sealed class MountainLine
{
    public readonly Vector2[] points;
    public readonly float[] along;
    readonly int[][] cells;
    readonly float from, cell;
    readonly int count;

    public MountainLine(Vector2[] knots, int steps, float reach, float from, float to, float cell)
    {
        points = Curve(knots, steps);
        along = new float[points.Length];
        for (int i = 1; i < points.Length; i++) along[i] = along[i - 1] + Vector2.Distance(points[i - 1], points[i]);
        this.from = from;
        this.cell = cell;
        count = Mathf.CeilToInt((to - from) / cell);
        cells = new int[count * count][];
        float pad = reach + cell * 0.75f;
        for (int j = 0; j < count; j++)
            for (int i = 0; i < count; i++)
            {
                var middle = new Vector2(from + (i + 0.5f) * cell, from + (j + 0.5f) * cell);
                var near = new List<int>();
                for (int k = 0; k < points.Length - 1; k++)
                    if (Foot(middle, k, out _) <= pad) near.Add(k);
                cells[j * count + i] = near.ToArray();
            }
    }

    public float Length => along[along.Length - 1];

    public Vector2 At(float s)
    {
        int k = Segment(s);
        float t = Mathf.Clamp01((s - along[k]) / Mathf.Max(1e-4f, along[k + 1] - along[k]));
        return Vector2.Lerp(points[k], points[k + 1], t);
    }

    public Vector2 Direction(float s)
    {
        int k = Segment(s);
        return (points[k + 1] - points[k]).normalized;
    }

    public bool Nearest(Vector2 p, out float distance, out float at, out float side)
    {
        distance = float.MaxValue;
        at = 0f;
        side = 1f;
        int ci = Mathf.FloorToInt((p.x - from) / cell), cj = Mathf.FloorToInt((p.y - from) / cell);
        if (ci < 0 || cj < 0 || ci >= count || cj >= count) return false;
        var near = cells[cj * count + ci];
        foreach (int k in near)
        {
            float d = Foot(p, k, out float t);
            if (d >= distance) continue;
            distance = d;
            at = Mathf.Lerp(along[k], along[k + 1], t);
            var ab = points[k + 1] - points[k];
            side = ab.x * (p.y - points[k].y) - ab.y * (p.x - points[k].x) >= 0f ? 1f : -1f;
        }
        return near.Length > 0;
    }

    int Segment(float s)
    {
        int lo = 0, hi = along.Length - 2;
        if (s <= 0f) return 0;
        while (lo < hi)
        {
            int mid = (lo + hi + 1) / 2;
            if (along[mid] <= s) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }

    float Foot(Vector2 p, int k, out float t)
    {
        var a = points[k];
        var ab = points[k + 1] - a;
        t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
        return Vector2.Distance(p, a + ab * t);
    }

    static Vector2[] Curve(Vector2[] k, int steps)
    {
        var line = new List<Vector2>();
        for (int i = 0; i < k.Length - 1; i++)
        {
            var p0 = k[Mathf.Max(0, i - 1)];
            var p1 = k[i];
            var p2 = k[i + 1];
            var p3 = k[Mathf.Min(k.Length - 1, i + 2)];
            for (int s = 0; s < steps; s++)
            {
                float t = s / (float)steps, t2 = t * t, t3 = t2 * t;
                line.Add(0.5f * (2f * p1 + (p2 - p0) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (3f * p1 - p0 - 3f * p2 + p3) * t3));
            }
        }
        line.Add(k[k.Length - 1]);
        return line.ToArray();
    }
}
