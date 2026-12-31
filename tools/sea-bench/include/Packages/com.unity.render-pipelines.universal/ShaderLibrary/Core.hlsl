// The parts of URP's Core.hlsl the sea's pass reads, written small so it compiles to SPIR-V with no Unity: the texture macros (each texture and sampler numbered in the order it is named, so the vertex and fragment shaders agree), the camera's matrices, and the screen's and depth's sums. The picture's first row is its top, in clip space, on the screen and in every texture.
#ifndef SEA_BENCH_CORE
#define SEA_BENCH_CORE

#define PI 3.14159265359
#define UNITY_REVERSED_Z 1
#define UNITY_SPACE_TRANSFORMS_INCLUDED

#define TEXTURE2D(name) [[vk::binding(__COUNTER__ + 100)]] Texture2D name
#define SAMPLE_TEXTURE2D_ARRAY_GRAD(name, smp, uv, slice, across, down) name.SampleGrad(smp, float3(uv, slice), across, down)
#define TEXTURE2D_ARRAY(name) Texture2DArray name
#define TEXTURE3D(name) [[vk::binding(__COUNTER__ + 100)]] Texture3D name
#define TEXTURE2D_X(name) TEXTURE2D(name)
#define SAMPLER(name) [[vk::binding(__COUNTER__ + 100)]] SamplerState name
#define SAMPLE_TEXTURE2D(tex, smp, uv) tex.Sample(smp, uv)
#define SAMPLE_TEXTURE2D_LOD(tex, smp, uv, lod) tex.SampleLevel(smp, uv, lod)
#define SAMPLE_TEXTURE2D_X_LOD(tex, smp, uv, lod) tex.SampleLevel(smp, uv, lod)
#define SAMPLE_TEXTURE2D_GRAD(tex, smp, uv, dx, dy) tex.SampleGrad(smp, uv, dx, dy)
#define SAMPLE_TEXTURE3D_LOD(tex, smp, uvw, lod) tex.SampleLevel(smp, uvw, lod)
#define LOAD_TEXTURE2D(tex, at) tex.Load(int3(at, 0))
#define CBUFFER_START(name)
#define CBUFFER_END

SAMPLER(sampler_LinearClamp);
SAMPLER(sampler_LinearRepeat);
SAMPLER(sampler_PointClamp);

float3 _WorldSpaceCameraPos;
float4 _Time;
float4 _ScreenParams;
float4 _ScreenSize;
float4 _ZBufferParams;
float4 unity_FogColor;
float4x4 unity_ObjectToWorld;
float4x4 unity_MatrixVP;
float4x4 unity_MatrixV;
float4x4 glstate_matrix_projection;

#define UNITY_MATRIX_M unity_ObjectToWorld
#define UNITY_MATRIX_V unity_MatrixV
#define UNITY_MATRIX_P glstate_matrix_projection

float4x4 GetWorldToHClipMatrix() { return unity_MatrixVP; }
float4x4 GetWorldToViewMatrix() { return unity_MatrixV; }
float3 TransformObjectToWorld(float3 p) { return mul(unity_ObjectToWorld, float4(p, 1.0)).xyz; }
float3 TransformObjectToWorldNormal(float3 n) { return normalize(mul((float3x3)unity_ObjectToWorld, n)); }
float4 TransformWorldToHClip(float3 p) { return mul(unity_MatrixVP, float4(p, 1.0)); }
float3 GetWorldSpaceNormalizeViewDir(float3 p) { return normalize(_WorldSpaceCameraPos - p); }
float4 ComputeScreenPos(float4 positionCS) { return float4((positionCS.xy + positionCS.w) * 0.5, positionCS.zw); }
float2 GetNormalizedScreenSpaceUV(float4 positionCS) { return positionCS.xy * _ScreenSize.zw; }

float2 ComputeNormalizedDeviceCoordinates(float3 position, float4x4 clipSpaceTransform)
{
    float4 clip = mul(clipSpaceTransform, float4(position, 1.0));
    return clip.xy / clip.w * 0.5 + 0.5;
}

float LinearEyeDepth(float depth, float4 zBufferParam) { return 1.0 / (zBufferParam.z * depth + zBufferParam.w); }
float LinearEyeDepth(float3 positionWS, float4x4 viewMatrix) { return abs(mul(viewMatrix, float4(positionWS, 1.0)).z); }

float InterleavedGradientNoise(float2 pixCoord, int frameCount)
{
    const float3 magic = float3(0.06711056, 0.00583715, 52.9829189);
    return frac(magic.z * frac(dot(pixCoord + frameCount * float2(2.083, 4.867), magic.xy)));
}

#endif
