// The patches on the building kit's surfaces (X15): one thing's patches as a 3D texture in its own frame, a cell each 25 cm (Boats/PatchesShown writes it: r wetness, g scorched to charred to burnt through at its top, b burning, a a patch is there), looked up where the pixel lies: whether a patch is there from its own cell, its wetness, scorching, burning and burning through blended between cells and edged by a noise, so a char line runs ragged across a cell; a broken hull patch (a = 240) is drawn, (B375, the user's pick of four looks) as a jagged hole along the planks' grain with torn plank ends, its rim of fresh splintered wood and, seen through it, the plank's torn thickness and her dark wet hold (KitHole, drawn over the lit colour), never the sea; a hole burnt through is cut away where its cell says something drawn lies past it (a = 160: a deck over a deck or room, a sail) and is otherwise a dark charred void (her lower deck over the hold, her hull, which are not drawn from inside, so never the sea or its bed); outside the box, or in a cell with no patch, the surface is as Lit made it. KitPassFragment is LitForwardPass.hlsl's LitPassFragment with ApplyKitPatches before the lighting, the rain on what lies open to it (KitWet.hlsl, #1110, off unless a town's rain is handed in), and a face drawn indoors lit as its room is (KitIndoors.hlsl, C66), a coal of any fire giving its own light by its colour's alpha (KitEmberGlow, KitEmbers), and the sun's shadow drawn crisp at its caster and softer away (KitSunShadow.hlsl).
#ifndef BOAT_KIT_PATCHES_INCLUDED
#define BOAT_KIT_PATCHES_INCLUDED

#include "../../Light/Shaders/KitIndoors.hlsl"
#include "../../Light/Shaders/CanopyLight.hlsl"
#include "../../World/Shaders/EffectClock.hlsl"
#include "KitSunShadow.hlsl"
#include "KitLit.hlsl"
#include "../../Air/Shaders/AiredLit.hlsl"
#include "../../Light/Shaders/LeafLight.hlsl"
#include "../../Dark/Shaders/DarkPlaces.hlsl"

#if defined(DARK_PLACES) && defined(KIT_DARK_CORNERS)
struct KitDarkVaryings
{
    Varyings lit;
    half4 darkLight : TEXCOORD14;
    half4 darkFrom : TEXCOORD15;
};
#endif

#define KitLeafLets (_DetailNormalMapScale - 1.0)

static const half KitFlameReflects = 0.06;
static const float KitLeafFarShade = 0.45, KitLeafOwnShade = 0.35;

TEXTURE3D(_PatchTex);
SAMPLER(sampler_point_clamp);
SAMPLER(sampler_linear_clamp);
float4x4 _PatchWorldToBox;
float _PatchOn;
float _PatchFlicker;
float4 _PatchCells;
float4 _KitGlow;


static const half3 KitScorched = half3(0.22, 0.13, 0.07);
static const half3 KitCharred = half3(0.035, 0.03, 0.025);
static const half3 KitFlame = half3(1.0, 0.36, 0.08);
static const half3 KitTornWood = half3(0.62, 0.47, 0.3);
static const half3 KitHoldWood = half3(0.16, 0.11, 0.07);

struct KitHole
{
    half inside;
    half3 color;
};

static const float KitHoleStagger = 0.8, KitHoleTeeth = 0.25, KitHoleRagged = 0.1, KitHoleToSeams = 0.6, KitHoleRim = 0.3, KitHoleWet = 0.6;
static const float KitPlankCourse = 1.2, KitFrameEvery = 3.4;

float KitNoise(float3 p)
{
    return 0.5 + 0.25 * sin(dot(p, float3(5.1, 3.7, 4.3)) + 1.7 * sin(dot(p, float3(2.3, -4.1, 3.3))))
        + 0.25 * sin(dot(p, float3(-7.9, 6.1, 8.3)) + 2.0 * sin(dot(p, float3(3.1, 1.3, -2.9))));
}

#include "KitGround.hlsl"
#include "KitWet.hlsl"

float KitHash(float n)
{
    return frac(sin(n * 12.9898 + 4.1414) * 43758.5453);
}

float3 KitCellAt(float3 positionWS)
{
    return mul(_PatchWorldToBox, float4(positionWS, 1.0)).xyz * _PatchCells.xyz;
}

float KitBrokenAt(float3 cell)
{
    return SAMPLE_TEXTURE3D_LOD(_PatchTex, sampler_linear_clamp, cell / _PatchCells.xyz, 0).g;
}

float KitHoleIn(float3 cell)
{
    float course = KitPlankCourse;
    float row = floor(cell.y / course);
    float fibre = floor(cell.y / course * 5.0);
    float fore = KitHash(row * 1.37) * KitHoleStagger + KitHash(fibre * 3.11 + 0.7) * KitHoleTeeth;
    float aft = KitHash(row * 2.71 + 0.3) * KitHoleStagger + KitHash(fibre * 1.93 + 0.2) * KitHoleTeeth;
    float y = lerp(cell.y, (row + 0.5) * course, KitHoleToSeams);
    float3 at = float3(cell.x, y, cell.z);
    float broken = KitBrokenAt(at);
    [unroll] for (int s = 1; s <= 3; s++)
    {
        broken = max(broken, KitBrokenAt(at + float3(0, 0, min((float)s, fore))));
        broken = max(broken, KitBrokenAt(at - float3(0, 0, min((float)s, aft))));
    }
    return broken - 0.5 - (KitNoise(cell * 1.7) - 0.5) * KitHoleRagged;
}

bool KitTornNear(float3 cell)
{
    half a = SAMPLE_TEXTURE3D_LOD(_PatchTex, sampler_point_clamp, cell / _PatchCells.xyz, 0).a * 255.0;
    return a > 236.0 && a < 252.0;
}

void KitTornHole(float3 positionWS, float3 normalWS, float3 cell, inout SurfaceData surface, inout KitHole hole)
{
    float m = KitHoleIn(cell);
    float soft = 0.05;
    float reach = min(KitHoleRim * (0.25 + 1.1 * KitNoise(cell * float3(0.9, 1.7, 0.45))), 0.4);
    float rim = smoothstep(-reach, -reach * 0.5, m) * (1.0 - smoothstep(-soft, soft, m));
    float fibres = 0.5 + 0.5 * sin(cell.y * 31.0 + 7.0 * KitNoise(cell * float3(1.0, 2.3, 0.6)));
    float splinters = smoothstep(0.3, 0.8, fibres);
    surface.albedo = lerp(surface.albedo, KitTornWood * (0.7 + 0.4 * fibres), rim * (0.05 + 0.8 * splinters));
    surface.smoothness *= 1.0 - rim;
    float open = smoothstep(-soft, soft, m - (splinters - 0.5) * 0.12 * KitHoleTeeth);
    if (open <= 0.0) return;
    float3 toEye = normalize(positionWS - _WorldSpaceCameraPos);
    float facing = max(dot(toEye, -normalWS), 0.2);
    float wall = 1.0 - smoothstep(0.0, 0.12, m);
    float3 deepCell = KitCellAt(positionWS + toEye * (0.32 / facing));
    float rib = step(frac(deepCell.z / KitFrameEvery), 0.3);
    float glint = pow(saturate(KitNoise(float3(cell.x, cell.y * 0.6, cell.z * 1.4) + _PatchFlicker * 0.25)), 6.0) * KitHoleWet;
    float spill = saturate(1.0 - m * 2.5);
    half3 inside = KitHoldWood * lerp(0.06, 0.3, rib) * (0.6 + spill) + glint * 0.05;
    half3 torn = KitTornWood * half3(0.42, 0.3, 0.22) * (0.6 + 0.5 * fibres);
    hole.color = lerp(inside, torn, wall);
    hole.inside = open;
}

void ApplyKitPatches(float3 positionWS, float3 normalWS, inout SurfaceData surface, inout KitHole opening)
{
    [branch] if (_PatchOn < 0.5) return;
    float3 uvw = mul(_PatchWorldToBox, float4(positionWS, 1.0)).xyz;
    if (any(uvw < 0.0) || any(uvw > 1.0)) return;
    half there = SAMPLE_TEXTURE3D_LOD(_PatchTex, sampler_point_clamp, uvw, 0).a;
    if (there < 0.5) return;
    bool opens = there < 0.85;
    half3 soft = SAMPLE_TEXTURE3D_LOD(_PatchTex, sampler_linear_clamp, uvw, 0).rgb;
    half wet = soft.r, burnt = soft.g, burning = soft.b;
    if (KitTornNear(uvw * _PatchCells.xyz))
    {
        surface.albedo *= lerp(1.0, 0.36, wet);
        surface.smoothness = lerp(surface.smoothness, 0.78, wet * 0.9);
        KitTornHole(positionWS, normalize(normalWS), uvw * _PatchCells.xyz, surface, opening);
        return;
    }
    half grainOfWood = dot(surface.albedo, half3(0.3, 0.59, 0.11));
    float edge = KitNoise(positionWS * 4.0) * 0.6 + KitNoise(positionWS * 11.0) * 0.4;
    float hole = smoothstep(0.02, 0.0, 0.96 - burnt + (edge - 0.5) * 0.12);
    float charLine = smoothstep(0.0, 0.08, 0.99 - burnt + (edge - 0.5) * 0.2);
    surface.albedo *= lerp(1.0, 0.36, wet);
    surface.smoothness = lerp(surface.smoothness, 0.78, wet * 0.9);
    float scorch = saturate(burnt * 2.0 + (edge - 0.5) * 0.3);
    surface.albedo = lerp(surface.albedo, KitScorched, scorch);
    surface.albedo = lerp(surface.albedo, KitCharred, saturate(burnt * 2.0 - 1.0 + (edge - 0.5) * 0.3));
    surface.smoothness *= 1.0 - scorch * (1.0 - wet);
    float slow = 0.5 + 0.5 * sin(dot(positionWS, float3(1.3, 0.9, 1.1)) + 0.7 * sin(dot(positionWS, float3(-0.7, 1.9, 0.6)) + _PatchFlicker * 0.9));
    float flicker = 0.75 + 0.25 * sin(_PatchFlicker * 8.0 + slow * 9.0);
    half embers = burning * burning;
    surface.albedo = lerp(surface.albedo, KitCharred, embers * 0.85);
    float crackLine = 1.0 - smoothstep(0.0, 0.04, abs(KitNoise(positionWS * float3(0.8, 5.5, 0.8)) - 0.5));
    float crackMask = smoothstep(0.35, 0.65, KitNoise(positionWS * 0.9 + 5.0));
    float glowPatch = smoothstep(0.6, 0.95, KitNoise(positionWS * 0.6 - 2.0)) * 0.05;
    float hot = smoothstep(0.64, 0.86, KitNoise(positionWS * 0.22 + float3(0.0, -_PatchFlicker * 0.04, 0.0)));
    half cracks = saturate(crackLine * crackMask + glowPatch) * hot;
    surface.emission += KitFlame * embers * smoothstep(0.6, 0.95, burning) * (cracks * 2.4 + 0.012) * (0.4 + 0.6 * slow) * flicker;
    surface.emission += KitFlame * (1.0 - charLine) * (1.0 - hole) * embers * 1.5;
    #ifdef KIT_CUT
    if (opens) clip(0.5 - hole);
    #endif
    surface.albedo = lerp(surface.albedo, half3(0.012, 0.01, 0.009), hole);
    surface.smoothness *= 1.0 - hole;
}

half KitEmberBreath(float3 positionWS)
{
    float t = _EffectTime;
    float at = dot(positionWS, float3(2.1, 1.3, 1.7));
    return 13.0 * (0.82 + 0.1 * sin(t * EffectRate(5.3) + at) + 0.08 * sin(t * EffectRate(11.9) + 1.7 * at));
}

#include "KitEmbers.hlsl"

void KitPassFragment(
#if defined(DARK_PLACES) && defined(KIT_DARK_CORNERS)
    KitDarkVaryings laid
#else
    Varyings input
#endif
    , out half4 outColor : SV_Target0
)
{
#if defined(DARK_PLACES) && defined(KIT_DARK_CORNERS)
    Varyings input = laid.lit;
#endif
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

#if defined(_PARALLAXMAP)
#if defined(REQUIRES_TANGENT_SPACE_VIEW_DIR_INTERPOLATOR)
    half3 viewDirTS = input.viewDirTS;
#else
    half3 viewDirWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
    half3 viewDirTS = GetViewDirectionTangentSpace(input.tangentWS, input.normalWS, viewDirWS);
#endif
    ApplyPerPixelDisplacement(viewDirTS, input.uv);
#endif

    SurfaceData surfaceData;
    InitializeStandardLitSurfaceData(input.uv, surfaceData);
#ifdef KIT_SURFACE_HOOK
    KIT_SURFACE_HOOK(input, surfaceData);
#endif
    KitHole hole = (KitHole)0;
    ApplyKitPatches(input.positionWS, input.normalWS, surfaceData, hole);
    ApplyKitGround(input.positionWS, input.normalWS, surfaceData);
    #ifdef KIT_WET
    KitWetness wetness = ApplyKitWet(input.positionWS, input.normalWS, surfaceData);
    #endif

#ifdef LOD_FADE_CROSSFADE
    LODFadeCrossFade(input.positionCS);
#endif

    InputData inputData;
    InitializeInputData(input, surfaceData.normalTS, inputData);
    SETUP_DEBUG_TEXTURE_DATA(inputData, UNDO_TRANSFORM_TEX(input.uv, _BaseMap));


    InitializeBakedGIData(input, inputData);

    half indoorSky;
    half3 indoorLit;
    bool indoors = KitIndoors(inputData.positionWS, inputData.normalWS, indoorSky, indoorLit);
    #if defined(DARK_PLACES)
    #if defined(KIT_DARK_CORNERS)
    DarkHere dark = DarkOf(laid.darkLight, laid.darkFrom, inputData.positionWS, normalize(input.normalWS), inputData.normalWS, _MainLightColor.rgb, indoors ? 1.0 : 0.0);
    #else
    DarkHere dark = DarkAt(inputData.positionWS, inputData.normalWS, _MainLightColor.rgb, indoors ? 1.0 : 0.0);
    #endif
    if (dark.here > 0.5)
    {
        indoorSky = dark.sky;
        indoorLit = dark.lamps + (indoors ? kitRoomFires : half3(0.0, 0.0, 0.0));
        darkSunKept = dark.sun;
        indoors = true;
    }
    #endif
    if (indoors) surfaceData.occlusion *= indoorSky;
    [branch] if (CanopiesHere())
    {
        if (!indoors) surfaceData.occlusion *= CanopyOpen(inputData.positionWS, inputData.normalWS);
        indoorLit += CanopyLamps(inputData.positionWS, inputData.normalWS, indoors ? CanopyRoomOf(inputData.positionWS) : 0.0);
    }
    surfaceData.emission += surfaceData.albedo * (_KitGlow.x * _CanopyBurns.x + _KitGlow.y * KitEmberBreath(inputData.positionWS) + _KitGlow.z);
    if (_KitGlow.y > 0.0)
    {
        indoorLit = 0.0;
        surfaceData.albedo *= KitFlameReflects;
    }
    ApplyKitEmbers(inputData.positionWS, surfaceData);

    bool leaf = LeafLit() && KitLeafLets > 0.0;
    KitSunShadowFirst(inputData, leaf);
    half4 color = KitLit(inputData, surfaceData, leaf);
    color.rgb += KitSunShadowMend(inputData, surfaceData);
    color.rgb += surfaceData.albedo * indoorLit;
    [branch] if (LeafLit() && KitLeafLets > 0.0 && LeafSeen(inputData.viewDirectionWS, _MainLightPosition.xyz))
    {
        float3 leafToEye = LeafToEye(inputData.normalWS, inputData.viewDirectionWS);
        half leafFar = lerp(1.0, KitLeafFarShade, GetMainLightShadowFade(inputData.positionWS));
        half3 leafSun = _MainLightColor.rgb * max(leafShadowKept, KitLeafOwnShade);
        color.rgb += LeafThrough(surfaceData.albedo, leafSun, SampleSH(-leafToEye), leafToEye, inputData.viewDirectionWS, _MainLightPosition.xyz, KitLeafLets, leafFar);
    }
    #ifdef KIT_WET
    if (wetness.wet > 0.0) color.rgb += KitWetLamps(inputData.positionWS, inputData.normalWS, inputData.viewDirectionWS, surfaceData.smoothness, wetness.film * (1.0 - wetness.pool));
    #endif
    color.rgb = lerp(color.rgb, hole.color * max(dot(SampleSH(inputData.normalWS), half3(0.3, 0.59, 0.11)), 0.02), hole.inside);
    #if defined(DARK_PLACES)
    half3 aired = AiredOrSceneFog(color.rgb, inputData.positionWS, inputData.fogCoord);
    color.rgb = AirWritten() ? DarkAired(color.rgb, aired, inputData.positionWS, dark.sky) : aired;
    #else
    color.rgb = AiredOrSceneFog(color.rgb, inputData.positionWS, inputData.fogCoord);
    #endif
    color.a = OutputAlpha(color.a, IsSurfaceTypeTransparent(_Surface));

    outColor = color;

}

#endif
