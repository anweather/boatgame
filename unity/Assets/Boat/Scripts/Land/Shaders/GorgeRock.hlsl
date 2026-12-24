// A worn gorge's rock painted (#203, GorgeRock.cs, the keyword _ROCK_GORGE of BrokenCliff.shader): speckled granite, dark and glossy where spray,
// drips and the stream keep it wet, moss and liverwort where it is wet and open enough, pale lichen where it is dry, washed gravel on the floor,
// the cave's stone black with rust, and the small white cairns. Near by the granite shows its crystals and its split planes, straight and broken
// off, never a noise's winding lines. Asks how wet the place is, its tone, how much of it is soil, gravel and cave (each blended between the
// corners and torn by noise, so no triangle's edge shows) and how open it lies, from GorgeSolid.Look.
#ifndef BOAT_GORGE_ROCK
#define BOAT_GORGE_ROCK

half3 GorgeStones(float2 q, float footprint, half3 base, half3 pale, out float edge)
{
    q += 0.05 * float2(RockNoise(q.xyx * 2.3), RockNoise(q.yxy * 2.3 + 7.0));
    float a = RockSeen(0.21, footprint), b = RockSeen(0.095, footprint), c = RockSeen(0.04, footprint);
    float2 big = float2(0.0, 0.0), mid = big, small = big;
    [branch] if (a > 0.0) big = RockStones(q / 0.21);
    [branch] if (b > 0.0) mid = RockStones(q / 0.095 + 9.0);
    [branch] if (c > 0.0) small = RockStones(q / 0.04 + 31.0);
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

float GorgeSplit(float3 p, float3 n, float3 across, float apart, float salt, float footprint)
{
    float seen = RockSeen(apart * 0.13, footprint);
    [branch] if (seen <= 0.0) return 0.0;
    float bent = 0.11 * apart * RockNoise(p / (apart * 2.1) + salt) + 0.018 * apart * RockNoise(p / (apart * 0.21) + salt);
    float c = (dot(p, across) + bent) / apart, cell = floor(c), own = RockHash(float3(cell + 0.5, salt, 3.7));
    float meets = sqrt(saturate(1.0 - dot(n, across) * dot(n, across))), off = abs(c - cell - 0.2 - 0.6 * own) * apart / max(meets, 0.2);
    float runs = smoothstep(-0.05, 0.4, RockNoise(p / (apart * float3(1.6, 2.2, 1.6)) + cell * 7.3 + salt));
    return saturate(1.0 - off / (apart * (0.004 + 0.007 * runs) + footprint * 0.8)) * runs * seen * smoothstep(0.35, 0.7, meets);
}

float GorgeSplits(float3 p, float3 n, float footprint)
{
    float upright = max(GorgeSplit(p, n, normalize(float3(0.91, 0.12, 0.4)), 3.4, 3.0, footprint), GorgeSplit(p, n, normalize(float3(-0.5, 0.16, 0.85)), 4.6, 17.0, footprint));
    float lying = max(GorgeSplit(p, n, normalize(float3(0.14, 0.98, -0.1)), 2.3, 31.0, footprint), 0.6 * GorgeSplit(p, n, normalize(float3(0.7, 0.6, -0.38)), 0.85, 47.0, footprint));
    return max(upright, lying);
}

float3 GorgeCrystals(float3 p, float3 n, float footprint)
{
    float3 a = abs(n);
    float2 q = a.y > max(a.x, a.z) ? p.xz : a.x > a.z ? p.zy : p.xy;
    float2 big = RockStones(q / 0.011), small = RockStones(q / 0.0042 + 13.0);
    float seen = RockSeen(0.011, footprint), fine = RockSeen(0.0042, footprint);
    float3 tint = big.y < 0.17 ? float3(0.55, 0.55, 0.58) : big.y < 0.6 ? float3(0.98, 0.99, 1.02) : float3(1.24, 1.18, 1.1);
    tint = lerp(float3(1.0, 1.0, 1.0), tint, 0.42 * seen);
    float2 face = RockStones(q / 0.46 + 0.35 * float2(RockNoise(p / 0.5), RockNoise(p / 0.5 + 7.0)));
    tint *= lerp(0.84 + 0.32 * face.y, 1.0, 0.25) * lerp(0.92, 1.0, smoothstep(0.0, 0.05, face.x));
    return tint * lerp(1.0, small.y < 0.22 ? 0.62 : 0.93 + 0.25 * small.y, 0.7 * fine) * lerp(1.0, 0.88 + 0.12 * smoothstep(0.0, 0.12, big.x), seen);
}

BrokenRock GorgeRockOf(BrokenStone stone, float3 p, float3 at, float3 n, float wet, float tone, half3 shares, float lies, float footprint)
{
    BrokenRock r;
    float broad = RockNoise(p / float3(17.0, 23.0, 17.0)), patch = RockNoise(p / 5.1 + 4.0), grain = RockGrain(p, footprint), up = saturate(abs(n.y));
    float torn = 0.34 * RockNoise(p / 1.1 + 13.0) + 0.3 * RockNoiseSeen(p / 0.27 + 3.0, 0.27, footprint) + 0.24 * RockNoiseSeen(p / 0.06 + 9.0, 0.06, footprint);
    bool cairn = tone > 0.99 && wet < 0.02;
    float earth = smoothstep(0.24, 0.76, shares.x + torn * saturate(shares.x * 6.0));
    float gravel = smoothstep(0.3, 0.66, shares.y + torn * saturate(shares.y * 6.0)) * smoothstep(0.58, 0.78, n.y) * (1.0 - earth), cave = shares.z;
    half3 grey = dot(stone.old, half3(0.333, 0.333, 0.333));
    half3 base = lerp(stone.old, grey * half3(1.04, 1.0, 0.94), 0.62);
    half3 c = base * (0.9 + 0.5 * (tone - 0.5) + 0.3 * broad + 0.24 * patch + 0.26 * RockNoiseSeen(p / float3(1.9, 0.8, 1.9) + 23.0, 1.0, footprint));
    #ifndef _ROCK_PLAIN
    [branch] if (footprint < 0.011) c *= GorgeCrystals(p, n, footprint);
    #endif
    c *= 1.0 + (0.75 + 0.7 * cave) * grain;
    float runs = RockNoise(float3(p.x / 1.7, p.y / 34.0, p.z / 1.7)) + 0.3 * RockNoiseSeen(float3(p.x / 0.7, p.y / 6.0, p.z / 0.7) + 8.0, 0.7, footprint);
    float steep = saturate(1.2 - up * 1.3);
    float edge = 1.0;
    [branch] if (gravel > 0.0)
    {
        half3 stones = GorgeStones(p.xz, footprint, base * 0.95, grey * half3(1.9, 1.82, 1.7), edge) * (0.92 + 0.25 * patch);
        c = lerp(c, stones, gravel);
        edge = lerp(1.0, edge, gravel);
    }
    float drip = saturate(0.25 + 0.95 * runs + 0.35 * broad) * steep * (1.0 - gravel);
    float soaked = saturate(wet * 1.15 + drip * (0.1 + 0.3 * wet) - 0.12 + 0.18 * patch);
    c = lerp(c, stone.dark * (0.8 + 0.4 * tone), 0.45 * drip * saturate(0.35 + wet));
    c *= lerp(1.0, 0.42, soaked * lerp(1.0, 0.75, gravel));

    float dry = 1.0 - saturate(wet * 2.2);
    float lichen = smoothstep(0.3, 0.55, RockNoise(p / 0.9 + 40.0) * 0.6 + 0.5 * RockNoise(p / 5.0 + 11.0) + 0.25 * grain) * dry * lies;
    c = lerp(c, half3(0.36, 0.37, 0.3) * (0.9 + 0.35 * grain), (cairn ? 0.0 : 0.5 * (1.0 - gravel)) * lichen * RockSeen(1.2, footprint));
    float damp = saturate(wet * 1.7 - 0.12) * smoothstep(0.03, 0.3, lies), tuft = 0.55 * RockNoise(p / 0.6 + 21.0) + 0.35 * RockNoiseSeen(p / 0.17 + 5.0, 0.17, footprint);
    float moss = smoothstep(0.32, 0.72, damp * (0.42 + 0.75 * saturate(n.y * 1.3 + 0.1)) + 0.4 * broad + 0.34 * patch + 0.3 * tuft - lerp(0.1, 0.55, gravel) - 0.6 * cave);
    [branch] if (moss > 0.0)
    {
        float cushions = 0.72 + 0.55 * tuft + 0.45 * RockNoiseSeen(p / 0.05, 0.05, footprint) + 0.35 * RockNoiseSeen(p / 0.012, 0.012, footprint);
        half3 green = lerp(half3(0.034, 0.048, 0.016), half3(0.092, 0.108, 0.03), saturate(0.42 + 0.65 * tuft + 0.45 * patch)) * max(cushions, 0.15);
        c = lerp(c, green, cairn ? 0.0 : 0.93 * moss);
    }
    float slime = saturate(runs * 1.4 - 0.2) * wet * steep * (1.0 - moss);
    c = lerp(c, half3(0.028, 0.034, 0.012), 0.5 * (1.0 - gravel) * slime);
    c = lerp(c, half3(0.12, 0.052, 0.018) * (0.8 + 0.5 * grain), 0.55 * cave * smoothstep(0.2, 0.7, runs + 0.4 * patch));
    if (cairn) c = half3(0.4, 0.385, 0.35) * (0.85 + 0.5 * grain + 0.25 * patch);

    [branch] if (earth > 0.0)
    {
        float blades = 0.6 * RockNoiseSeen(p / float3(0.045, 0.2, 0.045) + 2.0, 0.045, footprint) + 0.4 * RockNoiseSeen(p / 0.17 + 5.0, 0.17, footprint);
        half3 ground = lerp(stone.turfDeep, stone.turfPale, saturate(0.5 + 0.5 * patch + 0.4 * blades)) * (0.92 + 0.35 * grain + 0.3 * blades);
        c = lerp(c, ground, earth);
    }
    moss *= 1.0 - earth;
    float splits = cairn ? 0.0 : GorgeSplits(p, n, footprint) * (1.0 - gravel) * (1.0 - earth) * (1.0 - 0.75 * moss) * (1.0 - 0.7 * cave);
    c *= (1.0 - 0.7 * splits) * lerp(0.7, 1.04, lies);
    float sea = 1.0 - smoothstep(0.6, 1.5, at.y + 0.4 * patch);
    c = lerp(c, half3(0.016, 0.018, 0.012), 0.7 * sea * lerp(1.0, 0.5, gravel));
    r.colour = c;
    r.wet = cairn ? 0.0 : 0.55 * saturate(wet * 1.3 - 0.1) * lerp(1.0, 0.25, moss) * lerp(0.6, 1.0, edge) * (1.0 - earth) * (1.0 - 0.6 * cave);

    float e = max(0.04, footprint * 0.7);
    float3 rise = float3(RockGrain(p + float3(e, 0, 0), footprint), RockGrain(p + float3(0, e, 0), footprint), RockGrain(p + float3(0, 0, e), footprint)) - grain;
    r.bump = rise / e * lerp(0.115, 0.055, soaked) * (1.0 - 0.6 * earth);
    if (moss > 0.05 && footprint < 0.11)
    {
        float t0 = RockNoiseSeen(p / 0.11, 0.11, footprint);
        r.bump += float3(RockNoise((p + float3(0.03, 0, 0)) / 0.11) - t0, 0.0, RockNoise((p + float3(0, 0, 0.03)) / 0.11) - t0) * 1.1 * moss * RockSeen(0.11, footprint);
    }
    [branch] if (gravel > 0.02 && footprint < 0.21)
    {
        float2 q = p.xz;
        float g0 = RockStones(q / 0.21).x, gx = RockStones((q + float2(0.02, 0)) / 0.21).x, gz = RockStones((q + float2(0, 0.02)) / 0.21).x;
        r.bump += float3(min(gx, 0.4) - min(g0, 0.4), 0.0, min(gz, 0.4) - min(g0, 0.4)) * 1.1 * RockSeen(0.21, footprint) * (1.0 - moss) * gravel;
    }
    return r;
}

#endif
