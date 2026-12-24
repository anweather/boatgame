// The ground's stain on built things (C145, the villages' grounding): where a test ground has handed the kit its heights (_KitGroundOn, _KitGroundHeight over _KitGroundRect), a surface low over the ground is dirtied toward damp earth and moss, not as an even band but broken: splashed dirt in fine soft-edged flecks thickest at the foot, moss in blots within the first half metre or so, a ragged wash of damp between them fading upward, less on faces that look up; a limewashed or cob wall (KitWashed, its renderer's rendering layer) weathered finely, nothing blotchy at 5 to 20 m: thin grey-brown and green streaks running down from under the eaves for a varying length (a faint wash of them where a pixel spans several), a few small flakes where the wash is gone to the stone under it (more near the foot), and a grime fading up from the foot; a hollow cottage's inner lining (KitSheltered) kept clean of both; elsewhere the surface is as it was, and nothing of it is worked out (#1647: how far a dot reaches is asked first, so the rest can be stepped over). On a shore (_KitGroundShore, the home village, C149) the stain is splashed sand and damp, no moss, the ground read a little out from the face along its normal so a hut's inner face reads the floor's mark (no stain) and its outer face the ground, and the heights' marks for none (over 5000 m up or down: inside a home, the sea) leave a surface clean; the heights' second channel is the top of a home's wall under its eaves (C150's baked contact shade), and an upright face within KitEavesReach under it is shaded, most at the top.
#ifndef BOAT_KIT_GROUND_INCLUDED
#define BOAT_KIT_GROUND_INCLUDED

TEXTURE2D(_KitGroundHeight);
float4 _KitGroundRect;
float _KitGroundOn, _KitGroundShore;

static const half3 KitGroundEarth = half3(0.36, 0.31, 0.23), KitGroundMoss = half3(0.4, 0.5, 0.22), KitGroundSplash = half3(0.32, 0.27, 0.2);
static const half3 KitShoreDamp = half3(0.5, 0.44, 0.36), KitShoreSand = half3(0.86, 0.76, 0.6), KitShoreSplash = half3(0.42, 0.36, 0.28);
static const float KitShoreOut = 0.3, KitGroundNone = 5000.0, KitEavesReach = 1.2, KitEavesDark = 0.5, KitShoreReach = 1.5;
static const float KitEavesMost = 1.2, KitStainMost = 0.85, KitWashFine = 61.0, KitFleckFine = 38.0, KitFleckHigh = 30.0;
static const float KitGroundLow = 0.3, KitGroundRagged = 0.55, KitGroundMost = 0.62, KitGroundFleck = 0.3, KitGroundMossHigh = 0.6;
static const uint KitWashed = 1u << 11;
static const uint KitSheltered = 1u << 12;
static const half3 KitWashGrime = half3(0.56, 0.53, 0.46), KitWashGreen = half3(0.52, 0.58, 0.44), KitWashStone = half3(0.74, 0.71, 0.65);
static const float KitWashEaves = 2.5, KitWashStreakMost = 0.42, KitWashFlake = 0.8;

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

float KitGroundAbove(float3 positionWS, float3 normalWS, out bool known)
{
    known = false;
    if (_KitGroundOn < 0.5) return 0.0;
    float2 at = positionWS.xz + normalize(normalWS.xz + float2(1e-4, 0.0)) * (KitShoreOut * _KitGroundShore * (1.0 - saturate(abs(normalWS.y) * 1.5)));
    float2 uv = (at - _KitGroundRect.xy) * _KitGroundRect.zw;
    if (any(uv < 0.0) || any(uv > 1.0)) return 0.0;
    float ground = _KitGroundShore > 0.5 ? SAMPLE_TEXTURE2D_LOD(_KitGroundHeight, sampler_point_clamp, uv, 0).r : SAMPLE_TEXTURE2D_LOD(_KitGroundHeight, sampler_linear_clamp, uv, 0).r;
    if (abs(ground) > KitGroundNone) return 0.0;
    known = true;
    return positionWS.y - ground;
}

float KitEavesTop(float3 positionWS, float3 normalWS)
{
    if (_KitGroundOn < 0.5 || _KitGroundShore < 0.5) return -2.0 * KitGroundNone;
    float2 at = positionWS.xz + normalize(normalWS.xz + float2(1e-4, 0.0)) * KitShoreOut;
    float2 uv = (at - _KitGroundRect.xy) * _KitGroundRect.zw;
    if (any(uv < 0.0) || any(uv > 1.0)) return -2.0 * KitGroundNone;
    return SAMPLE_TEXTURE2D_LOD(_KitGroundHeight, sampler_point_clamp, uv, 0).g;
}

void ApplyKitEaves(float3 positionWS, float3 normalWS, float along, inout SurfaceData surface)
{
    float upright = 1.0 - saturate(abs(normalWS.y) * 2.0);
    [branch] if (upright <= 0.0) return;
    float top = KitEavesTop(positionWS, normalWS);
    [branch] if (top < -KitGroundNone || positionWS.y <= top - KitEavesReach * KitEavesMost || positionWS.y >= top + 0.25) return;
    float reach = KitEavesReach * (0.8 + 0.4 * KitGroundValue(float2(along * 1.3, 5.0)));
    float band = smoothstep(top - reach, top - 0.05, positionWS.y) * (1.0 - smoothstep(top + 0.05, top + 0.25, positionWS.y));
    surface.albedo *= 1.0 - KitEavesDark * pow(band, 1.5) * upright;
}

void ApplyKitWash(float3 positionWS, float3 normalWS, float along, float alongStep, float above, bool known, inout SurfaceData surface)
{
    [branch] if ((GetMeshRenderingLayer() & KitWashed) == 0u) return;
    float upright = 1.0 - saturate(abs(normalWS.y) * 2.0);
    float y = positionWS.y;
    float mottle = KitGroundValue(float2(along * 4.3, y * 3.7)) * 0.55 + KitGroundValue(float2(along * 13.0, y * 11.0)) * 0.45;
    surface.albedo *= 0.95 + 0.06 * mottle;
    float fromEaves = known ? KitWashEaves - above : 1.2;
    float reach = 0.25 + 1.1 * KitGroundValue(float2(along * 3.1, 7.1));
    float runs = KitGroundValue(float2(along * 23.0, y * 0.35)) * 0.55 + KitGroundValue(float2(along * 61.0, y * 0.8)) * 0.45;
    float fine = saturate(1.5 - alongStep * KitWashFine);
    float under = 1.0 - smoothstep(reach - 0.45, reach + 0.1, fromEaves);
    float streak = lerp(0.35 * smoothstep(0.45, 0.75, runs), smoothstep(0.62, 0.74, runs), fine) * under * upright;
    half3 tint = lerp(KitWashGrime, KitWashGreen, KitGroundValue(float2(along * 0.8, 2.0)));
    surface.albedo = lerp(surface.albedo, surface.albedo * tint, streak * KitWashStreakMost);
    float low = known ? 1.0 - smoothstep(0.1, 1.3, above) : 0.2;
    float grime = low * low * (0.55 + 0.45 * KitGroundValue(float2(along * 5.0, y * 2.0)));
    surface.albedo = lerp(surface.albedo, surface.albedo * KitWashGrime, grime * 0.55 * upright);
    float flake = KitGroundValue(float2(along * 6.5, y * 7.5)) * 0.6 + KitGroundValue(float2(along * 19.0, y * 21.0)) * 0.4;
    float few = KitGroundValue(float2(along * 0.9, y * 0.9 + 3.3));
    float edge = KitWashFlake + 0.14 - 0.1 * low - 0.14 * few * few;
    float gone = smoothstep(edge, edge + 0.035, flake) * upright;
    surface.albedo = lerp(surface.albedo, surface.albedo * KitWashStone * (0.85 + 0.3 * mottle), gone * 0.85);
}

void ApplyKitGround(float3 positionWS, float3 normalWS, inout SurfaceData surface)
{
    float along = KitGroundAlong(positionWS, normalWS);
    float alongStep = fwidth(along), highStep = fwidth(positionWS.y);
    [branch] if ((GetMeshRenderingLayer() & KitSheltered) != 0u) return;
    bool known;
    float above = KitGroundAbove(positionWS, normalWS, known);
    ApplyKitWash(positionWS, normalWS, along, alongStep, above, known, surface);
    ApplyKitEaves(positionWS, normalWS, along, surface);
    [branch] if (!known || above >= KitStainMost * lerp(1.0, KitShoreReach, _KitGroundShore)) return;
    float ragged = KitNoise(positionWS * float3(2.3, 0.9, 2.3));
    float patchy = KitNoise(positionWS * 0.7 + 3.1);
    float facing = 1.0 - 0.7 * saturate(normalWS.y);
    float wash = KitGroundValue(float2(along * 2.2, positionWS.y * 1.3)) * 0.6 + KitGroundValue(float2(along * 7.0, positionWS.y * 5.0)) * 0.4;
    float reach = (KitGroundLow + KitGroundRagged * (0.5 * ragged + 0.5 * wash)) * lerp(1.0, KitShoreReach, _KitGroundShore);
    float stain = saturate(1.0 - above / reach);
    stain = stain * stain * (3.0 - 2.0 * stain) * (0.45 + 0.55 * wash);
    float fleck = KitGroundValue(float2(along * 38.0, positionWS.y * 30.0));
    float near = saturate(1.0 - above / KitGroundFleck) * 0.75;
    float fine = saturate(1.5 - max(alongStep * KitFleckFine, highStep * KitFleckHigh));
    float splashed = lerp(near * 0.45, smoothstep(1.0 - near, 1.15 - near, fleck) * (0.5 + 0.5 * near), fine) * 0.6;
    float blot = smoothstep(0.55, 0.72, KitGroundValue(float2(along * 1.7, positionWS.y * 2.4)) * 0.7 + patchy * 0.3);
    float moss = blot * saturate(1.0 - above / KitGroundMossHigh);
    if (_KitGroundShore > 0.5)
    {
        surface.albedo = lerp(surface.albedo, surface.albedo * KitShoreDamp, stain * KitGroundMost * facing);
        surface.albedo = lerp(surface.albedo, surface.albedo * lerp(KitShoreSplash, KitShoreSand, 0.4 + 0.3 * fleck) * (0.85 + 0.3 * wash), splashed * facing * 0.8);
        return;
    }
    surface.albedo = lerp(surface.albedo, surface.albedo * KitGroundEarth, stain * KitGroundMost * facing);
    surface.albedo = lerp(surface.albedo, surface.albedo * KitGroundSplash * (0.8 + 0.4 * wash), splashed * facing);
    surface.albedo = lerp(surface.albedo, surface.albedo * KitGroundMoss * (0.75 + 0.5 * fleck), moss * 0.85 * facing);
}

#endif
