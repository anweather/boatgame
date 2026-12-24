// Where a town's rain falls, stands and is mirrored, shared by what draws a wet surface (KitWet.hlsl) and the step that lays the mirror in the puddles (WetMirror.shader), #1110: the
// weather's state and the town's as they are handed in (TownRain), how open a place is to the rain (KitRainOpen: the depth seen from the rain's own side, five looks, its edge soft
// and ragged), the water the ground holds there (KitGroundWaterAt, KitPoolAt), the rings drops make in it (KitRings) and the lamps mirrored by their places (KitWetLamps: each drawn
// out toward the eye the more the rougher the water, no picture read).
#ifndef BOAT_KIT_WET_FIELD_INCLUDED
#define BOAT_KIT_WET_FIELD_INCLUDED

#define KIT_WET_LAMPS 24

TEXTURE2D(_KitRainRoof);
TEXTURE2D(_KitWetGround);
float4x4 _KitRainRoofFrom;
float4 _KitRainFall;
float4 _KitWetGroundRect;
float4 _KitWet;
float4 _KitWetNow;
float4 _KitWetLampAt[KIT_WET_LAMPS];
float4 _KitWetLampColour[KIT_WET_LAMPS];
float _KitWetLampCount;
float _KitWetOn;

static const float KitRainSoft = 0.3, KitRainRagged = 0.7, KitRainClear = 0.12, KitPuddleFull = 0.05, KitGroundNear = 0.09;

float KitWetHash(float2 p)
{
    float3 q = frac(float3(p.xyx) * 0.1031);
    q += dot(q, q.yzx + 33.33);
    return frac((q.x + q.y) * q.z);
}

float KitWetNoise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(KitWetHash(i), KitWetHash(i + float2(1, 0)), f.x), lerp(KitWetHash(i + float2(0, 1)), KitWetHash(i + float2(1, 1)), f.x), f.y);
}

float2 KitWetSlope(float2 p)
{
    float2 i = floor(p), f = frac(p), u = f * f * (3.0 - 2.0 * f), d = 6.0 * f * (1.0 - f);
    float a = KitWetHash(i), b = KitWetHash(i + float2(1, 0)), c = KitWetHash(i + float2(0, 1)), e = KitWetHash(i + float2(1, 1));
    return float2(lerp(b - a, e - c, u.y) * d.x, lerp(c - a, e - b, u.x) * d.y);
}

float KitRainOpen(float3 positionWS, float3 normalWS)
{
    float2 stray = float2(KitWetNoise(positionWS.xz / 0.7 + 3.1), KitWetNoise(positionWS.xz / 0.7 + 17.7)) - 0.5;
    float3 at = positionWS + normalWS * KitRainClear - _KitRainFall.xyz * KitRainClear + float3(stray.x, 0.0, stray.y) * KitRainRagged;
    float open = 0.0;
    [unroll] for (int k = 0; k < 5; k++)
    {
        float2 off = k == 0 ? float2(0, 0) : float2(k == 1 || k == 3 ? 1 : -1, k < 3 ? 1 : -1) * KitRainSoft;
        float3 uvz = mul(_KitRainRoofFrom, float4(at + float3(off.x, 0.0, off.y), 1.0)).xyz;
        bool past = any(uvz.xy < 0.0) || any(uvz.xy > 1.0);
        open += past ? 1.0 : (float)(SAMPLE_TEXTURE2D_LOD(_KitRainRoof, sampler_LinearClamp, uvz.xy, 0).r <= uvz.z);
    }
    return open / 5.0;
}

float4 KitGroundWaterAt(float2 xz)
{
    float2 uv = (xz - _KitWetGroundRect.xy) * _KitWetGroundRect.zw;
    if (any(uv <= 0.0) || any(uv >= 1.0)) return float4(0, 0, -1e4, 0);
    return SAMPLE_TEXTURE2D_LOD(_KitWetGround, sampler_LinearClamp, uv, 0);
}

float3 KitGroundFacing(float2 xz)
{
    float2 off = float2(0.6, 0.0);
    float east = KitGroundWaterAt(xz + off.xy).z - KitGroundWaterAt(xz - off.xy).z, north = KitGroundWaterAt(xz + off.yx).z - KitGroundWaterAt(xz - off.yx).z;
    return normalize(float3(-east, 1.2, -north));
}

float KitPoolAt(float deep, float2 xz)
{
    float ragged = (KitWetNoise(xz / 0.11) - 0.5) * 0.004 + (KitWetNoise(xz / 0.33) - 0.5) * 0.006;
    return smoothstep(0.003, 0.009, deep - (1.0 - _KitWet.w) * KitPuddleFull + ragged * step(0.001, deep)) * step(0.01, _KitWet.w);
}

float2 KitRings(float2 xz, float rain, float far)
{
    float2 slope = 0.0;
    float seen = saturate(1.6 - far / 14.0);
    if (rain <= 0.0 || seen <= 0.0) return slope;
    [unroll] for (int k = 0; k < 3; k++)
    {
        float across = 0.17 + 0.07 * k;
        float2 at = xz / across + k * 13.3, cell = floor(at);
        float beat = _KitWetNow.y * (1.5 - 0.2 * k) + KitWetHash(cell + k * 3.7), turn = floor(beat), age = frac(beat);
        if (KitWetHash(cell + turn * 1.31 + 9.1) > rain) continue;
        float2 off = (frac(at) - 0.5 - 0.44 * (float2(KitWetHash(cell + turn * 0.73), KitWetHash(cell + turn * 0.39 + 4.4)) - 0.5)) * across;
        float d = length(off), wave = (d - age * across * 0.42) / 0.011;
        slope += off / max(d, 1e-3) * sin(wave * 2.2) * exp(-wave * wave) * (1.0 - age) * (1.0 - age);
    }
    return slope * seen;
}

half3 KitWetLamps(float3 positionWS, half3 normalWS, half3 toEye, half smoothness, float share)
{
    half3 sum = 0.0;
    float facing = saturate(dot(normalWS, toEye));
    if (share <= 0.01 || facing <= 0.0) return sum;
    float3 way = reflect(-toEye, normalWS), side = normalize(cross(way, normalWS) + 1e-5), high = cross(side, way);
    float rough = max((1.0 - smoothness) * (1.0 - smoothness), 0.004) * 1.4, fresnel = 0.02 + 0.98 * pow(1.0 - facing, 5.0);
    for (int k = 0; k < (int)_KitWetLampCount; k++)
    {
        float3 to = _KitWetLampAt[k].xyz - positionWS;
        float along = dot(to, way), size = _KitWetLampAt[k].w;
        if (along <= 0.05) continue;
        float across = dot(to, side), up = dot(to, high), wide = size * size + pow(rough * max(facing, 0.12) * along, 2.0), tall = size * size + pow(rough * along, 2.0);
        sum += _KitWetLampColour[k].rgb * (size * size / sqrt(wide * tall) * exp(-across * across / wide - up * up / tall));
    }
    return sum * (fresnel * share * _KitWetNow.w);
}

#endif
