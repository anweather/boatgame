// The sky as it is drawn over the horizon (F25, D20, unity/docs/sky-and-light.md "The far haze"): the air on a bearing, the deck over it and the haze under it, the clouds and the rain laid in, the sun breaking through, a fog's and a storm's murk; the skybox (Sky.shader) draws every pixel over the line with it, and the cloud pass (CloudPass.shader, its Line pass) draws the ring of bearings just over the line with it, which is the far haze every shader under the line reads (Air.hlsl's FarHaze). One sum, so the sky over the line and the haze under it are the same colour.
#ifndef BOAT_SKY_OVER
#define BOAT_SKY_OVER

float4 _FogLook;
#include "FogDrifts.hlsl"
float4 _SkyHere;
static const float GloomDims = 0.55, DryDeckHaze = 0.12, MurkDepth = 0.4, LowestRise = 0.02;
static const float BreakHazeInFront = 0.6, BreakHazePhase = 0.8;

static const float CurtainsAway = 15000.0, CurtainsWide = 4200.0, CurtainsNarrow = 1800.0, CurtainsWarp = 1.6, CurtainsDark = 0.42, CurtainsGapLight = 0.15;
static const float CurtainsTopLow = 0.02, CurtainsTopHigh = 0.085, CurtainsLean = 0.5;
static const float CurtainsStreakAcross = 90.0, CurtainsStreakDown = 40.0, CurtainsStreak = 0.12;
static const float CurtainsFootLow = 0.001, CurtainsFootHigh = 0.006;

float2 CurtainsFar(float3 d)
{
    float2 way = d.xz / max(length(d.xz), 1e-4);
    return _WorldSpaceCameraPos.xz + way * CurtainsAway + _CloudWind.xz + _CloudBy.xz + _CloudWindDir * (max(d.y, 0.0) * CurtainsAway * CurtainsLean);
}

float CurtainsAt(float2 far)
{
    float2 warp = (float2(Noise2(far / 9000.0, 0.41), Noise2(far / 9000.0, 0.87)) - 0.5) * CurtainsWarp;
    return Noise2(far / CurtainsWide + warp, 0.53) * 0.65 + Noise2(far / CurtainsNarrow + warp * 0.5, 0.11) * 0.35;
}

float CurtainsShade(float2 far, float rain)
{
    return lerp(1.0 + CurtainsGapLight, 1.0 - CurtainsDark, rain);
}

static const float VeilsWide = 40000.0, VeilsNarrow = 24000.0, VeilsStreak = 5000.0, VeilsTopLow = 0.035, VeilsTopHigh = 0.13, VeilsDark = 0.34, VeilsGapLight = 0.07, VeilsStreaked = 0.1;

float VeilsOfRain(float2 far)
{
    float2 bent = (float2(Noise2(far / 24000.0, 0.41), Noise2(far / 24000.0, 0.87)) - 0.5) * 6000.0;
    return smoothstep(0.3, 0.75, Noise2((far + bent) / VeilsWide, 0.53) * 0.7 + Noise2((far + bent) / VeilsNarrow, 0.11) * 0.3);
}

float SoftCurtains(float3 d)
{
    float2 far = CurtainsFar(d);
    float top = lerp(VeilsTopLow, VeilsTopHigh, Noise2(far / VeilsWide, 0.19));
    float hangs = 1.0 - smoothstep(top * 0.1, top, d.y);
    float streaked = (Noise2(far / VeilsStreak, 0.29) - 0.5) * VeilsStreaked * smoothstep(0.0, 0.02, d.y);
    return lerp(1.0, lerp(1.0 + VeilsGapLight, 1.0 - VeilsDark, VeilsOfRain(far)) + streaked, hangs * saturate(_SkyHere.y));
}

float RainCurtains(float3 d)
{
    [branch] if (_CloudFluff > 0.0) return SoftCurtains(d);
    float2 far = CurtainsFar(d);
    float rain = smoothstep(0.22, 0.68, CurtainsAt(far));
    float top = lerp(CurtainsTopLow, CurtainsTopHigh, Noise2(far / 2500.0, 0.19));
    float streak = Noise2(float2(far.x / CurtainsStreakAcross, far.y / CurtainsStreakAcross + d.y * CurtainsStreakDown), 0.29);
    float frayed = top * lerp(0.6, 1.2, streak);
    float hangs = 1.0 - smoothstep(frayed * 0.5, frayed, d.y);
    float foot = lerp(CurtainsFootLow, CurtainsFootHigh, Noise2(far / CurtainsNarrow, 0.67));
    float lines = (smoothstep(0.45, 0.8, streak) - 0.3) * smoothstep(foot * 0.4, foot, d.y);
    float shade = CurtainsShade(far, rain) * (1.0 - lines * 2.0 * CurtainsStreak);
    return lerp(1.0, shade, hangs * saturate(_SkyHere.y));
}

float RainCurtainsOnTheLine(float3 d)
{
    [branch] if (_CloudFluff > 0.0) return SoftCurtains(float3(d.x, 0.0, d.z));
    return lerp(1.0, CurtainsShade(CurtainsFar(d), smoothstep(0.22, 0.68, CurtainsAt(CurtainsFar(d)))), saturate(_SkyHere.y));
}

struct SkyAir
{
    float3 atmos, air;
    float deck, near, shut, breaks;
};

SkyAir SkyAirAt(float3 d, float3 sun, float disc)
{
    SkyAir a;
    float under, beyond;
    a.deck = DeckAlong(d, under, a.near, beyond);
    a.breaks = SunBreaksThrough(sun);
    a.shut = 1.0 - a.breaks * TowardSunLobe(d, sun) * (1.0 - beyond);
    a.atmos = Atmosphere(d, sun, disc);
    a.air = ShadedByDeck(a.atmos, under * a.shut);
    return a;
}

half3 SkySeen(SkyAir a, float3 d, float3 sun, float3 night, float4 clouds, float bands, half3 haze, float curtains = 1.0)
{
    float3 sky = lerp(Veils(d, sun, Cirrus(d, sun, night)) * lerp(1.0, GloomDims, _SkyHere.x * a.shut), DeckGrey(a.atmos), a.deck * a.shut);
    sky = lerp(sky, haze, smoothstep(0.0, MurkShieldFull, _StormMurk));
    float near = a.near * a.shut * lerp(DryDeckHaze, 1.0, _SkyHere.y);
    float3 seen = HazeUnderDeck(clouds.rgb + sky * clouds.a, d, a.atmos, near);
    float deep = DeckHazeDepth * near / max(d.y, 0.005);
    seen *= lerp(1.0, curtains, 1.0 - exp(-deep * deep));
    [branch] if (a.breaks > 0.0)
        seen += SunAt(0.0, sun) * (BreakHazeInFront * a.breaks * saturate(1.0 - clouds.a) * bands * Phase(dot(d, sun), BreakHazePhase) / Phase(1.0, BreakHazePhase));
    if (_FogLook.z > 0.0)
        seen = lerp(haze, seen, exp(-_FogLook.z / max(d.y, LowestRise)));
    if (_StormMurk > 0.0)
    {
        float far = MurkDepth * _StormMurk / max(d.y, LowestRise);
        seen = lerp(haze, seen, exp(-far * far));
    }
    return (half3)Silvered(seen);
}

#endif
