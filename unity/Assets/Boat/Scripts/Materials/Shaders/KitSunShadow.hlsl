// The sun's shadow on the building kit drawn crisp where it touches what casts it and softer the farther that is (the user's wall-shadow pair, C149): the shadow map searched round the pixel for what stands between it and the sun, the gap to it in metres read from the cascade's own depth scale, and the map filtered over a disk that gap times KitSunSpread wide (KitSunSharpest at contact, KitSunWidest at most), turned a pixel at a time so its taps do not band, the receiver's depth eased along its own slope so a wall does not shade itself; that shadow is handed to URP's lighting before it lights (KitSunShadowFirst, LeafShadow.hlsl OwnSunShadow), which so takes no looks of its own; only a leaf the light comes through, which needs URP's shadow for that light, is lit by URP's and then put right by the difference (KitSunShadowMend); nothing is searched where the sun gives no light, a face is turned from it, the shadows have ended (#1647) or a dark place lets none of it in (582). Off where the pipeline has no soft shadows or casts them in screen space.
#ifndef BOAT_KIT_SUN_SHADOW_INCLUDED
#define BOAT_KIT_SUN_SHADOW_INCLUDED

static const float KitSunSpread = 0.018;
static const float KitSunSharpest = 0.002;
static const float KitSunWidest = 0.035;
static const float KitSunSearch = 1.2;
static const float KitSunSlopeMost = 3.0;
static const int KitSunTaps = 16;

#if defined(MAIN_LIGHT_CALCULATE_SHADOWS) && !defined(_MAIN_LIGHT_SHADOWS_SCREEN) && (defined(_SHADOWS_SOFT) || defined(_SHADOWS_SOFT_MEDIUM) || defined(_SHADOWS_SOFT_HIGH))
#define BOAT_KIT_SUN_SOFT 1
#endif

float KitSunTurn(float2 pixel)
{
    return frac(52.9829189 * frac(dot(pixel, float2(0.06711056, 0.00583715)))) * 6.2831853;
}

float2 KitSunTap(int i, float turn)
{
    float r = sqrt((i + 0.5) / KitSunTaps);
    float a = i * 2.3999632 + turn;
    return r * float2(cos(a), sin(a));
}

bool KitSunBlocks(float stored, float receiver)
{
#if UNITY_REVERSED_Z
    return stored > receiver;
#else
    return stored < receiver;
#endif
}

half KitSunRealtime(float3 positionWS, half3 normalWS, half3 toSun, float2 pixel)
{
    float4x4 toMap = _MainLightWorldToShadow[ComputeCascadeIndex(positionWS)];
    float3 at = mul(toMap, float4(positionWS, 1.0)).xyz;
    if (at.z <= 0.0 || at.z >= 1.0) return half(1.0);
    float uvPerMetre = length(toMap[0].xyz);
    float depthPerMetre = length(toMap[2].xyz);
    float turn = KitSunTurn(pixel);
    float search = KitSunSearch * KitSunSpread * uvPerMetre;
    float blockers = 0.0, found = 0.0;
    [unroll] for (int i = 0; i < KitSunTaps; i++)
    {
        float stored = SAMPLE_TEXTURE2D_LOD(_MainLightShadowmapTexture, sampler_PointClamp, at.xy + KitSunTap(i, turn) * search, 0).r;
        if (KitSunBlocks(stored, at.z)) { blockers += stored; found += 1.0; }
    }
    [branch] if (found < 0.5) return half(1.0);
    float gap = abs(at.z - blockers / found) / max(depthPerMetre, 1e-6);
    float width = clamp(KitSunSharpest + gap * KitSunSpread, KitSunSharpest, KitSunWidest);
    float radius = width * uvPerMetre;
    half facing = max(dot(normalWS, toSun), half(0.05));
    float slope = min(sqrt(saturate(1.0 - facing * facing)) / facing, KitSunSlopeMost);
#if UNITY_REVERSED_Z
    float receiver = at.z + width * slope * depthPerMetre;
#else
    float receiver = at.z - width * slope * depthPerMetre;
#endif
    float lit = 0.0;
    [unroll] for (int j = 0; j < KitSunTaps; j++)
        lit += SAMPLE_TEXTURE2D_SHADOW(_MainLightShadowmapTexture, sampler_LinearClampCompare, float3(at.xy + KitSunTap(j, turn + 1.7) * radius, receiver));
    return LerpWhiteTo(half(lit / KitSunTaps), GetMainLightShadowParams().x);
}

static bool kitSunFalls = false;
static half kitSunOurs = 1.0;

void KitSunShadowFirst(InputData inputData, bool leaf)
{
#if defined(BOAT_KIT_SUN_SOFT)
    #if defined(DARK_PLACES)
    [branch] if (darkSunKept <= 0.0)
    {
        OwnSunShadow(0.0);
        return;
    }
    #endif
    Light sun = GetMainLight();
#ifdef _LIGHT_LAYERS
    [branch] if (!IsMatchingLightLayer(sun.layerMask, GetMeshRenderingLayer())) return;
#endif
    half gone = GetMainLightShadowFade(inputData.positionWS);
    [branch] if (GetMainLightShadowParams().x <= 0.0 || gone >= half(1.0) || !any(sun.color > 0.0) || dot(inputData.normalWS, sun.direction) <= 0.0) return;
    kitSunFalls = true;
    kitSunOurs = MixRealtimeAndBakedShadows(KitSunRealtime(inputData.positionWS, inputData.normalWS, sun.direction, inputData.normalizedScreenSpaceUV * _ScaledScreenParams.xy), half(1.0), gone);
    if (!leaf) OwnSunShadow(kitSunOurs);
#endif
}

half3 KitSunShadowMend(InputData inputData, SurfaceData surfaceData)
{
#if defined(BOAT_KIT_SUN_SOFT)
    [branch] if (!kitSunFalls || sunShadowOwned) return half3(0.0, 0.0, 0.0);
    Light sun = GetMainLight();
    half ours = kitSunOurs;
    #if defined(DARK_PLACES)
    ours *= darkSunKept;
    #endif
    half change = ours - leafShadowKept;
    [branch] if (abs(change) < half(0.002)) return half3(0.0, 0.0, 0.0);
#if defined(_LIGHT_COOKIES)
    sun.color *= SampleMainLightCookie(inputData.positionWS);
#endif
#if defined(_SCREEN_SPACE_OCCLUSION) && !defined(_SURFACE_TYPE_TRANSPARENT)
    sun.color *= CreateAmbientOcclusionFactor(inputData, surfaceData).directAmbientOcclusion;
#endif
    SurfaceData surface = surfaceData;
    BRDFData brdfData;
    InitializeBRDFData(surface, brdfData);
    BRDFData coat = CreateClearCoatBRDFData(surface, brdfData);
    sun.shadowAttenuation = half(1.0);
#if defined(_SPECULARHIGHLIGHTS_OFF)
    bool specularOff = true;
#else
    bool specularOff = false;
#endif
    return LightingPhysicallyBased(brdfData, coat, sun, inputData.normalWS, inputData.viewDirectionWS, surface.clearCoatMask, specularOff) * change;
#else
    return half3(0.0, 0.0, 0.0);
#endif
}

#endif
