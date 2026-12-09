using System.Collections.Generic;
using UnityEngine;

// The test ground (C143, the user 2026-12-08, "cities from the ground up"): a hand-shaped height map 400 m square, no seed, where one quarter is made right before a whole city. A flat stretch in the south, a hillside rising from it in the north, and a river bend along the hill's foot; every number below is chosen by hand. Metres, x east and z north from its south-west corner; past its edges the ground goes on as at the nearest edge.
public enum TestSurface { Grass, Earth, Bed }

public static class TestGround
{
    public const float Size = 400f, Flat = 2.5f, Water = 1f;
    public const float RiverHalf = 9f, RiverDepth = 2.5f, RiverBank = 5f;
    public const float Steep = 0.7f, Muddy = 0.5f;

    public static readonly Vector2[] Foot =
    {
        new(0f, 248f), new(80f, 240f), new(150f, 226f), new(220f, 206f), new(270f, 202f), new(330f, 226f), new(400f, 246f),
    };

    public static readonly Vector2[] Top = { new(0f, 34f), new(100f, 40f), new(200f, 44f), new(300f, 38f), new(400f, 30f) };

    public static readonly Vector2[] Run = { new(0f, 150f), new(150f, 130f), new(250f, 110f), new(400f, 140f) };

    public static readonly (Vector2 at, float reach, float rise)[] Shoulders =
    {
        (new Vector2(120f, 322f), 45f, 5f),
        (new Vector2(282f, 300f), 28f, -6f),
    };

    public static readonly Vector2[] River =
    {
        new(-60f, 229f), new(0f, 228f), new(60f, 224f), new(115f, 210f), new(170f, 184f), new(215f, 168f),
        new(260f, 170f), new(302f, 187f), new(345f, 212f), new(400f, 226f), new(460f, 229f),
    };

    const int RiverSteps = 16;
    static Vector2[] riverLine;

    public static Vector2[] RiverLine => riverLine ??= Curve(River, RiverSteps);

    public static float Height(float x, float z)
    {
        x = Mathf.Clamp(x, 0f, Size);
        z = Mathf.Clamp(z, 0f, Size);
        float land = Land(x, z);
        float d = FromRiver(x, z);
        if (d <= RiverHalf) return Water - RiverDepth * (1f - d / RiverHalf * (d / RiverHalf));
        if (d < RiverHalf + RiverBank) return Water + (land - Water) * Ease((d - RiverHalf) / RiverBank);
        return land;
    }

    public static float Land(float x, float z)
    {
        float up = Ease(Mathf.Clamp01((z - Along(Foot, x)) / Along(Run, x)));
        float rise = Along(Top, x);
        foreach (var (at, reach, by) in Shoulders)
        {
            float r = Vector2.Distance(new Vector2(x, z), at) / reach;
            rise += by * Mathf.Exp(-r * r);
        }
        return Flat + rise * up;
    }

    public static float FromRiver(float x, float z)
    {
        var p = new Vector2(x, z);
        var line = RiverLine;
        float best = float.MaxValue;
        for (int i = 1; i < line.Length; i++) best = Mathf.Min(best, ToSegment(p, line[i - 1], line[i]));
        return best;
    }

    public static float Slope(float x, float z)
    {
        const float h = 1f;
        float dx = (Height(x + h, z) - Height(x - h, z)) / (2f * h);
        float dz = (Height(x, z + h) - Height(x, z - h)) / (2f * h);
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    public static TestSurface Surface(float x, float z) => SurfaceOf(Height(x, z), Slope(x, z));

    public static TestSurface SurfaceOf(float height, float slope)
    {
        if (height < Water + 0.1f) return TestSurface.Bed;
        if (height < Water + Muddy || slope > Steep) return TestSurface.Earth;
        return TestSurface.Grass;
    }

    public static float[] Lines(float step, float beyond, float grow)
    {
        var inner = new List<float>();
        int n = Mathf.RoundToInt(Size / step);
        for (int i = 0; i <= n; i++) inner.Add(i * step);
        var outer = new List<float>();
        float gap = step, at = 0f;
        while (at < beyond)
        {
            gap *= grow;
            at += gap;
            outer.Add(Mathf.Min(at, beyond));
        }
        var all = new List<float>();
        for (int i = outer.Count - 1; i >= 0; i--) all.Add(-outer[i]);
        all.AddRange(inner);
        foreach (var o in outer) all.Add(Size + o);
        return all.ToArray();
    }

    static float Ease(float t) => t * t * (3f - 2f * t);

    static float Along(Vector2[] points, float x)
    {
        if (x <= points[0].x) return points[0].y;
        for (int i = 1; i < points.Length; i++)
            if (x <= points[i].x)
                return Mathf.Lerp(points[i - 1].y, points[i].y, Ease((x - points[i - 1].x) / (points[i].x - points[i - 1].x)));
        return points[points.Length - 1].y;
    }

    static float ToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return Vector2.Distance(p, a + ab * t);
    }

    static Vector2[] Curve(Vector2[] points, int steps)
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
}
