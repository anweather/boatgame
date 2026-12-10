// The wind over the grass (B98, GrassPlan.cs): how far the blades are laid over at a place now, from the wind the
// sail feels (the sea's wind and its gusts, Sea.cs, and the first trip's gust, Sky.Gust) and bands of noise that run
// down the wind at the game clock's pace (_GrassBands). For the land's shader and the shells of grass.
#ifndef BOAT_GRASS_WIND
#define BOAT_GRASS_WIND

#include "../../Sea/Shaders/SeaGust.hlsl"

float4 _SeaSquall, _SeaSquallWay;
float4 _GrassBands, _GrassSway;

float GrassSquall(float2 xz)
{
    if (_SeaSquall.w <= 0.0) return 0.0;
    float2 d = xz - _SeaSquall.xy;
    float across = d.x * _SeaSquallWay.y - d.y * _SeaSquallWay.x;
    float up = -dot(d, _SeaSquallWay.xy) - _SeaSquall.z + 5.0 * sin(across * 0.071) + 2.5 * sin(across * 0.23 + 1.3);
    float inside = smoothstep(0.0, 9.0, up) * (1.0 - smoothstep(_SeaSquallWay.w - 14.0, _SeaSquallWay.w, up));
    float side = 1.0 - smoothstep(_SeaSquallWay.z * 0.55, _SeaSquallWay.z, abs(across));
    return inside * side * _SeaSquall.w;
}

float GrassWrapped(float x)
{
    return x - 256.0 * floor(x / 256.0);
}

float GrassBandNoise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);
    float x0 = GrassWrapped(i.x), x1 = GrassWrapped(i.x + 1.0);
    return lerp(lerp(GroundHash(float2(x0, i.y)), GroundHash(float2(x1, i.y)), u.x), lerp(GroundHash(float2(x0, i.y + 1.0)), GroundHash(float2(x1, i.y + 1.0)), u.x), u.y);
}

float GrassBand(float2 local, float2 way, float phase, float layer)
{
    float along = dot(local, way) / 9.0;
    float across = dot(local, float2(-way.y, way.x)) / 45.0 + layer * 41.0;
    return smoothstep(0.3, 0.7, GrassBandNoise(float2(along - phase, across)));
}

struct GrassWindHere
{
    float bend, band, speed;
    float2 way;
};

GrassWindHere GrassWindAt(float2 local, float2 world)
{
    GrassWindHere w;
    w.way = dot(_SeaWind.xy, _SeaWind.xy) > 1e-6 ? normalize(_SeaWind.xy) : float2(1.0, 0.0);
    float s = clamp(log2(max(_SeaWind.w, 1.5) / 1.5), 0.0, 2.999);
    int k = (int)s;
    float a = GrassBand(local, w.way, _GrassBands[k], k);
    float b = GrassBand(local, w.way, _GrassBands[k + 1], k + 1);
    w.band = lerp(a, b, s - k);
    float squall = GrassSquall(world);
    float gust = GrassGust(world);
    w.speed = _SeaWind.w * (gust + 1.6 * squall);
    float windy = 0.8 * pow(saturate(w.speed / 12.0), 0.6);
    w.bend = saturate(windy * (0.08 + 0.92 * w.band + 1.2 * (gust - 1.0)) + 0.55 * squall);
    return w;
}

half3 GrassBent(half3 c, float bend)
{
    half l = dot(c, half3(0.3, 0.59, 0.11));
    half3 pale = lerp(c, half3(l, l, l) * half3(1.1, 1.12, 0.78), 0.55) * 1.85;
    return lerp(c * 0.85, pale, bend);
}

float GrassNear(float away)
{
    return 1.0 - smoothstep(_GrassSway.z, _GrassSway.w, away);
}

half3 GrassThatch(half3 turf, float2 q)
{
    float turn = GroundNoise(q * 0.9 + 3.7) * 6.2832;
    float2 lie = float2(cos(turn), sin(turn));
    float across = dot(q, float2(-lie.y, lie.x)) * 55.0 + GroundNoise(q * 4.0) * 3.0;
    float stripe = abs(frac(across) - 0.5) * 2.0;
    float sharp = saturate(1.0 - fwidth(across) * 1.5);
    float strand = lerp(0.5, smoothstep(0.2, 0.8, stripe), sharp);
    float dead = GroundNoise(q * 2.3 + 9.1);
    half l = dot(turf, half3(0.3, 0.59, 0.11));
    half3 straw = lerp(turf, half3(l * 1.15, l * 1.0, l * 0.55), 0.45);
    return lerp(turf, straw, 0.25 + 0.35 * dead) * (0.4 + 0.22 * strand);
}

#endif
