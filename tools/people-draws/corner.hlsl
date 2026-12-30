// One corner of the crowd's mesh asked of the crowd's own shader (#607, shader.mjs): CrowdPerson.hlsl as it stands, its corner read from a picture in place of the card's own reading, and where it comes to in the world, or which way it faces, given as a colour.
#define TEXTURE2D(name) Texture2D<float4> name
#define TEXTURE2D_ARRAY(name) Texture2DArray<float4> name
#define LOAD_TEXTURE2D(name, at) name.Load(int3(at, 0))
#define LOAD_TEXTURE2D_ARRAY(name, at, page) name.Load(int4(at, page, 0))
float3 _WorldSpaceCameraPos;
float4 unity_FogColor;
float3 TransformObjectToWorld(float3 p) { return p; }
float3 TransformWorldToObject(float3 p) { return p; }
#include "CrowdPerson.hlsl"

Texture2D<float4> _Corners;
Texture2D<float4> _Faces;
int _Ways;

float4 Asked(float4 pixel : SV_Position) : SV_Target0
{
    int2 px = int2(pixel.xy);
    int v = px.y * 512 + px.x;
    int3 at = int3(v % 512 * 4, v / 512, 0);
    float4 a = _Corners.Load(at), b = _Corners.Load(at + int3(1, 0, 0)), c = _Corners.Load(at + int3(2, 0, 0)), d = _Corners.Load(at + int3(3, 0, 0));
    CrowdAttributes p;
    p.positionOS = float4(a.xyz, 1.0);
    p.normalOS = float3(a.w, b.xy);
    p.square = b.zw;
    p.bones = c;
    p.seated = d;
#ifdef CROWD_FACE
    p.lids = _Faces.Load(at);
    p.opens = _Faces.Load(at + int3(1, 0, 0));
    p.rounds = _Faces.Load(at + int3(2, 0, 0));
#endif
    float2 colour;
    CrowdStood(p, colour);
    return _Ways != 0 ? float4(p.normalOS, colour.y) : float4(p.positionOS.xyz, colour.x);
}
