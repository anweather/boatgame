using UnityEngine;

// The steps of the sky's drawing that the shaders do and the game's plain code does not have, ported for experiment #1549 from SkyCommon.hlsl (UnderWhite, the low sun's warmth toward the sun in Atmosphere()), SkyOver.hlsl (a fog's greying, _FogLook.z) and ToneCurve.shader with ToneCurve.cs's numbers (ToneCurve.cs is not in the core's build), and the screen's sRGB.
public static class ShaderSteps
{
    public const float AirShoulderFrom = 0.8f, SunLowFrom = 0.1f, LowestRise = 0.02f;
    public const float ToneKnee = 0.75f, ToneWhiteSpread = 0.6f;
    public static readonly Vector3 LowSunWarmth = new(1f, 0.62f, 0.36f);

    public static Vector3 UnderWhite(Vector3 c)
    {
        float most = Mathf.Max(c.x, Mathf.Max(c.y, c.z));
        if (most <= AirShoulderFrom) return c;
        float span = 1f - AirShoulderFrom;
        float held = AirShoulderFrom + span * (1f - Mathf.Exp(-(most - AirShoulderFrom) / span));
        return c * (held / most);
    }

    public static Vector3 Warmed(Vector3 c, Vector3 view, Vector3 sun)
    {
        float low = 1f - Mathf.Clamp01(sun.y / SunLowFrom);
        float nu = Mathf.Clamp01(Vector3.Dot(view, sun));
        float w = low * nu * nu * nu * nu;
        return new Vector3(c.x * Mathf.Lerp(1f, LowSunWarmth.x, w), c.y * Mathf.Lerp(1f, LowSunWarmth.y, w), c.z * Mathf.Lerp(1f, LowSunWarmth.z, w));
    }

    public static Vector3 Fogged(Vector3 c, Vector3 view, Vector3 haze, float fogDepth)
    {
        if (fogDepth <= 0f) return c;
        return Vector3.Lerp(haze, c, Mathf.Exp(-fogDepth / Mathf.Max(view.y, LowestRise)));
    }

    public static Vector3 Toned(Vector3 c)
    {
        c = new Vector3(Mathf.Max(c.x, 0f), Mathf.Max(c.y, 0f), Mathf.Max(c.z, 0f));
        float m = Mathf.Max(c.x, Mathf.Max(c.y, c.z));
        float k = ToneKnee;
        float held = m <= k ? m : k + (1f - k) * (1f - Mathf.Exp(-(m - k) / (1f - k)));
        var kept = m > 1e-5f ? c * (held / m) : c;
        float toWhite = m <= 1f ? 0f : 1f - Mathf.Exp(-(m - 1f) / ToneWhiteSpread);
        return Vector3.Lerp(kept, Vector3.one * held, toWhite);
    }

    public static float Srgb(float linear)
    {
        float c = Mathf.Clamp01(linear);
        return 255f * (c <= 0.0031308f ? 12.92f * c : 1.055f * Mathf.Pow(c, 1f / 2.4f) - 0.055f);
    }

    public static float Linear(float gamma) => gamma <= 0.04045f ? gamma / 12.92f : Mathf.Pow((gamma + 0.055f) / 1.055f, 2.4f);
}
