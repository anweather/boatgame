// The giant bird's shadow (K43): how much of the sun comes past it to a place, 1 with none passing. The sum of
// RocPassing.Shade, from the numbers GreatShadowShown writes: the place carried down the sun's rays to the sea,
// turned into the bird's own frame, and the outline read from a small picture of how deep inside it a point lies;
// the edge as soft as the sun is broad. The rock, the reef, the birds and the sea have it compiled in only while one may
// pass (LooksCompiled): else it is 1 and nothing is asked. The ground, its grass and its trees always have it.
#ifndef BOAT_GREAT_SHADOW_INCLUDED
#define BOAT_GREAT_SHADOW_INCLUDED

TEXTURE2D(_GreatShadowTex);
SAMPLER(sampler_GreatShadowTex);
float4 _GreatShadow, _GreatShadowWay, _GreatShadowWings, _GreatShadowFrame;

float2 GreatOnTheBird(float2 v)
{
    return float2(v.x * _GreatShadowWay.y - v.y * _GreatShadowWay.x, dot(v, _GreatShadowWay.xy));
}

float GreatShadow(float3 p)
{
    float through = 1.0;
#if defined(GREAT_SHADOW) || defined(SEA_MET)
    [branch] if (_GreatShadow.w > 0.0)
    {
        float high = max(p.y, 0.0), lift = _GreatShadowWings.x;
        float2 q = GreatOnTheBird(p.xz - _GreatShadowWay.zw * high - _GreatShadow.xy) / _GreatShadow.z;
        q += GreatOnTheBird(_GreatShadowWay.zw) * (lift * q.x * q.x);
        q.x = abs(q.x) * _GreatShadowWings.w;
        float2 uv = float2(q.x / _GreatShadowFrame.x, (q.y - _GreatShadowFrame.y) / _GreatShadowFrame.z);
        float soft = _GreatShadowWings.y * max(1.0 - high * _GreatShadowWings.z, 0.01);
        float inside = SAMPLE_TEXTURE2D_LOD(_GreatShadowTex, sampler_GreatShadowTex, uv, 0).r * _GreatShadow.z;
        through = 1.0 - _GreatShadow.w * smoothstep(0.0, 1.0, 0.5 + 0.5 * inside / soft) * step(q.x, _GreatShadowFrame.x);
    }
#endif
    return through;
}

#endif
