// The ashore bench's Core.hlsl for the deep's own shaders: with BENCH_MANY each thing laid many at a draw stands by its own row of a buffer (its matrix, colour, light and lean, as DeepBenchTool writes them), where Unity's instancing would have them.
#ifndef DEEP_BENCH_CORE
#define DEEP_BENCH_CORE

#define TransformObjectToWorld BenchPlainPlace
#define TransformObjectToWorldNormal BenchPlainNormal
#include "../../../../../ashore-bench/include/Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#undef TransformObjectToWorld
#undef TransformObjectToWorldNormal
#define TEXTURE2D_X TEXTURE2D
#define SAMPLE_TEXTURE3D_LOD(tex, smp, uvw, lod) tex.SampleLevel(smp, uvw, lod)
#define UNITY_TRANSFER_INSTANCE_ID(from, to) to.which = benchOne
#undef UNITY_VERTEX_INPUT_INSTANCE_ID
#undef UNITY_SETUP_INSTANCE_ID
float4 _ZBufferParams;

float3 SRGBToLinear(float3 c) { return c <= 0.04045 ? c / 12.92 : pow(max((c + 0.055) / 1.055, 0.0), 2.4); }

float InterleavedGradientNoise(float2 pixel, int frame)
{
    return frac(52.9829189 * frac(dot(pixel, float2(0.06711056, 0.00583715))));
}

#ifdef BENCH_MANY
struct BenchOne
{
    #ifdef BENCH_FOLK
    float4 x, y, z, at, _FolkNow, _FolkWas, _FolkSays, _FolkFeels, _FolkTurns, _FolkFlow, _FolkBeats;
    #else
    float4 x, y, z, at, _DeepColour, _DeepLight, _DeepLean;
    #endif
};
[[vk::binding(__COUNTER__ + 100)]] StructuredBuffer<BenchOne> benchOnes;
static uint benchOne;
#define UNITY_VERTEX_INPUT_INSTANCE_ID nointerpolation uint which : BENCH_WHICH;
#define UNITY_SETUP_INSTANCE_ID(input) benchOne = input.which
#define UNITY_INSTANCING_BUFFER_START(name)
#define UNITY_DEFINE_INSTANCED_PROP(type, name)
#define UNITY_INSTANCING_BUFFER_END(name)
#define UNITY_ACCESS_INSTANCED_PROP(name, prop) benchOnes[benchOne].prop
float3 BenchTurned(float3 v) { BenchOne o = benchOnes[benchOne]; return o.x.xyz * v.x + o.y.xyz * v.y + o.z.xyz * v.z; }
float3 TransformObjectToWorld(float3 p) { return benchOnes[benchOne].at.xyz + BenchTurned(p); }
float3 TransformObjectToWorldDir(float3 v, bool whole = true) { v = BenchTurned(v); return whole ? normalize(v) : v; }
float3 TransformObjectToWorldNormal(float3 n, bool whole = true) { n = BenchTurned(n) / max(dot(benchOnes[benchOne].y.xyz, benchOnes[benchOne].y.xyz), 1e-9); return whole ? normalize(n) : n; }
#else
#define UNITY_VERTEX_INPUT_INSTANCE_ID
#define UNITY_SETUP_INSTANCE_ID(input)
float3 TransformObjectToWorld(float3 p) { return p; }
float3 TransformObjectToWorldNormal(float3 n) { return n; }
#endif

#endif
