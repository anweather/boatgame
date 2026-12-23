// The sea bench's stand-in for Unity's particle meshes, put after Spray.shader's own pass: a corner laid by Inputs/SprayLaid.cs, its place, its speck's alpha, own number and age, and its place on the speck, handed to the pass's own vertex shader as Unity's streams would be.
Varyings BenchVert([[vk::location(0)]] float3 position : POSITION, [[vk::location(1)]] float3 speck : NORMAL, [[vk::location(2)]] float2 uv : TEXCOORD0)
{
    Attributes input;
    input.positionOS = float4(position, 1.0);
    input.color = half4(1.0, 1.0, 1.0, speck.x);
    input.uv = float4(uv, speck.yz);
    input.centerAndSize = 0.0;
    return Vert(input);
}
