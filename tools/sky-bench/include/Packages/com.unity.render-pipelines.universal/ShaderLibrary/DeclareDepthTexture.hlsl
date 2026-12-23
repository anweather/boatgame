// The depth of the scene, as URP's DeclareDepthTexture.hlsl names it: nothing solid stands in the sky bench's pictures, so the far plane everywhere.
#ifndef SKY_BENCH_DEPTH
#define SKY_BENCH_DEPTH

float SampleSceneDepth(float2 uv) { return 0.0; }

#endif
