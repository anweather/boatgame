// A cliff built as its rock was laid, painted (#1660), by the same sums its shape is made by (LandPlan/StoneLayers.cs, function for function and number
// for number; StoneLayersTests compares the files): which layer a place lies in and how far up it, which column, block or plate it belongs to and how near
// its joint with the next. Each layer a shade of its own; its soft foot; dark runs of water down from the soft foot of the layer over it, and in a wet
// rock a thread of water down a gully; the flints' or the bedding's fine dark lines; grass on the steps, lichen, birds' white, a wet band at the sea. The
// page of numbers comes from the island (LayerPage). Compiled only for a rock in layers (_ROCK_LAYERS); beside a worn
// gorge (_ROCK_GORGE_LAYERS) without what basalt has not: gorges lie on jungles alone, and those are basalt.
#ifndef BOAT_ROCK_LAYERS
#define BOAT_ROCK_LAYERS

static const float LayerRowApart = 0.866, LayerStrays = 0.5, LayerLineStrays = 0.85, LayerSwellWide = 90.0, LayerEast = 0.8, LayerNorth = 0.6;
static const float LayerBlockLong = 1.35, LayerSoftMost = 0.3, LayerTopShare = 0.16, LayerGullyApart = 41.0;
static const int LayerEdgeSalt = 501, LayerSwellSalt = 502, LayerColumnSalt = 503, LayerBlockSalt = 504, LayerReliefSalt = 505;
static const int LayerGullySalt = 507, LayerCleftSalt = 512, LayerSoftSalt = 510, LayerStepSalt = 513, LayerLedgeSalt = 516;
static const float LayerGeoShare = 0.17, LayerCleftShare = 0.38, LayerTwiceWide = 0.62, LayerTwiceHigh = 0.3, LayerFlintStrays = 0.58;

struct RockPage
{
    float4 laid, bedded, parted, lined, watered;
    #if defined(_ROCK_FLOWS) || defined(_ROCK_MASSES)
    float4 low, high, way, worn;
    #endif
};

struct LayerHere
{
    #ifdef _ROCK_FLOWS
    float wide, shift;
    #endif
    int layer, edge;
    uint block;
    float up, thick, soft, stone, top;
};

struct LayerJoint
{
    float2 off, toward;
    float joint, own, drawn;
    #ifdef _ROCK_FLOWS
    uint cell;
    #endif
};

uint LayerHash(int i, int j, int k)
{
    uint h = 0xBE7A0C35u ^ (uint)i * 0x85EBCA77u ^ (uint)j * 0xC2B2AE3Du ^ (uint)k * 0x27D4EB2Fu;
    h ^= h >> 15;
    h *= 0x2C1B3C6Du;
    h ^= h >> 12;
    h *= 0x297A2D39u;
    return h ^ h >> 15;
}

float LayerLow(uint h)
{
    return (h & 4095u) / 4096.0;
}

float LayerHigh(uint h)
{
    return (h >> 12 & 4095u) / 4096.0;
}

float LayerNoise(float2 at, int salt)
{
    int2 i = (int2)floor(at);
    float2 f = at - i;
    f = f * f * (3.0 - 2.0 * f);
    float4 c = float4(LayerLow(LayerHash(i.x, i.y, salt)), LayerLow(LayerHash(i.x + 1, i.y, salt)), LayerLow(LayerHash(i.x, i.y + 1, salt)), LayerLow(LayerHash(i.x + 1, i.y + 1, salt)));
    float2 row = lerp(c.xz, c.yw, f.x);
    return lerp(row.x, row.y, f.y) * 2.0 - 1.0;
}

static const float LayerRoofLeast = 0.4, LayerRoofMore = 0.2;

float LayerEdge(RockPage page, int k)
{
    #ifdef _ROCK_MASSES
    [branch] if (page.lined.y > 1.5)
    {
        uint own = LayerHash(k & ~1, (int)page.bedded.y, LayerEdgeSalt);
        return ((k & ~1) + page.laid.y * (LayerLow(own) - 0.5) + ((k & 1) == 0 ? 0.0 : LayerRoofLeast + LayerRoofMore * LayerHigh(own))) * page.laid.x;
    }
    #endif
    return (k + page.laid.y * (LayerLow(LayerHash(k, (int)page.bedded.y, LayerEdgeSalt)) - 0.5)) * page.laid.x;
}

bool LayerMissing(RockPage page, int cell, int which)
{
    #ifdef _ROCK_GORGE_LAYERS
    return false;
    #else
    return page.parted.x > 2.5 && page.parted.z > 1.0 && (cell & 1) != 0 && LayerLow(LayerHash(cell, (int)page.bedded.y, LayerCleftSalt + which)) >= LayerTwiceWide;
    #endif
}

int LayerCell(RockPage page, float v, int which)
{
    int i = (int)floor(v), salt = LayerBlockSalt + 16 * which;
    if (v < i + LayerLineStrays * (LayerLow(LayerHash(i, 0, salt)) - 0.5)) i--;
    else if (v >= i + 1 + LayerLineStrays * (LayerLow(LayerHash(i + 1, 0, salt)) - 0.5)) i++;
    return LayerMissing(page, i, which) ? i - 1 : i;
}

#ifdef _ROCK_FLOWS
#include "RockFlows.hlsl"
#else
LayerHere LayerAt(RockPage page, float3 p)
{
    uint block = 0u;
    #ifdef _ROCK_GORGE_LAYERS
    const bool steps = false;
    #else
    bool steps = page.parted.x > 2.5 && page.parted.z > 1.0;
    #endif
    float2 across = float2((LayerEast * p.x + LayerNorth * p.z) / page.parted.y, (LayerEast * p.z - LayerNorth * p.x) / (page.parted.y * LayerBlockLong));
    [branch] if (steps) block = LayerHash(LayerCell(page, across.x, 0), LayerCell(page, across.y, 1), LayerStepSalt);
    int seed = (int)page.bedded.y;
    float stepped = steps ? (page.parted.z - 1.0) * page.laid.x * (LayerLow(block) - 0.5) : 0.0;
    float level = p.y - page.laid.z * p.x - page.laid.w * p.z - page.bedded.x * LayerNoise(p.xz / LayerSwellWide, LayerSwellSalt + 16 * seed) + stepped;
    int k = (int)floor(level / page.laid.x);
    float from = LayerEdge(page, k), to = LayerEdge(page, k + 1);
    if (level < from)
    {
        k--;
        to = from;
        from = LayerEdge(page, k);
    }
    else if (level >= to)
    {
        k++;
        from = to;
        to = LayerEdge(page, k + 1);
    }
    int next = k + 1;
    [branch] if (steps && LayerHigh(LayerHash((int)(block >> 24), k >> 1, LayerStepSalt)) < LayerTwiceHigh)
    {
        k = (k >> 1) * 2;
        next = k + 2;
        from = LayerEdge(page, k);
        to = LayerEdge(page, k + 2);
    }
    LayerHere h;
    h.layer = k;
    h.up = level - from;
    h.thick = to - from;
    h.edge = h.up < 0.5 * h.thick ? k : next;
    h.block = block;
    h.soft = min(LayerSoftMost * h.thick, lerp(page.bedded.z, page.bedded.w, LayerHigh(LayerHash(k, seed, LayerEdgeSalt))));
    if (page.parted.x > 2.5 && LayerLow(LayerHash(k, seed, LayerSoftSalt)) * page.parted.w >= 1.0) h.soft = 0.0;
    float share = page.parted.z >= 1.0 ? 1.0 : clamp(page.parted.z + 1.3 * (LayerLow(LayerHash(k, seed, LayerEdgeSalt + 20)) - 0.5), 0.0, 0.95);
    h.stone = share >= 1.0 ? h.thick + 1.0 : h.soft + share * (h.thick - h.soft);
    h.top = page.parted.x < 0.5 ? h.thick - min(3.5, LayerTopShare * h.thick) : h.thick + 1.0;
    return h;
}
#endif

LayerJoint LayerColumn(float wide, float2 at)
{
    float2 q = at / wide;
    int row = (int)floor(q.y / LayerRowApart + 0.5);
    float best = 99.0, next = 99.0;
    float2 own = 0.0, beside = 0.0;
    uint mine = 0u;
    [unroll] for (int b = -1; b <= 1; b++)
    {
        int j = row + b, middle = (int)floor(q.x - 0.5 * (j & 1) + 0.5);
        [unroll] for (int a = -1; a <= 1; a++)
        {
            int i = middle + a;
            uint h = LayerHash(i, j, LayerColumnSalt);
            float2 to = float2(i + 0.5 * (j & 1) + LayerStrays * (LayerLow(h) - 0.5), (j + LayerStrays * (LayerHigh(h) - 0.5)) * LayerRowApart) - q;
            float d = dot(to, to);
            if (d < best)
            {
                next = best;
                beside = own;
                best = d;
                own = to;
                mine = h;
            }
            else if (d < next)
            {
                next = d;
                beside = to;
            }
        }
    }
    LayerJoint c;
    float apart = max(length(beside - own), 1e-3);
    c.toward = (beside - own) / apart;
    c.joint = 0.5 * (next - best) / apart * wide;
    c.off = -own;
    c.own = LayerHigh(mine * 0x9E3779B1u);
    c.drawn = 1.0;
    #ifdef _ROCK_FLOWS
    c.cell = mine;
    #endif
    return c;
}

float2 LayerLines(float v, int layer, int salt, out int cell)
{
    int i = (int)floor(v);
    float from = i + LayerLineStrays * (LayerLow(LayerHash(i, layer, salt)) - 0.5), to = i + 1 + LayerLineStrays * (LayerLow(LayerHash(i + 1, layer, salt)) - 0.5);
    cell = i;
    if (v < from)
    {
        cell = i - 1;
        return float2(1.0, from - v);
    }
    if (v >= to)
    {
        cell = i + 1;
        return float2(-1.0, v - to);
    }
    return v - from < to - v ? float2(-1.0, v - from) : float2(1.0, to - v);
}

float2 LayerJoined(RockPage page, float v, int which, out int cell)
{
    int salt = LayerBlockSalt + 16 * which;
    float2 line0 = LayerLines(v, 0, salt, cell);
    [branch] if (page.parted.z > 1.0)
    {
        cell = LayerCell(page, v, which);
        int past = LayerMissing(page, cell + 1, which) ? cell + 2 : cell + 1;
        float from = cell + LayerLineStrays * (LayerLow(LayerHash(cell, 0, salt)) - 0.5), to = past + LayerLineStrays * (LayerLow(LayerHash(past, 0, salt)) - 0.5);
        line0 = v - from < to - v ? float2(-1.0, v - from) : float2(1.0, to - v);
    }
    return line0;
}

LayerJoint LayerBlock(RockPage page, int layer, float2 at, float3 n)
{
    float wide = page.parted.y, deep = wide * LayerBlockLong;
    int i, j;
    float2 u = LayerLines((LayerEast * at.x + LayerNorth * at.y) / wide, layer, LayerBlockSalt, i), v = LayerLines((LayerEast * at.y - LayerNorth * at.x) / deep, layer, LayerBlockSalt + 16, j);
    float2 facing = float2(LayerEast * n.x + LayerNorth * n.z, LayerEast * n.z - LayerNorth * n.x), away = float2(u.y * wide, v.y * deep) / sqrt(max(1.0 - facing * facing, 0.02));
    bool first = away.x < away.y;
    LayerJoint c;
    c.joint = min(away.x, away.y);
    c.toward = first ? u.x * float2(LayerEast, LayerNorth) : v.x * float2(-LayerNorth, LayerEast);
    c.off = 0.0;
    c.own = LayerLow(LayerHash(i, j, LayerReliefSalt + 16 * layer));
    c.drawn = first ? 0.75 * step(0.45, LayerHigh(LayerHash(i, layer, LayerReliefSalt))) : 0.75 * step(0.45, LayerHigh(LayerHash(j, layer, LayerReliefSalt + 1)));
    return c;
}

#ifndef BOAT_FALLS_CLOCK
#define BOAT_FALLS_CLOCK
float _FallsClock;
#endif

LayerJoint LayerButtress(RockPage page, float2 at, float3 n, out float cleft)
{
    float wide = page.parted.y, deep = wide * LayerBlockLong;
    int i, j, seed = (int)page.bedded.y;
    float2 u = LayerJoined(page, (LayerEast * at.x + LayerNorth * at.y) / wide, 0, i), v = LayerJoined(page, (LayerEast * at.y - LayerNorth * at.x) / deep, 1, j);
    float2 facing = abs(float2(LayerEast * n.x + LayerNorth * n.z, LayerEast * n.z - LayerNorth * n.x)), away = float2(u.y * wide, v.y * deep), seen = away / sqrt(max(1.0 - facing * facing, 0.02));
    int east = i + (u.x > 0.0 ? LayerMissing(page, i + 1, 0) ? 2 : 1 : 0), north = j + (v.x > 0.0 ? LayerMissing(page, j + 1, 1) ? 2 : 1 : 0);
    float2 own = float2(LayerLow(LayerHash(east, seed, LayerCleftSalt)), LayerLow(LayerHash(north, seed, LayerCleftSalt + 1)));
    float2 half0 = 0.6 * step(own, LayerCleftShare);
    bool first = seen.x < seen.y;
    LayerJoint c;
    c.joint = min(seen.x, seen.y);
    c.toward = first ? u.x * float2(LayerEast, LayerNorth) : v.x * float2(-LayerNorth, LayerEast);
    c.off = 0.0;
    c.own = LayerLow(LayerHash(i, j, LayerReliefSalt));
    c.drawn = 1.0;
    float2 cut = (half0 - away) * step(facing, 0.75) * step(0.01, half0);
    cleft = max(cut.x, cut.y);
    return c;
}

float2 LayerBeds(float level, float wide, int salt)
{
    float v = level / wide;
    int k = (int)floor(v);
    float from = k + 0.8 * (LayerLow(LayerHash(k, 3, salt)) - 0.5), to = k + 1 + 0.8 * (LayerLow(LayerHash(k + 1, 3, salt)) - 0.5);
    if (v < from) return float2(LayerHigh(LayerHash(k - 1, 3, salt)), (from - v) * wide);
    if (v >= to) return float2(LayerHigh(LayerHash(k + 1, 3, salt)), (v - to) * wide);
    return float2(LayerHigh(LayerHash(k, 3, salt)), min(v - from, to - v) * wide);
}

float LayerFar(float3 p)
{
    return RockNoise(float3(p.x / 5.5, p.y / 21.0, p.z / 5.5) + 87.0);
}

static const float LayerHollowApart = 14.0, LayerHollowShare = 0.42, LayerHollowLeast = 2.4, LayerHollowMost = 5.2, LayerHollowAbove = 3.0, LayerHollowLopsided = 0.6, LayerHollowLumpy = 0.3;
static const int LayerHollowSalt = 514;

float3 LayerHollow(float3 p)
{
    int3 i = (int3)floor(p / LayerHollowApart);
    uint a = LayerHash(i.x, i.z, LayerHollowSalt + 64 * (i.y + 8)), b = LayerHash(i.x, i.z, LayerHollowSalt + 64 * (i.y + 8) + 32);
    float size = LayerHollowLeast + (LayerHollowMost - LayerHollowLeast) * LayerHigh(a) * LayerHigh(a), room = LayerHollowApart - 2.0 * size;
    float3 middle = (i + 0.5) * LayerHollowApart + room * (float3(LayerLow(b), (b >> 24) / 256.0, LayerHigh(b)) - 0.5), off = p - middle;
    uint c = LayerHash(i.x, i.z, LayerHollowSalt + 64 * (i.y + 8) + 16);
    float there = LayerLow(a) < LayerHollowShare && middle.y - size >= LayerHollowAbove ? 1.0 : 0.0;
    float3 pressed = off * float3(1.0 + LayerHollowLopsided * LayerLow(c), 1.0 + LayerHollowLopsided * LayerHigh(c), 1.0);
    float away = length(pressed) * (1.0 + LayerHollowLumpy * LayerNoise(float2(p.x / 3.1 + p.y / 2.3, p.z / 3.1 - p.y / 2.9), LayerHollowSalt));
    return float3(there > 0.5 ? away - size : 99.0, size, off.y / size);
}

static const float LayerGrownShare = 0.2;

float LayerGrown(LayerHere here, float3 p, float patch, float grain)
{
    float has = step(LayerLow(LayerHash(here.edge, (int)(here.block >> 8), LayerLedgeSalt)), LayerGrownShare);
    return has * smoothstep(0.0, 0.35, RockNoise(p / 1.7 + 71.0) + 0.5 * patch + 0.3 * grain);
}

BrokenRock LayeredRockOf(BrokenStone stone, RockPage page, float3 p, float3 n, float4 look, float lies, float footprint)
{
    BrokenRock r;
    #ifdef _CLIFF_FEET
    const bool heap = false;
    #else
    bool heap = look.w > 0.75;
    #endif
    #if defined(_ROCK_GORGE_LAYERS) || defined(_ROCK_FLOWS)
    const bool columned = true, plates = false, buttressed = false, bedded = false, hollowed = false, massive = false;
    page.parted.x = 0.0;
    page.lined.x = 0.0;
    #else
    bool columned = page.parted.x < 0.5, plates = page.parted.x > 1.5 && page.parted.x < 2.5, buttressed = page.parted.x > 2.5;
    bool bedded = buttressed && page.lined.y > 0.5, hollowed = buttressed && page.lined.x <= 0.0 && page.lined.z > 0.5, massive = buttressed && !bedded && !hollowed;
    #endif
    if (heap && bedded)
    {
        half3 kind = look.y < 0.45 ? half3(1.25, 0.94, 0.8) : look.y < 0.75 ? half3(1.15, 1.0, 0.78) : half3(1.07, 1.0, 0.89);
        stone.old = dot(stone.old, 0.333) * kind;
        stone.pale = lerp(stone.old, dot(stone.pale, 0.333) * kind, 0.45);
    }
    [branch] if (heap) return BrokenRockOf(stone, p, n, look, lies, footprint);
    float fresh = look.x, above = p.y, upright = saturate(1.25 - 1.3 * abs(n.y));
    float broad = RockNoise(p / float3(19.0, 26.0, 19.0)), patch = RockNoise(p / 6.5 + 4.0), grain = RockGrain(p, footprint), wander = 0.6 * patch + 0.4 * grain;
    LayerHere here = LayerAt(page, p);
    uint mine = LayerHash(here.layer, (int)page.bedded.y, LayerReliefSalt);
    float shade = LayerLow(mine) * 2.0 - 1.0, warm = LayerHigh(mine), beneath = here.thick - here.up;
    float soiled = smoothstep(here.soft + 0.25, here.soft - 0.2, here.up + 0.25 * wander) * smoothstep(1.6, 0.4, footprint / max(here.soft, 0.05));
    float standing = here.up < here.stone ? 1.0 : 0.0, topped = smoothstep(here.top - 0.4, here.top + 0.8, here.up + wander);

    half3 c = stone.old * (1.0 + page.lined.w * shade + 0.12 * broad + 0.1 * patch);
    float level = p.y - page.laid.z * p.x - page.laid.w * p.z;
    float2 bed = 0.0;
    [branch] if (bedded)
    {
        bed = LayerBeds(level + 0.1 * patch, 1.9, 520);
        float2 thin = LayerBeds(level + 0.1 * patch, 0.42, 521);
        float hue = frac(warm + 0.16 * bed.x), seenBed = RockSeen(1.9, footprint), seenThin = RockSeen(0.42, footprint);
        half3 tint = hue < 0.45 ? half3(1.3, 0.93, 0.76) : hue < 0.8 ? half3(1.2, 1.0, 0.74) : half3(1.09, 1.0, 0.87);
        tint = lerp(half3(1.17, 0.98, 0.8), tint, saturate(0.62 + 0.75 * broad));
        float told = 1.0 + 0.5 * (bed.x - 0.5) * seenBed * saturate(0.7 + patch) + 0.34 * (thin.x - 0.5) * seenThin;
        c = dot(stone.old, 0.333) * tint * (1.0 + page.lined.w * shade + 0.12 * broad + 0.1 * patch) * told;
        float2 line0 = saturate(1.0 - float2(bed.y, thin.y) / max(float2(0.07, 0.025), 0.7 * footprint)) * saturate(float2(0.14, 0.05) / max(footprint, 0.02));
        float notched = step(0.01, here.soft) * smoothstep(here.soft + 0.5 * footprint, here.soft - 0.5 * footprint, here.up) * min(1.0, 1.3 * here.soft / footprint);
        c *= 1.0 - 0.6 * upright * smoothstep(0.05, 0.14, footprint) * notched;
        c *= (1.0 - 0.55 * line0.x * upright) * (1.0 - 0.42 * line0.y * upright * saturate(0.6 + patch));
    }
    else if (massive)
    {
        float sheet = min(here.up, max(beneath, 0.0));
        c = dot(stone.old, 0.333) * lerp(half3(1.2, 0.98, 0.82), half3(1.0, 1.0, 0.95), saturate(0.5 + 0.9 * patch)) * (1.0 + 0.2 * broad + 0.14 * patch);
        c *= 1.0 - 0.42 * upright * saturate(0.35 + 1.5 * broad + 0.8 * patch) * (1.0 - smoothstep(0.06, 0.06 + max(0.08, footprint), sheet)) * saturate(0.24 / max(footprint, 0.05));
    }
    else c = lerp(c, dot(c, 0.333) * lerp(half3(1.12, 1.0, 0.84), half3(0.95, 1.0, 1.07), plates ? 0.35 : warm), 0.35);
    c *= 1.0 + 0.16 * LayerFar(p);
    LayerJoint cut = (LayerJoint)0;
    float shown = 0.0;
    float fades = page.parted.y > 2.0 ? saturate(4.0 - 4.0 * footprint) : 1.0;
    [branch] if (footprint < min(0.55 * page.parted.y, 1.0))
    {
        shown = saturate(1.35 - footprint / (0.42 * page.parted.y)) * fades;
        [branch] if (columned || plates)
        {
            #ifdef _ROCK_FLOWS
            cut = LayerColumn(here.up < here.stone ? here.wide : LayerChunkWide * here.wide, p.xz + float2(here.shift, 0.0));
            #else
            cut = LayerColumn(page.parted.y, p.xz);
            #endif
            #ifdef _ROCK_FLOWS
            standing = lerp(0.55, 1.0, standing);
            #endif
            shown *= columned ? standing * saturate(0.7 + 1.1 * broad + 0.9 * patch) : 0.22;
        }
        else if (buttressed)
        {
            float cleft;
            cut = LayerButtress(page, p.xz, n, cleft);
            shown = saturate(1.2 - footprint / 0.05);
            c *= 1.0 - 0.6 * fades * upright * saturate(0.5 + cleft / max(footprint, 0.1)) * step(-0.6, cleft) * smoothstep(0.02, 0.2, footprint);
        }
        else
        {
            cut = LayerBlock(page, here.layer, p.xz, n);
            shown = saturate(1.3 - footprint / (0.055 * page.parted.y));
        }
    }
    float heads = 0.0;
    #ifndef _ROCK_GORGE_LAYERS
    [branch] if (columned && page.parted.z >= 1.0 && shown > 0.0)
    {
        heads = smoothstep(0.04, 0.16, n.y) * smoothstep(0.96, 0.85, n.y) * smoothstep(0.05, 0.09, footprint) * saturate(2.0 - footprint);
        float drops = dot(cut.off, n.xz / max(length(n.xz), 0.05)) + 0.35 * (cut.own - 0.5);
        c *= lerp(1.0, lerp(1.3, 0.62, smoothstep(-0.16, 0.16, drops)), heads);
    }
    #endif
    c *= 1.0 + shown * (columned ? 0.5 : 0.24) * (cut.own - 0.5);
    float runs = RockNoise(float3(p.x / 2.3, p.y / 46.0, p.z / 2.3)) + 0.6 * RockNoise(float3(p.x / 0.8, p.y / 19.0, p.z / 0.8) + 8.0) * RockSeen(0.8, footprint);
    if (columned)
    {
        float crooked = 0.34 * RockNoise(p / float3(1.7, 2.3, 1.7) + 31.0) * RockSeen(1.7, footprint);
        #ifdef _ROCK_FLOWS
        c *= LayerFlowTint(here, cut, p, upright, shown, broad, patch, runs, crooked, footprint);
        #else
        c *= standing > 0.5 ? half3(0.8, 0.82, 0.85) * (1.0 + 0.22 * runs) : half3(1.14, 1.1, 1.02) * (1.0 + 0.3 * patch + crooked + 0.2 * runs);
        #endif
        c = lerp(c, dot(stone.old, 0.333) * half3(1.35, 1.08, 0.8), 0.55 * topped);
    }
    c = lerp(c, stone.rust * (1.0 + 0.3 * patch + 0.3 * grain), 0.92 * soiled * (columned ? saturate(0.75 + 0.9 * patch + 0.6 * broad) : 0.7));

    float seeps = smoothstep(-0.25, 0.45, broad + 0.5 * patch);
    float wetted = saturate(0.35 + 1.1 * runs) * upright * lerp(0.35, 1.0, seeps * (plates ? 0.45 : exp(-max(beneath, 0.0) / (0.5 * page.laid.x))));
    c = lerp(c, stone.dark, page.watered.x * (bedded ? 1.25 : 0.85) * wetted * (1.0 - fresh));
    [branch] if (page.lined.x > 0.0 && footprint < 0.7 * page.lined.x)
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
    float banked = columned ? max(topped, smoothstep(here.soft + 4.0, here.soft, here.up)) : 0.35;
    float rim = look.y * (1.0 - fresh) * smoothstep(-0.5, 0.2, wander + 0.4 * runs);
    c = lerp(c, stone.rust * half3(0.62, 0.6, 0.55), 0.75 * rim * upright);
    float grass = smoothstep(lerp(0.74, 0.42, banked), lerp(0.92, 0.66, banked), n.y + 0.14 * patch + 0.1 * grain + 0.1 * seeps) * smoothstep(4.5, 9.0, above + 2.0 * patch) * (1.0 - 0.95 * fresh);
    #ifndef _ROCK_GORGE_LAYERS
    [branch] if (hollowed) grass *= LayerGrown(here, p, patch, grain);
    #endif
    #ifdef _ROCK_FLOWS
    grass *= LayerFlowGrass(page, here, p, n, wander);
    #endif
    half3 turf = lerp(stone.turfPale, stone.turfDeep, saturate(0.25 + 0.6 * seeps + 0.4 * patch)) * (1.0 + 0.5 * grain);
    float limed = saturate(RockNoise(p / float3(31.0, 19.0, 31.0) + 60.0) * 2.6 + page.watered.w - 1.0) * smoothstep(9.0, 16.0, above) * smoothstep(190.0, 120.0, above) * (1.0 - fresh);
    float dripped = smoothstep(-0.1, 0.45, -runs + 0.2 * patch) * upright * exp(-max((bedded ? bed.y : beneath) - 0.3, 0.0) / (0.28 * page.laid.x));
    limed *= max(dripped, 0.8 * smoothstep(0.55, 0.8, n.y) * saturate(0.5 + patch));
    c = lerp(c, half3(0.62, 0.6, 0.53), 0.75 * limed);
    c = lerp(c, turf, grass * (1.0 - 0.7 * limed));
    float bare = 1.0 - grass;

    float3 toward = float3(cut.toward.x, 0.0, cut.toward.y);
    float plain = smoothstep(0.9, 0.5, abs(dot(toward, n))) * shown * bare, width = columned ? 0.03 + 0.04 * cut.own : 0.02 + 0.05 * cut.own, blur = max(0.03, 0.8 * footprint);
    float joint = (1.0 - 0.85 * heads) * plain * (1.0 - smoothstep(width, width + blur, cut.joint)) * saturate(2.0 * (width + 0.5 * blur) / max(footprint, 0.05)) * cut.drawn;
    c *= (1.0 - (columned ? 0.6 : 0.5) * joint) * (1.0 - (columned ? 0.3 : 0.0) * plain * (1.0 - smoothstep(0.0, 0.35, cut.joint)));
    RockMiddle middle = (RockMiddle)0;
    [branch] if (!columned || standing < 0.5)
    {
        float strong = plates ? 0.5 : massive ? 0.4 : buttressed ? 0.6 : 0.85;
        middle = RockMiddleAt(p, n, float2(0.35 * broad, 0.5 * patch), footprint);
        c *= 1.0 + strong * bare * (0.16 * (middle.own - 0.5) + 0.14 * middle.lip + 0.12 * middle.chip);
        c *= (1.0 - 0.5 * strong * bare * middle.shade) * (1.0 - 0.6 * strong * bare * middle.joint);
        middle.bump *= bare * strong;
    }
    float sheltered = saturate(1.0 - 1.9 * lies) * (1.0 - fresh) * smoothstep(3.0, 8.0, above) * saturate(2.0 * page.watered.x);
    c = lerp(c, half3(0.05, 0.055, 0.028) * (1.0 + 0.5 * grain), 0.5 * sheltered * damp * bare * smoothstep(-0.55, 0.35, n.y + 0.3 * grain));
    float2 thread = 0.0;
    [branch] if (page.watered.y > 0.0 && upright > 0.0 && above > 1.0)
    {
        float gully = LayerNoise(p.xz * page.watered.z, LayerGullySalt + 16 * (int)page.bedded.y), many = LayerNoise(p.xz / 57.0, LayerGullySalt + 7);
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
    #ifndef _ROCK_GORGE_LAYERS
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
    #endif
    r.colour = max(c, 0.004);

    float e = max(0.05, footprint * 0.7), close = RockSeen(0.09, footprint);
    float3 rise = float3(RockGrain(p + float3(e, 0, 0), footprint), RockGrain(p + float3(0, e, 0), footprint), RockGrain(p + float3(0, 0, e), footprint)) - grain;
    r.bump = rise / e * (0.13 * lerp(1.0, 0.6, close)) + middle.bump;
    if (columned) r.bump -= float3(cut.off.x, 0.0, cut.off.y) * (0.9 * shown * bare * upright * (1.0 - heads));
    [branch] if (footprint < 0.027)
        r.bump += (float3(RockFine(p + float3(0.007, 0, 0), footprint), RockFine(p + float3(0, 0.007, 0), footprint), RockFine(p + float3(0, 0, 0.007), footprint)) - fine) * 1.1;
    return r;
}

#endif
