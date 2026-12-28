// URP's reading of the depth picture as the beam asks it, from the bench's own: a reversed depth with no far end, near 0.1 m.
#ifndef DARK_BENCH_DEPTH
#define DARK_BENCH_DEPTH

TEXTURE2D(_BenchDeep);
float4 _ZBufferParams;

#define _CameraDepthTexture _BenchDeep
#define SAMPLE_TEXTURE2D_X_LOD SAMPLE_TEXTURE2D_LOD
float SampleSceneDepth(float2 uv) { return SAMPLE_TEXTURE2D_LOD(_BenchDeep, sampler_PointClamp, uv, 0).r; }
float LinearEyeDepth(float raw, float4 params) { return 0.1 / max(raw, 1e-6); }

#endif
