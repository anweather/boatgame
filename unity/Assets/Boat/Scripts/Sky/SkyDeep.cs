using UnityEngine;

// The clear sky deepened upward (#1519, on by default since the user took it on 2026-12-22; -sky-flat turns it off, -sky-deep <s> sets its strength): the air's own colour is a fair sum of the light, but drawn straight it reads as one flat mid blue from mid sky up, since the top is only about half as bright as the line and nothing gives it the contrast a camera or an eye set for the bright line does. Each colour darker than the mean horizon's is taken down by a power of its share of the horizon's brightness (Darkening) and its channels spread apart by a power of their share of the brightest (Richening) as it falls, so the pale band on the line stays as it was and the sky deepens and saturates toward the top; it fades out as the sun sets (SunShare). The sky's shader does it to the drawn sky (SkyCommon.hlsl SkyDeepened) and the sky does the same to its light on the clouds (Sky.Air), so the clouds, the sea and the land take the light of the sky drawn.
public static class SkyDeep
{
    public const string Flag = "-sky-deep", Flat = "-sky-flat";

    public const float Darkening = 0.55f, Richening = 0.45f, SunGoneBelow = -0.1f, SunUpFrom = 0.05f;

    public static float Strength(string[] args)
    {
        if (System.Array.IndexOf(args, Flat) >= 0) return 0f;
        int at = System.Array.IndexOf(args, Flag);
        if (at < 0) return 1f;
        if (at + 1 < args.Length && float.TryParse(args[at + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float s)) return Mathf.Max(0f, s);
        return 1f;
    }

    public static float SunShare(float sunY)
    {
        float t = Mathf.Clamp01((sunY - SunGoneBelow) / (SunUpFrom - SunGoneBelow));
        return t * t * (3f - 2f * t);
    }

    public static Vector2 Powers(float strength, float sunY) => new Vector2(Darkening, Richening) * (strength * SunShare(sunY));

    static float Luminance(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;

    public static Vector3 Deepened(Vector3 c, Vector3 horizon, Vector2 powers)
    {
        if (powers.x <= 0f && powers.y <= 0f) return c;
        float t = Mathf.Clamp01(Luminance(c) / Mathf.Max(Luminance(horizon), 1e-6f));
        float most = Mathf.Max(c.x, Mathf.Max(c.y, c.z), 1e-6f);
        float dark = Mathf.Pow(t, powers.x), rich = powers.y * (1f - t);
        return new Vector3(
            c.x * dark * Mathf.Pow(Mathf.Max(c.x / most, 1e-4f), rich),
            c.y * dark * Mathf.Pow(Mathf.Max(c.y / most, 1e-4f), rich),
            c.z * dark * Mathf.Pow(Mathf.Max(c.z / most, 1e-4f), rich));
    }
}
