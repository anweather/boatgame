// A block of a heap under a broken cliff as one walks past it (brief 712, -real-heaps, _HEAP_GRIT alone), of the wall's own stone: its beds go on through it in the
// direction it came to lie, thin partings between some of them, grit, pits and a few cracks, edges rubbed round and knocked off (sharper where it broke lately), old faces
// grey with lichen and fresh ones bare and pale, wet and dark at the sea's foot. What a block's corner says of it is CliffPiece.OfBlock: how lately it broke and its tone,
// the way its beds face, and how far from an edge a dot lies.
#ifndef BOAT_HEAP_BLOCK
#define BOAT_HEAP_BLOCK

#include "RockGrit.hlsl"

static const float BlockFrom = 0.6, BlockTo = 0.88, BlockEdgeMost = 1.0, BlockBeds = 0.23, BlockThin = 0.061, BlockCracksUnder = 0.02;

bool BlockIs(float kind)
{
    return kind > BlockFrom && kind < BlockTo;
}

struct BlockTold
{
    float3 up;
    float fresh, tone, edge;
};

BlockTold BlockOf(float3 kind, float edge)
{
    BlockTold b;
    float2 lies = float2(kind.g, (kind.b * 255.0 - 160.0) / 63.0) * 2.0 - 1.0;
    b.up = normalize(float3(lies.x, sqrt(max(1.0 - dot(lies, lies), 0.02)), lies.y));
    b.fresh = step(0.5, kind.r);
    b.tone = frac(kind.r * 255.0 / 128.0);
    b.edge = edge * BlockEdgeMost;
    return b;
}

float BlockCrack(float at, float apart, float own, float across, float footprint)
{
    float s = at / apart + own, which = floor(s), kept = step(0.45, frac(sin(which * 12.9898 + own * 78.233) * 43758.5453));
    float off = abs(s - which - 0.5) * apart / max(across, 0.25);
    return kept * smoothstep(0.4, 0.65, across) * (1.0 - smoothstep(0.003, 0.006 + footprint, off)) * min(1.0, 0.012 / (0.006 + footprint));
}

BrokenRock HeapBlockOf(BrokenStone stone, half3 cool, half3 warm, BlockTold b, float3 p, float3 flat_, inout float3 n, float lies, float footprint)
{
    BrokenRock r;
    float own = frac(b.tone * 7.31 + b.up.x * 3.7 + b.up.z * 5.3), turn = 6.2832 * own;
    float3 side = normalize(cross(b.up, float3(cos(turn), 0.1, sin(turn)))), ahead = cross(side, b.up), q = float3(dot(p, side), dot(p, b.up), dot(p, ahead));
    RockGrit g = RockGritAt(q + 11.0 * own, footprint);
    float3x3 back = float3x3(side, b.up, ahead);

    float wide = lerp(0.055, 0.02, b.fresh), torn = (g.middle.x - 0.5) * 0.11 + (g.small.x - 0.5) * 0.03;
    float worn = 1.0 - smoothstep(0.25 * wide, wide + 0.6 * footprint, b.edge + lerp(1.0, 0.6, b.fresh) * torn), knocked = worn * smoothstep(0.42, 0.62, g.middle.x);
    float turned = saturate(5.0 * (1.0 - dot(flat_, normalize(n))));
    n = normalize(lerp(flat_, n, max(worn, b.edge > 0.99 ? 0.3 : 0.0)));

    float across = sqrt(max(1.0 - dot(flat_, b.up) * dot(flat_, b.up), 0.0)), wander = 0.05 * (g.broad.x - 0.5) + 0.02 * (g.middle.x - 0.5), level = q.y + wander;
    float bed = floor(level / BlockBeds + 9.0 * own), in_ = frac(level / BlockBeds + 9.0 * own), hue = RockHash(float3(bed, 3.0, 17.0 * own + 1.0));
    float next = RockHash(float3(bed + 1.0, 3.0, 17.0 * own + 1.0));
    float seenBed = RockSeen(BlockBeds, footprint), seenThin = RockSeen(BlockThin, footprint), thin = RockValue(float3(q.x * 0.35, level / BlockThin, q.z * 0.35)).x - 0.5;
    float layer = lerp(hue, next, smoothstep(0.88, 1.0, in_)) - 0.5, parted = across * step(0.42, next) * (1.0 - smoothstep(0.0, 0.012 + footprint, (1.0 - in_) * BlockBeds)) * seenBed;

    half3 body = lerp(cool, warm, saturate(0.35 + 0.8 * (b.tone - 0.5) + 0.5 * layer * seenBed + 0.7 * (g.broad.x - 0.5)));
    half3 c = body * (0.86 + 0.2 * b.tone) * (0.82 + 0.2 * g.broad.x + 0.16 * g.middle.x);
    c *= 1.0 + across * (0.46 * layer * seenBed + 0.42 * thin * seenThin);
    half3 bare = lerp(stone.pale, dot(stone.pale, 0.333), 0.4) * (0.72 + 0.22 * b.tone + 0.12 * g.middle.x + 0.08 * g.broad.x) * (1.0 + across * (0.34 * layer * seenBed + 0.32 * thin * seenThin));
    c = lerp(c, bare, 0.72 * b.fresh);
    c *= (0.72 + 0.56 * g.small.x) * (0.7 + 0.6 * g.fine.x) * (1.0 + 0.3 * (g.specks - 0.5));
    float holed = smoothstep(0.45, 0.7, g.middle.x * 0.6 + g.broad.x * 0.4);
    c *= 1.0 - (0.1 + 0.45 * holed) * (1.0 - 0.6 * b.fresh) * smoothstep(0.28, 0.14, g.fine.x) * g.fineSeen;
    c = lerp(c, lerp(c, dot(c, 0.333), 0.35) * 1.26, 0.7 * worn * turned * (0.4 + 0.6 * g.small.x) * (1.0 - 0.5 * b.fresh));

    float crack = 0.0;
    #ifndef _ROCK_PLAIN
    [branch] if (footprint < BlockCracksUnder)
    {
        float bends = 0.22 * (g.broad.x - 0.5) + 0.05 * (g.middle.x - 0.5) + 0.008 * (g.small.x - 0.5), left = saturate(4.0 * g.broad.x - 1.7) * (0.35 + 0.65 * g.middle.x);
        float sideways = BlockCrack(q.x + bends, 0.61, 7.0 * own, sqrt(max(1.0 - dot(flat_, side) * dot(flat_, side), 0.0)), footprint);
        float onward = BlockCrack(q.z - bends, 0.83, 5.0 * own, sqrt(max(1.0 - dot(flat_, ahead) * dot(flat_, ahead), 0.0)), footprint);
        crack = left * max(sideways, onward);
    }
    #endif

    float above = p.y, rain = saturate(1.3 * lies * (0.45 + 0.55 * flat_.y)), old_ = (1.0 - b.fresh) * smoothstep(3.2, 6.5, above) * RockGrows, light = dot(c, half3(0.3, 0.59, 0.11));
    [branch] if (old_ > 0.0)
    {
        float4 l = RockValue(p * 3.1 + 41.0);
        float at = 0.6 * l.x + 0.4 * g.middle.x + 0.32 * (g.small.x - 0.5) + 0.28 * (g.fine.x - 0.5), from = lerp(0.78, 0.5, sqrt(rain)) + 0.12 * (b.tone - 0.5), soft = 0.05 + 2.0 * footprint;
        float crust = smoothstep(from, from + soft, at) * (1.0 - 0.6 * smoothstep(from + 0.14, from + 0.3, at));
        c = lerp(c, half3(0.36, 0.36, 0.3) * (0.4 + 0.5 * light / (0.12 + light)) * (0.75 + 0.5 * g.fine.x), 0.55 * old_ * crust);
        float yellow = (1.0 - l.x) * 0.6 + 0.4 * g.small.x + 0.3 * (g.fine.x - 0.5);
        c = lerp(c, half3(0.3, 0.21, 0.075) * (0.7 + 0.5 * g.fine.x), 0.5 * old_ * rain * smoothstep(0.74, 0.8 + soft, yellow));
        float grown = smoothstep(0.55, 0.8, 0.5 * (1.0 - lies) + 0.45 * saturate(flat_.y) + 0.5 * (g.broad.x - 0.35) + 0.25 * (g.middle.x - 0.5) + 0.3 * (0.5 - b.tone));
        c = lerp(c, lerp(stone.turfDeep, stone.turfPale, g.small.x) * (0.6 + 0.6 * g.fine.x), 0.6 * old_ * grown);
    }
    c *= (1.0 - 0.55 * parted) * (1.0 - 0.72 * crack) * lerp(0.45, 1.06, lies);
    r.wet = HeapWet(p.y, 2.0 * g.broad.x - 1.0, stone.lee);
    c = lerp(c, stone.dark * (0.3 + 0.3 * g.small.x + 0.12 * layer), 0.85 * r.wet);
    r.colour = max(c, 0.004);

    float3 lean = g.broad.yzw * 0.05 + g.middle.yzw * lerp(0.07, 0.09, b.fresh) + g.small.yzw * 0.19 + g.fine.yzw * 0.2;
    lean += g.middle.yzw * (0.3 * knocked) - float3(0.0, 0.5 * parted, 0.0);
    r.bump = mul(lean, back);
    return r;
}

#endif
