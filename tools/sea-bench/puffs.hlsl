// The sea bench's stand-in for Unity's meshes of see-through things (--puffs), put after Smoke.shader's or FarCap.shader's own pass: a corner laid by Inputs/PuffsLaid.cs handed to the pass's own vertex shader as Unity would.
#if defined(BENCH_CAP)
Varyings BenchVert([[vk::location(0)]] float3 position : POSITION, [[vk::location(1)]] float4 facing : NORMAL, [[vk::location(2)]] float2 uv : TEXCOORD0)
{
    Attributes input;
    input.positionOS = float4(position, 1.0);
    input.normalOS = facing.xyz;
    Varyings o = Vert(input);
    o.local = float3(0.0, facing.w, 0.0);
    return o;
}
#else
Varyings BenchVert([[vk::location(0)]] float3 position : POSITION, [[vk::location(1)]] float4 color : COLOR, [[vk::location(2)]] float2 uv : TEXCOORD0)
{
    Attributes input;
    input.positionOS = float4(position, 1.0);
    input.color = color;
    input.uv = uv;
    return Vert(input);
}
#endif
