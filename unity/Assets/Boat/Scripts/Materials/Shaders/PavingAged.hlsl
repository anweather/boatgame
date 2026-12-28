// Paving with an age and an upkeep (#1769): the paving of Paving.hlsl, its numbers those of its laying (PavingLaying) and each stone as the plain C#
// worked it out (PavingLaid), read once a dot from a small map, four bytes a stone. A stone stands level or sinks and tips, its rim wears round, its
// joints open; where one is gone the ground lies open in a hollow, its floor in the shade of the stones that still stand about it and of no others,
// each hollow knowing which those are. Grass comes up in the joints. What a dot cannot show any more is painted in the mean the mesh's corners carry
// (mean: bare earth, green, age). With PAVING_DEEP joints and hollows move with the eye within a few metres. With _PAVING_COURSED the stones are cut
// and lie in rows. The sums of where a stone lies are PavingPattern's.
#ifndef BOAT_PAVING_AGED
#define BOAT_PAVING_AGED

#include "Paving.hlsl"

Texture2D<float4> _PavingStones;
static const float StoneShows = 0.12, StoneGone = 1.0;

struct Stood
{
    float held, sunk, open, green, age;
    float2 tip;
    int beside;
};

struct Slab
{
    float inside;
    float2 toward, from;
    int2 own;
    Stood stood;
};

Stood StoodAt(int2 own)
{
    int2 at = clamp(own - (int2)_PavingMap.xy, 0, (int2)_PavingMap.zw - 1);
    float4 kept = round(_PavingStones.Load(int3(at, 0)) * 255.0);
    Stood s;
    s.held = kept.r > 0.5 ? 1.0 : 0.0;
    s.sunk = s.held * (255.0 - kept.r) / 254.0;
    s.tip = s.held * (kept.gb / 127.5 - 1.0);
    s.open = (1.0 - s.held) * kept.b / 255.0;
    s.beside = (int)kept.g;
    s.green = floor(kept.a / 16.0) / 15.0;
    s.age = frac(kept.a / 16.0) * 16.0 / 15.0;
    return s;
}

#ifdef _PAVING_COURSED
float RowOf(float j)
{
    return (j + 0.5 * _PavingShape.y * (PavingHash(float3(j + 0.7, 3.3, j + 5.1)) - 0.5)) * _PavingJoint.x;
}

float EndOf(float i, float j)
{
    return (i + 0.5 * ((int)j & 1) + _PavingShape.y * (PavingHash(float3(i + 7.9, j + 2.3, i + 1.7)) - 0.5)) * _PavingShape.x;
}

float Beyond(float to, bool stands)
{
    return stands ? to : 9.0;
}

Slab SlabAt(float2 p)
{
    float j = floor(p.y / _PavingJoint.x);
    j += p.y < RowOf(j) ? -1.0 : p.y >= RowOf(j + 1.0) ? 1.0 : 0.0;
    float i = floor(p.x / _PavingShape.x - 0.5 * ((int)j & 1));
    i += p.x < EndOf(i, j) ? -1.0 : p.x >= EndOf(i + 1.0, j) ? 1.0 : 0.0;
    float2 low = float2(EndOf(i, j), RowOf(j)), high = float2(EndOf(i + 1.0, j), RowOf(j + 1.0)), a = p - low, b = high - p;
    Slab s;
    s.own = int2(i, j);
    s.stood = StoodAt(s.own);
    s.from = 0.5 * (low + high) - p;
    int about = s.stood.held > 0.5 ? 255 : s.stood.beside;
    int over = ((int)j & 1) + (s.from.x < 0.0 ? 1 : 0);
    a = float2(Beyond(a.x, about & 8), Beyond(a.y, about & (1 << over)));
    b = float2(Beyond(b.x, about & 16), Beyond(b.y, about & (32 << over)));
    float2 to = min(a, b), way = float2(a.x < b.x ? -1.0 : 1.0, a.y < b.y ? -1.0 : 1.0), off = max(_PavingShape.z - to, 0.0);
    float long_ = length(off);
    bool turns = off.x > 0.0 && off.y > 0.0;
    s.inside = turns ? _PavingShape.z - long_ : min(to.x, to.y);
    s.toward = turns ? way * off / max(long_, 1e-5) : to.x < to.y ? float2(way.x, 0.0) : float2(0.0, way.y);
    return s;
}
#else
Slab SlabAt(float2 p)
{
    float2 q = p / _PavingShape.x;
    q.x += 0.3 * sin(p.y * 2.7 + 1.3);
    q.y += 0.3 * sin(q.x * 0.97);
    float2 base = floor(q), first = 0.0, all[9];
    float best = 9.0, inside = 9.0;
    int who = 0;
    [unroll] for (int k = 0; k < 9; k++)
    {
        float2 g = base + float2(k % 3 - 1, k / 3 - 1), r = g + 0.5 + _PavingShape.y * (float2(PavingHash(g.xyy + 3.1), PavingHash(g.yxx + 17.7)) - 0.5) - q;
        float d = dot(r, r);
        all[k] = r;
        if (d < best)
        {
            best = d;
            first = r;
            who = k;
        }
    }
    Slab s;
    s.own = int2(base) + int2(who % 3 - 1, who / 3 - 1);
    s.stood = StoodAt(s.own);
    s.from = first * _PavingShape.x;
    int about = s.stood.held > 0.5 ? -1 : ((s.stood.beside & 15) | (s.stood.beside >> 4) << 5) << 4;
    float2 toward = 0.0;
    [unroll] for (int m = 0; m < 9; m++)
    {
        float2 apart = all[m] - first;
        float long_ = dot(apart, apart);
        if (long_ < 1e-6 || ((about >> (m - who + 8)) & 1) == 0) continue;
        apart *= rsqrt(long_);
        float to = 0.5 * dot(all[m] + first, apart), share = saturate(0.5 + 0.5 * (inside - to) / _PavingShape.z);
        inside = lerp(inside, to, share) - _PavingShape.z * share * (1.0 - share);
        toward = lerp(toward, apart, share);
    }
    s.inside = inside * _PavingShape.x;
    s.toward = toward;
    return s;
}
#endif

struct Worn
{
    float apart, rim, joint;
};

Worn WornOf(float age, float rough)
{
    Worn w;
    w.apart = max(lerp(_PavingJoint.y, _PavingJoint.z, age) - rough * lerp(0.15, 1.0, age), 0.0015);
    w.rim = lerp(_PavingRim.x, _PavingRim.y, age);
    w.joint = lerp(_PavingRim.z, _PavingRim.w, age);
    return w;
}

float HollowAt(float inside, Slab slab)
{
    return slab.stood.open * _PavingDeep.x * (0.62 + 0.38 * smoothstep(0.0, 0.12, inside));
}

#ifdef PAVING_DEEP
float2 PavedSight(float3 p, float3 n)
{
    float3 way = p - _WorldSpaceCameraPos;
    float far = length(way), down = -dot(way, n) / far;
    return (way / far + n * down).xz / (down + 0.2) * ((1.0 - smoothstep(0.5 * DeepTo, DeepTo, far)) * smoothstep(0.12, 0.32, down));
}

float PavedMet(Slab slab, Worn worn, float2 sight, float most)
{
    float along = -dot(slab.toward, sight), was = 0.0, over = slab.stood.held > 0.5 ? worn.joint * JointAt(slab.inside, worn.apart, worn.rim) : HollowAt(slab.inside, slab);
    [unroll] for (int i = 1; i <= 5; i++)
    {
        float deep = most * i / 5.0, inside = slab.inside + along * deep;
        float still = (slab.stood.held < 0.5 && inside > -worn.apart ? HollowAt(inside, slab) : worn.joint * JointAt(abs(inside), worn.apart, worn.rim)) - deep;
        if (still <= 0.0) return was + most * 0.2 * over / max(over - still, 1e-5);
        was = deep;
        over = still;
    }
    return most;
}
#endif

float PavingGoes(float2 across, float2 down)
{
    float footprint = max(length(across), length(down)), gone = saturate((footprint / _PavingShape.x - StoneShows) / (StoneGone - StoneShows));
    return (1.0 - gone) * (1.0 - gone);
}

PavingDot PavingAgedOf(float2 at, float2 across, float2 down, float edge, float3 mean, float2 sight, float3 sun, out float lit)
{
    PavingDot r;
    float3 p = float3(at.x, 0.0, at.y);
    float footprint = max(length(across), length(down)), patch = PavingNoise(p / 1.1 + 9.0), seen = PavingGoes(across, down);
    half3 farEarth = lerp(_PavingEarth.rgb * 0.66, _PavingGreen.rgb, saturate(mean.y * 0.8)) * (1.0 + 0.3 * patch);
    half3 far = lerp(_PavingStone.rgb * half3(1.0, 1.0, 0.95) * (_PavingDeep.z * (0.98 + 0.14 * patch) * lerp(1.14, 0.8, mean.z)), farEarth, saturate(mean.x + 0.3 * mean.y));
    r.colour = far;
    r.bump = 0.0;
    lit = 1.0;
    [branch] if (seen <= 0.0) return r;
    float some = PavingNoise(p / 0.17 + 2.0) * PavingSeen(0.17, footprint), fine = PavingNoise(p / 0.05) * PavingSeen(0.05, footprint);
    float close = 0.0;
    [branch] if (footprint < 0.013) close = PavingNoise(float3(p.x * 0.8 + p.z * 0.6, (p.x - p.z) * 0.37, p.z * 0.8 - p.x * 0.6) / 0.013) * PavingSeen(0.013, footprint);
    Slab slab = SlabAt(at);
    Worn worn = WornOf(slab.stood.age, 0.006 * some + 0.0025 * fine);
    #ifdef PAVING_DEEP
    float most = slab.stood.held > 0.5 ? worn.joint : slab.stood.open * _PavingDeep.x;
    [branch] if (dot(sight, sight) > 1e-6 && slab.inside < (slab.stood.held > 0.5 ? worn.apart + worn.rim : length(sight) * most + 0.001))
    {
        at += sight * PavedMet(slab, worn, sight, most);
        slab = SlabAt(at);
        worn = WornOf(slab.stood.age, 0.006 * some + 0.0025 * fine);
    }
    #endif
    Stood s = slab.stood;
    float own = PavingHash(float3(slab.own.x + 5.3, slab.own.y + 5.3, slab.own.x + 5.3)), mine = own * seen;
    float blurs = max(abs(dot(slab.toward, across)), abs(dot(slab.toward, down)));
    float rim = worn.rim + blurs, foot = worn.apart - 0.33 * blurs;
    float bare = 1.0 - smoothstep(0.35, 0.85, s.sunk), joint = JointAt(slab.inside, foot, rim) * bare, deep = s.held > 0.5 ? joint : 1.0, wall = exp(-max(slab.inside, 0.0) / 0.035);
    float soft = min(0.12 + blurs / max(worn.rim, 0.012), 0.5), loose = 1.0 - 0.75 * s.sunk;
    float over = s.sunk * (0.3 + 0.75 * s.sunk) + 0.42 * some + (0.16 * fine + 0.12 * close) * loose;
    over += 0.25 * patch * s.sunk + 0.5 * s.sunk * JointAt(slab.inside, 0.0, 0.45 * _PavingShape.x);
    float earthy = smoothstep(0.5 - soft, 0.5 + soft, deep + over * lerp(0.35, 1.0, max(s.age, s.sunk)));

    float feet = saturate(edge * 0.8), polish = s.age * feet;
    float tone = 0.64 + 0.5 * mine + 0.25 * (1.0 - seen), pits = smoothstep(0.35, 0.95, close + 0.5 * fine) * (1.0 - 0.7 * polish);
    float grain = 0.92 + 0.06 + 0.14 * patch + (0.17 * fine + 0.13 * some + 0.12 * close) * lerp(1.15, 0.55, polish) - 0.22 * pits;
    float dulled = lerp(1.14, 0.8, s.age);
    half3 stones = _PavingStone.rgb * (tone * grain * dulled) * lerp(half3(1.04, 0.99, 0.93), half3(1.0, 1.0, 1.0), mine);
    stones = lerp(stones, stones * half3(0.86, 0.92, 0.72), s.green * smoothstep(0.35, 0.9, patch + 0.6 * some + 0.5 * JointAt(slab.inside, foot, 3.0 * rim)) * 0.6);
    float damp = saturate(max(5.0 * s.open, 0.75 * s.sunk)) * (0.9 + 0.3 * patch);
    half3 earth = _PavingEarth.rgb * lerp(half3(1.0, 1.0, 1.0), half3(1.0, 0.88, 0.72), damp) * (lerp(0.85, 0.52, damp) * (1.0 + 0.25 * patch + 0.3 * some + 0.3 * fine + 0.2 * close));
    float grit = smoothstep(0.4, 0.65, fine + 0.25 * close) * (1.0 - s.held);
    earth = lerp(earth, _PavingStone.rgb * (0.4 + 0.3 * own), 0.45 * grit);
    float green = smoothstep(0.3, 0.8, lerp(1.0, 0.62, s.open) * s.green + 0.3 * some + 0.22 * patch + 0.12 * fine) * saturate(s.green * 6.0);
    earth = lerp(earth, _PavingGreen.rgb * (1.0 + 0.5 * fine + 0.35 * some + 0.3 * close), green * lerp(0.85, 0.7, 1.0 - s.held));
    float shade = s.held > 0.5 ? lerp(1.0, lerp(0.42, 0.8, green), deep * saturate(worn.joint / 0.02)) : 1.0 - 0.62 * wall * s.open - 0.12 * s.open;

    r.colour = lerp(far, lerp(stones, earth, earthy) * shade, seen);

    float near = seen / (1.0 + footprint * footprint / 0.0012), climbs = (slab.inside - foot) / rim;
    float up = s.held * saturate(4.0 * climbs + 0.5) * saturate(1.0 - climbs) * lerp(0.35, 1.0, bare) * (1.0 - earthy);
    float2 leans = -slab.toward * (up * lerp(1.0, 1.35, s.age));
    leans += slab.toward * ((1.0 - s.held) * s.open * 0.75 * wall);
    leans += s.held * (1.0 - earthy) * (s.tip * 0.24 + slab.from * (_PavingShape.w * 8.0));
    leans += float2(fine, some) * (0.1 * earthy);
    r.bump = float3(leans.x, 0.0, leans.y) * near;

    float below = s.held > 0.5 ? worn.joint * joint + s.sunk * _PavingDeep.y * bare : HollowAt(slab.inside, slab), level = max(length(sun.xz), 1e-3);
    float to = dot(slab.toward, sun.xz) / level, reach = below * level / max(sun.y, 0.05) * to, wide = 0.012 + footprint + 0.3 * reach;
    lit = 1.0 - 0.8 * near * smoothstep(-wide, wide, reach - max(slab.inside, 0.0) - s.held * worn.apart * 0.5) * step(0.05, to);
    return r;
}

#endif
