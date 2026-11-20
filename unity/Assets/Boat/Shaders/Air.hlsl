// The air between the eye and what it sees (B167, Air.cs, written by AirInPlay into _Air and the scene's fog colour): one model for every shader. Clear air thins a shape over tens of kilometres (less in damp air), the weather's thicker haze (rain, a fog bank) hides it as a gaussian, and under the water the water's own haze does; a shape is drawn toward the air's colour by what is left of it. The world is bent by one radius of the earth; a shape with no far one fades out where it stops being drawn.
#ifndef BOAT_AIR
#define BOAT_AIR

float4 _Air;

static const float EarthRadius = 6371000.0;

half AirSeen(float dist)
{
    float thick = dist * _Air.y;
    return (half)(exp(-dist * _Air.x) * exp(-thick * thick));
}

half3 AiredBy(half3 color, float dist)
{
    return lerp(unity_FogColor.rgb, color, AirSeen(dist));
}

half3 Aired(half3 color, float3 positionWS)
{
    return AiredBy(color, length(positionWS - _WorldSpaceCameraPos));
}

half3 AiredNear(half3 color, float3 positionWS)
{
    float dist = length(positionWS - _WorldSpaceCameraPos);
    float left = _Air.w > 0.0 ? 1.0 - smoothstep(_Air.w * 0.9, _Air.w, dist) : 1.0;
    return lerp(unity_FogColor.rgb, color, AirSeen(dist) * left);
}

float3 EarthBent(float3 positionWS)
{
    float2 flat = positionWS.xz - _WorldSpaceCameraPos.xz;
    positionWS.y -= dot(flat, flat) / (2.0 * EarthRadius);
    float3 rel = positionWS - _WorldSpaceCameraPos;
    float far = length(rel);
    float drawn = _Air.z > 0.0 ? _Air.z : 7000.0;
    return far > drawn ? _WorldSpaceCameraPos + rel * (drawn / far) : positionWS;
}

float SeaMetBy(float below, float height)
{
    float dip2 = 2.0 * height / EarthRadius;
    float k = below * below - dip2;
    return k > 0.0 ? EarthRadius * (below - sqrt(k)) : -1.0;
}

#endif
