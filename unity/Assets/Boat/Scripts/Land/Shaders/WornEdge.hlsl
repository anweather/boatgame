// The edges of a loose rock as weather leaves them (697), under the word ROCK_WORN: what each corner is told of the four nearest edges, of which a dot takes three, is
// worked out as the rock is made (RockEdges.cs). Near an outer edge a dot knows its own flat face and the planes beyond the edges, and the stone there is what lies under
// all of them with their meeting worn round and bites broken off it. The look is followed in to that stone: where it meets it, the stone is painted and lit there; where it
// passes over it and out again, nothing is drawn, so the outline is worn and chipped too. All the planes are straight along a look, so a few steps of Newton's find the
// place from outside and never pass it. An inner corner is dark. Nothing past WornTo.
#ifndef BOAT_WORN_EDGE
#define BOAT_WORN_EDGE

static const float WornTo = 40.0, WornWhole = 26.0, InnerReach = 0.16;
static const float EdgeRoundLeast = 0.02, EdgeRoundGrows = 1.3, EdgeMost = 3.4, AlongAlone = 0.85, CornerFrom = 7.0, CornerGoes = 0.9, CornerWay = 0.6, CornerBreaks = 1.5;

struct WornSeen
{
    float3 n;
    float into, turned, bitten, inner, off, over;
};

float4 WornTurns(float2 code, out float4 wides)
{
    uint2 all = (uint2)(code + 0.25) >> 1;
    uint4 told = uint4(all.x & 2047, all.x >> 11, all.y & 2047, all.y >> 11);
    float4 turns = float4(told & 127);
    wides = 0.0085 * float4(told >> 7);
    return turns < 0.5 ? 0.0 : 0.0188 * turns + 0.0812;
}

float WornNoise(float3 p)
{
    float3 i = floor(p), f = p - i, u = f * f * (3.0 - 2.0 * f);
    float4 low, high;
    RockHashes(i, low, high);
    low = lerp(low, high, u.z);
    low.xy = lerp(low.xy, low.zw, u.y);
    return lerp(low.x, low.y, u.x);
}

float WornJoined(float a, float b, float soft, out float share)
{
    float h = max(soft - abs(a - b), 0.0) / soft;
    share = b > a ? 1.0 - 0.5 * h : 0.5 * h;
    return max(a, b) + 0.25 * soft * h * h;
}

WornSeen WornEdges(float4 told, float2 code, float inner, float round, float3 p, float3 faceN, float3 fromEye, float3 across, float3 down)
{
    WornSeen w;
    w.n = faceN;
    w.into = w.turned = w.bitten = w.inner = w.over = 0.0;
    float4 allWides, allTurns = WornTurns(code, allWides), allOff = allTurns > 0.0 ? max(told, 0.0) : 100.0, toldAcross = ddx(told), toldDown = ddy(told);
    float3 turns = allTurns.xyz, off = allOff.xyz, wides = allWides.xyz;
    w.off = min(min(off.x, off.y), min(off.z, allOff.w));
    float wide = EdgeRoundLeast * pow(EdgeRoundGrows, round), away = length(fromEye), innerOff = abs(inner);
    [branch] if (away < WornTo && min(w.off - 1.6 * EdgeMost * wide, innerOff - 1.6 * InnerReach) < 0.0)
    {
        float seen = saturate((WornTo - away) / (WornTo - WornWhole));
        [branch] if (innerOff < 1.6 * InnerReach)
        {
            float deep = saturate(1.0 - innerOff / (InnerReach * (0.6 + WornNoise(p * 6.1))));
            w.inner = deep * deep * seen;
        }
        float farthest = max(off.x, max(off.y, off.z));
        [branch] if (allOff.w < farthest)
        {
            bool3 far = off.x == farthest ? bool3(true, false, false) : off.y == farthest ? bool3(false, true, false) : bool3(false, false, true);
            off = far ? allOff.www : off;
            turns = far ? allTurns.www : turns;
            wides = far ? allWides.www : wides;
            toldAcross.xyz = far ? toldAcross.www : toldAcross.xyz;
            toldDown.xyz = far ? toldDown.www : toldDown.xyz;
        }
        float3 s = sin(turns), widths = min(wides, wide) * seen, roots = sqrt(s) * widths;
        bool3 near = turns > 0.0 && off * s < EdgeMost * roots;
        [branch] if (any(near))
        {
            float3 r1 = cross(down, faceN), r2 = cross(faceN, across), look = fromEye / away, planes[3];
            float by = dot(across, r1), lookIn = dot(look, faceN), broad = WornNoise(p * 1.7 + 7.0), ragged = 1.5 + 2.0 * smoothstep(0.3, 0.8, broad);
            by = 1.0 / (abs(by) > 1e-12 ? by : 1e-12);
            float3 nears = near ? widths : 1.0;
            float slightest = min(nears.x, min(nears.y, nears.z));
            bool corners = dot(float3(near), 1.0) > 1.5;
            float3 starts = -100.0, goes = 0.0, halves = 1.0, soft = 1e-3, bite = -1.0;
            int e;
            for (e = 0; e < 3; e++)
            {
                planes[e] = faceN;
                [branch] if (near[e])
                {
                    float3 out_ = -(r1 * toldAcross[e] + r2 * toldDown[e]) * by;
                    out_ *= rsqrt(max(dot(out_, out_), 1e-8));
                    float c = sqrt(max(1.0 - s[e] * s[e], 0.0)) * (turns[e] > 1.5708 ? -1.0 : 1.0), middle = WornNoise((p + out_ * (off[e] * AlongAlone)).zxy * 5.3 + 23.0), corner = 0.0;
                    if (corners)
                    {
                        float3 others = off + (e == 0 ? float3(100.0, 0.0, 0.0) : e == 1 ? float3(0.0, 100.0, 0.0) : float3(0.0, 0.0, 100.0));
                        corner = saturate(1.0 - min(others.x, min(others.y, others.z)) / (CornerFrom * widths[e]));
                    }
                    planes[e] = faceN * c + out_ * s[e];
                    starts[e] = -off[e] * s[e];
                    goes[e] = dot(look, planes[e]);
                    halves[e] = rsqrt(2.0 + 2.0 * c);
                    soft[e] = clamp(roots[e] * (ragged + 1.2 * middle) * (1.0 + CornerGoes * corner * corner), 1e-3, max(EdgeMost * roots[e], 1e-3));
                    bite[e] = widths[e] * s[e] * (1.5 * smoothstep(0.42, 0.8, middle * 0.7 + broad * 0.4) - 0.1);
                }
            }
            float at = 0.0, high = 0.0, rises = 0.0;
            float4 shares = float4(0.0, 0.0, 0.0, 1.0);
            for (int k = 0; k < 9; k++)
            {
                float own = at * lookIn;
                float3 others = starts + goes * at;
                high = own;
                rises = lookIn;
                shares = float4(0.0, 0.0, 0.0, 1.0);
                w.bitten = 0.0;
                for (e = 0; e < 3; e++)
                {
                    [branch] if (others[e] > high - soft[e])
                    {
                        float share;
                        high = WornJoined(high, others[e], soft[e], share);
                        rises = lerp(rises, goes[e], share);
                        shares *= 1.0 - share;
                        shares[e] = share;
                    }
                }
                float3 broken = (own + others) * halves + bite;
                int which = broken.x > max(broken.y, broken.z) ? 0 : broken.y > broken.z ? 1 : 2;
                [branch] if (broken[which] > high)
                {
                    high = broken[which];
                    rises = (lookIn + goes[which]) * halves[which];
                    shares = float4(which == 0, which == 1, which == 2, 1.0);
                    w.bitten = 1.0;
                }
                [branch] if (corners)
                {
                    float lost = min(others.x, min(others.y, others.z)), broke = (own + others.x + others.y + others.z - lost) * CornerWay + CornerBreaks * slightest;
                    if (broke > high)
                    {
                        float3 kept = float3(others > lost);
                        high = broke;
                        rises = (lookIn + dot(goes, kept)) * CornerWay;
                        shares = float4(kept, 1.0);
                        w.bitten = 1.0;
                    }
                }
                if (high < 2e-3) break;
                if (rises > -1e-3 || k == 8)
                {
                    w.over = rises > -1e-3 ? 1.0 : step(0.02, high);
                    break;
                }
                at -= high / rises;
            }
            w.into = at;
            w.n = normalize(faceN * shares.w + planes[0] * shares.x + planes[1] * shares.y + planes[2] * shares.z);
            w.turned = saturate(3.3333 * (1.0 - dot(w.n, faceN)));
        }
    }
    return w;
}

void WornCut(float4 told, float2 code, float kind, float3 at, float3 fromEye)
{
    float3 across = ddx(fromEye), down = ddy(fromEye), faceN = normalize(cross(down, across));
    faceN *= -sign(dot(faceN, fromEye));
    clip(0.5 - WornEdges(told, code, 100.0, floor(floor(kind - 1.0) * 0.25), at, faceN, fromEye, across, down).over);
}

#endif
