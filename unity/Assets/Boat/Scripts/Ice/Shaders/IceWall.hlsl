// The ice wall's shared drawing (W03): its sea level, the bites taken out of the face (W07, _IceBites: each one's ends along the wall, how fresh and how deep it still is), the clip of what the curve of the world hides behind the sea, and the hashed noise both the face (IceWall.shader) and its mist (IceMist.shader) are painted with.
#ifndef BOAT_ICE_WALL_INCLUDED
#define BOAT_ICE_WALL_INCLUDED

#include "../../World/Shaders/EffectClock.hlsl"

#define ICE_SEA_LEVEL 0.0

float4 _IceBites[8];
float _IceBiteCount;

float IceBitten(float x, out float deep)
{
    float fresh = 0.0;
    deep = 0.0;
    [loop] for (int i = 0; i < 8; i++)
    {
        if (i >= (int)_IceBiteCount) break;
        float4 b = _IceBites[i];
        float t = abs(x - 0.5 * (b.x + b.y)) / max(0.5 * (b.y - b.x), 1.0);
        float inside = 1.0 - smoothstep(0.7, 0.97, t);
        fresh = max(fresh, b.z * inside);
        deep = max(deep, b.w * inside);
    }
    return fresh;
}

void ClipBehindTheSea(float3 trueWS)
{
    float2 flat = trueWS.xz - _WorldSpaceCameraPos.xz;
    float away = length(flat);
    float eye = EyeOver(ICE_SEA_LEVEL);
    float bentY = trueWS.y - WorldDrop(away);
    float below = (_WorldSpaceCameraPos.y - bentY) / max(away, 1.0);
    float met = SeaMetBy(below, eye);
    clip(met > 0.0 && met < away ? -1.0 : 1.0);
}

float IceHash(float i)
{
    return frac(sin(fmod(i, 997.0) * 12.9898 + floor(i / 997.0) * 78.233) * 43758.5453);
}

float IceNoise(float x)
{
    float i = floor(x), f = frac(x);
    return lerp(IceHash(i), IceHash(i + 1.0), f * f * (3.0 - 2.0 * f));
}

float IceHash2(float2 cell, float2 cells)
{
    float2 c = EffectTile(cell, cells);
    return IceHash(c.x + c.y * 57.0);
}

float IceNoise2(float2 at, float2 cells)
{
    float2 i = floor(at), f = frac(at);
    f = f * f * (3.0 - 2.0 * f);
    float a = IceHash2(i, cells), b = IceHash2(i + float2(1.0, 0.0), cells);
    float c = IceHash2(i + float2(0.0, 1.0), cells), d = IceHash2(i + float2(1.0, 1.0), cells);
    return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
}

float IceNoise2(float2 at)
{
    return IceNoise2(at, float2(0.0, 0.0));
}

float IceNoiseMoving(float2 at, float2 rate)
{
    return IceNoise2(at + EffectDrift(rate), EffectCells(rate));
}

float2 IceBob(float period, float at)
{
    return float2(_EffectTime * EffectTurns(6.2832 / period) + at, _EffectTime * EffectTurns(0.83 * 6.2832 / period) + at * 0.83);
}

#endif
