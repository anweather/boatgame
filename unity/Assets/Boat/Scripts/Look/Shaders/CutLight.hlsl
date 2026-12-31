// How a leaf cut from a sheet is lit (#1709), for Boat/Cut Leaf and for the picture of a whole tree that stands in for it far off (Boat/Tree Picture, #1766): the one sum both use, so a
// tree keeps its light as it changes.
#ifndef BOAT_CUT_LIGHT
#define BOAT_CUT_LIGHT

static const float CutWrap = 0.28, CutThrough = 0.3, CutToward = 0.3, CutSoft = 0.3, CutLets = 0.6,
    CutLeastSky = 0.32, CutDuskFrom = 0.3, CutLeastSun = 0.1, CutLitThrough = 0.5;

#include "StandInShade.hlsl"

float4 _FarTreeShade;
#if defined(CUT_CROWNED)
#ifndef BOAT_PLANTS_TOGETHER
float4 _LeafCrown, _LeafLets;
#endif

half CutOwnShade(float3 p, float4x4 place, float3 toSun)
{
    float far = _FarTreeShade.x * smoothstep(StandInShadeFrom * _FarTreeShade.z, StandInShadeWhole * _FarTreeShade.z, distance(p, _WorldSpaceCameraPos));
    if (far <= 0.0 || _LeafCrown.w <= 0.0) return 1.0;
    float3 size = float3(_LeafCrown.w * length(float3(place._m00, place._m10, place._m20)), _LeafLets.z * length(float3(place._m01, place._m11, place._m21)), 0.0).xyx;
    return lerp(1.0, LeafCrown((p - mul(place, float4(_LeafCrown.xyz, 1.0)).xyz) / size, toSun / size), far);
}
#endif

half3 CutLamps(float3 p, float3 n, float4 positionCS)
{
    half3 sum = half3(0.0, 0.0, 0.0);
    #if defined(_ADDITIONAL_LIGHTS)
    InputData inputData = (InputData)0;
    inputData.positionWS = p;
    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(positionCS);
    uint pixelLightCount = GetAdditionalLightsCount();
    LIGHT_LOOP_BEGIN(pixelLightCount)
        Light lamp = GetAdditionalLight(lightIndex, p);
        sum += lamp.color * (lamp.distanceAttenuation * saturate(dot(n, lamp.direction) * 0.65 + 0.35));
    LIGHT_LOOP_END
    #endif
    return sum;
}

half3 CutLitBy(float3 p, float3 n, float3 view, half3 albedo, half open, half3 sun, float3 toLight, float4 positionCS, bool fires)
{
    float toSun = dot(n, toLight), toward = saturate(-dot(view, toLight));
    half face = saturate((toSun + CutWrap) / (1.0 + CutWrap));
    half through = saturate(0.35 - 0.65 * toSun) * CutThrough;
    half3 behind = half3(0.0, 0.0, 0.0);
    float low = saturate(1.0 - toLight.y / CutDuskFrom), share = lerp(lerp(CutLeastSky, _LeafDusk.z, low), 1.0, open);
    [branch] if (LeafLit())
    {
        share = share * _LeafDusk.x + _LeafDusk.y;
        through *= CutLitThrough;
        float3 toEye = LeafToEye(n, view);
        if (LeafSeen(view, toLight)) behind = LeafThrough(albedo, sun, SampleSH(-toEye), toEye, view, toLight, CutLets, open);
    }
    else through += toward * toward * toward * CutToward;
    half most = max(max(albedo.r, albedo.g), max(albedo.b, 0.02));
    half3 glows = albedo * albedo / most;
    half3 sky = SampleSH(n) * share, burns = half3(0.0, 0.0, 0.0);
    [branch] if (fires) burns = FireLightOn(p, n, 0.5, _EffectTime);
    return albedo * (sun * (face * lerp(CutLeastSun, 1.0, open)) + sky + CutLamps(p, n, positionCS) + burns)
        + glows * sun * (through * lerp(0.35, 1.0, open)) + behind + glows * SampleSH(-n) * (_LeafDusk.w * open * low);
}

half3 CutLit(float3 p, float3 n, float3 view, half3 albedo, half open, half3 sun, float3 toLight, float4 positionCS)
{
    return CutLitBy(p, n, view, albedo, open, sun, toLight, positionCS, true);
}

#endif
