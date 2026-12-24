// The palms and the forest's trees moving in the wind (B165, B177, SwayPlan.cs, whose Moved this is): each vertex's share (how much of the trunk's bend reaches it, how far out along its frond, its frond's phase and length) moved downwind and up by the numbers Islands sets each frame from the wind and the game clock, each tree in its own phase and in the gust where it stands; a frond's vertex is also swept round its crown to leeward (its crown in xyz, 10 plus the way it grew in w, turned whole; 0 for what has none).
#ifndef BOAT_SWAY
#define BOAT_SWAY

#include "../../Sea/Shaders/SeaGust.hlsl"

float4 _SwayBend, _SwayFlap, _SwayPhase;

static const float SwayFlattenShare = 0.6;
static const float SwayDroopShare = 0.12;
static const float SwayWayMark = 10.0;

float2 SwayWay()
{
    return dot(_SeaWind.xy, _SeaWind.xy) > 1e-6 ? normalize(_SeaWind.xy) : float2(1.0, 0.0);
}

float SwayTreePhase(float2 xz)
{
    return 6.2831853 * frac(sin(dot(xz, float2(12.9898, 78.233))) * 43758.5453);
}

float2 SwayShiver(float2 along)
{
    return float2(sin(_SwayPhase.w + along.x), sin(_SwayPhase.z + along.y)) * min(_SwayFlap.y, 0.06);
}

float3 SwayBough(float3 at, float treePhase, float2 way)
{
    float moves = 0.6 * sin(_SwayPhase.y + treePhase + dot(at, float3(0.33, 0.21, 0.27))) + 0.4 * sin(_SwayPhase.x + dot(at, float3(-0.41, 0.13, 0.52)));
    return float3(way.x * 0.6, 0.8, way.y * 0.6) * (moves * (_SwayFlap.x + _SwayFlap.y));
}

float3 SwaySwept(float3 fromCrown, float way, float3 downwind, float3 up, float sweep)
{
    float3 side = cross(up, downwind);
    float3 grown = float3(cos(way), 0.0, sin(way));
    float turn = -atan2(dot(grown, side), dot(grown, downwind)) * sweep;
    float h = dot(fromCrown, up);
    float x = dot(fromCrown, downwind);
    float y = dot(fromCrown, side);
    float r = sqrt(x * x + y * y);
    float c = cos(turn);
    float sn = sin(turn);
    float h2 = h * (1.0 - SwayFlattenShare * sweep) - SwayDroopShare * sweep * r;
    return downwind * (x * c - y * sn - x) + side * (x * sn + y * c - y) + up * (h2 - h);
}

float3 SwayMoved(float3 p, float4 sway, float4 crown, float3 downwind, float3 up, float gust, float treePhase)
{
    float rocking = 0.6 * sin(_SwayPhase.x + treePhase) + 0.4 * sin(_SwayPhase.y + 1.7 * treePhase);
    float bend = sway.x * (_SwayBend.x + _SwayBend.y * rocking) * gust;
    float out2 = sway.y * sway.y * sway.w;
    float flap = out2 * (_SwayFlap.x * sin(_SwayPhase.z + sway.z + 3.0 * sway.y) + _SwayFlap.y * sin(_SwayPhase.w + 1.3 * sway.z + 5.0 * sway.y)) * gust;
    float3 swept = crown.w > SwayWayMark * 0.5 ? SwaySwept(p - crown.xyz, crown.w - SwayWayMark, downwind, up, min(1.0, _SwayBend.z * gust)) : float3(0.0, 0.0, 0.0);
    return p + swept + downwind * (bend + 0.5 * flap) + up * flap;
}

#endif
