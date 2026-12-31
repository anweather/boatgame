using UnityEngine;

// The outer edge of a way cut in a face of rock, as a line of its own (brief 644): so far from the way's middle, more here and less there, with a bite broken out now and then. The planner keeps the ground level up to it (BrokenLedges), and the ground's fine skin moves its nearest corners onto it (FineGround), so that the edge runs as the way runs and not from corner to corner of the ground's grid. It costs no triangle more.
public static class LedgeLine
{
    public const float Least = 0.3f, Lip = 0.55f, Sways = 0.5f, Long = 5.5f, Bite = 0.45f, BiteLong = 2.6f, BiteFrom = 0.16f, Most = 1.05f, Takes = 0.5f;
    const float OtherSide = 311f;

    public static float Off(Vector2 a, Vector2 ab, float half, Vector2 p, out Vector2 away, out float t)
    {
        t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
        var on = a + ab * t;
        float far = (p - on).magnitude;
        away = far > 1e-4f ? (p - on) / far : Vector2.zero;
        return far - half - Past(on, away);
    }

    static float Past(Vector2 on, Vector2 away)
    {
        var side = on + away * 0.5f + Vector2.one * (away.x + away.y * 0.7f > 0f ? OtherSide : 0f);
        float bitten = Mathf.Clamp01((IslandPlan.Noise(side / BiteLong + Vector2.one * 57f) - BiteFrom) * 6f);
        return Mathf.Max(Least, Lip + IslandPlan.Noise(side / Long) * Sways * 2f - Bite * bitten);
    }

    public static float Reaches(Vector2 away, float cell) => Takes * cell * Mathf.Max(Mathf.Abs(away.x), Mathf.Abs(away.y));
}
