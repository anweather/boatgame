// The ring of the sky just over the line (CloudPass.shader's two Line passes; the far haze reads it, FarHaze.cs): a bearing a column, a look at the
// clouds a row. The pass that marches several places of a ray at once defines CLOUDS_TOGETHER.
#ifndef BOAT_HAZE_RING
#define BOAT_HAZE_RING

#include "SkyOver.hlsl"

#ifdef CLOUDS_TOGETHER
#include "CloudsTogether.hlsl"
#define MARCHED_WITH_RAIN CloudsAndRainTogether
#else
#define MARCHED_WITH_RAIN CloudsAndRain
#endif

float4 _HazeGrey;
float4 _HazeLine;

float4 Line(Varyings i) : SV_Target
{
    Silver = _MoonSilver;
    StormsAfarSeen = false;
    float way = floor(i.uv.x * _HazeLine.x) * (2.0 * PI / _HazeLine.x);
    float3 d = JustOverTheLine(way, _HazeLine.y);
    float3 sun = normalize(_SunDirection);
    SkyAir a = SkyAirAt(d, sun, 0.0);
    float3 night = SilverSky(d, sun, a.air + (_Night.x > 0.001 ? NightGlowAt(d) : 0.0));
    float look = floor(i.positionCS.y);
    float4 c = MARCHED_WITH_RAIN(d, sun, float2(i.positionCS.x, look), (look + 0.5) / _HazeLine.z, a.air, a.deck, a.breaks);
    return float4(SkySeen(a, d, sun, night, c, 1.0, (half3)(_HazeGrey.rgb * FogLit(d, sun)), RainCurtainsOnTheLine(d)), 1.0);
}

#endif
