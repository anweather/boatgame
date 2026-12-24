// The sea over a beach's shallows (-beach, BeachLook.cs, _BeachLook.x its strength, 0 off): the bottom seen through clear water, green then blue as it
// goes down, the light the sand sends back into the water round it, sand stirred up where the waves break in a wind, and the wash's foam torn into lace
// behind its edge; all from what Sea.shader has already read, but for the small waves' middle square once more, smoothed over a hand's breadth, so what
// lies close under the surface wavers and is not torn.
#ifndef BOAT_SEA_SHALLOWS
#define BOAT_SEA_SHALLOWS

#include "FoamNet.hlsl"

static const half3 ShallowClearer = half3(1.05, 0.62, 0.5), ShallowGlow = half3(0.012, 0.088, 0.088);
static const float StirFrom = 2.0, StirWhole = 4.4, LaceReach = 60.0, LaceWhole = 0.6;
static const float BendSmoothed = 0.12, BendSoft = 1.6, BendWhole = 4.0, BendBy = 0.125, BendMost = 0.045;

float SeaStirred(float presence, float broken, float depth, float level)
{
    return saturate((level - StirFrom) / (StirWhole - StirFrom)) * saturate(presence * (0.35 + 0.65 * broken) + 0.4 * smoothstep(1.2, 0.2, depth)) * smoothstep(3.2, 1.0, depth);
}

float2 SeaShoreCarried(float2 world, float wobble)
{
    float rush = lerp(SurfRush(_SeaSurfPhase.x, wobble), SurfRush(_SeaSurfPhase.y, wobble), _SeaSurf.z);
    return float2(0.8, 0.6) * rush * 0.7;
}

float2 ShallowBend(half3 n, half3 soft, float here, float over)
{
    half3 leans = lerp(soft, n, smoothstep(BendSoft, BendWhole, over));
    float2 seen = mul((float3x3)UNITY_MATRIX_V, float3(leans.x, 0.0, leans.z)).xy * float2(UNITY_MATRIX_P._m00, abs(UNITY_MATRIX_P._m11));
    return seen * min(BendBy * over / max(here, 0.5), BendMost);
}

half3 ShallowSeen(half3 open, half3 bed, float along, float under, float water, half3 lit, half3 absorbed, float rain, float stirred)
{
    half3 clear = exp(-absorbed * ShallowClearer * water) * (1.0 - 0.75 * rain);
    half3 color = lerp(open, bed, clear);
    float pale = saturate(dot(bed, half3(0.3, 0.59, 0.11)) / max(dot(lit, half3(0.3, 0.59, 0.11)), 1e-3) * 2.2);
    color += ShallowGlow * lit * (pale * (1.0 - exp(-0.9 * under)) * exp(-0.22 * under));
    half3 milky = lit * lerp(half3(0.05, 0.06, 0.06), half3(0.25, 0.33, 0.27), pale);
    return lerp(color, milky, 1.0 - exp(-along * 0.9 * stirred));
}

static const float LaceStrays = 0.36, LaceWidest = 1.25, WashSheetSeen = 0.35;

float LaceHoles(float2 at, float open, float soft, float salt)
{
    float2 cell = floor(at), f = at - cell;
    float most = 0.0;
    [unroll] for (int j = -1; j <= 1; j++)
        [unroll] for (int i = -1; i <= 1; i++)
        {
            float2 there = float2(i, j), nearest = max(abs(there + 0.5 - f) - LaceStrays, 0.0);
            [branch] if (length(nearest) > LaceWidest * open + 0.5 * soft) continue;
            float roll = WashHash(cell + there, salt), wide = open * (0.45 + 0.8 * WashHash(cell + there, salt + 2.0));
            float2 way = there + 0.5 + LaceStrays * float2(sin(6.2831853 * roll), cos(6.2831853 * roll)) - f;
            most = max(most, saturate((wide - length(way)) / soft + 0.5));
        }
    return most;
}

float LaceGrain(float2 at)
{
    return 0.84 + 0.1 * WashNoise(at * 9.0, 12.0) + 0.07 * WashNoise(at * 31.0, 14.0);
}

bool WashLaced(float2 dx, float2 dy, float cover)
{
    return FoamNetClose(dx, dy) < 1.0 || saturate(cover * 0.8 + 0.5) * smoothstep(0.0, 0.3, cover) * NetUnevenMost >= NetRimFrom;
}

float WashLace(float2 at, float2 dx, float2 dy, float2 leans, float cover, out float thick)
{
    float pixel = max(length(dx), length(dy)), stretch = WashNoise(at * 0.55 + 3.0, 6.0);
    float dense = saturate(cover * 0.8 + 0.34 * stretch + 0.2 * WashNoise(at * 2.6, 8.0) - 0.04), gone = 1.0 - dense, afar = 0.0, fine = 0.0, lies = dense * smoothstep(0.0, 0.3, cover);
    thick = 1.0;
    [branch] if (FoamNetClose(dx, dy) >= 1.0 && lies * NetUnevenMost < NetRimFrom) return 0.0;
    FoamNet net = FoamNetRead(at, dx, dy, leans);
    [branch] if (net.close < 1.0)
    {
        float2 pulled = at + 0.1 * float2(WashNoise(at * 3.1, 1.0), WashNoise(at * 3.1 + 9.0, 2.0)) + 0.25 * stretch;
        float big = LaceHoles(pulled * 2.6, 0.95 * smoothstep(0.0, 0.8, gone), 0.1 + pixel * 2.6, 11.0);
        float middle = 0.0;
        [branch] if (big < 1.0) middle = LaceHoles(pulled * 7.3 + 3.0, 0.8 * smoothstep(0.05, 0.75, gone), 0.14 + pixel * 7.3, 17.0);
        float seen = saturate(1.0 - pixel * 14.0);
        [branch] if (big < 1.0 && seen > 0.0) fine = LaceHoles(pulled * 21.0 + 7.0, 0.35 + 0.35 * gone, 0.2 + pixel * 21.0, 23.0) * seen;
        afar = (1.0 - big) * (1.0 - 0.94 * middle) * (1.0 - 0.6 * fine * gone * gone) * smoothstep(0.03, 0.22, dense);
    }
    thick = 1.0 - 0.13 * fine * (1.0 - net.close);
    return FoamBefore(net, afar, lies);
}

#endif
