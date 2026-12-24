// URP's shadow bias as the trees' and the land's shadow passes call it, written small.
#ifndef ASHORE_BENCH_SHADOWS
#define ASHORE_BENCH_SHADOWS

float3 ApplyShadowBias(float3 p, float3 n, float3 toLight) { return p - n * (1.0 - saturate(dot(toLight, n))) * 0.02; }
float4 ApplyShadowClamping(float4 p) { return p; }

#endif
