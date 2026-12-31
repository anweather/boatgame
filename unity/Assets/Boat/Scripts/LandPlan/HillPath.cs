using System.Collections.Generic;
using UnityEngine;

// The hill path (B81): worn ground from the home village up to the shrine at the top of the island, as numbers.
// It leaves the clearing between two huts and climbs with the slope, never straight up a steep one: across it
// at a gentle grade, turning back on itself in a hairpin where a leg has run long enough (switchbacks). Where
// it runs, and the grade, are the island's plan's (D2). The ground under it is cut and filled to its level, a
// bench a few metres wide; the top is levelled round the shrine. Pure arithmetic, like the plan it shapes.
public sealed class HillPath
{
    public const float ShrineAside = 3.6f;
    public const float Worn = 0.85f, Flat = 3f, Eased = 3.5f, Pad = 5.5f, Step = 1f, Tread = 0.05f, Approach = 0.35f, Walkable = 0.6f, WalkableDrawn = 0.75f;

    public readonly List<Vector3> points = new();
    public Vector3 top;
    public float grade, length, straight;
    public int turns;

    const float Bucket = 8f;
    Vector2 low, high;
    int across, down;
    List<int>[] buckets;

    public Vector2 Top => new Vector2(top.x, top.z);
    public Vector2 Start => new Vector2(points[0].x, points[0].z);
    public Vector2 StormShrine => Top + Vector2.right * ShrineAside;
    public Vector2 CalmStone => Top - Vector2.right * ShrineAside;
    public float Winds => straight > 0f ? length / straight : 0f;

    internal static HillPath Told(Vector3[] points, float[] sizes, int turns)
    {
        var p = new HillPath { top = new Vector3(sizes[0], sizes[1], sizes[2]), grade = sizes[3], length = sizes[4], straight = sizes[5], turns = turns };
        p.points.AddRange(points);
        p.Index();
        return p;
    }

    public HillPath Moved(Vector2 by)
    {
        var flat = new Vector3(by.x, 0f, by.y);
        var p = new HillPath { top = top + flat, grade = grade, length = length, straight = straight, turns = turns, low = low + by, high = high + by, across = across, down = down, buckets = buckets };
        foreach (var point in points) p.points.Add(point + flat);
        return p;
    }

    internal bool LegsAtLeast(float apart)
    {
        const float along = 40f;
        int skip = Mathf.CeilToInt(along / Step);
        for (int i = 0; i < points.Count; i++)
            for (int j = i + skip; j < points.Count; j++)
            {
                float dx = points[i].x - points[j].x, dz = points[i].z - points[j].z;
                if (dx * dx + dz * dz < apart * apart) return false;
            }
        return true;
    }

    internal void Index()
    {
        float reach = Flat + Eased + 0.5f;
        low = new Vector2(float.MaxValue, float.MaxValue);
        high = new Vector2(float.MinValue, float.MinValue);
        foreach (var p in points)
        {
            low = Vector2.Min(low, new Vector2(p.x, p.z));
            high = Vector2.Max(high, new Vector2(p.x, p.z));
        }
        low -= Vector2.one * (reach + Pad * 2f);
        high += Vector2.one * (reach + Pad * 2f);
        across = Mathf.CeilToInt((high.x - low.x) / Bucket) + 1;
        down = Mathf.CeilToInt((high.y - low.y) / Bucket) + 1;
        buckets = new List<int>[across * down];
        for (int i = 0; i + 1 < points.Count; i++)
        {
            float x0 = Mathf.Min(points[i].x, points[i + 1].x) - reach, x1 = Mathf.Max(points[i].x, points[i + 1].x) + reach;
            float z0 = Mathf.Min(points[i].z, points[i + 1].z) - reach, z1 = Mathf.Max(points[i].z, points[i + 1].z) + reach;
            for (int bz = Cell(z0, low.y); bz <= Cell(z1, low.y); bz++)
                for (int bx = Cell(x0, low.x); bx <= Cell(x1, low.x); bx++)
                {
                    int b = bz * across + bx;
                    (buckets[b] ??= new List<int>()).Add(i);
                }
        }
    }

    static int Cell(float v, float from) => Mathf.FloorToInt((v - from) / Bucket);

    public float From(Vector2 xz, out float level, out int segment)
    {
        level = 0f;
        segment = -1;
        if (buckets == null || xz.x < low.x || xz.y < low.y || xz.x > high.x || xz.y > high.y) return float.MaxValue;
        int bx = Cell(xz.x, low.x), bz = Cell(xz.y, low.y);
        if (bx < 0 || bz < 0 || bx >= across || bz >= down) return float.MaxValue;
        var list = buckets[bz * across + bx];
        if (list == null) return float.MaxValue;
        float best = float.MaxValue;
        foreach (int i in list)
        {
            var a = new Vector2(points[i].x, points[i].z);
            var b = new Vector2(points[i + 1].x, points[i + 1].z);
            var ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(xz - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
            float d = (a + ab * t - xz).sqrMagnitude;
            if (d < best)
            {
                best = d;
                level = Mathf.Lerp(points[i].y, points[i + 1].y, t);
                segment = i;
            }
        }
        return best < float.MaxValue ? Mathf.Sqrt(best) : float.MaxValue;
    }

    public float From(Vector2 xz) => From(xz, out _, out _);

    public WornPath AsWorn(int seed)
    {
        var line = new List<Vector2>();
        foreach (var p in points) line.Add(new Vector2(p.x, p.z));
        return WornPath.Along(line, Worn, 1f, PathGround.Lawn, seed);
    }

    public float Graded(Vector2 xz, float h)
    {
        float k = (xz - Top).magnitude / Pad;
        if (k < 1.8f) h = Mathf.Lerp(top.y, h, Mathf.SmoothStep(0f, 1f, (k - 1f) / 0.8f));
        if (k < 1f) return h;
        float strength = Bench(xz, out float level);
        if (strength > 0f) h = Mathf.Lerp(h, level, strength * Mathf.SmoothStep(0f, 1f, (k - 1f) / 0.25f));
        return h;
    }

    float Bench(Vector2 xz, out float level)
    {
        level = 0f;
        if (buckets == null || xz.x < low.x || xz.y < low.y || xz.x > high.x || xz.y > high.y) return 0f;
        int bx = Cell(xz.x, low.x), bz = Cell(xz.y, low.y);
        if (bx < 0 || bz < 0 || bx >= across || bz >= down) return 0f;
        var list = buckets[bz * across + bx];
        if (list == null) return 0f;
        float strength = 0f, sum = 0f, weights = 0f;
        foreach (int i in list)
        {
            var a = new Vector2(points[i].x, points[i].z);
            var b = new Vector2(points[i + 1].x, points[i + 1].z);
            var ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(xz - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
            float d = (a + ab * t - xz).magnitude;
            if (d >= Flat + Eased) continue;
            float w = 1f - Mathf.SmoothStep(0f, 1f, (d - Flat) / Eased);
            float near = d + 0.3f;
            float weight = w / (near * near * near * near);
            strength = Mathf.Max(strength, w);
            sum += Mathf.Lerp(points[i].y, points[i + 1].y, t) * weight;
            weights += weight;
        }
        if (weights > 0f) level = sum / weights;
        return strength;
    }

    public float Steepest(IslandPlan plan, out Vector2 where) => Steepest(plan, plan.Height, out where);

    public float SteepestDrawn(IslandPlan plan)
    {
        int n = plan.GridPoints(out float step);
        var heights = new Dictionary<int, float>();
        return Steepest(plan, xz => plan.DrawnAt(xz, n, step, heights), out _);
    }

    float Steepest(IslandPlan plan, System.Func<Vector2, float> ground, out Vector2 where)
    {
        var was = plan.path;
        plan.path = this;
        float most = 0f;
        where = Start;
        var before = Start;
        float h0 = ground(before);
        for (int i = 1; i < points.Count; i++)
        {
            var a = new Vector2(points[i - 1].x, points[i - 1].z);
            var b = new Vector2(points[i].x, points[i].z);
            for (int k = 1; k <= 4; k++)
            {
                var q = Vector2.Lerp(a, b, k / 4f);
                float h = ground(q), run = (q - before).magnitude;
                if (run > 1e-4f && Mathf.Abs(h - h0) / run > most)
                {
                    most = Mathf.Abs(h - h0) / run;
                    where = q;
                }
                before = q;
                h0 = h;
            }
        }
        plan.path = was;
        return most;
    }

    public Vector2 Side(int i)
    {
        int a = Mathf.Clamp(i - 1, 0, points.Count - 1), b = Mathf.Clamp(i + 1, 0, points.Count - 1);
        var along = new Vector2(points[b].x - points[a].x, points[b].z - points[a].z).normalized;
        return new Vector2(-along.y, along.x);
    }

    public Vector3 Ahead(Vector3 at, float by, ref int along)
    {
        var xz = new Vector2(at.x, at.z);
        float best = float.MaxValue;
        int from = along;
        for (int i = from; i + 1 < points.Count && i < from + 12; i++)
        {
            var a = new Vector2(points[i].x, points[i].z);
            var b = new Vector2(points[i + 1].x, points[i + 1].z);
            var ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(xz - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
            float d = (a + ab * t - xz).sqrMagnitude;
            if (d < best)
            {
                best = d;
                along = i;
            }
        }
        float left = by;
        var p = points[along];
        for (int k = along + 1; k < points.Count; k++)
        {
            float seg = (points[k] - p).magnitude;
            if (seg >= left) return p + (points[k] - p) * (left / seg);
            left -= seg;
            p = points[k];
        }
        return points[points.Count - 1];
    }

    public static HillPath Find(IslandPlan plan) => HillPathFound.Find(plan);

    public static HillPath FoundAgain(IslandPlan plan, HillPath today, IslandPlan todays) => HillPathFound.FoundAgain(plan, today, todays);
}
