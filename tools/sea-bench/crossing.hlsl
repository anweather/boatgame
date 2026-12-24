// The sea bench's stand-ins for what a crossing meets: the shapes of the six half way in their looks' plain colours, lit by the sky and the sun, and the far island a sign stands over, bent and thinned by the game's own air. A corner's u holds its colour packed, its v 1 when it is far land.
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "../../unity/Assets/Boat/Scripts/Air/Shaders/Air.hlsl"

struct Met
{
    float4 positionCS : SV_POSITION;
    float3 normal : TEXCOORD0;
    float3 world : TEXCOORD1;
    float4 colour : TEXCOORD2;
};

Met MetVert([[vk::location(0)]] float3 position : POSITION, [[vk::location(1)]] float3 normal : NORMAL, [[vk::location(2)]] float2 uv : TEXCOORD0)
{
    Met o;
    float packed = uv.x;
    o.colour = float4(fmod(packed, 256.0), fmod(floor(packed / 256.0), 256.0), floor(packed / 65536.0), 0.0) / 255.0;
    o.colour.a = uv.y;
    o.colour.rgb *= o.colour.rgb;
    o.world = position;
    o.positionCS = TransformWorldToHClip(uv.y > 0.5 ? EarthBent(position) : position);
    o.normal = normal;
    return o;
}

float4 MetFrag(Met i) : SV_Target
{
    Light light = GetMainLight();
    float3 n = normalize(i.normal);
    float3 lit = i.colour.rgb * (SampleSH(n) + light.color * saturate(dot(n, light.direction)));
    [branch] if (i.colour.a > 0.5)
    {
        clip(i.world.y);
        lit = AiredToward(DulledFar(lit, i.world, 1.0), i.world);
    }
    return float4(lit, 1.0);
}
