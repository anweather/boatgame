// The rock round a great fall (634, -great-fall; its shape and what each corner knows are LandPlan/Rivers/GreatFallRock's), for RiverThings.shader with
// _RIVER_HOLLOWED: a hard pale bed over a soft dark one, both in beds a little tilted, rusty where water seeps, green where spray and light meet, black
// and shining where it strikes, worn smooth and puddled where the way goes; darker the less sky it sees, and lit by the lamp one holds. Each corner tells:
// tint its own tone, how trodden, how near a crack; more how much sky, how soft a rock, how mossy, how soaked.
#ifndef BOAT_GREAT_ROCK
#define BOAT_GREAT_ROCK

#include "../../Light/Shaders/FireLight.hlsl"

static const float GreatRockFrom = 0.28, GreatRockTo = 0.32;

struct GreatStone { half3 colour; float gloss, sky; };

GreatStone GreatRock(float4 tint, float4 more, float3 p, inout float3 n, float middling, float fine)
{
    GreatStone s;
    float tone = tint.x, tread = tint.y, crack = tint.z, soft = more.y;
    float high = p.y + 0.063 * (p.x + p.z), broad = Noise(p * 0.9), grit = Seen(p * 23.0, middling), speck = Seen(p * 71.0, fine);
    float beds = Noise(float3(p.x * 0.7, high * 3.1, p.z * 0.7)), leaves = lerp(0.5, Noise(float3(p.x * 1.9, high * 15.0, p.z * 1.9)), middling);
    half3 hard = lerp(half3(0.2, 0.18, 0.15), half3(0.36, 0.325, 0.265), saturate(0.55 * tone + 0.7 * broad - 0.1)) * (0.72 + 0.3 * beds + 0.26 * leaves);
    half3 shale = lerp(half3(0.075, 0.07, 0.068), half3(0.16, 0.14, 0.12), 0.5 * tone + 0.5 * broad) * (0.45 + 0.35 * beds + 0.75 * leaves);
    half3 c = lerp(hard, shale, soft) * (0.72 + 0.34 * grit + 0.22 * speck);
    float seeps = smoothstep(0.55, 0.8, Noise(p * float3(1.1, 0.17, 1.1) + 13.0)) * (1.0 - saturate(n.y));
    c = lerp(c, half3(0.21, 0.1, 0.04) * (0.5 + 0.7 * grit), 0.55 * seeps * (1.0 - 0.5 * soft));
    c *= 1.0 - 0.5 * crack;
    c = lerp(c, half3(0.21, 0.185, 0.145) * (0.7 + 0.35 * broad + 0.3 * grit), 0.8 * tread);
    float soak = smoothstep(0.15, 0.75, more.w + 0.4 * (broad - 0.5) + 0.2 * (grit - 0.5));
    float grows = 0.6 * Noise(p * float3(2.1, 1.2, 2.1) + 4.0) + 0.4 * grit + 0.3 * n.y;
    float moss = smoothstep(0.72, 0.42, 1.02 - grows + 0.6 * (1.0 - more.z)) * smoothstep(0.05, 0.35, more.z) * (1.0 - tread);
    half3 green = lerp(half3(0.022, 0.046, 0.009), half3(0.085, 0.15, 0.022), saturate(grit * grit + 0.5 * (broad - 0.3)));
    float turf = saturate(more.z * 2.0 - 2.0);
    green = lerp(green, lerp(half3(0.05, 0.06, 0.018), half3(0.16, 0.15, 0.055), saturate(0.5 * grit + 0.8 * broad - 0.1)), turf);
    moss = max(moss, turf);
    float puddle = tread * smoothstep(0.93, 0.985, n.y) * smoothstep(0.52, 0.66, Noise(float3(p.x * 1.3, 2.0, p.z * 1.3))) * smoothstep(0.1, 0.5, more.w + 0.35);
    float wet = max(max(soak * (1.0 - 0.7 * moss), 0.55 * seeps), puddle);
    c *= lerp(1.0, 0.45, wet);
    c = lerp(c, green * (0.6 + 0.5 * speck), 0.92 * moss);
    n = normalize(lerp(Roughened(n, p * 19.0, 0.35 * middling * (1.0 - 0.8 * tread) * (1.0 - 0.6 * wet)), float3(0.0, 1.0, 0.0), 0.93 * puddle));
    s.colour = c;
    s.gloss = lerp(0.75, 1.0, puddle) * wet;
    s.sky = more.x;
    return s;
}

half3 GreatLit(GreatStone s, float3 n, float3 view, float3 world, Light light, float cloud)
{
    float3 half_ = normalize(light.direction - view), lean = reflect(view, n);
    half3 sun = light.color * (light.shadowAttenuation * cloud), lamp = FireLightOn(world, n, 0.25, _RiverClock);
    half3 lit = s.colour * (sun * saturate(dot(n, light.direction)) + SampleSH(n) * s.sky + lamp);
    float skims = 0.04 + 0.6 * pow(1.0 - saturate(dot(-view, n)), 5.0);
    return lit + s.gloss * (sun * (pow(saturate(dot(n, half_)), 60.0) * 0.9) + SampleSH(lean) * (skims * sqrt(s.sky)) + lamp * (0.25 * skims + 0.05));
}

#endif
