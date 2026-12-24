// URP's reading of the depth picture, as the wet mirror asks it, from the bench's own: the facing pass keeps how far along the view each pixel lies (_BenchFacings, its fourth channel).
#ifndef KIT_BENCH_DEPTH
#define KIT_BENCH_DEPTH

TEXTURE2D(_BenchFacings);
#ifndef KIT_BENCH_LIT_INPUT
SamplerState sampler_PointClamp;
#endif
float4 _ZBufferParams;
float4 _BenchForward;
float4x4 _BenchFromClip;
#undef UNITY_MATRIX_I_VP
#define UNITY_MATRIX_I_VP _BenchFromClip
#define UNITY_SPACE_TRANSFORMS_INCLUDED

float SampleSceneDepth(float2 uv)
{
    float away = SAMPLE_TEXTURE2D_LOD(_BenchFacings, sampler_PointClamp, uv, 0).w;
    return away <= 0.0 ? 1e-5 : 1.0 / away;
}

float LinearEyeDepth(float raw, float4 params)
{
    return 1.0 / raw;
}

float3 BenchWorldPosition(float2 uv, float raw, float4x4 back)
{
    float4 far = mul(back, float4(uv * 2.0 - 1.0, 0.5, 1.0));
    float3 ray = normalize(far.xyz / far.w - _WorldSpaceCameraPos);
    return _WorldSpaceCameraPos + ray / (raw * max(dot(ray, _BenchForward.xyz), 0.05));
}

#define ComputeWorldSpacePosition BenchWorldPosition

#endif
