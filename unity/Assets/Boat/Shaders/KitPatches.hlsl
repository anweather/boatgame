// The patches on the building kit's surfaces (X15): one thing's patches as a 3D texture in its own frame, a cell each 25 cm (Patches/ThingPatches writes it: r wetness, g scorched to charred, b burning, a 1 a patch is there and 0.5 burnt through), looked up where the pixel lies: whether a patch is there (or burnt through) from its own cell, its wetness, scorching and burning blended between cells; outside the box, or in a cell with no patch, the surface is as Lit made it. KitPassFragment is LitForwardPass.hlsl's LitPassFragment with ApplyKitPatches before the lighting.
#ifndef BOAT_KIT_PATCHES_INCLUDED
#define BOAT_KIT_PATCHES_INCLUDED

TEXTURE3D(_PatchTex);
SAMPLER(sampler_point_clamp);
SAMPLER(sampler_linear_clamp);
float4x4 _PatchWorldToBox;
float _PatchOn;
float _PatchFlicker;

static const half3 KitScorched = half3(0.22, 0.13, 0.07);
static const half3 KitCharred = half3(0.035, 0.03, 0.025);
static const half3 KitFlame = half3(1.0, 0.36, 0.08);

void ApplyKitPatches(float3 positionWS, inout SurfaceData surface)
{
    if (_PatchOn < 0.5) return;
    float3 uvw = mul(_PatchWorldToBox, float4(positionWS, 1.0)).xyz;
    if (any(uvw < 0.0) || any(uvw > 1.0)) return;
    half4 p = SAMPLE_TEXTURE3D_LOD(_PatchTex, sampler_point_clamp, uvw, 0);
    if (p.a < 0.25) return;
    clip(p.a - 0.75);
    half3 soft = SAMPLE_TEXTURE3D_LOD(_PatchTex, sampler_linear_clamp, uvw, 0).rgb;
    half grainOfWood = dot(surface.albedo, half3(0.3, 0.59, 0.11));
    half wet = soft.r, burnt = soft.g, burning = soft.b;
    surface.albedo *= lerp(1.0, 0.55, wet);
    surface.smoothness = lerp(surface.smoothness, 0.7, wet * 0.85);
    surface.albedo = lerp(surface.albedo, KitScorched, saturate(burnt * 2.0));
    surface.albedo = lerp(surface.albedo, KitCharred, saturate(burnt * 2.0 - 1.0));
    surface.smoothness *= 1.0 - saturate(burnt * 2.0) * (1.0 - wet);
    float slow = 0.5 + 0.5 * sin(dot(positionWS, float3(1.3, 0.9, 1.1)) + 0.7 * sin(dot(positionWS, float3(-0.7, 1.9, 0.6)) + _PatchFlicker * 0.9));
    float flicker = 0.75 + 0.25 * sin(_PatchFlicker * 8.0 + slow * 9.0);
    half embers = burning * burning;
    surface.albedo = lerp(surface.albedo, KitCharred, embers * 0.85);
    half cracks = saturate(1.0 - grainOfWood * 2.6);
    surface.emission += KitFlame * embers * (cracks * cracks * 1.8 + 0.04) * (0.4 + 0.6 * slow) * flicker;
}

void KitPassFragment(
    Varyings input
    , out half4 outColor : SV_Target0
#ifdef _WRITE_RENDERING_LAYERS
    , out uint outRenderingLayers : SV_Target1
#endif
)
{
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
    ApplyKitPatches(input.positionWS, surfaceData);

#ifdef LOD_FADE_CROSSFADE
    LODFadeCrossFade(input.positionCS);
#endif

    InputData inputData;
    InitializeInputData(input, surfaceData.normalTS, inputData);
    SETUP_DEBUG_TEXTURE_DATA(inputData, UNDO_TRANSFORM_TEX(input.uv, _BaseMap));

#if defined(_DBUFFER)
    ApplyDecalToSurfaceData(input.positionCS, surfaceData, inputData);
#endif

    InitializeBakedGIData(input, inputData);

    half4 color = UniversalFragmentPBR(inputData, surfaceData);
    color.rgb = MixFog(color.rgb, inputData.fogCoord);
    color.a = OutputAlpha(color.a, IsSurfaceTypeTransparent(_Surface));

    outColor = color;

#ifdef _WRITE_RENDERING_LAYERS
    outRenderingLayers = EncodeMeshRenderingLayer();
#endif
}

#endif
