// The film's stand-in for still water, no game code: it mirrors the scene drawn upside down under it (the more the flatter it is seen, shaken by a few small ripples that move), brown-green where it is shallow and dark where it is deep, under the bench's own sky and haze.
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

TEXTURE2D(_BenchMirror);
SAMPLER(sampler_linear_clamp);
float4 _BenchForward;
float4 _BenchShallow, _BenchDeep;
float _BenchClock;

float2 BenchRipple(float2 p, float away)
{
    const float4 waves[6] = { float4(0.83, 0.55, 2.1, 1.1), float4(-0.42, 0.91, 3.3, 1.7), float4(0.97, -0.24, 5.2, 2.3), float4(0.2, 0.98, 7.9, 3.1), float4(-0.88, -0.47, 11.3, 3.9), float4(0.6, -0.8, 1.2, 0.7) };
    float2 slope = 0.0;
    float2 bent = p + 0.35 * float2(sin(p.y * 0.61), sin(p.x * 0.47 + 1.3));
    for (int k = 0; k < 6; k++)
    {
        float fine = saturate(1.6 - away * waves[k].z * 0.007);
        slope += waves[k].xy * (cos(dot(waves[k].xy, bent) * waves[k].z + _BenchClock * waves[k].w) * fine);
    }
    return slope * 0.0125;
}

float4 BenchWater(Varyings input) : SV_Target
{
    float3 to = input.positionWS - _WorldSpaceCameraPos;
    float away = length(to), deep = input.uv.x;
    float3 ray = to / away;
    float2 slope = BenchRipple(input.positionWS.xz, away);
    float2 ahead = normalize(_BenchForward.xz + 1e-4), aside = float2(ahead.y, -ahead.x);
    float2 uv = input.positionCS.xy / _ScreenParams.xy;
    float2 shaken = saturate(uv + float2(dot(slope, aside) * 0.4, dot(slope, ahead) * 1.0) / (1.0 + away * 0.05));
    float3 mirrored = SAMPLE_TEXTURE2D_LOD(_BenchMirror, sampler_linear_clamp, shaken, 0).rgb;
    float facing = saturate(dot(-ray, normalize(float3(-slope.x, 1.0, -slope.y))));
    float fresnel = 0.03 + 0.97 * pow(max(1.0 - facing, 1e-4), 5.0);
    float3 light = _BenchSunLight.rgb * (saturate(_BenchSunWay.y) * 0.45 + 0.1) + SampleSH(half3(0.0, 1.0, 0.0));
    float3 body = lerp(_BenchShallow.rgb, _BenchDeep.rgb, saturate(deep / 1.4)) * light + BenchLampLight(input.positionWS, float3(0.0, 1.0, 0.0), 0.05);
    float3 c = lerp(body, mirrored, saturate(fresnel * 1.1 + 0.09) * lerp(0.6, 1.0, saturate(deep / 0.1)));
    return float4(BenchHazed(c, input.positionWS), 1.0);
}
