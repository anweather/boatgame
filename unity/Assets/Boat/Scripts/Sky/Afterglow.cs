using UnityEngine;

// The afterglow (off by default; -afterglow <s> turns it on, s its share, 1 when no number follows): from the sun's setting to 5 degrees under the line the clouds are dark plum with undersides lit crimson to coral near the sun's place, and the sky indigo over mauve over dusty rose, a thin red strip on the line (Afterglow.hlsl, which reads _Afterglow). It comes from the moment the disc touches the line (NoneAbove degrees up) until some ten seconds after it is gone (WholeBelow), so orange turns to rose over the whole of the setting, and goes between HeldTill and GoneBelow, by when the air's own red is spent and cannot come back from under it; while it is shown it takes over the picture's darks from -sunset-blue (DarksLeft), so the two never darken twice.
public static class Afterglow
{
    public const string Flag = "-afterglow";

    public const float NoneAbove = 1.6f, WholeBelow = -3.5f, HeldTill = -5f, GoneBelow = -10f;

    public static float Strength(string[] args) => AllLooks.Strength(args, Flag, most: 1f);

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
