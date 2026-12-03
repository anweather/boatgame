#ifndef BOAT_CLOUD_SHADOW_INCLUDED
#define BOAT_CLOUD_SHADOW_INCLUDED

// The clouds' shadows on the world (Sky.cs keeps the picture: how much of the sun gets through the
// clouds to each place round the view, traced toward the sun). The scene's sun is already dimmed by
// the cloud over the view itself, so a place is lit by its own share against the view's.
TEXTURE2D(_CloudShadowTex);
SAMPLER(sampler_CloudShadowTex);
float4 _CloudShadowRect;
float _CloudShadowHere;  // how much of the sun gets through over the view

float CloudShadowRead(float2 uv)
{
    float n = _CloudShadowRect.w;
    float2 t = uv * n - 0.5;
    float2 f = frac(t), i = floor(t);
    float2 f2 = f * f, f3 = f2 * f;
    float2 w0 = (1.0 - 3.0 * f + 3.0 * f2 - f3) / 6.0;
    float2 w1 = (4.0 - 6.0 * f2 + 3.0 * f3) / 6.0;
    float2 w2 = (1.0 + 3.0 * f + 3.0 * f2 - 3.0 * f3) / 6.0;
    float2 w3 = f3 / 6.0;
    float2 g0 = w0 + w1, g1 = w2 + w3;
    float2 p0 = (i - 0.5 + w1 / g0) / n, p1 = (i + 1.5 + w3 / g1) / n;
    return g0.y * (g0.x * SAMPLE_TEXTURE2D_LOD(_CloudShadowTex, sampler_CloudShadowTex, float2(p0.x, p0.y), 0).r + g1.x * SAMPLE_TEXTURE2D_LOD(_CloudShadowTex, sampler_CloudShadowTex, float2(p1.x, p0.y), 0).r)
         + g1.y * (g0.x * SAMPLE_TEXTURE2D_LOD(_CloudShadowTex, sampler_CloudShadowTex, float2(p0.x, p1.y), 0).r + g1.x * SAMPLE_TEXTURE2D_LOD(_CloudShadowTex, sampler_CloudShadowTex, float2(p1.x, p1.y), 0).r);
}

// How much more or less of the sun reaches a place than reaches the view (1: the same).
float CloudShadow(float2 xz)
{
    if (_CloudShadowRect.w < 0.5) return 1.0;
    float2 uv = (xz - _CloudShadowRect.xy) * _CloudShadowRect.z;
    float2 edge = min(uv, 1.0 - uv);
    float through = CloudShadowRead(uv);
    // (Past the picture's edge: as over the view.)
    through = lerp(_CloudShadowHere, through, saturate(min(edge.x, edge.y) * 12.0));
    return min(through / max(_CloudShadowHere, 0.1), 8.0);
}

#endif
