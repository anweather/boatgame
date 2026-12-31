// Rock broken in leaning masses, painted (-no-columns, 618), by the same sums its shape is made by (LandPlan/RockMasses.cs, function for function and
// number for number; RockMassesTests compares the files): which great mass a place belongs to and which lesser one in it, how near the crack beside it;
// each mass a shade of its own, the cracks dark and broken off, soil, grass and moss on the ledges, runs of water that wander; the sandstone's beds as
// RockLayers.hlsl has them. Read under _ROCK_MASSES alone.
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

float MassGrain(float3 p, float footprint)
{
    float grain = 0.0;
    [branch] if (footprint < 0.9)
    {
        grain = 0.5 * RockNoise(p / 0.9) * RockSeen(0.9, footprint);
        [branch] if (footprint < 0.31)
        {
            grain += 0.3 * RockNoise(p / 0.31 + 7.0) * RockSeen(0.31, footprint);
            [branch] if (footprint < 0.09) grain += 0.2 * RockNoise(p / 0.09 + 3.0) * RockSeen(0.09, footprint);
        }
    }
    return grain;
}

float MassFine(float3 p, float footprint)
{
    float fine = 0.55 * RockNoise(p / 0.027 + 11.0) * RockSeen(0.027, footprint);
    [branch] if (footprint < 0.009) fine += 0.45 * RockNoise(p / 0.009 + 5.0) * RockSeen(0.009, footprint);
    return fine;
}

static const float3 FacedWeathered = float3(1.0, 0.985, 0.94), FacedWarm = float3(1.24, 1.03, 0.76);
static const float FacedGrain = 0.2, FacedFine = 0.24, FacedPits = 0.08, FacedBump = 0.07, FacedFineBump = 0.6, FacedMiddle = 0.42, HeapBumpsUnder = 0.016;

void FacedMiddled(inout half3 c, inout RockMiddle middle, float bare)
{
    c *= 1.0 + FacedMiddle * bare * (0.16 * (middle.own - 0.5) + 0.14 * middle.lip + 0.12 * middle.chip);
    c *= (1.0 - 0.5 * FacedMiddle * bare * middle.shade) * (1.0 - 0.6 * FacedMiddle * bare * middle.joint);
    middle.bump *= bare * FacedMiddle;
}

float3 FacedBumps(float3 p, float grain, float fine, float footprint)
{
    float e = max(0.05, footprint * 0.7);
    float3 bump = (float3(MassGrain(p + float3(e, 0, 0), footprint), MassGrain(p + float3(0, e, 0), footprint), MassGrain(p + float3(0, 0, e), footprint)) - grain) / e * (FacedBump * lerp(1.0, 0.6, RockSeen(0.09, footprint)));
    [branch] if (footprint < 0.027)
        bump += (float3(MassFine(p + float3(0.007, 0, 0), footprint), MassFine(p + float3(0, 0.007, 0), footprint), MassFine(p + float3(0, 0, 0.007), footprint)) - fine) * FacedFineBump;
    return bump;
}

BrokenRock FacedHeapOf(BrokenStone stone, float3 p, float3 n, float4 look, float lies, float footprint)
{
    BrokenRock r;
    float broad = RockNoise(p / float3(19.0, 26.0, 19.0)), patch = RockNoise(p / 2.7 + 4.0), grain = MassGrain(p, footprint), fine = 0.0;
    [branch] if (footprint < 0.027) fine = MassFine(p, footprint);
    half3 c = dot(stone.old, 0.333) * lerp(FacedWeathered, FacedWarm, saturate(0.3 + 0.5 * broad + 0.3 * patch + 0.4 * (look.y - 0.5))) * (0.84 + 0.16 * look.y + 0.08 * patch);
    c *= (1.0 + FacedGrain * grain + FacedFine * fine) * (1.0 - FacedPits * smoothstep(0.1, 0.55, -fine));
    float grown = smoothstep(0.62, 1.0, 0.6 * n.y + 0.27 + 0.45 * broad + 0.45 * patch + 0.35 * grain + 0.12 * fine) * smoothstep(2.6, 5.0, p.y) * (1.0 - 0.9 * look.x);
    RockMiddle middle = RockMiddleAt(p, n, float2(0.35 * broad, 0.5 * patch), footprint);
    FacedMiddled(c, middle, 1.0 - grown);
    c = lerp(c, lerp(half3(0.055, 0.075, 0.022), half3(0.17, 0.165, 0.075), saturate(0.6 + 0.7 * patch + 0.4 * grain)) * (1.0 + 0.4 * grain + 0.5 * fine), 0.62 * grown);
    c *= lerp(0.5, 1.05, lies);
    r.wet = (1.0 - smoothstep(1.4, 2.6, p.y + 0.7 * patch)) * (1.0 - stone.lee);
    r.colour = max(lerp(c, stone.dark * 0.28, 0.9 * r.wet), 0.004);
    r.bump = middle.bump;
    [branch] if (footprint < HeapBumpsUnder) r.bump += FacedBumps(p, grain, fine, footprint);
    return r;
}

static const int StreakSalt = 541;

struct RockStreak
{
    float wets, rim, kind;
};

RockStreak StreakAt(float2 at, float wide, int salt, float fallen, float thick, float parched, float ragged, float footprint)
{
    float2 u = at / wide;
    int2 from = (int2)floor(u - 0.5);
    float best = 99.0, next = 99.0;
    float2 off = 0.0, other = 0.0;
    uint own = 0u;
    [unroll] for (int c = 0; c < 4; c++)
    {
        int2 i = from + int2(c & 1, c >> 1);
        uint h = LayerHash(i.x, i.y, salt);
        float2 a = i + 0.5 + 0.8 * (float2(h & 1023u, h >> 10 & 1023u) / 1024.0 - 0.5) - u;
        float d = dot(a, a) - 0.3 * (h >> 20 & 255u) / 256.0;
        if (d < best)
        {
            next = best;
            other = off;
            best = d;
            off = a;
            own = h;
        }
        else if (d < next)
        {
            next = d;
            other = a;
        }
    }
    uint more = own * 0x9E3779B1u;
    float reach = LayerLow(more), down = fallen / (thick * max(0.02, 0.08 + 1.25 * reach * sqrt(reach) - parched));
    float aside = 0.5 * (next - best) / max(length(other - off), 1e-3), edge = 0.48 * down * (2.0 - down) - 0.04 + ragged, soft = max(0.05 + 0.2 * down, 0.8 * footprint / wide);
    RockStreak s;
    s.wets = smoothstep(edge, edge + soft, aside) * lerp(1.0, 0.55, saturate(down)) * (0.75 + 0.25 * LayerHigh(more));
    s.rim = smoothstep(edge - 0.07 - soft, edge - 0.02, aside) * (1.0 - smoothstep(edge, edge + soft, aside)) * smoothstep(0.15, 0.5, down) * smoothstep(1.35, 0.9, down);
    s.kind = LayerLow(more * 0x9E3779B1u);
    return s;
}

half3 StreakColour(BrokenStone stone, float kind)
{
    half3 dark = stone.dark * half3(0.3, 0.33, 0.37);
    return kind < 0.78 ? dark : kind < 0.93 ? dot(stone.old, 0.333) * half3(0.74, 0.5, 0.31) : dot(stone.old, 0.333) * half3(1.32, 1.29, 1.2);
}

BrokenRock MassedRockOf(BrokenStone stone, RockPage page, float3 p, float3 n, float4 look, float lies, float footprint)
{
    BrokenRock r;
    bool bedded = page.high.z >= 1.0, hollowed = page.lined.x <= 0.0 && page.lined.z > 0.5, massive = page.way.x > 0.0, faced = page.lined.y > 1.5;
    [branch] if (faced && look.w > 0.75) return FacedHeapOf(stone, p, n, look, lies, footprint);
    [branch] if (look.w > 0.75)
    {
        if (bedded)
        {
            half3 kind = look.y < 0.45 ? half3(1.25, 0.94, 0.8) : look.y < 0.75 ? half3(1.15, 1.0, 0.78) : half3(1.07, 1.0, 0.89);
            kind *= half3(0.75 + 0.197 * page.way.z, 1.0, 0.75 + 0.347 * page.way.w);
            stone.old = dot(stone.old, 0.333) * kind;
            stone.pale = lerp(stone.old, dot(stone.pale, 0.333) * kind, 0.45);
        }
        return BrokenRockOf(stone, p, n, look, lies, footprint);
    }
    float fresh = look.x, above = p.y, upright = saturate(1.25 - 1.3 * abs(n.y));
    float broad = RockNoise(p / float3(19.0, 26.0, 19.0)), patch = RockNoise(p / 6.5 + 4.0), grain = MassGrain(p, footprint), wander = 0.6 * patch + 0.4 * grain;
    int seed = (int)page.bedded.y;
    float level = p.y - page.laid.z * p.x - page.laid.w * p.z;
    float swell = page.bedded.x * LayerNoise(p.xz / LayerSwellWide, LayerSwellSalt + 16 * seed);
    float3 frame = float3(LayerEast * p.x + LayerNorth * p.z + page.high.x * p.y, level - swell, LayerEast * p.z - LayerNorth * p.x + page.high.y * p.y);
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
        float2 thin = float2(0.5, 1.0);
        [branch] if (!faced) thin = LayerBeds(level + 0.1 * patch, 0.42, 521);
        float kind = frac(LayerHigh(mine) + 0.16 * bed.x), seenBed = RockSeen(1.9, footprint), seenThin = RockSeen(0.42, footprint);
        half3 tint = kind < 0.45 ? half3(1.3, 0.93, 0.76) : kind < 0.8 ? half3(1.2, 1.0, 0.74) : half3(1.09, 1.0, 0.87);
        tint = lerp(half3(1.17, 0.98, 0.8), tint, saturate(0.62 + 0.75 * broad));
        c = dot(stone.old, 0.333) * tint * half3(page.way.z, 0.88, page.way.w) * (1.0 + page.lined.w * (2.0 * LayerLow(mine) - 1.0) + 0.12 * broad + 0.1 * patch);
        c *= 1.0 + 0.5 * (bed.x - 0.5) * seenBed * saturate(0.7 + patch) + 0.34 * (thin.x - 0.5) * seenThin;
        [branch] if (faced)
        {
            float roofed = (here.layer & 1) == 0 ? 1.0 : 0.0;
            half3 weathered = half3(1.0, 0.985, 0.94), warm = half3(1.24, 1.03, 0.76);
            c = dot(stone.old, 0.333) * lerp(weathered, warm, saturate(0.22 + 0.62 * roofed * smoothstep(0.4, 0.1, footprint) + 0.5 * broad + 0.25 * patch))
                * (1.0 + 0.1 * (2.0 * LayerLow(mine) - 1.0) + 0.1 * broad + 0.08 * patch);
            c *= 1.0 + 0.12 * (bed.x - 0.5) * seenBed * saturate(0.6 + patch);
        }
        float2 line0 = saturate(1.0 - float2(bed.y, thin.y) / max(float2(0.07, 0.025), 0.7 * footprint)) * saturate(float2(0.14, 0.05) / max(footprint, 0.02));
        c *= (1.0 - (faced ? 0.3 * saturate(0.4 + 1.5 * patch) : 0.45) * line0.x * upright) * (1.0 - 0.36 * line0.y * upright * saturate(0.6 + patch));
        float notched = step(0.01, here.soft) * smoothstep(here.soft + 0.5 * footprint, here.soft - 0.5 * footprint, here.up) * min(1.0, 1.3 * here.soft / footprint);
        c *= 1.0 - 0.5 * upright * smoothstep(0.05, 0.14, footprint) * notched;
    }
    else if (massive) c = dot(stone.old, 0.333) * lerp(half3(1.62, 1.22, 0.92), half3(1.32, 1.2, 1.02), saturate(0.5 + 0.9 * patch)) * (1.0 + 0.2 * broad + 0.14 * patch);
    else
    {
        c = lerp(c, dot(c, 0.333) * (hollowed ? lerp(half3(0.72, 1.12, 1.0), half3(0.84, 1.1, 1.16), hue) : lerp(half3(1.3, 0.96, 0.7), half3(1.02, 1.0, 0.94), hue)), hollowed ? 0.85 : 0.7);
        float seam = LayerBeds(frame.y + 0.5 * patch, 3.3, 523).y;
        c *= 1.0 - 0.3 * upright * saturate(0.2 + 1.3 * patch + broad) * (1.0 - smoothstep(0.05, 0.05 + max(0.08, footprint), seam)) * saturate(0.24 / max(footprint, 0.05));
    }
    c *= 1.0 + 0.16 * LayerFar(p + 0.5 * float3(p.y, 0.0, -p.y));
    c *= 1.0 + (massive ? 0.2 : faced ? 0.12 : 0.42) * tone + (faced ? 0.08 : 0.3) * split * finer;

    float torn = saturate(0.75 + 1.5 * patch + 0.5 * grain);
    float crack = MassCrack(great, n, massive ? 0.12 : page.way.y, footprint, saturate(0.55 + torn)), minor = split * MassCrack(lesser, n, 0.035, footprint, torn);
    float cracked = max(crack, 0.75 * minor), near = split * (1.0 - smoothstep(0.0, 0.5, lesser.edge));
    c *= (1.0 - 0.62 * cracked * lerp(0.6, 1.0, upright)) * (1.0 - 0.12 * near);

    RockMiddle middle = RockMiddleAt(p, n, float2(0.35 * broad, 0.5 * patch), footprint);
    float runs, seeps = smoothstep(-0.25, 0.45, broad + 0.5 * patch), ivied = 0.0;
    [branch] if (faced)
    {
        float share = here.up / here.thick, falls = ((here.layer & 1) == 0 ? 0.12 : 1.0) * smoothstep(0.45, 1.0, upright) * (1.0 - fresh);
        float2 run = p.xz + 0.3 * float2(patch, broad) + 0.35 * middle.bump.xz + 0.16 * grain * float2(1.0, -1.0);
        float fallen = here.thick - here.up, parched = max(-0.25, 0.12 - 0.95 * broad), ragged = 0.07 * grain - 0.06 * middle.shade;
        RockStreak wide = StreakAt(run, 1.9, StreakSalt, fallen, here.thick, parched, ragged, footprint), narrow = StreakAt(run, 0.6, StreakSalt + 1, fallen, here.thick, parched + 0.1, ragged, footprint);
        runs = 2.0 * wide.wets - 1.0;
        narrow.wets *= RockSeen(0.6, footprint);
        float dimmed = page.watered.x * falls;
        c *= 1.0 + 0.16 * falls * max(wide.rim, narrow.rim * RockSeen(0.6, footprint));
        c = lerp(c, StreakColour(stone, wide.kind), dimmed * wide.wets * (wide.kind < 0.78 ? 1.0 : 0.6));
        c = lerp(c, StreakColour(stone, narrow.kind), dimmed * 0.75 * narrow.wets);
        c *= 1.0 - 0.18 * falls * upright;
        float ledge = max(smoothstep(0.35, 1.0, share), 0.8 * smoothstep(0.35, 0.0, here.up / 3.0));
        float hangs = RockNoise(float3(p.x / 1.7, (p.y + 1.5 * patch) / 4.1, p.z / 1.7) + 55.0) + 0.8 * patch + 1.7 * broad + 0.75 * grain;
        ivied = smoothstep(0.85, 1.65, hangs + 0.5 * ledge - 0.3 + 1.1 * grain) * smoothstep(4.0, 9.0, above) * (1.0 - fresh) * smoothstep(-0.35, 0.0, n.y);
    }
    else
    {
        float sways = 5.0 * RockNoise(p / float3(9.0, 7.0, 9.0) + 23.0) + 1.6 * RockNoise(p / float3(3.1, 2.3, 3.1) + 41.0);
        float3 leant = p + float3(0.24, 0.0, -0.18) * p.y + float3(sways, 0.0, 0.8 * sways);
        runs = RockNoise(float3(leant.x / 3.1, p.y / 17.0, leant.z / 3.1)) + 0.4 * RockNoise(float3(leant.x / 0.9, p.y / 7.0, leant.z / 0.9) + 8.0) * RockSeen(0.9, footprint);
        float wetted = saturate(0.3 + 1.1 * runs) * upright * lerp(0.3, 0.9, seeps);
        c = lerp(c, stone.dark, page.watered.x * 0.75 * wetted * (1.0 - fresh));
    }
    [branch] if (!massive && !bedded)
    {
        float rusted = smoothstep(0.25, 0.75, RockNoise(p / float3(9.0, 3.0, 9.0) + 51.0) + 0.3 * grain) * (1.0 - fresh);
        c = lerp(c, stone.rust * (1.0 + 0.3 * patch + 0.3 * grain), 0.55 * rusted);
    }
    c = lerp(c, stone.pale * (0.9 + 0.2 * patch), 0.94 * fresh);
    [branch] if (!massive && !bedded && !hollowed)
    {
        float mossed = smoothstep(0.0, 0.5, RockNoise(p / float3(4.3, 7.0, 4.3) + 33.0) + 0.5 * broad + 0.35 * grain) * saturate(0.5 + 0.6 * n.y) * smoothstep(6.0, 13.0, above) * (1.0 - fresh);
        c = lerp(c, half3(0.07, 0.088, 0.024) * (1.0 + 0.5 * grain), 0.6 * mossed * page.watered.x);
    }
    [branch] if (massive)
    {
        float specks = RockNoise(p / 0.055 + 13.0) * RockSeen(0.055, footprint);
        c *= 1.0 + 0.45 * smoothstep(0.2, 0.7, specks) - 0.35 * smoothstep(0.25, 0.7, -specks);
    }
    float fine = 0.0;
    [branch] if (footprint < 0.027) fine = MassFine(p, footprint);
    c *= (1.0 + (faced ? 0.2 : 0.36) * grain + (faced ? 0.24 : 0.5) * fine) * (1.0 - (faced ? 0.08 : 0.4) * smoothstep(0.1, 0.55, -fine));

    float dry = saturate(1.1 * lies * (0.6 + 0.45 * n.y)), damp = saturate(1.0 - lies + 0.3 * seeps);
    [branch] if (!faced)
    {
        float lichen = smoothstep(0.1, 0.6, 0.75 * RockNoise(p / 3.7 + 11.0) + 0.6 * grain) * dry * (1.0 - fresh) * smoothstep(7.0, 16.0, above) * page.watered.x;
        c = lerp(c, dot(stone.old, 0.333) * (massive ? half3(1.9, 1.75, 1.0) : half3(2.1, 2.0, 1.45)), (massive ? 0.6 : 0.3) * lichen * RockSeen(1.5, footprint));
    }
    float rim = look.y * (1.0 - fresh) * smoothstep(-0.5, 0.2, wander + 0.4 * runs);
    c = lerp(c, stone.rust * half3(0.62, 0.6, 0.55), 0.75 * rim * upright);
    float lodged = max(crack, 0.6 * minor) * smoothstep(-0.2, 0.5, n.y + 0.4 * wander) * (bedded ? 0.3 : 0.8);
    float grass = max(smoothstep(0.5, 0.78, n.y + 0.2 * patch + 0.12 * grain + 0.1 * seeps), lodged) * smoothstep(4.5, 9.0, above + 2.0 * patch) * (1.0 - 0.95 * fresh);
    [branch] if (hollowed) grass *= smoothstep(0.25, 0.6, RockNoise(p / 1.7 + 71.0) + 0.5 * patch + 0.3 * grain);
    half3 turf = lerp(stone.turfPale, stone.turfDeep, saturate(0.25 + 0.6 * seeps + 0.4 * patch)) * (1.0 + 0.5 * grain);
    half3 soil = lerp(half3(0.085, 0.066, 0.043), stone.rust, bedded ? 0.7 : 0.25) * (1.0 + 0.5 * grain);
    float limed = 0.0;
    [branch] if (!faced)
    {
        limed = saturate(RockNoise(p / float3(31.0, 19.0, 31.0) + 60.0) * 2.6 + page.watered.w - 1.0) * smoothstep(9.0, 16.0, above) * smoothstep(190.0, 120.0, above) * (1.0 - fresh);
        limed *= max(smoothstep(-0.1, 0.45, -runs + 0.2 * patch) * upright * 0.5, 0.8 * smoothstep(0.55, 0.8, n.y) * saturate(0.5 + patch));
        c = lerp(c, half3(0.62, 0.6, 0.53), 0.75 * limed);
    }
    float lying = smoothstep(0.42, 0.7, n.y + 0.14 * patch) * smoothstep(4.0, 7.0, above) * (1.0 - fresh);
    c = lerp(c, soil, (massive ? 0.35 : faced ? 0.3 : 0.65) * lying);
    c = lerp(c, turf, grass * (1.0 - 0.7 * limed));
    float bare = 1.0 - grass;

    float strong_ = massive ? 0.4 : faced ? 0.42 : 0.8;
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
    c = lerp(c, lerp(half3(0.022, 0.04, 0.01), half3(0.075, 0.105, 0.028), saturate(0.45 + 0.8 * grain + 0.5 * n.y)) * (1.0 + 0.8 * fine), 0.85 * ivied);
    c *= lerp(faced ? 0.45 : 0.6, 1.05, lies);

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
    float3 rise = float3(MassGrain(p + float3(e, 0, 0), footprint), MassGrain(p + float3(0, e, 0), footprint), MassGrain(p + float3(0, 0, e), footprint)) - grain;
    r.bump = rise / e * ((faced ? 0.07 : 0.13) * lerp(1.0, 0.6, close)) + middle.bump;
    [branch] if (footprint < 0.027)
        r.bump += (float3(MassFine(p + float3(0.007, 0, 0), footprint), MassFine(p + float3(0, 0.007, 0), footprint), MassFine(p + float3(0, 0, 0.007), footprint)) - fine) * (faced ? 0.6 : 1.1);
    return r;
}

#endif
