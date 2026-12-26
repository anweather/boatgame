// What lies on the ground near the eye (#1709, -ground-underfoot, GROUND_UNDERFOOT): the sizes between two centimetres and a metre, from one set of sums (FloorSums, four noises, two of them
// only where a pixel can show them) that give a height, and out of the height all the rest: which stuff shows (earth in the hollows, litter where it gathers, moss on what is raised, stones
// through), the turned normal, the shade in the cracks, and where one ground gives over to the next (FloorEdge). What an island's floor is made of comes as numbers (UnderfootFloor.cs); where
// comes from what the ground already knows: its slope, the crowns' shade, the ways, the shore, the rain. No texture is read, and past FloorTo metres nothing of it is worked out. A layer of
// strands or leaves too fine for the pixel gives way to its own mean cover and colour (StrandsCover, NeedlesCover: summed over many cells of FloorStrands), as a picture's smaller copies do.
#ifndef BOAT_UNDERFOOT
#define BOAT_UNDERFOOT

static const float FloorFrom = 27.0, FloorTo = 42.0, StrandTells = 0.5, StrandsCover = 0.072, NeedlesCover = 0.057;

struct FloorSums
{
    float3 broad, middle, clump, grit;
    float high, fade, pixel;
    float2 lean;
};

struct FloorGiven
{
    float4 strewn, open;
    half3 litter, pale, green, earth, rock;
    float crown, trunk;
};

struct FloorHere
{
    half3 color;
    float2 lean;
    float gloss;
};

float FloorNear(float away)
{
    return 1.0 - smoothstep(FloorFrom, FloorTo, away);
}

FloorSums FloorSummed(float2 q, float pixel, float away)
{
    FloorSums s;
    s.fade = FloorNear(away);
    s.pixel = pixel;
    s.broad = TroddenNoise(q * 1.15 + 7.0);
    s.middle = TroddenNoise(TroddenTurned(q, float2(0.8, 0.6)) * 3.7 + 29.0);
    s.middle.yz = TroddenTurned(s.middle.yz, float2(0.8, -0.6));
    s.clump = s.grit = float3(0.5, 0.0, 0.0);
    float seenClump = TroddenSeen(0.12, pixel), seenGrit = TroddenSeen(0.03, pixel);
    [branch] if (seenClump > 0.0) s.clump = lerp(s.clump, TroddenNoise(q * 11.3 + 3.0), seenClump);
    [branch] if (seenGrit > 0.0) s.grit = lerp(s.grit, TroddenNoise(TroddenTurned(q, float2(0.936, 0.352)) * 47.0 + 13.0), seenGrit);
    s.high = saturate(0.5 + (s.broad.x - 0.5) * 0.45 + (s.middle.x - 0.5) * 0.6 + (s.clump.x - 0.5) * 0.4 + (s.grit.x - 0.5) * 0.16);
    s.lean = -(s.broad.yz * 0.06 + s.middle.yz * 0.13 + s.clump.yz * 0.16 + s.grit.yz * 0.13);
    return s;
}

float FloorCrown(Texture2D shade, float2 at, float4 rect, float here)
{
    static const float round = 3.4;
    float beside = SAMPLE_TEXTURE2D_LOD(shade, sampler_LinearClamp, (at + float2(round, 1.0) - rect.xy) * rect.zw,
        0).g + SAMPLE_TEXTURE2D_LOD(shade, sampler_LinearClamp, (at + float2(-round, -1.0) - rect.xy) * rect.zw, 0).g
        + SAMPLE_TEXTURE2D_LOD(shade, sampler_LinearClamp, (at + float2(-1.0, round) - rect.xy) * rect.zw,
            0).g + SAMPLE_TEXTURE2D_LOD(shade, sampler_LinearClamp, (at + float2(1.0, -round) - rect.xy) * rect.zw, 0).g;
    return max(here, 0.4 * beside);
}

float FloorCovered(float crown, float4 strewn)
{
    return smoothstep(0.02, 0.13, crown) * saturate(max(strewn.x, 0.9 * strewn.y));
}

float FloorTufts(float2 q, float size, float salt, float share, float pixel)
{
    float2 p = TroddenTurned(q, float2(cos(salt), sin(salt))) / size + salt * 3.0, cell = floor(p);
    float roll = TroddenHash(cell + 5.3), big = 0.24 + 0.24 * TroddenHash(cell + 8.8);
    float2 off = frac(p) - 0.5 - (float2(TroddenHash(cell + 1.3), TroddenHash(cell + 5.9)) - 0.5) * (1.0 - 2.0 * big);
    float around = atan2(off.y, off.x) * 4.7746 + roll * 20.0, blade = abs(frac(around) - 0.5) * 2.0;
    float reach = big * (0.5 + 0.5 * TroddenHash(cell + floor(around) * 1.7)) * (1.0 - 0.42 * blade * blade);
    return saturate((reach - length(off)) * size / max(pixel, 0.004) + 0.5) * step(roll, share);
}

float FloorEdge(float2 q, float share, FloorSums s)
{
    float whole = smoothstep(0.5, 0.57, share + (s.middle.x - 0.5) * 0.25 + (s.clump.x - 0.5) * 0.2 + (s.grit.x - 0.5) * 0.1), thin = saturate(share * 1.5);
    float seen = TroddenSeen(0.2, s.pixel) * step(0.001, s.fade), tufts = 0.0;
    [branch] if (seen > 0.0)
        tufts = max(FloorTufts(q, 0.19, 0.7, thin, s.pixel), max(FloorTufts(q + 0.37, 0.13, 2.1, thin, s.pixel), FloorTufts(q + 0.71, 0.27, 4.0, thin * thin, s.pixel)));
    return lerp(share, max(whole, lerp(thin * thin, tufts * (0.55 + 0.6 * s.grit.x), seen)), s.fade);
}

float FloorGives(float share, FloorSums s)
{
    return smoothstep(0.36, 0.64, share + (s.high - 0.5) * 1.1 * saturate(6.0 * share * (1.0 - share)));
}

float FloorStrands(float2 q, float size, float many, float body, float salt, float share, float pixel, out float tone, out float2 lean)
{
    float2 p = TroddenTurned(q, float2(cos(salt), sin(salt))) / size + salt * 7.0, cell = floor(p), off = frac(p) - 0.5;
    float turn = 6.2832 * TroddenHash(cell + 8.2), bow = TroddenHash(cell + 1.7) - 0.5;
    float2 way = float2(cos(turn), sin(turn));
    float along = dot(off, way), across = (dot(off, float2(-way.y, way.x)) + 1.6 * bow * along * along) * (1.0 + 2.6 * (frac(bow * 7.7) - 0.5) * along);
    float row = floor(across * many), on = frac(across * many) - 0.5;
    tone = TroddenHash(cell * 3.0 + float2(row, salt));
    float lng = 0.07 + 0.24 * frac(tone * 7.31), mid = (frac(tone * 13.7) - 0.5) * (0.6 - 1.7 * lng), soft = pixel * many / size;
    float lined = saturate((body * 0.5 - abs(on)) / max(soft, 0.12) + 0.5), ends = saturate((lng - abs(along - mid)) * size / max(pixel, 0.004) + 0.5);
    float held = step(abs(across), 0.34) * step(TroddenHash(cell + 4.4), share);
    lean = TroddenTurned(float2(-way.y, way.x), float2(cos(salt), -sin(salt))) * (on * 1.6);
    return held * ends * lerp(lined, body, saturate(soft * 1.4 - 0.4));
}

float4 FloorLeaf(float2 q, float size, float salt, float share, float ragged, float pixel, out float tone, out float vein)
{
    float2 p = TroddenTurned(q, float2(cos(salt), sin(salt))) / size + salt * 5.0, cell = floor(p);
    tone = TroddenHash(cell + 2.9);
    float turn = 6.2832 * TroddenHash(cell + 6.6), big = 0.33 + 0.12 * frac(tone * 5.7);
    float2 way = float2(cos(turn), sin(turn)), off = frac(p) - 0.5 - (float2(TroddenHash(cell + 1.3), TroddenHash(cell + 5.9)) - 0.5) * (0.92 - 2.0 * big);
    float2 on = TroddenTurned(off, way) / big;
    on.y += 0.22 * (frac(tone * 11.3) - 0.5) * on.x * on.x + ragged * 0.12;
    float girth = (0.36 + 0.2 * frac(tone * 17.1)) * (1.0 - on.x * on.x) * (1.0 + 0.35 * on.x), from = abs(on.y) - girth, soft = max(pixel / (size * big), 0.03);
    float there = step(TroddenHash(cell + 9.4), share) * step(abs(on.x), 1.0), cover = there * saturate(0.5 - from / soft), shade = there * saturate(1.0 - from * 4.0) * (1.0 - cover);
    vein = saturate(1.0 - (abs(on.y) - 0.012) / max(soft, 0.03)) * cover;
    float curl = clamp(on.y / max(girth, 0.05), -1.0, 1.0) * (0.25 + 0.55 * frac(tone * 23.0)), dips = on.x * 0.35 * (frac(tone * 31.0) - 0.35);
    float2 lean = TroddenTurned(TroddenTurned(float2(dips, curl), float2(way.x, -way.y)), float2(cos(salt), -sin(salt)));
    return float4(cover, shade, lean * cover);
}

float FloorRoot(float2 q, float amount, float pixel, out float2 lean)
{
    float3 a = TroddenNoise(q * 0.62 + 91.0);
    float2 bent = q + (TroddenNoise(q * 1.9 + 33.0).yz) * 0.09;
    a = TroddenNoise(bent * 0.62 + 91.0);
    float steep = max(length(a.yz) * 0.62, 0.12), from = (a.x - 0.5) / steep, wide = (0.022 + 0.045 * amount) * smoothstep(0.35, 0.7, TroddenNoise(q * 0.8 + 57.0).x + 0.35 * amount);
    float across = clamp(from / max(wide, 1e-3), -1.0, 1.0);
    lean = a.yz * (0.62 / steep) * across * 1.3 * step(abs(across), 0.999);
    return step(0.004, wide) * saturate((wide - abs(from)) / max(pixel, 0.006) + 0.5);
}

void FloorStones(inout FloorHere here, float2 q, FloorSums s, half3 rock, half3 dust, float few, float many)
{
    float tint, tintSmall;
    float4 stones = TroddenPebbles(q, 0.27, 11.0, few, s.pixel, tint), crumbs = TroddenPebbles(q, 0.07, 43.0, many, s.pixel, tintSmall);
    half3 grain = 0.8 + 0.4 * s.grit.x;
    here.color *= 1.0 - 0.32 * stones.y * (1.0 - stones.x);
    here.color *= 1.0 - 0.24 * crumbs.y * (1.0 - crumbs.x);
    here.color = lerp(here.color, lerp(dust, rock, 0.35 + 0.5 * tintSmall) * (0.62 + 0.6 * tintSmall) * grain, crumbs.x * 0.9);
    here.color = lerp(here.color, lerp(rock * lerp(0.6, 1.25, tint), dust, lerp(0.75, 0.15, smoothstep(0.95, 0.5, length(stones.zw)))) * grain, stones.x);
    here.lean = lerp(here.lean, stones.zw * 1.3 + s.clump.yz * 0.1, stones.x);
    here.lean = lerp(here.lean, crumbs.zw * 0.7, crumbs.x);
}

FloorHere FloorGrown(float2 q, half3 today, float leafy, FloorSums s, FloorGiven g)
{
    FloorHere here;
    here.gloss = 0.0;
    float under = smoothstep(0.02, 0.13, g.crown + (s.broad.x - 0.5) * 0.08), litterMost = saturate(max(g.strewn.x, g.strewn.y));
    float litter = FloorGives(saturate(under * litterMost * 1.15), s), hollow = 1.0 - s.high;
    half3 soil = lerp(g.earth, today, 0.3) * (0.82 + 0.45 * s.high + 0.35 * (s.grit.x - 0.5));
    soil *= max(1.0, 0.62 * dot(today, half3(0.3, 0.59, 0.11)) / max(dot(soil, half3(0.3, 0.59, 0.11)), 0.004));
    float dug = (s.middle.x - 0.5) * 0.6 + (s.clump.x - 0.5) * 0.5 + (s.broad.x - 0.5) * 0.35 + 0.5,
        fine = (s.clump.x - 0.5) * 0.75 + (s.middle.x - 0.5) * 0.25 + (s.grit.x - 0.5) * 0.3 + 0.5, bare = smoothstep(0.34, 0.27, lerp(dug, fine, leafy)) * lerp(0.85, 0.5, leafy);
    half3 low = lerp(today * lerp(0.66, 1.16, s.high), soil, lerp(0.75, 0.0, leafy));
    here.color = lerp(low, soil, bare);
    here.lean = s.lean;

    float moss = g.strewn.z * smoothstep(0.5, 0.66, s.high + 0.18 * under + (s.broad.x - 0.5) * 0.3) * lerp(0.35 + 0.65 * under, 1.0, 1.0 - leafy);
    half3 cushion = g.green * (0.6 + 0.75 * s.grit.x) * (0.75 + 0.5 * s.clump.x);
    here.color = lerp(here.color, cushion, moss * 0.9);

    [branch] if (g.strewn.w * under > 0.02)
    {
        float2 rope;
        float root = FloorRoot(q, g.strewn.w * saturate(under + 2.0 * g.trunk), s.pixel, rope) * smoothstep(0.5, 0.9, under);
        half3 bark = lerp(g.earth, g.pale, 0.3) * (0.7 + 0.5 * s.clump.x) * (0.85 + 0.3 * s.grit.x);
        here.color = lerp(here.color, lerp(bark, cushion, 0.6 * g.strewn.z * smoothstep(0.5, 0.75, s.clump.x)), root);
        here.lean = lerp(here.lean, rope + s.lean * 0.3, root);
        litter *= 1.0 - 0.7 * root;
    }
    float tone, vein;
    float2 lean;
    float turf = leafy * (1.0 - 0.85 * litter) * (1.0 - bare) * (1.0 - moss);
    [branch] if (turf > 0.02)
    {
        half3 blade = today * half3(1.18, 1.15, 0.95);
        half3 blades = lerp(blade * 0.955, g.pale * 0.8, 0.112);
        [unroll] for (int k = 0; k < 3; k++)
        {
            float size = 0.15 - 0.022 * k, one = TroddenSeen(size * StrandTells, s.pixel), on = StrandsCover * 0.85 * turf;
            half3 c = blades;
            lean = float2(0.0, 0.0);
            [branch] if (one > 0.0)
            {
                float2 leans;
                float drawn = FloorStrands(q + k * 0.137, size, 9.0, 0.4, 0.9 + 1.9 * k, 0.85, s.pixel, tone, leans) * step(0.3, frac(tone * 27.0)) * turf;
                c = lerp(c, lerp(blade * (0.68 + 0.55 * tone), g.pale * (0.55 + 0.5 * tone), step(0.86, frac(tone * 9.7)) * 0.8), one);
                on = lerp(on, drawn, one);
                lean = leans * one;
            }
            here.color = lerp(here.color * (1.0 - 0.12 * on), c, on * 0.85);
            here.lean = lerp(here.lean, lean + s.lean, on);
        }
    }
    float gathers = saturate(litter * (0.72 + 0.9 * hollow) - 0.35 * moss);
    [branch] if (g.strewn.x * litter > 0.02)
    {
        half3 duff = g.litter * (0.34 + 0.5 * s.high) * (0.8 + 0.4 * s.clump.x);
        here.color = lerp(here.color, duff, saturate(gathers * 1.5));
        [unroll] for (int k = 0; k < 5; k++)
        {
            float size = 0.17 - 0.023 * k, one = TroddenSeen(size * StrandTells, s.pixel), on = NeedlesCover * 0.95 * gathers;
            half3 c = lerp(g.litter, g.pale, 0.34) * (0.75 + 0.11 * k);
            lean = float2(0.0, 0.0);
            [branch] if (one > 0.0)
            {
                float2 leans;
                float drawn = FloorStrands(q + k * 0.0713, size, 14.0 - k, 0.34, 0.5 + 1.3 * k, gathers * 0.95, s.pixel, tone, leans) * step(0.35, frac(tone * 27.0));
                c = lerp(c, lerp(g.litter, g.pale, tone * tone) * (0.6 + 0.11 * k + 0.3 * frac(tone * 5.3)), one);
                on = lerp(on, drawn, one);
                lean = leans * one;
            }
            here.color = lerp(here.color * (1.0 - 0.2 * on), c, on * 0.92);
            here.lean = lerp(here.lean, lean + s.lean * 0.8, on);
        }
    }
    [branch] if (g.strewn.y * litter > 0.02)
    {
        half3 rot = lerp(g.earth, g.litter, 0.45) * (0.42 + 0.5 * s.high) * (0.75 + 0.5 * s.grit.x);
        here.color = lerp(here.color, rot, saturate(gathers * 1.6));
        [unroll] for (int k = 0; k < 4; k++)
        {
            float size = 0.25 - 0.05 * k, one = TroddenSeen(size, s.pixel), many = gathers * (0.55 + 0.12 * k) * lerp(0.6, 1.25, smoothstep(0.3, 0.6, s.broad.x)), blurred = s.pixel / size;
            float4 leaf = float4(min(0.172 + 0.1 * blurred, 0.33), lerp(0.076, 0.12, saturate(blurred)), 0.0, 0.0) * saturate(many);
            half3 c = lerp(lerp(g.litter * 0.62, 0.5 * (g.litter + g.pale), saturate(0.25 + 0.25 * k)) * 0.93, g.green * 1.2, 0.07);
            [branch] if (one > 0.0)
            {
                float4 drawn = FloorLeaf(q + k * 0.0917, size, 0.4 + 1.5 * k, many, (s.clump.x - 0.5) * 2.0, s.pixel, tone, vein);
                half3 its = lerp(g.litter * 0.62, lerp(g.litter, g.pale, frac(tone * 19.0)), saturate(0.25 + 0.25 * k)) * (0.68 + 0.5 * tone);
                its = lerp(its, g.green * 1.2, step(0.93, frac(tone * 41.0))) * (1.0 - 0.25 * vein);
                c = lerp(c, its, one);
                leaf = lerp(leaf, drawn, one);
            }
            c *= 0.88 + 0.24 * s.clump.x;
            here.color *= 1.0 - 0.5 * leaf.y;
            here.color = lerp(here.color, c, leaf.x);
            here.lean = lerp(here.lean, leaf.zw + s.lean * 0.35, leaf.x);
            here.gloss = max(here.gloss, leaf.x * 0.12);
        }
    }
    float open = (1.0 - litter) * (1.0 - 0.8 * leafy);
    FloorStones(here, q, s, g.rock, g.earth, g.open.x * (0.02 + 0.12 * open), g.open.x * (0.05 + 0.3 * open) + 0.08 * open);
    here.color *= lerp(0.66, 1.1, smoothstep(0.22, 0.6, 0.5 + (s.middle.x - 0.5) * 0.7 + (s.clump.x - 0.5) * 0.6 + (s.grit.x - 0.5) * 0.2));
    return here;
}

FloorHere FloorTrodden(float2 q, half3 today, float side, FloorSums s, FloorGiven g)
{
    FloorHere here;
    float packed = 1.0 - smoothstep(0.35, 0.85, side + (s.middle.x - 0.5) * 0.4);
    here.color = today * lerp(0.7 + 0.6 * s.high, 0.9 + 0.2 * s.broad.x, packed) * (1.0 + (s.grit.x - 0.5) * lerp(0.4, 0.22, packed));
    here.color = lerp(here.color, g.earth * (0.75 + 0.5 * s.high), smoothstep(0.42, 0.3, s.high) * (1.0 - packed) * 0.55);
    here.lean = s.lean * lerp(1.0, 0.35, packed);
    here.gloss = 0.05 * packed;
    float kicked = smoothstep(0.45, 0.8, side);
    FloorStones(here, q, s, g.rock, today, 0.015 + 0.13 * kicked * (0.4 + g.open.x), 0.07 + 0.42 * kicked);
    float under = smoothstep(0.02, 0.13, g.crown), strewn = (0.05 + 0.6 * under) * lerp(0.12, 1.0, smoothstep(0.4, 1.0, side)) * smoothstep(0.65, 0.35, s.high - 0.2 * side);
    float tone, vein;
    float2 lean;
    [branch] if (strewn > 0.01)
    {
        [unroll] for (int k = 0; k < 2; k++)
        {
            float on = FloorStrands(q + k * 0.0713, 0.13, lerp(6.0, 14.0, g.strewn.x), 0.3, 0.7 + 1.3 * k, strewn, s.pixel, tone, lean) * step(lerp(0.6, 0.2, g.strewn.x), frac(tone * 29.0));
            here.color = lerp(here.color, lerp(g.litter, g.pale, tone) * 0.9, on * 0.9);
            float4 leaf = FloorLeaf(q + 0.31 + k * 0.0917, 0.17 - 0.03 * k, 0.9 + 1.5 * k, strewn * g.strewn.y * 0.7, (s.clump.x - 0.5) * 2.0, s.pixel, tone, vein);
            here.color *= 1.0 - 0.4 * leaf.y;
            here.color = lerp(here.color, lerp(g.litter, g.pale, frac(tone * 19.0)) * (0.7 + 0.5 * tone) * (1.0 - 0.25 * vein), leaf.x);
            here.lean = lerp(here.lean, leaf.zw, leaf.x);
        }
    }
    return here;
}

FloorHere FloorMud(float2 q, half3 today, float above, FloorSums s, FloorGiven g)
{
    FloorHere here;
    float low = smoothstep(1.7, 0.5, above), skin = smoothstep(0.5, 0.36, s.high * 0.65 + s.broad.x * 0.35 - 0.12 * low);
    half3 mud = lerp(today, g.earth, 0.55);
    here.color = mud * lerp(0.62, 1.12, s.high) * (1.0 + (s.grit.x - 0.5) * 0.45);
    here.lean = -(s.broad.yz * 0.06 + s.middle.yz * 0.13 + s.clump.yz * 0.08);
    float tone, vein, tint, tintSmall;
    [unroll] for (int k = 0; k < 2; k++)
    {
        float4 leaf = FloorLeaf(q + 0.17 + k * 0.29, 0.2 - 0.05 * k, 0.3 + 1.1 * k, 0.05 + 0.5 * smoothstep(0.02,
            0.13, g.crown) * smoothstep(0.35, 0.7, s.broad.x), (s.clump.x - 0.5) * 2.0, s.pixel, tone, vein);
        here.color *= 1.0 - 0.4 * leaf.y;
        here.color = lerp(here.color, lerp(g.litter, g.pale, frac(tone * 19.0)) * (0.6 + 0.5 * tone) * (1.0 - 0.25 * vein), leaf.x);
        here.lean = lerp(here.lean, leaf.zw, leaf.x);
        skin *= 1.0 - leaf.x;
    }
    float4 cast4 = TroddenPebbles(q, 0.34, 71.0, 0.18 * low * smoothstep(0.35, 0.6, s.broad.x), s.pixel, tint);
    float4 balls = TroddenPebbles(q, 0.05, 23.0, 0.5 * cast4.y + 0.05, s.pixel, tintSmall);
    here.color = lerp(here.color, mud * (0.7 + 0.5 * tintSmall), balls.x * 0.9);
    here.lean = lerp(here.lean, balls.zw * 0.9, balls.x);
    float hole = cast4.x * smoothstep(0.72, 0.2, length(cast4.zw));
    here.color = lerp(here.color * (1.0 + 0.22 * cast4.x), half3(0.018, 0.015, 0.012), hole);
    here.lean = lerp(here.lean, -cast4.zw * 1.3, cast4.x * (1.0 - hole));
    skin *= (1.0 - cast4.x) * (1.0 - 0.6 * balls.x);
    here.color *= lerp(1.0, 0.6, skin);
    here.lean *= 1.0 - 0.93 * skin;
    here.gloss = lerp(0.1 + 0.08 * low, 0.8, skin) * (1.0 - hole);
    return here;
}

float FloorCapsule(float2 p, float2 a, float2 b, float thick, out float2 off)
{
    float2 along = b - a;
    float t = saturate(dot(p - a, along) / dot(along, along));
    off = (p - a - along * t) / (thick * (1.0 - 0.35 * t));
    return length(off);
}

float4 FloorBranch(float2 q, float size, float salt, float share, float pixel, out float tone)
{
    float2 p = TroddenTurned(q, float2(cos(salt), sin(salt))) / size + salt * 5.0, cell = floor(p);
    tone = TroddenHash(cell + 2.9);
    float turn = 6.2832 * TroddenHash(cell + 6.6), thick = 0.05 + 0.035 * frac(tone * 7.7), fork = (0.5 + 0.5 * frac(tone * 13.1)) * (frac(tone * 5.3) < 0.5 ? -1.0 : 1.0);
    float2 way = float2(cos(turn), sin(turn)), other = float2(cos(turn + fork), sin(turn + fork)), off = frac(p) - 0.5, near, second, foot = -way * (0.2 + 0.16 * frac(tone * 3.1));
    float from = FloorCapsule(off, foot, way * 0.36, thick, near), too = FloorCapsule(off, way * 0.02, way * 0.02 + other * (0.12 + 0.2 * frac(tone * 23.0)), thick * 0.85, second);
    near = too < from ? second : near;
    from = min(from, too) * (1.0 + 0.07 * sin(dot(off, way) * (38.0 + 30.0 * frac(tone * 3.9)) + tone * 40.0) + 0.09 * sin(dot(off, other) * 23.0 + tone * 90.0));
    float there = step(TroddenHash(cell + 9.4), share), soft = max(pixel / (size * thick), 0.12), cover = there * saturate((1.0 - from) / soft + 0.5),
        shade = there * saturate(2.1 - from) * (1.0 - cover);
    return float4(cover, shade, TroddenTurned(near * cover, float2(cos(salt), -sin(salt))));
}

float4 FloorShard(float2 q, float size, float salt, float share, float pixel, out float tone)
{
    float2 p = TroddenTurned(q, float2(cos(salt), sin(salt))) / size + salt * 3.0, cell = floor(p);
    tone = TroddenHash(cell + 4.7);
    float turn = 6.2832 * TroddenHash(cell + 1.9), big = 0.2 + 0.16 * frac(tone * 9.1), edge = -1.0;
    float2 off = (frac(p) - 0.5 - (float2(TroddenHash(cell + 1.3), TroddenHash(cell + 5.9)) - 0.5) * (1.0 - 2.4 * big)) / big;
    [unroll] for (int k = 0; k < 5; k++)
    {
        float a = turn + k * 1.2566 + 0.7 * (frac(tone * (17.0 + 6.0 * k)) - 0.5);
        edge = max(edge, dot(off, float2(cos(a), sin(a))) / (0.45 + 0.5 * frac(tone * (31.0 + 4.0 * k))));
    }
    float there = step(TroddenHash(cell + 9.4), share), soft = max(pixel / (size * big), 0.02), cover = there * saturate((1.0 - edge) / soft + 0.5),
        shade = there * saturate(4.6 - 3.6 * edge) * (1.0 - cover);
    float tilt = 6.2832 * frac(tone * 51.0);
    float2 lean = float2(cos(tilt), sin(tilt)) * (0.25 + 0.5 * frac(tone * 71.0));
    return float4(cover, shade, TroddenTurned(lean * cover, float2(cos(salt), -sin(salt))));
}

FloorHere FloorReef(float2 q, half3 today, half3 sand, FloorSums s, FloorGiven g)
{
    FloorHere here;
    here.gloss = 0.0;
    float gap = smoothstep(0.56, 0.4, s.high * 0.55 + s.broad.x * 0.45), tone, tint;
    half lum = dot(today, half3(0.3, 0.59, 0.11));
    half3 bleached = lerp(half3(lum, lum, lum), today, 0.7) * half3(1.05, 1.0, 0.94);
    half3 crust = bleached * (0.5 + 0.62 * s.high) * (0.72 + 0.56 * s.grit.x);
    crust *= lerp(half3(1.0, 1.0, 1.0), half3(0.66, 0.66, 0.64), smoothstep(0.52, 0.8, s.clump.x * 0.5 + s.middle.x * 0.5));
    here.color = lerp(crust, sand * (0.8 + 0.16 * s.grit.x + 0.08 * s.broad.x), gap);
    here.lean = s.lean * lerp(1.7, 0.45, gap);
    [unroll] for (int k = 0; k < 2; k++)
    {
        float4 pit = TroddenPebbles(q + 0.31 * k, 0.15 - 0.07 * k, 61.0 + 17.0 * k, 0.75 * (1.0 - gap), s.pixel, tint);
        float deep = pit.x * smoothstep(1.0, 0.45, length(pit.zw));
        here.color *= 1.0 - 0.72 * deep;
        here.color *= 1.0 + 0.16 * pit.y * (1.0 - pit.x);
        here.lean = lerp(here.lean, -pit.zw * 1.2, pit.x * 0.8);
    }
    float heaps = smoothstep(0.32, 0.62, s.broad.x + 0.25 * (s.middle.x - 0.5));
    [unroll] for (int j = 0; j < 3; j++)
    {
        float4 shard = FloorShard(q + 0.19 * j, 0.22 - 0.055 * j, 0.8 + 1.3 * j, (0.16 + 0.12 * j) + 0.42 * heaps, s.pixel, tone);
        half3 c = lerp(g.pale, bleached, frac(tone * 3.3)) * (0.55 + 0.42 * tone) * (0.8 + 0.4 * s.grit.x);
        here.color *= 1.0 - 0.45 * shard.y;
        c *= 0.78 + 0.44 * smoothstep(0.35, 0.65, s.clump.x) * (0.6 + 0.8 * s.grit.x);
        here.color = lerp(here.color, c, shard.x);
        here.lean = lerp(here.lean, shard.zw + s.grit.yz * 0.25 + s.clump.yz * 0.1, shard.x);
    }
    [unroll] for (int i = 0; i < 4; i++)
    {
        float4 branch = FloorBranch(q + 0.23 * i, 0.27 - 0.045 * i, 0.4 + 1.1 * i, 0.12 + 0.66 * heaps, s.pixel, tone);
        half3 c = lerp(g.pale * 1.04, lerp(g.litter, half3(0.62, 0.44, 0.39), frac(tone * 5.0)), step(0.8, frac(tone * 3.7)) * 0.75) * (0.68 + 0.34 * frac(tone * 11.0)) * (0.84 + 0.32 * s.grit.x);
        here.color *= 1.0 - 0.55 * branch.y;
        here.color = lerp(here.color, c, branch.x);
        here.lean = lerp(here.lean, branch.zw * 1.25, branch.x);
    }
    return here;
}

FloorHere FloorRubble(float2 q, half3 today, FloorSums s, FloorGiven g)
{
    FloorHere here;
    here.color = today * lerp(0.72, 1.06, s.high) * (1.0 + (s.grit.x - 0.5) * 0.5);
    here.lean = s.lean * 1.1;
    here.gloss = 0.0;
    float heaps = smoothstep(0.35, 0.65, s.broad.x), tone;
    float2 lean;
    FloorStones(here, q, s, lerp(g.rock, g.pale, 0.6), today, 0.2 * heaps, 0.12 + 0.55 * heaps);
    [unroll] for (int k = 0; k < 3; k++)
    {
        float on = FloorStrands(q + k * 0.093, 0.17 - 0.035 * k, 4.0, 0.36, 0.6 + 1.2 * k, 0.15 + 0.7 * heaps, s.pixel, tone, lean) * step(0.45, frac(tone * 37.0)) * saturate(2.0 * g.open.z - 1.0);
        half3 c = lerp(g.pale, g.litter, step(0.8, frac(tone * 3.7)) * 0.7) * (0.7 + 0.4 * tone) * (0.85 + 0.3 * s.grit.x);
        here.color = lerp(here.color, c, on);
        here.lean = lerp(here.lean, lean * 1.3, on);
    }
    return here;
}

void FloorRained(FloorSums s, float4 rain, float upright, float leafy, float share, inout half3 color, inout float2 lean, inout float gloss)
{
    [branch] if (rain.x * share <= 0.0) return;
    float dug = (s.middle.x - 0.5) * 0.5 + (s.broad.x - 0.5) * 0.8 + 0.5, soaked = saturate(rain.x * 1.3 - rain.z * saturate(0.3 + 1.4 * (s.high - 0.3)));
    float stands = smoothstep(0.36, 0.33, dug) * rain.y * smoothstep(0.95, 0.985, upright) * (1.0 - 0.85 * leafy);
    color *= lerp(1.0, lerp(0.6, 0.78, leafy), soaked * share);
    color *= lerp(1.0, 0.55, stands * share);
    lean *= 1.0 - 0.95 * stands * share;
    gloss = max(gloss, lerp(0.22 * soaked * (1.0 - 0.6 * leafy), 0.95, stands) * share);
}

float FloorTown(float2 q, float grass, float upright, float away, float pixel, inout half3 color, inout float3 normal)
{
    [branch] if (away >= FloorTo || upright < 0.6) return 0.0;
    FloorSums s = FloorSummed(q, pixel, away);
    half lum = dot(color, half3(0.3, 0.59, 0.11));
    half3 dull = lerp(half3(lum, lum, lum), color, 0.45);
    FloorGiven g;
    g.strewn = float4(0.35, 0.5, 0.25, 0.0);
    g.open = float4(0.7, 0.0, 0.0, 0.3);
    g.litter = lerp(half3(0.13, 0.08, 0.035), color, 0.3);
    g.pale = lerp(half3(0.42, 0.31, 0.14), color, 0.2);
    g.green = half3(0.045, 0.085, 0.018);
    g.earth = dull * 0.6;
    g.rock = dull * 1.25;
    g.crown = 0.05;
    g.trunk = 0.0;
    FloorHere here, turf;
    here = FloorTrodden(q, color, 0.66 + 1.1 * (s.broad.x - 0.5) + 0.35 * grass, s, g);
    [branch] if (grass > 0.02)
    {
        g.crown = 0.0;
        turf = FloorGrown(q, color, 1.0, s, g);
        float on = grass;
        [branch] if (grass < 0.998) on = FloorEdge(q, grass, s);
        here.color = lerp(here.color, turf.color, on);
        here.lean = lerp(here.lean, turf.lean, on);
        here.gloss *= 1.0 - on;
    }
    float share = s.fade * smoothstep(0.6, 0.75, upright);
    color = lerp(color, here.color, share);
    normal = normalize(normal + float3(here.lean.x, 0.0, here.lean.y) * share);
    return here.gloss * share;
}

#endif
