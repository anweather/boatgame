using UnityEngine;

// The open-water way in to a great city's quay for the testing sail-in (C68, C71; the user: "about five minutes' sail from the city at plain speed", "teleport sets a fair wind"): from the quay's end, out on bearings within MostOff of its seaward way every Every degrees, the first deep one (no ground over Shallowest within Beside of the line, from Clear out to the start), nearest the seaward way, and a wind for it on the quarter, Quarter off the way in, from the open sea's side; plain, any thread.
public static class CityApproach
{
    public const float MostOff = 170f, Every = 5f, Shallowest = -3f, Beside = 15f, Clear = 40f, Step = 10f;

    public const float Quarter = 45f, Bay = 300f;

    public static bool Fair(Vector2 quayEnd, Vector2 seaward, float metres, System.Func<Vector2, float> height, out Vector2 at, out Vector2 heading, out Vector2 windToward)
    {
        var sea = seaward.normalized;
        at = quayEnd + sea * metres;
        heading = -sea;
        bool found = false;
        for (float a = 0f; a <= MostOff && !found; a += Every)
            foreach (float s in a == 0f ? new[] { 1f } : new[] { 1f, -1f })
            {
                var d = Turned(sea, a * s);
                if (!Deep(quayEnd, d, metres, height)) continue;
                at = quayEnd + d * metres;
                heading = -d;
                found = true;
                break;
            }
        var left = Turned(heading, Quarter);
        var right = Turned(heading, -Quarter);
        windToward = Vector2.Angle(left, -sea) <= Vector2.Angle(right, -sea) ? left : right;
        return found;
    }

    static Vector2 Turned(Vector2 v, float degrees)
    {
        float r = degrees * Mathf.Deg2Rad;
        return new Vector2(v.x * Mathf.Cos(r) - v.y * Mathf.Sin(r), v.x * Mathf.Sin(r) + v.y * Mathf.Cos(r));
    }

    static bool Deep(Vector2 from, Vector2 d, float metres, System.Func<Vector2, float> height)
    {
        var side = new Vector2(-d.y, d.x);
        for (float t = Clear; t <= metres; t += Step)
            for (int k = -1; k <= 1; k++)
                if (height(from + d * t + side * (k * Beside)) > Shallowest) return false;
        return true;
    }
}
