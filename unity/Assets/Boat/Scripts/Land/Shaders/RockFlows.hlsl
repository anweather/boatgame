// Flows of lava of very unlike thickness (#1770, LandPlan/LayerFlows.cs, number for number): which of the eight a place lies in where each edge between
// two wanders on its own, where its front has fallen, which of its ledges are green, and the tint of its columns and of the broken chunks over them.
// Read by RockLayers.hlsl under _ROCK_FLOWS alone, in the place of the page's own even layers.
#ifndef BOAT_ROCK_FLOWS
#define BOAT_ROCK_FLOWS

static const int LayerWanderSalt = 517, LayerFallenSalt = 518, LayerGreenSalt = 519;
static const float LayerFallenWide = 29.0, LayerGreenWide = 34.0, LayerSoftShare = 0.45, LayerChunkLeast = 1.5, LayerChunkMore = 2.4, LayerChunkWide = 1.45;

float LayerFlowTall(RockPage page, int k)
{
    int j = k & 7;
    return j < 4 ? page.low[j] : page.high[j - 4];
}

float LayerFlowBare(RockPage page, int k)
{
    int j = k & 7;
    float low = j > 3 ? dot(page.low, 1.0) : j > 2 ? page.low.x + page.low.y + page.low.z : j > 1 ? page.low.x + page.low.y : j > 0 ? page.low.x : 0.0;
    float high = j > 6 ? page.high.x + page.high.y + page.high.z : j > 5 ? page.high.x + page.high.y : j > 4 ? page.high.x : 0.0;
    return page.way.x + (k >> 3) * page.worn.z + low + high;
}

float LayerFlowEdge(RockPage page, int k, float2 at)
{
    return LayerFlowBare(page, k) + page.way.y * LayerNoise(at * page.way.z + float2(0.37 * k, 0.0), LayerWanderSalt + 8 * (k & 63));
}

float LayerFallen(RockPage page, int k, float2 at)
{
    return saturate(4.0 * (LayerNoise(at / LayerFallenWide + float2(3.7 * (k & 63), 0.0), LayerFallenSalt) - 1.0 + 2.6 * page.worn.x));
}

LayerHere LayerAt(RockPage page, float3 p)
{
    int seed = (int)page.bedded.y;
    float level = p.y - page.laid.z * p.x - page.laid.w * p.z - page.bedded.x * LayerNoise(p.xz / LayerSwellWide, LayerSwellSalt + 16 * seed);
    int k = 8 * (int)floor((level - page.way.x) / page.worn.z), last = k + 7;
    [unroll] for (int plain = 0; plain < 7; plain++) if (k < last && LayerFlowBare(page, k + 1) <= level) k++;
    k -= 3;
    float from = LayerFlowEdge(page, k, p.xz), to = LayerFlowEdge(page, k + 1, p.xz);
    [loop] for (int look = 0; look < 7 && to <= level; look++)
    {
        from = max(from, to);
        k++;
        to = LayerFlowEdge(page, k + 1, p.xz);
    }
    LayerHere h;
    h.layer = k;
    h.up = level - from;
    h.thick = max(to - from, 0.01);
    h.edge = h.up < 0.5 * h.thick ? k : k + 1;
    h.block = 0u;
    h.soft = LayerHigh(LayerHash(k, seed, LayerSoftSalt)) < LayerSoftShare ? min(LayerSoftMost * h.thick, lerp(page.bedded.z, page.bedded.w, LayerHigh(LayerHash(k, seed, LayerEdgeSalt)))) : 0.0;
    float bare = LayerFlowTall(page, k), share = bare < page.way.w ? 0.0 : clamp(page.parted.z + 0.5 * (LayerLow(LayerHash(k, seed, LayerEdgeSalt + 20)) - 0.5), 0.0, 0.95);
    h.stone = LayerFallen(page, k, p.xz) > 0.5 ? h.soft : h.soft + share * (h.thick - h.soft);
    h.top = h.thick - min(3.5, LayerTopShare * h.thick);
    h.wide = page.parted.y * clamp(0.8 + bare / 60.0, 0.85, 1.4);
    h.shift = 5.3 * (k & 63);
    return h;
}

float LayerGreen(RockPage page, int edge, float2 at)
{
    return smoothstep(-0.15, 0.2, LayerNoise(at / LayerGreenWide + float2(5.1 * (edge & 63), 0.0), LayerGreenSalt) - 1.0 + 2.0 * page.worn.y);
}

half3 LayerFlowTint(LayerHere here, LayerJoint cut, float3 p, float upright, float shown, float broad, float patch, float runs, float crooked, float footprint)
{
    float cracks = RockNoise(p / float3(6.5, 34.0, 6.5) + 51.0) + 0.35 * RockNoise(p / float3(2.1, 9.0, 2.1) + 13.0) * RockSeen(2.1, footprint);
    float standing = here.up < here.stone ? 1.0 : 0.0;
    uint chunk = cut.cell ^ (uint)(here.layer * 7919);
    float tall = LayerChunkLeast + LayerChunkMore * LayerLow(chunk), up = (here.up + tall * LayerHigh(chunk)) / tall;
    half3 tint = standing > 0.5 ? half3(0.9, 0.91, 0.93) * (1.0 + 0.22 * runs) : half3(1.02, 1.0, 0.96) * (1.0 + 0.3 * patch + crooked + 0.2 * runs);
    tint *= 1.0 - 0.42 * upright * smoothstep(0.13 + 0.05 * footprint, 0.0, abs(cracks)) * saturate(0.5 + 1.5 * broad);
    return tint * (1.0 + 0.32 * (1.0 - standing) * shown * (LayerLow(chunk * 0x9E3779B1u + (uint)(int)floor(up) * 0x85EBCA77u) - 0.5));
}

float LayerFlowGrass(RockPage page, LayerHere here, float3 p, float3 n, float wander)
{
    float tufts = smoothstep(-0.25, 0.4, RockNoise(p / 1.1 + 29.0) + 0.7 * wander);
    return tufts * lerp(LayerGreen(page, here.edge, p.xz), 1.0, smoothstep(0.93, 0.985, n.y) * smoothstep(-0.2, 0.3, wander + 0.35));
}

#endif
