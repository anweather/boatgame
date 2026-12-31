// The castle bench's lighting: the ashore bench's sun, shadow and sky (tools/ashore-bench/include), and the six lamps nearest the eye as URP hands a shader its point lights (HomeVillageLamps.cs gives six).
#ifndef CASTLE_BENCH_LIGHTING
#define CASTLE_BENCH_LIGHTING

#include "../../../../../ashore-bench/include/Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

#define _ADDITIONAL_LIGHTS 1

struct InputData
{
    float3 positionWS;
    float2 normalizedScreenSpaceUV;
};

float4 _BenchLamps[6];
float4 _BenchLampLight;

uint GetAdditionalLightsCount() { return 6u; }

Light GetAdditionalLight(uint k, float3 p)
{
    float3 to = _BenchLamps[k].xyz - p;
    float d2 = max(dot(to, to), 1e-4), part = d2 / (_BenchLampLight.w * _BenchLampLight.w), smooth1 = saturate(1.0 - part * part);
    Light light;
    light.direction = to * rsqrt(d2);
    light.color = _BenchLampLight.rgb * _BenchLamps[k].w;
    light.distanceAttenuation = smooth1 * smooth1 / d2;
    light.shadowAttenuation = 1.0;
    light.layerMask = 1u;
    return light;
}

#define LIGHT_LOOP_BEGIN(count) for (uint lightIndex = 0u; lightIndex < count; lightIndex++) {
#define LIGHT_LOOP_END }

#endif
