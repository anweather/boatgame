// The ground map the grass reads (GRASS_MAPPED) (brief 605, GrassMapped.hlsl): the patch of ground round the eye drawn once from above each time it is made again, a texel some three
// centimetres. Red how tall its tuft
// is, green how much of the grass grows (none where the ground is kept clear or a stream's gravel lies, the edge ragged),
// blue how far outside a worn path's edge it lies (1: no path near), alpha how much of that a
// root there may. Beside a stone or a trunk it stands long, for nobody treads there, and there is none in the hollow under one (676, StoneFeet.hlsl).
// All that neither the wind, the hour nor the eye changes, so none of it is worked out again at a dot of the picture.
#ifndef BOAT_GRASS_GROUND
#define BOAT_GRASS_GROUND

struct GroundVaryings
{
    float4 positionCS : SV_POSITION;
    float2 local : TEXCOORD0;
    float4 grow : TEXCOORD1;
};

GroundVaryings GroundVert(Attributes input)
{
    GroundVaryings o;
    GrassFoot f = GrassFootOf(input);
    float2 at = (f.q - _GrassMapRect.xy) * _GrassMapRect.zw * 2.0 - 1.0;
    #if UNITY_UV_STARTS_AT_TOP
    at.y = -at.y;
    #endif
    o.positionCS = float4(at, 0.5, 1.0);
    o.local = f.q;
    float wood = 0.0;
    #if defined(GROUND_UNDERFOOT)
    wood = FloorCovered(FloorCrown(_PalmShade, f.q, _PalmShadeRect, f.palmShade.g), _FloorStrewn);
    #endif
    o.grow = float4(f.cover * f.share, f.green, GrassLawn(f.cover, f.green, f.layer), wood);
    return o;
}

half4 GroundFrag(GroundVaryings input) : SV_Target
{
    float2 q = input.local, asToday = q - _GrownLook.zw;
    float tussock = GrassTussock(asToday), tuft = GrassTuftAt(asToday, tussock), off = GrassOffAt(q);
    PathHere path = PathAt(q, _PathNearRect);
    float grown = 0.0, from = 1.0, root = 1.0;
    float rags = GrassRags(asToday), kept = 0.5 - off + rags * _GrassOffRagged;
    #if defined(GRAVEL_STREAMS)
    StreamHere stream = StreamAt(q, 0.03);
    kept = min(kept, 0.4 - StreamGravelShare(stream, 0.0) * step(1e-4, stream.inland) + rags * 0.5 * step(stream.within, -0.35));
    #endif
    [branch] if (min(input.grow.x, input.grow.y) > 1e-6 && kept >= 0.0)
        grown = GrassGrown(q, asToday, tuft, tussock, input.grow.z, input.grow.x, input.grow.y, input.grow.w, off);
    [branch] if (path.mapped > 0.5 && path.from < 1.3 * path.halfWide + 1.9)
    {
        float3 verge = PathVergeAt(q, path);
        from = min((verge.x + GrassVergeFrom) / GrassVergeSpan, 0.98);
        root = max(verge.z, PathGrownOver(path, q) * 0.8);
    }
    #if defined(GROUND_UNDERFOOT)
    half4 feet = StoneFeetAt(q);
    float ringed = smoothstep(0.02, 0.35, feet.a) * (1.0 - smoothstep(0.3, 0.6, feet.g + rags * 0.5)) * step(0.98, from);
    grown = lerp(grown, max(grown, 0.8 * saturate(grown * 3.0)), ringed) * (1.0 - smoothstep(0.46, 0.82, feet.g + rags * 0.8));
    tuft = lerp(tuft, 1.0, 0.85 * ringed);
    #endif
    return half4(tuft, grown, from, root);
}

#endif
