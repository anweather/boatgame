// What the castle bench draws in place of the game's own: the island's bare ground in the colours CastleIsleGround gives it, lit as a plain thing with the lamps, and its waters as a dark mirror of the sky. Judge nothing by them.
#include "../ashore-bench/around.hlsl"

struct Wet
{
    float4 positionCS : SV_POSITION;
    float3 at : TEXCOORD0;
};

float4 GroundFrag(Thing i) : SV_Target
{
    float3 n = normalize(i.normal);
    Light light = GetMainLight(TransformWorldToShadowCoord(i.at));
    float3 lit = light.color * (saturate(dot(n, light.direction)) * light.shadowAttenuation) + SampleSH(n);
    for (uint k = 0u; k < 6u; k++)
    {
        Light lamp = GetAdditionalLight(k, i.at);
        lit += lamp.color * (lamp.distanceAttenuation * saturate(dot(n, lamp.direction)));
    }
    return float4(Aired(i.colour.rgb * lit, i.at), 1.0);
}

Wet WetVert(float3 p : POSITION, float3 n : NORMAL, float2 uv : TEXCOORD0, float4 c : COLOR)
{
    Wet o;
    o.at = TransformObjectToWorld(p);
    o.positionCS = TransformWorldToHClip(WorldBent(o.at));
    return o;
}

float4 WetFrag(Wet i) : SV_Target
{
    float3 view = normalize(i.at - _WorldSpaceCameraPos), up = float3(view.x, max(abs(view.y), 0.02), view.z);
    float edge = 0.06 + 0.8 * pow(1.0 - abs(view.y), 4.0);
    return float4(Aired(lerp(float3(0.05, 0.05, 0.035) * SampleSH(float3(0.0, 1.0, 0.0)), SkyToward(normalize(up)), edge), i.at), 1.0);
}
