using UnityEngine;

public static class CrewSums
{
    public const float KneelHigh = 0.55f;
    public const float CatchesUp = 0.5f;

    public static float Hop(float speed, float t) => t <= 0f ? 0f : Mathf.Max(0f, speed * t - 4.905f * t * t);

    public static float Floor(BoatDesign d) => d.awash ? 0.02f : d.deckBelow > 0f ? -d.deckBelow : -d.depth * 0.7f;

    public static float BodyPace(float times) => 1f / Mathf.Max(1f, times);

    public static float Behind(float behind, float step, float cycle, float times, float realSeconds)
    {
        if (times > 1f) behind += step * (1f - BodyPace(times));
        else behind = Within(behind, cycle) * Mathf.Exp(-Mathf.Max(0f, realSeconds) / CatchesUp);
        return Within(behind, cycle);
    }

    static float Within(float behind, float cycle) => cycle > 0f ? Mathf.Repeat(behind + cycle * 0.5f, cycle) - cycle * 0.5f : behind;

    public static float Cut(Vector3 from, Vector3 to, Vector3 a, Vector3 b, Vector3 c)
    {
        var way = to - from;
        Vector3 ab = b - a, ac = c - a;
        var p = Vector3.Cross(way, ac);
        float det = Vector3.Dot(ab, p);
        if (Mathf.Abs(det) < 1e-9f) return float.PositiveInfinity;
        float inv = 1f / det;
        var s = from - a;
        float u = Vector3.Dot(s, p) * inv;
        if (u < 0f || u > 1f) return float.PositiveInfinity;
        var q = Vector3.Cross(s, ab);
        float v = Vector3.Dot(way, q) * inv;
        if (v < 0f || u + v > 1f) return float.PositiveInfinity;
        float t = Vector3.Dot(ac, q) * inv;
        return t >= 0f && t <= 1f ? t : float.PositiveInfinity;
    }

    public static float GridCut(Vector3 from, Vector3 to, Vector3[] points, int across, int up)
    {
        float best = float.PositiveInfinity;
        if (points == null || points.Length < (across + 1) * (up + 1)) return best;
        for (int j = 0; j < up; j++)
            for (int i = 0; i < across; i++)
            {
                int a = j * (across + 1) + i, b = a + 1, c = a + across + 1, d = c + 1;
                best = Mathf.Min(best, Mathf.Min(Cut(from, to, points[a], points[c], points[b]), Cut(from, to, points[b], points[c], points[d])));
            }
        return best;
    }
}
