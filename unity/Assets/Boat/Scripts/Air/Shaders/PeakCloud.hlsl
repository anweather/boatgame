// The cloud on home's peak as it lies before a thing that stands in it: land, trees and falling water put it on themselves,
// out of the cloud's own shape in the world and never the screen's depth (D20); the cloud (Sky/Shaders/PeakCap.shader) is
// drawn only over what is beyond it. Its place and its light come from World/PeakCloudShown.cs. Asked for by PEAK_CLOUD before Air.hlsl.
#ifndef BOAT_PEAK_CLOUD
#define BOAT_PEAK_CLOUD

#ifndef PEAK_STUFF
TEXTURE3D(_PeakStuff);
float4 _PeakSun, _PeakToSun, _PeakOver, _PeakUnder;
#define PEAK_STUFF _PeakStuff
#define PEAK_SAMPLER sampler_LinearRepeat
#endif
#include "PeakShape.hlsl"

static const int PeakSteps = 12;
static const float PeakDense = 0.95, PeakTailThin = 0.9, PeakFrom = 0.36, PeakSteep = 1.3, PeakMeets = 18.0, PeakFootLifted = 1.2, PeakCrownLifted = 1.08;
static const float3 PeakAir = float3(0.03, 0.09, 0.21), PeakLuma = float3(0.2126, 0.7152, 0.0722);

float3 PeakLit(float local, float mu, float3 sun)
{
    float3 sunlit = _PeakSun.rgb * _PeakSun.w * exp(-PeakAir / max(sun.y + 0.03, 0.03)) * smoothstep(-0.03, 0.03, sun.y);
    float3 ambient = lerp(_PeakUnder.rgb, _PeakOver.rgb, saturate(0.3 + local)) * lerp(0.62, 1.0, saturate(local * 1.4)) * lerp(0.5, 1.0, _PeakSun.w);
    float low = 1.0 - smoothstep(0.1, 0.55, sun.y), white = 0.8 * smoothstep(0.3, 0.7, sun.y);
    sunlit = lerp(sunlit, dot(sunlit, PeakLuma), white);
    ambient = lerp(ambient, dot(ambient, PeakLuma), white);
    float3 under = dot(_PeakOver.rgb, PeakLuma) * float3(0.84, 0.98, 1.2) * lerp(0.6, 0.9, local);
    float against = lerp(1.0, lerp(0.85, 0.18, smoothstep(-0.7, 0.3, mu)), low);
    float3 lit = sunlit * (0.6 + 0.5 * mu * mu) * lerp(0.5, 0.85, local) * against + ambient * lerp(1.15, 0.5, low);
    lit *= lerp(1.0, lerp(PeakFootLifted, PeakCrownLifted, local), smoothstep(0.3, 0.7, sun.y));
    return lerp(lit, under, smoothstep(0.5, 0.15, _PeakSun.w));
}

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
        float stride = (end - start) / PeakSteps, transmit = 1.0, mu = dot(d, _PeakToSun.xyz);
        float3 light = 0.0;
        [loop] for (int k = 0; k < PeakSteps; k++)
        {
            float local, t = start + stride * (k + 0.5);
            float3 q = o + l * t;
            float v = saturate((CapEnvelope(q, local) - PeakFrom) * PeakSteep);
            float torn = 1.0 - PeakTailThin * saturate(q.z / _PeakCapAt.w), meets = saturate((dist - t) / PeakMeets);
            float kept = exp(-v * v * 2.0 * PeakDense * _PeakToSun.w * torn * meets * stride);
            light += transmit * (1.0 - kept) * PeakLit(local, mu, _PeakToSun.xyz);
            transmit *= kept;
        }
        float shown = _PeakCap.z > 0.0 ? smoothstep(_PeakCap.z * 0.5, _PeakCap.z * 2.0, distance(_PeakCapAt.xyz, _WorldSpaceCameraPos)) : 1.0;
        color = lerp(color, color * transmit + light, shown);
    }
    return color;
}

#endif
