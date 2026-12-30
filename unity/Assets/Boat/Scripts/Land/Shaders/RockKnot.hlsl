// The harder rock pushed up through an island's older one, painted (#1770, LandPlan/RockKnot.cs): upright columns in the older stone's own colour made a little
// darker, every column a tone of its own, cracked across here and there, dark runs of weather down it, moss and a little turf on its broken head. Read by
// BrokenRock.hlsl under _ROCK_KNOT alone (and _ROCK_FEET_KNOT, which has it with the cliffs' feet).
#ifndef BOAT_ROCK_KNOT
#define BOAT_ROCK_KNOT

static const float KnotDarker = 0.8;

BrokenRock KnotRockOf(BrokenStone stone, float3 p, float3 n, float fresh, float tone, float lies, float footprint)
{
    BrokenRock r;
    float broad = RockNoise(p / float3(19.0, 26.0, 19.0)), patch = RockNoise(p / 6.5 + 4.0), grain = RockGrain(p, footprint), fine = 0.0, upright = saturate(1.25 - 1.3 * abs(n.y));
    [branch] if (footprint < 0.027) fine = RockFine(p, footprint);
    half3 old = lerp(stone.old, dot(stone.old, 0.333), 0.25) * KnotDarker;
    half3 c = old * (0.8 + 0.4 * tone) * (1.0 + 0.2 * broad + 0.18 * patch);
    float runs = RockNoise(float3(p.x / 1.9, p.y / 31.0, p.z / 1.9)) + 0.6 * RockNoise(float3(p.x / 0.7, p.y / 13.0, p.z / 0.7) + 8.0) * RockSeen(0.7, footprint);
    c = lerp(c, stone.dark, 0.6 * saturate(0.15 + 0.9 * runs + 0.4 * broad) * upright * (1.0 - 0.8 * fresh));
    c = lerp(c, dot(stone.pale, 0.333) * half3(1.04, 1.0, 0.93) * 0.8, 0.4 * fresh);
    c *= (1.0 + 0.4 * grain + 0.35 * fine) * (1.0 - 0.15 * smoothstep(0.1, 0.55, -fine));
    float across = p.y / 1.35 + 5.0 * tone + 0.25 * RockNoise(p / 1.7 + 3.0), row = floor(across), wide = 0.02 + 0.4 * footprint;
    float some = step(0.5, RockHash(float3(row, 8.0 * tone, 3.1))) * saturate(0.5 + 1.4 * RockNoise(p / 0.9 + 17.0));
    float crack = smoothstep(wide, 0.0, abs(across - row - 0.5) * 1.35) * some * RockSeen(0.5, footprint) * upright;
    c *= 1.0 - 0.55 * crack;
    float lichen = smoothstep(0.25, 0.7, 0.4 * RockNoise(p / 0.31 + 40.0) * RockSeen(0.31, footprint) + 0.7 * RockNoise(p / 3.7 + 11.0) + 0.4 * grain) * (1.0 - 0.6 * fresh);
    c = lerp(c, half3(0.34, 0.33, 0.25) * (0.85 + 0.3 * grain), RockGrows * 0.3 * lichen * lies);
    float head = smoothstep(0.55, 0.85, n.y), tufts = RockNoise(p / 0.9 + 29.0) * RockSeen(0.9, footprint) + 0.6 * patch + 0.3 * grain;
    c = lerp(c, half3(0.105, 0.115, 0.045) * (1.0 + 0.5 * grain), RockGrows * 0.55 * saturate(head * (0.75 + 0.8 * tufts) + 0.35 * (1.0 - lies) * saturate(0.4 * n.y + patch)));
    c = lerp(c, lerp(stone.turfDeep, stone.turfPale, saturate(0.5 + patch)) * (1.0 + 0.5 * grain), RockGrows * head * smoothstep(0.1, 0.55, tufts + 0.8 * (1.0 - lies)));
    c *= lerp(0.62, 1.04, lies);
    r.wet = 0.0;
    r.colour = c;
    float e = max(0.05, footprint * 0.7);
    r.bump = (float3(RockGrain(p + float3(e, 0, 0), footprint), RockGrain(p + float3(0, e, 0), footprint), RockGrain(p + float3(0, 0, e), footprint)) - grain) / e * 0.11;
    [branch] if (footprint < 0.027)
        r.bump += (float3(RockFine(p + float3(0.007, 0, 0), footprint), RockFine(p + float3(0, 0.007, 0), footprint), RockFine(p + float3(0, 0, 0.007), footprint)) - fine) * 0.8;
    return r;
}

#endif
