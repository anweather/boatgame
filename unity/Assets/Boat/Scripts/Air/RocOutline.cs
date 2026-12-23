using UnityEngine;

// The outline of the giant bird seen from under it, soaring (K43): wings held out with their end feathers spread, a wedge of a tail and a short head, flying toward +y, a wing tip to a wing tip 2 across. Inside(p) is how deep a point is within it (below 0 outside), from which the sun's breadth softens the shadow's edge.
public static class RocOutline
{
    static readonly Vector2[] Half =
    {
        new(0f, 0.36f), new(0.035f, 0.33f), new(0.055f, 0.27f), new(0.06f, 0.215f), new(0.13f, 0.2f), new(0.26f, 0.255f), new(0.42f, 0.29f), new(0.56f, 0.275f), new(0.7f, 0.275f),
        new(0.83f, 0.3f), new(0.89f, 0.29f), new(0.79f, 0.215f), new(0.93f, 0.215f), new(0.975f, 0.19f), new(0.82f, 0.135f), new(0.965f, 0.115f), new(1f, 0.085f), new(0.82f, 0.06f),
        new(0.95f, 0.02f), new(0.975f, -0.01f), new(0.78f, -0.01f), new(0.885f, -0.07f), new(0.9f, -0.1f), new(0.7f, -0.065f), new(0.52f, -0.09f), new(0.34f, -0.075f), new(0.18f, -0.1f), new(0.085f, -0.15f),
        new(0.075f, -0.22f), new(0.16f, -0.43f), new(0.09f, -0.455f), new(0f, -0.465f),
    };

    public static int Points => Half.Length * 2 - 2;

    public static Vector2 Point(int k) => k < Half.Length ? Half[k] : new Vector2(-Half[Points - k].x, Half[Points - k].y);

    public const float Reach = 1.02f;

    public static float Inside(Vector2 p)
    {
        p.x = Mathf.Abs(p.x);
        float best = float.MaxValue;
        bool within = false;
        for (int k = 0; k < Half.Length; k++)
        {
            var a = Half[k];
            var b = Half[(k + 1) % Half.Length];
            if (a.y > p.y != b.y > p.y && p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x) within = !within;
            if (k == Half.Length - 1) continue;
            var ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            best = Mathf.Min(best, (a + ab * t - p).sqrMagnitude);
        }
        return within ? Mathf.Sqrt(best) : -Mathf.Sqrt(best);
    }
}
