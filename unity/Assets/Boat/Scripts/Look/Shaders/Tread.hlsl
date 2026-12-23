// Grass trodden flat where a thing that glows has gone, and the little of its light each blade beside it keeps
// (K45): a small square round the view the tracks are laid in (TreadShown): red how flat, green how bright. Compiled
// in only while something is (LooksCompiled).
#ifndef BOAT_TREAD_INCLUDED
#define BOAT_TREAD_INCLUDED

TEXTURE2D(_TreadTex);
SAMPLER(sampler_TreadTex);
float4 _TreadRect;
float4 _HoofLight;

float2 TreadAt(float2 world)
{
    float2 trodden = 0.0;
#ifdef GROUND_LEGEND
    [branch] if (_TreadRect.z > 0.0)
    {
        float2 uv = (world - _TreadRect.xy) * _TreadRect.z;
        float2 edge = min(uv, 1.0 - uv);
        if (min(edge.x, edge.y) > 0.0) trodden = SAMPLE_TEXTURE2D_LOD(_TreadTex, sampler_TreadTex, uv, 0).rg;
    }
#endif
    return trodden;
}

half3 TreadLight(float bright, float upTheBlade)
{
#ifdef GROUND_LEGEND
    float held = bright * bright * (0.55 + 0.45 * saturate(1.0 - upTheBlade));
    return lerp(half3(0.10, 0.62, 0.62), half3(0.55, 0.95, 0.9), bright) * (held * _HoofLight.x * 0.8);
#else
    return 0.0;
#endif
}

#endif
