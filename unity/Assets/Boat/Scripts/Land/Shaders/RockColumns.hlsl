// The Evening Door's lava flows painted (#1660), from the same sums as their shape is made by (LandPlan/LavaFlows.cs and RockColumns.cs, function for
// function and number for number; RockColumnsTests compares the files): which flow a place lies in and how far up it, which column it belongs to, how
// near its joint with the next, where it is cracked across, and what the weather did to it. Each flow a shade of its own; red soil between two;
// charcoal columns, each a shade off its neighbour, dark joints; the small crooked stone over them; a brown rubbly top; grass on every ledge,
// greenest by the water that seeps from the soil and runs down the flow below; birds' white; ochre lichen on what lies open; a pale band and weed at
// the sea. Compiled only for a rock that has columns (_ROCK_COLUMNS). Takes a place in the island's own metres.
#ifndef BOAT_ROCK_COLUMNS
#define BOAT_ROCK_COLUMNS

static const float ColumnsNorth = -10.0, ColumnWide = 1.16, ColumnThinWide = 0.95, ColumnCrookedWide = 0.27, ColumnUneven = 0.52, ColumnRow = 0.866, ColumnClump = 8.0, ColumnBayWide = 54.0;
static const int ColumnLeg = 0, ColumnTangle = 1, ColumnCoast = 2;

static const float FlowDipEast = 0.014, FlowDipNorth = 0.047, FlowArchEast = -310.0;
static const int Flows = 14;
static const float FlowTops[Flows] = { -4.0, 50.0, 73.0, 90.0, 131.0, 146.0, 167.0, 185.0, 217.0, 234.0, 268.0, 288.0, 330.0, 400.0 };
static const float FlowStanding[Flows] = { 0.8, 0.88, 0.72, 0.64, 0.66, 0.1, 0.46, 0.15, 0.55, 0.12, 0.52, 0.3, 0.5, 0.5 };
static const float FlowSoils[Flows] = { 0.0, 1.6, 2.2, 1.2, 2.6, 1.4, 1.9, 1.1, 2.4, 1.3, 2.5, 1.2, 2.0, 2.0 };

struct FlowHere
{
    int flow;
    float up, thick, soil, columns, rubble;
};

struct ColumnFrame
{
    int set, clump;
    float side;
    FlowHere flow;
    float3 across, along, aside;
};

struct ColumnHere
{
    int set;
    float joint, own, other, drum, crack, back, backBeside;
    FlowHere flow;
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

float FlowSwell(float x, float y, float z)
{
    return 1.3 * sin(x / 83.0 + z / 117.0 + y / 57.0) + 0.9 * sin(z / 53.0 - x / 97.0 + y / 41.0);
}

float FlowLevel(float3 p)
{
    return p.y - FlowDipEast * (p.x - FlowArchEast) - FlowDipNorth * p.z - FlowSwell(p.x, p.y, p.z);
}

FlowHere FlowAt(float3 p, float ragged)
{
    float level = FlowLevel(p), from = -60.0;
    int k = 0;
    [unroll] for (int i = 0; i < Flows - 1; i++)
        if (level > FlowTops[i])
        {
            k = i + 1;
            from = FlowTops[i];
        }
    FlowHere f;
    f.flow = k;
    f.up = level - from;
    f.thick = FlowTops[k] - from;
    f.soil = FlowSoils[k];
    f.columns = f.soil + FlowStanding[k] * (f.thick - f.soil) + ragged * min(1.0, 0.04 * f.thick);
    f.rubble = f.thick - min(4.5, 0.16 * f.thick);
    return f;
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

ColumnFrame ColumnCoasted(uint own, float2 middle, int flow)
{
    own = own * 0x9E3779B1u + (uint)flow * 0x27D4EB2Fu;
    float turn = 6.2832 * ColumnLow(own * 0x85EBCA77u), lean = (flow < 2 ? 0.17 : 0.09) * ColumnHigh(own * 0x85EBCA77u);
    float fan = (flow < 2 ? 0.08 : 0.0) * saturate((230.0 - abs(middle.y)) / 90.0) * saturate((-170.0 - middle.x) / 40.0);
    ColumnFrame f = (ColumnFrame)0;
    f.set = ColumnCoast;
    f.clump = (int)(own >> 8 & 0xffffu);
    f.side = 1.0;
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
    ColumnFrame f = (ColumnFrame)0;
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
    if (f.set == ColumnCoast) return float3(dot(p, f.across), dot(p, f.along), dot(p, f.aside));
    float down = 45.0 - p.y, spread = f.side > 0.0 ? 0.0014 : 0.0011;
    return float3(p.x, p.y, f.side * (f.side * p.z - down * ((f.side > 0.0 ? 0.05 : 0.06) - 41.0 * spread)) / (1.0 + spread * down));
}

ColumnFrame ColumnFrameAt(float3 p)
{
    ColumnFrame f = (ColumnFrame)0;
    FlowHere flow = FlowAt(p, ColumnTongue(p));
    [branch] if (flow.up > flow.columns) f = ColumnTangled(p);
    else if (flow.flow < 2 && ColumnAtArch(p))
    {
        f.set = ColumnLeg;
        f.side = p.z < 0.0 ? -1.0 : 1.0;
        f.across = float3(1.0, 0.0, 0.0);
        float spread = f.side > 0.0 ? 0.0014 : 0.0011, down = 45.0 - p.y, lean = (f.side > 0.0 ? 0.05 : 0.06) + spread * ((f.side * p.z - down * ((f.side > 0.0 ? 0.05 : 0.06) - 41.0 * spread)) / (1.0 + spread * down) - 41.0);
        f.along = normalize(float3(0.0, 1.0, -f.side * lean));
        f.aside = float3(0.0, -f.along.z, f.along.y);
    }
    else
    {
        float2 middle;
        uint own = ColumnBay(p, middle);
        f = ColumnCoasted(own, middle, flow.flow);
    }
    f.flow = flow;
    return f;
}

float2 ColumnPlace(int salt, float wide, int i, int j)
{
    uint h = ColumnHash(i, j, salt);
    return float2(i + 0.5 * (j & 1) + ColumnUneven * (ColumnLow(h) - 0.5), (j + ColumnUneven * (ColumnHigh(h) - 0.5)) * ColumnRow) * wide;
}

static const float ColumnsFarthest = 0.71, GrainDots = 2.0;

ColumnHere ColumnAt(float3 world, float2 bent, float footprint)
{
    float3 p = float3(world.x, world.y, world.z - ColumnsNorth);
    ColumnFrame f = ColumnFrameAt(p);
    ColumnHere c = (ColumnHere)0;
    c.set = f.set;
    c.flow = f.flow;
    c.across = f.across;
    c.along = f.along;
    c.aside = f.aside;
    c.own = c.other = c.drum = 0.5;
    c.joint = c.crack = 9.0;
    c.toward = float2(1.0, 0.0);
    [branch] if (footprint > ColumnsFarthest) return c;
    float3 q = ColumnLaid(f, p);
    if (f.set == ColumnTangle) q.xz += bent + 0.3 * float2(sin(q.y / 1.9 + q.z / 2.7), sin(q.y / 2.3 + q.x / 3.1 + 1.0));
    float wide = f.set == ColumnTangle ? ColumnCrookedWide : ColumnWide, best = 1e6, next = 1e6;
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
    c.joint = (next - best) / (2.0 * max(length(beside - at), 1e-3));
    c.toward = (beside - at) / max(length(beside - at), 1e-3);
    c.off = (q.xz - at) / (0.5 * wide);
    uint h = ColumnHash(own.x, own.y, salt + 0x100000 * 5);
    c.own = ColumnLow(h);
    c.other = ColumnHigh(h);
    float tall = lerp(0.45, 1.6, (h >> 24) / 256.0) * (f.set == ColumnTangle ? 0.6 : 1.0), t = q.y / tall + 7.0 * c.own, here = floor(t);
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
    if (f.set == ColumnTangle)
    {
        c.back *= 0.25;
        c.backBeside *= 0.25;
    }
    c.tilt = lerp(0.05, 0.26, slants * slants) * float2(cos(way), sin(way));
    return c;
}

static const int Threads = 3;
static const float4 ThreadAt[Threads] = { float4(-335.0, 131.0, -1.0, 0.0), float4(-330.0, -141.0, -1.0, 0.0), float4(-112.0, 226.0, 0.3, -0.954) };
static const float2 ThreadFrom[Threads] = { float2(20.0, 152.0), float2(1.0, 140.0), float2(1.0, 145.0) };
#ifndef BOAT_FALLS_CLOCK
#define BOAT_FALLS_CLOCK
float _FallsClock;
#endif

float FlowWetted(float3 p, float footprint)
{
    int own = p.x > -200.0 ? 2 : p.z > 0.0 ? 0 : 1;
    float2 off = p.xz - ThreadAt[own].xy, outward = ThreadAt[own].zw, to = ThreadFrom[own];
    float aside = dot(off, float2(-outward.y, outward.x));
    [branch] if (abs(aside) > 9.0 || abs(dot(off, outward)) > 60.0 || p.y < to.x || p.y > to.y + 3.0) return 0.0;
    float ragged = RockNoise(float3(aside / 0.7, p.y / 11.0, own));
    return smoothstep(to.y + 3.0, to.y - 4.0, p.y) * smoothstep(6.5, 0.8, abs(aside + 1.6 * sin(p.y / 47.0 + own)) + 1.4 * ragged);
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
    float2 bent = 0.0;
    [branch] if (strays > 0.0 && footprint < ColumnsFarthest) bent = strays * float2(0.5 * RockNoise(world / 2.7 + 61.0) + 0.3 * RockNoise(world / 1.1 + 67.0), 0.5 * RockNoise(world / 2.3 + 73.0) + 0.3 * RockNoise(world / 1.2 + 79.0));
    ColumnHere c = ColumnAt(world, bent, footprint);
    float wide = c.set == ColumnTangle ? ColumnCrookedWide : ColumnWide, endOn = abs(dot(n, c.along)), sideOn = saturate(1.6 - 1.9 * endOn);
    float shown = saturate(1.35 - footprint / (0.45 * wide)) * (c.set == ColumnTangle ? 0.7 : 1.0), fineShown = saturate(1.3 - footprint / 0.11), grain = RockGrain(world, footprint);
    float broad = RockNoise(world / float3(17.0, 23.0, 17.0)), patch = RockNoise(world / 5.3 + 4.0);
    float distant = smoothstep(0.08, 0.45, footprint);
    bool tangle = c.set == ColumnTangle;
    FlowHere flow = c.flow;
    float wander = 0.5 * patch + 0.35 * grain, soiled = smoothstep(flow.soil + 0.35, flow.soil - 0.25, flow.up + 0.7 * wander), rubbly = smoothstep(flow.rubble - 0.5, flow.rubble + 0.9, flow.up + 1.6 * wander), beneath = flow.thick - flow.up;
    float flowTone = RockHash(float3(flow.flow, 3.1, 7.7)), upright0 = saturate(1.2 - 1.3 * abs(n.y));

    float tone = 1.0 + shown * (0.55 * (c.own - 0.5) + 0.3 * (c.drum - 0.5)) + 0.18 * broad + lerp(0.16, 0.05, distant) * patch;
    half3 col = lerp(half3(0.1, 0.1, 0.101), half3(0.15, 0.141, 0.125), saturate(0.45 + 0.5 * broad + 0.35 * (c.other - 0.5) * shown)) * tone;
    col *= 1.0 + 0.4 * grain;

    col = lerp(col, dot(col, 0.333) * lerp(half3(1.05, 1.0, 0.9), half3(0.91, 1.0, 1.12), flowTone), 0.85) * lerp(0.76, 1.24, frac(flowTone * 7.3)) * (tangle ? 1.18 : 0.8);
    float east = dot(world, c.across), along0 = dot(world, c.along), north = dot(world, c.aside);
    float bundles = RockNoise(float3(east / 3.1, along0 / 28.0, north / 3.1));
    float sheaf = 0.0, hackly = 0.0;
    [branch] if (tangle && footprint < 0.75)
    {
        sheaf = RockNoise(float3(east / 0.85, along0 / 7.0, north / 0.85) + 23.0) * RockSeen(0.85, footprint);
        hackly = RockNoise(world / 1.9 + 31.0) * RockSeen(1.9, footprint);
    }
    col *= 1.0 + 0.26 * sheaf + 0.3 * hackly;
    col *= 1.0 + (tangle ? 0.14 : 0.2) * bundles * lerp(1.0, 0.55, shown);
    [branch] if (!tangle && distant > 0.0)
    {
        float flutes = RockNoise(float3(east / 7.5, along0 / 70.0, north / 7.5) + 87.0), coarser = log2(max(footprint * GrainDots, ColumnWide) / ColumnWide), whole = exp2(floor(coarser)) * ColumnWide, share = frac(coarser);
        float staves = lerp(RockNoise(float3(east, along0 / 24.0, north) / whole + 127.0), RockNoise(float3(east, along0 / 24.0, north) / (2.0 * whole) + 127.0), share);
        float kept = lerp(1.0, 0.35, saturate(coarser / 3.0));
        col *= 1.0 + distant * 0.3 * flutes;
        col *= 1.0 + distant * upright0 * kept * (0.75 * staves - 0.5 * smoothstep(0.15, 0.6, -staves));
    }
    col *= tangle ? half3(1.0, 1.0, 0.99) : lerp(half3(0.95, 0.96, 0.98), half3(0.72, 0.745, 0.78), distant);
    col = lerp(col, half3(0.135, 0.108, 0.08) * (1.0 + 0.45 * grain + 0.3 * hackly), 0.62 * rubbly * (1.0 - soiled));
    half3 red = lerp(half3(0.138, 0.062, 0.039), half3(0.105, 0.07, 0.049), saturate(0.5 + 0.9 * patch)) * (1.0 + 0.5 * grain + 0.12 * patch);
    float seeps = smoothstep(0.05, 0.6, RockNoise(float3(world.x / 13.0, flow.flow * 3.7, world.z / 13.0) + 101.0) + 0.3 * broad);
    float runs = RockNoise(float3(world.x / 3.1 + 0.5 * patch, world.y / 65.0, world.z / 3.1) + 101.0), streaks = 0.0;
    [branch] if (footprint < 0.5) streaks = RockNoise(float3(world.x / 1.1, world.y / 17.0, world.z / 1.1) + 9.0);
    runs += 0.55 * streaks * RockSeen(1.2, footprint);
    float thread = FlowWetted(world, footprint);
    float wetRun = max(smoothstep(-0.1, 0.35, runs + 0.3 * seeps) * seeps * exp(-max(beneath, 0.0) / 17.0) * upright0, thread);
    col = lerp(col, col * half3(0.4, 0.41, 0.43), 0.45 * distant * smoothstep(0.12, 0.75, runs + 0.3 * broad) * upright0);
    col *= 1.0 - 0.3 * smoothstep(3.0, 0.0, abs(flow.up - flow.columns + 1.5 + 1.5 * patch)) * upright0;
    col = lerp(col, red, 0.9 * soiled * saturate(0.8 - 0.8 * broad));
    col *= lerp(0.72, 1.0, smoothstep(2.0, 17.0, above + 5.0 * patch));
    col *= 1.0 - 0.68 * wetRun;
    float streak = smoothstep(0.1, 0.65, streaks + 0.45 * bundles) * RockSeen(0.8, footprint);
    float upright = upright0, pale = streak * upright * (tangle ? 0.35 : 0.6) * saturate(0.5 + broad);
    col = lerp(col, half3(0.31, 0.3, 0.275), 0.34 * pale);

    float open = lies * saturate(0.55 + 0.75 * n.y - 0.25 * n.z - 0.2 * n.x);
    float grown = RockNoise(world / 2.3 + 40.0) * 0.5 + 0.4 * RockNoise(world / 6.1 + 11.0) + 0.35 * RockNoise(world / 0.8 + 19.0) * RockSeen(0.8, footprint) + 0.25 * grain + 0.5 * shown * (c.drum - 0.5);
    float spots = smoothstep(0.2, 0.55, grown + (tangle ? -0.1 : -0.24) + 0.5 * (open - 0.5)) * saturate(open * 2.2 - 0.25);
    float breath = saturate(open * 1.9 - 0.45) * saturate(0.62 + 0.5 * broad) * (tangle ? 0.7 : 0.5);
    float lichen = lerp(spots, 0.34 * breath, distant) * smoothstep(9.0, 30.0, above + 5.0 * broad);
    half3 ochre = lerp(half3(0.26, 0.19, 0.068), half3(0.215, 0.21, 0.125), saturate(0.55 + 0.6 * RockNoise(world / 3.7 + 21.0)));
    ochre = lerp(ochre, half3(0.205, 0.187, 0.115), distant);
    col = lerp(col, ochre * (0.8 + 0.5 * grain + 0.3 * c.drum), 0.48 * lichen);
    half3 clean = lerp(half3(0.36, 0.349, 0.325), half3(0.31, 0.3, 0.278), distant) * lerp(1.0, clamp(dot(col, 3.0), 0.3, 1.35), lerp(0.15, 0.6, distant)) * (1.0 + 0.3 * shown * (c.own - 0.5) + 0.12 * patch + 0.3 * grain);
    clean = lerp(clean, half3(0.43, 0.417, 0.387), 0.7 * (1.0 - 0.6 * distant) * smoothstep(0.35, 0.75, n.y + 0.12 * grain));
    col = lerp(col, clean, 0.94 * fresh * lerp(1.0, saturate(0.72 + 0.8 * RockNoise(world / float3(4.5, 7.0, 4.5) + 131.0)), 0.7 * distant));
    float colony = saturate(RockNoise(world / float3(37.0, 23.0, 37.0) + 60.0) * 2.6 - 0.25) * smoothstep(16.0, 30.0, above) * smoothstep(170.0, 110.0, above) * (1.0 - fresh);
    float limed = colony * max(smoothstep(-0.05, 0.4, 0.3 * bundles - runs) * upright0 * exp(-max(beneath - 0.5, 0.0) / 5.0), 0.6 * smoothstep(0.5, 0.8, n.y) * saturate(0.3 + patch));
    col = lerp(col, half3(0.56, 0.545, 0.485), 0.82 * limed);
    float lush = saturate(0.3 + 0.8 * seeps + 0.4 * broad + 0.8 * thread), banked = max(rubbly, smoothstep(flow.soil + 9.0, flow.soil + 5.0, flow.up)), turf = smoothstep(lerp(0.78, 0.4, banked), lerp(0.95, 0.62, banked), n.y + 0.14 * patch + 0.1 * grain + 0.12 * (rubbly + soiled)) * smoothstep(6.0, 12.0, above + 2.0 * patch) * (1.0 - fresh) * (1.0 - 0.6 * limed);
    half3 grown0 = lerp(half3(0.118, 0.125, 0.042), half3(0.052, 0.098, 0.022), lush) * (1.0 + 0.55 * grain + 0.3 * patch);
    col = lerp(col, grown0, turf);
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

    float roof = saturate(-1.8 * n.y - 0.2) * smoothstep(20.0, 30.0, above) * (1.0 - soiled), damp = saturate(max(roof * (0.55 + 0.7 * patch), 0.9 * wetRun));
    col *= 1.0 - 0.4 * roof * saturate(0.55 + 0.7 * patch);
    col = lerp(col, half3(0.045, 0.066, 0.024), 0.35 * wetRun * saturate(0.4 + patch) * (1.0 - turf));
    col *= lerp(lerp(0.62, 0.52, distant), 1.06, lies);

    float line0 = 1.9 + 0.7 * patch + 0.5 * RockNoise(world / 0.9), salt = smoothstep(line0 + 0.8, line0 - 0.5, above) * smoothstep(0.5, 1.7, above + 0.4 * patch);
    col = lerp(col, half3(0.33, 0.29, 0.205) * (0.75 + 0.6 * grain + 0.25 * c.drum), 0.52 * salt * (1.0 - 0.6 * joint) * saturate(0.75 + 0.5 * broad));
    float weed = 1.0 - smoothstep(0.2, 1.3, above + 0.6 * patch + 0.3 * grain);
    col = lerp(col, lerp(half3(0.03, 0.034, 0.012), half3(0.1, 0.075, 0.028), saturate(0.5 + 0.9 * RockNoise(world / 0.45))), 0.88 * weed);
    RockMiddle middle = (RockMiddle)0;
    [branch] if (tangle || soiled > 0.5)
    {
        middle = RockMiddleAt(world, n, float2(broad, patch), footprint);
        float bare = (1.0 - turf) * (1.0 - 0.7 * weed);
        col *= 1.0 + bare * (0.2 * (middle.own - 0.5) + (0.14 + 0.2 * fresh) * middle.lip + (0.12 + 0.25 * fresh) * middle.chip);
        col *= (1.0 - 0.5 * bare * middle.shade) * (1.0 - 0.6 * bare * middle.joint);
        middle.bump *= bare;
    }
    float splashed = smoothstep(11.0, 4.5, above + 2.6 * patch + 2.4 * broad) * (1.0 - weed) * (1.0 - turf);
    col *= 1.0 - 0.68 * splashed;
    float showered = 0.0;
    [branch] if (FallNear(world)) col = FallWetted(col, world, n, patch, grain, footprint, showered);
    r.wet = max(max(max(0.8 * damp, weed), 0.4 * (1.0 - smoothstep(1.2, 2.6, above))), showered);
    float reaches = lerp(0.55, 1.3, distant) + lerp(0.45, 0.9, distant) * sin(0.7 * _FallsClock + 5.0 * broad + world.z / 11.0) + 0.8 * patch;
    float swash = smoothstep(reaches, reaches - 0.7, above + 0.6 * grain) * saturate((-200.0 - world.x) / 50.0) * saturate(0.75 + 1.1 * patch);
    col = lerp(col, half3(0.62, 0.66, 0.67), lerp(0.6 * smoothstep(0.02, 0.3, grain + 0.35 * bundles), 0.8, distant) * swash);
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

static const float SprayHigh = 30.0, SprayThick = 0.27, SprayFull = 800.0;

float ColumnUnsprayed(float above, float away)
{
    return 1.0 - SprayThick * saturate(away / SprayFull) * exp2(-max(above, 0.0) / SprayHigh);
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
