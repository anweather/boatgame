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

float2 StandInBand(float4x4 place)
{
    return float2(place._m30, 1.0 - place._m31);
}

#endif
