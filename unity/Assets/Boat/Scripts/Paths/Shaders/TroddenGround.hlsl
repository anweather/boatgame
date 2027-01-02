// A place's trodden ground (-trodden-ground), from its one small map (TroddenMap: r how trodden, g its tone about a half, b its
// fine litter, a how hollow) read once: earth smooth and dark where all walk, crumbs and stones where few do, cracked where water
// dried, soot, ash, scales and mud by the tone, the litter's flecks, all giving over to what lies under by clumps and stones,
// never by a line; after rain the hollows hold water, and the wet dries from the middle of the ways outward. Every mark fades out
// where a pixel spans it. Included by the ground's shader and the kit bench's.
#ifndef BOAT_TRODDEN_GROUND
#define BOAT_TRODDEN_GROUND

TEXTURE2D(_TroddenMap);

struct TroddenHere
{
    half3 color;
    float2 slope;
    float over;
    float gloss;
    float pool;
};

float TroddenHashWithin(float2 p)
{
    float3 h = frac(p.xyx * 0.1031);
    h += dot(h, h.yzx + 33.33);
    return frac((h.x + h.y) * h.z);
}

float TroddenHash(float2 p)
{
    return TroddenHashWithin(p - 512.0 * floor(p / 512.0));
}

float3 TroddenNoise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f), du = 6.0 * f * (1.0 - f);
    i = i - 512.0 * floor(i / 512.0);
    float2 j = i + 1.0;
    j = j - 512.0 * step(512.0, j);
    float4 within = frac(float4(i, j) * 0.1031), x = within.xzxz, y = within.yyww, both = x + y, drawn = x * (x + 2.0 * y) + 33.33 * (both + x);
    float4 h = frac((both + 2.0 * drawn) * (x + drawn));
    float a = h.x, b = h.y, c = h.z, d = h.w;
    return float3(lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y), du * (float2(b - a, c - a) + (a - b - c + d) * u.yx));
}

float TroddenSeen(float size, float pixel)
{
    return saturate(1.6 - 2.0 * pixel / size);
}

float2 TroddenTurned(float2 p, float2 way)
{
    return float2(p.x * way.x + p.y * way.y, p.y * way.x - p.x * way.y);
}

float4 TroddenPebbles(float2 q, float size, float salt, float share, float pixel, out float tint)
{
    float2 p = TroddenTurned(q, float2(0.8, 0.6)) / size + salt, cell = floor(p);
    float roll = TroddenHash(cell + 3.7);
    float4 pebble = 0.0;
    tint = 0.0;
    [branch] if (roll <= share && pixel < 0.704 * size)
    {
        tint = TroddenHash(cell + 9.1);
        float big = 0.17 + 0.27 * tint * tint;
        float2 off = frac(p) - 0.5 - (float2(TroddenHash(cell + 1.3), TroddenHash(cell + 5.9)) - 0.5) * (1.0 - 2.0 * big);
        float2 way = normalize(float2(TroddenHash(cell + 2.1), TroddenHash(cell + 7.7)) - 0.5 + 1e-3);
        float2 on = TroddenTurned(off, way) * float2(1.0, 1.25 + 0.6 * TroddenHash(cell + 6.6)) / big;
        float around = atan2(on.y, on.x), r = length(on) * (1.0 + 0.12 * sin(around * 3.0 + 6.0 * tint) + 0.07 * sin(around * 5.0 + 9.0 * roll));
        float soft = max(pixel / (size * big), 0.06), seen = TroddenSeen(size * big * 2.0, pixel);
        float cover = (1.0 - smoothstep(1.0 - soft, 1.0 + soft, r)) * seen, shade = (1.0 - smoothstep(0.9, 1.55, r)) * seen;
        pebble = float4(cover, shade, TroddenTurned(off / big * min(r, 1.0) * cover, float2(0.8, -0.6)));
    }
    return pebble;
}

float TroddenStrand(float2 q, float size, float thin, float salt, float share, float pixel, out float kind)
{
    float2 p = TroddenTurned(q, float2(0.6, 0.8)) / size + salt, cell = floor(p);
    kind = TroddenHash(cell + 4.4);
    float seen = TroddenSeen(size * 0.5, pixel), strand = 0.0;
    [branch] if (seen > 0.0 && TroddenHash(cell + 6.1) <= share)
    {
        float turn = 6.2832 * TroddenHash(cell + 8.2), lng = 0.18 + 0.27 * TroddenHash(cell + 1.9);
        float2 way = float2(cos(turn), sin(turn)), off = frac(p) - 0.5;
        float along = dot(off, way), across = dot(off, float2(-way.y, way.x)) + 0.5 * along * along * (kind - 0.5);
        float wide = thin / size, soft = max(pixel / size, 0.25 * wide);
        strand = (1.0 - smoothstep(wide * 0.5, wide * 0.5 + soft, abs(across))) * (1.0 - smoothstep(lng - soft, lng + soft, abs(along))) * seen;
    }
    return strand;
}

float TroddenCracks(float2 q, float pixel)
{
    float2 at = q * 8.5, cell = floor(at);
    float first = 9.0, second = 9.0;
    for (int cy = -1; cy <= 1; cy++)
        for (int cx = -1; cx <= 1; cx++)
        {
            float2 c = cell + float2(cx, cy);
            float d = length(at - c - float2(TroddenHash(c + 1.7), TroddenHash(c + 8.3)));
            second = d < first ? first : min(second, d);
            first = min(first, d);
        }
    return (1.0 - smoothstep(0.01, 0.05 + pixel * 12.0, second - first)) * TroddenSeen(0.05, pixel);
}

half4 TroddenMapAt(float2 q, float4 rect)
{
    float2 uv = (q - rect.xy) * rect.zw;
    half4 map = SAMPLE_TEXTURE2D_LOD(_TroddenMap, sampler_LinearClamp, uv, 0);
    return all(uv > 0.0) && all(uv < 1.0) ? map : half4(0.0, 0.5, 0.0, 0.0);
}

TroddenHere TroddenAt(float2 q, half4 map, half3 under, half3 bare, half3 sand, half3 rock, float3 rain, float pixel, float flat)
{
    TroddenHere here;
    float3 broad = TroddenNoise(q * 0.42 + 3.0), middle = TroddenNoise(q * 1.7 + 41.0), clump = TroddenNoise(q * 6.1 + 17.0), grit = TroddenNoise(q * 23.0 + 5.0), fine = TroddenNoise(q * 71.0 + 9.0);
    float seenClump = TroddenSeen(0.16, pixel), seenGrit = TroddenSeen(0.045, pixel), seenFine = TroddenSeen(0.014, pixel);
    float ragged = (broad.x - 0.5) * 0.2 + (middle.x - 0.5) * 0.3 + (clump.x - 0.5) * 0.34 * seenClump + (grit.x - 0.5) * 0.12 * seenGrit;
    float over = smoothstep(0.3, 0.44, map.r + ragged), packed = smoothstep(0.52, 0.86, map.r + ragged * 0.7), few = over * (1.0 - packed);
    float dark = saturate((0.5 - map.g) * 2.0), pale = saturate((map.g - 0.5) * 2.0), litter = map.b;
    float soak = rain.x, pools = rain.y, dried = rain.z;

    half3 loose = bare * (0.88 + 0.3 * middle.x) * lerp(half3(1.0, 1.0, 1.0), half3(1.06, 0.97, 0.88), broad.x);
    half3 smoothed = bare * half3(0.74, 0.71, 0.68) * (0.86 + 0.22 * broad.x + 0.1 * middle.x);
    half3 earth = lerp(loose, smoothed, packed);
    float blown = smoothstep(0.5, 0.78, middle.x * 0.6 + broad.x * 0.4 + 0.2 * (clump.x - 0.5)) * (1.0 - 0.85 * packed);
    earth = lerp(earth, sand * (0.86 + 0.1 * grit.x), blown * 0.6);
    earth *= 1.0 + (clump.x - 0.5) * lerp(0.34, 0.13, packed) * seenClump + (grit.x - 0.5) * lerp(0.6, 0.28, packed) * seenGrit + (fine.x - 0.5) * lerp(0.62, 0.36, packed) * seenFine;

    float ashy = smoothstep(0.35, 0.8, pale) * packed * (1.0 - litter);
    half3 sooty = half3(0.045, 0.04, 0.036) * (0.8 + 0.5 * grit.x), ash = half3(0.36, 0.34, 0.315) * (0.62 + 0.45 * clump.x + 0.2 * middle.x), drift = lerp(sand * 1.02, ash, ashy);
    float seep = saturate(dark * 1.25 + (clump.x - 0.5) * 0.5 * dark + (middle.x - 0.5) * 0.4 * dark);
    float dusted = saturate(pale * 1.05 + (middle.x - 0.5) * 0.9 * pale + (clump.x - 0.5) * 0.9 * pale + (grit.x - 0.5) * 0.6 * pale);
    float soot = smoothstep(0.62, 0.95, seep);
    earth = lerp(earth, earth * half3(0.5, 0.45, 0.4), seep * 0.9);
    earth = lerp(earth, sooty, soot);
    earth = lerp(earth, drift, dusted);

    float2 slope = clump.yz * 0.05 * lerp(1.0, 0.45, packed) * seenClump + grit.yz * 0.1 * lerp(1.0, 0.4, packed) * seenGrit + middle.yz * 0.02;
    float tint, tintSmall;
    float edge = saturate(1.0 - abs(map.r - 0.42) * 2.6) * step(0.02, map.r);
    float4 stones = TroddenPebbles(q, 0.23, 0.0, 0.1 * few + 0.13 * edge + 0.025 * packed + 0.02 * step(0.02, map.r), pixel, tint);
    float4 crumbs = TroddenPebbles(q, 0.062, 31.0, 0.42 * few + 0.4 * edge + 0.09 * packed + 0.15 * litter + 0.05 * step(0.02, map.r), pixel, tintSmall);
    float cracks = smoothstep(0.2, 0.36, map.a + (clump.x - 0.5) * 0.12) * (1.0 - smoothstep(0.62, 0.7, map.a)) * smoothstep(0.4, 0.62, middle.x + 0.12) * packed;
    cracks *= (1.0 - saturate(soak * 2.0)) * (1.0 - soot);
    [branch] if (cracks > 0.02) earth *= 1.0 - 0.5 * cracks * smoothstep(0.38, 0.6, clump.x) * TroddenCracks(q + (float2(middle.x, broad.x) - 0.5) * 0.3 + clump.yz * 0.006, pixel);

    half3 color = lerp(under, earth, over);
    float strewn = saturate(litter * (0.12 + 1.3 * smoothstep(0.25, 0.75, middle.x * 0.55 + clump.x * 0.45)));
    [branch] if (litter > 0.02)
    {
        float kindA, kindB, kindC;
        float a = TroddenStrand(q, 0.085, 0.0065, 0.0, strewn, pixel, kindA);
        float b = TroddenStrand(q + 0.031, 0.06, 0.008, 13.0, strewn, pixel, kindB);
        float c = TroddenStrand(q - 0.017, 0.043, 0.01, 57.0, strewn * 0.8, pixel, kindC);
        float strand = max(a, max(b, c)), kind = a > b ? kindA : b > c ? kindB : kindC;
        half3 gold = lerp(half3(0.2, 0.125, 0.055), half3(0.5, 0.36, 0.17), kind * kind), husk = lerp(gold, half3(0.68, 0.64, 0.56), pale * 0.9);
        husk = lerp(husk, half3(0.1, 0.075, 0.055), smoothstep(0.35, 0.8, dark));
        float mean = strewn * 0.34 * (1.0 - TroddenSeen(0.04, pixel));
        color *= 1.0 - 0.25 * strewn;
        color = lerp(color, husk, saturate(max(strand * 0.95, mean)));
    }
    half3 stone = rock * lerp(half3(0.42, 0.41, 0.4), half3(0.95, 0.92, 0.86), tint) * (0.86 + 0.28 * grit.x);
    half3 crumb = lerp(lerp(under, bare, over) * 0.78, rock, 0.55 * tintSmall * tintSmall) * (0.86 + 0.3 * tintSmall);
    stone = lerp(stone, lerp(under, bare, over), 0.34);
    color *= 1.0 - 0.38 * stones.y * (1.0 - stones.x);
    color *= 1.0 - 0.28 * crumbs.y * (1.0 - crumbs.x);
    color = lerp(color, crumb, crumbs.x * 0.85);
    color = lerp(color, stone, stones.x);
    slope += stones.zw * 0.75 + crumbs.zw * 0.55;

    float everDamp = smoothstep(0.66, 0.84, map.a + (clump.x - 0.5) * 0.14);
    float level = map.a + ((broad.x - 0.5) * 0.3 + (middle.x - 0.5) * 0.42) * step(map.a, 0.66) + (clump.x - 0.5) * 0.09 + (grit.x - 0.5) * 0.03;
    float lies = max(1.02 - 0.84 * pools, 0.2), brim = max(0.012, pixel * 0.4);
    float standing = lerp(lies, min(lies, 0.93), everDamp), pool = smoothstep(standing - brim, standing + brim, level) * smoothstep(0.98, 0.9915, flat) * step(0.02, map.a) * (1.0 - stones.x);
    float dryBy = dried * saturate(0.35 + 0.9 * packed - 0.8 * map.a + (middle.x - 0.5) * 0.7);
    float wet = saturate(soak * 1.35 - dryBy * 1.3), lip = smoothstep(standing - 0.16, standing, level) * saturate(pools * 3.0 + everDamp);
    wet = max(wet, max(everDamp * 0.9, lip * 0.8));
    wet *= smoothstep(0.0, 0.3, max(map.r, map.a) + (clump.x - 0.5) * 0.1);
    color *= lerp(1.0, lerp(0.42, 0.62, stones.x), wet);
    color = lerp(color, bare * half3(0.34, 0.31, 0.28), pool * 0.85);
    here.color = color;
    here.slope = slope * (1.0 - pool) * (1.0 - 0.3 * wet);
    here.over = max(over, max(stones.x, pool));
    here.gloss = lerp(lerp(0.06, 0.13, packed), lerp(0.36, 0.62, packed), wet) * (1.0 - 0.5 * strewn);
    here.gloss = lerp(here.gloss, 0.96, pool);
    here.pool = pool;
    return here;
}

#endif
