// The palms drawn many at a time (F49, PalmStand.cs, PalmStand.shader): every palm of a level and shape in one draw a part (trunk or fronds), the shape's own mesh, each instance's place and dither band read from _PalmPlaces (the band in its bottom row), set as the object's matrices before URP's Lit passes run.
#ifndef BOAT_PALM_STAND
#define BOAT_PALM_STAND

#include "StandIn.hlsl"

struct PalmCorner
{
    float3 position;
    float3 normal;
    float2 uv;
    float4 sway;
    float4 crown;
};

StructuredBuffer<float4x4> _PalmPlaces;
int _PalmFirst;

static uint palmInstance;
static float2 palmBand;

struct PalmInput
{
    float3 position : POSITION;
    float3 normal : NORMAL;
    float2 uv : TEXCOORD0;
    float4 sway : TEXCOORD3;
    float4 crown : TEXCOORD4;
    uint instanceID : SV_InstanceID;
};

float4x4 PalmInverse(float4x4 m)
{
    float3x3 r;
    r[0] = m[1].yzx * m[2].zxy - m[1].zxy * m[2].yzx;
    r[1] = m[0].zxy * m[2].yzx - m[0].yzx * m[2].zxy;
    r[2] = m[0].yzx * m[1].zxy - m[0].zxy * m[1].yzx;
    float det = dot(m[0].xyz, r[0]);
    r = transpose(r) * rcp(det);
    float3 t = mul(r, -m._14_24_34);
    float4x4 i;
    i._11_21_31_41 = float4(r._11_21_31, 0.0);
    i._12_22_32_42 = float4(r._12_22_32, 0.0);
    i._13_23_33_43 = float4(r._13_23_33, 0.0);
    i._14_24_34_44 = float4(t, 1.0);
    return i;
}

void PalmSetup()
{
    float4x4 m = _PalmPlaces[palmInstance];
    palmBand = StandInBand(m);
    m._m30_m31_m32_m33 = float4(0.0, 0.0, 0.0, 1.0);
    unity_ObjectToWorld = m;
    unity_WorldToObject = PalmInverse(m);
}

void PalmBegin(uint instanceID)
{
    palmInstance = instanceID + (uint)_PalmFirst;
    PalmSetup();
}

PalmCorner PalmPulled(PalmInput p)
{
    PalmCorner c;
    c.position = p.position;
    c.normal = p.normal;
    c.uv = p.uv;
    c.sway = p.sway;
    c.crown = p.crown;
    return c;
}

#endif
