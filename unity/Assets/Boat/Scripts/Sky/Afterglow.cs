using UnityEngine;

// The afterglow (on since D65; -afterglow <s> sets its share, -not afterglow leaves it out): from the sun's setting to 5 degrees under the line the clouds are one soft body each, dark blue-grey at the foot and rose toward the sun's place, and the sky indigo over mauve over dusty rose, a thin red strip on the line (Afterglow.hlsl, which reads _Afterglow). It comes from the moment the disc touches the line (NoneAbove degrees up) until some ten seconds after it is gone (WholeBelow), so orange turns to rose over the whole of the setting, and goes between HeldTill and GoneBelow, by when the air's own red is spent and cannot come back from under it; while it is shown it takes over the picture's darks from -sunset-blue (DarksLeft), so the two never darken twice.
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

    public static float Share(float strength, float sunY, float clear = 0f) => strength * (1f - Eased(Mathf.Lerp(WholeBelow, ClearEvening.WholeBelow, clear), NoneAbove, Up(sunY))) * Eased(GoneBelow, HeldTill, Up(sunY));

    public static float DarksLeft(float strength, float sunY, float clear = 0f) => 1f - Share(strength, sunY, clear);

    public static Vector4 Shown(float strength, float sunY, float dim, float clear = 0f) => new Vector4(Share(strength, sunY, clear), Mathf.Max(0f, -Up(sunY)), dim, clear);
}
