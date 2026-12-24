// URP's depth picture as the deep's veil asks it, from the bench's own depth: its near plane over the metres ahead.
#ifndef DEEP_BENCH_DEPTH
#define DEEP_BENCH_DEPTH

TEXTURE2D(_CameraDepthTexture);
float SampleSceneDepth(float2 uv) { return SAMPLE_TEXTURE2D_LOD(_CameraDepthTexture, sampler_PointClamp, uv, 0).r; }
float LinearEyeDepth(float raw, float4 how) { return how.x / max(raw, 1e-7); }

#endif
