// The ashore bench's Lighting.hlsl for the dam's own passes (702): with the sky's own light where the game's falling water asks for a reflection.
#ifndef DAM_BENCH_LIGHTING
#define DAM_BENCH_LIGHTING

#include "../../../../include/Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

half3 GlossyEnvironmentReflection(float3 way, float3 at, float rough, float shut, float2 uv) { return SampleSH(way); }

#endif
