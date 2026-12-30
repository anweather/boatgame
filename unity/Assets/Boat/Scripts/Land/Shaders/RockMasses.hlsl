// Rock broken in leaning masses, painted (-no-columns, 618), by the same sums its shape is made by (LandPlan/RockMasses.cs, function for function and
// number for number; RockMassesTests compares the files): which great mass a place belongs to and which lesser one in it, how near the crack beside it;
// each mass a shade of its own, the cracks dark and broken off, soil, grass and moss on the ledges, runs of water that wander; the sandstone's beds and
// the chalk's flints as RockLayers.hlsl has them. Read under _ROCK_MASSES alone.
#ifndef BOAT_ROCK_MASSES
#define BOAT_ROCK_MASSES

static const float MassStrays = 0.62, MassStraysUp = 0.5;
static const int MassGreatSalt = 531, MassLesserSalt = 532, MassRowSalt = 533, MassSplitSalt = 535;

struct RockMass
{
    uint own;
    float3 off, beside;
    float edge;
};

float3 MassAcross(RockPage page, float3 way, float3 size)
{
    float3 u = way / size;
    return float3(LayerEast * u.x - LayerNorth * u.z - page.laid.z * u.y, page.high.x * u.x + page.high.y * u.z + u.y, LayerNorth * u.x + LayerEast * u.z - page.laid.w * u.y);
}

RockMass MassNearest(RockPage page, float3 f, float3 size, int salt, bool strict)
{
    float up = f.y / size.y, best = 99.0, next = 99.0, unlike = strict ? 0.4 * page.high.w : page.high.w;
    int low = (int)floor(strict ? up : up - 0.5), seed = (int)page.bedded.y;
    float3 off = 0.0, other = 0.0;
    uint own = 0u;
    [unroll] for (int r = 0; r < 2; r++)
    {
        if (strict && r > 0) break;
        int k = low + r;
        uint row = LayerHash(k, seed, salt + 16 * MassRowSalt);
        float2 u = f.xz / size.xz + float2(LayerLow(row), LayerHigh(row));
        int2 from = (int2)floor(u - 0.5);
        [unroll] for (int c = 0; c < 4; c++)
        {
            int2 i = from + int2(c & 1, c >> 1);
            uint h = LayerHash(i.x, i.y, salt + 1024 * k);
            float t = strict ? 0.9 * ((h >> 20 & 1023u) / 1024.0 - 0.5) * (up - k - 0.5) : k + 0.5 + MassStraysUp * ((h >> 20 & 1023u) / 1024.0 - 0.5) - up;
            float2 a = i + 0.5 + MassStrays * (float2(h & 1023u, h >> 10 & 1023u) / 1024.0 - 0.5) - u;
            float d = dot(a, a) + (strict ? t : t * t) - unlike * ((h * 0x9E3779B1u) >> 24) / 256.0;
            if (d < best)
            {
                next = best;
                other = off;
                best = d;
                off = float3(a.x, t, a.y);
                own = h;
            }
            else if (d < next)
            {
                next = d;
                other = float3(a.x, t, a.y);
            }
        }
    }
    RockMass m;
    m.own = own;
    m.off = off;
    m.beside = MassAcross(page, other - off, size);
    float apart = max(length(m.beside), 1e-4);
    m.edge = 0.5 * (next - best) / apart;
    m.beside /= apart;
    return m;
}

float MassCrack(RockMass m, float3 n, float wide, float footprint, float broken)
{
    float facing = dot(m.beside, n), off = m.edge / sqrt(max(1.0 - facing * facing, 0.02));
    float soft = max(0.05, 0.9 * footprint);
    return (1.0 - smoothstep(wide, wide + soft, off)) * smoothstep(0.93, 0.7, abs(facing)) * saturate((wide + 0.5 * soft) / max(footprint, 0.04)) * broken;
}

BrokenRock MassedRockOf(BrokenStone stone, RockPage page, float3 p, float3 n, float4 look, float lies, float footprint)
{
    BrokenRock r;
    bool bedded = page.high.z >= 1.0, hollowed = page.lined.x <= 0.0 && page.lined.z > 0.5, pale = page.lined.x > 0.0, massive = page.way.x > 0.0 && !pale;
    [branch] if (look.w > 0.75)
    {
        if (bedded)
        {
            half3 kind = look.y < 0.45 ? half3(1.25, 0.94, 0.8) : look.y < 0.75 ? half3(1.15, 1.0, 0.78) : half3(1.07, 1.0, 0.89);
            stone.old = dot(stone.old, 0.333) * kind;
            stone.pale = lerp(stone.old, dot(stone.pale, 0.333) * kind, 0.45);
        }
        return BrokenRockOf(stone, p, n, look, lies, footprint);
    }
    float fresh = look.x, above = p.y, upright = saturate(1.25 - 1.3 * abs(n.y));
    float broad = RockNoise(p / float3(19.0, 26.0, 19.0)), patch = RockNoise(p / 6.5 + 4.0), grain = RockGrain(p, footprint), wander = 0.6 * patch + 0.4 * grain;
    int seed = (int)page.bedded.y;
    float level = p.y - page.laid.z * p.x - page.laid.w * p.z;
    float3 frame = float3(LayerEast * p.x + LayerNorth * p.z + page.high.x * p.y, level - page.bedded.x * LayerNoise(p.xz / LayerSwellWide, LayerSwellSalt + 16 * seed), LayerEast * p.z - LayerNorth * p.x + page.high.y * p.y);
    float3 wider = page.low.xyz;
    RockMass great = MassNearest(page, frame, wider, MassGreatSalt, false), lesser = great;
    float split = 0.0, hue = LayerHigh(great.own), tone = LayerLow(great.own * 0x9E3779B1u) - 0.5;
    LayerHere here = (LayerHere)0;
    [branch] if (bedded)
    {
        here = LayerAt(page, p);
        frame.y = (here.layer + here.up / here.thick) * wider.y * page.low.w;
    }
    [branch] if (footprint < 1.2 && (bedded || LayerLow(LayerHash((int)(great.own >> 8), seed, MassSplitSalt)) < page.high.z))
    {
        lesser = MassNearest(page, frame, wider * page.low.w, MassLesserSalt, bedded);
        split = saturate(2.0 - 2.0 * footprint);
    }
    float finer = LayerLow(lesser.own * 0x9E3779B1u) - 0.5;

    half3 c = stone.old * (1.0 + 0.12 * broad + 0.1 * patch);
    float2 bed = 0.0;
    [branch] if (bedded)
    {
        uint mine = LayerHash(here.layer, seed, LayerReliefSalt);
        bed = LayerBeds(level + 0.1 * patch, 1.9, 520);
        float2 thin = LayerBeds(level + 0.1 * patch, 0.42, 521);
        float kind = frac(LayerHigh(mine) + 0.16 * bed.x), seenBed = RockSeen(1.9, footprint), seenThin = RockSeen(0.42, footprint);
        half3 tint = kind < 0.45 ? half3(1.3, 0.93, 0.76) : kind < 0.8 ? half3(1.2, 1.0, 0.74) : half3(1.09, 1.0, 0.87);
        tint = lerp(half3(1.17, 0.98, 0.8), tint, saturate(0.62 + 0.75 * broad));
        c = dot(stone.old, 0.333) * tint * half3(1.12, 0.93, 0.86) * (1.0 + page.lined.w * (2.0 * LayerLow(mine) - 1.0) + 0.12 * broad + 0.1 * patch);
        c *= 1.0 + 0.5 * (bed.x - 0.5) * seenBed * saturate(0.7 + patch) + 0.34 * (thin.x - 0.5) * seenThin;
        float2 line0 = saturate(1.0 - float2(bed.y, thin.y) / max(float2(0.07, 0.025), 0.7 * footprint)) * saturate(float2(0.14, 0.05) / max(footprint, 0.02));
        c *= (1.0 - 0.45 * line0.x * upright) * (1.0 - 0.36 * line0.y * upright * saturate(0.6 + patch));
        float notched = step(0.01, here.soft) * smoothstep(here.soft + 0.5 * footprint, here.soft - 0.5 * footprint, here.up) * min(1.0, 1.3 * here.soft / footprint);
        c *= 1.0 - 0.5 * upright * smoothstep(0.05, 0.14, footprint) * notched;
    }
    else if (massive) c = dot(stone.old, 0.333) * lerp(half3(1.14, 0.99, 0.86), half3(1.0, 1.0, 0.97), saturate(0.5 + 0.9 * patch)) * (1.0 + 0.2 * broad + 0.14 * patch);
    else if (!pale)
    {
        c = lerp(c, dot(c, 0.333) * lerp(half3(1.16, 1.0, 0.82), half3(0.94, 1.0, 1.07), hue), 0.5);
        float seam = LayerBeds(frame.y + 0.5 * patch, 3.3, 523).y;
        c *= 1.0 - 0.3 * upright * saturate(0.2 + 1.3 * patch + broad) * (1.0 - smoothstep(0.05, 0.05 + max(0.08, footprint), seam)) * saturate(0.24 / max(footprint, 0.05));
    }
    c *= 1.0 + 0.16 * LayerFar(p + 0.5 * float3(p.y, 0.0, -p.y));
    c *= 1.0 + (pale ? 0.12 : massive ? 0.2 : 0.42) * tone + (pale ? 0.08 : 0.3) * split * finer;

    float torn = saturate(0.75 + 1.5 * patch + 0.5 * grain);
    float crack = MassCrack(great, n, massive ? 0.12 : 0.07, footprint, saturate(0.55 + torn)), minor = split * MassCrack(lesser, n, 0.035, footprint, torn);
    float cracked = max(crack, 0.75 * minor), near = split * (1.0 - smoothstep(0.0, 0.5, lesser.edge));
    c *= (1.0 - (pale ? 0.16 : 0.62) * cracked * lerp(0.6, 1.0, upright)) * (1.0 - (pale ? 0.03 : 0.12) * near);

    float3 leant = p + float3(0.24, 0.0, -0.18) * p.y;
    float runs = RockNoise(float3(leant.x / 3.1, p.y / 17.0, leant.z / 3.1)) + 0.6 * RockNoise(float3(leant.x / 0.9, p.y / 7.0, leant.z / 0.9) + 8.0) * RockSeen(0.9, footprint);
    float seeps = smoothstep(-0.25, 0.45, broad + 0.5 * patch), wetted = saturate(0.3 + 1.1 * runs) * upright * lerp(0.3, 0.9, seeps);
    c = lerp(c, stone.dark, page.watered.x * (pale ? 0.45 : 0.75) * wetted * (1.0 - fresh));
    [branch] if (!pale && !massive && !bedded) c = lerp(c, stone.rust * (1.0 + 0.3 * patch + 0.3 * grain), 0.55 * smoothstep(0.25, 0.75, RockNoise(p / float3(9.0, 3.0, 9.0) + 51.0) + 0.3 * grain) * (1.0 - fresh));
    [branch] if (pale && footprint < 0.7 * page.lined.x)
    {
        float at = (level + 0.16 * patch) / page.lined.x;
        int k = (int)floor(at + 0.5);
        uint own = LayerHash(k, 5, LayerReliefSalt + 7);
        float strong = LayerHigh(own), off = (at - k - LayerFlintStrays * (LayerLow(own) - 0.5)) * page.lined.x, twin = 0.2 + 0.14 * strong;
        float line0 = LayerLow(own * 0x9E3779B1u) < 0.38 ? min(abs(off), abs(off - twin) + 0.02) : abs(off);
        float many = 2.2 * RockNoise(float3(p.x / 9.0, k * 3.7, p.z / 9.0)) + 0.9 * RockNoise(float3(p.x / 0.7, k * 2.3, p.z / 0.7)) * RockSeen(0.5, footprint);
        float nodules = saturate(1.3 * strong - 0.45 + many), wide = page.lined.y * (0.35 + 0.9 * strong) * (0.4 + 0.6 * nodules);
        float drawn = (1.0 - smoothstep(0.5 * wide, 0.5 * wide + max(0.03, footprint), line0)) * min(1.0, 1.6 * wide / max(footprint, wide)) * smoothstep(0.7, 0.35, footprint / page.lined.x);
        c = lerp(c, stone.dark * half3(0.34, 0.35, 0.38), page.lined.z * drawn * nodules * upright * (1.0 - 0.6 * fresh));
    }
    c = lerp(c, stone.pale * (0.9 + 0.2 * patch), 0.94 * fresh);
    float fine = 0.0;
    [branch] if (footprint < 0.027) fine = RockFine(p, footprint);
    c *= (1.0 + 0.36 * grain + 0.5 * fine) * (1.0 - 0.4 * smoothstep(0.1, 0.55, -fine));

    float dry = saturate(1.1 * lies * (0.6 + 0.45 * n.y)), damp = saturate(1.0 - lies + 0.3 * seeps);
    float lichen = smoothstep(0.1, 0.6, 0.75 * RockNoise(p / 3.7 + 11.0) + 0.6 * grain) * dry * (1.0 - fresh) * smoothstep(7.0, 16.0, above) * page.watered.x;
    c = lerp(c, dot(stone.old, 0.333) * (massive ? half3(1.9, 1.75, 1.0) : half3(2.1, 2.0, 1.45)), (massive ? 0.6 : 0.3) * lichen * RockSeen(1.5, footprint));
    float rim = look.y * (1.0 - fresh) * smoothstep(-0.5, 0.2, wander + 0.4 * runs);
    c = lerp(c, stone.rust * half3(0.62, 0.6, 0.55), 0.75 * rim * upright);
    float lodged = max(crack, 0.6 * minor) * smoothstep(-0.2, 0.5, n.y + 0.4 * wander) * (bedded || pale ? 0.3 : 0.8);
    float grass = max(smoothstep(0.5, 0.78, n.y + 0.2 * patch + 0.12 * grain + 0.1 * seeps), lodged) * smoothstep(4.5, 9.0, above + 2.0 * patch) * (1.0 - 0.95 * fresh);
    [branch] if (hollowed) grass *= smoothstep(0.25, 0.6, RockNoise(p / 1.7 + 71.0) + 0.5 * patch + 0.3 * grain);
    half3 turf = lerp(stone.turfPale, stone.turfDeep, saturate(0.25 + 0.6 * seeps + 0.4 * patch)) * (1.0 + 0.5 * grain);
    half3 soil = lerp(half3(0.085, 0.066, 0.043), stone.rust, bedded ? 0.7 : 0.25) * (1.0 + 0.5 * grain);
    float limed = saturate(RockNoise(p / float3(31.0, 19.0, 31.0) + 60.0) * 2.6 + page.watered.w - 1.0) * smoothstep(9.0, 16.0, above) * smoothstep(190.0, 120.0, above) * (1.0 - fresh);
    limed *= max(smoothstep(-0.1, 0.45, -runs + 0.2 * patch) * upright * 0.5, 0.8 * smoothstep(0.55, 0.8, n.y) * saturate(0.5 + patch));
    c = lerp(c, half3(0.62, 0.6, 0.53), 0.75 * limed);
    float lying = smoothstep(0.42, 0.7, n.y + 0.14 * patch) * smoothstep(4.0, 7.0, above) * (1.0 - fresh);
    c = lerp(c, soil, (pale ? 0.25 : massive ? 0.35 : 0.65) * lying);
    c = lerp(c, turf, grass * (1.0 - 0.7 * limed));
    float bare = 1.0 - grass;

    float strong_ = pale ? 0.5 : massive ? 0.4 : 0.8;
    RockMiddle middle = RockMiddleAt(p, n, float2(0.35 * broad, 0.5 * patch), footprint);
    c *= 1.0 + strong_ * bare * (0.16 * (middle.own - 0.5) + 0.14 * middle.lip + 0.12 * middle.chip);
    c *= (1.0 - 0.5 * strong_ * bare * middle.shade) * (1.0 - 0.6 * strong_ * bare * middle.joint);
    middle.bump *= bare * strong_;
    float sheltered = saturate(1.0 - 1.9 * lies) * (1.0 - fresh) * smoothstep(3.0, 8.0, above) * saturate(2.0 * page.watered.x);
    c = lerp(c, half3(0.05, 0.055, 0.028) * (1.0 + 0.5 * grain), 0.5 * sheltered * damp * bare * smoothstep(-0.55, 0.35, n.y + 0.3 * grain));
    float2 thread = 0.0;
    [branch] if (page.watered.y > 0.0 && upright > 0.0 && above > 1.0)
    {
        float gully = LayerNoise(p.xz * page.watered.z, LayerGullySalt + 16 * seed), many = LayerNoise(p.xz / 57.0, LayerGullySalt + 7);
        float aside = abs(gully) / 0.045, falls = RockNoise(float3(p.x / 0.4, (p.y + 7.0 * fmod(_FallsClock, 600.0)) / 5.0, p.z / 0.4));
        thread = page.watered.y * upright * smoothstep(0.0, 0.12, many) * float2(smoothstep(0.35, 0.12, aside + 0.12 * falls) * saturate(0.7 + 0.6 * falls), smoothstep(1.6, 0.4, aside + 0.3 * falls));
    }
    c *= 1.0 - 0.6 * thread.y;
    c *= lerp(0.6, 1.05, lies);

    float band = 1.9 + 0.7 * patch + 0.5 * RockNoise(p / 1.1);
    band = lerp(band, 0.08 + 0.12 * patch + 0.2 * RockNoise(p / 0.4), stone.lee);
    r.wet = 1.0 - smoothstep(band - lerp(0.5, 0.12, stone.lee), band + lerp(0.35, 0.22, stone.lee), above);
    c = lerp(c, stone.dark * 0.28 * (1.0 + 0.6 * grain), 0.9 * r.wet);
    c = lerp(c, half3(0.02, 0.026, 0.008), 0.8 * (1.0 - smoothstep(0.1, 0.8, above + 0.4 * patch + 0.6 * stone.lee)));
    c *= 1.0 - 0.3 * smoothstep(7.0, 3.0, above + 1.6 * patch) * (1.0 - r.wet);
    c = lerp(c, half3(0.6, 0.63, 0.64), 0.7 * thread.x);
    r.wet = max(r.wet, 0.7 * thread.y);
    [branch] if (hollowed)
    {
        float3 hollow = LayerHollow(p);
        float ring = hollow.x + 0.18 * patch + 0.08 * grain, soft = max(0.05, footprint);
        float rind = smoothstep(0.75 + soft, 0.5, ring), agate = smoothstep(0.42 + soft, 0.42 - soft, ring), crystal = smoothstep(0.12 + soft, 0.12 - soft, ring);
        float bands = 0.5 + 0.5 * sin(26.0 * ring) * saturate(0.14 / soft), tip = max(saturate(-ring / (0.35 * hollow.y)), 0.35 * smoothstep(0.04, 0.2, footprint));
        c = lerp(c, half3(0.062, 0.098, 0.066) * (1.0 + 0.4 * grain), 0.85 * rind);
        c = lerp(c, lerp(half3(0.33, 0.33, 0.36), half3(0.56, 0.54, 0.52), bands), agate);
        half3 violet = lerp(half3(0.4, 0.31, 0.54), lerp(half3(0.13, 0.035, 0.27), half3(0.33, 0.13, 0.55), saturate(0.5 + 0.8 * patch + 0.5 * grain)), smoothstep(0.02, 0.25, tip));
        c = lerp(c, violet * lerp(1.6, 1.0, lies) * (1.0 + 0.3 * tip), crystal);
        r.wet = max(r.wet, 0.9 * crystal);
    }
    r.colour = max(c, 0.004);

    float e = max(0.05, footprint * 0.7), close = RockSeen(0.09, footprint);
    float3 rise = float3(RockGrain(p + float3(e, 0, 0), footprint), RockGrain(p + float3(0, e, 0), footprint), RockGrain(p + float3(0, 0, e), footprint)) - grain;
    r.bump = rise / e * (0.13 * lerp(1.0, 0.6, close)) + middle.bump;
    [branch] if (footprint < 0.027)
        r.bump += (float3(RockFine(p + float3(0.007, 0, 0), footprint), RockFine(p + float3(0, 0.007, 0), footprint), RockFine(p + float3(0, 0, 0.007), footprint)) - fine) * 1.1;
    return r;
}

#endif
