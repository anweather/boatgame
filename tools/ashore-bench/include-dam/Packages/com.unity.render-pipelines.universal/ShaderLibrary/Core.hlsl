// The ashore bench's Core.hlsl for the dam's own passes (702, ../../../../dam.mjs): a sheet of water raised to where it stands as the game raises its object, and how far a depth of the picture is.
#ifndef DAM_BENCH_CORE
#define DAM_BENCH_CORE

#define TransformObjectToWorld BenchObjectToWorld
#include "../../../../include/Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#undef TransformObjectToWorld

float4 _BenchRaised, _ZBufferParams;

float3 TransformObjectToWorld(float3 p) { return BenchObjectToWorld(p) + _BenchRaised.xyz; }
float LinearEyeDepth(float depth, float4 of) { return 1.0 / max(of.z * depth + of.w, 1e-6); }

#endif
