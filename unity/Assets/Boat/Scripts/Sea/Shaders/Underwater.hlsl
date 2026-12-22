// The light under the water (Underwater.cs sets it while the view is under): the water's own colour
// where you look and the sun's rays slanting down through it, broken by the waves into moving shafts (on the effects' clock passed in, X49), and a glow toward the sun bent down by the water (#1505).
#ifndef BOAT_UNDERWATER_INCLUDED
#define BOAT_UNDERWATER_INCLUDED

#include "../../World/Shaders/EffectClock.hlsl"

float4 _UnderColor;
float4 _UnderSun;
float _UnderGlow;
float _UnderTeal;

float UnderHash(float2 p)
{
    p = frac(p * float2(0.1031, 0.1030));
    p += dot(p, p.yx + 33.33);
    return frac((p.x + p.y) * p.y);
}

float UnderNoise(float2 p, float2 cells)
{
    float2 i = floor(p), f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(UnderHash(EffectTile(i, cells)), UnderHash(EffectTile(i + float2(1, 0), cells)), u.x), lerp(UnderHash(EffectTile(i + float2(0, 1), cells)), UnderHash(EffectTile(i + float2(1, 1), cells)), u.x), u.y);
}

float UnderMoving(float2 at, float time, float2 rate)
{
    return UnderNoise(at + time * EffectRate(rate), EffectCells(rate));
}

float UnderRays(float3 dir, float time)
{
    float3 sun = normalize(float3(_UnderSun.x * 0.75, max(_UnderSun.y, 0.25) + 0.45, _UnderSun.z * 0.75));
    float3 side = normalize(cross(sun, float3(0.0, 0.0, 1.0)));
    float3 fore = cross(side, sun);
    float along = dot(dir, sun);
    float2 across = float2(dot(dir, side), dot(dir, fore)) / max(along + 0.55, 0.12);
    float round = atan2(across.y, across.x), out_ = length(across);
    float shafts = UnderMoving(float2(round * 5.0, 0.0), time, float2(0.0, 0.13)) * 0.65 + UnderMoving(float2(round * 13.0 + 7.0, out_ * 0.6), time, float2(0.0, 0.21)) * 0.35;
    shafts = smoothstep(0.42, 0.78, shafts) * (0.55 + 0.45 * UnderMoving(float2(out_ * 2.5, round * 2.0), time, float2(-0.3, 0.0)));
    shafts *= smoothstep(0.05, 0.35, out_);
    return shafts * saturate(along * 0.9 + 0.35) * saturate(dir.y * 1.3 + 0.55) * _UnderSun.w;
}

static const float WaterBends = 1.333;
static const float GlowWide = 5.0, GlowWideBright = 1.2, GlowCore = 60.0, GlowCoreBright = 3.0;
static const float TealGlowWide = 2.2, TealGlowWideBright = 2.2, TealUpBright = 3.2, TealBroad = 1.4, TealBroadBright = 3.2;
static const float3 TealLitTint = float3(0.97, 1.15, 1.02), TealDeepTint = float3(0.87, 0.92, 1.07);

float3 UnderSunSeen()
{
    float2 flat = _UnderSun.xz / WaterBends;
    return float3(flat.x, sqrt(saturate(1.0 - dot(flat, flat))), flat.y);
}

float3 UnderWater(float3 dir, float time)
{
    float up = dir.y;
    float3 level = _UnderColor.rgb;
    float3 water = level * (up > 0.0 ? lerp(1.0, lerp(2.4, TealUpBright, saturate(_UnderTeal)), smoothstep(0.0, 0.9, up)) : lerp(1.0, 0.06, smoothstep(0.0, 0.85, -up)));
    float toward = saturate(dot(dir, UnderSunSeen()));
    float teal = saturate(_UnderTeal);
    float glow = (pow(toward, lerp(GlowWide, TealGlowWide, teal)) * lerp(GlowWideBright, TealGlowWideBright, teal) + pow(toward, GlowCore) * GlowCoreBright) * saturate(_UnderSun.y * 3.0) * _UnderGlow;
    float lightHere = saturate(up * 0.7 + toward * 0.6) * saturate(_UnderGlow * 1.5);
    water *= lerp(1.0, lerp(TealDeepTint, TealLitTint, lightHere), teal);
    glow += pow(toward, TealBroad) * TealBroadBright * saturate(up + 0.3) * saturate(_UnderSun.y * 3.0) * _UnderGlow * teal;
    return water + level * lerp(float3(1.4, 2.0, 1.8), float3(1.2, 2.2, 1.9), teal) * (UnderRays(dir, time) + glow);
}

#endif
