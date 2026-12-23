// The kit bench's stand-ins for what lies round a settlement, no game code: a clear sky from its horizon's colour to its zenith's with a glow about the sun (BenchSky), still water that mirrors the scene drawn upside down under it (BenchWater: the more the flatter it is seen, shaken by a few small ripples, brown where it is shallow), and a thin haze that grows with distance, with a soft bloom about lit lamps (BenchHaze). They are there to show a place's reflections and depth, not how the game's sea and air look.
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

TEXTURE2D(_BenchMirror);
TEXTURE2D(_BenchLit);
TEXTURE2D(_BenchFacings);
float4x4 _BenchFromClip;
float4 _BenchForward;
float4 _BenchHorizon, _BenchZenith, _BenchShallow, _BenchDeep;
float4 _BenchFlip;
#define BENCH_SMOKES 24
float4 _BenchSmokes[BENCH_SMOKES];
float4 _BenchWind;

struct Whole
{
    float4 positionCS : SV_POSITION;
};

float3 BenchRay(float2 uv)
{
    float4 far = mul(_BenchFromClip, float4(uv * 2.0 - 1.0, 0.5, 1.0));
    return normalize(far.xyz / far.w - _WorldSpaceCameraPos);
}

float3 BenchSkyAt(float3 ray)
{
    if (_BenchGlow.w > 0.5) return BenchAir(ray);
    float up = saturate(ray.y);
    float3 c = lerp(_BenchHorizon.rgb, _BenchZenith.rgb, 1.0 - pow(1.0 - up, 3.2));
    float toSun = saturate(dot(ray, _BenchSunWay.xyz));
    float low = saturate(1.0 - _BenchSunWay.y * 1.6);
    c += _BenchSunLight.rgb * (0.16 * low * pow(toSun, 6.0) + 0.22 * pow(toSun, 90.0));
    return c;
}

float4 BenchSky(Whole input) : SV_Target
{
    float3 ray = BenchRay(input.positionCS.xy / _ScreenParams.xy);
    ray.y *= _BenchFlip.x;
    return float4(BenchSkyAt(ray), 1.0);
}

float4 BenchWater(Varyings input) : SV_Target
{
    float3 normal = normalize(input.normalWS), to = input.positionWS - _WorldSpaceCameraPos;
    float away = length(to), deep = input.uv.x;
    float3 ray = to / away;
    float2 uv = input.positionCS.xy / _ScreenParams.xy;
    float2 shaken = uv + float2(normal.x, normal.z) * float2(0.35, 0.9) / (1.0 + away * 0.02);
    float3 mirrored = SAMPLE_TEXTURE2D_LOD(_BenchMirror, sampler_PointClamp, saturate(shaken), 0).rgb;
    float facing = saturate(dot(-ray, normalize(float3(normal.x * 0.4, 1.0, normal.z * 0.4))));
    float fresnel = 0.03 + 0.97 * pow(1.0 - facing, 5.0);
    float sun = saturate(_BenchSunWay.y) * 0.6 + 0.25;
    float3 body = lerp(_BenchShallow.rgb, _BenchDeep.rgb, saturate(deep / _BenchShallow.w)) * (_BenchSunLight.rgb * sun * 0.7 + _BenchHorizon.rgb * 0.5);
    body *= lerp(1.0, 0.22, saturate(input.uv.y));
    float edge = saturate(deep / 0.1);
    float3 c = lerp(body, mirrored, saturate(fresnel * 1.15 + 0.1) * lerp(0.6, 1.0, edge));
    return float4(BenchHazed(c, input.positionWS), 1.0);
}

float BenchSmokeNoise(float3 p)
{
    float3 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float4 n = float4(0.0, 57.0, 113.0, 170.0) + dot(i, float3(1.0, 57.0, 113.0));
    float4 lo = frac(sin(n) * 43758.5453), hi = frac(sin(n + 1.0) * 43758.5453), at = lerp(lo, hi, f.x);
    float2 up = lerp(at.xz, at.yw, f.y);
    return lerp(up.x, up.y, f.z);
}

float3 BenchPlume(float t, float size)
{
    float high = (7.0 + 13.0 * size) * (1.0 - exp(-1.9 * t)), away = 34.0 * t * t + 5.0 * t;
    return float3(_BenchWind.x * away, high + 3.0 * t, _BenchWind.y * away);
}

float BenchSmokeOver(float3 ray, float away)
{
    float thick = 0.0;
    for (int k = 0; k < (int)_BenchWind.w; k++)
    {
        float3 foot = _BenchSmokes[k].xyz;
        float size = _BenchSmokes[k].w;
        float3 centre = foot + BenchPlume(0.5, size) - _WorldSpaceCameraPos;
        float along = max(dot(centre, ray), 0.0);
        if (length(centre - ray * along) > 34.0) continue;
        for (int j = 0; j < 22; j++)
        {
            float t = pow((j + 0.5) / 22.0, 1.5), round = size * 0.6 + (1.6 + 2.2 * size) * pow(t, 0.8);
            float3 at = foot + BenchPlume(t, size);
            at.xz += (float2(BenchSmokeNoise(float3(t * 9.0, k * 3.7, 1.0)), BenchSmokeNoise(float3(t * 9.0, k * 5.3, 7.0))) - 0.5) * (4.5 * t);
            float3 to = at - _WorldSpaceCameraPos;
            float s = dot(to, ray);
            if (s < 0.1) continue;
            float3 off = to - ray * s;
            float d2 = dot(off, off) / (round * round);
            if (d2 > 4.5) continue;
            float before = saturate((away - s) / round * 0.5 + 0.5);
            float3 seen = (_WorldSpaceCameraPos + ray * s - foot) / (0.35 + round * 0.55);
            float torn = BenchSmokeNoise(seen * 1.3 + k * 7.0) * 0.6 + BenchSmokeNoise(seen * 3.1 + k) * 0.4;
            thick += before * exp(-1.7 * d2) * smoothstep(0.22, 0.72, torn) * size * 0.5 / (0.25 + round) * pow(1.0 - t, 0.9) * 1.6;
        }
    }
    return 1.0 - exp(-thick * _BenchWind.z);
}

float4 BenchHaze(Whole input) : SV_Target
{
    float2 uv = input.positionCS.xy / _ScreenParams.xy;
    float3 c = SAMPLE_TEXTURE2D_LOD(_BenchLit, sampler_PointClamp, uv, 0).rgb;
    if (_BenchFlip.z > 0.0)
        for (int i = 1; i <= 220; i++)
        {
            float turn = frac(52.9829189 * frac(dot(floor(input.positionCS.xy), float2(0.06711056, 0.00583715))));
            float reach = pow((i - turn) / 220.0, 1.2) * 0.045, a = i * 2.39996 + turn * 6.2831853;
            float2 to = uv + float2(cos(a) * _ScreenParams.y / _ScreenParams.x, sin(a)) * reach;
            float3 there = min(SAMPLE_TEXTURE2D_LOD(_BenchLit, sampler_PointClamp, saturate(to), 0).rgb, 12.0);
            c += max(there - 1.0, 0.0) * (0.024 * exp(-reach * 75.0));
        }
    float deep = SAMPLE_TEXTURE2D_LOD(_BenchFacings, sampler_PointClamp, uv, 0).w;
    float3 ray = BenchRay(uv);
    float away = deep <= 0.0 ? 1e5 : deep / max(dot(ray, _BenchForward.xyz), 0.05);
    float3 level = normalize(float3(ray.x, max(ray.y, 0.02), ray.z));
    if (deep > 0.0) c = lerp(BenchSkyAt(level), c, exp(-max(away - 25.0, 0.0) / _BenchFlip.y));
    float over = _BenchWind.w > 0.0 ? BenchSmokeOver(ray, away) : 0.0;
    float3 grey = BenchSkyAt(normalize(float3(level.x, 0.12, level.z))) * 0.62 + _BenchSunLight.rgb * (0.1 + 0.16 * pow(saturate(dot(ray, _BenchSunWay.xyz)), 3.0));
    return float4(lerp(c, grey, over), 1.0);
}
