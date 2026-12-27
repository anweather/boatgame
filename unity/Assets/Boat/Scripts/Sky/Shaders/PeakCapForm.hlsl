// The form of the cloud on an island's peak: its place, its envelope (Air/Shaders/PeakShape.hlsl), how thick it is and how it meets the ground, asked by the two shaders that must
// agree on it: PeakCap.shader, which draws it, and ToneCurve.shader, which takes land that stands behind it for the sky behind it (CapBefore), or the
// peak shows through its cloud as a pale dome at a low sun. ForestBeacon.cs hands the numbers to both, to the tone curve those of the nearest peak's
// cloud. Included after Air.hlsl and wherever _CloudShape and _CloudDensity are declared.
#ifndef BOAT_PEAK_CAP_FORM
#define BOAT_PEAK_CAP_FORM

#define PEAK_STUFF _CloudShape
#define PEAK_SAMPLER sampler_CloudShape
#include "../../Air/Shaders/PeakShape.hlsl"
float4 _PeakCapGroundAt;
TEXTURE2D(_PeakCapGround); SAMPLER(sampler_PeakCapGround);

static const float CapScale = 7.0, CapDense = 0.95, CapTailThin = 0.9, CapMeetsGround = 18.0;
static const float CapSolidFrom = 0.24, CapSolidSteep = 1.3, CapSolidToe = 3.0, CapSolidDense = 2.4;
static const int CapBeforeSteps = 20;

float CapStuff(float tail)
{
    return CapDense * _CloudDensity * (1.0 - CapTailThin * tail);
}

float CapGround(float3 q, float3 aside, float3 along)
{
    if (_PeakCapGroundAt.z <= 0.0) return 1.0;
    float2 xz = _PeakCapAt.xz + aside.xz * q.x + along.xz * q.z;
    float ground = SAMPLE_TEXTURE2D_LOD(_PeakCapGround, sampler_PeakCapGround, (xz - _PeakCapGroundAt.xy) / (2.0 * _PeakCapGroundAt.z) + 0.5, 0).r;
    return saturate((q.y + _PeakCapAt.y - ground) / CapMeetsGround);
}

void CapAlong(float3 d, out float3 along, out float3 aside, out float3 o, out float3 l, out float start, out float end)
{
    along = float3(_PeakCapWay.x, 0.0, _PeakCapWay.y);
    aside = float3(along.z, 0.0, -along.x);
    float3 from = _WorldSpaceCameraPos - _PeakCapAt.xyz;
    o = float3(dot(from, aside), from.y, dot(from, along));
    l = float3(dot(d, aside), d.y, dot(d, along));
    float3 inverse = 1.0 / (abs(l) < 1e-5 ? 1e-5 : l), a = (float3(-_PeakCapReach.x, -_PeakCapReach.y, -_PeakCapReach.z) - o) * inverse,
        b = (float3(_PeakCapReach.x, _PeakCapReach.w, _PeakCapAt.w) - o) * inverse;
    float3 near = min(a, b), far = max(a, b);
    start = max(max(near.x, max(near.y, near.z)), 0.0);
    end = min(far.x, min(far.y, far.z));
}

float CapKept(float dist)
{
    return (0.4 + 0.6 * AirSeen(dist)) * (_PeakCap.z > 0.0 ? smoothstep(_PeakCap.z * 0.5, _PeakCap.z * 2.0, distance(_PeakCapAt.xyz, _WorldSpaceCameraPos)) : 1.0);
}

float CapSolid(float envelope)
{
    return pow(saturate((envelope - CapSolidFrom) * CapSolidSteep), CapSolidToe) * CapSolidDense;
}

float CapBefore(float3 land)
{
    float away = length(land), start, end;
    float3 along, aside, o, l;
    CapAlong(land / max(away, 1e-3), along, aside, o, l, start, end);
    float kept = CapKept(end), depth = 0.0;
    end = min(end, away);
    if (end <= start) return 0.0;
    float stride = (end - start) / CapBeforeSteps;
    [loop] for (int k = 0; k < CapBeforeSteps; k++)
    {
        float local;
        float3 q = o + l * (start + stride * (k + 0.5));
        float envelope = CapEnvelope(q, local);
        [branch] if (envelope >= CapSolidFrom) depth += CapSolid(envelope) * CapStuff(saturate(q.z / _PeakCapAt.w)) * CapGround(q, aside, along);
    }
    return (1.0 - exp(-depth * stride)) * kept;
}

#endif
