// The Evening Door's basalt columns painted (#1660), from the same sums as their shape is made by (LandPlan/RockColumns.cs, function for function and
// number for number; RockColumnsTests compares the two files): which column a place belongs to, how near its joint with the next, where it is cracked
// across, and what the weather did to it. Charcoal, each column a shade off its neighbour, dark joints, ochre lichen on what lies open, a seep under
// the vault, a pale band and weed at the water. Compiled only for a rock that has columns (_ROCK_COLUMNS). Takes a place in the island's own metres.
#ifndef BOAT_ROCK_COLUMNS
#define BOAT_ROCK_COLUMNS

static const float ColumnsNorth = -10.0, ColumnWide = 1.16, ColumnThinWide = 0.95, ColumnUneven = 0.8, ColumnRow = 0.866, ColumnClump = 8.0;
static const int ColumnLeg = 0, ColumnVault = 1, ColumnTangle = 2;

struct ColumnFrame
{
    int set, clump;
    float side;
    float3 across, along, aside;
};

struct ColumnHere
{
    int set;
    float joint, own, other, drum, crack, back, backBeside;
    float2 off, toward, tilt;
    float3 across, along, aside;
};

uint ColumnHash(int i, int j, int k)
{
    uint h = 0xBE7A0C35u ^ (uint)i * 0x85EBCA77u ^ (uint)j * 0xC2B2AE3Du ^ (uint)k * 0x27D4EB2Fu;
    h ^= h >> 15;
    h *= 0x2C1B3C6Du;
    h ^= h >> 12;
    h *= 0x297A2D39u;
    return h ^ h >> 15;
}

float ColumnLow(uint h)
{
    return (h & 4095u) / 4096.0;
}

float ColumnHigh(uint h)
{
    return (h >> 12 & 4095u) / 4096.0;
}

float3 ColumnSwayed(float3 p)
{
    return float3(p.x + 0.35 * sin(p.y / 11.0 + p.z / 29.0), p.y, p.z + 0.35 * sin(p.y / 13.0 + p.x / 17.0));
}

float ColumnLegTop(float x, float z)
{
    return (z > 0.0 ? 57.0 : 46.0) + 5.0 * sin(x / 21.0 + z / 17.0 + 0.7) + 2.5 * sin(z / 7.3 - x / 9.0 + 2.0);
}

float ColumnTurned(float3 p)
{
    float off = 1.9 * (p.z - clamp(p.z, -14.0, 12.0)), up = p.y - 40.0;
    return sqrt(off * off + up * up);
}

float ColumnVaultTo(float3 p)
{
    return 65.0 + 5.0 * sin(p.x / 8.3 + p.z / 11.0) + 4.0 * sin(p.z / 6.1 - p.x / 15.0 + 1.0);
}

float3 ColumnDrifted(float3 p)
{
    return (p + 2.4 * float3(sin(p.y / 9.0 + p.z / 13.0), sin(p.z / 10.0 + p.x / 12.0), sin(p.x / 9.0 - p.y / 11.0))) / ColumnClump;
}

ColumnFrame ColumnTangled(float3 p)
{
    float3 at = ColumnDrifted(p);
    int3 low = (int3)floor(at - 0.5);
    float best = 99.0;
    uint own = 0u;
    [unroll] for (int c = 0; c < 8; c++)
    {
        int3 cell = low + int3(c & 1, c >> 1 & 1, c >> 2);
        uint h = ColumnHash(cell.x, cell.y, cell.z);
        float3 away = float3(cell.x + 0.25 + 0.5 * ColumnLow(h), cell.y + 0.25 + 0.5 * ColumnHigh(h), cell.z + 0.25 + 0.5 * (h >> 24) / 256.0) - at;
        float d = dot(away, away);
        if (d < best)
        {
            best = d;
            own = h;
        }
    }
    own = own * 0x9E3779B1u ^ own >> 13;
    float turn = 1.2 * sin(p.x / 37.0 + p.z / 29.0) + 1.7 * (ColumnLow(own) - 0.5), lean = 1.5 * (ColumnHigh(own) - 0.5);
    float a = sin(turn), b = cos(turn), c0 = sin(lean), d0 = cos(lean);
    ColumnFrame f;
    f.set = ColumnTangle;
    f.clump = (int)(own >> 8 & 0xffffu);
    f.side = 1.0;
    f.across = float3(d0, -c0 * b, -c0 * a);
    f.along = float3(c0, d0 * b, d0 * a);
    f.aside = float3(0.0, -a, b);
    return f;
}

float3 ColumnLaid(ColumnFrame f, float3 p)
{
    if (f.set == ColumnTangle) return float3(dot(p, f.across), dot(p, f.along), dot(p, f.aside));
    p = ColumnSwayed(p);
    if (f.set == ColumnLeg)
    {
        float down = 45.0 - p.y, spread = f.side > 0.0 ? 0.0075 : 0.0055;
        return float3(p.x, p.y, f.side * (f.side * p.z - down * ((f.side > 0.0 ? 0.24 : 0.3) - 41.0 * spread)) / (1.0 + spread * down));
    }
    float c = clamp(p.z, -14.0, 12.0), off = p.z - c, up = p.y - 40.0;
    return float3(p.x, sqrt(off * off + up * up), c + 40.0 * atan2(off, up));
}

ColumnFrame ColumnFrameAt(float3 p)
{
    ColumnFrame f;
    f.set = p.y < ColumnLegTop(p.x, p.z) ? ColumnLeg : ColumnTurned(p) < ColumnVaultTo(p) ? ColumnVault : ColumnTangle;
    f.clump = 0;
    f.side = p.z < 0.0 ? -1.0 : 1.0;
    f.across = float3(1.0, 0.0, 0.0);
    f.along = float3(0.0, 1.0, 0.0);
    f.aside = float3(0.0, 0.0, 1.0);
    [branch] if (f.set == ColumnTangle) f = ColumnTangled(p);
    else if (f.set == ColumnLeg)
    {
        float spread = f.side > 0.0 ? 0.0075 : 0.0055, down = 45.0 - p.y, lean = (f.side > 0.0 ? 0.24 : 0.3) + spread * ((f.side * p.z - down * ((f.side > 0.0 ? 0.24 : 0.3) - 41.0 * spread)) / (1.0 + spread * down) - 41.0);
        f.along = normalize(float3(0.0, 1.0, -f.side * lean));
        f.aside = float3(0.0, -f.along.z, f.along.y);
    }
    else
    {
        f.along = normalize(float3(0.0, p.y - 40.0, p.z - clamp(p.z, -14.0, 12.0)));
        f.aside = float3(0.0, -f.along.z, f.along.y);
    }
    return f;
}

float2 ColumnPlace(int salt, float wide, int i, int j)
{
    uint h = ColumnHash(i, j, salt);
    return float2(i + 0.5 * (j & 1) + ColumnUneven * (ColumnLow(h) - 0.5), (j + ColumnUneven * (ColumnHigh(h) - 0.5)) * ColumnRow) * wide;
}

ColumnHere ColumnAt(float3 world)
{
    float3 p = float3(world.x, world.y, world.z - ColumnsNorth);
    ColumnFrame f = ColumnFrameAt(p);
    float3 q = ColumnLaid(f, p);
    float wide = f.set == ColumnTangle ? ColumnThinWide : ColumnWide, best = 1e6, next = 1e6;
    int row = (int)round(q.z / (wide * ColumnRow)), salt = f.clump * 16 + f.set;
    int2 own = 0, near = 0;
    float2 at = 0.0, beside = 0.0;
    [unroll] for (int b = -1; b <= 1; b++)
    {
        int j = row + b, first = (int)round(q.x / wide - 0.5 * (j & 1));
        [unroll] for (int a = -1; a <= 1; a++)
        {
            float2 place = ColumnPlace(salt, wide, first + a, j), away = place - q.xz;
            float d = dot(away, away);
            if (d < best)
            {
                next = best;
                beside = at;
                near = own;
                best = d;
                at = place;
                own = int2(first + a, j);
            }
            else if (d < next)
            {
                next = d;
                beside = place;
                near = int2(first + a, j);
            }
        }
    }
    ColumnHere c;
    c.set = f.set;
    c.joint = (next - best) / (2.0 * max(length(beside - at), 1e-3));
    c.toward = (beside - at) / max(length(beside - at), 1e-3);
    c.off = (q.xz - at) / (0.5 * wide);
    uint h = ColumnHash(own.x, own.y, salt + 0x100000 * 5);
    c.own = ColumnLow(h);
    c.other = ColumnHigh(h);
    float tall = lerp(0.45, 1.6, (h >> 24) / 256.0) * (f.set == ColumnTangle ? 1.4 : 1.0), t = q.y / tall + 7.0 * c.own, here = floor(t);
    float below = here + 0.8 * (ColumnLow(ColumnHash(own.x, own.y * 5 + 1, (int)here)) - 0.5), above = here + 1.0 + 0.8 * (ColumnLow(ColumnHash(own.x, own.y * 5 + 1, (int)here + 1)) - 0.5);
    c.drum = t < below ? here - 1.0 : t > above ? here + 1.0 : here;
    float slant = 0.16 * (c.off.x * (c.own - 0.5) + c.off.y * (c.other - 0.5));
    c.crack = min(abs(t - below), abs(t - above)) * tall + slant;
    c.drum = ColumnLow(ColumnHash(own.x * 3 + 2, own.y, (int)c.drum));
    float ends = ColumnLow(ColumnHash(own.x, own.y, salt + 0x100000)), slants = ColumnLow(ColumnHash(own.x, own.y, salt + 0x200000)), way = 6.2832 * ColumnLow(ColumnHash(own.x, own.y, salt + 0x300000));
    float endsBeside = ColumnLow(ColumnHash(near.x, near.y, salt + 0x100000));
    c.back = 1.05 * ends * ends;
    c.backBeside = 1.05 * endsBeside * endsBeside;
    c.tilt = lerp(0.09, 0.55, slants * slants) * float2(cos(way), sin(way));
    c.across = f.across;
    c.along = f.along;
    c.aside = f.aside;
    return c;
}

float ColumnsCharcoal(float3 world)
{
    float off = abs(world.z - ColumnsNorth) + 14.0 * sin(world.x / 23.0 + world.y / 31.0) + 0.25 * max(0.0, world.y - 130.0), t = saturate((178.0 - off) / 74.0) * saturate((-150.0 - world.x) / 60.0);
    return t * t * (3.0 - 2.0 * t);
}

BrokenRock ColumnRockOf(float3 world, float3 n, float above, float lies, float footprint)
{
    BrokenRock r;
    ColumnHere c = ColumnAt(world);
    float wide = c.set == ColumnTangle ? ColumnThinWide : ColumnWide, endOn = abs(dot(n, c.along)), sideOn = saturate(1.6 - 1.9 * endOn);
    float shown = c.set == ColumnTangle ? saturate(1.15 - footprint / 0.3) : saturate(1.35 - footprint / (0.45 * wide)), fineShown = saturate(1.3 - footprint / 0.11), grain = RockGrain(world, footprint);
    float broad = RockNoise(world / float3(17.0, 23.0, 17.0)), patch = RockNoise(world / 5.3 + 4.0);
    bool tangle = c.set == ColumnTangle, vault = c.set == ColumnVault;

    float tone = 1.0 + shown * (0.55 * (c.own - 0.5) + 0.3 * (c.drum - 0.5)) + 0.22 * broad + 0.16 * patch;
    half3 col = lerp(half3(0.118, 0.117, 0.116), half3(0.168, 0.157, 0.138), saturate(0.45 + 0.5 * broad + 0.35 * (c.other - 0.5) * shown)) * tone;
    col *= 1.0 + 0.4 * grain;

    float bundles = RockNoise(float3(dot(world, c.across) / 3.1, dot(world, c.along) / 28.0, dot(world, c.aside) / 3.1));
    float3 leant = world + 1.6 * float3(broad, patch, -broad);
    float lumps = tangle ? RockNoise(leant / 3.4 + 23.0) * RockSeen(3.4, footprint) + 0.6 * RockNoise(leant / 1.5 + 31.0) * RockSeen(1.5, footprint) : 0.0, clefts = tangle ? smoothstep(0.16, 0.0, abs(RockNoise(leant / float3(5.5, 8.0, 5.5) + 47.0))) * RockSeen(3.0, footprint) : 0.0;
    col *= (1.0 + 0.42 * lumps) * (1.0 - 0.3 * clefts);
    col *= 1.0 + (tangle ? 0.12 : 0.36) * bundles * lerp(1.0, 0.55, shown);
    float streak = smoothstep(0.1, 0.65, RockNoise(float3(world.x / 1.1, world.y / 17.0, world.z / 1.1) + 9.0) + 0.45 * bundles) * RockSeen(0.8, footprint);
    float upright = saturate(1.2 - 1.3 * abs(n.y)), pale = streak * upright * (tangle ? 0.35 : 0.6) * saturate(0.5 + broad);
    col = lerp(col, half3(0.31, 0.3, 0.275), 0.34 * pale);

    float open = lies * saturate(0.55 + 0.75 * n.y - 0.25 * n.z - 0.2 * n.x);
    float grown = RockNoise(world / 2.3 + 40.0) * 0.55 + 0.6 * RockNoise(world / 9.0 + 11.0) + 0.25 * grain + 0.5 * shown * (c.drum - 0.5);
    float lichen = smoothstep(0.2, 0.5, grown + (tangle ? 0.04 : -0.24) + 0.5 * (open - 0.5)) * smoothstep(9.0, 26.0, above) * saturate(open * 2.2 - 0.25);
    half3 ochre = lerp(half3(0.33, 0.215, 0.052), half3(0.25, 0.235, 0.115), saturate(0.5 + 0.9 * RockNoise(world / 3.7 + 21.0)));
    col = lerp(col, ochre * (0.8 + 0.5 * grain + 0.3 * c.drum), 0.52 * lichen);
    float turf = smoothstep(0.62, 0.85, n.y + 0.16 * patch) * smoothstep(16.0, 24.0, above);
    col = lerp(col, half3(0.095, 0.115, 0.036) * (1.0 + 0.5 * grain), turf);

    float width = 0.014 + 0.026 * c.other, soft = max(0.02, footprint * 0.7);
    float3 parting = c.across * c.toward.x + c.aside * c.toward.y;
    float plain = smoothstep(0.85, 0.45, abs(dot(parting, n)));
    float ended = shown * smoothstep(0.14, 0.45, endOn), lower = c.back - c.backBeside;
    float overhung = ended * saturate(lower * 1.6) * smoothstep(0.16 + 0.55 * abs(lower), 0.0, c.joint), lipped = ended * saturate(-lower * 2.0) * smoothstep(0.1, 0.02, c.joint);
    float joint = plain * lerp(1.0, 0.2 + 0.45 * saturate(abs(lower) * 2.0), ended) * (1.0 - smoothstep(width, width + soft, c.joint)) * saturate(1.6 * (width + 0.5 * soft) / max(footprint, 0.03)) * shown;
    float hollow = lerp(0.35, 1.0, plain) * (1.0 - 0.75 * ended) * (1.0 - smoothstep(0.0, 0.26, c.joint)) * shown;
    float crack = (1.0 - smoothstep(0.012, 0.03 + footprint * 0.7, c.crack)) * fineShown * sideOn * smoothstep(0.25, 0.9, c.drum) * saturate(0.55 + 1.6 * RockNoise(world / 0.7 + 17.0));
    float rust = saturate(RockNoise(world / 2.9 + 55.0) * 1.5 - 0.25) * (1.0 - lichen);
    col = lerp(col, half3(0.17, 0.083, 0.038), rust * (0.5 * hollow + 0.35 * crack + 0.05));
    col *= (1.0 - 0.24 * hollow) * (1.0 - (tangle ? 0.5 : 0.8) * lerp(1.0, 0.5, saturate(footprint / 0.16)) * joint) * (1.0 - 0.55 * crack);
    col *= (1.0 - 0.72 * overhung) * (1.0 + 0.3 * lipped) * (1.0 - 0.38 * ended * c.back);
    col *= 1.0 - (1.0 - shown) * 0.2;

    float roof = saturate(-1.8 * n.y - 0.2) * smoothstep(20.0, 30.0, above);
    float seepLine = world.y - ColumnLegTop(world.x, world.z - ColumnsNorth), within = saturate(1.3 - 2.0 * abs(n.x));
    float seep = within * smoothstep(-13.0, -1.0, seepLine + 7.0 * patch) * smoothstep(2.0, 0.0, seepLine) * smoothstep(0.0, 0.5, RockNoise(float3(world.x / 0.7, world.y / 15.0, world.z / 0.7) + 71.0) + 0.25);
    float damp = saturate(max(roof * (0.55 + 0.7 * patch), 0.85 * seep));
    col *= 1.0 - 0.45 * damp;
    col = lerp(col, half3(0.045, 0.06, 0.028), 0.3 * seep * saturate(0.4 + patch));
    col *= lerp(0.62, 1.06, lies);

    float line0 = 1.9 + 0.7 * patch + 0.5 * RockNoise(world / 0.9), salt = smoothstep(line0 + 0.8, line0 - 0.5, above) * smoothstep(0.5, 1.7, above + 0.4 * patch);
    col = lerp(col, half3(0.33, 0.29, 0.205) * (0.75 + 0.6 * grain + 0.25 * c.drum), 0.52 * salt * (1.0 - 0.6 * joint) * saturate(0.75 + 0.5 * broad));
    float weed = 1.0 - smoothstep(0.2, 1.3, above + 0.6 * patch + 0.3 * grain);
    col = lerp(col, lerp(half3(0.03, 0.034, 0.012), half3(0.1, 0.075, 0.028), saturate(0.5 + 0.9 * RockNoise(world / 0.45))), 0.88 * weed);
    r.wet = max(max(0.8 * damp, weed), 0.4 * (1.0 - smoothstep(1.2, 2.6, above)));
    r.colour = max(col, 0.004);

    float round_ = lerp(0.3, 0.1, endOn) * shown * (1.0 - 0.5 * saturate(0.4 / max(footprint * 6.0, 0.4)));
    float2 leans = c.off * round_ - 0.8 * ended * c.tilt;
    float3 bulge = -(c.across * leans.x + c.aside * leans.y);
    float e = max(0.05, footprint * 0.7);
    float3 rough = (float3(RockGrain(world + float3(e, 0, 0), footprint), RockGrain(world + float3(0, e, 0), footprint), RockGrain(world + float3(0, 0, e), footprint)) - grain) / e;
    r.bump = bulge + 0.1 * rough + c.along * (0.13 * (c.drum - 0.5) * fineShown * sideOn);
    return r;
}

BrokenRock StandingRockOf(BrokenStone stone, float3 local, float3 p, float3 n, float4 look, float lies, float footprint)
{
    [branch] if (look.w > 0.25 && look.w < 0.75) return ColumnRockOf(local, n, p.y, lies, footprint);
    float charcoal = ColumnsCharcoal(local);
    stone.old = lerp(stone.old, half3(0.13, 0.122, 0.109), charcoal);
    stone.dark = lerp(stone.dark, half3(0.058, 0.056, 0.053), charcoal);
    stone.pale = lerp(stone.pale, half3(0.19, 0.178, 0.156), charcoal);
    return BrokenRockOf(stone, p, n, look, lies, footprint);
}

#endif
