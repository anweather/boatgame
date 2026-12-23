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
float4 _BenchPool, _BenchBrinePale, _BenchBrineDeep;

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
    float edge = saturate(deep / 0.1);
    float lit = 0.5 + 0.5 * MainLightRealtimeShadow(input.positionWS);
    float3 c = lerp(body, mirrored, saturate(fresnel * 1.15 + 0.1) * lerp(0.6, 1.0, edge));
    if (input.uv.y > 2.5)
    {
        float3 tile = lerp(_BenchPool.rgb, _BenchPool.rgb * 0.35, saturate(deep));
        c = lerp(tile * (_BenchSunLight.rgb * sun * lit + _BenchHorizon.rgb * 0.35), BenchSkyAt(reflect(ray, float3(normal.x * 0.3, 1.0, normal.z * 0.3))) * 0.9, saturate(fresnel * 1.1 + 0.12));
    }
    else if (input.uv.y > 0.5)
    {
        float2 still = uv + float2(sin(input.positionWS.x * 2.1 + input.positionWS.z * 0.9), sin(input.positionWS.z * 2.7 - input.positionWS.x * 0.8)) * float2(0.0005, 0.0011);
        float3 brine = lerp(_BenchBrinePale.rgb, _BenchBrineDeep.rgb, saturate(input.uv.y - 1.0));
        float crust = saturate(1.0 - deep / 0.05);
        brine = lerp(brine, float3(0.8, 0.74, 0.74), crust * 0.7);
        c = lerp(brine * (_BenchSunLight.rgb * sun * lit + _BenchHorizon.rgb * 0.42), SAMPLE_TEXTURE2D_LOD(_BenchMirror, sampler_PointClamp, saturate(still), 0).rgb, saturate(fresnel * 1.25 + 0.13));
    }
    return float4(BenchHazed(c, input.positionWS), 1.0);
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
    if (deep <= 0.0) return float4(c, 1.0);
    float3 ray = BenchRay(uv);
    float away = deep / max(dot(ray, _BenchForward.xyz), 0.05);
    ray.y = max(ray.y, 0.02);
    return float4(lerp(BenchSkyAt(normalize(ray)), c, exp(-max(away - 25.0, 0.0) / _BenchFlip.y)), 1.0);
}
