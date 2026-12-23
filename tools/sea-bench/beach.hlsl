// The sea bench's hands on the game's own beach shaders (--beach): Land.shader's pass (the ground, its rocks and the soft sand's square) and Footprint.shader's given the bench's plain vertices, its shadow map, and a plain shader for what grows and floats there (palms, vines, wrack, the raft), lit by the same sun, sky, shadows and air; which of them this file is comes from what is defined (BENCH_LAND, BENCH_PRINTS, BENCH_GROWN, BENCH_CAST).
struct BenchCorner
{
    [[vk::location(0)]] float3 position : POSITION;
    [[vk::location(1)]] float3 normal : NORMAL;
    [[vk::location(2)]] float2 more : TEXCOORD0;
};

#if defined(BENCH_LAND)
Varyings BenchVert(BenchCorner i)
{
    Attributes a;
    a.positionOS = float4(i.position, 1.0);
    a.normalOS = i.normal;
    a.color = half4(i.more, 0.0, 1.0);
    a.made = a.over = a.lichen = 0.0;
    return Vert(a);
}
#elif defined(BENCH_PRINTS)
TEXTURE2D(_BenchUnder);

Varyings BenchVert(BenchCorner i)
{
    Attributes a;
    a.positionOS = float4(i.position, 1.0);
    a.uv = i.more;
    a.times = float2(0.0, -1.0);
    a.color = 1.0;
    return Vert(a);
}

half4 BenchFrag(Varyings i) : SV_Target
{
    return half4(Frag(i).rgb * _BenchUnder.Load(int3(i.positionCS.xy, 0)).rgb, 1.0);
}
#else
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "../../unity/Assets/Boat/Scripts/Air/Shaders/CloudShadow.hlsl"
#include "../../unity/Assets/Boat/Scripts/Air/Shaders/Air.hlsl"

float4x4 _BenchCastClip;
float4 _BenchCastMoved;
float4 _BenchGrownMoved;

struct GrownSeen
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    float3 normalWS : TEXCOORD1;
    nointerpolation float2 more : TEXCOORD2;
};

float4 CastVert(BenchCorner i) : SV_POSITION
{
    return mul(_BenchCastClip, float4(i.position + _BenchCastMoved.xyz, 1.0));
}

void CastFrag()
{
}

GrownSeen BenchVert(BenchCorner i)
{
    GrownSeen o;
    o.positionWS = i.position + _BenchGrownMoved.xyz;
    o.normalWS = i.normal;
    o.more = i.more;
    o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
    return o;
}

float4 BenchFrag(GrownSeen i) : SV_Target
{
    float3 own = float3(floor(i.more.x / 65536.0), floor(fmod(i.more.x, 65536.0) / 256.0), fmod(i.more.x, 256.0)) / 255.0;
    own *= own;
    float3 p = i.positionWS, n = normalize(i.normalWS), v = normalize(_WorldSpaceCameraPos - p);
    if (dot(n, v) < 0.0) n = -n;
    Light light = GetMainLight(TransformWorldToShadowCoord(p + n * 0.05));
    float facing = dot(n, light.direction);
    float3 sun = light.color * light.shadowAttenuation * CloudShadow(p.xz);
    float3 color = i.more.y < 1.5 ? own * (SampleSH(normalize(n + float3(0.0, 0.6, 0.0))) + sun * (0.2 + 0.8 * saturate(facing)) + sun * saturate(-facing) * 0.4 * float3(1.2, 1.35, 0.5))
        : own * (SampleSH(n) + sun * saturate(facing));
    return float4(AiredToward(color, p), 1.0);
}
#endif
