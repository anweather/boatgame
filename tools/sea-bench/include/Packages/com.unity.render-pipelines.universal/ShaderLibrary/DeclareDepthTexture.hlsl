// The depth of everything solid behind the sea, as URP's DeclareDepthTexture.hlsl names it.
#ifndef SEA_BENCH_DEPTH
#define SEA_BENCH_DEPTH

TEXTURE2D_X(_CameraDepthTexture);

float SampleSceneDepth(float2 uv) { return SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, uv, 0).r; }

#endif
