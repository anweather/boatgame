// The parts of URP's lighting the land's, the grass's and the trees' passes call, written small: the sun with its shadow map (one map round the eye, faded out where the game's shadows end) and the sky's light from the nine numbers a colour the game gathers from its sky (SkyAmbient.cs), worked out by lib.mjs from the sky's own picture.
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

#endif
