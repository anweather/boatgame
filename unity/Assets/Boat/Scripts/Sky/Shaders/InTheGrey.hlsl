// How deep the eye stands in the cloud a mountain wears (MountainCloud.hlsl; SkyMountain.cs hands in where it is): 0 under it, over it and where no mountain is near, 1 in the thick of it.
// Whoever draws what lies round such an eye asks it, the march for its light and the sky for what it must leave alone, so that rock far off and the sky behind it end in one grey.
#ifndef BOAT_IN_THE_GREY
#define BOAT_IN_THE_GREY

float4 _MountainAt, _MountainBelt;

static const float WithinFoot = 70.0, WithinRoof = 110.0;

float EyeWithinBelt()
{
    float3 eye = _WorldSpaceCameraPos;
    float2 off = eye.xz - _MountainAt.xy;
    float lies = smoothstep(_CloudBase - 40.0, _CloudBase - 40.0 + WithinFoot, eye.y) * (1.0 - smoothstep(_MountainBelt.x - WithinRoof, _MountainBelt.x + 20.0, eye.y));
    return dot(off, off) < _MountainAt.w * _MountainAt.w ? lies * saturate(_MountainAt.z * 1.5) : 0.0;
}

#endif
