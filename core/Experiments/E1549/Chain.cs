using System;
using UnityEngine;

// The sky's colour from the air's sums to the screen, a step at a time, as Sky.cs and the sky's shaders work it out in fair dry air with no cloud (experiment #1549): the air marched from the eye (the sky table's march, Atmosphere.Sky), the view brightened at dusk (Sky.Air's adapt, twice), the sun's own tint, the sky deepened upward (SkyDeep), held under white, warmed toward a low sun, a fog's greying, the tone curve and the screen's sRGB.
public sealed class Chain
{
    public const float EyeKm = 0.002f, Exposure = 14f, SunIntensity = 1.25f;
    public const int TableSteps = 24;
    public static readonly string[] StepNames = { "air once", "air", "brightened", "sun tint", "deepened", "held", "warmed", "fogged", "toned" };
    public static readonly Vector3 SunBaseGamma = new(1f, 0.95f, 0.86f);

    public string name = "today";
    public float haze = 1f, ozone = 1f, deep = 1f, fogDepth = 0f;
    public Func<float, float, float> deepFade;
    public Func<Vector3, Vector3, Vector3, Vector3> afterDeep;
    public Func<Vector3, float, float, Vector3> skyTint;

    AirSplit air;
    static float noonHorizon = -1f;

    AirSplit Air => air ??= haze == 1f && ozone == 1f ? Shared : new AirSplit(haze, ozone);
    static AirSplit shared;
    static AirSplit Shared => shared ??= new AirSplit();

    public static Vector3 SunBase => new(ShaderSteps.Linear(SunBaseGamma.x), ShaderSteps.Linear(SunBaseGamma.y), ShaderSteps.Linear(SunBaseGamma.z));

    static float Luminance(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;

    Vector3 GameSky(Vector3 view, Vector3 sun) => Air.Sky(view, sun, 0.001f, 32).All;

    public struct Light
    {
        public Vector3 sun, horizonMean, sunLight;
        public float adapt;
    }

    public Light LightFor(Vector3 sun)
    {
        if (noonHorizon < 0f) noonHorizon = Luminance(Atmosphere.Sky(new Vector3(1f, 0.035f, 0f).normalized, Sky.SunDirection(12f, Sky.DefaultLatitude)));
        Vector3 sum = Vector3.zero;
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            sum += GameSky(new Vector3(Mathf.Cos(a), 0.035f, Mathf.Sin(a)).normalized, sun);
        }
        var l = new Light { sun = sun, horizonMean = sum / 8f };
        l.adapt = Mathf.Clamp(Mathf.Sqrt(noonHorizon / Mathf.Max(Luminance(l.horizonMean), 1e-6f)), 1f, 8f);
        l.sunLight = SunBase * (SunIntensity * l.adapt);
        return l;
    }

    public Vector3[] Steps(Vector3 view, Light l)
    {
        var parts = Air.Sky(view, l.sun, EyeKm, TableSteps);
        var steps = new Vector3[StepNames.Length];
        float noonGain = Exposure * SunIntensity;
        float gain = noonGain * l.adapt * l.adapt;
        steps[0] = (parts.gas + parts.haze) * gain;
        steps[1] = parts.All * noonGain;
        steps[2] = parts.All * gain;
        var sunOnSky = skyTint != null ? skyTint(l.sunLight, l.sun.y, Vector3.Dot(view, l.sun)) : l.sunLight;
        var sunOnHorizon = skyTint != null ? skyTint(l.sunLight, l.sun.y, 0f) : l.sunLight;
        var unheld = Mul(parts.All * (Exposure * l.adapt), sunOnSky);
        steps[3] = unheld;
        var horizon = Mul(l.horizonMean, sunOnHorizon) * (Exposure * l.adapt);
        float fade = deepFade != null ? deepFade(deep, l.sun.y) : deep * SkyDeep.SunShare(l.sun.y);
        var deepened = SkyDeep.Deepened(unheld, horizon, new Vector2(SkyDeep.Darkening, SkyDeep.Richening) * fade);
        if (afterDeep != null) deepened = afterDeep(deepened, unheld, horizon);
        steps[4] = deepened;
        steps[5] = ShaderSteps.UnderWhite(deepened);
        steps[6] = ShaderSteps.Warmed(steps[5], view, l.sun);
        steps[7] = ShaderSteps.Fogged(steps[6], view, horizon, fogDepth);
        steps[8] = ShaderSteps.Toned(steps[7]);
        return steps;
    }

    public AirSplit.Parts Parts(Vector3 view, Vector3 sun) => Air.Sky(view, sun, EyeKm, TableSteps);

    public static Vector3 Mul(Vector3 a, Vector3 b) => new(a.x * b.x, a.y * b.y, a.z * b.z);

    public static Vector3 Screen(Vector3 linear) => new(ShaderSteps.Srgb(linear.x), ShaderSteps.Srgb(linear.y), ShaderSteps.Srgb(linear.z));

    public static Vector3 Bytes(Vector3 linear)
    {
        var s = Screen(linear);
        return new Vector3(Mathf.Round(s.x), Mathf.Round(s.y), Mathf.Round(s.z));
    }

    public static float Saturation(Vector3 bytes)
    {
        float most = Mathf.Max(bytes.x, Mathf.Max(bytes.y, bytes.z)), least = Mathf.Min(bytes.x, Mathf.Min(bytes.y, bytes.z));
        return most <= 0f ? 0f : (most - least) / most;
    }

    public static float Hue(Vector3 c)
    {
        float most = Mathf.Max(c.x, Mathf.Max(c.y, c.z)), least = Mathf.Min(c.x, Mathf.Min(c.y, c.z)), d = most - least;
        if (d <= 0f) return 0f;
        float h = most == c.x ? (c.y - c.z) / d % 6f : most == c.y ? (c.z - c.x) / d + 2f : (c.x - c.y) / d + 4f;
        h *= 60f;
        return h < 0f ? h + 360f : h;
    }

    public static float LinearSaturation(Vector3 c)
    {
        float most = Mathf.Max(c.x, Mathf.Max(c.y, c.z)), least = Mathf.Min(c.x, Mathf.Min(c.y, c.z));
        return most <= 0f ? 0f : (most - least) / most;
    }

    public static string Hex(Vector3 bytes) => $"#{(int)bytes.x:x2}{(int)bytes.y:x2}{(int)bytes.z:x2}";
}
