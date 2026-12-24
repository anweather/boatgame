using System.Collections.Generic;
using UnityEngine;

// The lines a test ground is shaped along (a river, a stream, a valley): a few points made a smooth line (Curve), how far along it each point lies (AlongOf), and which of its stretches lie near each square of the ground, so that the nearest is found quickly (CellsOf).
public static class GroundLines
{
    public static Vector2[] Curve(Vector2[] points, int steps)
    {
        var line = new List<Vector2>();
        for (int i = 0; i < points.Length - 1; i++)
        {
            var p0 = points[Mathf.Max(0, i - 1)];
            var p1 = points[i];
            var p2 = points[i + 1];
            var p3 = points[Mathf.Min(points.Length - 1, i + 2)];
            for (int s = 0; s < steps; s++)
            {
                float t = s / (float)steps, t2 = t * t, t3 = t2 * t;
                line.Add(0.5f * (2f * p1 + (p2 - p0) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (3f * p1 - p0 - 3f * p2 + p3) * t3));
            }
        }
        line.Add(points[points.Length - 1]);
        return line.ToArray();
    }

    public static float[] AlongOf(Vector2[] line)
    {
        var along = new float[line.Length];
        for (int i = 1; i < line.Length; i++) along[i] = along[i - 1] + Vector2.Distance(line[i - 1], line[i]);
        return along;
    }

    public static int[][] CellsOf(Vector2[] line, float reach, float cell, float from, int count)
    {
        var cells = new int[count * count][];
        float pad = reach + cell * 0.75f;
        for (int j = 0; j < count; j++)
            for (int i = 0; i < count; i++)
            {
                var middle = new Vector2(from + (i + 0.5f) * cell, from + (j + 0.5f) * cell);
                var near = new List<int>();
                for (int s = 0; s < line.Length - 1; s++)
                {
                    var ab = line[s + 1] - line[s];
                    float t = Mathf.Clamp01(Vector2.Dot(middle - line[s], ab) / ab.sqrMagnitude);
                    if (Vector2.Distance(middle, line[s] + ab * t) <= pad) near.Add(s);
                }
                cells[j * count + i] = near.ToArray();
            }
        return cells;
    }
}
