// The parts of URP's lighting the land's, the grass's and the trees' passes call, written small: the sun with its shadow map (one map round the eye, faded out where the game's shadows end) and the sky's light from the nine numbers a colour the game gathers from its sky (SkyAmbient.cs), worked out by lib.mjs from the sky's own picture; and the corner shade (URP's screen-space ambient occlusion by its own sums and the game's radius and strength, more looks a dot in place of its blur) from a picture of how far the land and its rocks are.
#ifndef ASHORE_BENCH_LIGHTING
#define ASHORE_BENCH_LIGHTING

struct Light
{
    half3 direction;
    half3 color;
    float distanceAttenuation;
    half shadowAttenuation;
    uint layerMask;
};

float4 _BenchSunWay, _BenchSunLight, _BenchSkyMean, _BenchShadowTo;
float4 _BenchHarmonics[9];
#define _MainLightPosition _BenchSunWay
#define _MainLightColor _BenchSunLight
float4x4 _BenchToShadow;
TEXTURE2D(_BenchShadow);
[[vk::binding(__COUNTER__ + 100)]] SamplerComparisonState sampler_BenchCompare;

#if defined(_SCREEN_SPACE_OCCLUSION)
struct AmbientOcclusionFactor { half indirectAmbientOcclusion, directAmbientOcclusion; };
TEXTURE2D(_BenchAway);
float4 _BenchCorners, _BenchForward, _BenchRight, _BenchUp;
static const int BenchLooks = 24;

float3 BenchSeenAt(float2 uv)
{
    float3 way = _BenchForward.xyz + (2.0 * uv.x - 1.0) * _BenchRight.xyz + (1.0 - 2.0 * uv.y) * _BenchUp.xyz;
    float away = SAMPLE_TEXTURE2D_LOD(_BenchAway, sampler_PointClamp, uv, 0).r;
    return normalize(way) * (away > 0.0 ? away : 1e5);
}

AmbientOcclusionFactor GetScreenSpaceAmbientOcclusion(float2 uv)
{
    AmbientOcclusionFactor f;
    f.indirectAmbientOcclusion = f.directAmbientOcclusion = 1.0;
    if (_BenchCorners.x <= 0.0) return f;
    float2 dot1 = 1.0 / _ScreenParams.xy;
    float3 p = BenchSeenAt(uv), across = BenchSeenAt(uv + float2(dot1.x, 0.0)) - p, across2 = p - BenchSeenAt(uv - float2(dot1.x, 0.0)), down = BenchSeenAt(uv + float2(0.0, dot1.y)) - p, down2 = p - BenchSeenAt(uv - float2(0.0, dot1.y));
    float3 n = normalize(cross(dot(down, down) < dot(down2, down2) ? down : down2, dot(across, across) < dot(across2, across2) ? across : across2));
    if (dot(n, p) > 0.0) n = -n;
    float deep = dot(p, _BenchForward.xyz), shut = 0.0, spun = frac(52.9829189 * frac(dot(uv * _ScreenParams.xy, float2(0.06711056, 0.00583715))));
    for (int k = 0; k < BenchLooks; k++)
    {
        float u = 2.0 * frac((k + spun) * 0.7548777) - 1.0, turn = 6.2831853 * frac((k + spun) * 0.5698403);
        float3 v = float3(sqrt(1.0 - u * u) * float2(cos(turn), sin(turn)), u) * sqrt((k + 1.0) / BenchLooks) * _BenchCorners.y;
        v = dot(v, n) < 0.0 ? -v : v;
        float4 at = mul(unity_MatrixVP, float4(p + v + _WorldSpaceCameraPos, 1.0));
        float2 on = at.xy / at.w * 0.5 + 0.5;
        if (any(abs(on - 0.5) > 0.5)) continue;
        float3 met = BenchSeenAt(on), to = met - p;
        if (abs(dot(p + v, _BenchForward.xyz) - dot(met, _BenchForward.xyz)) >= _BenchCorners.y) continue;
        shut += max(dot(to, n) - 0.004 * deep, 0.0) / (dot(to, to) + 1e-4);
    }
    f.indirectAmbientOcclusion = saturate(1.0 - pow(max(shut * _BenchCorners.y * _BenchCorners.x / BenchLooks, 0.0), 0.6));
    return f;
}
#endif

float _AlphaToMaskAvailable;

uint GetMeshRenderingLayer() { return 1u; }
float4 TransformWorldToShadowCoord(float3 p) { return float4(p, 1.0); }

Light GetMainLight()
{
    Light light;
    light.direction = _BenchSunWay.xyz;
    light.color = _BenchSunLight.rgb;
    light.distanceAttenuation = 1.0;
    light.shadowAttenuation = 1.0;
    light.layerMask = 1u;
    return light;
}

Light GetMainLight(float4 at)
{
    Light light = GetMainLight();
    float far = distance(at.xyz, _WorldSpaceCameraPos);
    if (far >= _BenchShadowTo.y) return light;
    float3 seen = mul(_BenchToShadow, at).xyz;
    float lit = 0.0;
    for (int y = -1; y <= 1; y++)
        for (int x = -1; x <= 1; x++) lit += _BenchShadow.SampleCmpLevelZero(sampler_BenchCompare, seen.xy + float2(x, y) * _BenchShadowTo.z, seen.z + _BenchShadowTo.w);
    light.shadowAttenuation = lerp(lit / 9.0, 1.0, smoothstep(_BenchShadowTo.x, _BenchShadowTo.y, far));
    return light;
}

half3 SampleSH(half3 n)
{
    float3 c = _BenchHarmonics[0].rgb + _BenchHarmonics[1].rgb * n.y + _BenchHarmonics[2].rgb * n.z + _BenchHarmonics[3].rgb * n.x;
    c += _BenchHarmonics[4].rgb * (n.x * n.y) + _BenchHarmonics[5].rgb * (n.y * n.z) + _BenchHarmonics[6].rgb * (3.0 * n.z * n.z - 1.0) + _BenchHarmonics[7].rgb * (n.x * n.z) + _BenchHarmonics[8].rgb * (n.x * n.x - n.y * n.y);
    return max(c, 0.0);
}

#if defined(DARK_PLACES) && !defined(BENCH_NO_LAMP_SHADOW)
#define USE_CLUSTER_LIGHT_LOOP 1
#define ADDITIONAL_LIGHT_CALCULATE_SHADOWS 1
#define URP_FP_DIRECTIONAL_LIGHTS_COUNT 0
struct ClusterIterator { int next; };
float4 _AdditionalLightsPosition[1];
float4x4 _BenchLampTo[6];
TEXTURE2D(_BenchLamp0);
TEXTURE2D(_BenchLamp1);
TEXTURE2D(_BenchLamp2);
TEXTURE2D(_BenchLamp3);
TEXTURE2D(_BenchLamp4);
TEXTURE2D(_BenchLamp5);

ClusterIterator ClusterInit(float2 uv, float3 p, int kind)
{
    ClusterIterator it;
    it.next = 0;
    return it;
}

bool ClusterNext(inout ClusterIterator it, out uint index)
{
    index = 0u;
    return it.next++ < 1;
}

float BenchLampLit(Texture2D map, int face, float3 p)
{
    float4 at = mul(_BenchLampTo[face], float4(p, 1.0));
    float lit = 0.0;
    for (int y = -1; y <= 1; y++)
        for (int x = -1; x <= 1; x++) lit += map.SampleCmpLevelZero(sampler_BenchCompare, at.xy / at.w * 0.5 + 0.5 + float2(x, y) * 0.0012, at.z / at.w * 1.03);
    return lit / 9.0;
}

half AdditionalLightRealtimeShadow(uint index, float3 p, half3 toward)
{
    float3 way = p - _AdditionalLightsPosition[0].xyz, a = abs(way);
    if (a.x >= a.y && a.x >= a.z) return way.x > 0.0 ? BenchLampLit(_BenchLamp0, 0, p) : BenchLampLit(_BenchLamp1, 1, p);
    if (a.y >= a.z) return way.y > 0.0 ? BenchLampLit(_BenchLamp2, 2, p) : BenchLampLit(_BenchLamp3, 3, p);
    return way.z > 0.0 ? BenchLampLit(_BenchLamp4, 4, p) : BenchLampLit(_BenchLamp5, 5, p);
}
#endif

#endif
