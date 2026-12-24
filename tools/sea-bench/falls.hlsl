// The sea bench's stand-in for the falls' meshes (#1707), put after FallingWater.shader's own pass: a corner as FallingWaterStep gives it to the graphics card, handed to the pass's own vertex shader.
Varyings BenchVert([[vk::location(0)]] float3 position : POSITION, [[vk::location(1)]] float3 run : NORMAL, [[vk::location(2)]] float4 along : TEXCOORD0, [[vk::location(3)]] float4 own : TEXCOORD1)
{
    Attributes input;
    input.positionOS = float4(position, 1.0);
    input.run = run;
    input.along = along;
    input.own = own;
    return Vert(input);
}
