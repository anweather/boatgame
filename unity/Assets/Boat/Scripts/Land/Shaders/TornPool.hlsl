// Where a torn fall lands (-torn-falls, 629), for RiverWater.shader with _RIVER_POOL: a boil under each of its ropes, for it asks TornFall.hlsl where
// they are; rings going out; foam torn by the same picture, carried away from the strike and round the eddies, thinning into lines; and dark clear water
// between. Each corner of the pool knows how far before the line of the strike it lies, how far across the fall, how far inside its side, and how high
// the fall is (LandPlan/Rivers/TornFall's PoolUnder).
#ifndef BOAT_TORN_POOL
#define BOAT_TORN_POOL

struct TornStruck { float white, shade, milk, peat; float2 lean; };

static const float TornCarried = 1.5, TornPeatStep = 128.0;

TornStruck TornPool(float4 pool, float churn, float footprint)
{
    TornStruck s;
    s.white = 0.0;
    s.shade = 1.0;
    s.milk = 0.0;
    s.lean = float2(0.0, 0.0);
    s.peat = floor(pool.w / TornPeatStep);
    [branch] if (churn < 0.004) return s;
    float ahead = pool.x, x = pool.y, edge = pool.z, high = pool.w - s.peat * TornPeatStep, since = sqrt(high * 0.2039), here = saturate(churn * 12.0), t = _RiverClock;
    s.peat *= 0.1;
    float2 p = float2(x, ahead);
    float beyond = ddx(x) * ddx(edge) + ddy(x) * ddy(edge) < 0.0 ? 1.0 : -1.0;
    float outside = max(-edge, 0.0), off = sqrt(outside * outside + ahead * ahead + 0.01), gently = sqrt(off * off + 0.9);
    float3 eddies = NoiseLeans(p + float2(0.05, -0.03) * t, float2(0.62, 0.62));
    float2 outward = float2(outside * beyond, ahead) / gently, goes = outward * (0.55 * saturate(off * 1.2) * exp(-off * 0.4) + 0.12) + float2(-eddies.z, eddies.y) * 0.55;
    float first = frac(t / TornCarried), second = frac(t / TornCarried + 0.5), share = abs(first * 2.0 - 1.0);
    float2 atA = (p - goes * first * TornCarried) * 0.47, atB = (p - goes * second * TornCarried) * 0.47 + 0.37;
    float dots = max(log2(max(footprint, 0.0001) * 120.0) - 0.6, 0.0) + 2.2 * saturate(eddies.x * 2.6 - 1.2);
    half4 foamA = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, atA, dots), foamB = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, atB, dots);
    half4 lace = lerp(foamA, foamB, share);
    float lumps = saturate(0.5 + (lace.r - 0.5) / sqrt(share * share + (1.0 - share) * (1.0 - share)));
    float boil = 0.0;
    [branch] if (abs(ahead) < 1.3)
    {
        float cell = TornCell(high);
        float3 one = TornStrand(x, cell, since, 0.13), two = TornStrand(x + 0.37 * cell, cell * 0.71, since, 0.61);
        float2 fromOne = float2(one.x * one.y, ahead - 0.12) / (one.y * 1.8 + 0.3), fromTwo = float2(two.x * two.y, ahead - 0.12) / (two.y * 1.8 + 0.3);
        boil = max(saturate(1.0 - dot(fromOne, fromOne)), saturate(1.0 - dot(fromTwo, fromTwo))) * smoothstep(-0.15, 0.2, edge);
    }
    float spent = exp(-off * lerp(1.5, 0.75, saturate(high * 0.12))), streams = smoothstep(0.13, 0.0, abs(eddies.x - 0.5)) * exp(-off * 0.28);
    float thick = saturate(spent * 1.55 + 0.42 * streams * here) * saturate(2.3 * eddies.x - 0.25) + boil;
    float film = smoothstep(0.35, 1.5, thick + 0.35 * lumps) * (0.4 + 0.5 * lumps);
    float unlike = saturate(0.5 + 1.5 * eddies.y + 0.9 * eddies.z);
    float breadth = lerp(0.08, 0.5, unlike) * (0.35 + 0.65 * spent);
    float broken = saturate(lerp(0.15, 1.7, unlike) + 1.6 * spent - 0.3);
    float threads = smoothstep(1.0 - thick * (0.6 + 0.5 * unlike), 1.0 - thick * (0.6 + 0.5 * unlike) + breadth + 0.06, lumps) * broken * (0.4 + 0.6 * lumps + 0.4 * boil);
    s.white = saturate(film + threads * (1.0 - film)) * here;
    s.shade = 0.5 + 0.62 * lumps + 0.22 * boil;
    s.milk = saturate((spent * 1.1 + 0.5 * boil) * (0.35 + 0.9 * eddies.x)) * 0.8 * here;
    float seen = saturate(1.35 - footprint * 7.0), ring = cos(off * 10.5 - t * 6.5 + 3.0 * eddies.x) * exp(-off * 0.3) * 0.3;
    s.lean = (outward * ring + (lace.ba - 0.5) * 0.5 * spent) * seen * here;
    return s;
}

#endif
