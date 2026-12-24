// The hollow's houses in plain colours, a stand-in for the kit's paint: lit by the game's own dark (Air/Shaders/DarkPlaces.hlsl), corner by corner, and what glows glowing.
#define DARK_PLACES
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "DarkPlaces.hlsl"

struct Corner
{
    float4 at : POSITION;
    float4 look : COLOR;
    float4 way : TEXCOORD0;
    DARK_CORNER
};

struct Seen
{
    float4 positionCS : SV_POSITION;
    float3 at : TEXCOORD0;
    float3 way : TEXCOORD1;
    half4 look : TEXCOORD2;
    half4 light : TEXCOORD3;
    half4 from : TEXCOORD4;
};

Seen TownVert(Corner v)
{
    Seen o;
    o.at = v.at.xyz;
    o.way = v.way.xyz * 2.0 - 1.0;
    o.look = v.look;
    o.positionCS = TransformWorldToHClip(o.at);
    DarkLaid(v.darkFirst, v.darkSecond, v.darkWay, v.darkThrown, _MainLightColor.rgb, o.light, o.from);
    return o;
}

half4 TownFrag(Seen i) : SV_Target
{
    float3 n = normalize(i.way);
    if (dot(n, _WorldSpaceCameraPos - i.at) < 0.0) n = -n;
    DarkHere dark = DarkOf(i.light, i.from, i.at, normalize(i.way), n, _MainLightColor.rgb, 0.0);
    half3 lit = _MainLightColor.rgb * (saturate(dot(n, _MainLightPosition.xyz)) * dark.sun) + SampleSH(n) * dark.sky + dark.lamps;
    half3 colour = i.look.rgb * (lit + i.look.a * 1.5);
    return half4(DarkAired(colour, Aired(colour, i.at), i.at, dark.sky), 1.0);
}
