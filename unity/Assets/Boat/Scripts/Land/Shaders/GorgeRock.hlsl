// A worn gorge's rock painted (#203, GorgeRock.cs, the keyword _ROCK_GORGE of BrokenCliff.shader): speckled granite, dark and glossy where spray, drips and the stream keep it
// wet, moss and liverwort where it is wet and open enough, pale lichen where it is dry, washed gravel on the floor, the cave's stone black with rust, and the small white cairns.
// Asks how wet the place is, its tone, its kind (0 wall, a quarter soil, half gravel, one cave) and how open it lies, as GorgeSolid.Look gives them.
#ifndef BOAT_GORGE_ROCK
#define BOAT_GORGE_ROCK

half3 GorgeStones(float2 q, float footprint, half3 base, half3 pale, out float edge)
{
    q += 0.05 * float2(RockNoise(q.xyx * 2.3), RockNoise(q.yxy * 2.3 + 7.0));
    float2 big = RockStones(q / 0.21), mid = RockStones(q / 0.095 + 9.0), small = RockStones(q / 0.04 + 31.0);
    float a = RockSeen(0.21, footprint), b = RockSeen(0.095, footprint), c = RockSeen(0.04, footprint);
    float shows = smoothstep(0.62, 0.66, big.y) * smoothstep(0.03, 0.09, big.x), middling = smoothstep(0.42, 0.46, mid.y) * smoothstep(0.03, 0.1, mid.x);
    float own = lerp(0.42, small.y, c), dome = lerp(0.72, 0.5 + 0.5 * smoothstep(0.0, 0.35, small.x), c);
    own = lerp(own, frac(mid.y * 9.1), middling * b);
    dome = lerp(dome, 0.55 + 0.5 * smoothstep(0.03, 0.4, mid.x), middling * b);
    own = lerp(own, frac(big.y * 17.3), shows * a);
    dome = lerp(dome, 0.6 + 0.48 * smoothstep(0.03, 0.45, big.x), shows * a);
    half3 tint = lerp(half3(0.88, 0.97, 1.08), half3(1.16, 0.98, 0.8), frac(own * 5.7));
    edge = saturate(dome);
    return lerp(base * 0.62, pale, own * own * 0.8) * tint * dome;
}

BrokenRock GorgeRockOf(BrokenStone stone, float3 p, float3 at, float3 n, float wet, float tone, float kind, float lies, float footprint)
{
    BrokenRock r;
    float broad = RockNoise(p / float3(17.0, 23.0, 17.0)), patch = RockNoise(p / 5.1 + 4.0), grain = RockGrain(p, footprint), up = saturate(abs(n.y));
    bool gravel = kind > 0.3 && kind < 0.7, cave = kind > 0.7, soil = kind > 0.1 && kind < 0.3, cairn = !soil && tone > 0.99 && wet < 0.02;
    float earth = 0.0;
    if (soil)
    {
        earth = smoothstep(0.32, 0.62, tone + 0.3 * RockNoise(p / 1.1 + 13.0) + 0.16 * RockNoise(p / 0.27 + 3.0) * RockSeen(0.27, footprint));
        tone = 0.5;
    }
    half3 grey = dot(stone.old, half3(0.333, 0.333, 0.333));
    half3 base = lerp(stone.old, grey * half3(1.04, 1.0, 0.94), 0.62);
    half3 c = base * (0.9 + 0.5 * (tone - 0.5) + 0.3 * broad + 0.24 * patch + 0.26 * RockNoise(p / float3(1.9, 0.8, 1.9) + 23.0) * RockSeen(1.0, footprint));
    float speck = RockSeen(0.014, footprint);
    [branch] if (speck > 0.0)
    {
        float white = smoothstep(0.1, 0.8, RockNoise(p / 0.014 + 3.0)), black = smoothstep(0.2, 0.8, RockNoise(p / 0.011 + 17.0));
        c *= 1.0 + speck * (0.3 * white - 0.28 * black);
    }
    c *= 1.0 + 0.3 * grain;
    float runs = RockNoise(float3(p.x / 1.7, p.y / 34.0, p.z / 1.7)) + 0.3 * RockNoise(float3(p.x / 0.7, p.y / 6.0, p.z / 0.7) + 8.0) * RockSeen(0.7, footprint);
    float steep = saturate(1.2 - up * 1.3);
    float edge = 1.0;
    if (gravel) c = GorgeStones(p.xz, footprint, base * 0.95, grey * half3(1.9, 1.82, 1.7), edge) * (0.92 + 0.25 * patch);
    float drip = saturate(0.25 + 0.95 * runs + 0.35 * broad) * steep * (gravel ? 0.0 : 1.0);
    float soaked = saturate(wet * 1.15 + drip * (0.1 + 0.3 * wet) - 0.12 + 0.18 * patch);
    c = lerp(c, stone.dark * (0.8 + 0.4 * tone), 0.45 * drip * saturate(0.35 + wet));
    c *= lerp(1.0, 0.42, soaked * (gravel ? 0.75 : 1.0));

    float dry = 1.0 - saturate(wet * 2.2);
    float lichen = smoothstep(0.3, 0.55, RockNoise(p / 0.9 + 40.0) * 0.6 + 0.5 * RockNoise(p / 5.0 + 11.0) + 0.25 * grain) * dry * lies;
    c = lerp(c, half3(0.36, 0.37, 0.3) * (0.9 + 0.35 * grain), (gravel || cairn ? 0.0 : 0.5) * lichen * RockSeen(1.2, footprint));
    float damp = saturate(wet * 1.7 - 0.12) * smoothstep(0.03, 0.3, lies), tuft = 0.55 * RockNoise(p / 0.6 + 21.0) + 0.35 * RockNoise(p / 0.17 + 5.0) * RockSeen(0.17, footprint);
    float moss = smoothstep(0.32, 0.72, damp * (0.42 + 0.75 * saturate(n.y * 1.3 + 0.1)) + 0.4 * broad + 0.34 * patch + 0.3 * tuft - (gravel ? 0.55 : 0.1) - (cave ? 0.6 : 0.0));
    float cushions = 0.75 + 0.4 * tuft + 0.35 * RockNoise(p / 0.05) * RockSeen(0.05, footprint);
    half3 green = lerp(half3(0.03, 0.05, 0.012), half3(0.115, 0.15, 0.028), saturate(0.45 + 0.55 * tuft + 0.4 * patch)) * cushions;
    c = lerp(c, green, cairn ? 0.0 : 0.93 * moss);
    float slime = saturate(runs * 1.4 - 0.2) * wet * steep * (1.0 - moss);
    c = lerp(c, half3(0.028, 0.034, 0.012), (gravel ? 0.0 : 0.5) * slime);
    if (cave) c = lerp(c, half3(0.12, 0.052, 0.018) * (0.8 + 0.5 * grain), 0.55 * smoothstep(0.2, 0.7, runs + 0.4 * patch));
    if (cairn) c = half3(0.62, 0.6, 0.55) * (0.9 + 0.2 * grain);

    half3 ground = lerp(stone.turfDeep, stone.turfPale, saturate(0.5 + 0.5 * patch)) * (0.9 + 0.35 * grain);
    c = lerp(c, ground, earth);
    moss *= 1.0 - earth;
    float cracks = gravel || cairn || earth > 0.5 ? 0.0 : RockCracks(p, footprint) * 0.6 * (1.0 - moss), joints = gravel || cairn ? 0.0 : RockJoints(p, footprint) * (1.0 - 0.7 * moss);
    c *= (1.0 - 0.6 * cracks) * (1.0 - 0.6 * joints) * lerp(0.7, 1.04, lies);
    float sea = 1.0 - smoothstep(0.6, 1.5, at.y + 0.4 * patch);
    c = lerp(c, half3(0.016, 0.018, 0.012), 0.7 * sea * (gravel ? 0.5 : 1.0));
    r.colour = c;
    r.wet = cairn || earth > 0.5 ? 0.0 : 0.55 * saturate(wet * 1.3 - 0.1) * lerp(1.0, 0.25, moss) * lerp(0.6, 1.0, edge);

    float e = max(0.04, footprint * 0.7);
    float3 rise = float3(RockGrain(p + float3(e, 0, 0), footprint), RockGrain(p + float3(0, e, 0), footprint), RockGrain(p + float3(0, 0, e), footprint)) - grain;
    r.bump = rise / e * lerp(0.06, 0.018, soaked);
    if (moss > 0.05)
    {
        float t0 = RockNoise(p / 0.11) * RockSeen(0.11, footprint);
        r.bump += float3(RockNoise((p + float3(0.03, 0, 0)) / 0.11) - t0, 0.0, RockNoise((p + float3(0, 0, 0.03)) / 0.11) - t0) * 1.1 * moss * RockSeen(0.11, footprint);
    }
    if (gravel)
    {
        float2 q = p.xz;
        float g0 = RockStones(q / 0.21).x, gx = RockStones((q + float2(0.02, 0)) / 0.21).x, gz = RockStones((q + float2(0, 0.02)) / 0.21).x;
        r.bump += float3(min(gx, 0.4) - min(g0, 0.4), 0.0, min(gz, 0.4) - min(g0, 0.4)) * 1.1 * RockSeen(0.21, footprint) * (1.0 - moss);
    }
    return r;
}

#endif
