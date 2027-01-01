// A broken cliff's edges worn round and chipped (711), under the words _ROCK_MASSES_WORN and _ROCK_GMASSES_WORN: each triangle of the finest skin brings
// the planes of the faces beyond the sharp edges near it (CliffEdges.cs), and the stone at a dot is what lies under its own face and all of them,
// their meetings rounded and bites broken off. The look is followed in to that stone; where it passes over it and out again nothing is drawn,
// so the outline is worn too. A face seen from behind near such an edge is asked the same from the other side, and
// where there is stone it is painted as stone and turned to the eye: it stands where two neighbours were told of other planes. In a
// crevice, and where stone runs into another block, nothing is left out, for no outline stands against the sky there and a look past an edge would end inside the rock.
#ifndef BOAT_WORN_ROCK
#define BOAT_WORN_ROCK

static const float EdgeReaches = 3.4, PlaneFarthest = 16.0, PlaneWidest = 0.25, PlaneSteepest = 0.25, EdgeWidest = 0.14, EdgeLeast = 0.35, Broken = 0.7, BlockWithin = 0.8, BlockBeside = 0.3, EdgeSheltered = 0.7;

struct WornAt
{
    float3 n;
    float into, turned, bitten, over, near, block, behind;
};

float4 WornPlane(float4 told, float3 anchor)
{
    float3 n = float3(told.xy, 1.0 - abs(told.x) - abs(told.y));
    float under = max(-n.z, 0.0);
    n.xy += n.xy >= 0.0 ? -under : under;
    n = normalize(n);
    return float4(n, told.z * PlaneFarthest + dot(n, anchor));
}

float2 WornWide(float told)
{
    float all = floor(told * 32767.0 + 0.5) - 1.0, grows = floor(all / 256.0);
    return all < -1.5 ? float2(0.0, 9.0) : all < 0.0 ? 0.0 : float2(PlaneWidest * ((all - 256.0 * grows) / 127.0 - 1.0), PlaneSteepest * (grows / 63.5 - 1.0));
}

float WornAlong(float3 n, float3 faceN, float3 off, float wide, float grows)
{
    float3 way = cross(faceN, n);
    return wide + grows * dot(way, off) * rsqrt(max(dot(way, way), 1e-6));
}

WornAt WornEdges(float4 a, float4 b, float4 c, float4 d, float4 wides, float4 grows, float3 anchor, float2 till, float3 p, float3 grain, float3 faceN, float3 look, float away)
{
    WornAt w;
    w.n = faceN;
    w.block = 99.0;
    w.into = w.turned = w.bitten = w.over = w.near = w.behind = 0.0;
    float seen = saturate((till.x - away) / (till.x - till.y)) * saturate((away - EdgeLeast) / EdgeLeast);
    float4 high4 = float4(dot(a.xyz, p) - a.w, dot(b.xyz, p) - b.w, dot(c.xyz, p) - c.w, dot(d.xyz, p) - d.w);
    bool meets = grows.w > 2.0;
    float overBlock = high4.w;
    if (meets) w.block = overBlock;
    [branch] if (seen <= 0.0 || all(high4 < -EdgeReaches * EdgeWidest)) return w;
    float3 off = p - anchor;
    wides = clamp(float4(WornAlong(a.xyz, faceN, off, wides.x, grows.x), WornAlong(b.xyz, faceN, off, wides.y, grows.y), WornAlong(c.xyz, faceN, off, wides.z, grows.z), WornAlong(d.xyz, faceN, off, wides.w, grows.w)), 0.0, EdgeWidest);
    wides.w = meets ? 0.0 : wides.w;
    float4 most = EdgeReaches * wides * seen;
    bool4 near = most > 1e-4 && high4 > -most;
    [branch] if (any(near))
    {
        w.near = 1.0;
        float4 goes = float4(dot(a.xyz, look), dot(b.xyz, look), dot(c.xyz, look), dot(d.xyz, look));
        float lookIn = dot(look, faceN), broad = RockNoise(grain * 1.6 + 7.0), middle = RockNoise(grain * 5.7 + 23.0), small = RockNoise(grain * 15.0 + 3.0);
        float4 soft = max(most * saturate(0.8 + 0.45 * broad + 0.25 * middle + 0.06 * small), 1e-4);
        float4 bites = near ? most * (0.23 * smoothstep(0.1, 0.7, middle + 0.6 * broad + 0.12 * small) - 0.05) : -1.0;
        high4 = near ? high4 : -100.0;
        goes = near ? goes : 0.0;
        float at = 0.0, high = 0.0, rises = 0.0;
        float4 shares = 0.0;
        for (int k = 0; k < 8; k++)
        {
            float own = at * lookIn;
            float4 others = high4 + goes * at;
            high = own;
            rises = lookIn;
            shares = 0.0;
            w.bitten = 0.0;
            float4 apart = others - own, both = saturate(1.0 - abs(apart) / soft);
            float most = max(max(others.x, others.y), max(others.z, others.w));
            if (most > own)
            {
                high = most;
                shares = others >= most ? 1.0 : 0.0;
            }
            float4 worn = 0.25 * soft * both * both;
            float all = length(worn);
            high += all;
            shares -= 0.5 * both * sign(apart + 1e-6) * (worn / max(all, 1e-6));
            rises = dot(shares, goes) + (1.0 - dot(shares, 1.0)) * lookIn;
            float4 broke = (own + others) * Broken + bites;
            float deepest = max(max(broke.x, broke.y), max(broke.z, broke.w));
            if (deepest > high)
            {
                bool4 there = broke >= deepest;
                shares = there ? 0.5 : 0.0;
                high = deepest;
                rises = Broken * (lookIn + dot(there ? goes : 0.0, 1.0));
                w.bitten = 1.0;
            }
            if (high < 2e-3) break;
            if (rises > -1e-3 || k == 7)
            {
                w.over = rises > -1e-3 ? 1.0 : step(0.03, high);
                break;
            }
            at -= high / rises;
        }
        w.into = at;
        w.n = normalize(faceN * max(1.0 - dot(shares, 1.0), 0.0) + a.xyz * shares.x + b.xyz * shares.y + c.xyz * shares.z + d.xyz * shares.w);
        float toBlock = meets ? overBlock / max(-dot(d.xyz, look), 1e-3) : 99.0;
        [branch] if (toBlock > 0.0 && toBlock < BlockWithin && dot(d.xyz, look) < 0.0 && (w.over > 0.5 || w.into > toBlock))
        {
            w.into = toBlock;
            w.over = w.bitten = 0.0;
            w.n = d.xyz;
        }
        w.turned = saturate(3.0 * (1.0 - dot(w.n, faceN)));
    }
    return w;
}

#define WORN_CORNER float4 plane0 : TANGENT; float4 plane1 : TEXCOORD1; float4 plane2 : TEXCOORD2; float4 plane3 : TEXCOORD3;
#define WORN_CARRIED(a, b, c, d, e, f, g) nointerpolation float4 plane0 : a; nointerpolation float4 plane1 : b; nointerpolation float4 plane2 : c; nointerpolation float4 plane3 : d; nointerpolation float4 wides : e; nointerpolation float4 grows : f; nointerpolation float3 anchor : g;
#define WORN_CARRY(o, input, eyed) o.anchor = eyed; o.plane0 = WornPlane(input.plane0, o.anchor); o.plane1 = WornPlane(input.plane1, o.anchor); o.plane2 = WornPlane(input.plane2, o.anchor); o.plane3 = WornPlane(input.plane3, o.anchor); \
    float2 wide0 = WornWide(input.plane0.w), wide1 = WornWide(input.plane1.w), wide2 = WornWide(input.plane2.w), wide3 = WornWide(input.plane3.w); \
    o.wides = float4(wide0.x, wide1.x, wide2.x, wide3.x); o.grows = float4(wide0.y, wide1.y, wide2.y, wide3.y);
#define WORN_CUT(input, till, grain, open, front) WornCut(input.plane0, input.plane1, input.plane2, input.plane3, input.wides, input.grows, input.anchor, till, grain, input.fromEye, open, front)

WornAt WornCut(float4 a, float4 b, float4 c, float4 d, float4 wides, float4 grows, float3 anchor, float2 till, float3 grain, float3 fromEye, float open, bool front)
{
    float away = length(fromEye);
    float3 look = fromEye / away, faceN = normalize(cross(ddy(fromEye), ddx(fromEye)));
    faceN *= dot(faceN, look) > 0.0 == front ? -1.0 : 1.0;
    WornAt w = WornEdges(a, b, c, d, wides, grows, anchor, till, fromEye, grain, faceN, front ? look : -look, away);
    if (!front && w.block < BlockBeside || open < EdgeSheltered || w.block < 90.0)
    {
        w.into = w.over > 0.5 ? 0.0 : w.into;
        w.over = 0.0;
    }
    clip(0.5 - w.over);
    if (!front) w.into = -w.into;
    if (!front && w.near > 0.5)
    {
        w.n -= 2.0 * dot(w.n, look) * look;
        w.behind = 1.0;
    }
    else w.n -= faceN;
    return w;
}

#endif
