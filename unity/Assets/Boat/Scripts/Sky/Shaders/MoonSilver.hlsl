// The moonlit night in ink-blue and silver (-moon-silver, MoonSilver.cs): the drawn sky's ink (SilverSky), the clouds' dark bodies and silver
// edges (SilverCloud) and the one colour curve both follow (Silvered). Silver is set by the cloud pass and by the skybox that lays it in alone,
// so the sky's probe, and with it the light on the ground and the sea, is drawn without it.
#ifndef BOAT_MOON_SILVER
#define BOAT_MOON_SILVER

static float Silver = 0.0;
static const float SilverInk = 0.002, SilverWhite = 0.4;
static const float3 SilverInkDeep = float3(0.052, 0.125, 1.0), SilverInkLight = float3(0.095, 0.24, 1.0);
static const float SilverDull = 12.0, SilverInkLightFrom = 0.012;
static const float SilverDeep = 0.16, SilverHighest = 0.55, SilverLineFalls = 20.0, SilverRound = 0.8, SilverRoundFalls = 9.0, SilverHalo = 1.2, SilverHaloFalls = 30.0;
static const float SilverBody = 0.15, SilverBase = 0.55, SilverSkin = 1.1, SilverSeeps = 0.42, SilverSeepsLess = 0.4, SilverFormShows = 0.12, SilverThin = 1.9, SilverThick = 0.6, SilverMost = 0.42;
static const float SilverFacing = 0.85, SilverFringe = 6.0, SilverFringeFocus = 7.0, SilverBurn = 55.0, SilverBurnFocus = 32.0;

float3 Silvered(float3 c)
{
    float lum = dot(c, Lum);
    float t = saturate(log2(max(lum, 1e-6) / SilverInk) / log2(SilverWhite / SilverInk));
    float3 hue = float3(0.05 + 0.35 * pow(t, 2.4), 0.13 + 0.42 * pow(t, 1.6), 1.0);
    hue = lerp(hue, float3(1.0, 0.98, 0.93), smoothstep(SilverWhite, 1.0, lum));
    float dull = saturate((1.0 - c.b * dot(hue, Lum) / max(lum, 1e-6)) * SilverDull);
    return lerp(c, hue * (lum / dot(hue, Lum)), Silver * dull);
}

float3 SilverSky(float3 d, float3 moon, float3 c)
{
    float up = saturate(d.y), away = acos(clamp(dot(d, moon), -1.0, 1.0));
    float share = lerp(SilverDeep * lerp(1.0, SilverHighest, up), 1.0, exp(-up * SilverLineFalls))
        + SilverRound * exp(-away * SilverRoundFalls) + SilverHalo * exp(-away * SilverHaloFalls);
    float lum = dot(c, Lum) * share;
    float3 ink = lerp(SilverInkDeep, SilverInkLight, saturate(lum / SilverInkLightFrom));
    return lerp(c, ink * (lum / dot(ink, Lum)), Silver);
}

float3 SilverCloud(float mu, float od, float local, float dens, float3 moonlight)
{
    float toward = saturate(mu);
    float skin = exp(-od * SilverSkin) + SilverSeeps * exp(-od * SilverSeepsLess);
    float scattered = SilverFacing + SilverFringe * pow(toward, SilverFringeFocus) + SilverBurn * pow(toward, SilverBurnFocus);
    float shade = SilverBody * lerp(SilverBase, 1.0, saturate(local * 1.5)) * (0.5 + 1.1 / (1.0 + SilverFormShows * od)) * lerp(SilverThin, SilverThick, saturate(dens));
    float lit = dot(moonlight, Lum) * scattered * skin;
    return Silvered((SilverMost * (1.0 - exp(-lit / SilverMost)) + dot(_AmbientTop, Lum) * shade).xxx);
}

#endif
