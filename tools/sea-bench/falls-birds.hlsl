// The sea bench's stand-in for the cliff birds' mesh, put after CliffBirds.shader's own pass: a corner as CliffBirds.Laid gives it, handed to the pass's own vertex shader.
Varyings BenchVert([[vk::location(0)]] float3 position : POSITION, [[vk::location(1)]] float3 normal : NORMAL, [[vk::location(2)]] float4 first : TEXCOORD0, [[vk::location(3)]] float4 second : TEXCOORD1)
{
    Attributes input;
    input.positionOS = float4(position, 1.0);
    input.normalOS = normal;
    input.corner = first.xy;
    input.ring = second;
    return Vert(input);
}
