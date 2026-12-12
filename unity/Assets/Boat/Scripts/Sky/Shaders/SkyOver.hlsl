// The sky as it is drawn over the horizon (F25, D20, unity/docs/sky-and-light.md "The far haze"): the air on a bearing, the deck over it and the haze under it, the clouds and the rain laid in, the sun breaking through, a fog's and a storm's murk; the skybox (Sky.shader) draws every pixel over the line with it, and the cloud pass (CloudPass.shader, its Line pass) draws the ring of bearings just over the line with it, which is the far haze every shader under the line reads (Air.hlsl's FarHaze). One sum, so the sky over the line and the haze under it are the same colour.
#ifndef BOAT_SKY_OVER
#define BOAT_SKY_OVER

float4 _FogLook;
float4 _SkyHere;
static const float GloomDims = 0.55, DryDeckHaze = 0.12, MurkDepth = 0.4, LowestRise = 0.02;
static const float BreakHazeInFront = 0.6, BreakHazePhase = 0.8;

static const float CurtainsAway = 15000.0, CurtainsWide = 4200.0, CurtainsNarrow = 1800.0, CurtainsDark = 0.35, CurtainsGapLight = 0.15;
static const float CurtainsStreakAcross = 60.0, CurtainsStreakDown = 300.0, CurtainsStreak = 0.12;
static const float CurtainsFootLow = 0.001, CurtainsFootHigh = 0.006, CurtainsTopFrom = 0.03, CurtainsTopTo = 0.09;

float2 CurtainsFar(float3 d)
{
    float2 way = d.xz / max(length(d.xz), 1e-4);
    return _WorldSpaceCameraPos.xz + way * CurtainsAway + _CloudWind.xz;
}

float CurtainsShade(float2 far)
{
    float c = Noise2(far / CurtainsWide, 0.53) * 0.65 + Noise2(far / CurtainsNarrow, 0.11) * 0.35;
    return lerp(1.0 + CurtainsGapLight, 1.0 - CurtainsDark, smoothstep(0.3, 0.75, c));
}

float RainCurtains(float3 d)
{
    float2 far = CurtainsFar(d);
    float foot = lerp(CurtainsFootLow, CurtainsFootHigh, Noise2(far / CurtainsNarrow, 0.67));
    float hangs = 1.0 - smoothstep(CurtainsTopFrom, CurtainsTopTo, d.y);
    float streak = (Noise2(far / CurtainsStreakAcross + float2(0.0, d.y * CurtainsStreakDown), 0.29) - 0.5) * smoothstep(foot * 0.4, foot, d.y);
    float shade = CurtainsShade(far) * (1.0 + streak * 2.0 * CurtainsStreak);
    return lerp(1.0, shade, hangs * saturate(_SkyHere.y));
}

float RainCurtainsOnTheLine(float3 d)
{
    return lerp(1.0, CurtainsShade(CurtainsFar(d)), saturate(_SkyHere.y));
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
    return (half3)seen;
}

#endif
