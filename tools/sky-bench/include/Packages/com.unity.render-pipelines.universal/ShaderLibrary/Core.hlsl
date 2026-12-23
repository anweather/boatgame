// The few macros and functions of URP's Core.hlsl that the sky's shader reads, so it compiles to SPIR-V with no Unity.
#ifndef SKY_BENCH_CORE
#define SKY_BENCH_CORE

#define PI 3.14159265359

#define TEXTURE2D(name) Texture2D name
#define TEXTURE3D(name) Texture3D name
#define SAMPLER(name) SamplerState name
static float BenchReads = 0.0, BenchSteps = 0.0, BenchLooks = 0.0;
#ifdef BENCH_COUNT
#define BENCH_READ BenchReads++,
#else
#define BENCH_READ
#endif
#define SAMPLE_TEXTURE2D(tex, smp, uv) tex.Sample(smp, uv)
#define SAMPLE_TEXTURE2D_LOD(tex, smp, uv, lod) (BENCH_READ tex.SampleLevel(smp, uv, lod))
#define SAMPLE_TEXTURE2D_GRAD(tex, smp, uv, dx, dy) (BENCH_READ tex.SampleGrad(smp, uv, dx, dy))
#define UNITY_MATRIX_I_VP unity_MatrixInvVP
#define SAMPLE_TEXTURE3D_LOD(tex, smp, uvw, lod) (BENCH_READ tex.SampleLevel(smp, uvw, lod))

float3 _WorldSpaceCameraPos;
float4 _Time;
float4 _ScreenParams;
float4 unity_FogColor;
float4 _ScaledScreenParams;
float4x4 unity_MatrixVP;
float4x4 unity_MatrixInvVP;

float3 BenchColumn(int n) { return float3(unity_MatrixInvVP[0][n], unity_MatrixInvVP[1][n], unity_MatrixInvVP[2][n]); }

float4x4 BenchToWorld()
{
    float3 right = normalize(BenchColumn(0)), down = -normalize(BenchColumn(1)), back = _WorldSpaceCameraPos - BenchColumn(3);
    return float4x4(right.x, down.x, back.x, 0.0, right.y, down.y, back.y, 0.0, right.z, down.z, back.z, 0.0, 0.0, 0.0, 0.0, 1.0);
}

float4x4 BenchLens()
{
    return float4x4(1.0 / length(BenchColumn(0)), 0.0, 0.0, 0.0, 0.0, 1.0 / length(BenchColumn(1)), 0.0, 0.0, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0, 0.0, 1.0);
}

#define UNITY_MATRIX_I_V BenchToWorld()
#define UNITY_MATRIX_P BenchLens()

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

float4 TransformObjectToHClip(float3 p)
{
    return mul(unity_MatrixVP, float4(p, 1.0));
}

#endif
