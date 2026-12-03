// A palm's vertex moved in the wind (B165, B177, Sway.hlsl) in the palm's own space, a frond's swept round its crown (uv4): the wind's way and up turned into it, the gust and the palm's phase from where its foot stands.
#ifndef BOAT_PALM_SWAY
#define BOAT_PALM_SWAY

#include "Sway.hlsl"
#include "../../Air/Shaders/Air.hlsl"

float3 PalmSwayed(float3 positionOS, float4 sway, float4 crown)
{
    float3 foot = TransformObjectToWorld(float3(0.0, 0.0, 0.0));
    float2 way = SwayWay();
    float3 downwind = TransformWorldToObjectDir(float3(way.x, 0.0, way.y));
    float3 up = TransformWorldToObjectDir(float3(0.0, 1.0, 0.0));
    return SwayMoved(positionOS, sway, crown, downwind, up, GrassGust(foot.xz), SwayTreePhase(foot.xz));
}

float3 PalmSwayedBent(float3 positionOS, float4 sway, float4 crown)
{
    return TransformWorldToObject(WorldBent(TransformObjectToWorld(PalmSwayed(positionOS, sway, crown))));
}

#endif
