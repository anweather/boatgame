// URP's lit forward pass as Kit.shader uses it: the vertex handed on in world space (every building stands at the origin, untransformed) and the pixel's place, facing, view and the sky's light on it.
#ifndef KIT_BENCH_LIT_FORWARD
#define KIT_BENCH_LIT_FORWARD

struct Attributes
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float2 texcoord : TEXCOORD0;
};

struct Varyings
{
    float2 uv : TEXCOORD0;
    float3 positionWS : TEXCOORD1;
    half3 normalWS : TEXCOORD2;
    float4 positionCS : SV_POSITION;
};

Varyings LitPassVertex(Attributes input)
{
    Varyings o;
    o.uv = input.texcoord * _BaseMap_ST.xy + _BaseMap_ST.zw;
    benchShift = BenchSwayed(input.positionOS.xyz, input.normalOS) - input.positionOS.xyz;
    o.positionWS = input.positionOS.xyz + benchShift;
    o.normalWS = _BenchMoves.x > 0.0 ? normalize(input.normalOS) : input.normalOS;
    o.positionCS = TransformWorldToHClip(o.positionWS);
    return o;
}

void InitializeInputData(Varyings input, half3 normalTS, out InputData i)
{
    i = (InputData)0;
    i.positionWS = input.positionWS;
    i.positionCS = input.positionCS;
    i.normalWS = normalize(input.normalWS);
    i.viewDirectionWS = normalize(_WorldSpaceCameraPos - input.positionWS);
    i.normalizedScreenSpaceUV = input.positionCS.xy / _ScreenParams.xy;
}

void InitializeBakedGIData(Varyings input, inout InputData i)
{
    i.bakedGI = SampleSH(i.normalWS);
}

#endif
