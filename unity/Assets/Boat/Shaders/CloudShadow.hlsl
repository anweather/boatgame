#ifndef BOAT_CLOUD_SHADOW_INCLUDED
#define BOAT_CLOUD_SHADOW_INCLUDED

// The clouds' shadows on the world (Sky.cs keeps the picture: how much of the sun gets through the
// clouds to each place round the view, traced toward the sun). The scene's sun is already dimmed by
// the cloud over the view itself, so a place is lit by its own share against the view's.
TEXTURE2D(_CloudShadowTex);
SAMPLER(sampler_CloudShadowTex);
float4 _CloudShadowRect; // corner x, z; 1 / side; 1 when there is one
float _CloudShadowHere;  // how much of the sun gets through over the view

// How much more or less of the sun reaches a place than reaches the view (1: the same).
float CloudShadow(float2 xz)
{
    if (_CloudShadowRect.w < 0.5) return 1.0;
    float2 uv = (xz - _CloudShadowRect.xy) * _CloudShadowRect.z;
    float2 edge = min(uv, 1.0 - uv);
    float through = SAMPLE_TEXTURE2D_LOD(_CloudShadowTex, sampler_CloudShadowTex, uv, 0).r;
    // (Past the picture's edge: as over the view.)
    through = lerp(_CloudShadowHere, through, saturate(min(edge.x, edge.y) * 12.0));
    return min(through / max(_CloudShadowHere, 0.1), 8.0);
}

#endif
