// The light under the water (Underwater.cs sets it while the view is under): the water's own colour
// where you look and the sun's rays slanting down through it, broken by the waves into moving shafts.
#ifndef BOAT_UNDERWATER_INCLUDED
#define BOAT_UNDERWATER_INCLUDED

float4 _UnderColor;
float4 _UnderSun;

float UnderHash(float2 p)
{
    p = frac(p * float2(0.1031, 0.1030));
    p += dot(p, p.yx + 33.33);
    return frac((p.x + p.y) * p.y);
}

float UnderNoise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(UnderHash(i), UnderHash(i + float2(1, 0)), u.x), lerp(UnderHash(i + float2(0, 1)), UnderHash(i + float2(1, 1)), u.x), u.y);
}

float UnderRays(float3 dir, float time)
{
    float3 sun = normalize(float3(_UnderSun.x * 0.75, max(_UnderSun.y, 0.25) + 0.45, _UnderSun.z * 0.75));
    float3 side = normalize(cross(sun, float3(0.0, 0.0, 1.0)));
    float3 fore = cross(side, sun);
    float along = dot(dir, sun);
    float2 across = float2(dot(dir, side), dot(dir, fore)) / max(along + 0.55, 0.12);
    float round = atan2(across.y, across.x), out_ = length(across);
    float shafts = UnderNoise(float2(round * 5.0, time * 0.13)) * 0.65 + UnderNoise(float2(round * 13.0 + 7.0, time * 0.21 + out_ * 0.6)) * 0.35;
    shafts = smoothstep(0.42, 0.78, shafts) * (0.55 + 0.45 * UnderNoise(float2(out_ * 2.5 - time * 0.3, round * 2.0)));
    shafts *= smoothstep(0.05, 0.35, out_);
    return shafts * saturate(along * 0.9 + 0.35) * saturate(dir.y * 1.3 + 0.55) * _UnderSun.w;
}

float3 UnderWater(float3 dir, float time)
{
    float up = dir.y;
    float3 level = _UnderColor.rgb;
    float3 water = level * (up > 0.0 ? lerp(1.0, 2.4, smoothstep(0.0, 0.9, up)) : lerp(1.0, 0.06, smoothstep(0.0, 0.85, -up)));
    return water + level * float3(1.6, 2.0, 1.8) * UnderRays(dir, time);
}

#endif
