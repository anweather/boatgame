// The few macros and functions of URP's Core.hlsl that the sky's shader reads, so it compiles to SPIR-V with no Unity.
#ifndef SKY_BENCH_CORE
#define SKY_BENCH_CORE

#define PI 3.14159265359

#define TEXTURE2D(name) Texture2D name
#define TEXTURE3D(name) Texture3D name
#define SAMPLER(name) SamplerState name
#define SAMPLE_TEXTURE2D(tex, smp, uv) tex.Sample(smp, uv)
#define SAMPLE_TEXTURE2D_LOD(tex, smp, uv, lod) tex.SampleLevel(smp, uv, lod)
#define SAMPLE_TEXTURE3D_LOD(tex, smp, uvw, lod) tex.SampleLevel(smp, uvw, lod)
#define SAMPLE_TEXTURE2D_GRAD(tex, smp, uv, dx, dy) tex.SampleGrad(smp, uv, dx, dy)

float3 _WorldSpaceCameraPos;
float4 _Time;
float4 _ScreenParams;
float4 unity_FogColor;
float4x4 unity_MatrixVP;
float4x4 unity_MatrixInvVP;
float4 _ScaledScreenParams;
#define UNITY_MATRIX_I_VP unity_MatrixInvVP

float3 ComputeWorldSpacePosition(float2 place, float depth, float4x4 back)
{
    float4 h = mul(back, float4(place * 2.0 - 1.0, depth, 1.0));
    return h.xyz / h.w;
}

float4 GetFullScreenTriangleVertexPosition(uint vertexID)
{
    float2 uv = float2((vertexID << 1) & 2, vertexID & 2);
    return float4(uv * 2.0 - 1.0, 0.5, 1.0);
}

float2 GetFullScreenTriangleTexCoord(uint vertexID)
{
    return float2((vertexID << 1) & 2, vertexID & 2);
}

float4 TransformObjectToHClip(float3 p)
{
    return mul(unity_MatrixVP, float4(p, 1.0));
}

#endif
