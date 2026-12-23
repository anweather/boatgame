// The wind over the grass (B98, GrassPlan.cs): how far the blades are laid over at a place now, from the wind the
// sail feels (the sea's wind and its gusts, Sea.cs, and the first trip's gust, Sky.Gust) and bands of noise that run
// down the wind at the game clock's pace (_GrassBands). For the land's shader and the shells of grass.
#ifndef BOAT_GRASS_WIND
#define BOAT_GRASS_WIND

#include "../../Sea/Shaders/SeaGust.hlsl"

float4 _SeaSquall, _SeaSquallWay;
float4 _GrassBands, _GrassSway;
float4 _GreatRush, _GreatRushSize, _GreatRushWay;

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
#ifdef GROUND_LEGEND
    [branch] if (_GreatRush.z > 0.0)
    {
        float2 off = world - _GreatRush.xy;
        float along = dot(off, _GreatRushWay.xy), across = abs(off.x * _GreatRushWay.y - off.y * _GreatRushWay.x);
        float front = smoothstep(_GreatRushSize.y, 0.0, along), behind = smoothstep(-_GreatRushSize.z, -0.2 * _GreatRushSize.z, along);
        float rush = _GreatRush.z * front * behind * smoothstep(_GreatRushSize.x, 0.4 * _GreatRushSize.x, across);
        w.way = normalize(lerp(w.way, _GreatRushWay.xy, rush) + 1e-4);
        w.speed = lerp(w.speed, 14.0, rush);
        w.bend = lerp(w.bend, 0.95, rush);
    }
#endif
    return w;
}

half3 GrassBent(half3 c, float bend)
{
    half l = dot(c, half3(0.3, 0.59, 0.11));
    half3 pale = lerp(c, half3(l, l, l) * half3(1.1, 1.12, 0.78), 0.55) * 1.85;
    return lerp(c * 0.85, pale, bend);
}

float GrassStrands(float2 w, float2 clump, float turn, float salt, out float dead)
{
    float c0 = cos(turn), s0 = sin(turn);
    float u0 = (w.x * -s0 + w.y * c0) * 36.0;
    float row = floor(u0);
    float v = (w.x * c0 + w.y * s0) * 5.0 + GroundHash(float2(row, salt) + clump) * 9.0;
    float2 id = float2(row, floor(v)) + clump * 13.0 + salt;
    float h = GroundHash(id), h2 = GroundHash(id + 7.7), h3 = GroundHash(id + 19.3);
    float t = frac(v) / (0.5 + 0.45 * h2);
    float u = u0 + sin(t * 2.4 + h * 6.0) * 0.35 * h3;
    float stripe = abs(frac(u) - 0.5) * 2.0;
    float wide = (0.3 + 0.35 * h3) * saturate(1.2 - t);
    float fw = max(fwidth(u0) * 2.0, 0.05);
    float fv = max(fwidth(v) * 2.0, 0.02);
    dead = step(0.9, h);
    return (1.0 - smoothstep(wide - fw, wide + fw, stripe)) * (1.0 - smoothstep(1.0 - fv, 1.0 + fv, t)) * lerp(0.6, 1.0, h);
}

half3 GrassThatch(half3 turf, float2 q)
{
    float2 w = q + float2(GroundNoise(q * 1.3 + 5.1), GroundNoise(q * 1.3 + 41.7)) * 0.15;
    float2 clump = floor(w * 2.5);
    float turn = GroundNoise(clump * 0.37 + 3.7) * 4.0 + GroundHash(clump + 17.3) * 1.2;
    float dead0, dead1;
    float a = GrassStrands(w, clump, turn + 0.2, 0.0, dead0);
    float b = GrassStrands(w, clump, turn - 0.25, 5.0, dead1);
    float body = max(a, b);
    float dead = a > b ? dead0 : dead1;
    float sharp = saturate(1.0 - fwidth(w.x * 36.0) * 1.2);
    float strand = lerp(0.6, body, sharp);
    half l = dot(turf, half3(0.3, 0.59, 0.11));
    half3 c = lerp(turf * half3(0.9, 0.96, 0.88), half3(l * 1.15, l * 1.0, l * 0.5), dead * body * 0.7);
    return c * lerp(0.7, 0.95, strand);
}

#endif
