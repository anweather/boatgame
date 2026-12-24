// The few macros and functions of URP's Core.hlsl that the sky's shader reads, so it compiles to SPIR-V with no Unity.
#ifndef SKY_BENCH_CORE
#define SKY_BENCH_CORE

#define PI 3.14159265359
#define UNITY_REVERSED_Z 1

#define TEXTURE2D(name) Texture2D name
#define TEXTURE2D_ARRAY(name) Texture2DArray name
#define TEXTURE3D(name) Texture3D name
#define SAMPLER(name) SamplerState name
static float BenchReads = 0.0, BenchSteps = 0.0, BenchLooks = 0.0;
float StillAsked(float4 colour) { return 1e-20 * saturate(dot(colour, 1.0)); }
#ifdef BENCH_COUNT
#define BENCH_READ BenchReads++,
#else
#define BENCH_READ
#endif
#define SAMPLE_TEXTURE2D(tex, smp, uv) tex.Sample(smp, uv)
#define LOAD_TEXTURE2D(tex, texel) (BENCH_READ tex.Load(int3(texel, 0)))
#define SAMPLE_TEXTURE2D_LOD(tex, smp, uv, lod) (BENCH_READ tex.SampleLevel(smp, uv, lod))
#define SAMPLE_TEXTURE2D_GRAD(tex, smp, uv, dx, dy) (BENCH_READ tex.SampleGrad(smp, uv, dx, dy))
#define SAMPLE_TEXTURE2D_ARRAY_GRAD(tex, smp, uv, slice, dx, dy) (BENCH_READ tex.SampleGrad(smp, float3(uv, slice), dx, dy))
#define UNITY_MATRIX_I_VP unity_MatrixInvVP
#define SAMPLE_TEXTURE3D_LOD(tex, smp, uvw, lod) (BENCH_READ tex.SampleLevel(smp, uvw, lod))

float3 _WorldSpaceCameraPos;
float4 _Time;
float4 _ScreenParams;
float4 _ZBufferParams;
float4 unity_FogColor;
float4 _ScaledScreenParams;
float4x4 unity_MatrixVP;
float4x4 unity_MatrixInvVP;
float4x4 unity_MatrixInvV;
float4x4 glstate_matrix_projection;

#define UNITY_MATRIX_I_V unity_MatrixInvV
#define UNITY_MATRIX_P glstate_matrix_projection

float4 GetFullScreenTriangleVertexPosition(uint vertexID)
{
    float2 uv = float2((vertexID << 1) & 2, vertexID & 2);
    return float4(uv * 2.0 - 1.0, 0.5, 1.0);
}

float2 GetFullScreenTriangleTexCoord(uint vertexID)
{
    return float2((vertexID << 1) & 2, vertexID & 2);
}

float3 ComputeWorldSpacePosition(float2 uv, float depth, float4x4 inverse)
{
    float4 p = mul(inverse, float4(uv.x * 2.0 - 1.0, 1.0 - uv.y * 2.0, depth, 1.0));
    return p.xyz / p.w;
}

float3 TransformObjectToWorld(float3 p) { return p; }

float4 TransformWorldToHClip(float3 p) { return mul(unity_MatrixVP, float4(p, 1.0)); }

float4 TransformObjectToHClip(float3 p)
{
    return mul(unity_MatrixVP, float4(p, 1.0));
}

#endif
