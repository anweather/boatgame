// The stones fallen at a cliff's foot painted (-cliff-feet, 612: HeapStone, CliffStones): each stone has one colour, by its own rock and not by how it is tipped; the lowest of the heap are the pockets between them, filled with the island's sand where it is dry and with brown soil where it is wet; a little dust lies on what is level in dry land, and moss on some of the tops in wet land only. Fresh stone has neither.
#ifndef BOAT_CLIFF_FEET
#define BOAT_CLIFF_FEET

static const float FeetPocket = 0.2;

BrokenRock FeetStoneOf(BrokenRock r, half3 turf, half3 lawn, float3 p, float3 n, float own, bool heap, float fresh, float lies, float footprint)
{
    float patch = RockNoise(p / 1.3 + 31.0), small = RockNoise(p / 0.33 + 17.0) * RockSeen(0.33, footprint), grain = RockGrain(p + 5.0, footprint);
    float wetLand = smoothstep(-0.05, 0.3, (lawn.g - lawn.r) / max(lawn.g, 0.01)), old = 1.0 - fresh, above = smoothstep(1.2, 2.6, p.y + 0.6 * patch);
    r.colour *= lerp(1.0, 0.76 + 0.68 * own, old) * lerp(half3(1.05, 1.0, 0.92), half3(0.96, 1.0, 1.05), frac(own * 5.0));
    half3 sand = turf * 1.25 * (1.0 + 0.4 * grain + 0.25 * small), soil = half3(0.085, 0.066, 0.043) * (1.0 + 0.5 * grain + 0.35 * small);
    float level = smoothstep(0.55, 0.95, n.y + 0.1 * small);
    float dust = (1.0 - wetLand) * level * saturate(0.56 + 0.5 * patch + 0.4 * small);
    float moss = wetLand * smoothstep(0.35, 0.85, n.y + 0.25 * patch) * smoothstep(0.0, 0.3, 0.6 * patch + 0.9 * small + 0.5 * grain + 0.6 * own - 0.42);
    r.colour = lerp(r.colour, sand, 0.7 * dust * old * above);
    r.colour = lerp(r.colour, half3(0.075, 0.1, 0.028) * (1.0 + 0.5 * grain + 0.4 * small) * lerp(0.62, 1.04, lies), 0.6 * moss * old * above);
    float pocket = heap && own < FeetPocket ? old * above * smoothstep(0.35, 0.7, n.y) : 0.0;
    r.colour = lerp(r.colour, lerp(sand, soil, wetLand) * lerp(0.62, 1.04, lies), 0.85 * pocket);
    r.bump *= 1.0 - 0.5 * pocket;
    return r;
}

#endif
