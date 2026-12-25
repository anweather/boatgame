// The sea's own light at night (SeaGlow.cs, -sea-glow, on since D65): where the water is torn at this moment (a breaking crest, the
// surf's front, the first trip's squall running up, a hull's, an oar's or a swimmer's stir) it shines blue, a little toward green, and is dark again within about a second.
// The light is made of points: near the eye single sparks that flash and go out, clustered in shreds along the tear, further off their
// mean. Fresh foam is lit by it from below and the water round it takes a deep blue halo. It is added to the water's own colour alone:
// nothing else is lit. A wave begins to break along a line of one depth; its light comes in over some metres past that line, in
// tongues (GlowComesIn), so no edge is ruled across the water where it begins. By day the same water, where the plankton are thick, is stained red-brown in rows along the wind (SeaStained), the
// sign of the night to come.
#ifndef BOAT_SEA_GLOW_INCLUDED
#define BOAT_SEA_GLOW_INCLUDED

static const half3 GlowHot = half3(0.13, 0.7, 1.0), GlowBlue = half3(0.012, 0.27, 0.95), GlowDeep = half3(0.004, 0.1, 0.42);
static const half3 StainAbsorbs = half3(0.06, 0.34, 0.5), StainScatters = half3(0.024, 0.0085, 0.004);
static const float GlowBright = 0.3, GlowSparkBright = 3.2, GlowHaloBright = 0.05, GlowSparkCell = 0.03, GlowSparkPixels = 5.0, GlowSparksGone = 6.3, GlowFlashes = 1.7,
    GlowSquall = 1.0, GlowRagged = 0.9, GlowComesOver = 0.5;
static const float StainFrom = 0.42, StainWhole = 0.68;

float GlowNight()
{
    float moon = saturate(2.0 * (1.0 - _Night.y));
    return _SeaGlow.x * _Night.x * _Night.x * (1.0 - _SeaGlow.y * moon);
}

float GlowTorn(float fresh, float now)
{
    return saturate(max(now, fresh * fresh * fresh));
}

float GlowSparksIn(float2 at, float2 pixel, float cell, float torn, float seed)
{
    float2 home = floor(at / cell), id = home + seed;
    float2 place = (home + 0.2 + 0.6 * float2(GustHash(id + 11.3), GustHash(id + 47.9))) * cell;
    float turn = _EffectTime * GlowFlashes + GustHash(id + 5.7) * 7.0, flash = frac(turn);
    float born = GustHash(id + floor(turn) * 0.731 + 3.1);
    float lit = step(born, torn * 1.15) * smoothstep(0.0, 0.06, flash) * exp(-4.5 * flash);
    float2 off = (at - place) / max(pixel, 0.1 * cell);
    return lit * exp(-dot(off, off) * 1.6) * lerp(0.35, 1.0, GustHash(id + 23.1));
}

float GlowSparks(float2 at, float2 dx, float2 dy, float torn)
{
    float2 pixel = max(abs(dx) + abs(dy), 1e-4);
    float level = max(log2(max(pixel.x, pixel.y) * GlowSparkPixels / GlowSparkCell), 0.0), whole = floor(level), cell = GlowSparkCell * exp2(whole);
    return lerp(GlowSparksIn(at, pixel, cell, torn, 0.0) + GlowSparksIn(at + 0.37 * cell, pixel, cell * 0.8, torn, 91.0), GlowSparksIn(at, pixel, cell * 2.0, torn, 17.0)
        + GlowSparksIn(at + 0.61 * cell, pixel, cell * 1.6, torn, 53.0), level - whole) * (1.0 - smoothstep(GlowSparksGone - 1.5, GlowSparksGone, level));
}

float GlowRidge(float2 at)
{
    float n = GustNoise(at);
    return 1.0 - abs(2.0 * n - 1.0);
}

float GlowShreds(float2 still, float pixel)
{
    float2 bend = float2(GustNoise(still / 1.9 + 4.1), GustNoise(still / 1.9 + 37.7)) - 0.5;
    float2 at = still + bend * 1.6;
    float broad = GlowRidge(at / 1.15), fine = GlowRidge(float2(at.y, -at.x) / 0.43 + 11.0), hair = GlowRidge(at / 0.17 + 5.0);
    float grain = GustNoise(still / 0.045 + bend * 9.0), beside = 1.0 - smoothstep(0.005, 0.025, pixel);
    float close = 1.0 - smoothstep(0.03, 0.12, pixel), near = 1.0 - smoothstep(0.1, 0.4, pixel), whole = 1.0 - smoothstep(0.3, 1.2, pixel);
    return lerp(0.6, broad * broad, whole) * lerp(0.6, 0.25 + 0.95 * fine, near) * lerp(0.75, 0.45 + 0.8 * hair * hair, close) * lerp(1.0, 0.25 + 0.75 * grain, beside) * 2.2;
}

half3 SeaGlowOf(float torn, float round, float2 still, float2 dx, float2 dy, float foam)
{
    float shreds = GlowShreds(still, max(length(dx), length(dy)));
    float clear = torn * torn * (0.12 + 0.88 * shreds), under = foam * torn * (0.35 + 0.5 * shreds);
    float sparks = GlowSparks(still, dx, dy, saturate(torn * (0.35 + 0.8 * shreds))) * smoothstep(0.01, 0.12, torn);
    float strength = clear + under;
    half3 lit = lerp(GlowBlue, GlowHot, saturate(0.75 * strength * strength + 0.3 * under)) * (strength * GlowBright);
    return lit + GlowHot * (sparks * GlowSparkBright * GlowBright) + GlowDeep * (round * GlowHaloBright * 4.0);
}

void SeaStained(float2 still, inout half3 absorbed, inout half3 scattered)
{
    float2 way = normalize(_SeaStreakA.xy + float2(1e-4, 0.0)), rows = float2(dot(still, way), still.y * way.x - still.x * way.y);
    float thick = 0.45 * GustNoise(still / 210.0 + 7.7) + 0.55 * 0.65 * GustNoise(rows / float2(95.0, 17.0)) + 0.2 * _SeaGlow.z;
    [branch] if (thick < StainWhole && thick > StainFrom - 0.55 * 0.35) thick += 0.55 * 0.35 * GustNoise(rows / float2(31.0, 5.0) + 23.0);
    float stain = _SeaGlow.z * (1.0 - _Night.x) * smoothstep(StainFrom, StainWhole, thick);
    absorbed += stain * StainAbsorbs;
    scattered += stain * StainScatters;
}

float2 GlowKept(float2 square)
{
    return SAMPLE_TEXTURE2D_LOD(_SeaFoamTex, sampler_LinearClamp, square, 0).yw;
}

float GlowComesIn(float past, float2 still)
{
    float ragged = GustNoise(still / 3.1 + 19.0) * 0.55 + GustNoise(still / 1.1 + 5.0) * 0.3 + GustNoise(still / 0.37 + 71.0) * 0.15;
    float on = saturate((past + (ragged - 0.62) * GlowRagged) / GlowComesOver);
    return on * on * on;
}

half3 GlowSeen(float2 world, float2 still, float2 resting, float torn, float foam, float surf)
{
    float2 square = (resting - _SeaFoamRect.xy) * _SeaFoamRect.z, edge = min(square, 1.0 - square);
    float inside = saturate(min(edge.x, edge.y) * 12.0) * step(0.5, _SeaFoamRect.w), wide = 0.9 * _SeaFoamRect.z, round = 0.0;
    [branch] if (inside > 0.0)
    {
        if (_FoamTorn.x <= 0.0) torn = GlowTorn(GlowKept(square).x, 0.0) * inside;
        [unroll] for (int i = 0; i < 4; i++)
        {
            float2 kept = GlowKept(square + wide * float2(i < 2 ? 1.0 : -1.0, (i & 1) == 0 ? 1.0 : -1.0));
            round += 0.25 * inside * GlowTorn(kept.x, _FoamTorn.x > 0.0 ? kept.y : 0.0);
        }
    }
    float2 swirled = world + 0.55 * (float2(GustNoise(still / 0.7 + 3.3), GustNoise(still / 0.7 + 61.9)) - 0.5);
    float2 near = (swirled - _WakeRect.xy) * _WakeRect.z, rim = min(near, 1.0 - near);
    float stirred = SAMPLE_TEXTURE2D_LOD(_WakeBurst, sampler_LinearClamp, near, 0).g * saturate(min(rim.x, rim.y) * 16.0) * step(0.5, _WakeRect.w);
    torn = max(max(torn, sqrt(surf)), saturate(stirred));
    round = max(round, 0.6 * max(surf, stirred));
    float2 dx = ddx(still), dy = ddy(still);
    [branch] if (max(torn, round) < 0.004) return 0.0;
    return SeaGlowOf(torn, round, still, dx, dy, foam);
}

#endif
