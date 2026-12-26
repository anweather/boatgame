// The sea bench's stand-ins near the eye: the raft (boxes at her size, laid on the sea) and the home island's ground, lit by the sky and the sun or moon alone; and what the raft, an oar and a swimmer take up of the water seen from above (Wake.shader's Body pass, whose meshes are the running game's), stepped back along the raft's way.
#define AIR_LOOKS
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "../../unity/Assets/Boat/Scripts/Air/Shaders/Air.hlsl"
#include "../../unity/Assets/Boat/Scripts/Sea/Shaders/WakeLaid.hlsl"

struct BenchNear
{
    float4 positionCS : SV_POSITION;
    float3 normal : TEXCOORD0;
    float high : TEXCOORD1;
    float3 at : TEXCOORD2;
};

BenchNear Placed([[vk::location(0)]] float3 position : POSITION, [[vk::location(1)]] float3 normal : NORMAL, [[vk::location(2)]] float2 uv : TEXCOORD0)
{
    BenchNear o;
    o.positionCS = TransformWorldToHClip(position);
    o.normal = normal;
    o.high = position.y;
    o.at = position;
    return o;
}

float _BenchGround;
float _SeaUnder;

float4 Lit(BenchNear i) : SV_Target
{
    Light light = GetMainLight();
    float3 n = normalize(i.normal);
    float3 made = _BenchGround > 0.5 ? lerp(float3(0.5, 0.42, 0.28), float3(0.08, 0.12, 0.05), smoothstep(1.5, 4.0, i.high)) : float3(0.23, 0.16, 0.1);
    float3 lit = made * (SampleSH(n) + light.color * saturate(dot(n, light.direction)));
    return float4(_SeaUnder > 0.5 ? AiredToward(lit, i.at) : lit, 1.0);
}

struct BenchWhole
{
    float4 positionCS : SV_POSITION;
    float2 uv : TEXCOORD0;
};

float4 _WakeRect;
float4 _BenchBoat;
float4 _BenchBoatWay;
float _BenchStep;
float4 _BenchHull;

float Within(float2 off, float2 half2)
{
    float2 e = (half2 - abs(off)) / 0.125 + 0.5;
    return saturate(min(e.x, e.y));
}

float4 Bodies(BenchWhole i) : SV_Target
{
    float2 world = _WakeRect.xy + i.uv / _WakeRect.z;
    float back = _BenchBoatWay.z - _BenchStep;
    float2 d = world - (_BenchBoat.xy - _BenchBoat.zw * _BenchBoatWay.x * back);
    float2 local = float2(d.x * _BenchBoat.w - d.y * _BenchBoat.z, dot(d, _BenchBoat.zw));
    float narrow = 1.0 - _BenchHull.z * pow(saturate(abs(local.y) / _BenchHull.y * 1.05), 3.0);
    float hull = Within(local, float2(_BenchHull.x * narrow, _BenchHull.y)) * (0.92 + 0.08 * sin(_BenchStep * 0.09));
    float4 seen = float4(hull, 0.0, hull * _BenchBoatWay.y * WakeLaid(local.x, dot(world, _BenchBoat.zw), _BenchHull.x), 0.0);
    [branch] if (_BenchBoatWay.w > 0.5)
    {
        float turn = frac(_BenchStep / 132.0) * 6.2831853;
        float under = saturate(sin(turn) * 3.0);
        [unroll] for (int side = -1; side <= 1; side += 2)
        {
            float blade = Within(local - float2(side * 2.6, 0.9 + 0.8 * cos(turn)), float2(0.35, 0.09)) * under;
            seen = max(seen, float4(blade * 0.3, 0.0, 0.0, blade));
        }
    }
    return seen;
}
