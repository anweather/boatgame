// The sun's shadow as URP's own lighting works it out, kept for the light through a leaf (#1122, LeafLight.hlsl), so that no pixel looks in the shadow
// map twice. Included before URP's lighting, by the shaders of a leaf that URP lights (Palm, PalmStand, Kit) and the painted sail, which shares the
// kit's patches.
#ifndef BOAT_LEAF_SHADOW_INCLUDED
#define BOAT_LEAF_SHADOW_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

static half leafShadowKept = 1.0;

half LeafShadowKept(float4 shadowCoord, float3 positionWS, half4 shadowMask, half4 occlusionProbeChannels)
{
    leafShadowKept = MainLightShadow(shadowCoord, positionWS, shadowMask, occlusionProbeChannels);
    return leafShadowKept;
}

#define MainLightShadow LeafShadowKept

#endif
