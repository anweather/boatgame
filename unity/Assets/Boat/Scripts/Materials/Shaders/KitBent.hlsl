// A lit thing of ours placed on the screen by the world's bend (F27), as the sea and the land are (Air.hlsl's WorldBent): URP's own vertex for a pass, its clip position made again from the bent world position. Included after the pass's URP file; KIT_BENT(name, urp, position) makes the pass's vertex. The shadow pass is left flat: its casters and the places that read it are both where the world is flat, so a shadow falls where it should.
#ifndef BOAT_KIT_BENT
#define BOAT_KIT_BENT

#include "../../Air/Shaders/Air.hlsl"

#define KIT_BENT(name, urp, position) Varyings name(Attributes input) { Varyings o = urp(input); o.positionCS = BentClip(TransformObjectToWorld(input.position.xyz)); return o; }

#endif
