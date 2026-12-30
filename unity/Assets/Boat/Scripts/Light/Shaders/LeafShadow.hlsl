// The sun's shadow as URP's own lighting works it out, kept for the light through a leaf (#1122, LeafLight.hlsl), so that no pixel looks in the shadow
// map twice. Included before URP's lighting, by the shaders of a leaf that URP lights (Palm, PalmStand, Kit) and the painted sail, which shares the
// kit's patches. A shader that has worked out the sun's shadow by itself before the lighting (the kit, KitSunShadow.hlsl) hands it in (OwnSunShadow) and
// URP's sixteen looks are not taken at all. In a dark place (DARK_PLACES) the sun reaches only what sees the sky or stands in its beam, by the share the shader hands (darkSunKept).
#ifndef BOAT_LEAF_SHADOW_INCLUDED
#define BOAT_LEAF_SHADOW_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

static half leafShadowKept = 1.0;
static bool sunShadowOwned = false;
static half sunShadowOwn = 1.0;

void OwnSunShadow(half shadow)
{
    sunShadowOwned = true;
    sunShadowOwn = shadow;
}

#if defined(DARK_PLACES)
static half darkSunKept = 1.0;
#endif

half LeafShadowKept(float4 shadowCoord, float3 positionWS, half4 shadowMask, half4 occlusionProbeChannels)
{
    [branch] if (sunShadowOwned) leafShadowKept = sunShadowOwn;
    else leafShadowKept = MainLightShadow(shadowCoord, positionWS, shadowMask, occlusionProbeChannels);
    #if defined(DARK_PLACES)
    leafShadowKept *= darkSunKept;
    #endif
    return leafShadowKept;
}

#define MainLightShadow LeafShadowKept

#endif
