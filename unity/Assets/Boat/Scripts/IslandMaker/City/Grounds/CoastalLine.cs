using System.Collections.Generic;
using UnityEngine;

// A line of the coastal test ground (the shore, a headland, the stream) and the nearest point on it.
public sealed class CoastalLine
{
    public readonly Vector2[] points;
    public readonly float[] along;
    readonly Vector2[] control;
    readonly int steps;
    readonly int[][] cells;
    const float Cell = 16f, From = -400f;
    const int Cells = 75;

    public CoastalLine(Vector2[] control, int steps, float reach)
    {
        this.control = control;
        this.steps = steps;
        points = Curve(control, steps);
        along = new float[points.Length];
        for (int i = 1; i < points.Length; i++) along[i] = along[i - 1] + Vector2.Distance(points[i - 1], points[i]);
        cells = new int[Cells * Cells][];
        float pad = reach + Cell * 0.75f;
        for (int j = 0; j < Cells; j++)
            for (int i = 0; i < Cells; i++)
            {
                var middle = new Vector2(From + (i + 0.5f) * Cell, From + (j + 0.5f) * Cell);
                var near = new List<int>();
                for (int s = 0; s < points.Length - 1; s++)
                    if (Foot(points[s], points[s + 1], middle, out _) <= pad) near.Add(s);
                cells[j * Cells + i] = near.ToArray();
            }
    }

    public float Length => along[along.Length - 1];

    public float AlongOf(int controlIndex) => along[controlIndex * steps];

    public (float from, float side, float along) Near(float x, float z)
    {
        var p = new Vector2(x, z);
        int ci = Mathf.FloorToInt((x - From) / Cell), cj = Mathf.FloorToInt((z - From) / Cell);
        int[] near = ci >= 0 && cj >= 0 && ci < Cells && cj < Cells ? cells[cj * Cells + ci] : System.Array.Empty<int>();
        if (near.Length == 0) return Rough(p);
        float best = float.MaxValue, side = 1f, at = 0f;
        foreach (int i in near)
        {
            float d = Foot(points[i], points[i + 1], p, out float t);
            if (d >= best) continue;
            best = d;
            side = Side(points[i], points[i + 1], p);
            at = Mathf.Lerp(along[i], along[i + 1], t);
        }
        return (best, side, at);
    }

    (float, float, float) Rough(Vector2 p)
    {
        float best = float.MaxValue, side = 1f, at = 0f;
        for (int i = 0; i < control.Length - 1; i++)
        {
            float d = Foot(control[i], control[i + 1], p, out float t);
            if (d >= best) continue;
            best = d;
            side = Side(control[i], control[i + 1], p);
            at = Mathf.Lerp(AlongOf(i), AlongOf(i + 1), t);
        }
        return (best, side, at);
    }

    static float Side(Vector2 a, Vector2 b, Vector2 p) => (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x) >= 0f ? 1f : -1f;

    static float Foot(Vector2 a, Vector2 b, Vector2 p, out float t)
    {
        var ab = b - a;
        t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return Vector2.Distance(p, a + ab * t);
    }

    static Vector2[] Curve(Vector2[] c, int steps)
    {
        var line = new List<Vector2>();
        for (int i = 0; i < c.Length - 1; i++)
        {
            var p0 = c[Mathf.Max(0, i - 1)];
            var p1 = c[i];
            var p2 = c[i + 1];
            var p3 = c[Mathf.Min(c.Length - 1, i + 2)];
            for (int s = 0; s < steps; s++)
            {
                float t = s / (float)steps, t2 = t * t, t3 = t2 * t;
                line.Add(0.5f * (2f * p1 + (p2 - p0) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (3f * p1 - p0 - 3f * p2 + p3) * t3));
            }
        }
        line.Add(c[c.Length - 1]);
        return line.ToArray();
    }
}
