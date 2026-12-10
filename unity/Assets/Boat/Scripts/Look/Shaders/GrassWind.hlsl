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

half3 GrassThatch(half3 turf, float2 q)
{
    float2 w = q + float2(GroundNoise(q * 1.3 + 5.1), GroundNoise(q * 1.3 + 41.7)) * 0.35;
    float2 clump = floor(w * 2.5);
    float turn = GroundNoise(clump * 0.37 + 3.7) * 4.0 + GroundHash(clump + 17.3) * 1.2;
    float c0 = cos(turn), s0 = sin(turn);
    float u = (w.x * -s0 + w.y * c0) * 40.0;
    float row = floor(u);
    float v = (w.x * c0 + w.y * s0) * 6.0 + GroundHash(float2(row, 3.1) + clump) * 7.0;
    float seg = floor(v);
    float2 id = float2(row, seg) + clump * 13.0;
    float h = GroundHash(id), h2 = GroundHash(id + 7.7), h3 = GroundHash(id + 19.3);
    float stripe = abs(frac(u) - 0.5) * 2.0;
    float wide = 0.35 + 0.4 * h3;
    float body = (1.0 - smoothstep(wide, wide + 0.25, stripe)) * step(frac(v), 0.55 + 0.4 * h2);
    float sharp = saturate(1.0 - max(fwidth(u), fwidth(v) * 4.0) * 1.2);
    float strand = lerp(0.6, body * lerp(0.6, 1.0, h), sharp);
    half l = dot(turf, half3(0.3, 0.59, 0.11));
    half3 c = lerp(turf * half3(0.9, 0.96, 0.88), half3(l * 1.15, l * 1.0, l * 0.5), step(0.9, h) * body * 0.7);
    return c * lerp(0.32, 0.9, strand);
}

#endif
