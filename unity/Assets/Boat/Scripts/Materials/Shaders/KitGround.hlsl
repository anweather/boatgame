// The ground's stain on built things (C145, the villages' grounding): where a test ground has handed the kit its heights (_KitGroundOn, _KitGroundHeight over _KitGroundRect), a surface low over the ground is dirtied toward damp earth and moss, not as an even band but broken: splashed dirt in fine flecks thickest at the foot, moss in blots within the first half metre or so, a ragged wash of damp between them fading upward, less on faces that look up; a limewashed or cob wall (KitWashed, its renderer's rendering layer) weathered: grey-brown and green streaks running down from under the eaves for a varying length, flakes where the wash is gone to the stone under it, and a mottled grime over all; a hollow cottage's inner lining (KitSheltered) kept clean of both; elsewhere the surface is as it was.
#ifndef BOAT_KIT_GROUND_INCLUDED
#define BOAT_KIT_GROUND_INCLUDED

TEXTURE2D(_KitGroundHeight);
float4 _KitGroundRect;
float _KitGroundOn;

static const half3 KitGroundEarth = half3(0.36, 0.31, 0.23), KitGroundMoss = half3(0.4, 0.5, 0.22), KitGroundSplash = half3(0.32, 0.27, 0.2);
static const float KitGroundLow = 0.3, KitGroundRagged = 0.55, KitGroundMost = 0.62, KitGroundFleck = 0.38, KitGroundMossHigh = 0.6;
static const uint KitWashed = 1u << 11;
static const uint KitSheltered = 1u << 12;
static const half3 KitWashGrime = half3(0.56, 0.53, 0.46), KitWashGreen = half3(0.52, 0.58, 0.44), KitWashStone = half3(0.5, 0.48, 0.44);
static const float KitWashEaves = 2.5, KitWashStreakMost = 0.75, KitWashFlake = 0.8;

float KitGroundHash(float2 p)
{
    float3 q = frac(float3(p.xyx) * 0.1031);
    q += dot(q, q.yzx + 33.33);
    return frac((q.x + q.y) * q.z);
}

float KitGroundValue(float2 p)
{
    float2 i = floor(p);
    float2 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = KitGroundHash(i), b = KitGroundHash(i + float2(1.0, 0.0));
    float c = KitGroundHash(i + float2(0.0, 1.0)), d = KitGroundHash(i + float2(1.0, 1.0));
    return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
}

float KitGroundAlong(float3 positionWS, float3 normalWS)
{
    float2 flat = normalize(normalWS.xz + float2(1e-4, 0.0));
    return lerp(dot(positionWS.xz, float2(-flat.y, flat.x)), positionWS.x + positionWS.z * 0.7, saturate(abs(normalWS.y) * 1.5));
}

float KitGroundAbove(float3 positionWS, out bool known)
{
    known = false;
    if (_KitGroundOn < 0.5) return 0.0;
    float2 uv = (positionWS.xz - _KitGroundRect.xy) * _KitGroundRect.zw;
    if (any(uv < 0.0) || any(uv > 1.0)) return 0.0;
    known = true;
    return positionWS.y - SAMPLE_TEXTURE2D_LOD(_KitGroundHeight, sampler_linear_clamp, uv, 0).r;
}

void ApplyKitWash(float3 positionWS, float3 normalWS, float along, float above, bool known, inout SurfaceData surface)
{
    if ((GetMeshRenderingLayer() & KitWashed) == 0u) return;
    float upright = 1.0 - saturate(abs(normalWS.y) * 2.0);
    float y = positionWS.y;
    float mottle = KitGroundValue(float2(along * 3.1, y * 2.7)) * 0.6 + KitGroundValue(float2(along * 9.0, y * 8.0)) * 0.4;
    surface.albedo *= 0.86 + 0.16 * mottle;
    float fromEaves = known ? KitWashEaves - above : 1.2;
    float reach = 0.4 + 1.9 * KitGroundValue(float2(along * 2.3, 7.1));
    float runs = KitGroundValue(float2(along * 11.0, y * 0.22)) * 0.6 + KitGroundValue(float2(along * 31.0, y * 0.5)) * 0.4;
    float streak = smoothstep(0.55, 0.72, runs) * (1.0 - smoothstep(reach - 0.35, reach + 0.15, fromEaves)) * upright;
    half3 tint = lerp(KitWashGrime, KitWashGreen, KitGroundValue(float2(along * 0.8, 2.0)));
    surface.albedo = lerp(surface.albedo, surface.albedo * tint, streak * KitWashStreakMost);
    float flake = KitGroundValue(float2(along * 1.4, y * 1.6)) * 0.7 + KitGroundValue(float2(along * 6.0, y * 6.0)) * 0.3;
    float low = known ? 1.0 - smoothstep(0.2, 1.4, above) : 0.3;
    float gone = smoothstep(KitWashFlake - 0.15 * low, KitWashFlake - 0.15 * low + 0.03, flake) * upright;
    surface.albedo = lerp(surface.albedo, surface.albedo * KitWashStone * (0.8 + 0.4 * mottle), gone);
}

void ApplyKitGround(float3 positionWS, float3 normalWS, float ragged, float patchy, inout SurfaceData surface)
{
    if ((GetMeshRenderingLayer() & KitSheltered) != 0u) return;
    bool known;
    float above = KitGroundAbove(positionWS, known);
    float along = KitGroundAlong(positionWS, normalWS);
    ApplyKitWash(positionWS, normalWS, along, above, known, surface);
    if (!known) return;
    float facing = 1.0 - 0.7 * saturate(normalWS.y);
    float wash = KitGroundValue(float2(along * 2.2, positionWS.y * 1.3)) * 0.6 + KitGroundValue(float2(along * 7.0, positionWS.y * 5.0)) * 0.4;
    float reach = KitGroundLow + KitGroundRagged * (0.5 * ragged + 0.5 * wash);
    float stain = saturate(1.0 - above / reach);
    stain = stain * stain * (3.0 - 2.0 * stain) * (0.45 + 0.55 * wash);
    float fleck = KitGroundValue(float2(along * 38.0, positionWS.y * 30.0));
    float near = saturate(1.0 - above / KitGroundFleck) * 0.75;
    float fine = saturate(1.5 - max(fwidth(along * 38.0), fwidth(positionWS.y * 30.0)));
    float splashed = lerp(near * 0.6, step(1.0 - near, fleck), fine) * 0.85;
    float blot = smoothstep(0.55, 0.72, KitGroundValue(float2(along * 1.7, positionWS.y * 2.4)) * 0.7 + patchy * 0.3);
    float moss = blot * saturate(1.0 - above / KitGroundMossHigh);
    surface.albedo = lerp(surface.albedo, surface.albedo * KitGroundEarth, stain * KitGroundMost * facing);
    surface.albedo = lerp(surface.albedo, surface.albedo * KitGroundSplash * (0.8 + 0.4 * wash), splashed * facing);
    surface.albedo = lerp(surface.albedo, surface.albedo * KitGroundMoss * (0.75 + 0.5 * fleck), moss * 0.85 * facing);
}

#endif
