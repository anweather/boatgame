using UnityEngine;

// Haze that lies low (-low-haze, on for everybody by AllNew): the haze over the sea is even up to Even metres and thins above it, a half less for every 830 m, as the sky's own does (Atmosphere.MieHeight), so a mountain's foot goes pale first and its head stands clear. Of the air's one thinning a metre (Air.Linear) the clear air's own part is ClearAlone's, thinning far more slowly; the rest is haze. What a line of sight meets of each is the whole line's mean from the eye to the place, in one step (Met, ThinnedClear), with the world's curve lowering the line's middle. Under Even at both ends nothing is other than without it; rain, fog and the water's own haze (Air.Gaussian) are not asked. Air.hlsl does the same sum by the same numbers (LOW_HAZE, _AirLow).
public static class LowHaze
{
    public const string Flag = "-low-haze", Keyword = "LOW_HAZE", Define = "BOAT_LOW_HAZE";

    public const float Even = 100f, High = 1200f, ClearHigh = 8000f, ClearAlone = 75000f, Level = 1f;

#if BOAT_LOW_HAZE
    public static readonly bool InThisBuild = true;
#else
    public static readonly bool InThisBuild = false;
#endif

    public static bool Asked { get; } = CommandLine.Has(Flag);

    public static bool Built(bool withTheKeyword, bool asked) => asked || !withTheKeyword;

    public static float Left(float high) => Mathf.Exp(-Mathf.Max(high - Even, 0f) / High);

    public static float Under(float high) => Mathf.Min(high, Even) + High * (1f - Left(high));

    public static float Met(float eye, float high, float flat, float bend)
    {
        float rise = high - eye, mean = Mathf.Abs(rise) < Level ? Left(high) : (Under(high) - Under(eye)) / rise;
        return Mathf.Min(mean * (1f + flat * flat * Curved(bend)), 1f);
    }

    public static float ThinnedClear(float eye, float high, float flat, float bend)
    {
        float thins = Mathf.Max(high + eye - 2f * Even, 0f) * (0.5f / ClearHigh);
        return Mathf.Min((1f - thins * (1f - 0.5f * thins)) * (1f + flat * flat * Curved(bend) * (High / ClearHigh)), 1f);
    }

    static float Curved(float bend) => bend / (12f * High);

    public static float Share(in Air air) => air.under ? 0f : Mathf.Max(air.Linear - 1f / ClearAlone, 0f);

    public static float LinearTo(in Air air, float eye, float high, float flat, float bend)
    {
        float low = Share(air);
        return (air.Linear - low) * ThinnedClear(eye, high, flat, bend) + low * Met(eye, high, flat, bend);
    }

    public static Air Toward(Air air, float eye, float top) => Asked ? Thinned(air, eye, top) : air;

    public static Air Thinned(Air air, float eye, float top)
    {
        if (!air.under && air.reach > 0f) air.reach = 1f / LinearTo(air, eye, Mathf.Max(top, 0f), 0f, 0f);
        return air;
    }

    public static float Seen(in Air air, float eye, float high, float flat, float bend)
    {
        float dist = Mathf.Sqrt(flat * flat + (high - eye) * (high - eye)), thick = Mathf.Max(dist - (air.under ? 0f : air.nearClear), 0f) * air.Gaussian;
        return Mathf.Exp(-dist * LinearTo(air, eye, high, flat, bend) - thick * thick);
    }

    public static Vector4 Shaders(in Air air, float eye, float bend) => new(Share(air), Under(eye), eye, Curved(bend));
}
