using UnityEngine;

// The open-water way in to a great city's quay (C68, the user: "about five minutes' sail from the city at plain speed ... upwind or across the wind so the boat can lay the quay without tacking, heading at it"): from the quay's end, out on bearings within MostOff of its seaward way every Every degrees, of those deep (no ground over Shallowest within Beside of the line, from Clear out to the start) and whose way back to the quay runs no closer to the wind than MostToWind (a raft sails it without tacking: its square sail holds it no higher than about the quarter), the one nearest Best off the wind's way; plain, any thread.
public static class CityApproach
{
    public const float MostOff = 170f, Every = 5f, Shallowest = -3f, Beside = 15f, Clear = 40f, Step = 10f, MostToWind = 70f, Best = 15f;

    public static bool Find(Vector2 quayEnd, Vector2 seaward, Vector2 windToward, float metres, System.Func<Vector2, float> height, out Vector2 at, out Vector2 heading, out float offWind)
    {
        at = default;
        heading = default;
        offWind = float.NaN;
        var sea = seaward.normalized;
        var wind = windToward.sqrMagnitude > 1e-6f ? windToward.normalized : -sea;
        float best = float.MaxValue;
        for (float a = 0f; a <= MostOff; a += Every)
            foreach (float s in a == 0f ? new[] { 1f } : new[] { 1f, -1f })
            {
                float r = a * s * Mathf.Deg2Rad;
                var d = new Vector2(sea.x * Mathf.Cos(r) - sea.y * Mathf.Sin(r), sea.x * Mathf.Sin(r) + sea.y * Mathf.Cos(r));
                if (!Deep(quayEnd, d, metres, height)) continue;
                float off = Vector2.Angle(-d, wind);
                if (off > MostToWind) continue;
                float score = Mathf.Abs(off - Best) + a * 0.25f;
                if (score >= best) continue;
                best = score;
                at = quayEnd + d * metres;
                heading = -d;
                offWind = off;
            }
        return best < float.MaxValue;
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
