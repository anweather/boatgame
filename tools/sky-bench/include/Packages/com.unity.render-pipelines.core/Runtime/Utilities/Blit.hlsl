// The few names of URP's Blit.hlsl that the tone curve reads: the picture before it, a linear clamped sampler, and a full-screen triangle with its texture coordinates.
#ifndef SKY_BENCH_BLIT
#define SKY_BENCH_BLIT

#define UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input)
#define SAMPLE_TEXTURE2D_X(tex, smp, uv) tex.SampleLevel(smp, uv, 0)

Texture2D _BlitTexture;
SamplerState sampler_LinearClamp;

struct Varyings
{
    float4 positionCS : SV_POSITION;
    float2 texcoord : TEXCOORD0;
};

Varyings Vert(uint id : SV_VertexID)
{
    float2 corner = float2((id << 1) & 2, id & 2);
    Varyings o;
    o.positionCS = float4(corner * 2.0 - 1.0, 0.5, 1.0);
    o.texcoord = corner;
    return o;
}

#endif
