using System.Collections.Generic;
using UnityEngine;

// How a great site shapes its island's ground (D29, D34): a city levels its land in terraces stepping up toward the hills that stay round it, and dredges a harbour off its shore and a channel out through any reef, so the ship can come to its quay; a castle stands its land up into a flat-topped crag; a tower raises a knoll; a temple, a labyrinth or a library lays a level platform; a city raises its streets by the water to the quay's height (C41), an embankment along a line of heights, walled where a boat lies alongside and banked elsewhere. Each is a change to the height at a point, applied after the island's own shape, so the ground, the checks and the drawing all see the same island.
public enum EarthworkKind
{
    Level,
    Crag,
    Harbour,
    Channel,
    Embankment,
}

public sealed class Earthwork
{
    public const float CoreShare = 0.3f, ClearOfBeach = 25f, ShoreRamp = 2.5f, Batter = 0.25f, BankedFace = 0.67f, WalledFace = 4f, Shoulder = 1f;

    public EarthworkKind kind;
    public Vector2 at, to;
    public float radius, rim = 30f, level, depth = 4f, terrace = 0f, shore;
    public int terraces, seed;
    public float half, face = BankedFace;
    public readonly List<Vector3> path = new();
    public Way restore;
    public List<Vector3> before;
    Vector2 low, high;

    public void Seal()
    {
        low = new Vector2(float.MaxValue, float.MaxValue);
        high = new Vector2(float.MinValue, float.MinValue);
        float top = float.MinValue;
        foreach (var q in path)
        {
            low = Vector2.Min(low, new Vector2(q.x, q.z));
            high = Vector2.Max(high, new Vector2(q.x, q.z));
            top = Mathf.Max(top, q.y);
        }
        float margin = half + Mathf.Max(0f, top - IslandShape.LandFloor) / Batter + 1f;
        low -= new Vector2(margin, margin);
        high += new Vector2(margin, margin);
    }

    public bool Made(Vector2 p, float h)
    {
        if (kind != EarthworkKind.Embankment || h < 0f || p.x < low.x || p.y < low.y || p.x > high.x || p.y > high.y) return false;
        Nearest(p, out float best, out float y);
        float off = best - half;
        return off <= Mathf.Max(0f, y - h) / Batter + Shoulder;
    }

    float Raised(Vector2 p, float h)
    {
        if (p.x < low.x || p.y < low.y || p.x > high.x || p.y > high.y) return h;
        Nearest(p, out float best, out float y);
        float off = Mathf.Max(0f, best - half);
        return Mathf.Max(h, y - off * (h < 0f ? face : Batter));
    }

    void Nearest(Vector2 p, out float best, out float y)
    {
        best = float.MaxValue;
        y = 0f;
        if (path.Count == 1)
        {
            best = (p - new Vector2(path[0].x, path[0].z)).magnitude;
            y = path[0].y;
        }
        for (int k = 1; k < path.Count; k++)
        {
            var a = new Vector2(path[k - 1].x, path[k - 1].z);
            var ab = new Vector2(path[k].x, path[k].z) - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
            float d = (a + ab * t - p).magnitude;
            if (d >= best) continue;
            best = d;
            y = Mathf.Lerp(path[k - 1].y, path[k].y, t);
        }
    }

    public float Rim(Vector2 p)
    {
        var d = p - at;
        float a = Mathf.Atan2(d.y, d.x);
        return radius * (1f + 0.15f * Mathf.Sin(a * 3f + seed % 11) + 0.08f * Mathf.Sin(a * 5f + seed % 17) + 0.05f * Mathf.Sin(a * 9f + seed % 5));
    }

    public float Apply(Vector2 p, float h)
    {
        if (kind == EarthworkKind.Embankment) return Raised(p, h);
        float d = (p - at).magnitude;
        switch (kind)
        {
            case EarthworkKind.Level:
            {
                if (h <= 0f) return h;
                float edge = Rim(p);
                if (d >= edge + rim) return h;
                float target = level;
                if (terraces > 0 && terrace > 0f)
                {
                    float q = (h - level) / terrace, k = Mathf.Floor(q);
                    float stepped = level + terrace * (k + IslandShape.Edge(0.78f, 1f, q - k));
                    float core = edge * CoreShare;
                    target = Mathf.Lerp(level, stepped, IslandShape.Edge(core, core * 1.5f, d));
                }
                float keep = shore > 0f ? IslandShape.Edge(shore, shore + ShoreRamp, h) : 1f;
                return Mathf.Lerp(h, target, (1f - IslandShape.Edge(edge, edge + rim, d)) * keep);
            }
            case EarthworkKind.Crag:
            {
                float edge = Rim(p);
                if (h <= 0f || d >= edge) return h;
                float w = 1f - IslandShape.Edge(edge * 0.55f, edge, d);
                return Mathf.Max(h, Mathf.Lerp(h, level, w));
            }
            case EarthworkKind.Channel:
            {
                if (h >= 0f) return h;
                var ab = to - at;
                float t = Mathf.Clamp01(Vector2.Dot(p - at, ab) / Mathf.Max(ab.sqrMagnitude, 1e-3f));
                float across = (at + ab * t - p).magnitude, along = t * ab.magnitude;
                float w = (1f - IslandShape.Edge(radius * 0.6f, radius, across)) * IslandShape.Edge(ClearOfBeach, ClearOfBeach + 15f, along);
                return w <= 0f ? h : Mathf.Lerp(h, Mathf.Min(h, -depth), w);
            }
            default:
            {
                if (h >= 0f || d >= radius) return h;
                float w = (1f - IslandShape.Edge(radius * 0.7f, radius, d)) * IslandShape.Edge(-0.6f, -1.5f, h);
                return Mathf.Lerp(h, Mathf.Min(h, -depth), w);
            }
        }
    }
}
