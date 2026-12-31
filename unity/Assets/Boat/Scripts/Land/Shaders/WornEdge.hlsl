// The edges of a loose rock as weather leaves them (697), under the word ROCK_WORN: what each corner is told of the three nearest edges is worked out as the rock is made (RockEdges.cs). Near an outer edge a dot knows its own flat face and the planes beyond the edges, and the stone there is what lies under all of them with their meeting worn round and bites broken off it. The look is followed in to that stone: where it meets it, the stone is painted and lit there; where it passes over it and out again, nothing is drawn, so the outline is worn and chipped too. All the planes are straight along a look, so three steps of Newton's find the place from outside and never pass it. An inner corner is dark. Nothing past WornTo.
#ifndef BOAT_WORN_EDGE
#define BOAT_WORN_EDGE

static const float WornTo = 40.0, WornWhole = 26.0, InnerReach = 0.16;
static const float EdgeRoundLeast = 0.02, EdgeRoundGrows = 1.3, EdgeMost = 5.0, AlongAlone = 0.85, CornerFrom = 7.0, CornerGoes = 0.9;

struct WornSeen
{
    float3 n;
    float into, turned, bitten, inner, off, over;
};

float3 WornTurns(float code)
{
    float all = floor(code + 2048.5), low = floor(all / 16.0), high = floor(low / 16.0);
    float3 told = float3(all - 16.0 * low, low - 16.0 * high, high);
    return told < 0.5 ? 0.0 : 0.16 * told - 0.02;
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

WornSeen WornEdges(float4 told, float inner, float round, float3 p, float3 faceN, float3 fromEye, float3 across, float3 down)
{
    WornSeen w;
    w.n = faceN;
    w.into = w.turned = w.bitten = w.inner = w.over = 0.0;
    float3 turns = WornTurns(told.w), off = turns > 0.0 ? max(told.xyz, 0.0) : 100.0;
    w.off = min(off.x, min(off.y, off.z));
    float wide = EdgeRoundLeast * pow(EdgeRoundGrows, round), away = length(fromEye), innerOff = abs(inner);
    float3 toldAcross = ddx(told.xyz), toldDown = ddy(told.xyz);
    [branch] if (away < WornTo && min(w.off - 1.6 * EdgeMost * wide, innerOff - 1.6 * InnerReach) < 0.0)
    {
        float seen = saturate((WornTo - away) / (WornTo - WornWhole));
        [branch] if (innerOff < 1.6 * InnerReach)
        {
            float deep = saturate(1.0 - innerOff / (InnerReach * (0.6 + WornNoise(p * 6.1))));
            w.inner = deep * deep * seen;
        }
        [branch] if (w.off < 1.6 * EdgeMost * wide)
        {
            float3 r1 = cross(down, faceN), r2 = cross(faceN, across), look = fromEye / away, planes[3];
            float by = dot(across, r1), lookIn = dot(look, faceN);
            by = 1.0 / (abs(by) > 1e-12 ? by : 1e-12);
            float3 starts, goes, halves, soft = 1e-3, bite = -1.0;
            int e;
            for (e = 0; e < 3; e++)
            {
                float3 out_ = -(r1 * toldAcross[e] + r2 * toldDown[e]) * by;
                out_ /= max(length(out_), 1e-4);
                float s = sin(max(turns[e], 0.0)), c = cos(max(turns[e], 0.0));
                planes[e] = faceN * c + out_ * s;
                starts[e] = -off[e] * s;
                goes[e] = dot(look, planes[e]);
                halves[e] = 1.0 / sqrt(2.0 + 2.0 * c);
                float root = sqrt(s), most = EdgeMost * wide * seen * root;
                [branch] if (off[e] * s < most)
                {
                    float3 along = p + out_ * (off[e] * AlongAlone);
                    float broad = WornNoise(along * 1.7 + 7.0), middle = WornNoise(along.zxy * 5.3 + 23.0);
                    float3 others = off + (e == 0 ? float3(100.0, 0.0, 0.0) : e == 1 ? float3(0.0, 100.0, 0.0) : float3(0.0, 0.0, 100.0));
                    float corner = saturate(1.0 - min(others.x, min(others.y, others.z)) / (CornerFrom * wide));
                    soft[e] = clamp(wide * seen * root * (1.5 + 1.2 * middle + 2.0 * smoothstep(0.3, 0.8, broad)) * (1.0 + CornerGoes * corner * corner), 1e-3, max(most, 1e-3));
                    bite[e] = wide * seen * s * (1.5 * smoothstep(0.42, 0.8, middle * 0.7 + broad * 0.4) - 0.1);
                }
            }
            starts = turns > 0.0 ? starts : -100.0;
            goes = turns > 0.0 ? goes : 0.0;
            float at = 0.0, high = 0.0, rises = 0.0, bitten = 0.0;
            float4 shares = float4(0.0, 0.0, 0.0, 1.0);
            for (int k = 0; k < 7; k++)
            {
                float own = at * lookIn;
                float3 others = starts + goes * at;
                high = own;
                rises = lookIn;
                shares = float4(0.0, 0.0, 0.0, 1.0);
                for (e = 0; e < 3; e++)
                {
                    float share;
                    high = WornJoined(high, others[e], soft[e], share);
                    rises = lerp(rises, goes[e], share);
                    shares *= 1.0 - share;
                    shares[e] = share;
                }
                float3 broken = (own + others) * halves + bite;
                int which = broken.x > max(broken.y, broken.z) ? 0 : broken.y > broken.z ? 1 : 2;
                bitten = 0.0;
                if (broken[which] > high)
                {
                    high = broken[which];
                    rises = (lookIn + goes[which]) * halves[which];
                    shares = float4(which == 0, which == 1, which == 2, 1.0);
                    bitten = 1.0;
                }
                if (high < 2e-3) break;
                if (rises > -1e-3 || k == 6)
                {
                    w.over = step(-1e-3, rises) + step(rises, -1e-3) * step(0.02, high);
                    break;
                }
                at -= high / rises;
            }
            w.into = at;
            w.n = normalize(faceN * shares.w + planes[0] * shares.x + planes[1] * shares.y + planes[2] * shares.z);
            w.turned = saturate(2.0 * (1.0 - dot(w.n, faceN)) / 0.6);
            w.bitten = bitten;
        }
    }
    return w;
}

void WornCut(float4 told, float kind, float3 at, float3 fromEye)
{
    float3 across = ddx(fromEye), down = ddy(fromEye), faceN = normalize(cross(down, across));
    faceN *= -sign(dot(faceN, fromEye));
    clip(0.5 - WornEdges(told, 100.0, floor(floor(kind - 1.0) * 0.25), at, faceN, fromEye, across, down).over);
}

#endif
