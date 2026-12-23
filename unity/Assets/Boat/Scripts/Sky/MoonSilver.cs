using UnityEngine;

// A moonlit night made ink-blue and silver (the look of a moonlit night, off by default; -moon-silver <s> turns it on, s its strength from 0 to 1, 1 when no number follows): with the moon the light and half or more of it lit (less of it below that, none at 15 parts in 100), the drawn sky goes deep ink-blue, lighter along the sea's line and round the moon, the clouds' bodies go darker than it with silver edges toward the moon, and few faint stars show in the clear gaps (SkyCommon.hlsl Silvered, SilverSky and SilverCloud, Sky.shader SilverStars). Nothing of it with no moon, a thin moon or any sun; the sky's reflection probe is drawn without it, so the light on the ground and the sea stays as it was.
public static class MoonSilver
{
    public const string Flag = "-moon-silver";

    public const float ThinMoon = 0.15f, WholeFrom = 0.5f;

    public static float Strength(string[] args)
    {
        int at = System.Array.IndexOf(args, Flag);
        if (at < 0) return 0f;
        if (at + 1 < args.Length && float.TryParse(args[at + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float s)) return Mathf.Clamp01(s);
        return 1f;
    }

    public static float Shown(float strength, float byMoon, float lit) => strength * byMoon * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(ThinMoon, WholeFrom, lit));
}
