// The haze on a lit or unlit thing of ours (F08): the air's (Air.hlsl), the law the land, the sea and the far view take; Unity's own fog only in a scene that writes no air (the workbenches and the city's test ground), so they keep the fog they were drawn in. Included after URP's Core.hlsl.
#ifndef BOAT_AIRED_LIT
#define BOAT_AIRED_LIT

#include "Air.hlsl"

bool AirWritten()
{
    return _Air.x > 0.0;
}

half3 AiredOrSceneFog(half3 color, float3 positionWS, float fogCoord)
{
    return AirWritten() ? Aired(color, positionWS) : MixFog(color, fogCoord);
}

#endif
