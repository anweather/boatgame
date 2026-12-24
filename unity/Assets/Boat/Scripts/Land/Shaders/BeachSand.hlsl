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

float3 BeachFolds(float2 p)
{
    float3 n = BeachRise(p);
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
        float at = 0.24 + 0.17 * k + BeachScallops(q, 13.0 * k + 3.0), away = (above - at) / steep;
        away += 0.035 * (Noise(q * 11.0 + k) - 0.5) + 0.012 * (Noise(q * 47.0) - 0.5);
        float wide = max(0.007, pixel), kept = smoothstep(0.42, 0.62, Noise(q * 0.31 + 41.0 * k)) * smoothstep(0.25, 0.55, Noise(q * 2.7 + 19.0 * k));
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
    BeachBit bit;
    float2 at = q / size, cell = floor(at);
    float r = Hash(cell + salt), turn = (Hash(cell + salt + 5.3) - 0.5) * 2.6;
    float2 way = float2(along.x * cos(turn) - along.y * sin(turn), along.x * sin(turn) + along.y * cos(turn));
    float2 off = (frac(at) - 0.5 - (float2(Hash(cell + salt + 1.7), Hash(cell + salt + 9.1)) - 0.5) * 0.3) * size;
    float lengthways = dot(off, way), long_ = size * (0.14 + 0.2 * Hash(cell + salt + 2.9));
    float sideways = dot(off, float2(-way.y, way.x)) + 0.05 * size * sin(lengthways / size * 9.0 + r * 40.0);
    float thick = size * lerp(0.012, 0.045, Hash(cell + salt + 7.7) * Hash(cell + salt + 3.1)), edge = max(pixel, 0.0006);
    float end = saturate(1.0 - abs(lengthways) / long_), wide = thick * (0.45 + 0.55 * sqrt(end));
    bit.cover = step(1.0 - share, r) * saturate((wide - abs(sideways)) / edge + 0.5) * saturate(thick * 2.0 / edge) * step(0.0, long_ - abs(lengthways));
    bit.rise = float2(-way.y, way.x) * clamp(-sideways / max(wide, 1e-4), -1.0, 1.0);
    bit.cell = cell;
    return bit;
}

BeachBit BeachLump(float2 q, float size, float share, float least, float most, float pixel, float salt)
{
    BeachBit bit;
    float2 at = q / size, cell = floor(at);
    float2 off = frac(at) - 0.5 - (float2(Hash(cell + salt + 1.3), Hash(cell + salt + 8.9)) - 0.5) * (1.0 - 2.0 * most);
    float turn = Hash(cell + salt + 4.1) * 6.2831853, squash = lerp(0.55, 0.95, Hash(cell + salt + 6.7));
    off = float2(off.x * cos(turn) + off.y * sin(turn), (off.y * cos(turn) - off.x * sin(turn)) / squash);
    float round = lerp(least, most, Hash(cell + salt + 2.3)), away = length(off);
    bit.cover = step(1.0 - share, Hash(cell + salt)) * saturate((round - away) * size / max(pixel, 0.0006) + 0.5);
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

void BeachDrop(inout BeachGround g, BeachBit bit, BeachBit cast, half3 colour, float high)
{
    g.color *= 1.0 - 0.5 * cast.cover * (1.0 - bit.cover);
    BeachLay(g, bit, colour, high);
}

half3 WeedColour(float r, float age)
{
    half3 dark = lerp(half3(0.06, 0.04, 0.022), half3(0.13, 0.085, 0.04), saturate(r * 2.2)), pale = lerp(half3(0.2, 0.15, 0.075), half3(0.34, 0.28, 0.17), saturate(r * 2.5 - 1.5));
    return lerp(dark, pale, saturate(step(0.62, r) + 0.45 * age));
}

void BeachWrack(inout BeachGround g, float2 q, float above, float2 fall, float line_, float pixel, float2 toSun, float amount, float age)
{
    float steep = max(length(fall), 0.03);
    float at = line_ - 0.55 * BeachScallops(q, 71.0 + 30.0 * age), away = (above - at) / steep;
    [branch] if (abs(away) > 1.7) return;
    float reach = Noise(q * 0.33 + 9.0 + age * 31.0), heap = Noise(q * 1.3 + 3.0 + age * 17.0), torn = Noise(q * 4.7 + 13.0);
    float left = smoothstep(0.3, 0.6, reach * 0.62 + heap * 0.38), wander = away + 0.5 * (Noise(q * 0.8 + 27.0) - 0.5) + 0.22 * (torn - 0.5);
    float wide = lerp(0.16, 0.6, heap * left), core = exp(-wander * wander / (wide * wide)), strewn = exp(-away * away / 0.55);
    float thick = amount * saturate(core * left * (0.5 + 1.3 * torn)), few = amount * strewn * lerp(0.03, 0.12, reach);
    g.color *= 1.0 - 0.3 * thick * thick;
    float2 along = float2(-fall.y, fall.x) / steep, across = fall / steep;
    float2 frayed = q + 0.03 * (float2(Noise(q * 41.0), Noise(q * 41.0 + 7.0)) - 0.5) + 0.012 * (float2(Noise(q * 130.0), Noise(q * 130.0 + 7.0)) - 0.5);
    BeachBit dust = BeachLump(frayed + 2.3, 0.017, saturate(thick * 1.3 - 0.1), 0.2, 0.42, pixel, 29.0 + age);
    BeachLay(g, dust, WeedColour(Hash(dust.cell + 3.0), age) * 1.2, 0.4);
    BeachBit crumb = BeachLump(frayed + 5.1, 0.034, saturate(thick * 0.95 + few * 0.35), 0.1, 0.32, pixel, 23.0 + age);
    BeachLay(g, crumb, WeedColour(Hash(crumb.cell + 7.0), age), 0.5);
    [unroll] for (int k = 0; k < 4; k++)
    {
        float size = k == 0 ? 0.42 : k == 1 ? 0.24 : k == 2 ? 0.15 : 0.09, share = saturate(k == 0 ? thick * 0.75 + few * 0.7 : thick * 1.05 + few);
        float2 heading = k == 1 ? across : normalize(along + across * (k == 0 ? 0.35 : k == 2 ? -0.9 : 1.6));
        float2 from = lerp(q, frayed, 0.5) + 0.31 * k, castFrom = lerp(q, frayed, 0.5) + 0.31 * k + toSun * 0.011;
        BeachBit strand = BeachStick(from, heading, size, share, pixel, 11.0 * k + age * 57.0), strandCast = BeachStick(castFrom, heading, size, share, max(pixel, 0.005), 11.0 * k + age * 57.0);
        BeachDrop(g, strand, strandCast, WeedColour(Hash(strand.cell + 21.0), age) * lerp(0.75, 1.2, Noise(from * 190.0)), 0.8);
    }
    BeachBit shell = BeachLump(q + 3.7, 0.16, strewn * 0.2 * amount, 0.05, 0.13, pixel, 5.0);
    float kind = Hash(shell.cell + 31.0);
    BeachLay(g, shell, kind < 0.55 ? half3(0.72, 0.68, 0.6) : kind < 0.8 ? half3(0.62, 0.4, 0.32) : half3(0.36, 0.28, 0.22), 0.55);
    BeachBit husk = BeachLump(q + 1.3, 2.3, strewn * 0.16 * amount, 0.032, 0.045, pixel, 17.0);
    BeachBit under = BeachLump(q + 1.3 + toSun * 0.07, 2.3, strewn * 0.16 * amount, 0.032, 0.045, 0.05, 17.0);
    g.color *= 1.0 - 0.6 * under.cover * (1.0 - husk.cover);
    BeachLay(g, husk, lerp(half3(0.09, 0.055, 0.03), half3(0.2, 0.14, 0.085), Noise(q * 95.0)), 1.3);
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

static const float NetsKnee = 6.6, NetsDeep = 4.4, NetsFrom = 0.7, NetsWhole = 1.5;

float BeachNets(float2 q, float deep, float2 toSun, float time, float close)
{
    float2 warped = q + 0.35 * float2(Noise(q * 0.9 + 3.0), Noise(q * 0.9 + 19.0)) + toSun * deep * 0.75;
    float2 at = fmod(warped * close + 62831.853, 6.2831853) - 250.0, i = at;
    float sum = 1.0;
    [unroll] for (int k = 0; k < 4; k++)
    {
        float t = 23.0 + time * EffectTurns(k == 0 ? -1.25 : k == 1 ? -0.42 : k == 2 ? -0.13 : 0.09);
        i = at + float2(cos(t - i.x) + sin(t + i.y), sin(t - i.y) + cos(t + i.x));
        sum += rcp(max(length(at * 0.005 / float2(sin(i.x + t), cos(i.y + t))), 1e-3));
    }
    float bright = abs(1.17 - pow(sum * 0.25, 1.4)), square = bright * bright;
    return min(square * square * bright / 0.268, 5.0);
}

half3 BeachMirror(float3 n, float3 view, float3 toSun, half3 sun)
{
    float3 back = reflect(-view, n);
    back.y = abs(back.y);
    half3 sky = lerp(SampleSH(back), HazeToward(back), exp(-6.0 * back.y));
    float facing = saturate(dot(n, view)), glancing = 0.02 + 0.98 * pow(1.0 - facing, 5.0);
    return sky * glancing + sun * (pow(saturate(dot(n, normalize(toSun + view))), 160.0) * 1.6);
}

float BeachGathered(float2 q, float deep, float2 toSun, float time)
{
    float far = smoothstep(NetsFrom, NetsWhole, deep), nets = 0.0;
    [branch] if (far < 1.0) nets += (1.0 - far) * BeachNets(q, deep, toSun, time, NetsKnee);
    [branch] if (far > 0.0) nets += far * BeachNets(q, deep, toSun, time, NetsDeep);
    return lerp(1.0, nets, 0.62 * saturate(deep * 5.0) * exp(-deep / 7.0));
}

void BeachUnder(inout BeachGround g, float2 q, float deep, float2 fall, float reef, float pixel, float2 toSun, float time)
{
    float2 rise;
    float across = lerp(0.13, 0.34, saturate(deep / 2.5)), waver = 1.7 * Noise(q * 1.1 + 5.0) + 0.7 * Noise(q * 3.3);
    float crest = BeachCrests(-deep, fall, across, waver, pixel, rise), kept = smoothstep(0.12, 0.4, deep) * smoothstep(9.0, 4.0, deep) * lerp(0.45, 1.0, Noise(q * 0.35 + 8.0));
    g.rise += rise * 0.3 * kept;
    g.color *= lerp(1.0, lerp(0.78, 1.1, crest), kept);
    float patch_ = 0.62 * Noise(q * 0.11 + 27.0) + 0.27 * Noise(q * 0.43 + 4.0) + 0.11 * Noise(q * 1.9);
    float grown = smoothstep(0.6, 1.4, deep) * smoothstep(8.0, 5.0, deep);
    float grass = smoothstep(0.575, 0.63, patch_ + 0.05 * (Noise(q * 9.0) - 0.5)) * grown;
    float blades = Noise(float2(dot(q, float2(0.8, 0.6)) * 26.0, dot(q, float2(-0.6, 0.8)) * 7.0 + 0.5 * sin(time * EffectTurns(0.7) + q.x)));
    g.color = lerp(g.color, half3(0.035, 0.065, 0.022) * lerp(0.6, 1.5, blades), grass * 0.88);
    float broken = 0.5 * Noise(q * 0.31 + 2.0) + 0.3 * Noise(q * 1.05 + 14.0) + 0.2 * Noise(q * 3.4);
    float rock = smoothstep(0.0, 0.1, broken - 1.0 + 0.72 * reef + 0.02) * step(0.02, reef);
    float2 at = q / 5.3, cell = floor(at), off = frac(at) - 0.5 - (float2(Hash(cell + 81.0), Hash(cell + 83.0)) - 0.5) * 0.45;
    float stands = step(0.62, Hash(cell + 85.0)) * smoothstep(0.7, 1.3, deep) * smoothstep(8.0, 6.0, deep), round = lerp(0.07, 0.2, Hash(cell + 87.0));
    float lumpy = 0.75 + 0.5 * Noise(q * 2.1 + cell), away = length(off) / (round * lumpy);
    float2 cast = off + toSun * round * 0.75;
    g.color *= 1.0 - 0.55 * stands * smoothstep(1.15, 0.6, length(cast) / (round * lumpy));
    float head = stands * smoothstep(1.04, 0.94, away), coral = max(head, rock);
    [branch] if (coral > 0.0)
    {
        float3 knob = BeachRise(q * 6.3), fine = BeachRise(q * 19.0);
        float hue = Hash(cell + 89.0 + (head > rock ? 0.0 : floor(q * 0.4)));
        half3 own = lerp(half3(0.16, 0.11, 0.05), half3(0.12, 0.13, 0.05), smoothstep(0.3, 0.6, hue));
        own = lerp(own, half3(0.2, 0.1, 0.11), smoothstep(0.75, 0.9, hue)) * (0.45 + 0.9 * knob.x) * (0.75 + 0.5 * fine.x);
        float2 dome = head > rock ? -off / max(round, 0.01) * 0.9 : 0.0;
        g.color = lerp(g.color, own, coral);
        g.rise = lerp(g.rise, dome * -1.0 - (knob.yz * 0.5 * BeachSeen(0.16, pixel) + fine.yz * 0.25 * BeachSeen(0.053, pixel)), coral);
    }
}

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
        float3 large = BeachRise(q / 0.95), hand = BeachFolds(q / 0.42 + 9.0), finger = BeachFolds(q / 0.17 + 21.0), grit = BeachRise(q / 0.045);
        float2 trodden = large.yz * 0.07 * BeachSeen(0.95, pixel) + hand.yz * 0.13 * BeachSeen(0.42, pixel) + finger.yz * 0.1 * BeachSeen(0.17, pixel) + grit.yz * 0.07 * BeachSeen(0.045, pixel);
        float hollow = lerp(0.5, large.x, BeachSeen(0.95, pixel)) * 0.35 + lerp(0.5, hand.x, BeachSeen(0.42, pixel)) * 0.4 + lerp(0.5, finger.x, BeachSeen(0.17, pixel)) * 0.25;
        g.color *= lerp(1.0, lerp(0.82, 1.06, smoothstep(0.2, 0.75, hollow)), dry);
        float blown = smoothstep(0.5, 0.75, Noise(q * 0.16 + 33.0)) * smoothstep(0.15, 0.6, above - line_);
        float turn = 6.2831853 * (dot(q, float2(0.92, 0.39)) / 0.1 + 2.6 * Noise(q * 1.3) + 1.1 * Noise(q * 4.1)), seen = BeachSeen(0.1, pixel) * blown;
        g.rise += dry * (trodden * lerp(1.0, 0.35, blown) + float2(0.92, 0.39) * cos(turn) * 0.24 * seen);
        g.color *= lerp(1.0, 1.06 + 0.07 * sin(turn) * seen, dry);
    }
    float damp = firm * (1.0 - wet);
    g.color = lerp(g.color, soaked, damp * (0.34 * smoothstep(line_ + 0.05, line_ - 0.3, above) + 0.4 * smoothstep(0.42, 0.05, above + 0.12 * (middle - 0.5))));
    g.color = lerp(g.color, drenched, wet);
    float beads, marks = BeachMarks(q, above, fall, pixel, beads) * firm * smoothstep(0.75, 0.45, wet);
    g.color = lerp(g.color, lerp(half3(0.62, 0.57, 0.48), half3(0.5, 0.48, 0.42), black), marks * lerp(0.55, 0.8, black));
    g.color *= 1.0 - 0.1 * beads * firm;
    float low = smoothstep(0.17, 0.08, steep) * firm, bar = above - 0.2 - 0.05 * (Noise(q * 0.12 + 50.0) - 0.5);
    float pool = low * smoothstep(0.5, 0.62, Noise(q * 0.075 + 60.0)) * smoothstep(0.045, 0.025, abs(bar) + 0.02 * Noise(q * 0.9 + 70.0));
    float2 ribs;
    float crest = BeachCrests(above, fall, 0.11, 1.4 * Noise(q * 1.6 + 5.0) + 0.5 * Noise(q * 5.0), pixel, ribs);
    float ribbed = low * smoothstep(0.55, 0.3, above) * smoothstep(0.4, 0.6, Noise(q * 0.4 + 12.0));
    g.rise += ribs * 0.22 * ribbed;
    g.color *= lerp(1.0, lerp(0.86, 1.05, crest), ribbed);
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
    g.film *= 0.6 + 0.4 * smoothstep(0.3, 0.7, 0.6 * middle + 0.4 * Noise(q * 2.7));
    g.color *= 1.0 - 0.42 * saturate(-pressed / 0.016) + 0.1 * saturate(pressed / 0.006);
    return g;
}

#endif
