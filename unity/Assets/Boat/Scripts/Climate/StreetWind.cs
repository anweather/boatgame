using UnityEngine;

// The wind in a street between two walls of rock, the one rule of it for a chasm (brief 421) and for the gap between two needles (brief 427): it runs along the street, whichever of its two ways the open wind leans to, the harder the narrower, and a wind square to it leaves it all but still. A plain sum of the open wind, the street's way and its width; the numbers are the island cut in two's.
public static class StreetWind
{
    public const float AlongFrom = 0.2f, AlongWhole = 0.62f, StillLeft = 0.1f, LeastSqueezed = 1.12f, MostSqueezed = 1.55f, WideMouth = 34f;

    public static float Along(Vector2 toward, Vector2 street)
    {
        float t = Mathf.Clamp01((Mathf.Abs(Vector2.Dot(toward, street)) - AlongFrom) / (AlongWhole - AlongFrom));
        return t * t * (3f - 2f * t);
    }

    public static float Squeezed(float wide) => Mathf.Clamp(Mathf.Sqrt(WideMouth / Mathf.Max(wide, 1f)), LeastSqueezed, MostSqueezed);

    public static Vector2 Way(Vector2 toward, Vector2 street) => Vector2.Dot(toward, street) < 0f ? -street : street;

    public static Vector2 Between(Vector2 open, Vector2 street, float wide)
    {
        float strong = open.magnitude;
        if (strong < 1e-6f) return Vector2.zero;
        var toward = open / strong;
        return Vector2.Lerp(open * StillLeft, Way(toward, street) * (strong * Squeezed(wide)), Along(toward, street));
    }
}
