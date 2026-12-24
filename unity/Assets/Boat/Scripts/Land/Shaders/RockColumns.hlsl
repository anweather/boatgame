// The Evening Door's basalt columns painted (#1660), from the same sums as their shape is made by (LandPlan/RockColumns.cs, function for function and
// number for number; RockColumnsTests compares the two files): which column a place belongs to, how near its joint with the next, where it is cracked
// across, and what the weather did to it. Charcoal, each column a shade off its neighbour, dark joints, ochre lichen on what lies open, a seep under
// the vault, a pale band and weed at the water. Compiled only for a rock that has columns (_ROCK_COLUMNS). Takes a place in the island's own metres.
#ifndef BOAT_ROCK_COLUMNS
#define BOAT_ROCK_COLUMNS

static const float ColumnsNorth = -10.0, ColumnWide = 1.16, ColumnThinWide = 0.95, ColumnUneven = 0.8, ColumnRow = 0.866, ColumnClump = 8.0, ColumnBayWide = 54.0;
static const int ColumnLeg = 0, ColumnVault = 1, ColumnTangle = 2, ColumnCoast = 3;

struct ColumnFrame
{
    int set, clump;
    float side, over;
    float3 across, along, aside;
};

struct ColumnHere
{
    int set;
    float joint, own, other, drum, crack, back, backBeside, over;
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

float ColumnTongue(float3 p)
{
    int i = (int)floor((p.x + 1.1 * sin(p.z / 2.3 + p.y / 9.0)) / 2.7), j = (int)floor((p.z + 1.1 * sin(p.x / 2.1 - p.y / 8.0)) / 2.3);
    float h = ColumnLow(ColumnHash(i, j, 301));
    return 13.0 * h * h - 4.0;
}

bool ColumnAtArch(float3 p)
{
    return p.x < -190.0 + 6.0 * sin(p.z / 17.0 + p.y / 13.0) && abs(p.z) < 112.0 + 0.2 * (50.0 - min(p.y, 110.0)) + 9.0 * sin(p.y / 19.0 + p.x / 31.0) + 4.0 * sin(p.x / 7.0 - p.y / 9.0);
}

uint ColumnBay(float3 p, out float2 middle)
{
    float2 at = float2(p.x + 6.0 * sin(p.z / 31.0 + p.y / 47.0), p.z + 6.0 * sin(p.x / 27.0 - p.y / 53.0)) / ColumnBayWide;
    int2 low = (int2)floor(at - 0.5);
    float best = 99.0;
    uint own = 0u;
    middle = 0.0;
    [unroll] for (int c = 0; c < 4; c++)
    {
        int2 cell = low + int2(c & 1, c >> 1);
        uint h = ColumnHash(cell.x, cell.y, 401);
        float2 to = float2(cell.x + 0.25 + 0.5 * ColumnLow(h), cell.y + 0.25 + 0.5 * ColumnHigh(h));
        float d = length(to - at);
        if (d < best)
        {
            best = d;
            own = h;
            middle = to * ColumnBayWide;
        }
    }
    return own * 0x9E3779B1u ^ own >> 13;
}

float ColumnBayTop(float3 p, uint own, float2 middle)
{
    return 28.0 + 44.0 * ColumnLow(own) + 0.3 * (ColumnHigh(own) - 0.5) * (p.x - middle.x + p.z - middle.y) + 5.0 * sin(p.x / 23.0 + p.z / 19.0) + 2.5 * sin(p.z / 7.3 - p.x / 9.0 + 2.0);
}

ColumnFrame ColumnCoasted(uint own, float2 middle)
{
    float turn = 6.2832 * ColumnLow(own * 0x85EBCA77u), lean = 0.4 * ColumnHigh(own * 0x85EBCA77u);
    float fan = 0.5 * saturate((230.0 - abs(middle.y)) / 90.0) * saturate((-170.0 - middle.x) / 40.0);
    ColumnFrame f;
    f.set = ColumnCoast;
    f.clump = (int)(own >> 8 & 0xffffu);
    f.side = 1.0;
    f.over = 0.0;
    f.along = normalize(float3(lean * cos(turn), 1.0, lean * sin(turn) - (middle.y > 0.0 ? fan : -fan)));
    f.across = normalize(float3(f.along.y, -f.along.x, 0.0));
    f.aside = cross(f.across, f.along);
    return f;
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
    f.over = 0.0;
    f.across = float3(d0, -c0 * b, -c0 * a);
    f.along = float3(c0, d0 * b, d0 * a);
    f.aside = float3(0.0, -a, b);
    return f;
}

float3 ColumnLaid(ColumnFrame f, float3 p)
{
    if (f.set == ColumnTangle) return float3(dot(p, f.across), dot(p, f.along), dot(p, f.aside));
    p = ColumnSwayed(p);
    if (f.set == ColumnCoast) return float3(dot(p, f.across), dot(p, f.along), dot(p, f.aside));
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
    float tongue = ColumnTongue(p), top = ColumnLegTop(p.x, p.z);
    float2 middle = 0.0;
    uint own = 0u;
    bool arch = ColumnAtArch(p);
    [branch] if (!arch)
    {
        own = ColumnBay(p, middle);
        top = ColumnBayTop(p, own, middle);
    }
    f.set = p.y < top + tongue ? (arch ? ColumnLeg : ColumnCoast) : arch && ColumnTurned(p) < ColumnVaultTo(p) + 1.7 * tongue ? ColumnVault : ColumnTangle;
    f.clump = 0;
    f.side = p.z < 0.0 ? -1.0 : 1.0;
    f.across = float3(1.0, 0.0, 0.0);
    f.along = float3(0.0, 1.0, 0.0);
    f.aside = float3(0.0, 0.0, 1.0);
    [branch] if (f.set == ColumnTangle) f = ColumnTangled(p);
    else if (f.set == ColumnCoast) f = ColumnCoasted(own, middle);
    else if (f.set == ColumnLeg)
    {
        float spread = f.side > 0.0 ? 0.0075 : 0.0055;
        float down = 45.0 - p.y;
        float lean = (f.side > 0.0 ? 0.24 : 0.3) + spread * ((f.side * p.z - down * ((f.side > 0.0 ? 0.24 : 0.3) - 41.0 * spread)) / (1.0 + spread * down) - 41.0);
        f.along = normalize(float3(0.0, 1.0, -f.side * lean));
        f.aside = float3(0.0, -f.along.z, f.along.y);
    }
    else
    {
        f.along = normalize(float3(0.0, p.y - 40.0, p.z - clamp(p.z, -14.0, 12.0)));
        f.aside = float3(0.0, -f.along.z, f.along.y);
    }
    f.over = p.y - top;
    return f;
}

float2 ColumnPlace(int salt, float wide, int i, int j)
{
    uint h = ColumnHash(i, j, salt);
    return float2(i + 0.5 * (j & 1) + ColumnUneven * (ColumnLow(h) - 0.5), (j + ColumnUneven * (ColumnHigh(h) - 0.5)) * ColumnRow) * wide;
}

ColumnHere ColumnAt(float3 world, float2 bent)
{
    float3 p = float3(world.x, world.y, world.z - ColumnsNorth);
    ColumnFrame f = ColumnFrameAt(p);
    float3 q = ColumnLaid(f, p);
    if (f.set == ColumnTangle) q.xz += bent;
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
    float ends = ColumnLow(ColumnHash(own.x, own.y, salt + 0x100000));
    float slants = ColumnLow(ColumnHash(own.x, own.y, salt + 0x200000));
    float way = 6.2832 * ColumnLow(ColumnHash(own.x, own.y, salt + 0x300000));
    float endsBeside = ColumnLow(ColumnHash(near.x, near.y, salt + 0x100000));
    c.back = 1.05 * ends * ends;
    c.backBeside = 1.05 * endsBeside * endsBeside;
    c.tilt = lerp(0.09, 0.55, slants * slants) * float2(cos(way), sin(way));
    c.over = f.over;
    c.across = f.across;
    c.along = f.along;
    c.aside = f.aside;
    return c;
}

float ColumnPits(float3 p, float footprint)
{
    return smoothstep(0.35, 0.8, RockNoise(p / 0.021 + 95.0) + 0.5 * RockNoise(p / 0.4 + 97.0)) * RockSeen(0.021, footprint);
}

static const float3 FallEdge = float3(134.5, 71.0, 217.0);
static const float2 FallOut = float2(-0.35506, -0.93485);

bool FallNear(float3 world)
{
    float2 off = world.xz - FallEdge.xz;
    return dot(off, off) < 2300.0;
}

half3 FallWetted(half3 col, float3 world, float3 n, float patch, float grain, float footprint, out float wet)
{
    float2 off = world.xz - FallEdge.xz;
    float u = abs(off.x * -FallOut.y + off.y * FallOut.x), s = dot(off, FallOut), down = saturate((FallEdge.y - world.y) / 62.0);
    float ragged = 2.6 * patch + 1.8 * RockNoise(float3(world.x / 1.4, world.y / 11.0, world.z / 1.4) + 131.0);
    float half_ = world.y > FallEdge.y ? 5.6 : 5.0 + 9.0 * down * down, near = smoothstep(26.0, 14.0, s);
    float soaked = smoothstep(half_ + 2.5, half_ - 2.0, u + ragged) * near, misted = smoothstep(half_ + 15.0, half_, u + 1.6 * ragged) * near * smoothstep(0.0, 0.35, down + 0.12);
    float drapes = RockNoise(float3(world.x / 0.55, world.y / 3.2, world.z / 0.55) + 141.0) * RockSeen(0.55, footprint);
    float tufts = 0.5 + 0.5 * RockNoise(world / 2.6 + 151.0) + 0.45 * drapes + 0.55 * grain + 0.35 * RockNoise(world / 0.21 + 161.0) * RockSeen(0.21, footprint) + 0.18 * n.y;
    float green = misted * (1.0 - 0.72 * soaked) * smoothstep(0.42, 0.78, tufts + 0.25 * misted);
    wet = saturate(max(soaked, 0.55 * misted));
    col *= lerp(1.0, 0.42, wet);
    half3 moss = lerp(half3(0.028, 0.062, 0.012), half3(0.095, 0.15, 0.026), saturate(0.45 + 0.8 * drapes + 0.6 * grain + 0.3 * n.y));
    col = lerp(col, moss, 0.9 * green);
    wet *= (1.0 - 0.8 * green) * lerp(0.6, 0.22, saturate(1.6 * n.y - 0.5)) * saturate(1.0 + 1.5 * n.y);
    return col;
}

BrokenRock ColumnRockOf(float3 world, float3 n, float above, float lies, float footprint, float fresh)
{
    BrokenRock r;
    float strays = saturate(footprint / 0.05 - 0.6);
    float2 bent = strays * float2(0.9 * RockNoise(world / 2.7 + 61.0) + 0.35 * RockNoise(world / 1.1 + 67.0), 0.9 * RockNoise(world / 2.3 + 73.0) + 0.35 * RockNoise(world / 1.2 + 79.0));
    ColumnHere c = ColumnAt(world, bent);
    float wide = c.set == ColumnTangle ? ColumnThinWide : ColumnWide, endOn = abs(dot(n, c.along)), sideOn = saturate(1.6 - 1.9 * endOn);
    float shown = c.set == ColumnTangle ? saturate(1.15 - footprint / 0.3) * lerp(1.0, smoothstep(-0.05, 0.4, RockNoise(world / 3.1 + 83.0)), strays) : saturate(1.35 - footprint / (0.45 * wide));
    float fineShown = saturate(1.3 - footprint / 0.11);
    float grain = RockGrain(world, footprint);
    float broad = RockNoise(world / float3(17.0, 23.0, 17.0)), patch = RockNoise(world / 5.3 + 4.0);
    float distant = smoothstep(0.08, 0.45, footprint);
    bool tangle = c.set == ColumnTangle, vault = c.set == ColumnVault;

    float tone = 1.0 + shown * (0.55 * (c.own - 0.5) + 0.3 * (c.drum - 0.5)) + 0.18 * broad + lerp(0.16, 0.05, distant) * patch;
    half3 col = lerp(half3(0.1, 0.1, 0.101), half3(0.15, 0.141, 0.125), saturate(0.45 + 0.5 * broad + 0.35 * (c.other - 0.5) * shown)) * tone;
    col *= 1.0 + 0.4 * grain;

    float bundles = RockNoise(float3(dot(world, c.across) / 3.1, dot(world, c.along) / 28.0, dot(world, c.aside) / 3.1));
    float3 leant = world + 1.6 * float3(broad, patch, -broad);
    float upright0 = saturate(1.2 - 1.3 * abs(n.y));
    float lumps = tangle ? RockNoise(leant / 3.4 + 23.0) * RockSeen(3.4, footprint) + 0.6 * RockNoise(leant / 1.5 + 31.0) * RockSeen(1.5, footprint) : 0.0;
    float clefts = tangle ? smoothstep(0.16, 0.0, abs(RockNoise(leant / float3(5.5, 8.0, 5.5) + 47.0))) * RockSeen(3.0, footprint) : 0.0;
    col *= (1.0 + lerp(0.42, 0.2, distant) * lumps) * (1.0 - 0.3 * clefts);
    col *= 1.0 + (tangle ? 0.12 : 0.36) * bundles * lerp(1.0, 0.55, shown);
    float flutes = RockNoise(float3(dot(world, c.across) / 7.5, dot(world, c.along) / 70.0, dot(world, c.aside) / 7.5) + 87.0);
    col *= 1.0 + distant * (tangle ? 0.14 : 0.75) * flutes;
    [branch] if (!tangle && distant > 0.0)
    {
        float along0 = dot(world, c.along), east = dot(world, c.across), north = dot(world, c.aside);
        float parted = abs(RockNoise(float3(east / 5.2, along0 / 85.0, north / 5.2) + 121.0)), staves = RockNoise(float3(east / 2.6, along0 / 60.0, north / 2.6) + 127.0) * RockSeen(2.6, footprint);
        col *= 1.0 - 0.72 * distant * upright0 * smoothstep(0.07 + 0.12 * footprint, 0.0, parted - 0.03);
        col *= 1.0 + 0.7 * distant * upright0 * staves;
    }
    col *= tangle ? half3(1.05, 1.02, 0.97) : lerp(half3(0.95, 0.96, 0.98), half3(0.6, 0.635, 0.69), distant);
    float runs = RockNoise(float3(world.x / 5.5 + 0.5 * patch, world.y / 95.0, world.z / 5.5) + 101.0) + 0.55 * RockNoise(float3(world.x / 2.1, world.y / 42.0, world.z / 2.1) + 103.0)
        * RockSeen(2.1, footprint);
    col = lerp(col, col * half3(0.4, 0.41, 0.43), (tangle ? 0.75 : 0.45) * distant * smoothstep(0.12, 0.75, runs + 0.3 * broad) * upright0);
    float parts = 0.03 + 0.16 * footprint;
    float standing = 1.0 - smoothstep(0.0, parts, abs(RockNoise(leant / float3(6.0, 15.0, 6.0) + 107.0)));
    float lying = 1.0 - smoothstep(0.0, parts, abs(RockNoise(leant / float3(12.0, 5.0, 12.0) + 109.0)));
    float cracks = tangle ? max(standing, 0.8 * lying) * RockSeen(5.0, footprint) * saturate(0.45 + 1.5 * RockNoise(world / 14.0 + 113.0)) : 0.0;
    col *= 1.0 - 0.42 * lerp(0.6, 1.0, saturate(footprint / 0.06)) * lerp(1.0, 0.35, smoothstep(0.12, 0.5, footprint)) * cracks * saturate(3.0 - 4.0 * n.y);
    col *= 1.0 - lerp(0.3, 0.42, distant) * smoothstep(5.0, 0.0, abs(c.over + 2.5 + 2.0 * patch)) * upright0;
    col *= lerp(0.72, 1.0, smoothstep(2.0, 17.0, above + 5.0 * patch));
    float streak = smoothstep(0.1, 0.65, RockNoise(float3(world.x / 1.1, world.y / 17.0, world.z / 1.1) + 9.0) + 0.45 * bundles) * RockSeen(0.8, footprint);
    float upright = upright0, pale = streak * upright * (tangle ? 0.35 : 0.6) * saturate(0.5 + broad);
    col = lerp(col, half3(0.31, 0.3, 0.275), 0.34 * pale);

    float open = lies * saturate(0.55 + 0.75 * n.y - 0.25 * n.z - 0.2 * n.x);
    float grown = RockNoise(world / 2.3 + 40.0) * 0.5 + 0.4 * RockNoise(world / 6.1 + 11.0) + 0.35 * RockNoise(world / 0.8 + 19.0) * RockSeen(0.8, footprint) + 0.25 * grain + 0.5
        * shown * (c.drum - 0.5);
    float spots = smoothstep(0.2, 0.55, grown + (tangle ? 0.02 : -0.24) + 0.5 * (open - 0.5)) * saturate(open * 2.2 - 0.25);
    float breath = saturate(open * 1.9 - 0.45) * saturate(0.62 + 0.5 * broad) * (tangle ? 1.0 : 0.5);
    float lichen = lerp(spots, 0.34 * breath, distant) * smoothstep(9.0, 30.0, above + 5.0 * broad);
    half3 ochre = lerp(half3(0.26, 0.19, 0.068), half3(0.215, 0.21, 0.125), saturate(0.55 + 0.6 * RockNoise(world / 3.7 + 21.0)));
    ochre = lerp(ochre, half3(0.205, 0.187, 0.115), distant);
    col = lerp(col, ochre * (0.8 + 0.5 * grain + 0.3 * c.drum), 0.48 * lichen);
    half3 clean = lerp(half3(0.36, 0.349, 0.325), half3(0.31, 0.3, 0.278), distant)
        * lerp(1.0, clamp(dot(col, 3.0), 0.3, 1.35), lerp(0.15, 0.6, distant)) * (1.0 + 0.3 * shown * (c.own - 0.5) + 0.12 * patch + 0.3 * grain)
        * (1.0 - 0.3 * cracks);
    clean = lerp(clean, half3(0.43, 0.417, 0.387), 0.7 * (1.0 - 0.6 * distant) * smoothstep(0.35, 0.75, n.y + 0.12 * grain));
    col = lerp(col, clean, 0.94 * fresh * lerp(1.0, saturate(0.72 + 0.8 * RockNoise(world / float3(4.5, 7.0, 4.5) + 131.0)), 0.7 * distant));
    float turf = smoothstep(0.62, 0.85, n.y + 0.16 * patch) * smoothstep(16.0, 24.0, above) * (1.0 - fresh);
    col = lerp(col, half3(0.095, 0.115, 0.036) * (1.0 + 0.5 * grain), turf);
    shown *= 1.0 - 0.9 * turf;
    fineShown *= 1.0 - turf;

    float width = 0.014 + 0.026 * c.other, soft = max(0.02, footprint * 0.7);
    float3 parting = c.across * c.toward.x + c.aside * c.toward.y;
    float plain = smoothstep(0.85, 0.45, abs(dot(parting, n)));
    float ended = shown * smoothstep(0.14, 0.45, endOn), lower = c.back - c.backBeside;
    float overhung = ended * saturate(lower * 1.6) * smoothstep(0.16 + 0.55 * abs(lower), 0.0, c.joint), lipped = ended * saturate(-lower * 2.0) * smoothstep(0.1, 0.02, c.joint);
    float joint = plain * lerp(1.0, 0.2 + 0.45 * saturate(abs(lower) * 2.0), ended) * (1.0 - smoothstep(width, width + soft, c.joint))
        * saturate(1.6 * (width + 0.5 * soft) / max(footprint, 0.03)) * shown;
    float hollow = lerp(0.35, 1.0, plain) * (1.0 - 0.75 * ended) * (1.0 - smoothstep(0.0, 0.26, c.joint)) * shown;
    float crack = (1.0 - smoothstep(0.012, 0.03 + footprint * 0.7, c.crack)) * fineShown * sideOn * smoothstep(0.25, 0.9, c.drum) * saturate(0.55 + 1.6 * RockNoise(world / 0.7 + 17.0));
    float rust = saturate(RockNoise(world / 2.9 + 55.0) * 1.5 - 0.25) * (1.0 - lichen);
    col = lerp(col, half3(0.17, 0.083, 0.038), rust * (0.5 * hollow + 0.35 * crack + 0.05));
    col *= (1.0 - 0.24 * hollow) * (1.0 - (tangle ? 0.5 : 0.8) * lerp(1.0, 0.5, saturate(footprint / 0.16)) * joint) * (1.0 - 0.55 * crack);
    col *= (1.0 - 0.72 * overhung) * (1.0 + 0.3 * lipped) * (1.0 - 0.38 * ended * c.back);
    col *= 1.0 - (1.0 - shown) * 0.2;

    float roof = saturate(-1.8 * n.y - 0.2) * smoothstep(20.0, 30.0, above);
    float seepLine = c.over, within = saturate(1.3 - 2.0 * abs(n.x));
    float seep = within * smoothstep(-13.0, -1.0, seepLine + 7.0 * patch) * smoothstep(2.0, 0.0, seepLine)
        * smoothstep(0.0, 0.5, RockNoise(float3(world.x / 0.7, world.y / 15.0, world.z / 0.7) + 71.0) + 0.25);
    float damp = saturate(max(roof * (0.55 + 0.7 * patch), 0.85 * seep));
    col *= 1.0 - 0.45 * damp;
    col = lerp(col, half3(0.045, 0.06, 0.028), 0.3 * seep * saturate(0.4 + patch));
    col *= lerp(lerp(0.62, 0.52, distant), 1.06, lies);

    float line0 = 1.9 + 0.7 * patch + 0.5 * RockNoise(world / 0.9), salt = smoothstep(line0 + 0.8, line0 - 0.5, above) * smoothstep(0.5, 1.7, above + 0.4 * patch);
    col = lerp(col, half3(0.33, 0.29, 0.205) * (0.75 + 0.6 * grain + 0.25 * c.drum), 0.52 * salt * (1.0 - 0.6 * joint) * saturate(0.75 + 0.5 * broad));
    float weed = 1.0 - smoothstep(0.2, 1.3, above + 0.6 * patch + 0.3 * grain);
    col = lerp(col, lerp(half3(0.03, 0.034, 0.012), half3(0.1, 0.075, 0.028), saturate(0.5 + 0.9 * RockNoise(world / 0.45))), 0.88 * weed);
    RockMiddle middle = (RockMiddle)0;
    [branch] if (tangle)
    {
        middle = RockMiddleAt(world, n, float2(broad, patch), footprint);
        float bare = (1.0 - turf) * (1.0 - 0.7 * weed);
        col *= 1.0 + bare * (0.2 * (middle.own - 0.5) + (0.14 + 0.2 * fresh) * middle.lip + (0.12 + 0.25 * fresh) * middle.chip);
        col *= (1.0 - 0.5 * bare * middle.shade) * (1.0 - 0.6 * bare * middle.joint);
        middle.bump *= bare;
    }
    float showered = 0.0;
    [branch] if (FallNear(world)) col = FallWetted(col, world, n, patch, grain, footprint, showered);
    r.wet = max(max(max(0.8 * damp, weed), 0.4 * (1.0 - smoothstep(1.2, 2.6, above))), showered);
    r.colour = max(col, 0.004);

    float round_ = lerp(0.3, 0.1, endOn) * shown * (1.0 - 0.5 * saturate(0.4 / max(footprint * 6.0, 0.4)));
    float2 leans = c.off * round_ - 0.8 * ended * c.tilt;
    float3 bulge = -(c.across * leans.x + c.aside * leans.y);
    float e = max(0.05, footprint * 0.7);
    float3 rough = (float3(RockGrain(world + float3(e, 0, 0), footprint), RockGrain(world + float3(0, e, 0), footprint), RockGrain(world + float3(0, 0, e), footprint)) - grain) / e;
    float3 pitted = 0.0;
    [branch] if (footprint < 0.03)
    {
        float close = saturate(1.6 - footprint / 0.02), pit = ColumnPits(world, footprint), g = 0.006;
        float3 slope = float3(ColumnPits(world + float3(g, 0, 0), footprint), ColumnPits(world + float3(0, g, 0), footprint), ColumnPits(world + float3(0, 0, g), footprint)) - pit;
        float edge = c.joint - 0.075 * saturate(0.35 + 1.3 * RockNoise(world / 0.17 + 91.0)) - 0.03 * RockNoise(world / 0.05 + 93.0);
        float chipped = close * plain * smoothstep(0.012, -0.012, edge) * (1.0 - joint);
        r.colour *= (1.0 - 0.4 * close * pit) * lerp(1.0, 1.45 + 0.5 * grain, 0.55 * chipped * (1.0 - r.wet));
        pitted = -0.002 * close * slope / g - 0.55 * chipped * parting;
    }
    float skin = smoothstep(1.5, 0.5, above + 0.35 * patch);
    r.colour *= 1.0 - 0.45 * skin * (1.0 - weed);
    r.wet = max(r.wet, 0.85 * skin);
    r.bump = middle.bump + pitted + bulge + 0.1 * rough + c.along * (0.13 * (c.drum - 0.5) * fineShown * sideOn);
    return r;
}

BrokenRock StandingRockOf(BrokenStone stone, float3 local, float3 p, float3 n, float4 look, float lies, float footprint)
{
    [branch] if (look.w > 0.25 && look.w < 0.75) return ColumnRockOf(local, n, p.y, lies, footprint, look.x);
    stone.old = half3(0.13, 0.122, 0.109);
    stone.dark = half3(0.058, 0.056, 0.053);
    stone.pale = half3(0.19, 0.178, 0.156);
    return BrokenRockOf(stone, p, n, look, lies, footprint);
}

#endif
