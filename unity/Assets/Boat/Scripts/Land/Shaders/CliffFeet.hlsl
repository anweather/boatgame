// What lies at a cliff's foot painted (-cliff-feet, CliffStones, BrokenCliffs.Soft): the heap as soil with grass grown over it from its toe, thinning
// with a soft torn edge into grit and small stones toward the rock, shingle where the sea reaches; and the fallen blocks, the cliff's own stone with
// worn edges, moss on what is turned from the sun and over their tops, no turf cut off along a flat face. Asks how far up the heap a place lies (0 at
// the toe, 1 under the rock).
#ifndef BOAT_CLIFF_FEET
#define BOAT_CLIFF_FEET

static const float FeetSteepUnder = 0.83;

struct FeetStones
{
    float covers, own;
    float2 leans;
};

FeetStones FeetStonesAt(float2 q, float soft)
{
    float2 base = floor(q);
    FeetStones s = (FeetStones)0;
    float most = 0.0;
    [unroll] for (int j = -1; j <= 1; j++)
        [unroll] for (int i = -1; i <= 1; i++)
        {
            float2 g = base + float2(i, j);
            float a = RockHash(g.xyy + 3.1), b = RockHash(g.yxx + 17.7), own = RockHash(g.xyx + 5.3);
            float2 d = q - g - 0.1 - 0.8 * float2(a, b), turn = normalize(float2(a - 0.5, b - 0.47));
            d = float2(dot(d, turn), dot(d, float2(-turn.y, turn.x)) * (1.15 + 0.7 * frac(own * 13.7)));
            float wide = 0.24 + 0.34 * own * own, high = (1.0 - length(d) / wide) * wide;
            if (high <= most) continue;
            most = high;
            s.covers = smoothstep(0.0, soft, high);
            s.own = frac(own * 7.3 + a);
            s.leans = (turn * d.x + float2(-turn.y, turn.x) * d.y) / wide;
        }
    s.leans *= s.covers;
    return s;
}

BrokenRock FeetGroundOf(BrokenRock face, BrokenStone stone, half3 lawn, float3 p, float3 n, float share, float fresh, float lies, float footprint)
{
    BrokenRock r;
    float broad = RockNoise(p / 11.0 + 2.0), patch = RockNoise(p / 2.7 + 4.0), small = RockNoise(p / 0.62 + 9.0) * RockSeen(0.62, footprint), grain = RockGrain(p, footprint);
    float above = p.y, inland = smoothstep(0.35, 1.3, above + 0.5 * patch + 0.25 * small), steep = smoothstep(0.74, 0.56, n.y + 0.08 * patch);
    float covers = 0.8 - 1.05 * share + 0.55 * broad + 0.4 * patch - 1.4 * steep;
    float grass = smoothstep(-0.14, 0.18, covers + 0.3 * small + 0.24 * grain) * inland * (1.0 - fresh);
    float strewn = saturate(0.3 + 0.75 * share - 0.5 * broad + 0.4 * patch + 0.8 * (1.0 - inland) + fresh);
    half3 soil = half3(0.1, 0.077, 0.05) * (1.0 + 0.35 * grain + 0.3 * patch), worn = lerp(stone.old, stone.pale, 0.1 + 0.6 * fresh);
    soil = lerp(soil, worn * (0.62 + 0.25 * grain), saturate(0.2 + 0.5 * share + 0.8 * fresh));
    half3 turf = lawn * lerp(0.74, 1.26, saturate(0.5 + 0.7 * patch + 0.16 * small));
    turf *= 1.0 + 0.16 * grain + 0.3 * RockNoise(float3(p.x / 0.05, p.y / 0.4, p.z / 0.05) + 13.0) * RockSeen(0.05, footprint) + 0.14 * RockNoise(p / 0.12 + 29.0) * RockSeen(0.12, footprint);
    turf = lerp(turf, half3(0.15, 0.13, 0.05), 0.22 * saturate(0.4 + 1.4 * RockNoise(p / 4.1 + 21.0)));
    half3 c = lerp(soil, turf, grass);
    float2 bump = 0.0;
    [branch] if (grass < 0.98 && steep < 1.0)
    {
        float2 q = p.xz + 0.05 * grain;
        FeetStones cobble = FeetStonesAt(q / 0.4 + 0.2 * patch, 0.07), pebble = FeetStonesAt(q / 0.13 + 5.0, 0.12);
        float seenCobble = RockSeen(0.4, footprint), seenPebble = RockSeen(0.13, footprint), open = 1.0 - grass;
        float lying = step(1.0 - 0.8 * strewn, cobble.own) * smoothstep(0.75, 0.35, grass);
        float some = lerp(0.35 * strewn * open, lying * cobble.covers, seenCobble);
        float few = lerp(0.4, pebble.covers * step(0.75 - 0.75 * strewn, pebble.own), seenPebble) * open * saturate(0.35 + strewn);
        c = lerp(c, worn * (0.7 + 0.55 * pebble.own), few);
        c = lerp(c, worn * (0.72 + 0.6 * frac(cobble.own * 5.1)) * (1.0 + 0.5 * grain), some);
        bump = pebble.leans * (-0.55 * few * seenPebble * (1.0 - some)) - cobble.leans * (0.7 * some * seenCobble);
        float shadow = cobble.covers * (1.0 - cobble.covers) * 4.0 * seenCobble * lying;
        c *= 1.0 - 0.35 * shadow;
    }
    c *= lerp(0.6, 1.04, lies);
    float band = 0.75 + 0.35 * patch + 0.2 * small;
    r.wet = 1.0 - smoothstep(band - 0.4, band + 0.3, above);
    c = lerp(c, c * 0.35, 0.9 * r.wet);
    r.colour = c;
    float e = max(0.05, footprint * 0.7);
    float2 rise = float2(RockGrain(p + float3(e, 0, 0), footprint), RockGrain(p + float3(0, 0, e), footprint)) - grain;
    rise = rise / e * lerp(0.12, 0.3, grass) + bump;
    r.bump = float3(rise.x, 0.0, rise.y);
    [branch] if (steep > 0.01)
    {
        r.colour = lerp(r.colour, face.colour, steep);
        r.bump = lerp(r.bump, face.bump, steep);
        r.wet = lerp(r.wet, face.wet, steep);
    }
    return r;
}

BrokenRock FeetBlockOf(BrokenRock r, half3 lawn, float3 p, float3 n, float4 look, float lies, float footprint)
{
    float patch = RockNoise(p / 1.3 + 31.0), small = RockNoise(p / 0.33 + 17.0) * RockSeen(0.33, footprint), grain = RockGrain(p + 5.0, footprint);
    float turned = saturate(0.5 + 0.5 * dot(n, float3(0.36, 0.12, 0.92)));
    float likes = 0.55 * turned + 0.42 * n.y + 0.3 * (1.0 - lies) - 0.5 + 0.5 * patch + 0.28 * small + 0.3 * grain;
    float moss = smoothstep(0.02, 0.42, likes) * (1.0 - look.x) * smoothstep(1.6, 3.4, p.y + patch);
    moss *= lerp(0.12, 1.0, smoothstep(-0.05, 0.3, (lawn.g - lawn.r) / max(lawn.g, 0.01)));
    half3 green = half3(0.075, 0.105, 0.026) * (1.1 + 0.6 * patch) * (1.0 + 0.6 * grain);
    r.colour = lerp(r.colour, green * lerp(0.62, 1.04, lies), 0.8 * moss);
    r.bump *= 1.0 + 0.8 * moss;
    return r;
}

#endif
