using UnityEngine;

// How a great site shapes its island's ground (D27): a city levels its land in terraces stepping up toward the hills that stay round it, and dredges a harbour off its shore; a castle stands its land up into a flat-topped crag; a tower raises a knoll; a temple, a labyrinth or a library lays a level platform. Each is a change to the height at a point, applied after the island's own shape, so the ground, the checks and the drawing all see the same island.
public enum EarthworkKind
{
    Level,
    Crag,
    Harbour,
}

public sealed class Earthwork
{
    public EarthworkKind kind;
    public Vector2 at;
    public float radius, rim = 30f, level, depth = 4f, terrace = 0f;
    public int terraces;

    public float Apply(Vector2 p, float h)
    {
        float d = (p - at).magnitude;
        switch (kind)
        {
            case EarthworkKind.Level:
            {
                if (h <= 0f || d >= radius + rim) return h;
                float target = level;
                if (terraces > 0)
                {
                    float band = radius / (terraces + 1);
                    float stepUp = Mathf.Floor(d / band);
                    float within = d / band - stepUp;
                    target += terrace * (stepUp + IslandShape.Edge(0.82f, 1f, within));
                }
                return Mathf.Lerp(h, target, 1f - IslandShape.Edge(radius, radius + rim, d));
            }
            case EarthworkKind.Crag:
            {
                if (h <= 0f || d >= radius) return h;
                float w = 1f - IslandShape.Edge(radius * 0.55f, radius, d);
                return Mathf.Max(h, Mathf.Lerp(h, level, w));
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
