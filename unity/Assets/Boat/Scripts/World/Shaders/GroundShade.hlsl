// The ground's shade (#1145, X46, GroundShade.cs): the share of the sky's light the ground and its grass keep where URP's screen-space ambient occlusion darkens it, when _GroundShade is 1, the default; all of it when 0 (-no-ground-shade), or when no occlusion is worked out.
#ifndef BOAT_GROUND_SHADE
#define BOAT_GROUND_SHADE

float _GroundShade;

half GroundShadeAt(float4 positionCS)
{
#if defined(_SCREEN_SPACE_OCCLUSION)
    return lerp(1.0, GetScreenSpaceAmbientOcclusion(GetNormalizedScreenSpaceUV(positionCS)).indirectAmbientOcclusion, _GroundShade);
#else
    return 1.0;
#endif
}

#endif
