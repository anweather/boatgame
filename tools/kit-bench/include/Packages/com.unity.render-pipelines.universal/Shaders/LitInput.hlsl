// What Kit.shader reads of URP's lit input and lighting (its BRDF, its main light, its shadow bias, its occlusion), written small from URP's own sums so the kit's pass compiles to SPIR-V with no Unity; the sky bench's Core.hlsl under it. The light and the sky are the bench's (_Bench...).
#ifndef KIT_BENCH_LIT_INPUT
#define KIT_BENCH_LIT_INPUT

#define UNITY_SPACE_TRANSFORMS_INCLUDED
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
#include "../../../../../../unity/Assets/Boat/Scripts/Light/Shaders/LampHeld.hlsl"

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
SamplerState sampler_LinearClamp;
SamplerState sampler_LinearRepeat;

float4 _BaseMap_ST;
float4 _BaseColor;
float4 _BenchEmission;
float _Smoothness;
float _ClearCoatMask;
float _ClearCoatSmoothness;
float _BenchWetSky;
float _DetailNormalMapScale;
float _DetailAlbedoMapScale;
float _Surface;
float4x4 _MainLightWorldToShadow[5];
float4 _ShadowBias;
float4 _BenchSunWay;
float4 _BenchSunLight;
float4 _BenchSkyMean;
#define _MainLightPosition _BenchSunWay
#define _MainLightColor _BenchSunLight
float4 _BenchSkyRise;
float4 _BenchSkyBend;
float4 _BenchOcclusion;
float _BenchLayer;
#define BENCH_CANOPIES 40
#define BENCH_LAMPS 160
#define BENCH_ROOMS 16
float4 _BenchCanopies[BENCH_CANOPIES];
float4 _BenchLamps[BENCH_LAMPS];
float4 _BenchLampColours[BENCH_LAMPS];
float4 _BenchRoomAt[BENCH_ROOMS];
float4 _BenchRoomSize[BENCH_ROOMS];
float _BenchRooms;
float4 _BenchCounts;
float4 _BenchPlayAt[8];
float4 _BenchPlayOf[8];
float4 _BenchPlayHow;
float4x4 _BenchFireTo[6];
TEXTURE2D(_BenchFireSide0);
TEXTURE2D(_BenchFireSide1);
TEXTURE2D(_BenchFireSide2);
TEXTURE2D(_BenchFireSide3);
TEXTURE2D(_BenchFireSide4);
TEXTURE2D(_BenchFireSide5);
float4 _BenchHaze;
float4 _BenchHigh;
float4 _BenchLow;
float4 _BenchGlow;
float4 _BenchWater;
float4 _BenchWaterDeep;
float4 _BenchClouds;
float4 _BenchNight;
float4 _BenchThrough;
float _BenchSnow;
TEXTURE2D(_BenchSkyLight);
float4 _BenchSkyLit;
float4 _BenchBounce;
static float BenchOwnWet = 0.0;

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
    s.alpha = _BaseColor.a;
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

half ComputeCascadeIndex(float3 positionWS) { return half(0.0); }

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

Light GetMainLight()
{
    Light light;
    light.direction = _BenchSunWay.xyz;
    light.color = _BenchSunLight.rgb;
    light.distanceAttenuation = 1.0;
    light.shadowAttenuation = 1.0;
    light.layerMask = (uint)_BenchSunLight.w;
    return light;
}

Light GetMainLight(InputData i, half4 shadowMask, AmbientOcclusionFactor ao)
{
    Light light;
    light.direction = _BenchSunWay.xyz;
    light.color = _BenchSunLight.rgb * ao.directAmbientOcclusion;
    light.distanceAttenuation = 1.0;
    light.shadowAttenuation = MainLightShadow(float4(0.0, 0.0, 0.0, 0.0), i.positionWS, half4(1.0, 1.0, 1.0, 1.0), half4(0.0, 0.0, 0.0, 0.0));
    light.layerMask = (uint)_BenchSunLight.w;
    return light;
}

half3 BenchAir(float3 way);

half3 GlobalIllumination(BRDFData b, half3 bakedGI, half occlusion, half3 n, half3 toEye)
{
    half facing = saturate(dot(n, toEye));
    half fresnel = (1.0 - facing) * (1.0 - facing) * (1.0 - facing) * (1.0 - facing);
    float3 off = reflect(-toEye, n);
    half3 mirrored = SampleSH(off);
    if (_BenchWetSky > 0.0) mirrored = lerp(mirrored, BenchAir(normalize(float3(off.x, max(off.y, 0.0) + b.roughness, off.z))), _BenchWetSky * saturate(1.3 - b.roughness * 3.0) * saturate(off.y * 3.0 + 0.6));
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

bool BenchIndoors()
{
    return ((uint)_BenchLayer & 9984u) != 0u;
}

float BenchRoomOf(float3 at)
{
    if (!BenchIndoors()) return 0.0;
    for (int k = 0; k < (int)_BenchRooms; k++)
    {
        float3 d = at - _BenchRoomAt[k].xyz;
        if (abs(d.x * _BenchRoomAt[k].w + d.z * _BenchRoomSize[k].w) > _BenchRoomSize[k].x || abs(d.z * _BenchRoomAt[k].w - d.x * _BenchRoomSize[k].w) > _BenchRoomSize[k].z || d.y < -0.4 || d.y > _BenchRoomSize[k].y) continue;
        return k + 1.0;
    }
    return 0.0;
}

#if defined(BENCH_LAMP_CONE)
TEXTURE2D(_BenchLampShadow);
float4x4 _BenchLampToShadow;
float4 _BenchLampCone, _BenchLampAim, _BenchLampWarm;

float3 BenchHungLamp(float3 at, float3 n)
{
    float3 to = _BenchLampCone.xyz - at;
    float d2 = max(dot(to, to), 1e-4), share = d2 / (_BenchLampCone.w * _BenchLampCone.w), edge = saturate(1.0 - share * share);
    float3 l = to / sqrt(d2);
    float cone = saturate((dot(-l, _BenchLampAim.xyz) - _BenchLampAim.w) * _BenchLampWarm.w);
    float4 seen = mul(_BenchLampToShadow, float4(at + n * 0.012, 1.0));
    float lit = 0.0, across, down;
    _BenchLampShadow.GetDimensions(across, down);
    float3 on = seen.xyz / max(seen.w, 1e-4);
    for (int i = -1; i <= 1; i++)
        for (int j = -1; j <= 1; j++) lit += SAMPLE_TEXTURE2D_SHADOW(_BenchLampShadow, sampler_LinearClampCompare, float3(on.xy + float2(i, j) * 1.5 / across, on.z * 1.008)) * (2 - abs(i)) * (2 - abs(j));
    return _BenchLampWarm.rgb * (edge * edge / d2 * saturate(dot(n, l)) * cone * cone * lit / 16.0);
}
#endif

float3 BenchLampLight(float3 at, float3 n, float3 albedo)
{
    float3 sum = 0.0;
    float room = BenchRoomOf(at), bounced = room > 0.5 ? 0.42 : 0.25, least = room > 0.5 ? 0.24 : 0.0;
    for (int k = 0; k < (int)_BenchCounts.y; k++)
    {
        if (abs(_BenchLampColours[k].w - room) > 0.5) continue;
        float3 to = _BenchLamps[k].xyz - at;
        float d2 = dot(to, to), reach = _BenchLamps[k].w, edge = saturate(1.0 - d2 * d2 / (reach * reach * reach * reach));
        if (edge <= 0.0) continue;
        float facing = max(saturate(dot(n, to / sqrt(max(d2, 1e-4))) * (1.0 - bounced) + bounced), least);
        sum += _BenchLampColours[k].rgb * (facing * edge * edge / (d2 + 0.35 + (room > 0.5 ? 0.0 : 0.3 * max(reach - 12.0, 0.0))));
    }
    #if defined(BENCH_LAMP_CONE)
    sum += BenchHungLamp(at, n);
    #endif
    return sum * albedo;
}

float BenchFireSide(Texture2D side, float4 seen)
{
    float3 on = seen.xyz / max(seen.w, 1e-4);
    float lit = 0.0;
    for (int i = -2; i <= 2; i++)
        for (int j = -2; j <= 2; j++) lit += SAMPLE_TEXTURE2D_SHADOW(side, sampler_LinearClampCompare, float3(on.xy + float2(i, j) / 512.0, on.z * 1.006)) * (3 - abs(i)) * (3 - abs(j));
    return lit / 81.0;
}

float BenchFireShade(float3 at, float3 n)
{
    float3 off = at - _BenchPlayAt[0].xyz, far = abs(off);
    int side = far.x >= far.y && far.x >= far.z ? (off.x > 0.0 ? 0 : 1) : far.y >= far.z ? (off.y > 0.0 ? 2 : 3) : off.z > 0.0 ? 4 : 5;
    float4 seen = mul(_BenchFireTo[side], float4(at + n * 0.02, 1.0));
    float lit;
    [branch] switch (side)
    {
        case 0: lit = BenchFireSide(_BenchFireSide0, seen); break;
        case 1: lit = BenchFireSide(_BenchFireSide1, seen); break;
        case 2: lit = BenchFireSide(_BenchFireSide2, seen); break;
        case 3: lit = BenchFireSide(_BenchFireSide3, seen); break;
        case 4: lit = BenchFireSide(_BenchFireSide4, seen); break;
        default: lit = BenchFireSide(_BenchFireSide5, seen); break;
    }
    return lerp(1.0, lit, 0.85);
}

float3 BenchPlayLight(BRDFData b, float3 at, float3 n, float3 toEye)
{
    float3 sum = 0.0;
    for (int k = 0; k < (int)_BenchPlayHow.x; k++)
    {
        float3 to = _BenchPlayAt[k].xyz - at;
        float d2 = max(dot(to, to), 6.1e-5), r2 = _BenchPlayAt[k].w * _BenchPlayAt[k].w, edge = saturate(1.0 - d2 * d2 / (r2 * r2));
        float3 light = _BenchPlayOf[k].rgb * (edge * edge / d2);
        if (_BenchPlayHow.y > 0.5) light *= LampHeldShare(light);
        if (k == 0 && _BenchPlayHow.z > 0.5 && d2 < r2) light *= BenchFireShade(at, n);
        float3 way = to * rsqrt(d2);
        sum += light * saturate(dot(n, way)) * (b.diffuse + b.specular * DirectBRDFSpecular(b, n, way, toEye));
    }
    return sum;
}

float BenchHash(float2 p)
{
    return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
}

float BenchNoise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(BenchHash(i), BenchHash(i + float2(1, 0)), f.x), lerp(BenchHash(i + float2(0, 1)), BenchHash(i + float2(1, 1)), f.x), f.y);
}

float BenchFbm(float2 p)
{
    float sum = 0.0, share = 0.5;
    for (int k = 0; k < 5; k++)
    {
        sum += share * BenchNoise(p);
        p = float2(p.x * 1.6 + p.y * 1.2, -p.x * 1.2 + p.y * 1.6) + 7.3;
        share *= 0.5;
    }
    return sum;
}

half3 BenchAirStarred(float3 way, float stars)
{
    float up = saturate(way.y), sun = saturate(dot(way, _BenchSunWay.xyz));
    half3 sky = lerp(_BenchLow.rgb, _BenchHigh.rgb, 1.0 - pow(1.0 - up, 2.4));
    sky += _BenchGlow.rgb * (0.55 * pow(sun, 6.0) * (1.0 - 0.6 * up) + 0.6 * pow(sun, 60.0));
    if (_BenchNight.x > 0.0)
    {
        float2 grid = float2(atan2(way.x, way.z) * 95.0 * max(sqrt(1.0 - up * up), 0.05), asin(up) * 95.0), cell = floor(grid);
        float star = BenchHash(cell + 3.1), size = BenchHash(cell + 9.7);
        float2 off = frac(grid) - 0.5 - 0.6 * (float2(BenchHash(cell + 1.3), BenchHash(cell + 5.9)) - 0.5);
        float band = exp(-pow(dot(way, normalize(float3(0.62, 0.35, -0.7))) * 4.0, 2.0));
        sky += _BenchNight.x * step(0.86 - 0.22 * band, star) * pow(size, 5.0) * 2.6 * exp(-dot(off, off) * 210.0) * stars * saturate(up * 9.0);
        sky += _BenchNight.x * band * 0.02 * (0.4 + BenchFbm(way.xz * 7.0 + way.y * 3.0)) * saturate(up * 4.0);
        sky += _BenchNight.y * (step(0.99985, sun) + 0.12 * pow(sun, 700.0) + 0.05 * pow(sun, 40.0)) * float3(0.95, 0.97, 1.0);
    }
    if (_BenchClouds.x > 0.0 && way.y > 0.004)
    {
        float2 at = way.xz / (way.y + 0.09) * _BenchClouds.y + _BenchClouds.zw;
        float thick = BenchFbm(at), toward = BenchFbm(at + _BenchSunWay.xz * 0.22);
        float cover = smoothstep(1.0 - _BenchClouds.x, 1.25 - _BenchClouds.x, thick + 0.12) * saturate(way.y * 14.0);
        float lit = saturate(0.62 + 2.2 * (thick - toward));
        half3 cloud = lerp(_BenchLow.rgb * 0.62 + _BenchHigh.rgb * 0.2, _BenchLow.rgb * 0.75 + _BenchSunLight.rgb * 0.34, lit) + _BenchGlow.rgb * pow(sun, 5.0) * 0.7;
        sky = lerp(sky, cloud, cover * 0.9);
    }
    return sky;
}

half3 BenchAir(float3 way)
{
    return BenchAirStarred(way, 1.0);
}

float BenchCaustic(float2 at, float deep)
{
    float2 p = at * 2.4 + 0.5 * float2(BenchNoise(at * 1.3), BenchNoise(at * 1.3 + 40.0));
    float a = abs(BenchNoise(p) - 0.5), b = abs(BenchNoise(p * 1.13 + 17.0) - 0.5);
    return lerp(1.0, 0.45 + 2.3 * pow(saturate(1.0 - 3.2 * min(a, b)), 7.0), saturate(deep * 4.0));
}

half3 BenchDeep(float3 way)
{
    float up = way.y * 0.5 + 0.5, sun = saturate(dot(way, normalize(_BenchSunWay.xyz + float3(0.0, 0.6, 0.0))));
    return _BenchWaterDeep.rgb * (0.25 + 1.9 * up * up + 1.3 * pow(sun, 8.0));
}

half3 BenchThroughWater(half3 color, float far, float3 way)
{
    float3 left = exp(-far * float3(0.34, 0.075, 0.06) * _BenchWaterDeep.w);
    return color * left + BenchDeep(way) * (1.0 - left);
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

half3 BenchShafts(float3 at, float2 pixel)
{
    float3 from = _WorldSpaceCameraPos, to = at - from;
    float far = min(length(to), 11.0), jog = frac(52.9829189 * frac(dot(floor(pixel), float2(0.06711056, 0.00583715))));
    float3 way = to / max(length(to), 1e-3);
    float sum = 0.0;
    for (int k = 0; k < 16; k++)
    {
        float along = (k + jog) / 16.0 * far;
        float3 p = from + way * along;
        float deep = _BenchWater.x - p.y;
        if (deep <= 0.0) break;
        float2 top = p.xz + _BenchSunWay.xz / _BenchSunWay.y * deep;
        float beam = pow(saturate(BenchFbm(top * 1.5) * 1.55 - 0.28), 3.0);
        sum += beam * MainLightRealtimeShadow(p) * exp(-0.16 * along - 0.12 * deep);
    }
    return _BenchSunLight.rgb * float3(0.05, 0.27, 0.3) * (sum * far / 16.0) * 0.34;
}

half4 UniversalFragmentPBR(InputData i, SurfaceData s)
{
    if (_BenchEmission.w > 0.5) return half4(_BenchWater.z > 0.5 ? BenchDeep(-i.viewDirectionWS) + BenchShafts(i.positionWS, i.positionCS.xy) : BenchAir(-i.viewDirectionWS), 1.0);
    if (_BenchWater.w > 0.5 && i.positionWS.y < _BenchWater.x) discard;
    if (_BenchThrough.w > 0.0 && dot(i.normalWS, i.viewDirectionWS) < 0.0)
    {
        i.normalWS = -i.normalWS;
        i.bakedGI = SampleSH(i.normalWS);
    }
    if (_BenchCounts.w > 0.0 && BenchOwnWet < 0.5 && !BenchIndoors())
    {
        float up = saturate(i.normalWS.y * 1.3);
        s.albedo *= lerp(1.0, 0.62, _BenchCounts.w * (0.45 + 0.55 * up));
        s.smoothness = max(s.smoothness, _BenchCounts.w * (0.35 + 0.5 * up));
    }
    if (_BenchSnow > 0.0 && !BenchIndoors() && dot(s.emission, 1.0) < 0.05)
    {
        float over = MainLightRealtimeShadow(i.positionWS + float3(0.0, 0.05, 0.0)), rough = 0.08 * sin(i.positionWS.x * 7.1 + sin(i.positionWS.z * 5.3) * 1.7) + 0.06 * sin(i.positionWS.z * 11.7 + i.positionWS.x * 3.1);
        float lies = saturate((i.normalWS.y + rough - 0.34) * 3.4) * over * saturate(_BenchSnow);
        s.albedo = lerp(s.albedo, half3(0.80, 0.84, 0.90), lies * 0.92);
        s.smoothness = lerp(s.smoothness, 0.1, lies);
    }
    BRDFData b;
    InitializeBRDFData(s, b);
    AmbientOcclusionFactor ao = CreateAmbientOcclusionFactor(i, s);
    Light sun = GetMainLight(i, half4(1.0, 1.0, 1.0, 1.0), ao);
    float open = BenchSkyOpen(i.positionWS, i.normalWS);
    float within = BenchIndoors() ? _BenchSkyLit.z : 1.0;
    if (_BenchSkyLit.x > 0.0 && within > 0.0)
    {
        float4 sky = SAMPLE_TEXTURE2D_LOD(_BenchSkyLight, sampler_PointClamp, i.normalizedScreenSpaceUV, 0);
        half3 skies = sky.rgb + _BenchBounce.rgb * ((0.62 - 0.38 * i.normalWS.y) * (_BenchBounce.w + (1.0 - _BenchBounce.w) * smoothstep(0.0, 0.55, sky.a)));
        i.bakedGI = BenchIndoors() ? i.bakedGI * open + skies * within : skies;
        open = 1.0;
        b.grazingTerm *= sky.a;
        b.specular *= sky.a;
    }
    half3 color = GlobalIllumination(b, i.bakedGI, ao.indirectAmbientOcclusion * open, i.normalWS, i.viewDirectionWS) + s.emission;
    if (_BenchWater.y > 0.5 && i.positionWS.y < _BenchWater.x)
    {
        float deep = _BenchWater.x - i.positionWS.y;
        sun.color *= exp(-deep * float3(0.3, 0.07, 0.055)) * BenchCaustic(i.positionWS.xz - _BenchSunWay.xz / _BenchSunWay.y * i.positionWS.y, deep) * 0.9;
        color += b.diffuse * _BenchWaterDeep.rgb * (_BenchWater.z > 0.5 ? 5.4 : 1.6) * (1.0 + 0.5 * saturate(-i.normalWS.y));
    }
    if (_BenchThrough.w > 0.05)
    {
        sun.shadowAttenuation = MainLightRealtimeShadow(i.positionWS + sun.direction * _BenchThrough.w);
        color += b.diffuse * _BenchThrough.rgb * sun.color * (saturate(-dot(i.normalWS, sun.direction)) * sun.shadowAttenuation);
    }
    if (IsMatchingLightLayer(sun.layerMask, GetMeshRenderingLayer())) color += LightingPhysicallyBased(b, b, sun, i.normalWS, i.viewDirectionWS, 0.0, false);
    color += BenchLampLight(i.positionWS, i.normalWS, b.diffuse) * ao.directAmbientOcclusion;
    color += BenchPlayLight(b, i.positionWS, i.normalWS, i.viewDirectionWS) * ao.directAmbientOcclusion;
    if (_BenchWater.z > 0.5) return half4(BenchThroughWater(color, length(i.positionWS - _WorldSpaceCameraPos), -i.viewDirectionWS) + BenchShafts(i.positionWS, i.positionCS.xy), s.alpha);
    return half4(BenchHazed(color, i.positionWS), s.alpha);
}

#endif
