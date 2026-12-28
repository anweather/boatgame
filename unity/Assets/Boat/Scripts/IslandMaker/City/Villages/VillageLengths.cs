using System.Collections.Generic;
using UnityEngine;

// A lane's line and a plot's outline as the village plans measure them (MountainVillage, TundraVillage): how long, the places along it a step apart, how far a place is from it, how much ground an outline holds.
public static class VillageLengths
{
    public static float Length(Vector2[] points)
    {
        float l = 0f;
        for (int i = 1; i < points.Length; i++) l += Vector2.Distance(points[i - 1], points[i]);
        return l;
    }

    public static IEnumerable<Vector2> Along(Vector2[] points, float step)
    {
        for (int i = 1; i < points.Length; i++)
        {
            int n = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(points[i - 1], points[i]) / step));
            for (int k = i == 1 ? 0 : 1; k <= n; k++) yield return Vector2.Lerp(points[i - 1], points[i], k / (float)n);
        }
    }

    public static float Distance(Vector2[] points, Vector2 p)
    {
        float best = float.MaxValue;
        for (int i = 1; i < points.Length; i++) best = Mathf.Min(best, VillageShapes.ToSegment(p, points[i - 1], points[i]));
        return best;
    }

    public static float Area(Vector2[] outline)
    {
        float a = 0f;
        for (int i = 0; i < outline.Length; i++)
        {
            Vector2 p = outline[i], q = outline[(i + 1) % outline.Length];
            a += p.x * q.y - q.x * p.y;
        }
        return Mathf.Abs(a) * 0.5f;
    }
}
