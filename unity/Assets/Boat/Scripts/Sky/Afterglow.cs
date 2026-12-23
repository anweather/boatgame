using UnityEngine;

// The afterglow (off by default; -afterglow <s> turns it on, s its share, 1 when no number follows): from the sun on the sea's line to 5 degrees under it the clouds are dark plum with undersides lit crimson to coral near the sun's place, and the sky indigo over mauve over dusty rose, a thin red strip on the line (Afterglow.hlsl, which reads _Afterglow). None of it with the sun NoneAbove degrees up or more, whole by WholeBelow, handed back to the night between HeldTill and GoneBelow; while it is shown it takes over the picture's darks from -sunset-blue (DarksLeft), so the two never darken twice.
public static class Afterglow
{
    public const string Flag = "-afterglow";

    public const float NoneAbove = 1f, WholeBelow = 0f, HeldTill = -5f, GoneBelow = -7f;

    public static float Strength(string[] args)
    {
        int at = System.Array.IndexOf(args, Flag);
        if (at < 0) return 0f;
        if (at + 1 < args.Length && float.TryParse(args[at + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float s)) return Mathf.Clamp01(s);
        return 1f;
    }

    static float Up(float sunY) => Mathf.Asin(Mathf.Clamp(sunY, -1f, 1f)) * Mathf.Rad2Deg;

    static float Eased(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    public static float Share(float strength, float sunY) => strength * (1f - Eased(WholeBelow, NoneAbove, Up(sunY))) * Eased(GoneBelow, HeldTill, Up(sunY));

    public static float DarksLeft(float strength, float sunY) => 1f - Share(strength, sunY);

    public static Vector4 Shown(float strength, float sunY, float dim) => new Vector4(Share(strength, sunY), Mathf.Max(0f, -Up(sunY)), dim, 0f);
}
