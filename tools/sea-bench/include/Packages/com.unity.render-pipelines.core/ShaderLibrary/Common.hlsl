// The few macros of URP's core library the sea's compute shaders read (SeaFoam.compute), the sea bench's Core.hlsl without its own linear sampler, which the compute names itself.
#ifndef SEA_BENCH_COMMON
#define SEA_BENCH_COMMON

#define TEXTURE2D(name) [[vk::binding(__COUNTER__ + 100)]] Texture2D name
#define SAMPLE_TEXTURE2D_ARRAY_GRAD(name, smp, uv, slice, across, down) name.SampleGrad(smp, float3(uv, slice), across, down)
#define TEXTURE2D_ARRAY(name) Texture2DArray name
#define SAMPLER(name) [[vk::binding(__COUNTER__ + 100)]] SamplerState name
#define SAMPLE_TEXTURE2D_LOD(tex, smp, uv, lod) tex.SampleLevel(smp, uv, lod)

#endif
