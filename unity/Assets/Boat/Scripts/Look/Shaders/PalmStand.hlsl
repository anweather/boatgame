// The palms drawn many at a time (F49, PalmStand.cs, PalmStand.shader): every palm of a level in one draw a part (trunk or fronds), each instance's place, shape and dither band read from _PalmPlaces (the band and the shape in its bottom row), set as the object's matrices before URP's Lit passes run, and its corners pulled from the level's shapes (_PalmVerts by _PalmIndices, the shape's run in _PalmRanges); a corner past its shape's run is put out of the view, so shapes of different sizes share one draw.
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
StructuredBuffer<PalmCorner> _PalmVerts;
StructuredBuffer<uint> _PalmIndices;
StructuredBuffer<uint2> _PalmRanges;

static uint palmInstance;
static float2 palmBand;
static uint palmShape;

struct PalmInput
{
    uint vertexID : SV_VertexID;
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
    palmShape = (uint)(m._m32 + 0.5);
    m._m30_m31_m32_m33 = float4(0.0, 0.0, 0.0, 1.0);
    unity_ObjectToWorld = m;
    unity_WorldToObject = PalmInverse(m);
}

void PalmBegin(uint instanceID)
{
    palmInstance = instanceID;
    PalmSetup();
}

bool PalmPulled(uint vertexID, out PalmCorner c)
{
    uint2 run = _PalmRanges[palmShape];
    c = (PalmCorner)0;
    if (vertexID >= run.y) return false;
    c = _PalmVerts[_PalmIndices[run.x + vertexID]];
    return true;
}

float4 PalmOut(float4 positionCS, bool kept)
{
    return kept ? positionCS : float4(0.0, 0.0, -2.0, 1.0);
}

#endif
