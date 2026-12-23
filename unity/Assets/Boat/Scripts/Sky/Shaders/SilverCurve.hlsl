// The one colour curve of the moonlit night (-moon-silver, MoonSilver.cs): a colour's hue taken from its brightness alone, ink-blue where dark, silver
// where bright. The sky and its clouds follow it (MoonSilver.hlsl), and the water that mirrors them (Sea.shader).
#ifndef BOAT_SILVER_CURVE
#define BOAT_SILVER_CURVE

static const float3 SilverLum = float3(0.2126, 0.7152, 0.0722);
static const float SilverInk = 0.002, SilverWhite = 0.4, SilverDull = 12.0;

float3 SilverTinted(float3 c, float share)
{
    float lum = dot(c, SilverLum);
    float t = saturate(log2(max(lum, 1e-6) / SilverInk) / log2(SilverWhite / SilverInk));
    float3 hue = float3(0.05 + 0.35 * pow(t, 2.4), 0.13 + 0.42 * pow(t, 1.6), 1.0);
    hue = lerp(hue, float3(1.0, 0.98, 0.93), smoothstep(SilverWhite, 1.0, lum));
    float dull = saturate((1.0 - c.b * dot(hue, SilverLum) / max(lum, 1e-6)) * SilverDull);
    return lerp(c, hue * (lum / dot(hue, SilverLum)), share * dull);
}

#endif
