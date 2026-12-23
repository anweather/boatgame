// The parts of URP's lighting the land's, the grass's and the trees' passes call, written small: the sun with its shadow map (one map round the eye, faded out where the game's shadows end) and the sky's light from three colours, from above, level and below.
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

float4 _BenchSunWay, _BenchSunLight, _BenchSkyMean, _BenchSkyRise, _BenchSkyBend, _BenchShadowTo;
float4x4 _BenchToShadow;
TEXTURE2D(_BenchShadow);
[[vk::binding(__COUNTER__ + 100)]] SamplerComparisonState sampler_BenchCompare;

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
    return max(_BenchSkyMean.rgb + _BenchSkyRise.rgb * n.y + _BenchSkyBend.rgb * (1.5 * n.y * n.y - 0.5), 0.0);
}

#endif
