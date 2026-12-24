// The ashore bench's lighting, with the two questions the deep's veil asks besides: whether the sun reaches a place in the water, and how far the shadows' end is.
#ifndef DEEP_BENCH_LIGHTING
#define DEEP_BENCH_LIGHTING

#include "../../../../../ashore-bench/include/Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

float GetMainLightShadowFade(float3 p)
{
    return smoothstep(_BenchShadowTo.x, _BenchShadowTo.y, distance(p, _WorldSpaceCameraPos));
}

float MainLightRealtimeShadow(float4 at)
{
    float3 seen = mul(_BenchToShadow, at).xyz;
    if (any(seen < 0.0) || any(seen > 1.0)) return 1.0;
    return _BenchShadow.SampleCmpLevelZero(sampler_BenchCompare, seen.xy, seen.z + _BenchShadowTo.w);
}

#endif
