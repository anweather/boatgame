using UnityEngine;

// How a great site shapes its island's ground (D29, D34): a city levels its land in terraces stepping up toward the hills that stay round it, and dredges a harbour off its shore and a channel out through any reef, so the ship can come to its quay; a castle stands its land up into a flat-topped crag; a tower raises a knoll; a temple, a labyrinth or a library lays a level platform; a city's ship yard runs its slip down into the water and dredges its way out (C42, CityYard). Each is a change to the height at a point, applied after the island's own shape, so the ground, the checks and the drawing all see the same island.
public enum EarthworkKind
{
    Level,
    Crag,
    Harbour,
    Channel,
    Slip,
    Dredge,
}

public sealed class Earthwork
{
    public const float CoreShare = 0.3f, ClearOfBeach = 25f, ShoreRamp = 2.5f, SlipEdge = 1f;

    public EarthworkKind kind;
    public Vector2 at, to;
    public const float Ripple = 1.28f;
    public float radius, rim = 30f, level, depth = 4f, terrace = 0f, shore;
    public int terraces, seed;

    public float Rim(Vector2 p)
    {
        var d = p - at;
        float a = Mathf.Atan2(d.y, d.x);
        return radius * (1f + 0.15f * Mathf.Sin(a * 3f + seed % 11) + 0.08f * Mathf.Sin(a * 5f + seed % 17) + 0.05f * Mathf.Sin(a * 9f + seed % 5));
    }

    public float Apply(Vector2 p, float h)
    {
        switch (kind)
        {
            case EarthworkKind.Level: return Levelled(p, h);
            case EarthworkKind.Crag: return Cragged(p, h);
            case EarthworkKind.Channel: return Channelled(p, h);
            case EarthworkKind.Slip: return Slipped(p, h);
            case EarthworkKind.Dredge: return Dredged(p, h);
            default: return Hollowed(p, h);
        }
    }

    float Levelled(Vector2 p, float h)
    {
        float d = (p - at).magnitude;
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

    float Cragged(Vector2 p, float h)
    {
        float d = (p - at).magnitude;
        float edge = Rim(p);
        if (h <= 0f || d >= edge) return h;
        float w = 1f - IslandShape.Edge(edge * 0.55f, edge, d);
        return Mathf.Max(h, Mathf.Lerp(h, level, w));
    }

    float Channelled(Vector2 p, float h)
    {
        if (h >= 0f || Beside(p)) return h;
        var ab = to - at;
        float t = Mathf.Clamp01(Vector2.Dot(p - at, ab) / Mathf.Max(ab.sqrMagnitude, 1e-3f));
        float across = (at + ab * t - p).magnitude, along = t * ab.magnitude;
        float w = (1f - IslandShape.Edge(radius * 0.6f, radius, across)) * IslandShape.Edge(ClearOfBeach, ClearOfBeach + 15f, along);
        return w <= 0f ? h : Mathf.Lerp(h, Mathf.Min(h, -depth), w);
    }

    float Slipped(Vector2 p, float h)
    {
        var ab = to - at;
        float len = ab.magnitude;
        if (len < 1e-3f) return h;
        var dir = ab / len;
        float along = Vector2.Dot(p - at, dir), across = Mathf.Abs(Vector2.Dot(p - at, new Vector2(dir.y, -dir.x)));
        if (along < 0f || along > len + rim || across > radius + SlipEdge) return h;
        float y = along <= len ? CityYard.SlopeAt(this, along) : Mathf.Min(h, -depth);
        return Mathf.Lerp(y, h, Mathf.Clamp01((across - radius) / SlipEdge));
    }

    bool Beside(Vector2 p)
    {
        float r = radius + LineBox.Slack;
        return p.x < Mathf.Min(at.x, to.x) - r || p.x > Mathf.Max(at.x, to.x) + r || p.y < Mathf.Min(at.y, to.y) - r || p.y > Mathf.Max(at.y, to.y) + r;
    }

    float Dredged(Vector2 p, float h)
    {
        if (h >= 0f || Beside(p)) return h;
        var ab = to - at;
        float t = Mathf.Clamp01(Vector2.Dot(p - at, ab) / Mathf.Max(ab.sqrMagnitude, 1e-3f));
        float across = (at + ab * t - p).magnitude;
        if (across >= radius) return h;
        return Mathf.Lerp(h, Mathf.Min(h, -depth), 1f - IslandShape.Edge(radius * 0.6f, radius, across));
    }

    float Hollowed(Vector2 p, float h)
    {
        float d = (p - at).magnitude;
        if (h >= 0f || d >= radius) return h;
        float w = (1f - IslandShape.Edge(radius * 0.7f, radius, d)) * IslandShape.Edge(-0.6f, -1.5f, h);
        return Mathf.Lerp(h, Mathf.Min(h, -depth), w);
    }
}
