// The beach's own look (-beach, BeachLook.cs, _BeachLook.x its strength, 0 off): from the bed a few metres down to the first grass, by the place, the
// height over the still sea and how long ago the sea left, its shapes read from one picture made once (LandingSand.cs, brief 635), most of them twice
// and turned the way the water runs there. Dry sand dented and strewn with bits; below the last high water smooth and firm, darkened and shining behind
// the wash, with waves' ripples in patches where the beach is gentle, small gullies where water runs back and the thin scalloped lines each wave left;
// weed, sticks and shells at the last high water (LandLook.HighWaterAt, where BeachPlants lays its wrack) and an older, thinner line above; crabs' holes
// and a gull's prints near it; shingle where the island's beach is stones (_Sand.a 0); and under the water the ripples go on.
#ifndef BOAT_BEACH_SAND
#define BOAT_BEACH_SAND

float4 _BeachLook;
TEXTURE2D_ARRAY(_LandingSand);
SAMPLER(sampler_LandingSand);

static const float LaidRipples = 0.0, LaidDry = 1.0, LaidStrand = 2.0, LaidRunnels = 3.0, LaidLife = 4.0, LaidShingle = 5.0, LaidLeanMost = 1.2;
static const float RipplesAcross = 3.2, RipplesWide = 1.3, DryAcross = 3.7, StrandAcross = 2.1, StrandAfar = 3.4, RunnelsAcross = 3.4, LifeAcross = 4.6, ShingleAcross = 2.6;
static const float GrainAcross = 0.15, GrainRareAcross = 0.31, GrainGone = 0.0026;
static const float WaterWays = 36.0, WaysStray = 2.4;

struct BeachGround
{
    half3 color;
    float2 rise;
    float film;
    #ifdef SAND_RUNS
    float dry;
    #endif
};

float3 BeachRise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f), du = 6.0 * f * (1.0 - f);
    float a = Hash(i), b = Hash(i + float2(1, 0)), c = Hash(i + float2(0, 1)), d = Hash(i + float2(1, 1));
    float k = a - b - c + d;
    return float3(a + (b - a) * u.x + (c - a) * u.y + k * u.x * u.y, du * (float2(b - a, c - a) + k * u.yx));
}

float BeachSeen(float across, float pixel)
{
    return saturate(1.5 - 3.0 * pixel / across);
}

struct BeachStep
{
    float2 x;
    float2 y;
};

struct BeachWays
{
    float2 way[2];
    float share[2];
    float2 off[2];
};

float2 LaidLean(float2 kept)
{
    return (kept * 2.0 - 1.00392) * LaidLeanMost;
}

float4 BeachLaid(float2 q, BeachStep s, float picture, float across)
{
    return SAMPLE_TEXTURE2D_ARRAY_GRAD(_LandingSand, sampler_LandingSand, q / across, picture, s.x / across, s.y / across);
}

half3 SandGrained(half3 color, float2 q, BeachStep s, float pixel, float strong, inout float2 rise)
{
    float seen = strong * saturate(1.0 - pixel / GrainGone);
    [branch] if (seen <= 0.0) return color;
    BeachStep t;
    t.x = s.x.yx;
    t.y = s.y.yx;
    float4 small = BeachLaid(q, s, LaidShingle, GrainAcross), rare = BeachLaid(q.yx + 0.13, t, LaidShingle, GrainRareAcross);
    float light = dot(color, half3(0.3, 0.59, 0.11)), shown = seen * smoothstep(0.35, 0.7, rare.w);
    rise += LaidLean(small.xy) * (0.3 * seen);
    color *= 1.0 + seen * (0.5 * (small.z - 0.44) + 0.3 * (small.w - 0.72));
    color = lerp(color, half3(0.8, 0.74, 0.63) * (0.35 + 0.65 * light), 0.6 * shown * smoothstep(0.93, 0.97, rare.z));
    return color * (1.0 - 0.5 * shown * smoothstep(0.07, 0.03, rare.z));
}

BeachWays BeachWaysAt(float2 fall, float stray)
{
    BeachWays w;
    float turn = atan2(-fall.y, -fall.x) * (WaterWays / 6.2831853) + (stray - 0.5) * WaysStray, first = floor(turn), next = smoothstep(0.38, 0.62, turn - first);
    float2 turns = float2(first, first + 1.0) * (6.2831853 / WaterWays), c = cos(turns), s = sin(turns);
    float odd = fmod(first + 64.0, WaterWays), then = fmod(odd + 1.0, WaterWays);
    w.way[0] = float2(c.x, s.x);
    w.way[1] = float2(c.y, s.y);
    w.share[0] = 1.0 - next;
    w.share[1] = next;
    w.off[0] = odd * float2(0.371, 0.613);
    w.off[1] = then * float2(0.371, 0.613);
    return w;
}

float4 BeachRun(float2 q, BeachStep s, BeachWays w, float picture, float across)
{
    float4 sum = 0.0;
    [unroll] for (int k = 0; k < 2; k++)
    {
        [branch] if (w.share[k] > 0.0)
        {
            float2 down = w.way[k] / across, side = float2(down.y, -down.x);
            float4 kept = SAMPLE_TEXTURE2D_ARRAY_GRAD(_LandingSand, sampler_LandingSand, float2(dot(q, side), dot(q, down)) + w.off[k], picture, float2(dot(s.x, side), dot(s.x, down)), float2(dot(s.y, side), dot(s.y, down)));
            float2 lean = LaidLean(kept.xy);
            sum += w.share[k] * float4((side * lean.x + down * lean.y) * across, kept.zw);
        }
    }
    return sum;
}

static const float BeachScallopsMost = 0.111, BeachMarkStray = 0.0235, BeachBeadsReach = 0.14, BeachWrackReach = 1.7;

float BeachScallops(float2 q, float salt)
{
    return 0.075 * abs(2.0 * Noise(q * 0.21 + salt) - 1.0) + 0.03 * abs(2.0 * Noise(q * 0.83 + salt * 1.7) - 1.0) + 0.006 * Noise(q * 5.3 + salt);
}

float BeachMarks(float2 q, float above, float2 fall, float pixel, out float beads)
{
    float line_ = 0.0, steep = max(length(fall), 0.03);
    beads = 0.0;
    [unroll] for (int k = 0; k < 3; k++)
    {
        float least = 0.24 + 0.17 * k, wide = max(0.007, pixel), reach = BeachMarkStray + max(BeachBeadsReach, wide);
        [branch] if (above - least < -reach * steep || above - least - BeachScallopsMost > reach * steep) continue;
        float away = (above - least - BeachScallops(q, 13.0 * k + 3.0)) / steep;
        [branch] if (abs(away) > reach) continue;
        away += 0.035 * (Noise(q * 11.0 + k) - 0.5) + 0.012 * (Noise(q * 47.0) - 0.5);
        float kept = smoothstep(0.42, 0.62, Noise(q * 0.31 + 41.0 * k)) * smoothstep(0.25, 0.55, Noise(q * 2.7 + 19.0 * k));
        line_ += kept * saturate(1.0 - abs(away) / wide) * 0.007 / wide * lerp(0.4, 1.0, Noise(q * 90.0));
        beads += kept * saturate(1.0 - abs(away + 0.05) / 0.09);
    }
    return saturate(line_);
}

half3 StrandColour(float tone, float age)
{
    half3 c = lerp(half3(0.03, 0.021, 0.012), half3(0.17, 0.108, 0.048), saturate(tone * 3.2));
    c = lerp(c, half3(0.33, 0.28, 0.21), smoothstep(0.36, 0.46, tone));
    c = lerp(c, dot(c, half3(0.3, 0.59, 0.11)) * half3(2.0, 1.8, 1.45), 0.5 * age);
    return lerp(c, half3(0.76, 0.7, 0.61), smoothstep(0.68, 0.8, tone));
}

void BeachStrand(inout BeachGround g, float2 q, BeachStep s, BeachWays w, float above, float steep, float line_, float pixel, float2 toSun, float amount, float age, float patch_, float close)
{
    [branch] if (above - line_ > BeachWrackReach * steep || above - line_ + 0.55 * BeachScallopsMost < -BeachWrackReach * steep) return;
    float away = (above - line_ + 0.55 * BeachScallops(q, 71.0 + 30.0 * age)) / steep;
    [branch] if (abs(away) > BeachWrackReach) return;
    float left = smoothstep(0.15 + 0.15 * age, 0.5 + 0.15 * age, 0.6 * patch_ + 0.4 * close), wander = away + 0.65 * (close - 0.5) + 1.5 * (patch_ - 0.5), wide = lerp(0.14, 0.52, left * (0.4 + close));
    float thick = amount * (exp(-wander * wander / (wide * wide)) * left * lerp(0.45, 0.8, left) + exp(-away * away / 0.5) * lerp(0.12, 0.3, patch_) * smoothstep(BeachWrackReach, 1.0, abs(away)));
    [branch] if (thick < 0.004) return;
    float far = smoothstep(0.006, 0.018, pixel), cover = 0.0, shade = 0.0, tone = 0.2;
    float2 lean = 0.0;
    [branch] if (far < 1.0)
    {
        float4 kept = BeachRun(q, s, w, LaidStrand, StrandAcross);
        cover = (1.0 - far) * smoothstep(0.0, 0.1, kept.w + thick - 1.0);
        shade = (1.0 - far) * smoothstep(0.0, 0.1, BeachRun(q + toSun * 0.009, s, w, LaidStrand, StrandAcross).w + thick - 1.0);
        tone = kept.z;
        lean = kept.xy;
    }
    [branch] if (far > 0.0)
    {
        float4 kept = BeachRun(q, s, w, LaidStrand, StrandAcross * StrandAfar);
        cover += far * lerp(smoothstep(0.0, 0.3, kept.w + thick - 0.9), 0.75 * thick, smoothstep(0.012, 0.08, pixel) * 0.75 + 0.2);
        tone = lerp(tone, 0.2 + 0.4 * kept.z, far);
    }
    g.color *= 1.0 - 0.5 * shade * (1.0 - cover);
    g.color = lerp(g.color, StrandColour(tone, age), cover);
    g.rise = lerp(g.rise, lean, cover * (1.0 - far));
}

BeachGround BeachShingle(BeachGround g, half3 stone, float2 q, BeachStep s, float above, float wet, float film, float patch_, float close)
{
    float finer = smoothstep(0.3, 0.7, close * 0.6 + patch_ * 0.4 + 0.25 * sin(above * 7.0));
    float4 kept = 0.0;
    [branch] if (finer < 1.0) kept += (1.0 - finer) * BeachLaid(q, s, LaidShingle, ShingleAcross);
    [branch] if (finer > 0.0) kept += finer * BeachLaid(q.yx + 0.7, s, LaidShingle, ShingleAcross * 0.62);
    float tint = frac(kept.z * 7.3);
    half3 own = stone * lerp(half3(0.82, 0.9, 1.0), half3(1.12, 0.98, 0.84), tint) * (0.55 + 0.85 * kept.z);
    own = lerp(own, dot(stone, half3(0.3, 0.59, 0.11)) * 1.5, smoothstep(0.93, 0.96, kept.z));
    g.color = own * lerp(0.28, 1.0, kept.w) * lerp(1.0, 0.5, wet);
    float2 lean = LaidLean(kept.xy);
    g.rise = lerp(lean, lean.yx, step(0.5, finer)) * 0.8;
    g.film = max(film, 0.35 * wet) * kept.w;
    return g;
}

half3 BeachMirror(float3 n, float3 view, float3 toSun, half3 sun)
{
    float3 back = reflect(-view, n);
    back.y = abs(back.y);
    half3 sky = lerp(SampleSH(back), HazeToward(back), exp(-6.0 * back.y));
    float facing = saturate(dot(n, view)), glancing = 0.02 + 0.98 * pow(1.0 - facing, 5.0);
    return sky * glancing + sun * (pow(saturate(dot(n, normalize(toSun + view))), 160.0) * 1.6);
}

#include "BeachBed.hlsl"

BeachGround BeachAt(half3 sand, float2 q, BeachStep s, float above, float3 n, float reef, float wet, float film, float pressed, float pixel, float3 light, float time)
{
    BeachGround g;
    float2 fall = -n.xz / max(n.y, 0.3), toSun = -light.xz / max(light.y, 0.25);
    float black = 1.0 - smoothstep(0.118, 0.2, dot(sand, half3(0.3, 0.59, 0.11))), steep = length(fall);
    float broad = BeachLaid(q, s, LaidRipples, 43.0).w, close = BeachLaid(q.yx + 3.1, s, LaidRipples, 9.7).w;
    g.color = sand * (0.86 + 0.18 * broad + 0.12 * close);
    [branch] if (black > 0.0) g.color *= 1.0 - 0.09 * black + half3(0.39, 0.3, 0.15) * (black * saturate(0.8 * broad + 0.7 * close - 0.25));
    half3 soaked = lerp(sand, dot(sand, half3(0.3, 0.59, 0.11)).xxx, 0.3) * half3(0.5, 0.5, 0.52) * (0.9 + 0.16 * broad), drenched = soaked * lerp(1.0, 0.6, black);
    g.rise = 0.0;
    g.film = film;
    #ifdef SAND_RUNS
    g.dry = 0.0;
    #endif
    BeachWays ways = BeachWaysAt(fall, 0.2 * close + 0.8 * broad);
    [branch] if (above < 0.0)
    {
        g.color = lerp(drenched * 1.1, g.color, smoothstep(0.0, 0.5, -above));
        [branch] if (_Sand.a < 0.5) g = BeachShingle(g, g.color, q, s, above, 0.0, 0.0, broad, close);
        BeachUnder(g, q, s, ways, -above, reef, pixel, toSun, time, broad, close);
        g.film = 0.0;
        return g;
    }
    float line_ = 0.75 + 0.25 * Noise(q * 0.06);
    [branch] if (_Sand.a < 0.5)
    {
        g = BeachShingle(g, sand, q, s, above, wet, film, broad, close);
        BeachStrand(g, q, s, ways, above, max(steep, 0.03), line_, pixel, toSun, 0.7, 0.3, broad, close);
        return g;
    }
    float dry = smoothstep(-0.05, 0.1, above - line_ + 0.05 * close) * (1.0 - wet), firm = 1.0 - dry, seen = BeachSeen(0.09, pixel);
    #ifdef SAND_RUNS
    g.dry = dry;
    #endif
    [branch] if (dry > 0.0)
    {
        float4 near = BeachLaid(q, s, LaidDry, DryAcross), wide = BeachLaid(q.yx + 1.7, s, LaidDry, DryAcross * 3.3);
        g.rise += dry * (0.75 * LaidLean(near.xy) + 0.42 * LaidLean(wide.yx));
        g.color *= lerp(1.0, 0.88 + 0.12 * near.z + 0.1 * wide.z, dry);
        float bits = dry * smoothstep(0.62, 0.72, near.w - 0.35 * (1.0 - close));
        g.color = lerp(g.color, frac(near.w * 23.0) < 0.6 ? half3(0.72, 0.67, 0.58) : half3(0.15, 0.1, 0.06), 0.8 * bits);
    }
    float damp = firm * (1.0 - wet);
    g.color = lerp(g.color, soaked, damp * (0.34 * smoothstep(line_ + 0.05, line_ - 0.3, above) + 0.4 * smoothstep(0.42, 0.05, above + 0.12 * (close - 0.5))));
    g.color = lerp(g.color, drenched, wet);
    [branch] if (firm > 0.0)
    {
        float beads, marks = BeachMarks(q, above, fall, pixel, beads) * firm * smoothstep(0.75, 0.45, wet);
        g.color = lerp(g.color, lerp(half3(0.62, 0.57, 0.48), half3(0.5, 0.48, 0.42), black), marks * lerp(0.55, 0.8, black));
        g.color *= 1.0 - 0.1 * beads * firm;
    }
    float ribbed = 0.0;
    [branch] if (firm > 0.0 && above < 0.62)
    {
        float low = smoothstep(0.17, 0.09, steep) * saturate(40.0 * steep - 0.6) * firm, ran = saturate(1.6 * film);
        ribbed = low * smoothstep(0.03, 0.008, pixel) * (1.0 - ran) * smoothstep(0.38, 0.2, above) * smoothstep(0.48, 0.78, 0.3 * close + 0.7 * broad);
        [branch] if (ribbed > 0.0)
        {
            float4 ribs = BeachRun(q, s, ways, LaidRipples, RipplesAcross * RipplesWide);
            ribbed *= lerp(0.35, 1.0, smoothstep(0.2, 0.7, ribs.w));
            g.rise += ribs.xy * (ribbed * 0.36);
            g.color *= lerp(1.0, 0.9 + 0.18 * ribs.z, ribbed);
        }
        float runs = firm * (1.0 - ran) * (1.0 - ribbed) * smoothstep(0.08, 0.12, steep) * smoothstep(0.05, 0.14, above) * smoothstep(0.62, 0.4, above) * smoothstep(0.42, 0.28, broad);
        [branch] if (runs * seen > 0.0)
        {
            float4 gully = BeachRun(q, s, ways, LaidRunnels, RunnelsAcross);
            g.rise += gully.xy * runs;
            g.color *= 1.0 - 0.24 * runs * gully.z;
        }
    }
    [branch] if (seen > 0.0 && close > 0.42 && above < line_ + 0.9)
    {
        float lived = seen * smoothstep(line_ - 0.62, line_ - 0.45, above) * smoothstep(line_ + 0.9, line_ + 0.4, above) * smoothstep(0.42, 0.58, close);
        [branch] if (lived > 0.0)
        {
            float4 life = BeachLaid(q, s, LaidLife, LifeAcross);
            g.rise = lerp(g.rise, g.rise * 0.4 + LaidLean(life.xy) * 1.3, lived * life.w);
            g.color *= 1.0 - lived * saturate(1.15 * life.z) * 0.85;
        }
    }
    g.color = SandGrained(g.color, q, s, pixel, 1.0 - 0.6 * wet, g.rise);
    BeachStrand(g, q, s, ways, above, max(steep, 0.03), line_, pixel, toSun, 1.0, 0.0, broad, close);
    BeachStrand(g, q, s, ways, above, max(steep, 0.03), line_ + 0.42, pixel, toSun, 0.5, 1.0, close, broad);
    g.rise *= lerp(1.0, 0.12, max(wet * wet * (1.0 - ribbed), film)) * (1.0 - 0.8 * saturate(-pressed / 0.016));
    g.film = max(0.8 * g.film, wet * lerp(0.35, 0.7, black));
    g.color *= 1.0 - 0.42 * saturate(-pressed / 0.016) + 0.1 * saturate(pressed / 0.006);
    return g;
}

#endif
