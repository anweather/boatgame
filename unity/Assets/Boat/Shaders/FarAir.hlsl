// The air between the eye and the forest island (B148, ForestBeacon sets it): clear air thins a far shape slowly, over tens of kilometres and less in damp air, so the tall island stays in sight across the crossing; the weather's thicker haze (rain, a fog bank) still hides it as it hides everything else.
#ifndef BOAT_FAR_AIR
#define BOAT_FAR_AIR

float4 _FarAir;

static const float FarEarth = 6371000.0;

half FarSeen(float dist)
{
    float thick = dist * _FarAir.y;
    return (half)(exp(-dist * _FarAir.x) * exp(-thick * thick));
}

half3 FarHazed(half3 color, float dist)
{
    return lerp(unity_FogColor.rgb, color, FarSeen(dist));
}

float3 FarBent(float3 positionWS)
{
    float2 flat = positionWS.xz - _WorldSpaceCameraPos.xz;
    positionWS.y -= dot(flat, flat) / (2.0 * FarEarth);
    float3 rel = positionWS - _WorldSpaceCameraPos;
    float far = length(rel);
    float drawn = _FarAir.z > 0.0 ? _FarAir.z : 7000.0;
    return far > drawn ? _WorldSpaceCameraPos + rel * (drawn / far) : positionWS;
}

#endif
