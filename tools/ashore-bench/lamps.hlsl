// A great city's lamps after dark in the ashore bench (#1790): what stands and the paving drawn once more with the light of the few lamps nearest the eye laid over them, summed as Unity's point lights are (its falling off, held as LampHeld holds it), and what burns itself, panes and flames, added as the game's own window shader adds it.
#define AIR_LOOKS
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Air.hlsl"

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

float4 LampFrag(LampLit i, bool front : SV_IsFrontFace) : SV_Target
{
    float3 n = normalize(i.normal);
    float sum = 0.0;
    for (int k = 0; k < 4; k++)
    {
        float3 to = _BenchLamps[k].xyz - i.at;
        float away = max(dot(to, to), 0.01), r = away / max(_BenchLamps[k].w * _BenchLamps[k].w, 1e-3), edge = saturate(1.0 - r * r);
        float strong = _BenchLampLight.w * edge * edge / away, over = strong / 1.2;
        sum += strong * pow(1.0 + pow(min(over, 100.0), 4.0), -0.22) * saturate(dot(n, to) / sqrt(away));
    }
    return float4(i.colour.rgb * _BenchLampLight.rgb * sum * AirSeenAt(i.at), 1.0);
}

float4 LampGlowFrag(LampLit i) : SV_Target { return float4(i.colour.rgb * AirSeenAt(i.at), 1.0); }
