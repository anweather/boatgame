// The parts of URP's Core.hlsl the land's, the grass's and the trees' passes read, written small so they compile to SPIR-V with no Unity: the texture macros (each texture and sampler numbered in the order it is named, so the vertex and fragment shaders agree) and the camera's matrices. The island stands at the origin, untransformed.
#ifndef ASHORE_BENCH_CORE
#define ASHORE_BENCH_CORE

#define PI 3.14159265359
#define char benchChar
#define UNITY_MATRIX_M float4x4(1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1)
#define UNITY_REVERSED_Z 1
#define UNITY_SPACE_TRANSFORMS_INCLUDED

#define TEXTURE2D(name) [[vk::binding(__COUNTER__ + 100)]] Texture2D name
#define SAMPLE_TEXTURE2D_ARRAY_GRAD(name, smp, uv, slice, across, down) name.SampleGrad(smp, float3(uv, slice), across, down)
#define TEXTURE2D_ARRAY(name) Texture2DArray name
#define TEXTURE3D(name) [[vk::binding(__COUNTER__ + 100)]] Texture3D name
#define SAMPLER(name) [[vk::binding(__COUNTER__ + 100)]] SamplerState name
#define SAMPLE_TEXTURE2D(tex, smp, uv) tex.Sample(smp, uv)
#define SAMPLE_TEXTURE2D_LOD(tex, smp, uv, lod) tex.SampleLevel(smp, uv, lod)
#define SAMPLE_TEXTURE2D_BIAS(tex, smp, uv, bias) tex.SampleBias(smp, uv, bias)
#define TEXTURE2D_X(name) TEXTURE2D(name)
#define SAMPLE_TEXTURE2D_X_LOD(tex, smp, uv, lod) tex.SampleLevel(smp, uv, lod)
#define SAMPLE_TEXTURE3D_LOD(tex, smp, uv, lod) tex.SampleLevel(smp, uv, lod)
#define LOAD_TEXTURE2D(tex, at) tex.Load(int3(at, 0))
#define CBUFFER_START(name)
#define CBUFFER_END
#define UNITY_VERTEX_INPUT_INSTANCE_ID
#define UNITY_SETUP_INSTANCE_ID(input)

SAMPLER(sampler_LinearClamp);
float4 _ScaledScreenParams;
SAMPLER(sampler_PointClamp);
SAMPLER(sampler_LinearRepeat);

float3 _WorldSpaceCameraPos;
float4 _Time;
float4 _ScreenParams;
float4 unity_FogColor;
float4x4 unity_MatrixVP;
float4x4 unity_MatrixV;
#define UNITY_MATRIX_V unity_MatrixV
#define UNITY_MATRIX_VP unity_MatrixVP

float4 _BenchFar;

float3 TransformObjectToWorld(float3 p) { return p + _BenchFar.xyz; }
float3 TransformObjectToWorldNormal(float3 n) { return n; }
float4 TransformWorldToHClip(float3 p) { return mul(unity_MatrixVP, float4(p, 1.0)); }
float2 GetNormalizedScreenSpaceUV(float4 positionCS) { return positionCS.xy / _ScreenParams.xy; }

#endif
