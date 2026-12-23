// The picture of everything solid and the sky behind the sea, as URP's DeclareOpaqueTexture.hlsl names it.
#ifndef SEA_BENCH_OPAQUE
#define SEA_BENCH_OPAQUE

TEXTURE2D_X(_CameraOpaqueTexture);

float3 SampleSceneColor(float2 uv) { return SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, uv, 0).rgb; }

#endif
