// The sums of the sun's beam in the dust (DarkBeam.shader): its cylinder's corners, how far a line of sight runs through it (as SunBeam.Through), and
// the light the dust throws to the eye. _BeamDust: how thick the dust is, how long the beam, the drift's clock, how much the drifts show.
#ifndef BOAT_DARK_BEAM
#define BOAT_DARK_BEAM

float4 _DarkMouth;
float4 _DarkToSun;
float4 _BeamDust;

float3 BeamCorner(float3 at)
{
    float3 mouth = _DarkMouth.xyz, down = -_DarkToSun.xyz * (_BeamDust.y / max(_DarkToSun.y, 0.05));
    return mouth + float3(at.x, 0.0, at.z) * (_DarkMouth.w * 1.12) + down * at.y;
}

float2 BeamThrough(float3 eye, float3 look, float till)
{
    float up = max(_DarkToSun.y, 0.05), c0 = (_DarkMouth.y - eye.y) / up;
    float2 p = eye.xz + _DarkToSun.xz * c0 - _DarkMouth.xz, d = look.xz - _DarkToSun.xz * (look.y / up);
    float a = max(dot(d, d), 1e-7), b = dot(p, d), c = dot(p, p) - _DarkMouth.w * _DarkMouth.w, whole = b * b - a * c;
    if (whole <= 0.0) return float2(0.0, 0.0);
    float root = sqrt(whole), from = max((-b - root) / a, 0.0), to = min((-b + root) / a, till);
    if (look.y > 1e-4) to = min(to, (_DarkMouth.y - eye.y) / look.y);
    return float2(from, max(to, from));
}

float BeamHash(float3 p)
{
    p = frac(p * float3(0.1031, 0.11369, 0.13787));
    p += dot(p, p.yzx + 19.19);
    return frac((p.x + p.y) * p.z);
}

float BeamDrift(float3 p)
{
    float3 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float4 low = float4(BeamHash(i), BeamHash(i + float3(1, 0, 0)), BeamHash(i + float3(0, 1, 0)), BeamHash(i + float3(1, 1, 0)));
    float4 high = float4(BeamHash(i + float3(0, 0, 1)), BeamHash(i + float3(1, 0, 1)), BeamHash(i + float3(0, 1, 1)), BeamHash(i + float3(1, 1, 1)));
    float4 z = lerp(low, high, f.z);
    return lerp(lerp(z.x, z.y, f.x), lerp(z.z, z.w, f.x), f.y);
}

half3 BeamSeen(float3 eye, float3 look, float till, half3 sun)
{
    float2 along = BeamThrough(eye, look, till);
    float through = along.y - along.x;
    if (through <= 0.0) return half3(0.0, 0.0, 0.0);
    float3 middle = eye + look * (along.x + 0.5 * through), drift = float3(0.0, _BeamDust.z, 0.3 * _BeamDust.z);
    float hangs = 0.65 * BeamDrift(middle / 2.6 + drift) + 0.35 * BeamDrift(middle / 0.8 + drift * 2.0);
    float toward = dot(look, _DarkToSun.xyz), phase = 0.55 + 0.45 * toward * toward + 1.4 * pow(saturate(toward), 8.0);
    return sun * ((1.0 - exp(-_BeamDust.x * through)) * phase * (1.0 + _BeamDust.w * (hangs - 0.5)) * _DarkToSun.w);
}

#endif
