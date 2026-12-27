// The sea bench's stand-in for an island's run-off (#1748), put after RunOff.shader's own pass: a corner as RunOffStep gives it to the graphics card, handed to the pass's own vertex shader.
Varyings BenchVert([[vk::location(0)]] float3 position : POSITION, [[vk::location(1)]] float3 way : NORMAL, [[vk::location(2)]] float4 corner : TEXCOORD0, [[vk::location(3)]] float4 more : TEXCOORD1)
{
    Attributes input;
    input.positionOS = float4(position, 1.0);
    input.way = way;
    input.corner = corner;
    input.more = more;
    return Vert(input);
}
