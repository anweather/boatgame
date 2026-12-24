// URP's one word for the main light's shadow, as LeafShadow.hlsl keeps it, answered by the bench's own shadow map (Shaders/LitInput.hlsl).
#ifndef KIT_BENCH_SHADOWS
#define KIT_BENCH_SHADOWS

half MainLightRealtimeShadow(float3 positionWS);

half MainLightShadow(float4 shadowCoord, float3 positionWS, half4 shadowMask, half4 occlusionProbeChannels)
{
    return MainLightRealtimeShadow(positionWS);
}

#endif
