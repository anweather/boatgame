// The light through a palm's fronds (#1122, LeafLight.hlsl), added to what URP's Lit gave: a frond's crown is a flattened ball round the head it grows
// from (uv4), as wide as its fronds are long, so the fronds on the side toward the sun burn and those behind the head stay dark; none on the trunk.
#ifndef BOAT_PALM_LEAF_INCLUDED
#define BOAT_PALM_LEAF_INCLUDED

#include "../../World/Shaders/LeafLight.hlsl"
#include "../../Air/Shaders/Air.hlsl"

static const float PalmLets = 0.8, PalmCrownWide = 0.85, PalmCrownHigh = 0.6, PalmCrownLow = 0.25;

float2 PalmLeaf(float3 positionOS, float4 sway, float4 crown)
{
    if (!LeafLit() || crown.w < SwayWayMark * 0.5) return float2(0.0, 1.0);
    float3 over = positionOS - crown.xyz + float3(0.0, PalmCrownLow * sway.w, 0.0);
    float3 size = float3(PalmCrownWide, PalmCrownHigh, PalmCrownWide) * max(sway.w, 0.1);
    float3 toSun = TransformWorldToObjectDir(_MainLightPosition.xyz);
    return float2(PalmLets * smoothstep(0.0, 0.25, sway.y), LeafCrown(over / size, toSun / size));
}

half3 PalmLeafAdded(float3 positionWS, float3 normalWS, float2 uv, float2 leaf)
{
    float3 view = normalize(_WorldSpaceCameraPos - positionWS);
    if (!LeafLit() || leaf.x <= 0.0 || !LeafSeen(view, _MainLightPosition.xyz)) return half3(0.0, 0.0, 0.0);
    float3 toEye = LeafToEye(normalize(normalWS), view), toSun = _MainLightPosition.xyz;
    half3 frond = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv).rgb * _BaseColor.rgb;
    half3 sun = _MainLightColor.rgb * leafShadowKept;
    return LeafThrough(frond, sun, SampleSH(-toEye), toEye, view, toSun, leaf.x, leaf.y) * AirSeen(distance(positionWS, _WorldSpaceCameraPos));
}

#endif
