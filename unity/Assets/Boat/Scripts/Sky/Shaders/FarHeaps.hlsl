// Far heaps against a low sun (#1492, only with -cloud-gold and -cloud-rim both on, never from above the clouds): how near its sunward outline a
// point is picks dark body, fringe or gold side, in place of the march toward the sun. The air before one takes more of it than of an island as
// far off (FarHeapAir), so what is farther is paler and more golden than what is nearer. With -cloud-fluff alone: the farthest clouds go over
// wholly into the air (MeltedOnTheLine), and a storm's tower, lit by a high sun, is held under white so its folds show (TowerHeld).
#ifndef BOAT_FAR_HEAPS
#define BOAT_FAR_HEAPS

static const float FarHeapFrom = 9000.0, FarHeapWhole = 16000.0, FarHeapMeltsFrom = 34000.0, FarHeapMelted = 62000.0, FarHeapMeltHeld = 1.1, FarHeapHazeKept = 0.2;
static const float3 FarHeapReach = float3(120.0, 320.0, 750.0), FarHeapWeights = float3(0.4, 0.35, 0.25), FarHeapInside = float3(350.0, 750.0, 1300.0);
static const float FarHeapUp = 0.45, FarHeapDense = 4.0, FarHeapNarrow = 0.4, FarHeapWideAcross = 2.2, FarHeapWideBySun = 0.5, FarHeapInsideAcross = 0.3;
static const float FarHeapFoldsDark = 1.0, FarHeapSunHalf = 0.12, FarHeapSunSets = -0.018, FarHeapSunGone = -0.045;
static const float4 FarHeapOpens = float4(0.38, 0.82, 0.87, 1.0), FarHeapOpensAcross = float4(0.1, 0.6, 0.65, 1.0);
static const float FarHeapDiscHeld = 5.0, FarHeapDiscFrom = 0.9985, FarHeapDiscTo = 0.9997;
static const float3 FringeBySun = float3(1.75, 1.17, 0.35), FringeRound = float3(0.78, 0.31, 0.083), FringeFar = float3(0.25, 0.09, 0.037);
static const float3 LitAcross = float3(0.85, 0.51, 0.21), FringeDeep = float3(0.42, 0.17, 0.07), FringeGlow = float3(0.72, 0.29, 0.09);
static const float3 BodyBySun = float3(0.066, 0.034, 0.034), BodyRound = float3(0.026, 0.015, 0.023), BodyAcross = float3(0.037, 0.032, 0.047);

static const float FarHeapAirMore = 1.25, FarHeapAirFrom = 6000.0, FarHeapAirWhole = 14000.0, FarHeapLowEnough = 0.6;

float AgainstALowSun()
{
    if (SeaOfCloudSeen()) return 0.0;
    return smoothstep(0.0, FarHeapLowEnough, saturate(_CloudRim.x) * saturate(_CloudGold.x)) * smoothstep(FarHeapSunGone, FarHeapSunSets, _SunDirection.y);
}

float FarHeapShareOf(float against, float t)
{
    return against * smoothstep(FarHeapFrom, FarHeapWhole, t);
}

float FarHeapShare(float t) { return FarHeapShareOf(AgainstALowSun(), t); }

float FarHeapAir(float t)
{
    return (1.0 - AirSeen(t * FarHeapAirMore)) * smoothstep(FarHeapAirFrom, FarHeapAirWhole, t);
}

float3 FarHeapWay(float3 d, float3 sun, float mu, out float reach, out float across)
{
    float3 aside = (sun - d * mu) / max(sqrt(max(1.0 - mu * mu, 0.0)), 0.02);
    float round = smoothstep(0.995, 0.96, mu);
    across = smoothstep(0.7, 0.2, mu);
    reach = lerp(lerp(FarHeapNarrow, 1.0, smoothstep(0.8, 0.97, mu)) + FarHeapWideBySun * smoothstep(0.93, 0.985, mu), FarHeapWideAcross, across);
    return normalize(aside * round + float3(0.0, FarHeapUp + 1.0 - round, 0.0));
}

struct FarHeapOnRay
{
    float3 dark, middle, brightens, gilds;
    float4 opens;
};

FarHeapOnRay FarHeapOnRayOf(float mu)
{
    FarHeapOnRay h;
    float across = smoothstep(0.7, 0.2, mu), bySun = smoothstep(0.93, 0.985, mu);
    float3 fringe = lerp(lerp(FringeFar, FringeRound, smoothstep(0.75, 0.87, mu)), FringeBySun, smoothstep(0.93, 0.98, mu));
    h.dark = lerp(lerp(BodyRound, BodyBySun, smoothstep(0.85, 0.99, mu)), BodyAcross, across);
    h.middle = lerp(min(fringe, lerp(FringeDeep, FringeGlow, bySun)), LitAcross * float3(0.36, 0.31, 0.33), across);
    h.brightens = h.middle - h.dark;
    h.gilds = lerp(fringe, LitAcross, across) - h.middle;
    h.opens = lerp(FarHeapOpens, FarHeapOpensAcross, across);
    h.opens.yw -= h.opens.xz;
    return h;
}

float3 FarHeapLight(float3 c, FarHeapOnRay h, float lit)
{
    float most = max(c.r, max(c.g, c.b));
    bool dark = lit < h.opens.x + h.opens.y;
    float rise = saturate(dark ? (lit - h.opens.x) / h.opens.y : (lit - h.opens.z) / h.opens.w), share = rise * rise * (3.0 - 2.0 * rise);
    float3 seen = dark ? h.dark + h.brightens * share : h.middle + h.gilds * share;
    return seen * most / (most + FarHeapSunHalf);
}

static const float LineMeltsFrom = 24000.0, LineMelted = 50000.0, LineTallFrom = 3000.0, LineTallTo = 7000.0, StormyFrom = 0.2, StormyWhole = 0.5;
static const float TowerFrom = 1800.0, TowerWhole = 5500.0, TowerSunFrom = 0.15, TowerSunWhole = 0.4, TowerBrightest = 2.6, TowerFolds = 1.3, TowerWhite = 2.0, TowerMost = 1.6;
static const float3 TowerShade = float3(0.86, 0.96, 1.14);

float MeltedOnTheLine(float far, float height, float stormy)
{
    if (_CloudFluff <= 0.0 || SeaOfCloudSeen()) return 0.0;
    return saturate(_CloudFluff) * smoothstep(LineMeltsFrom, LineMelted, far)
        * (1.0 - smoothstep(LineTallFrom, LineTallTo, height) * smoothstep(StormyFrom, StormyWhole, stormy));
}

float TowerSun(float sunY) { return smoothstep(TowerSunFrom, TowerSunWhole, sunY); }

float TowerShare(float height, float storm, float towerSun)
{
    return saturate(_CloudFluff) * max(smoothstep(StormyFrom, StormyWhole, storm), smoothstep(TowerFrom, TowerWhole, height)) * towerSun;
}

float3 TowerHeld(float3 l)
{
    float most = max(max(l.r, max(l.g, l.b)), 1e-4), lit = TowerWhite * pow(most / TowerBrightest, TowerFolds), over = lit / TowerMost;
    float held = lit / sqrt(sqrt(1.0 + over * over * over * over));
    return l * (held / most) * lerp(TowerShade, 1.0, saturate(held));
}

#endif
