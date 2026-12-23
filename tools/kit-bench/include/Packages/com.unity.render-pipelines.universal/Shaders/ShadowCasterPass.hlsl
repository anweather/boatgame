// URP's shadow caster pass as Kit.shader uses it: a vertex pushed off along the light and its normal by the bias, seen from the sun.
#ifndef KIT_BENCH_SHADOW_CASTER
#define KIT_BENCH_SHADOW_CASTER

struct ShadowAttributes
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
};

float4 ShadowPassVertex(ShadowAttributes input) : SV_POSITION
{
    float3 at = BenchSwayed(input.positionOS.xyz, input.normalOS);
    if (_BenchMoves.x > 0.0) input.normalOS = normalize(input.normalOS);
    float turned = 1.0 - saturate(dot(_BenchSunWay.xyz, input.normalOS));
    at += _BenchSunWay.xyz * _ShadowBias.x + input.normalOS * (turned * _ShadowBias.y);
    return TransformWorldToHClip(at);
}

void ShadowPassFragment()
{
}

#endif
