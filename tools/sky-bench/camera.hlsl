// The sky bench's vertex shader: one triangle over the whole picture, each corner's view direction from the camera the push constants give (right and up scaled by the half-view's tangents).
struct BenchCamera
{
    float4 right;
    float4 up;
    float4 forward;
};

[[vk::push_constant]] BenchCamera benchCamera;

struct BenchVaryings
{
    float4 positionCS : SV_POSITION;
    float3 direction : TEXCOORD0;
};

BenchVaryings BenchVert(uint id : SV_VertexID)
{
    float2 corner = float2((id << 1) & 2, id & 2);
    float2 ndc = corner * 2.0 - 1.0;
    BenchVaryings o;
    o.positionCS = float4(ndc, 0.5, 1.0);
    o.direction = benchCamera.forward.xyz + ndc.x * benchCamera.right.xyz * benchCamera.right.w - ndc.y * benchCamera.up.xyz * benchCamera.up.w;
    return o;
}
