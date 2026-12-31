// The rock round a great fall (634, 646, -great-fall; its shape and what each corner knows are LandPlan/Rivers/GreatFallRock's), for RiverThings.shader
// with _RIVER_HOLLOWED: a hard pale bed over a soft dark one, both in beds a little tilted, split aslant, broken pale along an edge that stands out and
// dark in the corner behind it, rusty where water seeps, green where spray and light meet, black and shining where it strikes, worn smooth and puddled
// where the way goes; darker the less sky it sees, and lit by the lamp one holds. Each corner tells: tint its block's tone, how trodden, how deep in a
// corner (under nought: how far out on an edge); more how much sky, how soft a rock, how mossy, how soaked.
#ifndef BOAT_GREAT_ROCK
#define BOAT_GREAT_ROCK

#include "../../Light/Shaders/FireLight.hlsl"

static const float GreatRockFrom = 0.28, GreatRockTo = 0.32;

struct GreatStone { half3 colour; float gloss, sky; };

float3 GreatSheet(float2 p, float z)
{
    float2 i = floor(p), f = p - i, t = f * f * (3.0 - 2.0 * f), d = 6.0 * f * (1.0 - f);
    float a = Hash(float3(i, z)), b = Hash(float3(i + float2(1, 0), z)), c = Hash(float3(i + float2(0, 1), z)), e = Hash(float3(i + 1.0, z)), k = a - b - c + e;
    return float3(a + (b - a) * t.x + (c - a) * t.y + k * t.x * t.y, d * float2(b - a + k * t.y, c - a + k * t.x));
}

float GreatSplit(float x, float wide) { return saturate(1.0 - abs(frac(x) - 0.5) / wide); }

GreatStone GreatRock(float4 tint, float4 more, float3 p, inout float3 n, float middling, float fine)
{
    GreatStone s;
    float tone = tint.x, tread = tint.y, soft = more.y, own = frac(tone * 57.31), other = frac(tone * 91.7);
    float high = p.y + 0.063 * (p.x + p.z), along = abs(n.x) > abs(n.z) ? p.z : p.x, broad = Noise(p * 0.9), grit = Seen(p * 23.0, middling), speck = Seen(p * 71.0, fine);
    float2 leans = 0.0;
    float leaves = 0.5, sheets = 0.5, bare = (1.0 - tread) * middling;
    [branch] if (middling > 0.002)
    {
        float3 wide = GreatSheet(float2(along * 0.9 + own * 40.0, high * 5.5), 3.0), thin = GreatSheet(float2(along * 2.6, high * 21.0 + 2.0 * wide.x), 5.0);
        sheets = wide.x;
        leaves = lerp(0.5, thin.x, middling);
        leans = float2(0.9, 5.5) * wide.yz * 0.045 + float2(2.6, 21.0) * thin.yz * (0.011 * middling);
    }
    float bends = 0.22 * (broad - 0.5) + 0.1 * (sheets - 0.5), runs = (along * (0.55 + 0.5 * own) + high * (other - 0.5) * 1.5);
    float split = GreatSplit(runs * 0.62 + bends + 9.0 * own, 0.014 + 0.02 * grit) * step(0.35, other + 0.25 * (sheets - 0.5));
    split = max(split, GreatSplit(high * lerp(1.1, 2.7, soft) + bends + 7.0 * other, 0.05) * smoothstep(0.42, 0.6, broad + 0.6 * (leaves - 0.5)) * 0.8);
    float inner = saturate(tint.z), outer = saturate(-tint.z), shade = inner * inner * inner, chipped = smoothstep(0.62, 0.8, outer + 0.5 * (grit - 0.5)) * bare;
    half3 hard = lerp(half3(0.17, 0.15, 0.122), half3(0.35, 0.312, 0.245), saturate(0.75 * tone + 0.5 * broad - 0.12)) * (0.9 + 0.12 * sheets + 0.08 * leaves);
    half3 shale = lerp(half3(0.066, 0.062, 0.062), half3(0.165, 0.147, 0.125), saturate(0.8 * tone + 0.4 * broad - 0.1)) * (0.68 + 0.3 * sheets + 0.38 * leaves);
    half3 c = lerp(hard, shale, soft) * (0.72 + 0.34 * grit + 0.22 * speck);
    float seeps = smoothstep(0.58, 0.8, Flat(float2(along * 1.1, high * 0.17), 13.0)) * (1.0 - saturate(n.y));
    c = lerp(c, half3(0.21, 0.1, 0.04) * (0.5 + 0.7 * grit), 0.5 * seeps * (1.0 - 0.5 * soft));
    c = lerp(c, lerp(half3(0.42, 0.38, 0.3), half3(0.2, 0.18, 0.155), soft) * (0.75 + 0.5 * speck), 0.6 * chipped);
    c *= (1.0 - 0.72 * split * bare) * (1.0 - 0.8 * shade);
    c = lerp(c, half3(0.17, 0.15, 0.118) * (0.7 + 0.35 * broad + 0.3 * grit), 0.8 * tread);
    float soak = smoothstep(0.15, 0.75, more.w + 0.4 * (broad - 0.5) + 0.2 * (grit - 0.5));
    float grows = 0.6 * Noise(p * float3(2.1, 1.2, 2.1) + 4.0) + 0.4 * grit + 0.3 * n.y + 0.2 * inner - 0.2 * outer;
    float moss = smoothstep(0.72, 0.42, 1.12 - grows + 0.6 * (1.0 - more.z) + 0.5 * (0.5 - broad)) * smoothstep(0.05, 0.35, more.z) * smoothstep(0.04, 0.3, more.x) * (1.0 - tread);
    half3 green = lerp(half3(0.02, 0.036, 0.009), half3(0.08, 0.115, 0.024), saturate(grit * grit + 0.5 * (broad - 0.3)));
    float turf = saturate(more.z * 2.0 - 2.0);
    green = lerp(green, lerp(half3(0.05, 0.06, 0.018), half3(0.16, 0.15, 0.055), saturate(0.5 * grit + 0.8 * broad - 0.1)), turf);
    moss = max(moss, turf);
    float puddle = 0.0;
    [branch] if (tread > 0.02) puddle = tread * smoothstep(0.93, 0.985, n.y) * smoothstep(0.56, 0.68, Flat(p.xz * 1.3, 2.0)) * smoothstep(0.1, 0.5, more.w + 0.35);
    float wet = max(max(soak * (1.0 - 0.7 * moss), 0.55 * seeps), puddle);
    c *= lerp(1.0, 0.45, wet) * (1.0 - 0.45 * tread * saturate(1.6 - 1.8 * more.x));
    c = lerp(c, green * (0.6 + 0.5 * speck), 0.92 * moss);
    leans *= lerp(0.45, 1.0, soft) * bare * (1.0 - moss) * (1.0 - abs(n.y));
    float2 pits = float2(grit - 0.5, speck - 0.5) * (0.16 * middling * (1.0 - 0.8 * tread));
    n = normalize(n - float3(abs(n.x) > abs(n.z) ? 0.0 : leans.x, leans.y, abs(n.x) > abs(n.z) ? leans.x : 0.0) + float3(pits.x, pits.y, -pits.x));
    n = normalize(lerp(n, float3(0.0, 1.0, 0.0), 0.93 * puddle));
    s.colour = c;
    s.gloss = lerp(0.75 * (1.0 - 0.85 * tread), 0.45, puddle) * wet;
    s.sky = more.x * (1.0 - 0.55 * shade);
    return s;
}

half3 GreatLit(GreatStone s, float3 n, float3 view, float3 world, Light light, float cloud)
{
    float3 half_ = normalize(light.direction - view), lean = reflect(view, n);
    half3 sun = light.color * (light.shadowAttenuation * cloud), lamp = FireLightOn(world, n, 0.25, _RiverClock);
    half3 lit = s.colour * (sun * saturate(dot(n, light.direction)) + SampleSH(n) * s.sky + lamp);
    float skims = 0.04 + 0.45 * pow(1.0 - saturate(dot(-view, n)), 5.0);
    return lit + s.gloss * (sun * (pow(saturate(dot(n, half_)), 60.0) * 0.15) + SampleSH(lean) * (skims * s.sky) + lamp * (0.25 * skims + 0.05));
}

#endif
