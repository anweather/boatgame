// What every pass of CloudPass.shader stands on: the sky's own sums, the triangle over the whole picture, and the dots of the traced picture. Each pass includes it itself, after what it alone
// defines: a pass for the clouds marched several places at once (CLOUDS_TOGETHER) is compiled knowing which looks are whole (SkyLooks.hlsl), so what it never draws is not compiled in (#1647).
#ifndef BOAT_CLOUD_PASS_SHARED
#define BOAT_CLOUD_PASS_SHARED

#include "SkyCommon.hlsl"

struct Varyings
{
    float4 positionCS : SV_POSITION;
    float2 uv : TEXCOORD0;
};

Varyings Vert(uint id : SV_VertexID)
{
    Varyings o;
    o.positionCS = GetFullScreenTriangleVertexPosition(id);
    o.uv = GetFullScreenTriangleTexCoord(id);
    return o;
}

#include "CloudTraced.hlsl"

#endif
