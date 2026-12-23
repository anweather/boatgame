// What Kit.shader reads of URP's lit input and lighting (its BRDF, its main light, its shadow bias, its occlusion), written small from URP's own sums so the kit's pass compiles to SPIR-V with no Unity; the sky bench's Core.hlsl under it. The light and the sky are the bench's (_Bench...).
#ifndef KIT_BENCH_LIT_INPUT
#define KIT_BENCH_LIT_INPUT

#define UNITY_REVERSED_Z 1
#define UNITY_SPACE_TRANSFORMS_INCLUDED
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

#define SAMPLE_TEXTURE2D_SHADOW(tex, smp, at) tex.SampleCmpLevelZero(smp, (at).xy, (at).z)
#define UNITY_SETUP_INSTANCE_ID(input)
#define UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input)
#define SETUP_DEBUG_TEXTURE_DATA(inputData, uv)

TEXTURE2D(_BaseMap);
SAMPLER(sampler_BaseMap);
TEXTURE2D(_MainLightShadowmapTexture);
TEXTURE2D(_ScreenSpaceOcclusionTexture);
SAMPLER(sampler_PointClamp);
SamplerComparisonState sampler_LinearClampCompare;

float4 _BaseMap_ST;
float4 _BaseColor;
float4 _BenchEmission;
float _Smoothness;
float _Surface;
float4x4 _MainLightWorldToShadow[5];
float4 _ShadowBias;
float4 _BenchSunWay;
float4 _BenchSunLight;
float4 _BenchSkyMean;
float4 _BenchSkyRise;
float4 _BenchSkyBend;
float4 _BenchOcclusion;
float _BenchLayer;
#define BENCH_CANOPIES 32
#define BENCH_LAMPS 112
#define BENCH_SMOKES 48
float4 _BenchCanopies[BENCH_CANOPIES];
float4 _BenchLamps[BENCH_LAMPS];
float4 _BenchLampColours[BENCH_LAMPS];
float4 _BenchCounts;
float4 _BenchSmokes[BENCH_SMOKES];
float4 _BenchWeather;
float4 _BenchHaze;
float4 _BenchHigh;
float4 _BenchLow;
float4 _BenchGlow;

struct SurfaceData
{
    half3 albedo;
    half3 specular;
    half metallic;
    half smoothness;
    half3 normalTS;
    half3 emission;
    half occlusion;
    half alpha;
    half clearCoatMask;
    half clearCoatSmoothness;
};

struct InputData
{
    float3 positionWS;
    float4 positionCS;
    half3 normalWS;
    half3 viewDirectionWS;
    float4 shadowCoord;
    half fogCoord;
    half3 bakedGI;
    float2 normalizedScreenSpaceUV;
};

struct Light
{
    half3 direction;
    half3 color;
    float distanceAttenuation;
    half shadowAttenuation;
    uint layerMask;
};

struct AmbientOcclusionFactor
{
    half indirectAmbientOcclusion;
    half directAmbientOcclusion;
};

struct BRDFData
{
    half3 diffuse;
    half3 specular;
    half roughness;
    half roughness2;
    half grazingTerm;
    half normalizationTerm;
    half roughness2MinusOne;
};

float3 TransformObjectToWorld(float3 p)
{
    return p;
}

float4 TransformWorldToHClip(float3 p)
{
    return mul(unity_MatrixVP, float4(p, 1.0));
}

uint GetMeshRenderingLayer()
{
    return (uint)_BenchLayer;
}

bool IsMatchingLightLayer(uint light, uint mesh)
{
    return (light & mesh) != 0u;
}

half3 MixFog(half3 color, float fogCoord)
{
    return color;
}

half LerpWhiteTo(half b, half t)
{
    return 1.0 - t + b * t;
}

half3 SampleSH(half3 n)
{
    return max(_BenchSkyMean.rgb + _BenchSkyRise.rgb * n.y + _BenchSkyBend.rgb * (1.5 * n.y * n.y - 0.5), 0.0);
}

void InitializeStandardLitSurfaceData(float2 uv, out SurfaceData s)
{
    half4 painted = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv);
    s = (SurfaceData)0;
    s.albedo = painted.rgb * _BaseColor.rgb;
    s.smoothness = _Smoothness;
    s.normalTS = half3(0.0, 0.0, 1.0);
    s.emission = painted.rgb * _BenchEmission.rgb;
    s.occlusion = 1.0;
    s.alpha = 1.0;
}

half OutputAlpha(half alpha, bool transparent)
{
    return transparent ? alpha : 1.0;
}

bool IsSurfaceTypeTransparent(half surface)
{
    return surface == 1.0;
}

void InitializeBRDFData(inout SurfaceData s, out BRDFData b)
{
    const half dielectric = 0.04;
    half oneMinusReflectivity = (1.0 - dielectric) * (1.0 - s.metallic);
    half perceptual = 1.0 - s.smoothness;
    b.diffuse = s.albedo * oneMinusReflectivity;
    b.specular = lerp(half3(dielectric, dielectric, dielectric), s.albedo, s.metallic);
    b.roughness = max(perceptual * perceptual, 0.0078125);
    b.roughness2 = max(b.roughness * b.roughness, 6.103515625e-5);
    b.grazingTerm = saturate(s.smoothness + 1.0 - oneMinusReflectivity);
    b.normalizationTerm = b.roughness * 4.0 + 2.0;
    b.roughness2MinusOne = b.roughness2 - 1.0;
}

BRDFData CreateClearCoatBRDFData(SurfaceData s, BRDFData b)
{
    return b;
}

half DirectBRDFSpecular(BRDFData b, half3 n, half3 toLight, half3 toEye)
{
    float3 halfway = normalize(float3(toLight) + float3(toEye));
    float nh = saturate(dot(float3(n), halfway));
    half lh = saturate(dot(float3(toLight), halfway));
    float d = nh * nh * b.roughness2MinusOne + 1.00001;
    return b.roughness2 / ((d * d) * max(0.1, lh * lh) * b.normalizationTerm);
}

half3 LightingPhysicallyBased(BRDFData b, BRDFData coat, Light light, half3 n, half3 toEye, half coatMask, bool specularOff)
{
    half3 radiance = light.color * (light.distanceAttenuation * light.shadowAttenuation * saturate(dot(n, light.direction)));
    half3 brdf = b.diffuse;
    if (!specularOff) brdf += b.specular * DirectBRDFSpecular(b, n, light.direction, toEye);
    return brdf * radiance;
}

half4 GetMainLightShadowParams()
{
    return half4(1.0, 1.0, 0.0, 0.0);
}

half GetMainLightShadowFade(float3 positionWS)
{
    return 0.0;
}

half MixRealtimeAndBakedShadows(half realtime, half baked, half fade)
{
    return lerp(realtime, baked, fade);
}

half4 CalculateShadowMask(InputData i)
{
    return half4(1.0, 1.0, 1.0, 1.0);
}

AmbientOcclusionFactor CreateAmbientOcclusionFactor(InputData i, SurfaceData s)
{
    half open = _BenchOcclusion.x > 0.0 ? SAMPLE_TEXTURE2D_LOD(_ScreenSpaceOcclusionTexture, sampler_PointClamp, i.normalizedScreenSpaceUV, 0).r : 1.0;
    AmbientOcclusionFactor ao;
    ao.indirectAmbientOcclusion = min(open, s.occlusion);
    ao.directAmbientOcclusion = lerp(1.0, open, _BenchOcclusion.y);
    return ao;
}

half MainLightRealtimeShadow(float3 positionWS)
{
    float3 at = mul(_MainLightWorldToShadow[0], float4(positionWS, 1.0)).xyz;
    if (at.z <= 0.0 || at.z >= 1.0) return 1.0;
    float across, down;
    _MainLightShadowmapTexture.GetDimensions(across, down);
    half lit = 0.0;
    for (int i = -1; i <= 1; i++)
        for (int j = -1; j <= 1; j++) lit += SAMPLE_TEXTURE2D_SHADOW(_MainLightShadowmapTexture, sampler_LinearClampCompare, at + float3(float2(i, j) / across, 0.0)) * (2 - abs(i)) * (2 - abs(j));
    return lit / 16.0;
}

Light GetMainLight(InputData i, half4 shadowMask, AmbientOcclusionFactor ao)
{
    Light light;
    light.direction = _BenchSunWay.xyz;
    light.color = _BenchSunLight.rgb * ao.directAmbientOcclusion;
    light.distanceAttenuation = 1.0;
    light.shadowAttenuation = MainLightRealtimeShadow(i.positionWS);
    light.layerMask = (uint)_BenchSunLight.w;
    return light;
}

half3 GlobalIllumination(BRDFData b, half3 bakedGI, half occlusion, half3 n, half3 toEye)
{
    half facing = saturate(dot(n, toEye));
    half fresnel = (1.0 - facing) * (1.0 - facing) * (1.0 - facing) * (1.0 - facing);
    half3 mirrored = SampleSH(reflect(-toEye, n));
    return (bakedGI * b.diffuse + mirrored * lerp(b.specular, b.grazingTerm.xxx, fresnel) / (b.roughness2 + 1.0)) * occlusion;
}

float BenchSkyOpen(float3 at, float3 n)
{
    float open = 1.0;
    for (int k = 0; k < (int)_BenchCounts.x; k++)
    {
        float3 to = _BenchCanopies[k].xyz - at;
        float r = _BenchCanopies[k].w;
        if (to.y < 0.05) continue;
        float d = dot(to.xz, to.xz), h = to.y * to.y, s = h + d + r * r;
        float hidden = 0.5 * (1.0 - (h + d - r * r) / sqrt(max(s * s - 4.0 * r * r * d, 1e-4)));
        open *= 1.0 - saturate(hidden);
    }
    return lerp(1.0, lerp(_BenchCounts.z, 1.0, open) * lerp(1.0, 0.4, saturate(-n.y)), saturate(_BenchCounts.x));
}

float3 BenchLampLight(float3 at, float3 n, float3 albedo)
{
    float3 sum = 0.0;
    for (int k = 0; k < (int)_BenchCounts.y; k++)
    {
        float3 to = _BenchLamps[k].xyz - at;
        float d2 = dot(to, to), reach = _BenchLamps[k].w, edge = saturate(1.0 - d2 * d2 / (reach * reach * reach * reach));
        if (edge <= 0.0) continue;
        float facing = saturate(dot(n, to / sqrt(max(d2, 1e-4))) * 0.75 + 0.25);
        sum += _BenchLampColours[k].rgb * (facing * edge * edge / (d2 + 0.35 + _BenchWeather.z + 0.3 * max(reach - 12.0, 0.0)));
    }
    return sum * albedo;
}

half3 BenchAir(float3 way)
{
    float up = saturate(way.y), sun = saturate(dot(way, _BenchSunWay.xyz));
    half3 sky = lerp(_BenchLow.rgb, _BenchHigh.rgb, pow(up, 0.55));
    return sky + _BenchGlow.rgb * (0.55 * pow(sun, 6.0) * (1.0 - 0.6 * up) + 0.6 * pow(sun, 60.0));
}

half3 BenchHazed(half3 color, float3 at)
{
    float3 to = at - _WorldSpaceCameraPos;
    float away = length(to), far = _BenchHaze.x > 0.0 ? 1.0 - exp(-max(away - _BenchHaze.y, 0.0) / _BenchHaze.x) : 0.0;
    if (_BenchHaze.z > 0.0)
    {
        float a = exp(-max(_WorldSpaceCameraPos.y, 0.0) / _BenchHaze.z), b = exp(-max(at.y, 0.0) / _BenchHaze.z), rise = at.y - _WorldSpaceCameraPos.y;
        float mean = abs(rise) > 0.05 ? abs((a - b) * _BenchHaze.z / rise) : a;
        far = 1.0 - (1.0 - far) * exp(-mean * max(away - 4.0, 0.0) / _BenchHaze.w);
    }
    float3 level = normalize(float3(to.x, abs(to.y) * 0.25 + 0.001, to.z));
    return far > 0.0 ? lerp(color, BenchAir(level), far) : color;
}

half4 UniversalFragmentPBR(InputData i, SurfaceData s)
{
    if (_BenchCounts.w > 0.0)
    {
        float up = saturate(i.normalWS.y * 1.3);
        s.albedo *= lerp(1.0, 0.62, _BenchCounts.w * (0.45 + 0.55 * up));
        s.smoothness = max(s.smoothness, _BenchCounts.w * (0.35 + 0.5 * up));
    }
    if (_BenchWeather.y > 0.0 && dot(s.emission, 1.0) < 0.05)
    {
        float open = MainLightRealtimeShadow(i.positionWS + float3(0.0, 0.05, 0.0)), rough = 0.08 * sin(i.positionWS.x * 7.1 + sin(i.positionWS.z * 5.3) * 1.7) + 0.06 * sin(i.positionWS.z * 11.7 + i.positionWS.x * 3.1);
        float lies = saturate((i.normalWS.y + rough - 0.34) * 3.4) * open * saturate(_BenchWeather.y);
        s.albedo = lerp(s.albedo, half3(0.80, 0.84, 0.90), lies * 0.92);
        s.smoothness = lerp(s.smoothness, 0.1, lies);
    }
    BRDFData b;
    InitializeBRDFData(s, b);
    AmbientOcclusionFactor ao = CreateAmbientOcclusionFactor(i, s);
    Light sun = GetMainLight(i, half4(1.0, 1.0, 1.0, 1.0), ao);
    half3 color = GlobalIllumination(b, i.bakedGI, ao.indirectAmbientOcclusion * BenchSkyOpen(i.positionWS, i.normalWS), i.normalWS, i.viewDirectionWS) + s.emission;
    if (IsMatchingLightLayer(sun.layerMask, GetMeshRenderingLayer())) color += LightingPhysicallyBased(b, b, sun, i.normalWS, i.viewDirectionWS, 0.0, false);
    color += BenchLampLight(i.positionWS, i.normalWS, b.diffuse) * ao.indirectAmbientOcclusion;
    return half4(BenchHazed(color, i.positionWS), s.alpha);
}

#endif
