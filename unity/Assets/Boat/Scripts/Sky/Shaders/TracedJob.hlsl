// The clouds' trace 32 dots at a time: the body of its compute jobs (Resources/Sky, CloudsComputed.cs, #1647). The dots are TracedClouds.hlsl's, as CloudPass.shader draws them.
#ifndef BOAT_TRACED_JOB
#define BOAT_TRACED_JOB

#define CLOUDS_COMPUTED
#include "SkyCommon.hlsl"
#include "CloudTraced.hlsl"
#include "TracedClouds.hlsl"

Texture2D<float> _RaysMarched;
float _RaysAsked;
RWTexture2D<float4> _CloudsComputed;
RWTexture2D<float2> _RaysComputed;

[numthreads(8, 4, 1)]
void Trace(uint3 id : SV_DispatchThreadID)
{
    if (any((float2)id.xy >= TracedSize())) return;
    Traced o = TracedOf(id.xy);
    _CloudsComputed[id.xy] = o.clouds;
    _RaysComputed[id.xy] = float2(_RaysAsked > 0.5 ? _RaysMarched[id.xy] : 1.0, o.rays.y);
}

#endif
