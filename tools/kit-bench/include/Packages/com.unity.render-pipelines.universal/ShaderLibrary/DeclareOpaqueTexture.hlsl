// URP's reading of the picture so far, as the wet mirror asks it: the bench's lit scene.
#ifndef KIT_BENCH_OPAQUE
#define KIT_BENCH_OPAQUE

TEXTURE2D(_BenchLit);

float3 SampleSceneColor(float2 uv)
{
    return SAMPLE_TEXTURE2D_LOD(_BenchLit, sampler_PointClamp, uv, 0).rgb;
}

#endif
