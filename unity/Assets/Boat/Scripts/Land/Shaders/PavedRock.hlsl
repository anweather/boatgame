// Flags trodden into the floor of a town in rock (_ROCK_PAVED, the city in the cave's own material, City/Game/Hollow/HollowLaid.cs), as its web page
// lays them: irregular stones a hand to a foot across, each of its own tone and height, with a dark joint a finger wide that stays sharp; from
// where a stone is no longer wider than a few dots only their mean is left. Asks what BrokenRockOf asks.
#ifndef BOAT_PAVED_ROCK
#define BOAT_PAVED_ROCK

static const float FlagWide = 0.31, JointHalf = 0.0065, FlagLow = 0.014, JointShare = 0.86;
static const half3 JointEarth = half3(0.075, 0.064, 0.052);

float3 FlagAt(float2 q)
{
    float2 base = floor(q);
    float best = 9.0, second = 9.0;
    float2 who = 0.0;
    [unroll] for (int j = -1; j <= 1; j++)
        [unroll] for (int i = -1; i <= 1; i++)
        {
            float2 g = base + float2(i, j), r = g + 0.18 + 0.64 * float2(RockHash(g.xyy + 3.1), RockHash(g.yxx + 17.7)) - q;
            float d = 0.6 * max(abs(r.x + 0.25 * r.y), abs(r.y - 0.25 * r.x)) + 0.4 * length(r);
            if (d < best)
            {
                second = best;
                best = d;
                who = g;
            }
            else second = min(second, d);
        }
    return float3((second - best) * 0.5 * FlagWide, RockHash(who.xyx + 5.3), RockHash(who.yxy + 9.1));
}

BrokenRock PavedRockOf(BrokenStone stone, float3 p, float3 n, float lies, float footprint)
{
    BrokenRock r;
    float broad = RockNoise(p / 4.3 + 4.0), patch = RockNoise(p / 1.1 + 9.0), fine = RockNoise(p / 0.05) * RockSeen(0.05, footprint);
    float2 q = p.xz / FlagWide + 0.4 * float2(RockNoise(p / 1.1), RockNoise(p / 1.1 + 8.0));
    float3 flag = FlagAt(q);
    float seen = RockSeen(0.5 * FlagWide, footprint), soft = max(footprint, 0.004), top = smoothstep(JointHalf - soft, JointHalf + soft, flag.x);
    float worn = saturate(0.5 + 0.6 * broad);
    half3 stones = stone.pale * ((0.64 + 0.5 * flag.y * seen + 0.2 * (1.0 - seen)) * (0.92 + 0.12 * worn + 0.14 * patch + 0.1 * fine));
    r.colour = lerp(stones * JointShare, lerp(JointEarth * (1.0 + 0.4 * patch), stones, top), seen) * lerp(0.62, 1.04, lies);
    float slope = saturate(1.0 - abs(flag.x - JointHalf) / max(0.012, soft)) * seen * (1.0 - smoothstep(0.004, 0.02, footprint));
    float e = max(0.006, footprint);
    float3 dx = FlagAt(q + float2(e / FlagWide, 0.0)), dz = FlagAt(q + float2(0.0, e / FlagWide));
    r.bump = float3(dx.x - flag.x, 0.0, dz.x - flag.x) / e * (slope * FlagLow / JointHalf * 0.5);
    r.bump += float3(flag.y - 0.5, 0.0, flag.z - 0.5) * (0.07 * seen);
    r.wet = 0.0;
    return r;
}

#endif
