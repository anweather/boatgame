using UnityEngine;

// The view from behind and above one's own body (B244): where the camera wants to be for the eyes and the look, how far a wall, a sail or the ground lets it go back, kept over the sea, and eased back out once the way is clear. The aim stays the eyes'. Plain C#, built in the core.
public static class ThirdPerson
{
    public const float Back = 3f, Over = 0.45f, Room = 0.25f, AboveSea = 0.35f, EasesOut = 0.35f;

    public static Vector3 Pivot(Vector3 eyes) => eyes + Vector3.up * Over;

    public static Vector3 Behind(Quaternion look) => look * Vector3.back;

    public static Vector3 Wanted(Vector3 eyes, Quaternion look) => Pivot(eyes) + Behind(look) * Back;

    public static float Allowed(float wanted, float hit) => Mathf.Max(0f, Mathf.Min(wanted, hit - Room));

    public static float Eased(float now, float allowed, float dt) =>
        allowed <= now ? allowed : now + (allowed - now) * (1f - Mathf.Exp(-Mathf.Max(0f, dt) / EasesOut));

    public static Vector3 OverTheSea(Vector3 at, float sea) => at.y < sea + AboveSea ? new Vector3(at.x, sea + AboveSea, at.z) : at;

    public static float InRoom(Vector3 from, Vector3 way, float most, Vector3 middle, float radius, float top)
    {
        float best = most;
        if (way.y > 1e-6f) best = Mathf.Min(best, Mathf.Max(0f, (top - from.y) / way.y));
        float px = from.x - middle.x, pz = from.z - middle.z, a = way.x * way.x + way.z * way.z;
        if (a < 1e-9f) return best;
        float b = 2f * (px * way.x + pz * way.z), c = px * px + pz * pz - radius * radius;
        float root = b * b - 4f * a * c;
        if (root < 0f) return best;
        float t = (-b + Mathf.Sqrt(root)) / (2f * a);
        return Mathf.Min(best, Mathf.Max(0f, t));
    }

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
