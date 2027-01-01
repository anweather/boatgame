// The grit of loose rock close by, read by RockClose.hlsl (667) and by a heap's blocks (HeapBlock.hlsl): noise that tells its height and its slope in one asking, at five
// sizes, each left out where a dot is too wide to show it.
#ifndef BOAT_ROCK_GRIT
#define BOAT_ROCK_GRIT

void RockHashes(float3 c, out float4 low, out float4 high)
{
    c -= floor(c / 69.0) * 69.0;
    float3 next = step(c, 67.5) * (c + 1.0);
    float4 at = float4(c.xy, next.xy) + float4(50.0, 161.0, 50.0, 161.0);
    at *= at;
    at = at.xzxz * at.yyww;
    float2 by = 1.0 / (635.298681 + float2(c.z, next.z) * 48.500388);
    low = frac(at * by.x);
    high = frac(at * by.y);
}

float4 RockValue(float3 p)
{
    float3 i = floor(p), f = p - i, u = f * f * (3.0 - 2.0 * f), du = 6.0 * f * (1.0 - f);
    float4 low, high;
    RockHashes(i, low, high);
    float4 z0 = lerp(low, high, u.z), dz = high - low;
    float2 y0 = lerp(z0.xy, z0.zw, u.y), dy = z0.zw - z0.xy, yz = lerp(dz.xy, dz.zw, u.y);
    return float4(lerp(y0.x, y0.y, u.x), du * float3(y0.y - y0.x, lerp(dy.x, dy.y, u.x), lerp(yz.x, yz.y, u.x)));
}

static const float3x3 RockTurnA = float3x3(0.36, 0.48, -0.8, -0.8, 0.6, 0.0, 0.48, 0.64, 0.6);
static const float3x3 RockTurnB = float3x3(0.6, 0.0, 0.8, 0.64, 0.6, -0.48, -0.48, 0.8, 0.36);

struct RockGrit
{
    float4 broad, middle, small, fine;
    float smallSeen, fineSeen, specks;
};

RockGrit RockGritAt(float3 p, float pixel)
{
    RockGrit g;
    g.smallSeen = saturate(1.6 - pixel / 0.022);
    g.fineSeen = saturate(1.6 - pixel / 0.005);
    g.broad = RockValue(p * 1.45);
    float4 m = RockValue(mul(RockTurnA, p) * 5.3 + 17.0);
    g.middle = float4(m.x, mul(m.yzw, RockTurnA));
    g.small = float4(0.5, 0.0, 0.0, 0.0);
    g.fine = float4(0.5, 0.0, 0.0, 0.0);
    [branch] if (g.smallSeen > 0.0)
    {
        float4 s = RockValue(mul(RockTurnB, p) * 19.0 + 5.0);
        g.small = lerp(g.small, float4(s.x, mul(s.yzw, RockTurnB)), g.smallSeen);
    }
    [branch] if (g.fineSeen > 0.0)
    {
        float4 s = RockValue(mul(RockTurnA, p) * 83.0 + 3.0);
        g.fine = lerp(g.fine, float4(s.x, mul(s.yzw, RockTurnA)), g.fineSeen);
    }
    g.specks = 0.5;
    float specksSeen = saturate(1.6 - pixel / 0.0022);
    [branch] if (specksSeen > 0.0) g.specks = lerp(0.5, RockValue(mul(RockTurnB, p) * 230.0).x, specksSeen);
    return g;
}

#endif
