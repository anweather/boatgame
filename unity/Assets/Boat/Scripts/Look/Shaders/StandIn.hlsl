// A stand-in's cross-fade (F49, TreeLevels): a pixel is kept when its dither, the same for every thing drawn there, falls in the thing's band (from, to); a whole and a plain of one thing take bands that meet, so between their lines the two share the screen with no pixel twice and none left empty. Drawn whole, the band is 0 to 1. Only a draw in which something fades is compiled with it (STAND_IN_FADES, StandInFades.cs): a shader that may leave a dot out hides nothing behind it from the graphics card.
#ifndef BOAT_STAND_IN
#define BOAT_STAND_IN

float StandInDither(float2 pixel)
{
    return frac(52.9829189 * frac(dot(floor(pixel), float2(0.06711056, 0.00583715))));
}

void StandInClip(float2 pixel, float2 band)
{
#ifdef STAND_IN_FADES
    if (band.x <= 0.0 && band.y >= 1.0) return;
    float d = StandInDither(pixel);
    clip(min(d - band.x, band.y >= 1.0 ? 1.0 : band.y - d - 1e-5));
#endif
}

#ifndef BOAT_PLANTS_TOGETHER
float4 _StandInLine;
#endif

float2 StandInBand(float4x4 place)
{
    float2 band = float2(place._m30, 1.0 - place._m31);
    if (_StandInLine.z < 0.5) return band;
    float3 foot = float3(place._m03, place._m13, place._m23);
    float own = frac(sin(dot(foot.xz, float2(26.651, 61.337))) * 31415.927), tall = length(float3(place._m01, place._m11, place._m21));
    float from = _StandInLine.x * tall * (1.0 + _StandInLine.y * (2.0 * own - 1.0));
    float gone = saturate((distance(foot, _WorldSpaceCameraPos) / max(from, 0.01) - 1.0) / _StandInLine.w);
    return _StandInLine.z < 1.5 ? float2(band.x, min(band.y, 2.0 - 2.0 * gone)) : float2(max(band.x, 1.0 - 2.0 * gone), band.y);
}

bool StandInGone(float2 band)
{
    return band.y <= band.x;
}

#endif
