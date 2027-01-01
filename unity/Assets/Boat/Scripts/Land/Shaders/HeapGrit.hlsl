// The ground between a heap's blocks (692, -real-heaps, _HEAP_GRIT alone): broken bits of the wall's own stone of two sizes, each its own tone and domed, brown soil that
// has washed in between and over them, grass where the heap is old, bare pale bits where the wall broke last; at the sea's foot dark and wet. Far off, where no bit is as
// wide as a dot, it is their mean.
#ifndef BOAT_HEAP_GRIT
#define BOAT_HEAP_GRIT

struct GritBit
{
    float2 tips;
    float stands, own;
};

GritBit GritAt(float2 q, float rolled)
{
    float2 base = floor(q);
    GritBit g;
    g.tips = 0.0;
    g.own = 0.0;
    g.stands = -1.0;
    [unroll] for (int j = -1; j <= 1; j++)
        [unroll] for (int i = -1; i <= 1; i++)
        {
            float2 cell = base + float2(i, j);
            float h = RockHash(cell.xyy + 3.1), k = RockHash(cell.yxx + 17.7), m = frac(13.0 * h + 5.0 * k), turn = 6.2832 * frac(7.0 * h + 3.0 * k);
            float2 off = cell + 0.1 + 0.8 * float2(h, k) - q, way = float2(cos(turn), sin(turn)), along = float2(dot(off, way), dot(off, float2(-way.y, way.x)));
            float2 a = abs(along) * float2(1.0, 1.2 + 0.7 * k);
            float broken = max(max(a.x, a.y), dot(along, float2(0.62 + 0.5 * h, 0.9 - 0.5 * k)));
            float stands = 0.1 + 0.5 * m * m - lerp(broken, 0.9 * length(a), rolled);
            if (stands > g.stands)
            {
                g.stands = stands;
                g.tips = float2(h, k) - 0.5;
                g.own = m;
            }
        }
    return g;
}

static const float GritBig = 0.21, GritSmall = 0.066, GritCobble = 0.36, GritTips = 1.3, GritApart = 0.5;

float HeapWet(float high, float patch, float lee)
{
    return (1.0 - smoothstep(1.2, 3.1, high + 0.5 * patch)) * (1.0 - lee);
}

BrokenRock HeapGritOf(BrokenStone stone, half3 cool, half3 warm, float3 p, float3 n, float fresh, float lies, float footprint)
{
    BrokenRock r;
    float broad = RockNoise(p / 7.5 + 2.0), patch = RockNoise(p / 1.7 + 4.0), grain = RockNoise(p / 0.31 + 7.0) * RockSeen(0.31, footprint);
    float dust = RockNoise(p / 0.03 + 9.0) * RockSeen(0.03, footprint);
    float soil = saturate(0.45 + 0.55 * broad + 0.4 * patch) * (1.0 - 0.85 * fresh), seenBig = RockSeen(GritBig, footprint), seenSmall = RockSeen(GritSmall, footprint);
    bool east = abs(n.x) > max(n.y, abs(n.z)), north = !east && abs(n.z) > n.y;
    float2 q = east ? p.zy : north ? p.xy : p.xz;
    half3 mean = lerp(cool, warm, 0.5) * 0.8, dirt = lerp(mean * half3(0.66, 0.58, 0.46), half3(0.13, 0.1, 0.066), 0.35) * (1.0 + 0.2 * grain + 0.16 * patch + 0.22 * dust);
    half3 c = lerp(mean * (1.0 + 0.16 * grain), dirt, 0.35 + 0.55 * soil);
    float2 lean = 0.0;
    float laid = 0.0, rolled = 0.6 * smoothstep(3.4, 1.9, p.y) * (1.0 - stone.lee), dulled = 1.0 - 0.3 * rolled;
    c *= 1.0 - 0.38 * rolled;
    [branch] if (seenSmall > 0.0)
    {
        GritBit bit = GritAt(q / GritSmall, rolled);
        float lain = step(0.8 * soil - 0.1, frac(5.0 * bit.own)) * seenSmall;
        laid = smoothstep(0.0, 0.06, bit.stands) * lain;
        float3 between = c * (1.0 - 0.45 * lain * smoothstep(-0.16, 0.0, bit.stands) * (1.0 - laid));
        c = lerp(between, lerp(c, lerp(cool, warm, frac(5.0 * bit.own)) * (0.56 + 0.34 * bit.own + 0.2 * dust) * dulled, GritApart), laid);
        lean = bit.tips * laid;
    }
    [branch] if (seenBig > 0.0)
    {
        GritBit bit = GritAt(q / GritBig + 0.2 * patch, rolled);
        float lain = step(0.25 + 0.5 * soil, frac(9.0 * bit.own)) * seenBig, big = smoothstep(0.0, 0.035, bit.stands) * lain;
        half3 own_ = lerp(cool, warm, frac(9.0 * bit.own)) * (0.58 + 0.3 * bit.own + 0.18 * grain + 0.22 * dust) * dulled * (0.75 + 0.4 * saturate(4.0 * bit.stands));
        c = lerp(c * (1.0 - 0.5 * lain * smoothstep(-0.1, 0.0, bit.stands)), lerp(c, own_, GritApart), big);
        lean = lerp(lean, bit.tips, big);
        laid = max(laid, big);
    }
    [branch] if (rolled > 0.0)
    {
        float seen = RockSeen(GritCobble, footprint) * saturate(2.0 * rolled);
        GritBit bit = GritAt(q / GritCobble + 0.3 * patch + 5.0, 0.45);
        float lain = step(0.5, frac(3.0 * bit.own + 0.3 * broad)) * seen, big = smoothstep(0.0, 0.03, bit.stands) * lain;
        half3 own_ = lerp(cool, warm, frac(9.0 * bit.own)) * (0.4 + 0.3 * bit.own + 0.2 * grain + 0.2 * dust) * (0.7 + 0.45 * saturate(3.0 * bit.stands));
        c = lerp(c * (1.0 - 0.45 * lain * smoothstep(-0.2, 0.0, bit.stands)), own_, big);
        lean = lerp(lean, bit.tips * 0.6, big);
        laid = max(laid, big);
    }
    r.bump = GritTips * (east ? float3(0.0, lean.y, lean.x) : north ? float3(lean.x, lean.y, 0.0) : float3(lean.x, 0.0, lean.y));
    float grown = smoothstep(0.55, 0.85, soil + 0.3 * grain) * smoothstep(0.62, 0.85, n.y) * smoothstep(2.4, 4.2, p.y) * (1.0 - 0.7 * laid) * (1.0 - fresh);
    c = lerp(c, lerp(stone.turfDeep, stone.turfPale, saturate(0.5 + 0.7 * patch + 0.4 * grain)) * (1.0 + 0.35 * grain + 0.3 * dust), 0.8 * grown);
    c = lerp(c, stone.pale, 0.35 * fresh);
    c *= lerp(0.5, 1.05, lies);
    r.wet = HeapWet(p.y + 0.25 * grain, patch, stone.lee);
    r.colour = max(lerp(c, stone.dark * (0.24 + 0.22 * laid * (0.5 + 0.8 * grain + 0.5 * dust)), 0.88 * r.wet), 0.004);
    return r;
}

#endif
