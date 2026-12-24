// URP's lighting as a shader of ours that is not the kit's asks for it (the cut leaves'): the bench's one sun with its shadow, and its lamps as URP's additional lights, over the sums the kit's pass reads (Shaders/LitInput.hlsl).
#ifndef KIT_BENCH_LIGHTING
#define KIT_BENCH_LIGHTING

#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"

float _AlphaToMaskAvailable;

float3 TransformObjectToWorldNormal(float3 n) { return n; }
float2 GetNormalizedScreenSpaceUV(float4 positionCS) { return positionCS.xy / _ScreenParams.xy; }
float4 TransformWorldToShadowCoord(float3 p) { return float4(p, 1.0); }
float3 ApplyShadowBias(float3 p, float3 n, float3 toLight) { return p + _BenchSunWay.xyz * _ShadowBias.x; }
float4 ApplyShadowClamping(float4 p) { return p; }

Light GetMainLight(float4 at)
{
    Light light;
    light.direction = _BenchSunWay.xyz;
    light.color = _BenchSunLight.rgb;
    light.distanceAttenuation = 1.0;
    light.shadowAttenuation = MainLightRealtimeShadow(at.xyz);
    light.layerMask = 1u;
    return light;
}

uint GetAdditionalLightsCount() { return (uint)_BenchCounts.y; }

Light GetAdditionalLight(uint k, float3 p)
{
    Light light = (Light)0;
    float3 to = _BenchLamps[k].xyz - p;
    float d2 = dot(to, to), reach = _BenchLamps[k].w, edge = saturate(1.0 - d2 * d2 / (reach * reach * reach * reach));
    light.direction = to / sqrt(max(d2, 1e-4));
    light.color = _BenchLampColours[k].w > 0.5 ? 0.0 : _BenchLampColours[k].rgb;
    light.distanceAttenuation = edge * edge / (d2 + 0.35 + 0.3 * max(reach - 12.0, 0.0));
    return light;
}

#define LIGHT_LOOP_BEGIN(count) for (uint lightIndex = 0; lightIndex < count; lightIndex++) {
#define LIGHT_LOOP_END }

#endif
