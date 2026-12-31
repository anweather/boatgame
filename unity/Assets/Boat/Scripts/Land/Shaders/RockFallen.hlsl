// The great fall's rock on any cliff, painted (654, -fall-rock), by the same sums its shape is made by (LandPlan/FallBeds.cs, function for function and
// number for number; FallBedsTests compares the files): which bed a place lies in and which block of it, and how the blocks beside, over and under it
// stand, so that a crack is dark in the corner behind an edge and the edge that stands out is broken pale, as at the fall (GreatRock.hlsl). Each block a
// tone of its own; the bed that crumbles dark and in leaves; rust where water seeps, soil and moss in corners, grass on the ledges, a wet band at the
// sea. Whatever is finer than a dot fades before it can shimmer: leaves, then cracks, then blocks, then thin beds. Only for _ROCK_FALLEN.
#ifndef BOAT_ROCK_FALLEN
#define BOAT_ROCK_FALLEN

static const int FallBedSalt = 551, FallLineSalt = 552, FallWideSalt = 553, FallStandSalt = 554, FallBaySalt = 555, FallLeanSalt = 556, FallCalmSalt = 557, FallMassSalt = 558, FallMany = 8;
static const float FallPack = 15.0, FallWave = 0.7, FallWaveWide = 13.0, FallOwnLines = 0.55, FallBayWide = 13.0, FallBayFrom = 0.3, FallBayBy = 0.25, FallCalmWide = 29.0, FallCalmTall = 19.0, FallCalmFrom = 0.16, FallCalmBy = 0.35, FallCalmKeeps = 0.15, FallCrumblesShare = 0.6, FallLeans = 1.3, FallMassWide = 11.0, FallMassLeanEast = 0.42, FallMassLeanNorth = -0.3, FallMassBack = 3.2, FallWanders = 0.35, FallWandersTall = 2.3, FallStep = 0.55;
static const float FallTalls[8] = { 4.6, 1.5, 0.7, 2.3, 1.3, 0.6, 2.7, 1.1 };

struct FallBed
{
    int bed, lines, kind;
    float up, tall, wide, shift, level, middle;
    float2 lean;
};

struct FallBlock
{
    int i, j;
    float wide, near, mass, massNear;
    float2 at;
    int besideI, besideJ;
};

float FallTallOf(uint own, int m)
{
    return FallTalls[(m + (int)(own >> 24)) & 7] * (0.7 + 0.085 * (float)(own >> (uint)(3 * m) & 7u));
}

FallBed FallBedOf(int pack, int at, uint own, int seed)
{
    FallBed b = (FallBed)0;
    int slot = (at + (int)(own >> 24)) & 7;
    b.bed = pack * FallMany + at;
    b.kind = slot == 0 ? 0 : slot == 4 && LayerHigh(own * 0x9E3779B1u) < FallCrumblesShare ? 2 : 1;
    return b;
}

void FallLines(inout FallBed b, int pack, int at, int seed)
{
    bool alone = b.kind == 2 || b.kind == 1 && LayerLow(LayerHash(b.bed, seed, FallLineSalt)) < FallOwnLines;
    b.lines = alone ? b.bed : -1 - 2 * pack - (at >> 2);
    uint wide = LayerHash(b.lines, seed, FallWideSalt), lean = LayerHash(b.lines, seed, FallLeanSalt);
    float some = LayerLow(wide);
    b.wide = !alone ? 4.8 + 3.6 * some : b.kind == 2 ? 0.9 + 0.5 * some : 0.7 + b.tall * (0.8 + 1.9 * some * some);
    b.lean = FallLeans * float2(LayerLow(lean) - 0.4, LayerHigh(lean) - 0.6);
    b.shift = 7.0 * LayerHigh(wide);
}

FallBed FallBedAt(float level, int seed, out FallBed next, out float edge)
{
    int pack = (int)floor(level / FallPack), at = 0;
    uint own = LayerHash(pack, seed, FallBedSalt);
    float whole = 0.0;
    [unroll] for (int m = 0; m < FallMany; m++) whole += FallTallOf(own, m);
    float on = (level - pack * FallPack) * (whole / FallPack), from = 0.0, run = 0.0;
    [unroll] for (int k = 0; k < FallMany - 1; k++)
    {
        run += FallTallOf(own, k);
        if (on >= run)
        {
            at = k + 1;
            from = run;
        }
    }
    float scale = FallPack / whole;
    FallBed b = FallBedOf(pack, at, own, seed);
    b.tall = FallTallOf(own, at) * scale;
    b.up = (on - from) * scale;
    b.level = level - (pack + 0.5) * FallPack;
    b.middle = pack * FallPack + (from + 0.5 * FallTallOf(own, at)) * scale;
    FallLines(b, pack, at, seed);
    bool over = b.up > 0.5 * b.tall;
    int beside = at + (over ? 1 : -1), pack2 = beside < 0 ? pack - 1 : beside > 7 ? pack + 1 : pack;
    beside &= 7;
    [branch] if (pack2 != pack)
    {
        own = LayerHash(pack2, seed, FallBedSalt);
        whole = 0.0;
        [unroll] for (int q = 0; q < FallMany; q++) whole += FallTallOf(own, q);
        scale = FallPack / whole;
    }
    next = FallBedOf(pack2, beside, own, seed);
    next.tall = FallTallOf(own, beside) * scale;
    next.level = level - (pack2 + 0.5) * FallPack;
    next.up = over ? 0.0 : next.tall;
    FallLines(next, pack2, beside, seed);
    edge = over ? b.tall - b.up : b.up;
    return b;
}

float FallLine(int i, int lines, int which)
{
    return i + LayerLineStrays * (LayerLow(LayerHash(i, lines, FallLineSalt + 16 * (which + 1))) - 0.5);
}

int FallBetween(float v, int lines, int which, out float from, out float to)
{
    int i = (int)floor(v);
    from = FallLine(i, lines, which);
    to = FallLine(i + 1, lines, which);
    if (v < from)
    {
        i--;
        to = from;
        from = FallLine(i, lines, which);
    }
    else if (v >= to)
    {
        i++;
        from = to;
        to = FallLine(i + 1, lines, which);
    }
    return i;
}

FallBlock FallBlockAt(FallBed b, float3 p, float3 n)
{
    float deep = b.wide * LayerBlockLong, u0, u1, v0, v1, strays = FallWanders * LayerNoise(float2(b.level / FallWandersTall, (p.x + p.z) / 7.0), FallLeanSalt + 32);
    float u = (LayerEast * p.x + LayerNorth * p.z + b.lean.x * b.level + strays) / b.wide + b.shift, v = (LayerEast * p.z - LayerNorth * p.x + b.lean.y * b.level - strays) / deep - b.shift;
    FallBlock f;
    f.i = FallBetween(u, b.lines, 0, u0, u1);
    f.j = FallBetween(v, b.lines, 1, v0, v1);
    float middle = b.middle - FallPack * floor(b.middle / FallPack) - 0.5 * FallPack;
    float2 to = float2((0.5 * (u0 + u1) - b.shift) * b.wide, (0.5 * (v0 + v1) + b.shift) * deep) - b.lean * middle;
    f.at = float2(LayerEast * to.x - LayerNorth * to.y, LayerEast * to.y + LayerNorth * to.x);
    f.wide = min((u1 - u0) * b.wide, (v1 - v0) * deep);
    float2 facing = float2(LayerEast * n.x + LayerNorth * n.z, LayerEast * n.z - LayerNorth * n.x);
    float2 off = float2(min(u - u0, u1 - u) * b.wide, min(v - v0, v1 - v) * deep) / sqrt(max(1.0 - facing * facing, 0.04)) + 9.0 * step(0.9, abs(facing));
    bool first = off.x < off.y;
    f.near = min(off.x, off.y);
    f.besideI = f.i + (first ? (u - u0 < u1 - u ? -1 : 1) : 0);
    f.besideJ = f.j + (first ? 0 : (v - v0 < v1 - v ? -1 : 1));
    float whole = b.middle - middle + b.level, a0, a1, c0, c1, broad = FallMassWide * LayerBlockLong;
    float a = (LayerEast * p.x + LayerNorth * p.z + FallMassLeanEast * whole + 2.0 * strays) / FallMassWide, c = (LayerEast * p.z - LayerNorth * p.x + FallMassLeanNorth * whole - 2.0 * strays) / broad;
    int k = FallBetween(a, 0, 2, a0, a1), l = FallBetween(c, 0, 3, c0, c1);
    float set = LayerHigh(LayerHash(k, l, FallMassSalt));
    f.mass = FallMassBack * set * set;
    float2 edge = float2(min(a - a0, a1 - a) * FallMassWide, min(c - c0, c1 - c) * broad) / sqrt(max(1.0 - facing * facing, 0.04)) + 9.0 * step(0.9, abs(facing));
    f.massNear = min(edge.x, edge.y);
    f.i = 64 * f.i + (k & 63);
    f.j = 64 * f.j + (l & 63);
    f.besideI = 64 * f.besideI + (k & 63);
    f.besideJ = 64 * f.besideJ + (l & 63);
    return f;
}

float FallBay(float2 at, int seed)
{
    return saturate((LayerNoise(at / FallBayWide, FallBaySalt + 16 * seed) - FallBayFrom) / FallBayBy);
}

float FallCalm(float3 q, float level, int seed)
{
    float along = LayerEast * q.x + LayerNorth * q.z, across = LayerEast * q.z - LayerNorth * q.x;
    return saturate((LayerNoise(float2((along + 0.35 * level) / FallCalmWide, level / FallCalmTall + across / (1.3 * FallCalmWide)), FallCalmSalt + 16 * seed) - FallCalmFrom) / FallCalmBy);
}

float FallBedBack(int bed, int kind, int seed)
{
    float own = LayerHigh(LayerHash(bed, seed, FallBedSalt + 16));
    return kind == 0 ? 0.15 * own : kind == 2 ? 0.75 + 0.5 * own : 0.75 * own;
}

float FallBlockBack(FallBed b, int i, int j, float wide, float bay, out uint own)
{
    own = LayerHash(i + 131 * b.bed, j, FallStandSalt);
    float set = LayerLow(own), back = set * set * (b.kind == 0 ? 0.7 : b.kind == 2 ? 0.5 : 0.35 + 0.25 * b.tall);
    float gone = (b.kind == 0 ? 0.07 : 0.14) + 0.5 * bay;
    return LayerHigh(own) < gone ? back + clamp(0.55 * wide, 0.4, b.kind == 0 ? 2.4 : 1.5) : back;
}

float FallStepped(float back)
{
    return FallStep * floor(back / FallStep + 0.5);
}

float FallEdge(float own, float other)
{
    return own - other > 0.06 ? saturate(0.5 + 2.0 * (own - other)) : other - own > 0.06 ? -saturate(4.0 * (other - own)) : 0.45;
}

float3 FallSheet(float2 p, float z)
{
    float2 i = floor(p), f = p - i, t = f * f * (3.0 - 2.0 * f), d = 6.0 * f * (1.0 - f);
    float a = RockHash(float3(i, z)), b = RockHash(float3(i + float2(1, 0), z)), c = RockHash(float3(i + float2(0, 1), z)), e = RockHash(float3(i + 1.0, z)), k = a - b - c + e;
    return float3(a + (b - a) * t.x + (c - a) * t.y + k * t.x * t.y, d * float2(b - a + k * t.y, c - a + k * t.x));
}

float3 FallTurned(float3 p)
{
    p.y *= 1.7;
    return float3(0.36 * p.x + 0.48 * p.y - 0.8 * p.z, -0.8 * p.x + 0.6 * p.y, 0.48 * p.x + 0.64 * p.y + 0.6 * p.z);
}

float FallGrain(float3 p, float footprint)
{
    return RockGrain(FallTurned(p), 1.4 * footprint);
}

float FallFine(float3 p, float footprint)
{
    return RockFine(FallTurned(p), 1.4 * footprint);
}

BrokenRock FallenRockOf(BrokenStone stone, RockPage page, float3 p, float3 n, float4 look, float lies, float footprint)
{
    [branch] if (look.w > 0.75) return BrokenRockOf(stone, p, n, look, lies, footprint);
    BrokenRock r;
    int seed = (int)page.bedded.y;
    float fresh = look.x, above = p.y, upright = saturate(1.25 - 1.3 * abs(n.y));
    float broad = RockNoise(p / float3(19.0, 26.0, 19.0)), patch = RockNoise(p / 6.5 + 4.0), grain = FallGrain(p, footprint);
    float level = p.y - page.laid.z * p.x - page.laid.w * p.z - page.bedded.x * LayerNoise(p.xz / LayerSwellWide, LayerSwellSalt + 16 * seed) - FallWave * LayerNoise(p.xz / FallWaveWide, FallLeanSalt + 16);
    float grown = page.laid.x / FallPack;
    level /= grown;
    float3 q = p / grown;
    FallBed over;
    float bedEdge;
    FallBed bed = FallBedAt(level, seed, over, bedEdge);
    FallBlock block = FallBlockAt(bed, q, n);
    float bay = FallBay(grown * block.at, seed), some = 1.0 - (1.0 - FallCalmKeeps) * (1.0 - bay) * FallCalm(float3(block.at.x, 0.0, block.at.y), bed.middle, seed), seenBed = RockSeen(grown * bed.tall, footprint), seenBlock = some * RockSeen(grown * min(block.wide, bed.tall), footprint), inner = 0.0, outer = 0.0, crack = 0.0;
    uint own;
    float stands = FallStepped(some * (FallBedBack(bed.bed, bed.kind, seed) + grown * FallBlockBack(bed, block.i, block.j, block.wide, bay, own)));
    float tone = LayerLow(own * 0x9E3779B1u), other = LayerHigh(own * 0x9E3779B1u), soft = bed.kind == 2 ? 1.0 : bed.tall < 0.85 ? 0.45 : 0.0;
    float bends = 0.05 * grain, dies = smoothstep(-0.35, 0.3, RockNoise(p / 3.1 + 17.0) + 0.5 * patch);
    [branch] if (footprint < 0.35)
    {
        uint unused;
        FallBlock next = FallBlockAt(over, q, n);
        float overStands = FallStepped(some * (FallBedBack(over.bed, over.kind, seed) + grown * FallBlockBack(over, next.i, next.j, next.wide, bay, unused)));
        float besideStands = FallStepped(some * (FallBedBack(bed.bed, bed.kind, seed) + grown * FallBlockBack(bed, block.besideI, block.besideJ, block.wide, bay, unused)));
        float bedCut = FallEdge(stands, overStands), sideCut = FallEdge(stands, besideStands) * (bed.kind == 2 ? 0.6 : 1.0), blur = max(0.02, 0.7 * footprint);
        float2 off = max(grown * float2(bedEdge, block.near) + bends, 0.0), wide = 0.02 + 0.05 * float2(tone, other), lined = saturate(1.0 - (off - wide) / blur) * saturate((wide + 0.5 * blur) / max(footprint, 0.04));
        float2 cuts = float2(bedCut, sideCut), deep = exp(-off / 0.22) * saturate(cuts) * RockSeen(0.5, footprint), lips = saturate(1.0 - off / (0.09 + 0.12 * tone)) * saturate(-cuts) * RockSeen(0.16, footprint);
        crack = max(lined.x * (0.75 + 0.25 * sign(cuts.x)), lined.y * (0.7 + 0.3 * sign(cuts.y))) * upright * lerp(0.45, 1.0, some) * lerp(0.15, 1.0, dies);
        crack = max(crack, 0.9 * upright * saturate(1.0 - (grown * block.massNear + bends - 0.05) / blur) * saturate((0.05 + 0.5 * blur) / max(footprint, 0.04)));
        inner = max(deep.x, deep.y) * upright * some;
        outer = max(lips.x, lips.y) * some;
    }
    float2 leans = 0.0;
    float leaves = 0.5, sheets = 0.5, along = abs(n.x) > abs(n.z) ? p.z : p.x;
    [branch] if (footprint < 0.12)
    {
        float seenWide = RockSeen(0.18, footprint), seenThin = RockSeen(0.05, footprint);
        float3 wide = FallSheet(float2(along * 0.9 + 40.0 * tone, grown * level * 5.5), 3.0), thin = FallSheet(float2(along * 2.6, grown * level * 21.0 + 2.0 * wide.x), 5.0);
        sheets = lerp(0.5, wide.x, seenWide);
        leaves = lerp(0.5, thin.x, seenThin);
        leans = (float2(0.9, 5.5) * wide.yz * (0.045 * seenWide) + float2(2.6, 21.0) * thin.yz * (0.011 * seenThin)) * lerp(0.45, 1.0, soft) * upright;
    }
    float2 thin0 = LayerBeds(grown * level + 0.12 * patch, 0.55, 521);
    float seenLines = RockSeen(0.55, footprint), lines0 = saturate(1.0 - thin0.y / max(0.025, 0.7 * footprint)) * saturate(0.05 / max(footprint, 0.02)) * upright * saturate(0.55 + patch);
    float told = lerp(0.5, tone, seenBlock), bedTone = LayerLow(LayerHash(bed.bed, seed, LayerReliefSalt)) - 0.5;
    half3 c = stone.old * (0.8 + 0.46 * told + 0.18 * broad + 0.1 * patch) * (0.8 + 0.3 * sheets + 0.12 * leaves) * (1.0 + 0.3 * (thin0.x - 0.5) * seenLines) * (1.0 - 0.45 * lines0);
    half3 shale = stone.rust * (0.7 + 0.5 * told + 0.2 * broad) * (0.62 + 0.36 * sheets + 0.42 * leaves);
    c = lerp(c, shale, soft * seenBed) * (1.0 + page.lined.w * bedTone * seenBed);
    float hue = LayerHigh(LayerHash(bed.bed, seed, LayerReliefSalt));
    c *= lerp(1.0, hue < 0.4 ? half3(1.16, 0.95, 0.82) : hue < 0.75 ? half3(1.06, 1.02, 0.9) : half3(0.93, 0.97, 1.0), 0.8 * seenBed);
    c = lerp(c, dot(c, 0.333) * (other > 0.5 ? half3(1.12, 1.0, 0.84) : half3(0.98, 1.0, 1.02)), 0.4 * seenBlock);
    c *= 1.0 + 0.14 * LayerFar(p);
    float fine = 0.0;
    [branch] if (footprint < 0.027) fine = FallFine(p, footprint);
    c *= (1.0 + 0.24 * grain + 0.3 * fine) * (1.0 - 0.3 * smoothstep(0.1, 0.55, -fine));
    float runs = RockNoise(float3(p.x / 2.3, p.y / 46.0, p.z / 2.3)) + 0.6 * RockNoise(float3(p.x / 0.8, p.y / 19.0, p.z / 0.8) + 8.0) * RockSeen(0.8, footprint);
    float seeps = smoothstep(0.35, 0.95, runs + 0.4 * broad) * upright * (1.0 - fresh);
    c = lerp(c, half3(0.21, 0.1, 0.04) * (0.8 + 0.5 * grain), 0.4 * seeps * smoothstep(0.1, 0.5, patch));
    c = lerp(c, stone.dark, page.watered.x * upright * (1.0 - fresh) * saturate(-0.05 + 0.85 * runs + 0.6 * broad));
    c = lerp(c, stone.pale * (0.9 + 0.2 * patch), 0.9 * fresh);
    float dry = saturate(1.1 * lies * (0.6 + 0.45 * n.y));
    c = lerp(c, dot(stone.old, 0.333) * half3(1.9, 1.8, 1.3), 0.32 * dry * smoothstep(0.1, 0.6, 0.75 * RockNoise(p / 3.7 + 11.0) + 0.6 * grain) * (1.0 - fresh) * smoothstep(7.0, 16.0, above) * RockSeen(1.5, footprint));
    c = lerp(c, stone.pale * (0.85 + 0.3 * grain), 0.5 * smoothstep(0.35, 0.75, outer + 0.4 * grain));
    c *= (1.0 - 0.72 * crack) * (1.0 - 0.62 * inner);
    float grass = smoothstep(0.55, 0.8, n.y + 0.16 * patch + 0.12 * grain) * smoothstep(4.5, 9.0, above + 2.0 * patch) * (1.0 - 0.95 * fresh);
    float lodged = saturate(0.8 * inner + saturate(1.0 - 1.9 * lies)) * smoothstep(-0.3, 0.45, n.y + 0.5 * patch + 0.4 * grain) * smoothstep(3.0, 8.0, above) * (1.0 - fresh);
    c = lerp(c, lerp(half3(0.05, 0.043, 0.026), half3(0.045, 0.062, 0.02), smoothstep(-0.2, 0.4, patch + 0.4 * grain)), 0.5 * lodged);
    c = lerp(c, lerp(stone.turfPale, stone.turfDeep, saturate(0.45 + 0.6 * patch)) * (1.0 + 0.5 * grain), grass);
    float bare = 1.0 - grass;
    c *= lerp(0.6, 1.05, lies);
    float band = 1.9 + 0.7 * patch + 0.5 * RockNoise(p / 1.1);
    band = lerp(band, 0.08 + 0.12 * patch + 0.2 * RockNoise(p / 0.4), stone.lee);
    r.wet = 1.0 - smoothstep(band - lerp(0.5, 0.12, stone.lee), band + lerp(0.35, 0.22, stone.lee), above);
    c = lerp(c, stone.dark * 0.28 * (1.0 + 0.6 * grain), 0.9 * r.wet);
    c = lerp(c, half3(0.02, 0.026, 0.008), 0.8 * (1.0 - smoothstep(0.1, 0.8, above + 0.4 * patch + 0.6 * stone.lee)));
    r.wet = max(r.wet, 0.3 * seeps * bare);
    r.colour = max(c, 0.004);
    float e = max(0.05, footprint * 0.7);
    float3 rise = float3(FallGrain(p + float3(e, 0, 0), footprint), FallGrain(p + float3(0, e, 0), footprint), FallGrain(p + float3(0, 0, e), footprint)) - grain;
    r.bump = rise / e * 0.06 + bare * float3(abs(n.x) > abs(n.z) ? 0.0 : leans.x, leans.y, abs(n.x) > abs(n.z) ? leans.x : 0.0);
    [branch] if (footprint < 0.027)
        r.bump += (float3(FallFine(p + float3(0.007, 0, 0), footprint), FallFine(p + float3(0, 0.007, 0), footprint), FallFine(p + float3(0, 0, 0.007), footprint)) - fine) * 0.8;
    return r;
}

#endif
