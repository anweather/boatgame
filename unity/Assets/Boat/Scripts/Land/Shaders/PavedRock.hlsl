// Flags trodden into the floor of a town in rock (_ROCK_PAVED, the city in the cave's own material, City/Game/Hollow/HollowLaid.cs), as its web page
// lays them: irregular stones a hand to a foot across, each of its own tone and height, with a dark joint a finger wide that stays sharp; from
// where a stone is no longer wider than a few dots only their mean is left. The paving ends whole stone by whole stone: each is laid or not by how far
// inside the paving's edge its middle lies (edge, kept at the rock's corners, and its slope along the ground), the outermost apart, with earth and
// grit between them and a little beyond; laid says where that ends and the bare rock is seen.
#ifndef BOAT_PAVED_ROCK
#define BOAT_PAVED_ROCK

static const float FlagWide = 0.31, JointHalf = 0.0065, FlagLow = 0.014, JointShare = 0.86, PavedReach = 2.0, PavedTo = -0.85, LooseFrom = -0.46, LooseTo = 0.12;
static const half3 JointEarth = half3(0.075, 0.064, 0.052), LooseEarth = half3(0.165, 0.142, 0.112);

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
    float2 base = floor(q), who = 0.0, first = 0.0, next = 0.0;
    float best = 9.0, second = 9.0;
    [unroll] for (int j = -1; j <= 1; j++)
        [unroll] for (int i = -1; i <= 1; i++)
        {
            float2 g = base + float2(i, j), r = g + 0.18 + 0.64 * float2(RockHash(g.xyy + 3.1), RockHash(g.yxx + 17.7)) - q;
            float d = 0.6 * max(abs(r.x + 0.25 * r.y), abs(r.y - 0.25 * r.x)) + 0.4 * length(r);
            if (d < best)
            {
                second = best;
                next = first;
                best = d;
                first = r;
                who = g;
            }
            else if (d < second)
            {
                second = d;
                next = r;
            }
        }
    Flag f;
    f.inside = (second - best) * 0.5 * FlagWide;
    f.middle = q + first;
    f.toward = normalize(next - first);
    f.own = float3(RockHash(who.xyx + 5.3), RockHash(who.yxy + 9.1), RockHash(who.xyx + 27.9));
    return f;
}

float2 PavedSlope(float3 p, float edge)
{
    float2 px = ddx(p.xz), py = ddy(p.xz), e = float2(ddx(edge), ddy(edge));
    float whole = px.x * py.y - px.y * py.x;
    float2 slope = float2(e.x * py.y - e.y * px.y, e.y * px.x - e.x * py.x) / (abs(whole) < 1e-12 ? 1e-12 : whole);
    return slope / max(1.0, length(slope));
}

BrokenRock PavedRockOf(BrokenStone stone, float3 p, float3 n, float lies, float footprint, float edge, float2 slope, out float laid)
{
    BrokenRock r;
    float broad = RockNoise(p / 4.3 + 4.0), patch = RockNoise(p / 1.1 + 9.0), fine = RockNoise(p / 0.05) * RockSeen(0.05, footprint);
    Flag flag = FlagAt(FlagsBent(p.xz));
    float seen = RockSeen(0.5 * FlagWide, footprint), soft = max(footprint, 0.004);
    float2 middle = FlagsStraight(flag.middle);
    float within = edge + dot(slope, middle - p.xz) + 0.1 * (sin(middle.x * 2.3 + 1.0) + sin(middle.y * 1.9 + middle.x * 0.7)), held = step(lerp(LooseFrom, LooseTo, flag.own.z), within);
    float apart = JointHalf + 0.022 * smoothstep(0.25, -0.15, within), top = smoothstep(apart - soft, apart + soft, flag.inside) * held;
    float worn = saturate(0.5 + 0.6 * broad), many = smoothstep(LooseFrom, LooseTo, edge);
    half3 stones = stone.pale * ((0.64 + 0.5 * flag.own.x * seen + 0.2 * (1.0 - seen)) * (0.92 + 0.12 * worn + 0.14 * patch + 0.1 * fine));
    float open = smoothstep(0.2, -0.1, within) * smoothstep(0.0, 0.04, held > 0.5 ? apart - flag.inside : 1.0);
    half3 earth = lerp(JointEarth * (1.0 + 0.4 * patch), LooseEarth * (1.0 + 0.35 * patch + 0.45 * fine), open);
    half3 grit = lerp(earth, stone.pale * (0.55 + 0.3 * flag.own.y), smoothstep(0.38, 0.5, fine) * open);
    r.colour = lerp(lerp(earth, stones * JointShare, many), lerp(grit, stones, top), seen) * lerp(0.62, 1.04, lies);
    float near = seen * (1.0 - smoothstep(0.004, 0.02, footprint)), rim = saturate(1.0 - abs(flag.inside - apart) / max(0.012, soft)) * held;
    r.bump = float3(-flag.toward.x, 0.0, -flag.toward.y) * (rim * near * FlagLow / JointHalf * 0.5);
    r.bump += float3(flag.own.x - 0.5, 0.0, flag.own.y - 0.5) * (0.07 * seen * held);
    r.wet = 0.0;
    float ends = edge + 0.38 + 0.3 * patch + 0.16 * fine, width = max(footprint, 0.012);
    laid = max(top * seen, smoothstep(-width, width, ends));
    return r;
}

#endif
