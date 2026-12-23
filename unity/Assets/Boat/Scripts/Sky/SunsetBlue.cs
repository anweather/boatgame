using UnityEngine;

// The blue kept in a low sun's sky, and its darks deep (experiment #1549, off by default; -sunset-blue <s> turns it on, s its strength, 1 when no number follows): the sun light's warm colour is multiplied into the air's own light, which costs the sky away from a low sun two fifths of its blue, so its share of that colour is eased to a white of the same brightness as the sun goes from UntintedNone to UntintedWhole up, but not toward the sun (SkyCommon.hlsl SkyTinted); and with the sun low the picture's tones under Pivot are drawn down by a power of their share of it, never under Least of themselves, their colours spread a little apart, as an eye or a camera set for the bright glow sees them (ToneCurve.shader; the higher up a look goes the less of it, so the top of the sky stays a deep blue and not black), gone again as the sun sets so the dusk and the night are as before.
public static class SunsetBlue
{
    public const string Flag = "-sunset-blue";

    public const float UntintedWhole = 3f, UntintedNone = 12f, Pivot = 0.6f, Deepening = 0.45f, Least = 0.2f, DeepNone = 16f, DeepWhole = 6f, DeepFrom = -1f, DeepGone = -5f;

    public static float Strength(string[] args)
    {
        int at = System.Array.IndexOf(args, Flag);
        if (at < 0) return 0f;
        if (at + 1 < args.Length && float.TryParse(args[at + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float s)) return Mathf.Max(0f, s);
        return 1f;
    }

    static float Between(float from, float to, float sunY)
    {
        float a = Mathf.Sin(from * Mathf.Deg2Rad), b = Mathf.Sin(to * Mathf.Deg2Rad);
        float t = Mathf.Clamp01((sunY - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    public static float Untinted(float strength, float sunY) => Mathf.Clamp01(strength) * (1f - Between(UntintedWhole, UntintedNone, sunY));

    public static float Deepened(float strength, float sunY) => strength * Deepening * (1f - Between(DeepWhole, DeepNone, sunY)) * Between(DeepGone, DeepFrom, sunY);

    public static Vector3 Tint(Vector3 light, float share) => Vector3.Lerp(light, Vector3.one * (0.2126f * light.x + 0.7152f * light.y + 0.0722f * light.z), share);
}
