// The inside of a fog (-fog-drifts, FogDrifts.cs, off by default): its grey brighter toward the sun or the moon, paler overhead, with thicker and
// thinner drifts carried past by the wind, in place of one flat colour. Only the fog's colour changes, never how far one sees. The cloud
// pass's Line pass lays it into the ring of bearings the sea and the islands fade into, and the skybox carries it up from there (Sky.shader).
#ifndef BOAT_FOG_DRIFTS
#define BOAT_FOG_DRIFTS

static const float FogNearDrift = 55.0, FogFarDrift = 150.0, FogNearSize = 300.0, FogFarSize = 1200.0, FogWindShare = 0.25;
static const float FogAway = 0.74, FogSunward = 1.24, FogLobe = 2.5, FogOverhead = 0.2, FogDriftDeep = 0.75, FogByNight = 0.4;
static const float3 FogWarm = float3(1.04, 1.0, 0.94), FogCool = float3(0.975, 1.0, 1.02);
static const float FogOneWithTheLine = 0.03, FogItsOwnFrom = 0.35;
static const float FogLowFrom = 0.35, FogLowWhole = 0.05;
static const float3 FogGold = float3(1.22, 0.97, 0.7), FogRose = float3(1.3, 0.9, 0.93), FogMauve = float3(1.02, 0.96, 1.12);

float FogThicker(float3 d)
{
    float2 at = _WorldSpaceCameraPos.xz + _CloudBy.xz + _CloudWind.xz * FogWindShare;
    float near = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(at.x + d.x * FogNearDrift, d.y * FogNearDrift * 1.6, at.y + d.z * FogNearDrift) / FogNearSize, 1.0).r;
    float far = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(at.x + d.x * FogFarDrift, d.y * FogFarDrift * 2.0 + 300.0, at.y + d.z * FogFarDrift) / FogFarSize, 1.0).r;
    return near * 0.45 + far * 0.55 - 0.3;
}

float3 FogLit(float3 d, float3 sun)
{
    float toward = pow(saturate(0.5 + 0.5 * dot(d, sun)), FogLobe), up = saturate(d.y);
    float bright = lerp(FogAway, FogSunward, toward) * (1.0 + FogOverhead * up) * (1.0 - FogDriftDeep * FogThicker(d));
    float3 lit = bright * lerp(FogCool, FogWarm, toward);
    float low = _SunDisc * smoothstep(FogLowFrom, FogLowWhole, sun.y);
    lit *= lerp(1.0, lerp(lerp(1.0, FogGold, toward), lerp(FogMauve, FogRose, toward), _Afterglow.x), low);
    return lerp(1.0, lit, _FogDrifts * _FogLook.x * lerp(FogByNight, 1.0, 1.0 - _Night.x));
}

#endif
