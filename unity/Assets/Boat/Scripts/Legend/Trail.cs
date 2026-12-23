using System.Collections.Generic;
using UnityEngine;

// A line walked over the ground, by how far along it one is (K44, K45): its place and its heading at a distance, the heading eased over a body's turn so that nothing swings round in a step.
public sealed class Trail
{
    public readonly List<Vector2> points;
    readonly float[] along;
    public readonly float length;

    public Trail(List<Vector2> points)
    {
        this.points = points;
        along = new float[points.Count];
        for (int k = 1; k < points.Count; k++) along[k] = along[k - 1] + (points[k] - points[k - 1]).magnitude;
        length = points.Count > 0 ? along[points.Count - 1] : 0f;
    }

    public Vector2 At(float s)
    {
        if (points.Count == 1 || s <= 0f) return points[0];
        if (s >= length) return points[points.Count - 1];
        int lo = 0, hi = points.Count - 1;
        while (hi - lo > 1)
        {
            int mid = (lo + hi) / 2;
            if (along[mid] <= s) lo = mid;
            else hi = mid;
        }
        float span = along[hi] - along[lo];
        return span > 1e-6f ? Vector2.Lerp(points[lo], points[hi], (s - along[lo]) / span) : points[lo];
    }

    public Vector2 Heading(float s, float over)
    {
        var way = At(s + over) - At(s - over);
        if (way.sqrMagnitude < 1e-8f) way = points[points.Count - 1] - points[0];
        return way.sqrMagnitude > 1e-8f ? way.normalized : Vector2.up;
    }
}
