// The beach's own look (-beach, BeachLook.cs, _BeachLook.x its strength, 0 off): from the bed a few metres down to the first grass, worked out from the
// place, the height over the still sea and how long ago the sea left, with no texture read. Dry sand dimpled and rippled by the wind; sand below the
// last high water smooth and firm, darkened and shining behind the wash, crossed by the thin scalloped lines each wave left; a line of weed, sticks,
// shells and husks at the last high water (LandLook.HighWaterAt, where BeachPlants lays its wrack) and an older, thinner one above; crab holes and their
// balls of sand; still pools where a gentle beach holds them; and under the water ripples of sand, sea grass, coral heads and the sun's moving nets.
#ifndef BOAT_BEACH_SAND
#define BOAT_BEACH_SAND

float4 _BeachLook;

struct BeachGround
{
    half3 color;
    float2 rise;
    float film;
    float still;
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

float3 BeachFolded(float3 n)
{
    float across = 2.0 * n.x - 1.0;
    return float3(sqrt(across * across + 0.01), 2.0 * n.yz * across * rsqrt(across * across + 0.01));
}

float BeachSeen(float across, float pixel)
{
    return saturate(1.5 - 3.0 * pixel / across);
}

float2 BeachBump(float2 q, float across, float high, float pixel)
{
    return BeachRise(q / across).yz * (high / across) * BeachSeen(across, pixel);
}

void BeachDimple(float2 at, float across, float high, float share, float pixel, bool folds, inout float2 rise, inout float hollow)
{
    float seen = BeachSeen(across, pixel);
    hollow += 0.5 * share;
    [branch] if (seen > 0.0)
    {
        float3 dimple = BeachRise(at);
        if (folds) dimple = BeachFolded(dimple);
        rise += dimple.yz * (high * seen);
        hollow += (dimple.x - 0.5) * (seen * share);
    }
}

float BeachCrests(float above, float2 fall, float across, float waver, float pixel, out float2 rise)
{
    float steep = max(length(fall), 0.015), octave = log2(steep * across), lower = floor(octave), share = smoothstep(0.25, 0.75, octave - lower);
    float crest = 0.0, slope = 0.0;
    [unroll] for (int k = 0; k < 2; k++)
    {
        float turn = 6.2831853 * (above / exp2(lower + k) + waver), weight = k ? share : 1.0 - share;
        crest += weight * (0.5 + 0.5 * sin(turn));
        slope += weight * cos(turn);
    }
    float seen = BeachSeen(across, pixel);
    rise = fall / steep * slope * seen;
    return lerp(0.5, crest, seen);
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

struct BeachBit
{
    float cover;
    float2 rise;
    float2 cell;
};

BeachBit BeachStick(float2 q, float2 along, float size, float share, float pixel, float salt)
{
    BeachBit bit = (BeachBit)0;
    float2 at = q / size, cell = floor(at);
    float r = Hash(cell + salt);
    [branch] if (r < 1.0 - share) return bit;
    float turn = (Hash(cell + salt + 5.3) - 0.5) * 2.6;
    float2 way = float2(along.x * cos(turn) - along.y * sin(turn), along.x * sin(turn) + along.y * cos(turn));
    float2 off = (frac(at) - 0.5 - (float2(Hash(cell + salt + 1.7), Hash(cell + salt + 9.1)) - 0.5) * 0.3) * size;
    float lengthways = dot(off, way), long_ = size * (0.14 + 0.2 * Hash(cell + salt + 2.9));
    float sideways = dot(off, float2(-way.y, way.x)) + 0.05 * size * sin(lengthways / size * 9.0 + r * 40.0);
    float thick = size * lerp(0.012, 0.045, Hash(cell + salt + 7.7) * Hash(cell + salt + 3.1)), edge = max(pixel, 0.0006);
    float end = saturate(1.0 - abs(lengthways) / long_), wide = thick * (0.45 + 0.55 * sqrt(end));
    bit.cover = saturate((wide - abs(sideways)) / edge + 0.5) * saturate(thick * 2.0 / edge) * step(0.0, long_ - abs(lengthways));
    bit.rise = float2(-way.y, way.x) * clamp(-sideways / max(wide, 1e-4), -1.0, 1.0);
    bit.cell = cell;
    return bit;
}

BeachBit BeachLump(float2 q, float size, float share, float least, float most, float pixel, float salt)
{
    BeachBit bit = (BeachBit)0;
    float2 at = q / size, cell = floor(at);
    [branch] if (Hash(cell + salt) < 1.0 - share) return bit;
    float2 off = frac(at) - 0.5 - (float2(Hash(cell + salt + 1.3), Hash(cell + salt + 8.9)) - 0.5) * (1.0 - 2.0 * most);
    float turn = Hash(cell + salt + 4.1) * 6.2831853, squash = lerp(0.55, 0.95, Hash(cell + salt + 6.7));
    off = float2(off.x * cos(turn) + off.y * sin(turn), (off.y * cos(turn) - off.x * sin(turn)) / squash);
    float round = lerp(least, most, Hash(cell + salt + 2.3)), away = length(off);
    bit.cover = saturate((round - away) * size / max(pixel, 0.0006) + 0.5);
    off.y *= squash;
    bit.rise = float2(off.x * cos(turn) - off.y * sin(turn), off.x * sin(turn) + off.y * cos(turn)) / max(round, 1e-3);
    bit.cell = cell;
    return bit;
}

void BeachLay(inout BeachGround g, BeachBit bit, half3 colour, float high)
{
    g.color = lerp(g.color, colour, bit.cover);
    g.rise = lerp(g.rise, -bit.rise * high, bit.cover);
}

half3 WeedColour(float r, float age)
{
    half3 dark = lerp(half3(0.06, 0.04, 0.022), half3(0.13, 0.085, 0.04), saturate(r * 2.2)), pale = lerp(half3(0.2, 0.15, 0.075), half3(0.34, 0.28, 0.17), saturate(r * 2.5 - 1.5));
    return lerp(dark, pale, saturate(step(0.62, r) + 0.45 * age));
}

void BeachWrack(inout BeachGround g, float2 q, float above, float2 fall, float line_, float pixel, float2 toSun, float amount, float age)
{
    float steep = max(length(fall), 0.03);
    [branch] if (above - line_ > BeachWrackReach * steep || above - line_ + 0.55 * BeachScallopsMost < -BeachWrackReach * steep) return;
    float at = line_ - 0.55 * BeachScallops(q, 71.0 + 30.0 * age), away = (above - at) / steep;
    [branch] if (abs(away) > BeachWrackReach) return;
    float reach = Noise(q * 0.33 + 9.0 + age * 31.0), heap = Noise(q * 1.3 + 3.0 + age * 17.0), torn = Noise(q * 4.7 + 13.0);
    float left = smoothstep(0.3, 0.6, reach * 0.62 + heap * 0.38), wander = away + 0.5 * (Noise(q * 0.8 + 27.0) - 0.5) + 0.22 * (torn - 0.5);
    float wide = lerp(0.16, 0.6, heap * left), core = exp(-wander * wander / (wide * wide)), strewn = exp(-away * away / 0.55);
    float thick = amount * saturate(core * left * (0.5 + 1.3 * torn)), few = amount * strewn * lerp(0.03, 0.12, reach);
    g.color *= 1.0 - 0.3 * thick * thick;
    float2 along = float2(-fall.y, fall.x) / steep, across = fall / steep;
    float2 frayed = q + 0.03 * (float2(Noise(q * 41.0), Noise(q * 41.0 + 7.0)) - 0.5) + 0.012 * (float2(Noise(q * 130.0), Noise(q * 130.0 + 7.0)) - 0.5);
    BeachBit dust = BeachLump(frayed + 2.3, 0.017, saturate(thick * 1.3 - 0.1), 0.2, 0.42, pixel, 29.0 + age);
    [branch] if (dust.cover > 0.0) BeachLay(g, dust, WeedColour(Hash(dust.cell + 3.0), age) * 1.2, 0.4);
    BeachBit crumb = BeachLump(frayed + 5.1, 0.034, saturate(thick * 0.95 + few * 0.35), 0.1, 0.32, pixel, 23.0 + age);
    [branch] if (crumb.cover > 0.0) BeachLay(g, crumb, WeedColour(Hash(crumb.cell + 7.0), age), 0.5);
    [unroll] for (int k = 0; k < 4; k++)
    {
        float size = k == 0 ? 0.42 : k == 1 ? 0.24 : k == 2 ? 0.15 : 0.09, share = saturate(k == 0 ? thick * 0.75 + few * 0.7 : thick * 1.05 + few);
        float2 heading = k == 1 ? across : normalize(along + across * (k == 0 ? 0.35 : k == 2 ? -0.9 : 1.6));
        float2 from = lerp(q, frayed, 0.5) + 0.31 * k, castFrom = lerp(q, frayed, 0.5) + 0.31 * k + toSun * 0.011;
        BeachBit strand = BeachStick(from, heading, size, share, pixel, 11.0 * k + age * 57.0), strandCast = BeachStick(castFrom, heading, size, share, max(pixel, 0.005), 11.0 * k + age * 57.0);
        g.color *= 1.0 - 0.5 * strandCast.cover * (1.0 - strand.cover);
        [branch] if (strand.cover > 0.0) BeachLay(g, strand, WeedColour(Hash(strand.cell + 21.0), age) * lerp(0.75, 1.2, Noise(from * 190.0)), 0.8);
    }
    BeachBit shell = BeachLump(q + 3.7, 0.16, strewn * 0.2 * amount, 0.05, 0.13, pixel, 5.0);
    [branch] if (shell.cover > 0.0)
    {
        float kind = Hash(shell.cell + 31.0);
        BeachLay(g, shell, kind < 0.55 ? half3(0.72, 0.68, 0.6) : kind < 0.8 ? half3(0.62, 0.4, 0.32) : half3(0.36, 0.28, 0.22), 0.55);
    }
    BeachBit husk = BeachLump(q + 1.3, 2.3, strewn * 0.16 * amount, 0.032, 0.045, pixel, 17.0);
    BeachBit under = BeachLump(q + 1.3 + toSun * 0.07, 2.3, strewn * 0.16 * amount, 0.032, 0.045, 0.05, 17.0);
    g.color *= 1.0 - 0.6 * under.cover * (1.0 - husk.cover);
    [branch] if (husk.cover > 0.0) BeachLay(g, husk, lerp(half3(0.09, 0.055, 0.03), half3(0.2, 0.14, 0.085), Noise(q * 95.0)), 1.3);
}

void BeachCrabs(inout BeachGround g, float2 q, float2 fall, float share, float pixel)
{
    float2 at = q / 1.9, cell = floor(at);
    [branch] if (Hash(cell + 61.0) > share) return;
    float2 off = (frac(at) - 0.5 - (float2(Hash(cell + 62.0), Hash(cell + 65.0)) - 0.5) * 0.4) * 1.9;
    float away = length(off), wide = lerp(0.014, 0.03, Hash(cell + 67.0)), soft = max(pixel, 0.003);
    float fan = dot(off / max(away, 1e-3), normalize(fall + float2(Hash(cell + 63.0), Hash(cell + 64.0)) - 0.5 + 1e-3));
    float spread = smoothstep(0.1, 0.6, fan + 0.5 * Noise(off * 9.0 + cell)) * smoothstep(0.42, 0.2, away) * smoothstep(wide * 1.3, wide * 2.2, away);
    BeachBit ball = BeachLump(q, 0.021, spread * 0.8, 0.28, 0.42, pixel, 3.0);
    g.color *= lerp(1.0, 0.88, spread * (1.0 - ball.cover));
    BeachLay(g, ball, g.color * 0.86, 0.9);
    float rim = exp(-pow((away - wide * 1.5) / (wide * 0.6), 2.0));
    g.rise += off / max(away, 1e-3) * rim * 0.5 * sign(wide * 1.5 - away);
    g.color *= 1.0 - 0.93 * smoothstep(wide + soft, wide - soft, away);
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

BeachGround BeachAt(half3 sand, float2 q, float above, float3 n, float reef, float wet, float film, float pressed, float pixel, float3 light, float time)
{
    BeachGround g;
    float2 fall = -n.xz / max(n.y, 0.3), toSun = -light.xz / max(light.y, 0.25);
    float steep = length(fall), line_ = 0.75 + 0.25 * Noise(q * 0.06);
    float black = 1.0 - smoothstep(0.09, 0.2, dot(sand, half3(0.3, 0.59, 0.11)));
    float broad = Noise(q * 0.13 + 3.0), middle = Noise(q * 0.9 + 7.0), close = Noise(q * 7.0 + 1.0);
    g.color = sand * (0.8 + 0.16 * broad + 0.12 * middle + 0.12 * close);
    half3 soaked = lerp(sand, dot(sand, half3(0.3, 0.59, 0.11)).xxx, 0.3) * half3(0.5, 0.5, 0.52) * (0.9 + 0.16 * broad), drenched = soaked * lerp(1.0, 0.42, black);
    g.rise = 0.0;
    g.film = film;
    g.still = 0.0;
    #ifdef SAND_RUNS
    g.dry = 0.0;
    #endif
    [branch] if (above < 0.0)
    {
        g.color = lerp(drenched * 1.1, g.color, smoothstep(0.0, 0.5, -above));
        BeachUnder(g, q, -above, fall, reef, pixel, toSun, time);
        g.film = 0.0;
        return g;
    }
    float dry = smoothstep(-0.05, 0.1, above - line_ + BeachScallops(q, 71.0) * 0.55) * (1.0 - wet), firm = 1.0 - dry;
    #ifdef SAND_RUNS
    g.dry = dry;
    #endif
    [branch] if (dry > 0.0)
    {
        float2 trodden = 0.0;
        float hollow = 0.0;
        BeachDimple(q / 0.95, 0.95, 0.07, 0.35, pixel, false, trodden, hollow);
        BeachDimple(q / 0.42 + 9.0, 0.42, 0.13, 0.4, pixel, true, trodden, hollow);
        BeachDimple(q / 0.17 + 21.0, 0.17, 0.1, 0.25, pixel, true, trodden, hollow);
        BeachDimple(q / 0.045, 0.045, 0.07, 0.0, pixel, false, trodden, hollow);
        g.color *= lerp(1.0, lerp(0.82, 1.06, smoothstep(0.2, 0.75, hollow)), dry);
        float blown = smoothstep(0.15, 0.6, above - line_);
        [branch] if (blown > 0.0) blown *= smoothstep(0.5, 0.75, Noise(q * 0.16 + 33.0));
        float seen = BeachSeen(0.1, pixel) * blown, turn = 0.0;
        [branch] if (seen > 0.0) turn = 6.2831853 * (dot(q, float2(0.92, 0.39)) / 0.1 + 2.6 * Noise(q * 1.3) + 1.1 * Noise(q * 4.1));
        g.rise += dry * (trodden * lerp(1.0, 0.35, blown) + float2(0.92, 0.39) * cos(turn) * 0.24 * seen);
        g.color *= lerp(1.0, 1.06 + 0.07 * sin(turn) * seen, dry);
    }
    float damp = firm * (1.0 - wet);
    g.color = lerp(g.color, soaked, damp * (0.34 * smoothstep(line_ + 0.05, line_ - 0.3, above) + 0.4 * smoothstep(0.42, 0.05, above + 0.12 * (middle - 0.5))));
    g.color = lerp(g.color, drenched, wet);
    [branch] if (firm > 0.0)
    {
        float beads, marks = BeachMarks(q, above, fall, pixel, beads) * firm * smoothstep(0.75, 0.45, wet);
        g.color = lerp(g.color, lerp(half3(0.62, 0.57, 0.48), half3(0.5, 0.48, 0.42), black), marks * lerp(0.55, 0.8, black));
        g.color *= 1.0 - 0.1 * beads * firm;
    }
    float low = smoothstep(0.17, 0.08, steep) * firm, pool = 0.0;
    [branch] if (low > 0.0 && abs(above - 0.2) < 0.07)
    {
        float bar = above - 0.2 - 0.05 * (Noise(q * 0.12 + 50.0) - 0.5);
        pool = low * smoothstep(0.5, 0.62, Noise(q * 0.075 + 60.0)) * smoothstep(0.045, 0.025, abs(bar) + 0.02 * Noise(q * 0.9 + 70.0));
    }
    float ribbed = low * smoothstep(0.55, 0.3, above);
    [branch] if (ribbed > 0.0) ribbed *= smoothstep(0.4, 0.6, Noise(q * 0.4 + 12.0));
    [branch] if (ribbed > 0.0)
    {
        float2 ribs;
        float crest = BeachCrests(above, fall, 0.11, 1.4 * Noise(q * 1.6 + 5.0) + 0.5 * Noise(q * 5.0), pixel, ribs);
        g.rise += ribs * 0.22 * ribbed;
        g.color *= lerp(1.0, lerp(0.86, 1.05, crest), ribbed);
    }
    BeachWrack(g, q, above, fall, line_, pixel, toSun, 1.0, 0.0);
    BeachWrack(g, q, above, fall, line_ + 0.42, pixel, toSun, 0.5, 1.0);
    [branch] if (above > line_ - 0.35 && above < line_ + 1.3) BeachCrabs(g, q, fall, 0.24 * smoothstep(0.35, 0.1, steep), pixel);
    [branch] if (pool > 0.0)
    {
        g.color *= lerp(1.0, 0.55, pool);
        g.rise *= 1.0 - pool;
        g.still = pool;
    }
    g.rise *= lerp(1.0, 0.12, max(wet * wet, g.film));
    [branch] if (g.film > 0.0) g.film *= 0.6 + 0.4 * smoothstep(0.3, 0.7, 0.6 * middle + 0.4 * Noise(q * 2.7));
    g.color *= 1.0 - 0.42 * saturate(-pressed / 0.016) + 0.1 * saturate(pressed / 0.006);
    return g;
}

#endif
