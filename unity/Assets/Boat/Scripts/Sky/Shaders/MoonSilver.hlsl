// The moonlit night's one colour curve (-moon-silver, MoonSilver.cs), from ink-blue in the dark to silver in the light: the sky and the clouds take it in SkyCommon.hlsl, the water in Sea.shader, so the sea's night belongs to the sky's.
#ifndef BOAT_MOON_SILVER
#define BOAT_MOON_SILVER

float _MoonSilver;
static const float SilverInk = 0.002, SilverWhite = 0.4, WaterKept = 0.55;
static const float3 SilverLum = float3(0.2126, 0.7152, 0.0722);

float3 SilverHue(float lum)
{
    float t = saturate(log2(max(lum, 1e-6) / SilverInk) / log2(SilverWhite / SilverInk));
    float3 hue = float3(0.05 + 0.35 * pow(t, 2.4), 0.13 + 0.42 * pow(t, 1.6), 1.0);
    return lerp(hue, float3(1.0, 0.98, 0.93), smoothstep(SilverWhite, 1.0, lum));
}

half3 MoonlitWater(half3 c, float kept)
{
    float lum = dot(c, SilverLum) * kept;
    float3 hue = SilverHue(lum);
    return (half3)lerp(c, hue * (lum / dot(hue, SilverLum)), _MoonSilver);
}

#endif
