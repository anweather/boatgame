// Flags sunk into the floor of a town in rock (_ROCK_PAVED, the city in the cave's own material, City/Game/Hollow/HollowLaid.cs): irregular stones a
// hand to a foot across, each of its own tone, height and lean, with rounded rims and joints two to four centimetres wide, darker as they go down, earth
// creeping over some rims; the relief fades evenly into its mean as a dot grows wider than it. With _ROCK_PAVED_DEEP the joints have depth that moves
// with the eye, within a few metres: a dot over a joint is looked for along the eye's ray, where the nearest stone's side stands before the joint's
// floor, and painted as what lies there. The paving ends whole stone by whole stone: each is laid or not by how far inside the paving's edge its middle
// lies (edge, kept at the rock's corners, and its slope along the ground), the outermost apart, with earth and grit between them and a little beyond;
// laid says where that ends and the bare rock is seen.
#ifndef BOAT_PAVED_ROCK
#define BOAT_PAVED_ROCK

static const float FlagWide = 0.31, JointDeep = 0.026, RimWide = 0.02, CornerRound = 0.16, JointShare = 0.78, DeepTo = 8.0, PavedReach = 2.0, PavedTo = -0.85, LooseFrom = -0.46, LooseTo = 0.12;
static const half3 JointEarth = half3(0.2, 0.172, 0.137), LooseEarth = half3(0.165, 0.142, 0.112);

struct Flag
{
    float inside;
    float2 middle, toward;
    float3 own;
};

float2 FlagsBent(float2 p)
{
    float2 q = p / FlagWide;
    q.x += 0.3 * sin(p.y * 2.7 + 1.3);
    q.y += 0.3 * sin(q.x * 0.97);
    return q;
}

float2 FlagsStraight(float2 q)
{
    float y = (q.y - 0.3 * sin(q.x * 0.97)) * FlagWide;
    return float2((q.x - 0.3 * sin(y * 2.7 + 1.3)) * FlagWide, y);
}

Flag FlagAt(float2 q)
{
    float2 base = floor(q), first = 0.0, all[9];
    float best = 9.0, inside = 9.0;
    int who = 0;
    [unroll] for (int k = 0; k < 9; k++)
    {
        float2 g = base + float2(k % 3 - 1, k / 3 - 1), r = g + 0.14 + 0.72 * float2(RockHash(g.xyy + 3.1), RockHash(g.yxx + 17.7)) - q;
        float d = dot(r, r);
        all[k] = r;
        if (d < best)
        {
            best = d;
            first = r;
            who = k;
        }
    }
    float2 toward = 0.0;
    [unroll] for (int m = 0; m < 9; m++)
    {
        float2 apart = all[m] - first;
        float long_ = dot(apart, apart);
        if (long_ < 1e-6) continue;
        apart *= rsqrt(long_);
        float to = 0.5 * dot(all[m] + first, apart), share = saturate(0.5 + 0.5 * (inside - to) / CornerRound);
        inside = lerp(inside, to, share) - CornerRound * share * (1.0 - share);
        toward = lerp(toward, apart, share);
    }
    float2 own = base + float2(who % 3 - 1, who / 3 - 1);
    Flag f;
    f.inside = inside * FlagWide;
    f.middle = q + first;
    f.toward = toward;
    f.own = float3(RockHash(own.xyx + 5.3), RockHash(own.yxy + 9.1), RockHash(own.xyx + 27.9));
    return f;
}

float2 PavedSlope(float3 p, float edge)
{
    float2 px = ddx(p.xz), py = ddy(p.xz), e = float2(ddx(edge), ddy(edge));
    float whole = px.x * py.y - px.y * py.x;
    float2 slope = float2(e.x * py.y - e.y * px.y, e.y * px.x - e.x * py.x) / (abs(whole) < 1e-12 ? 1e-12 : whole);
    return slope / max(1.0, length(slope));
}

struct FlagLaid
{
    float within, held, apart;
};

FlagLaid LaidOf(Flag flag, float2 p, float edge, float2 slope, float rough)
{
    FlagLaid l;
    float2 middle = FlagsStraight(flag.middle);
    l.within = edge + dot(slope, middle - p) + 0.1 * (sin(middle.x * 2.3 + 1.0) + sin(middle.y * 1.9 + middle.x * 0.7));
    l.held = step(lerp(LooseFrom, LooseTo, flag.own.z), l.within);
    l.apart = 0.0135 + 0.005 * sin(p.x * 3.1 + 2.0 * sin(p.y * 2.3)) - rough + 0.022 * smoothstep(0.25, -0.15, l.within);
    return l;
}

float JointAt(float inside, float apart, float rim)
{
    float up = 1.0 - saturate((inside - apart) / rim);
    return up * up;
}

#ifdef _ROCK_PAVED_DEEP
float2 PavedRun(float3 p, float3 n)
{
    float3 way = p - _WorldSpaceCameraPos;
    float far = length(way), down = -dot(way, n) / far;
    return (way / far + n * down).xz / (down + 0.2) * (JointDeep * (1.0 - smoothstep(0.5 * DeepTo, DeepTo, far)) * smoothstep(0.12, 0.32, down));
}

float DeepMet(Flag flag, FlagLaid lies, float2 run)
{
    float along = -dot(flag.toward, run), from = max(flag.inside, 0.0), was = 0.0, over = 1.0;
    if (lies.held > 0.5) over = JointAt(flag.inside, lies.apart, RimWide);
    [unroll] for (int i = 1; i <= 5; i++)
    {
        float deep = i / 5.0, inside = from + along * deep;
        float still = (lies.held < 0.5 && inside > 0.0 ? 1.0 : JointAt(abs(inside), lies.apart, RimWide)) - deep;
        if (still <= 0.0) return was + 0.2 * over / max(over - still, 1e-4);
        was = deep;
        over = still;
    }
    return 1.0;
}
#endif

BrokenRock PavedRockOf(BrokenStone stone, float3 p, float3 n, float lies, float footprint, float edge, float2 slope, float2 run, out float laid)
{
    BrokenRock r;
    float broad = RockNoise(p / 4.3 + 4.0), patch = RockNoise(p / 1.1 + 9.0), some = RockNoise(p / 0.17 + 2.0) * RockSeen(0.17, footprint), fine = RockNoise(p / 0.05) * RockSeen(0.05, footprint);
    float close = 0.0;
    [branch] if (footprint < 0.013) close = RockNoise(p / 0.013) * RockSeen(0.013, footprint);
    float2 at = p.xz;
    float rough = 0.006 * some + 0.0025 * fine;
    Flag flag = FlagAt(FlagsBent(at));
    FlagLaid l = LaidOf(flag, at, edge, slope, rough);
    #ifdef _ROCK_PAVED_DEEP
    [branch] if (dot(run, run) > 1e-8 && (l.held < 0.5 || flag.inside < l.apart + RimWide))
    {
        float2 on = run * DeepMet(flag, l, run);
        at += on;
        edge += dot(slope, on);
        flag = FlagAt(FlagsBent(at));
        l = LaidOf(flag, at, edge, slope, rough);
    }
    #endif
    float seen = RockSeen(0.5 * FlagWide, footprint), rim = RimWide + footprint, foot = l.apart - 0.45 * footprint, deep = lerp(1.0, JointAt(flag.inside, foot, rim), l.held);
    float open = smoothstep(0.2, -0.1, l.within) * smoothstep(0.0, 0.04, l.held > 0.5 ? l.apart - flag.inside : 1.0), many = smoothstep(LooseFrom, LooseTo, edge);
    float soft = 0.12 + footprint / RimWide, earthy = smoothstep(0.5 - soft, 0.5 + soft, deep + 0.42 * some + 0.16 * fine + 0.12 * close);
    float worn = saturate(0.5 + 0.6 * broad), low = step(0.72, flag.own.y);
    float tone = 0.64 + 0.5 * flag.own.x * seen + 0.2 * (1.0 - seen), pits = smoothstep(0.3, 0.75, close + 0.5 * fine);
    float grain = 0.92 + 0.12 * worn + 0.14 * patch + 0.17 * fine + 0.13 * some + 0.12 * close - 0.22 * pits;
    half3 stones = stone.pale * (tone * grain * (1.0 - 0.14 * low * seen));
    half3 earth = lerp(JointEarth * (1.0 + 0.4 * patch + 0.3 * fine), LooseEarth * (1.0 + 0.35 * patch + 0.45 * fine), open);
    half3 grit = lerp(earth, stone.pale * (0.55 + 0.3 * flag.own.y), smoothstep(0.38, 0.5, fine) * open);
    float shade = lerp(1.0, 0.42, deep * (1.0 - open));
    r.colour = lerp(lerp(earth, stones * JointShare, many), lerp(stones, grit, earthy) * shade, seen) * lerp(0.62, 1.04, lies);
    float up = saturate(1.0 - (flag.inside - foot) / rim) * step(foot, flag.inside) * l.held, near = 1.0 / (1.0 + footprint * footprint / 0.0012);
    r.bump = float3(-flag.toward.x, 0.0, -flag.toward.y) * (up * near * seen * 1.35 * (1.0 + low));
    r.bump += float3(flag.own.x - 0.5, 0.0, frac(flag.own.y * 5.0) - 0.5) * (0.2 * seen * near * l.held);
    r.wet = 0.0;
    float ends = edge + 0.38 + 0.3 * patch + 0.16 * fine, width = max(footprint, 0.012);
    laid = max((1.0 - smoothstep(0.3, 0.7, deep)) * l.held * seen, smoothstep(-width, width, ends));
    return r;
}

#endif
