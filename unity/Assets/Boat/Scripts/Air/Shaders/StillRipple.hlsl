// A slow ripple of a few millimetres on black water that stands still (StillWater.shader): the hall drawn upside down under the sheet is read from the picture already drawn,
// each dot from where its tilted water would throw the eye. The ripples wide enough to be seen there bend the picture; those too fine for the dot, more of them the farther it
// is, spread it along the line of sight, so a lamp runs down the water in a long broken streak, longer the farther it stands behind the water, and a post at the shore stays
// whole. Nothing over the water is ever read into it.
#ifndef BOAT_STILL_RIPPLE
#define BOAT_STILL_RIPPLE

#include "../../World/Shaders/EffectClock.hlsl"

static const int RippleWaves = 6, StreakLooks = 8;
static const float RippleWidest = 2.9, RippleNarrower = 0.57, RippleTurn = 2.17, RippleTilt = 0.0085, RippleRate = 0.75, StreakReach = 2.6, StreakLongest = 400.0;

float RippleHash(float2 p)
{
    float3 q = frac(p.xyx * 0.1031);
    q += dot(q, q.yzx + 33.33);
    return frac((q.x + q.y) * q.z);
}

float RippleGusts(float2 p)
{
    return 0.75 + 0.45 * sin(p.x * 0.083 + 1.7 * sin(p.y * 0.061)) * sin(p.y * 0.107 + 1.3 * sin(p.x * 0.047 + 2.0));
}

float2 RippleSeen(float2 p, float footprint, out float unseen)
{
    float2 tilt = 0.0;
    float turn = 0.6, wide = RippleWidest, rate = RippleRate;
    unseen = 0.0;
    for (int k = 0; k < RippleWaves; k++)
    {
        float2 way = float2(cos(turn), sin(turn));
        float seen = saturate(1.4 - 7.0 * footprint / wide), phase = dot(p, way) * 6.2831853 / wide + 1.7 * sin(dot(p.yx, way) * 1.9 / wide + k) - _EffectTime * EffectTurns(rate);
        tilt += way * (cos(phase) * RippleTilt * seen);
        unseen += 0.5 * RippleTilt * RippleTilt * (1.0 - seen * seen);
        turn += RippleTurn;
        wide *= RippleNarrower;
        rate *= 1.25;
    }
    float gust = RippleGusts(p);
    unseen = sqrt(unseen) * gust;
    return tilt * gust;
}

float2 RippleSpot(float3 at)
{
    float4 clip = TransformWorldToHClip(WorldBent(at));
    return clip.xy / max(clip.w, 1e-4) * 0.5;
}

float RippleReach(float2 uv, float3 way, float3 ahead)
{
    return LinearEyeDepth(SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, uv, 0).r, _ZBufferParams) / max(dot(way, ahead), 0.05);
}

half3 RippleDrawn(float2 uv)
{
    return SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, uv, 0).rgb;
}

half3 RippledUnder(float3 at, float2 dots, float2 uv)
{
    float3 look = at - _WorldSpaceCameraPos, ahead = -UNITY_MATRIX_V[2].xyz;
    float away = length(look);
    look /= away;
    float beyond = clamp(RippleReach(uv, look, ahead) - away, 0.0, StreakLongest);
    float footprint = away * length(fwidth(look)) / max(-look.y, 0.02), unseen;
    float2 tilt = RippleSeen(at.xz, footprint, unseen), along = normalize(look.xz + 1e-5);
    float2 from = RippleSpot(at + look * beyond), turned = ddy(RippleSpot(at).y) < 0.0 ? float2(1.0, -1.0) : float2(1.0, 1.0);
    float off = RippleHash(floor(dots)) - 0.5;
    half3 sum = 0.0;
    float weight = 0.0;
    for (int k = 0; k < StreakLooks; k++)
    {
        float share = (k + 0.5 + off) / StreakLooks * 2.0 - 1.0, much = 1.0 - 0.75 * abs(share);
        float2 tilted = tilt + along * (share * StreakReach * unseen);
        float3 way = normalize(look + 2.0 * float3(tilted.x, 0.0, tilted.y) * look.y - float3(0.0, 2.0 * dot(tilted, look.xz), 0.0));
        float2 to = clamp(uv + (RippleSpot(at + way * beyond) - from) * turned, 0.002, 0.998);
        much *= _WorldSpaceCameraPos.y - at.y + way.y * RippleReach(to, way, ahead) < -0.02 ? 1.0 : 0.0;
        sum += RippleDrawn(to) * much;
        weight += much;
    }
    return weight > 0.0 ? sum / weight : RippleDrawn(uv);
}

#endif
