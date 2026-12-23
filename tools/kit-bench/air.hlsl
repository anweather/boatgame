// What the game's flame and smoke shaders (Land/Shaders/Flame.shader and Smoke.shader, compiled as they stand but for their includes) read of Unity, for the kit bench: the scene's depth from the bench's facings, the sun, a flat world, no fog; and the vertex stage that hands them a card's numbers, packed in the bench's own vertex (its normal and its texture place: for a flame its seed, its age and how much it shows; for smoke its grey, a warmth and how much it shows). BENCH_VERT is the shader's own vertex function.
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"

#define SAMPLE_TEXTURE2D_GRAD(tex, smp, uv, gx, gy) tex.SampleGrad(smp, uv, gx, gy)
#define _MainLightColor _BenchSunLight
#define _ZBufferParams 0.0

TEXTURE2D(_BenchFacings);

float4 BentClip(float3 world)
{
    return mul(unity_MatrixVP, float4(world, 1.0));
}

float4 ComputeScreenPos(float4 clip)
{
    return float4((clip.xy + clip.w) * 0.5, clip.z, clip.w);
}

float SampleSceneDepth(float2 uv)
{
    float deep = SAMPLE_TEXTURE2D_LOD(_BenchFacings, sampler_PointClamp, uv, 0).w;
    return deep <= 0.0 ? -1e6 : -deep;
}

float LinearEyeDepth(float z, float unread)
{
    return z < 0.0 ? -z : 0.1 / max(z, 1e-9);
}

half3 AiredBy(half3 c, float away)
{
    return c;
}
