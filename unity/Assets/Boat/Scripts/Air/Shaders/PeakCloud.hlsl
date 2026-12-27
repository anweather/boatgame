// The cloud on home's peak as it lies before a thing that stands in it: land, trees and falling water put it on themselves,
// out of the cloud's own shape in the world and never the screen's depth (D20); the cloud (Sky/Shaders/PeakCap.shader) is
// drawn only over what is beyond it. Its light is the cloud's own, looked up by
// direction (_PeakLights), so what is lost in the thick of it cannot be told from it; both come from World/PeakCloudShown.cs. Asked for by PEAK_CLOUD before Air.hlsl.
#ifndef BOAT_PEAK_CLOUD
#define BOAT_PEAK_CLOUD

#include "PeakWay.hlsl"

#ifndef PEAK_STUFF
TEXTURE3D(_PeakStuff);
TEXTURE2D(_PeakLights);
float _PeakDensity;
#define PEAK_STUFF _PeakStuff
#define PEAK_SAMPLER sampler_LinearRepeat

float4 PeakLights(float3 d)
{
    const float apart = 0.75 / PeakWayTexels;
    float2 uv = PeakWayTo(d);
    return 0.25 * (SAMPLE_TEXTURE2D_LOD(_PeakLights, sampler_LinearClamp, uv + float2(-apart, -apart), 0.0)
        + SAMPLE_TEXTURE2D_LOD(_PeakLights, sampler_LinearClamp, uv + float2(apart, -apart), 0.0)
        + SAMPLE_TEXTURE2D_LOD(_PeakLights, sampler_LinearClamp, uv + float2(-apart, apart), 0.0)
        + SAMPLE_TEXTURE2D_LOD(_PeakLights, sampler_LinearClamp, uv + float2(apart, apart), 0.0));
}
#endif
#include "PeakShape.hlsl"

static const int PeakSteps = 12;
static const float PeakDense = 0.95, PeakTailThin = 0.9, PeakFrom = 0.36, PeakSteep = 1.3, PeakMeets = 18.0, PeakLightWhole = 0.15;

float3 PeakClouded(float3 color, float3 trueWS)
{
    float3 toward = trueWS - _WorldSpaceCameraPos, from = _WorldSpaceCameraPos - _PeakCapAt.xyz;
    float3 along = float3(_PeakCapWay.x, 0.0, _PeakCapWay.y), aside = float3(along.z, 0.0, -along.x);
    float dist = length(toward);
    float3 d = toward / max(dist, 1e-3), o = float3(dot(from, aside), from.y, dot(from, along)), l = float3(dot(d, aside), d.y, dot(d, along));
    float3 inverse = 1.0 / (abs(l) < 1e-5 ? 1e-5 : l);
    float3 a = (-_PeakCapReach.xyz - o) * inverse, b = (float3(_PeakCapReach.x, _PeakCapReach.w, _PeakCapAt.w) - o) * inverse;
    float3 near = min(a, b), far = max(a, b);
    float start = max(max(near.x, max(near.y, near.z)), 0.0), end = min(min(far.x, min(far.y, far.z)), dist);
    [branch] if (_PeakCap.x > 0.01 && end > start)
    {
        float stride = (end - start) / PeakSteps, depth = 0.0;
        [loop] for (int k = 0; k < PeakSteps; k++)
        {
            float local, t = start + stride * (k + 0.5);
            float3 q = o + l * t;
            float v = saturate((CapEnvelope(q, local) - PeakFrom) * PeakSteep);
            depth += v * v * (1.0 - PeakTailThin * saturate(q.z / _PeakCapAt.w)) * saturate((dist - t) / PeakMeets);
        }
        float4 cloud = PeakLights(d);
        float shown = _PeakCap.z > 0.0 ? smoothstep(_PeakCap.z * 0.5, _PeakCap.z * 2.0, distance(_PeakCapAt.xyz, _WorldSpaceCameraPos)) : 1.0;
        float covers = (1.0 - exp(-depth * 2.0 * PeakDense * _PeakDensity * stride)) * shown * smoothstep(0.0, PeakLightWhole, cloud.a);
        color = lerp(color, cloud.rgb / max(cloud.a, 1e-3), covers);
    }
    return color;
}

#endif
