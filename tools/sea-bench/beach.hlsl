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
#include "../../unity/Assets/Boat/Scripts/World/Shaders/FireLight.hlsl"

float4x4 _BenchCastClip;
float4 _BenchCastMoved;
float4 _BenchGrownMoved;
float4 _BenchCentre;

#if defined(BENCH_SMOKE)
TEXTURE2D(_BenchUnder);
float4 _BenchSmoke;

struct SmokeSeen
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    float2 uv : TEXCOORD1;
};

SmokeSeen SmokeVert(BenchCorner i, uint k : SV_VertexID)
{
    static const float2 square[4] = { float2(-1, 0), float2(1, 0), float2(-1, 1), float2(1, 1) };
    float2 at = square[k == 0 ? 0 : k == 1 ? 1 : k > 300 ? (k % 401 == 0 ? 2 : 3) : 1];
    SmokeSeen o;
    float3 away = normalize(float3(_BenchSmoke.x - _WorldSpaceCameraPos.x, 0.0, _BenchSmoke.z - _WorldSpaceCameraPos.z));
    o.positionWS = _BenchSmoke.xyz + float3(away.z, 0.0, -away.x) * at.x * 60.0 + float3(0.0, at.y * _BenchSmoke.w * 1.1, 0.0);
    o.uv = at;
    o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
    return o;
}
#endif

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

float BenchNoise(float3 p)
{
    float3 c = floor(p), f = p - c;
    f = f * f * (3.0 - 2.0 * f);
    float n = 0.0;
    for (int k = 0; k < 8; k++)
    {
        float3 o = float3(k & 1, (k >> 1) & 1, k >> 2), w = lerp(1.0 - f, f, o);
        n += frac(sin(dot(c + o, float3(127.1, 311.7, 74.7))) * 43758.5453) * w.x * w.y * w.z;
    }
    return n;
}

float4 BenchFrag(GrownSeen i) : SV_Target
{
    float3 own = float3(floor(i.more.x / 65536.0), floor(fmod(i.more.x, 65536.0) / 256.0), fmod(i.more.x, 256.0)) / 255.0;
    own *= own;
    float3 p = i.positionWS, n = normalize(i.normalWS), v = normalize(_WorldSpaceCameraPos - p);
    if (dot(n, v) < 0.0) n = -n;
    if (i.more.y > 2.5)
    {
        float3 q = p - _BenchCentre.xyz;
        float2 fine = saturate(1.2 - float2(6.0, 61.0) * length(fwidth(q)));
        own *= 0.72 + 0.34 * lerp(0.5, BenchNoise(q * 6.0), fine.x) + 0.22 * lerp(0.5, BenchNoise(q * float3(23.0, 61.0, 23.0)), fine.y);
    }
    Light light = GetMainLight(TransformWorldToShadowCoord(p + n * 0.05));
    float facing = dot(n, light.direction);
    float3 sun = light.color * light.shadowAttenuation * CloudShadow(p.xz);
    float3 color = i.more.y < 1.5 ? own * (SampleSH(normalize(n + float3(0.0, 0.6, 0.0))) + sun * (0.2 + 0.8 * saturate(facing)) + sun * saturate(-facing) * 0.4 * float3(1.2, 1.35, 0.5))
        : own * (SampleSH(n) + sun * saturate(facing));
    color += own * FireLightOn(p, n, 0.25, 0.0);
    return float4(AiredToward(color, p), 1.0);
}

#if defined(BENCH_SMOKE)
float4 SmokeFrag(SmokeSeen i) : SV_Target
{
    float up = i.uv.y, drift = 0.62 * up * up, wide = 0.05 + 0.2 * up;
    float2 q = float2(i.uv.x * 60.0, up * 154.0);
    float torn = BenchNoise(float3(q * 0.09, 1.0)) * 0.6 + BenchNoise(float3(q * 0.27, 7.0)) * 0.4;
    float across = (i.uv.x - drift - (torn - 0.5) * 0.25 * up) / wide;
    float thick = saturate(exp(-across * across * 1.6) * (0.35 + torn) * (1.0 - smoothstep(0.55, 1.0, up)) * lerp(1.0, 0.62, up));
    float3 smoke = SampleSH(float3(0.0, 1.0, 0.0)) * 0.55 + GetMainLight().color * 0.16;
    smoke = lerp(smoke, AiredToward(smoke, i.positionWS), 0.5);
    float3 under = _BenchUnder.Load(int3(i.positionCS.xy, 0)).rgb;
    return float4(lerp(under, smoke, saturate(thick * 1.5) * 0.9), 1.0);
}
#endif
#endif
