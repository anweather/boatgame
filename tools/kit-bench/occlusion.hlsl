// The kit bench's stand-in for URP's screen-space ambient occlusion with the game's own settings (PC_Renderer.asset): the facings and depths drawn first (BenchFacing), then each pixel's open share of the half ball round its normal (Open, URP's sum: radius, strength, contrast), then blurred along what is flat with it (Smooth). UrpOpen, UrpBlur and UrpLast are URP 17.3's own sums as the game asks for them (eight looks, the high blur), at the picture's size or at half of it (_BenchUrp.x 1 or 0.5), to set the two beside each other (602).
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

TEXTURE2D(_BenchFacings);
TEXTURE2D(_BenchOpen);
float4 _BenchForward;
float4 _BenchReach;

struct Whole
{
    float4 positionCS : SV_POSITION;
};

Whole BenchWhole(uint id : SV_VertexID)
{
    Whole o;
    o.positionCS = GetFullScreenTriangleVertexPosition(id);
    return o;
}

float4 BenchFacing(Varyings input) : SV_Target
{
    float3 facing = normalize(input.normalWS);
    if (_BenchThrough.w > 0.0 && dot(facing, _WorldSpaceCameraPos - input.positionWS) < 0.0) facing = -facing;
    return float4(facing, dot(input.positionWS - _WorldSpaceCameraPos, _BenchForward.xyz));
}

float4x4 _BenchFromClip;

float3 BenchPlace(float2 uv, float depth)
{
    float4 far = mul(_BenchFromClip, float4(uv * 2.0 - 1.0, 0.5, 1.0));
    float3 ray = far.xyz / far.w - _WorldSpaceCameraPos;
    return _WorldSpaceCameraPos + ray * (depth / dot(ray, _BenchForward.xyz));
}

float4 Open(Whole input) : SV_Target
{
    const int taps = 16;
    float2 uv = input.positionCS.xy / _ScreenParams.xy;
    float4 here = SAMPLE_TEXTURE2D_LOD(_BenchFacings, sampler_PointClamp, uv, 0);
    if (here.w <= 0.0) return 1.0;
    float3 at = BenchPlace(uv, here.w);
    float turn = frac(52.9829189 * frac(dot(floor(input.positionCS.xy), float2(0.06711056, 0.00583715))));
    float shut = 0.0;
    for (int i = 0; i < taps; i++)
    {
        float up = 1.0 - 2.0 * frac((i + turn) * 0.61803399);
        float round = 6.2831853 * frac(i * 0.75487767 + turn * 7.0);
        float across = sqrt(1.0 - up * up);
        float3 way = float3(across * cos(round), up, across * sin(round));
        way = dot(way, here.xyz) < 0.0 ? -way : way;
        float3 to = at + way * (_BenchReach.x * sqrt((i + 1.0) / taps));
        float4 clip = mul(unity_MatrixVP, float4(to, 1.0));
        float2 seenAt = clip.xy / clip.w * 0.5 + 0.5;
        if (clip.w <= 0.0 || any(seenAt < 0.0) || any(seenAt > 1.0)) continue;
        float seen = SAMPLE_TEXTURE2D_LOD(_BenchFacings, sampler_PointClamp, seenAt, 0).w;
        if (seen <= 0.0 || abs(here.w - seen) > _BenchReach.x) continue;
        float3 toward = BenchPlace(seenAt, seen) - at;
        shut += max(dot(toward, here.xyz) - 0.002 * here.w, 0.0) / (dot(toward, toward) + 0.0001);
    }
    return 1.0 - pow(saturate(shut * _BenchReach.x * _BenchReach.y / taps), 0.6);
}

float4 Smooth(Whole input) : SV_Target
{
    float2 texel = 1.0 / _ScreenParams.xy, uv = input.positionCS.xy * texel;
    float4 here = SAMPLE_TEXTURE2D_LOD(_BenchFacings, sampler_PointClamp, uv, 0);
    float sum = 0.0, weight = 1e-4;
    for (int y = -3; y <= 3; y++)
        for (int x = -3; x <= 3; x++)
        {
            float2 to = uv + float2(x, y) * texel;
            float4 there = SAMPLE_TEXTURE2D_LOD(_BenchFacings, sampler_PointClamp, to, 0);
            float w = smoothstep(0.8, 0.95, dot(there.xyz, here.xyz)) * step(abs(there.w - here.w), 0.05 + 0.02 * here.w);
            sum += w * SAMPLE_TEXTURE2D_LOD(_BenchOpen, sampler_PointClamp, to, 0).r;
            weight += w;
        }
    return weight < 0.5 ? 1.0 : sum / weight;
}

float4 _BenchUrp;

static const float UrpTurns[8] = { 0.0, 0.33984375, 0.75390625, 0.56640625, 0.984375, 0.07421875, 0.23828125, 0.640625 };
static const float UrpRounds[8] = { 0.9296875, 0.76171875, 0.1333333, 0.015625, 0.0, 0.10546875, 0.640625, 0.74609375 };

float UrpDepth(float2 uv)
{
    return SAMPLE_TEXTURE2D_LOD(_BenchFacings, sampler_PointClamp, uv + 0.5 * _BenchUrp.zw * (1.0 - (_BenchUrp.x - 0.5) * 2.0), 0).w;
}

float UrpNoise(float2 at, int k)
{
    at += k * 5.588238;
    return frac(52.9829189 * frac(dot(at, float2(0.06711056, 0.00583715))));
}

float4 UrpOpen(Whole input) : SV_Target
{
    float2 uv = input.positionCS.xy * _BenchUrp.zw / _BenchUrp.x;
    float depth = UrpDepth(uv);
    if (depth <= 0.0 || depth > 100.0) return 0.0;
    float3 n = SAMPLE_TEXTURE2D_LOD(_BenchFacings, sampler_PointClamp, uv, 0).xyz, at = BenchPlace(uv, depth);
    float shut = 0.0;
    for (int k = 0; k < 8; k++)
    {
        float noise = UrpNoise(uv / _BenchUrp.zw * _BenchUrp.x, k), up = frac(UrpTurns[k] + noise) * 2.0 - 1.0, round = (UrpRounds[k] + noise) * 6.28318530718;
        float across = sqrt(1.0 - up * up);
        float3 way = float3(across * cos(round), across * sin(round), up) * sqrt((k + 1.0) / 8.0);
        way = dot(way, n) < 0.0 ? -way : way;
        float3 to = at + way * _BenchReach.x;
        float4 clip = mul(unity_MatrixVP, float4(to, 1.0));
        float far = dot(to - _WorldSpaceCameraPos, _BenchForward.xyz);
        float2 seenAt = saturate(clip.xy / clip.w * 0.5 + 0.5);
        float seen = UrpDepth(seenAt);
        if (seen <= 0.0 || abs(far - seen) >= _BenchReach.x) continue;
        float3 toward = BenchPlace(seenAt, seen) - at;
        shut += max(dot(toward, n) - 0.004 * depth, 0.0) / (dot(toward, toward) + 0.0001);
    }
    float falls = 1.0 - depth / 100.0;
    return float4(pow(saturate(shut * _BenchReach.x * _BenchReach.y * falls * falls / 8.0), 0.6), n * 0.5 + 0.5);
}

float UrpAlike(float4 a, float4 b)
{
    return smoothstep(0.8, 1.0, dot(a.yzw * 2.0 - 1.0, b.yzw * 2.0 - 1.0));
}

float4 UrpBlur(Whole input) : SV_Target
{
    float2 texel = _BenchUrp.zw / _BenchUrp.x, uv = input.positionCS.xy * texel, step = _BenchUrp.y > 0.5 ? float2(0.0, texel.y) : float2(texel.x, 0.0);
    float4 here = SAMPLE_TEXTURE2D_LOD(_BenchOpen, sampler_LinearClamp, uv, 0);
    float sum = here.x * 0.227027027, weight = 0.227027027;
    for (int k = 0; k < 4; k++)
    {
        float4 there = SAMPLE_TEXTURE2D_LOD(_BenchOpen, sampler_LinearClamp, uv + step * (k < 2 ? 1.3846153846 : 3.2307692308) * (k % 2 ? 1.0 : -1.0), 0);
        float w = UrpAlike(here, there) * (k < 2 ? 0.3162162162 : 0.0702702703);
        sum += there.x * w;
        weight += w;
    }
    return float4(sum / weight, here.yzw);
}

float4 UrpLast(Whole input) : SV_Target
{
    float2 texel = _BenchUrp.zw / _BenchUrp.x, uv = input.positionCS.xy * _BenchUrp.zw;
    float4 here = SAMPLE_TEXTURE2D_LOD(_BenchOpen, sampler_LinearClamp, uv, 0);
    float sum = here.x, weight = 1.0;
    for (int k = 0; k < 4; k++)
    {
        float4 there = SAMPLE_TEXTURE2D_LOD(_BenchOpen, sampler_LinearClamp, uv + texel * float2(k % 2 ? 1.0 : -1.0, k < 2 ? -1.0 : 1.0), 0);
        float w = UrpAlike(here, there);
        sum += there.x * w;
        weight += w;
    }
    return 1.0 - sum / weight;
}
