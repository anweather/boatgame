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
TEXTURE2D(_BenchMirror);
SAMPLER(sampler_PointClamp);
SAMPLER(sampler_LinearClamp);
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
#define BENCH_LAMPS 72
float4 _BenchCanopies[BENCH_CANOPIES];
float4 _BenchLamps[BENCH_LAMPS];
float4 _BenchLampColours[BENCH_LAMPS];
float4 _BenchCounts;
float4 _BenchHaze;
float4 _BenchHigh;
float4 _BenchLow;
float4 _BenchGlow;
float4 _BenchCut;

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
        sum += _BenchLampColours[k].rgb * (facing * edge * edge / (d2 + 0.35));
    }
    return sum * albedo;
}

half3 BenchSky(float3 way)
{
    float up = saturate(way.y), sun = saturate(dot(way, _BenchSunWay.xyz));
    half3 sky = lerp(_BenchLow.rgb, _BenchHigh.rgb, pow(up, 0.55));
    return sky + _BenchGlow.rgb * (0.55 * pow(sun, 6.0) * (1.0 - 0.6 * up) + 0.6 * pow(sun, 60.0));
}

half3 BenchHazed(half3 color, float3 at)
{
    float3 to = at - _WorldSpaceCameraPos;
    float far = _BenchHaze.x > 0.0 ? 1.0 - exp(-max(length(to) - _BenchHaze.y, 0.0) / _BenchHaze.x) : 0.0;
    float3 level = normalize(float3(to.x, abs(to.y) * 0.25 + 0.001, to.z));
    return far > 0.0 ? lerp(color, BenchSky(level), far) : color;
}

float2 BenchRipple(float2 p, float far)
{
    float2 slope = 0.0;
    float turn = 0.7, long_ = 5.5, high = 0.028;
    for (int k = 0; k < 7; k++)
    {
        float2 way = float2(cos(turn), sin(turn));
        float at = dot(p, way) * 6.2832 / long_ + 1.7 * sin(dot(p, float2(-way.y, way.x)) * 6.2832 / (long_ * 2.3) + k * 1.9) + k * 2.4;
        slope += way * cos(at) * high * saturate(long_ * 90.0 / max(far, 1.0));
        turn += 2.17;
        long_ *= 0.64;
        high *= 0.93;
    }
    return slope;
}

half3 BenchWater(InputData i, half3 deep)
{
    float3 to = i.positionWS - _WorldSpaceCameraPos;
    float far = length(to);
    float2 slope = BenchRipple(i.positionWS.xz, far);
    float3 n = normalize(float3(-slope.x, 1.0, -slope.y)), eye = i.viewDirectionWS;
    float facing = saturate(dot(n, eye));
    float fresnel = 0.03 + 0.97 * pow(1.0 - facing, 5.0);
    float3 right = normalize(cross(float3(0, 1, 0), -eye));
    float2 off = float2(dot(float3(n.x, 0, n.z), right) * 0.35, abs(slope.x + slope.y) * 0.22 * saturate(0.3 + 12.0 / far));
    half3 seen = SAMPLE_TEXTURE2D_LOD(_BenchMirror, sampler_LinearClamp, i.normalizedScreenSpaceUV + off, 0).rgb;
    half lit = MainLightRealtimeShadow(i.positionWS);
    half3 body = deep * (_BenchSkyMean.rgb * 1.1 + _BenchSunLight.rgb * lit * saturate(_BenchSunWay.y) * 0.5) + BenchLampLight(i.positionWS, n, deep * 2.0);
    float glint = pow(saturate(dot(reflect(-eye, n), _BenchSunWay.xyz)), 260.0);
    return lerp(body, seen, fresnel) + _BenchSunLight.rgb * lit * glint * 1.6;
}

half4 UniversalFragmentPBR(InputData i, SurfaceData s)
{
    if (_BenchEmission.w > 0.5) return half4(BenchSky(-i.viewDirectionWS), 1.0);
    if (_BenchCut.y > 0.5 && i.positionWS.y < _BenchCut.x) discard;
    if (_BenchEmission.w > 0.2) return half4(BenchHazed(BenchWater(i, s.albedo), i.positionWS), 1.0);
    BRDFData b;
    InitializeBRDFData(s, b);
    AmbientOcclusionFactor ao = CreateAmbientOcclusionFactor(i, s);
    Light sun = GetMainLight(i, half4(1.0, 1.0, 1.0, 1.0), ao);
    if (_BenchEmission.w > 0.05)
    {
        half through = MainLightRealtimeShadow(i.positionWS + _BenchSunWay.xyz * 0.9), facing = dot(i.normalWS, _BenchSunWay.xyz);
        half3 cloth = 0.86 * b.diffuse * sun.color * through * (saturate(facing) + 0.5 * saturate(-facing)) * lerp(half3(1.0, 1.0, 1.0), half3(1.12, 0.98, 0.8), saturate(-facing * 3.0));
        cloth += b.diffuse * i.bakedGI * ao.indirectAmbientOcclusion * 1.05 + s.emission + BenchLampLight(i.positionWS, i.normalWS, b.diffuse) + 0.5 * BenchLampLight(i.positionWS, -i.normalWS, b.diffuse);
        return half4(BenchHazed(cloth, i.positionWS), 1.0);
    }
    half3 color = GlobalIllumination(b, i.bakedGI, ao.indirectAmbientOcclusion * BenchSkyOpen(i.positionWS, i.normalWS), i.normalWS, i.viewDirectionWS) + s.emission;
    if (IsMatchingLightLayer(sun.layerMask, GetMeshRenderingLayer())) color += LightingPhysicallyBased(b, b, sun, i.normalWS, i.viewDirectionWS, 0.0, false);
    color += BenchLampLight(i.positionWS, i.normalWS, b.diffuse) * ao.indirectAmbientOcclusion;
    return half4(BenchHazed(color, i.positionWS), s.alpha);
}

#endif
