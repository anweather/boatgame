// The sea bench's hands on the shaders under the water (--depth): the ball of water round the eye (Underwater.shader) and the sheet at the line (Waterline.shader) given a whole screen's corners in place of Unity's meshes, and Reef.shader given the bench's packed corners; which of them this file is comes from what is defined (BENCH_BALL, BENCH_LINE, BENCH_REEF).
#if defined(BENCH_REEF)
struct BenchCorner
{
    [[vk::location(0)]] float3 position : POSITION;
    [[vk::location(1)]] float3 normal : NORMAL;
    [[vk::location(2)]] float2 more : TEXCOORD0;
};

Varyings BenchVert(BenchCorner i)
{
    Attributes a;
    float3 own = float3(floor(i.more.x / 65536.0), floor(fmod(i.more.x, 65536.0) / 256.0), fmod(i.more.x, 256.0)) / 255.0;
    a.positionOS = float4(i.position, 1.0);
    a.normalOS = i.normal;
    a.color = half4(own * own, 1.0);
    a.uv = float2(floor(i.more.y) / 100.0, frac(i.more.y) * 7.0);
    return Vert(a);
}
#else
float3 BenchToward(float2 corner)
{
    float3 right = unity_MatrixV[0].xyz, up = unity_MatrixV[1].xyz, ahead = -unity_MatrixV[2].xyz;
    return ahead + right * corner.x / glstate_matrix_projection[0][0] + up * corner.y / glstate_matrix_projection[1][1];
}

Varyings BenchVert(uint id : SV_VertexID)
{
    float2 corner = float2((id << 1) & 2, id & 2) * 2.0 - 1.0;
    Varyings o;
    o.positionCS = float4(corner, 0.5, 1.0);
#if defined(BENCH_LINE)
    o.world = _WorldSpaceCameraPos + BenchToward(corner) * 0.08;
    o.uv = float2(corner.x, -corner.y) / 1.15 * 0.5 + 0.5;
#else
    o.dir = BenchToward(corner);
#endif
    return o;
}
#endif
