// The ground's stain on built things (C145, the villages' grounding): where a test ground has handed the kit its heights (_KitGroundOn, _KitGroundHeight over _KitGroundRect), a surface low over the ground is darkened toward damp earth and moss, most at the ground and fading upward to a ragged edge about half a metre to a metre up, less on faces that look up; elsewhere the surface is as it was.
#ifndef BOAT_KIT_GROUND_INCLUDED
#define BOAT_KIT_GROUND_INCLUDED

TEXTURE2D(_KitGroundHeight);
float4 _KitGroundRect;
float _KitGroundOn;

static const half3 KitGroundEarth = half3(0.36, 0.31, 0.23), KitGroundMoss = half3(0.33, 0.4, 0.2);
static const float KitGroundLow = 0.45, KitGroundRagged = 0.8, KitGroundMost = 0.85;

void ApplyKitGround(float3 positionWS, float3 normalWS, float ragged, float patchy, inout SurfaceData surface)
{
    if (_KitGroundOn < 0.5) return;
    float2 uv = (positionWS.xz - _KitGroundRect.xy) * _KitGroundRect.zw;
    if (any(uv < 0.0) || any(uv > 1.0)) return;
    float ground = SAMPLE_TEXTURE2D_LOD(_KitGroundHeight, sampler_linear_clamp, uv, 0).r;
    float above = positionWS.y - ground;
    float reach = KitGroundLow + KitGroundRagged * ragged;
    float stain = saturate(1.0 - above / reach);
    stain = stain * stain * (3.0 - 2.0 * stain);
    stain *= 1.0 - 0.7 * saturate(normalWS.y);
    half3 tint = lerp(KitGroundEarth, KitGroundMoss, saturate(patchy * 1.6 - 0.3));
    surface.albedo = lerp(surface.albedo, surface.albedo * tint, stain * KitGroundMost);
}

#endif
