// A fire's six faces of shadow laid in one picture as Unity lays them (#1647, 397): what throws the village's shade seen from the fire, a face a tile, cut at the tile's edge.
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

float4x4 _FaceClip;
float4 _FaceTile, _FaceFrom;

struct Faced
{
    float4 positionCS : SV_POSITION;
    float4 at : TEXCOORD0;
};

Faced FireVert(float3 p : POSITION)
{
    Faced o;
    float3 off = p - _FaceFrom.xyz;
    o.positionCS = o.at = mul(_FaceClip, float4(p + off * (_FaceFrom.w / max(length(off), 1e-3)), 1.0));
    return o;
}

float4 FireFrag(Faced i) : SV_Target
{
    clip(_FaceTile.z - abs(i.at.xy / i.at.w - _FaceTile.xy));
    return 0.0;
}
