// The parts of URP's lighting the sea's pass calls, written small: the sun with no shadow cast on the open water, the sky's fill light from its nine numbers a colour, and the sky mirrored from the reflection probe, laid out by the bench as one picture of seven roughnesses side by side.
#ifndef SEA_BENCH_LIGHTING
#define SEA_BENCH_LIGHTING

struct Light
{
    half3 direction;
    half3 color;
    float distanceAttenuation;
    half shadowAttenuation;
    uint layerMask;
};

float4 _MainLightPosition;
half4 _MainLightColor;
half4 unity_SHAr, unity_SHAg, unity_SHAb, unity_SHBr, unity_SHBg, unity_SHBb, unity_SHC;
TEXTURE2D(_BenchProbe);
static const float BenchProbeLevels = 7.0, BenchProbeSide = 128.0;

float4 TransformWorldToShadowCoord(float3 positionWS) { return 0.0; }

Light GetMainLight()
{
    Light light;
    light.direction = _MainLightPosition.xyz;
    light.color = _MainLightColor.rgb;
    light.distanceAttenuation = 1.0;
    light.shadowAttenuation = 1.0;
    light.layerMask = 1u;
    return light;
}

Light GetMainLight(float4 shadowCoord) { return GetMainLight(); }

half3 SampleSH(half3 n)
{
    float4 a = float4(n, 1.0), b = n.xyzz * n.yzzx;
    float c = n.x * n.x - n.y * n.y;
    float3 l = float3(dot(unity_SHAr, a), dot(unity_SHAg, a), dot(unity_SHAb, a)) + float3(dot(unity_SHBr, b), dot(unity_SHBg, b), dot(unity_SHBb, b)) + unity_SHC.rgb * c;
    return max(l, 0.0);
}

float2 BenchProbeAt(float3 way)
{
    way /= abs(way.x) + abs(way.y) + abs(way.z);
    float2 at = way.y >= 0.0 ? way.xz : (1.0 - abs(way.zx)) * float2(way.x >= 0.0 ? 1.0 : -1.0, way.z >= 0.0 ? 1.0 : -1.0);
    return at * 0.5 + 0.5;
}

float3 BenchProbeLevel(float2 at, float level)
{
    float2 inside = clamp(at, 0.5 / BenchProbeSide, 1.0 - 0.5 / BenchProbeSide);
    return SAMPLE_TEXTURE2D_LOD(_BenchProbe, sampler_LinearClamp, float2((inside.x + level) / BenchProbeLevels, inside.y), 0).rgb;
}

half3 GlossyEnvironmentReflection(half3 reflectVector, float3 positionWS, half perceptualRoughness, half occlusion, float2 normalizedScreenSpaceUV)
{
    float level = clamp(perceptualRoughness * (1.7 - 0.7 * perceptualRoughness) * 6.0, 0.0, BenchProbeLevels - 1.0);
    float under = min(floor(level), BenchProbeLevels - 2.0);
    float2 at = BenchProbeAt(reflectVector);
    return lerp(BenchProbeLevel(at, under), BenchProbeLevel(at, under + 1.0), level - under) * occlusion;
}

#endif
