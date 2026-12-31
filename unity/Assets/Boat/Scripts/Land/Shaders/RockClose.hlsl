// A loose rock as one walks past it (667), a part of Land.shader: its stone in the island's own colour with grit, edges knocked off unevenly, cracks that run in from
// an edge along the stone's own joints and end, crusts of lichen of three ages with torn rims where rain and light come, moss low on the shaded side, the ground's dirt
// and shade at its foot, dark where water stands, bleached and with small shells by the salt. What each corner knows is in RockKnown.cs. All of it fades before it
// could shimmer.
#ifndef BOAT_ROCK_CLOSE
#define BOAT_ROCK_CLOSE

static const float RockEdgeReach = 0.5, RockDull = 0.22;

struct LooseRock
{
    half3 color;
    float3 n;
    float wet;
    float banked;
};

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

half3 RockCrusted(half3 rock, float3 p, float2 crust, RockGrit g, float pixel)
{
    float rain = saturate(crust.x);
    float4 l = RockValue(p * 2.9 + 41.0);
    float torn = (g.small.x - 0.5) * 0.3 + (g.fine.x - 0.5) * 0.27, soft = 0.05 + 2.0 * pixel, crumbs = smoothstep(0.24, 0.46, g.fine.x);
    half light = dot(rock, half3(0.3, 0.59, 0.11));
    half3 oldest = lerp(_Lichen.rgb, _LichenPale.rgb, 0.4) * half3(1.12, 1.0, 1.06) * (0.24 + 0.26 * g.small.x + 0.24 * g.fine.x) + 0.3 * light;
    half3 younger = lerp(_Lichen.rgb * half3(0.8, 0.95, 0.7), _LichenPale.rgb, 0.12) * (0.3 + 0.36 * g.fine.x);
    half shown = lerp(0.42, 1.0, saturate(light * 11.0));
    oldest *= shown;
    younger *= shown;
    float at = l.x * 0.62 + g.middle.x * 0.38 + (g.broad.x - 0.5) * 0.3 + torn + (g.specks - 0.5) * 0.16, from = lerp(0.8, 0.49, sqrt(rain));
    float old_ = smoothstep(from, from + soft, at), hollow = smoothstep(from + 0.13, from + 0.3, at + 0.3 * (g.small.x - 0.5));
    float thick = saturate(1.5 - pixel / 0.003), rim = saturate(1.0 - abs(at - from - 0.6 * soft) / (0.035 + soft));
    half3 c = lerp(rock * (1.0 - 0.45 * thick * rim * (1.0 - old_)), oldest * (1.0 + 0.3 * thick * rim), old_ * (0.84 - 0.6 * hollow) * lerp(0.78, 1.0, crumbs));
    float mid = (1.0 - l.x) * 0.5 + g.broad.x * 0.2 + (1.0 - g.middle.x) * 0.3 + torn * 1.2, midFrom = lerp(0.82, 0.58, sqrt(rain));
    c = lerp(c, younger, 0.7 * smoothstep(midFrom, midFrom + soft, mid + (g.specks - 0.5) * 0.18));
    float young = g.middle.x * 0.45 + g.broad.x * 0.35 + (g.small.x - 0.5) * 0.6 + (g.fine.x - 0.5) * 0.3 + 0.1, youngFrom = 1.02 - 0.42 * crust.y - 0.08 * rain;
    return lerp(c, _LichenBright.rgb * (0.4 + 0.25 * g.fine.x), 0.85 * rain * smoothstep(youngFrom, youngFrom + soft, young));
}

float RockCracked(float3 p, float3 n, float3 across, float apart, float own, float far, RockGrit g, float pixel, out float beside)
{
    float s = dot(p, across) / apart + own * 7.3 + (g.broad.x - 0.5) * 0.5 + (g.middle.x - 0.5) * 0.16 + (g.small.x - 0.5) * 0.035, which = floor(s);
    float flat = dot(n, across), in_ = sqrt(max(1.0 - flat * flat, 0.0)), off = abs(s - which - 0.5) * apart / max(in_, 0.2);
    float runs = frac(sin(which * 12.9898 + own * 78.233) * 43758.5453) * 0.62 - 0.22;
    float left = saturate((runs - far) / 0.22) * smoothstep(0.35, 0.6, in_), wide = 0.009 * left * left * saturate(2.2 * g.middle.x - 0.25);
    beside = left * saturate(1.0 - off / 0.035);
    return left > 0.0 ? (1.0 - smoothstep(wide * 0.5, wide + pixel, off)) * min(1.0, wide * 1.6 / (wide * 0.6 + pixel)) : 0.0;
}

#ifdef ROCK_WORN
#include "WornEdge.hlsl"
#endif

LooseRock RockClose(half3 rock, float3 p, float3 n, float3 faceN, float4 crust, float2 knows, float dry, half3 ground, float seaAbove, float pixel
    #ifdef ROCK_WORN
    , float4 edges, float2 code, float inner, float3 fromEye
    #endif
    )
{
    LooseRock r;
    float told = floor(crust.z - 1.0), round_ = floor(told * 0.25), shape = told - 4.0 * round_, own = frac(crust.z), far = knows.y * RockEdgeReach;
    #ifdef ROCK_WORN
    WornSeen worn = WornEdges(edges, code, inner, round_, p, faceN, fromEye, ddx(fromEye), ddy(fromEye));
    clip(0.5 - worn.over);
    p += fromEye * (worn.into / max(length(fromEye), 1e-3));
    #endif
    RockGrit g = RockGritAt(p, pixel);
    float soft = shape < 0.5 ? 1.0 : shape < 1.5 ? 0.3 : 0.16;
    #ifdef ROCK_WORN
    float afar = smoothstep(WornWhole, WornTo, length(fromEye));
    float knocked = 1.0 - smoothstep(0.012, 0.05, knows.y * RockEdgeReach + (g.middle.x - 0.5) * 0.09 + (g.small.x - 0.5) * 0.05);
    float rubbed = worn.turned * worn.turned * (0.35 + 0.65 * g.small.x) * (1.0 - worn.bitten);
    float3 m = normalize(lerp(faceN, n, max(soft, 0.8 * knocked * afar) * (1.0 - worn.turned)) + (worn.n - faceN) * (shape < 0.5 ? 0.5 : 1.0));
    crust.xy *= 1.0 - 0.75 * worn.bitten - 0.3 * worn.turned;
    knows.x = knows.x * (1.0 - 0.8 * worn.bitten) + worn.inner * saturate(knows.x * 3.0) * 0.4;
    #else
    float knocked = 1.0 - smoothstep(0.012, 0.05, far + (g.middle.x - 0.5) * 0.09 + (g.small.x - 0.5) * 0.05);
    float3 m = normalize(lerp(faceN, n, max(soft, 0.8 * knocked)));
    #endif
    float3 lean = g.broad.yzw * 0.1 + g.middle.yzw * 0.17 + g.small.yzw * 0.24 + g.fine.yzw * 0.22;

    rock *= lerp(half3(0.84, 0.85, 0.88), half3(1.2, 1.14, 1.05), frac(own * 7.7));
    float patchy = smoothstep(0.32, 0.68, g.broad.x * 0.45 + g.middle.x * 0.55);
    half3 c = rock * (0.84 + 0.4 * g.broad.x + 0.34 * g.middle.x) * (0.78 + 0.44 * g.small.x) * (0.7 + 0.6 * g.fine.x) * (1.0 + (g.specks - 0.5) * lerp(0.2, 0.85, patchy));
    float holed = smoothstep(0.38, 0.68, g.middle.x * 0.6 + g.broad.x * 0.4);
    c *= 1.0 - (0.12 + 0.5 * holed) * smoothstep(0.27, 0.13, g.fine.x) + (0.75 - 0.5 * holed) * patchy * patchy * smoothstep(0.76, 0.86, g.specks);
    c = lerp(c, c * half3(1.2, 0.98, 0.74), 0.75 * smoothstep(0.5, 0.78, g.broad.x * 0.6 + g.middle.x * 0.25 + g.small.x * 0.15));
    c = lerp(c, dot(c, half3(0.3, 0.59, 0.11)) * half3(1.3, 1.28, 1.24), 0.55 * knocked * (0.4 + 0.6 * g.small.x));
    #ifdef ROCK_WORN
    c = lerp(c, lerp(c, dot(c, half3(0.3, 0.59, 0.11)), 0.3) * half3(1.42, 1.37, 1.3), max(0.75 * rubbed, 0.6 * worn.bitten));
    #endif
    float beside = 0.0, crack = 0.0;
    [branch] if (far < RockEdgeReach && pixel < 0.02)
    {
        float turn = own * 6.2832, b1, b2;
        float3 bed = normalize(float3(0.16 * cos(turn), 1.0, 0.16 * sin(turn))), joint = normalize(float3(cos(turn), 0.22, sin(turn)));
        bool lies = shape > 1.5 && shape < 2.5;
        crack = RockCracked(p, m, joint, lies ? 1.1 : 0.47, own, far, g, pixel, b1);
        crack = max(crack, RockCracked(p, m, bed, lies ? 0.17 : 0.62, own + 0.31, far, g, pixel, b2));
        beside = max(b1, b2);
        lean += (g.small.yzw + g.middle.yzw) * (0.25 * beside);
    }
    [branch] if (crust.x > 0.004) c = RockCrusted(c, p, crust.xy, g, pixel);
    c *= (1.0 - 0.8 * crack) * (1.0 - 0.18 * beside);

    float mossy = knows.x + 0.3 * beside * knows.x + (g.middle.x - 0.5) * 0.5 * saturate(knows.x * 4.0) + ((g.small.x - 0.5) * 0.4 + (g.fine.x - 0.5) * 0.25) * saturate(knows.x * 4.0);
    float moss = smoothstep(0.3, 0.5 + 3.0 * pixel, mossy);
    half3 green = lerp(_FloorGreen.rgb * half3(0.34, 0.27, 0.24), _FloorGreen.rgb * half3(1.1, 0.8, 0.7), saturate(0.15 + 0.5 * g.fine.x + 0.45 * g.small.x + 0.25 * (m.y - 0.3)));
    float edge = 4.0 * moss * (1.0 - moss);
    c = lerp(c * (1.0 - 0.5 * edge), green, moss * 0.94);
    lean = lerp(lean, g.small.yzw * 0.4 + g.fine.yzw * 0.4, moss) - (g.middle.yzw * 0.45 + g.small.yzw * 0.3) * edge;

    #ifdef ROCK_WORN
    c *= 1.0 - 0.62 * worn.inner;
    #endif
    float above = crust.w;
    r.wet = max((1.0 - dry) * smoothstep(0.4, 0.12, above + (g.middle.x - 0.5) * 0.3), smoothstep(0.85, 0.35, seaAbove + (g.middle.x - 0.5) * 0.4 + (g.broad.x - 0.5) * 0.3));
    c *= lerp(half3(1.0, 1.0, 1.0), half3(0.52, 0.52, 0.5), r.wet);
    float salt = smoothstep(2.3, 1.2, seaAbove + (g.broad.x - 0.5) * 0.8);
    [branch] if (salt > 0.0)
    {
        c = lerp(c, dot(c, half3(0.3, 0.59, 0.11)) * half3(1.42, 1.36, 1.24), 0.5 * salt * (1.0 - r.wet));
        float strewn = g.fine.x + (g.specks - 0.5) * 0.3 + (g.small.x - 0.5) * 0.4 + (g.middle.x - 0.5) * 0.9 + (g.broad.x - 0.5) * 0.4;
        float shells = smoothstep(0.7, 0.92, strewn) * smoothstep(1.35, 0.9, seaAbove + (g.middle.x - 0.5) * 0.5);
        c = lerp(c, half3(0.46, 0.43, 0.36) * (0.6 + 0.6 * g.specks), 0.5 * salt * shells);
    }
    float banked = 0.0;
    [branch] if (above < 0.6)
    {
        c *= lerp(0.45, 1.0, smoothstep(-0.02, 0.4, above + (g.middle.x - 0.5) * 0.12));
        float inland = smoothstep(1.7, 2.6, seaAbove);
        banked = smoothstep(0.03, -0.03 - pixel, above - lerp(0.12, 0.24, inland) * (g.middle.x * g.broad.x + 0.5 * inland * (g.middle.x - 0.45))
            - lerp(0.03, 0.12, inland) * (g.small.x - 0.4) - 0.07 * (g.fine.x - 0.5));
        float sandy = (0.72 + 0.16 * g.small.x) * lerp(0.74, 1.0, smoothstep(-0.02, 0.14, above)), earthy = (0.2 + 0.7 * g.small.x + 0.5 * g.fine.x) * lerp(0.6, 1.0, saturate(above * 6.0));
        c = lerp(c, ground * lerp(sandy, earthy, inland) * (0.85 + 0.3 * g.specks), banked);
    }
    m = normalize(lerp(m, float3(0.0, 1.0, 0.0), 0.8 * banked));
    lean *= 1.0 - 0.7 * banked;
    r.wet *= 1.0 - banked;
    r.banked = banked;
    r.color = c;
    r.n = normalize(m - (lean - dot(lean, m) * m));
    return r;
}

#endif
