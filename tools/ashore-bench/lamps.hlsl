// A great city's painted stuffs (its flint, straw, oak: KitGrain and KitPaintings, each a picture laid by its own places) and its lamps after dark in the ashore bench (#1790): what stands and the paving drawn once more with the light of the few lamps nearest the eye laid over them, summed as Unity's point lights are (its falling off, held as LampHeld holds it), and what burns itself, panes and flames, added as the game's own window shader adds it.
#define AIR_LOOKS
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Air.hlsl"
#include "GreatShadow.hlsl"
#include "../../unity/Assets/Boat/Scripts/City/Game/Shaders/PaneLight.hlsl"

StructuredBuffer<float4x4> _Trees;
float4 _BenchLamps[4];
float4 _BenchLampLight, _BenchLampOn;

struct LampLit
{
    float4 positionCS : SV_POSITION;
    float3 at : TEXCOORD0;
    float3 normal : TEXCOORD1;
    float4 colour : TEXCOORD2;
};

LampLit Placed(float3 at, float3 normal, float4 colour, float nearer)
{
    LampLit o;
    o.at = at;
    o.normal = normal;
    o.colour = colour;
    o.positionCS = TransformWorldToHClip(WorldBent(at));
    o.positionCS.z *= nearer;
    return o;
}

LampLit LampThingVert(float3 p : POSITION, float3 n : NORMAL, float4 c : COLOR, uint id : SV_InstanceID)
{
    return Placed(mul(_Trees[id], float4(p, 1.0)).xyz, mul((float3x3)_Trees[id], n), c, 1.0002);
}

LampLit LampPavingVert(float3 p : POSITION, float3 n : NORMAL) { return Placed(p, n, _BenchLampOn, 1.0002); }

LampLit LampGlowVert(float3 p : POSITION, float3 n : NORMAL, float4 c : COLOR) { return Placed(p, n, c, 1.001); }

float3 LampsAt(float3 at, float3 n)
{
    float sum = 0.0;
    for (int k = 0; k < 4; k++)
    {
        float3 to = _BenchLamps[k].xyz - at;
        float away = max(dot(to, to), 0.01), r = away / max(_BenchLamps[k].w * _BenchLamps[k].w, 1e-3), edge = saturate(1.0 - r * r);
        float strong = _BenchLampLight.w * edge * edge / away, over = strong / 1.2;
        sum += strong * pow(1.0 + pow(min(over, 100.0), 4.0), -0.22) * saturate(dot(n, to) / sqrt(away));
    }
    return _BenchLampLight.rgb * sum;
}

float4 LampFrag(LampLit i, bool front : SV_IsFrontFace) : SV_Target
{
    return float4(i.colour.rgb * LampsAt(i.at, normalize(i.normal)) * AirSeenAt(i.at), 1.0);
}

float4 LampGlowFrag(LampLit i) : SV_Target
{
    float pane = PaneLight(i.at, i.normal, saturate(i.colour.a));
    return float4(i.colour.rgb * AirSeenAt(i.at) * (i.colour.a < 0.0 ? 1.0 : pane), 1.0);
}

TEXTURE2D(_StuffMap);
SamplerState sampler_BenchRepeat;
float3 _LightDirection;

struct StuffSeen
{
    float4 positionCS : SV_POSITION;
    float3 at : TEXCOORD0;
    float3 normal : TEXCOORD1;
    float2 uv : TEXCOORD2;
};

StuffSeen StuffVert(float3 p : POSITION, float3 n : NORMAL, float2 uv : TEXCOORD0)
{
    StuffSeen o;
    o.at = p;
    o.normal = n;
    o.uv = uv;
    o.positionCS = TransformWorldToHClip(WorldBent(p));
    return o;
}

float4 StuffShadowVert(float3 p : POSITION, float3 n : NORMAL, float2 uv : TEXCOORD0) : SV_POSITION
{
    return TransformWorldToHClip(p - n * 0.02);
}

float4 StuffShadowFrag() : SV_Target { return 0.0; }

float4 StuffFrag(StuffSeen i) : SV_Target
{
    float3 n = normalize(i.normal), paint = _StuffMap.Sample(sampler_BenchRepeat, i.uv).rgb;
    Light light = GetMainLight(TransformWorldToShadowCoord(i.at));
    float3 lit = light.color * (saturate(dot(n, light.direction)) * light.shadowAttenuation * GreatShadow(i.at)) + SampleSH(n);
    return float4(Aired(paint * lit, i.at) + paint * LampsAt(i.at, n) * AirSeenAt(i.at), 1.0);
}
