// The sea bench's small lights by night (lights.mjs): a lamp's glow on its glass, and the lamps and fires far off as the points the game draws, round and soft as Flame.shader's _Round glow, bent by the world's curve and hidden by the seas before them. A corner's normal holds its light, its u and v its place on the round.
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "../../unity/Assets/Boat/Scripts/Air/Shaders/Air.hlsl"

struct Lit
{
    float4 positionCS : SV_POSITION;
    float3 light : TEXCOORD0;
    float2 at : TEXCOORD1;
};

Lit LightVert([[vk::location(0)]] float3 position : POSITION, [[vk::location(1)]] float3 light : NORMAL, [[vk::location(2)]] float2 at : TEXCOORD0)
{
    Lit o;
    o.positionCS = TransformWorldToHClip(EarthBent(position));
    o.light = light;
    o.at = at;
    return o;
}

static const float Thin = 0.0005;

float4 LightFrag(Lit i) : SV_Target
{
    float glow = saturate(1.0 - length(i.at));
    return float4(i.light * (2.2 * glow * glow / Thin), Thin);
}
