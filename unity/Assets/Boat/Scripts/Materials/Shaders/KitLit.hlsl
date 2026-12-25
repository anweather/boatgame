// The kit's surface lit as URP lights it (UniversalFragmentPBR, term by term, by its own functions), but no light's shadow is read nor its share
// worked out where it gives none (#1647): a lamp a wall is turned from or that does not reach it, a sun that is black in a night with no moon.
// A light's share is its colour by its reach and its facing, so what is stepped over is nought and the picture is the same. Where URP's lights
// are not in clusters, or it draws its debug pictures, it is URP's own call. A lamp's or a fire's light close by is held (LampHeld.hlsl), so nothing
// beside one is burnt to white. The people, the palms and the city's ground are lit by it too.
#ifndef BOAT_KIT_LIT_INCLUDED
#define BOAT_KIT_LIT_INCLUDED

#include "../../World/Shaders/LampHeld.hlsl"

#if USE_CLUSTER_LIGHT_LOOP && defined(_ADDITIONAL_LIGHTS) && !defined(DEBUG_DISPLAY)
half4 KitLit(InputData inputData, SurfaceData surfaceData, bool leaf)
{
#if defined(_SPECULARHIGHLIGHTS_OFF)
    bool specularOff = true;
#else
    bool specularOff = false;
#endif
    BRDFData brdfData;
    InitializeBRDFData(surfaceData, brdfData);
    BRDFData coat = CreateClearCoatBRDFData(surfaceData, brdfData);
    half4 shadowMask = CalculateShadowMask(inputData);
    AmbientOcclusionFactor aoFactor = CreateAmbientOcclusionFactor(inputData, surfaceData);
    uint layers = GetMeshRenderingLayer();
    LightingData lit = CreateLightingData(inputData, surfaceData);
    Light sun = GetMainLight();
    bool sunned = any(sun.color > 0.0) && (leaf || dot(inputData.normalWS, sun.direction) > 0.0);
#if defined(LIGHTMAP_ON)
    sunned = true;
#endif
    [branch] if (sunned) sun = GetMainLight(inputData, shadowMask, aoFactor);
    MixRealtimeAndBakedGI(sun, inputData.normalWS, inputData.bakedGI);
    lit.giColor = GlobalIllumination(brdfData, coat, surfaceData.clearCoatMask, inputData.bakedGI, aoFactor.indirectAmbientOcclusion,
        inputData.positionWS, inputData.normalWS, inputData.viewDirectionWS, inputData.normalizedScreenSpaceUV);
#ifdef _LIGHT_LAYERS
    sunned = sunned && IsMatchingLightLayer(sun.layerMask, layers);
#endif
    [branch] if (sunned) lit.mainLightColor = LightingPhysicallyBased(brdfData, coat, sun, inputData.normalWS, inputData.viewDirectionWS, surfaceData.clearCoatMask, specularOff);
    [loop] for (uint first = 0; first < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); first++)
    {
        uint lightIndex = first;
        CLUSTER_LIGHT_LOOP_SUBTRACTIVE_LIGHT_CHECK
        Light light = GetAdditionalLight(first, inputData, shadowMask, aoFactor);
#ifdef _LIGHT_LAYERS
        if (IsMatchingLightLayer(light.layerMask, layers))
#endif
            lit.additionalLightsColor += LightingPhysicallyBased(brdfData, coat, light, inputData.normalWS, inputData.viewDirectionWS, surfaceData.clearCoatMask, specularOff);
    }
    uint pixelLightCount = GetAdditionalLightsCount();
    LIGHT_LOOP_BEGIN(pixelLightCount)
        Light light = GetAdditionalPerObjectLight(lightIndex, inputData.positionWS);
        bool reaches = light.distanceAttenuation > 0.0 && dot(inputData.normalWS, light.direction) > 0.0;
#ifdef _LIGHT_LAYERS
        reaches = reaches && IsMatchingLightLayer(light.layerMask, layers);
#endif
        [branch] if (reaches)
        {
            light = GetAdditionalLight(lightIndex, inputData, shadowMask, aoFactor);
            light.distanceAttenuation *= LampHeldShare(light.color * light.distanceAttenuation);
            lit.additionalLightsColor += LightingPhysicallyBased(brdfData, coat, light, inputData.normalWS, inputData.viewDirectionWS, surfaceData.clearCoatMask, specularOff);
        }
    LIGHT_LOOP_END
#if REAL_IS_HALF
    return min(CalculateFinalColor(lit, surfaceData.alpha), HALF_MAX);
#else
    return CalculateFinalColor(lit, surfaceData.alpha);
#endif
}
#else
half4 KitLit(InputData inputData, SurfaceData surfaceData, bool leaf)
{
    return UniversalFragmentPBR(inputData, surfaceData);
}
#endif

#endif
