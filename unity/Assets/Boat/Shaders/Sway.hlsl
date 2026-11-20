// The palms and the forest's trees moving in the wind (B165, SwayPlan.cs, whose Moved this is): each vertex's share (how much of the trunk's bend reaches it, how far out along its frond, its frond's phase and length) moved downwind and up by the numbers Islands sets each frame from the wind and the game clock, each tree in its own phase and in the gust where it stands.
#ifndef BOAT_SWAY
#define BOAT_SWAY

#include "SeaGust.hlsl"

float4 _SwayBend, _SwayFlap, _SwayPhase;

float2 SwayWay()
{
    return dot(_SeaWind.xy, _SeaWind.xy) > 1e-6 ? normalize(_SeaWind.xy) : float2(1.0, 0.0);
}

float SwayTreePhase(float2 xz)
{
    return 6.2831853 * frac(sin(dot(xz, float2(12.9898, 78.233))) * 43758.5453);
}

float3 SwayMoved(float3 p, float4 sway, float3 downwind, float3 up, float gust, float treePhase)
{
    float rocking = 0.6 * sin(_SwayPhase.x + treePhase) + 0.4 * sin(_SwayPhase.y + 1.7 * treePhase);
    float bend = sway.x * (_SwayBend.x + _SwayBend.y * rocking) * gust;
    float out2 = sway.y * sway.y * sway.w;
    float flap = out2 * (_SwayFlap.x * sin(_SwayPhase.z + sway.z + 3.0 * sway.y) + _SwayFlap.y * sin(_SwayPhase.w + 1.3 * sway.z + 5.0 * sway.y)) * gust;
    float stream = out2 * _SwayBend.z * gust;
    return p + downwind * (bend + stream + 0.5 * flap) + up * (flap - 0.3 * stream);
}

#endif
