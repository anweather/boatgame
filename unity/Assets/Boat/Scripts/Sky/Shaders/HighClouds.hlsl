// The high thin cloud in its kinds (-high-clouds, HighClouds.cs, #1814), each by the weather: the combed threads, a torn sheet in great banks, a smooth veil, ripples and small tufts, and what a
// storm leaves streaming behind it. _HighFront is how far off the front is (km), the way farther from it and the front's share of the sky; _HighShares the ripples' and the plume's shares and how wide
// the storm was; _HighStorm where that storm is now and the way it goes. A look asks only for the kinds that stand where it meets the sky. Their tile is CirrusSmoke.cs (the smoke, the ripples, the
// folds, the fibres), the threads' CirrusWisps.cs; each is turned by whole numbers of the grid's period, so the drift's wrap is not seen. How much there is stays the weather's word (_CirrusCover,
// as CombedCirrus.hlsl reads it). Light through ice is thrown forward: nearly white round the sun, a cool white away from it, grey where little comes through, brighter where it thins toward the sun.
#ifndef BOAT_HIGH_CLOUDS
#define BOAT_HIGH_CLOUDS

static const float2 SheetBroad = float2(6.0, 1.0), SheetFine = float2(9.0, -14.0), RipplesNear = float2(15.0, 5.0), BankTurns = float2(3.0, 10.0);
static const float ThreadsFull = 19.0, SheetNearer = 16.0, SheetPast = 11.5, VeilFull = 9.0, FrontLies = 0.2, FrontFarthest = 26000.0, FrontFrays = 2.4;
static const float2 FrontPatch = float2(45000.0, 30000.0), StormPatch = float2(40000.0, 30000.0);
static const float2 BankPatch = float2(60000.0, 40000.0), BankBend = float2(90000.0, 60000.0), SheetRags = float2(24000.0, 20000.0), RipplePatch = float2(18000.0, 15000.0);
static const float2 ThreadBend = float2(45000.0, 36000.0), ThreadCurl = float2(18000.0, 15000.0);
static const float2 ThreadLeans = float2(0.35, 1.0);
static const float ThreadBends = 7000.0, ThreadCurls = 1500.0, ThreadSoft = 2.4;
static const float HighForward = 0.8, HighForwardShare = 0.075, HighWideLobe = 0.35, HighWideShare = 0.18;
static const float HighAround = 0.52, HighThrough = 0.75, HighBounced = 0.1, HighSky = 0.8, HighDims = 0.3, HighSunward = 1100.0, HighFarSoft = 2.1, HighEdge = 1.1;
static const float VeilTuftsKept = 0.3, HighNight = -0.15, HighDusk = -0.07, HighDuskThick = 1.7, HighDuskThin = 0.6, HighDuskFine = 1.6, HighLowLift = 0.4, EdgeFrom = 0.1, EdgeWhole = 0.75;
static const float SheetPushed = 0.045, SheetWhole = 0.06, SheetLumps = 0.26, SheetTears = 0.2, SheetCrisp = 0.18, SheetFades = 0.75;
static const float BankShare = 0.62, SheetPower = 3.0, SheetDeep = 1.25, HighDeepest = 2.2;

static const float GlowThick = 0.5, GlowEdgeFrom = 0.42, GlowEdge = 3.0, GlowEdgeThick = 0.22, GlowBodyKept = 0.55, GlowEdgeMore = 0.5;
static const float2 PlumeTile = float2(48000.0, 26000.0);
static const float PlumeWide = 1.9, PlumeWidens = 0.4, PlumeFans = 26000.0, PlumeEnds = 44000.0, PlumeWhole = 3000.0, PlumeDeep = 1.7;

float4 _HighFront, _HighStorm, _HighShares;
TEXTURE2D(_CirrusSmoke); SAMPLER(sampler_CirrusSmoke);

struct HighLook
{
    float2 p, x, y, xz, wx, wy, sunward;
    float thick;
    bool fine;
};

float2 HighTurned(float2 p, float2 turns)
{
    return float2(p.x * turns.x + p.y * turns.y, p.y * turns.x - p.x * turns.y) / CirrusGridPeriod;
}

float4 HighRead(HighLook k, float2 uv, float2 turns)
{
    return SAMPLE_TEXTURE2D_GRAD(_CirrusSmoke, sampler_CirrusSmoke, uv, HighTurned(k.x, turns), HighTurned(k.y, turns));
}

float HighNoise(float2 p, float2 size)
{
    return ClumpNoise(p / size + 0.5, CirrusGridPeriod / size) - 0.5;
}

float HighEased(float depth)
{
    return HighDeepest * (1.0 - exp(-depth / HighDeepest));
}

float2 ThreadsThere(HighLook k)
{
    float2 p = k.p;
    p += HighNoise(p, ThreadBend) * ThreadLeans * ThreadBends * 2.0;
    p.y += HighNoise(p, ThreadCurl) * ThreadCurls * 2.0;
    float patches = HighNoise(p, PatchSize) + 0.5, band = HighNoise(p + (patches - 0.5) * BandFrays, BandSize) + 0.5;
    band = band * (1.0 - PatchShare) + patches * PatchShare;
    float edge = lerp(BandFew, 0.3, k.thick), here = smoothstep(edge - BandSoft * 0.5, edge + BandSoft, band);
    [branch] if (here <= 0.0) return 0.0;
    float2 x = k.x * ThreadSoft, y = k.y * ThreadSoft, one = Threads(p, ThreadTile, x, y), two = k.fine ? Threads(p + ThreadOverAt * ThreadOver, ThreadOver, x, y) : one;
    return float2(here * (one.r * 0.62 + two.r * 0.42), one.r - two.r);
}

float2 SheetThere(HighLook k)
{
    float4 broad = HighRead(k, HighTurned(k.p, SheetBroad), SheetBroad), near = broad;
    float2 pushed = (broad.xz - 0.5) * SheetPushed;
    [branch] if (k.fine) near = HighRead(k, HighTurned(k.p, SheetFine) + pushed, SheetFine);
    float phase = dot(k.p, BankTurns) / CirrusGridPeriod + HighNoise(k.p, BankBend) * 1.3 + (broad.r - 0.5) * 0.36 + (near.r - 0.5) * SheetLumps + (near.b - 0.5) * SheetTears;
    float ragged = smoothstep(-0.22, 0.26, HighNoise(k.p + 21000.0, SheetRags)), f = frac(phase), bank = smoothstep(0.0, lerp(SheetCrisp, SheetFades, ragged), f) * pow(1.0 - f, 0.9);
    bank *= 0.8 + 0.9 * HighNoise(k.p, BankPatch);
    float much = bank * 1.05 + (broad.r - 0.5) * 0.62 + (near.r - 0.5) * 0.34 + (broad.b - 0.5) * 0.3 + lerp(-0.2, SheetWhole, k.thick);
    float depth = HighEased(SheetDeep * max(exp(SheetPower * (much - 1.0)) - 0.02, 0.0));
    float toSun = 0.0;
    [branch] if (k.fine) toSun = broad.r - HighRead(k, HighTurned(k.p + k.sunward * HighSunward, SheetBroad), SheetBroad).r;
    return float2(depth, toSun);
}

float2 VeilThere(HighLook k)
{
    float4 broad = HighRead(k, HighTurned(k.p, SheetBroad), SheetBroad);
    return float2(k.thick * (0.42 + 0.3 * (broad.b - 0.5) + 0.1 * (broad.r - 0.5)), 0.0);
}

float2 RipplesThere(HighLook k)
{
    float patches = HighNoise(k.p, RipplePatch) + 0.5 * HighNoise(k.p + 9000.0, RipplePatch * 0.5), here = smoothstep(0.22, -0.2, patches - 0.12 * k.thick);
    [branch] if (here <= 0.0) return 0.0;
    float4 near = HighRead(k, HighTurned(k.p, RipplesNear), RipplesNear);
    float g = near.g, ahead = k.fine ? HighRead(k, HighTurned(k.p + k.sunward * 160.0, RipplesNear), RipplesNear).g : g;
    return float2(here * (0.04 + 0.2 * near.r + 0.5 * g * (0.3 + near.r)), (g - ahead) * 0.35);
}

float2 PlumeOver(float2 v, float2 way, float spread)
{
    return float2(-dot(v, way), dot(v, float2(-way.y, way.x)) / spread) / PlumeTile;
}

float2 PlumeThere(HighLook k)
{
    float2 off = k.xz - _HighStorm.xy, way = _HighStorm.zw;
    float behind = -dot(off, way), across = dot(off, float2(-way.y, way.x)), wide = _HighShares.z * PlumeWide + PlumeWidens * max(behind, 0.0), spread = 1.0 + max(behind, 0.0) / PlumeFans;
    float here = smoothstep(1.3, 0.1, abs(across) / wide) * smoothstep(-9000.0, 0.0, behind) * smoothstep(PlumeEnds, PlumeWhole, behind);
    [branch] if (here <= 0.0) return 0.0;
    float2 at = PlumeOver(off, way, spread), x = PlumeOver(k.wx, way, spread), y = PlumeOver(k.wy, way, spread);
    float4 near = SAMPLE_TEXTURE2D_GRAD(_CirrusSmoke, sampler_CirrusSmoke, at, x, y);
    float4 fine = k.fine ? SAMPLE_TEXTURE2D_GRAD(_CirrusSmoke, sampler_CirrusSmoke, at * 2.3 + (near.xz - 0.5) * 0.05, x * 2.3, y * 2.3) : near;
    float much = here * 0.95 + (near.r - 0.5) * 0.75 + (fine.r - 0.5) * 0.4 + (near.a - 0.5) * 0.12 + (fine.a - 0.5) * 0.05;
    return float2(HighEased(saturate(here * 1.6) * PlumeDeep * exp(3.2 * (much - 1.0))), (fine.r - 0.5) * 0.3);
}

float2 HighDepth(float3 d, bool fine)
{
    float high = CirrusHeight - _WorldSpaceCameraPos.y;
    HighLook k;
    k.thick = saturate((_CirrusCover - CirrusBare) / CirrusSpan);
    k.fine = fine;
    [branch] if (k.thick <= StrandsFrom || d.y < LineGone || high <= 0.0) return 0.0;
    float2 along = _CirrusGrid.zw, side = float2(-along.y, along.x), reach = d.xz * (high / d.y);
    float2 away = d.xz / max(length(d.xz), 1e-4), sunward = _SunDirection.xz / max(length(_SunDirection.xz), 1e-4);
    float spread = high / d.y * SkyPixelSpread * (fine ? 1.0 : 4.0);
    k.xz = _WorldSpaceCameraPos.xz + reach;
    k.wx = away * (spread * HighFarSoft / d.y);
    k.wy = float2(-away.y, away.x) * spread;
    k.p = float2(dot(k.xz, along), dot(k.xz, side)) + _CirrusGrid.xy;
    k.x = float2(dot(k.wx, along), dot(k.wx, side));
    k.y = float2(dot(k.wy, along), dot(k.wy, side));
    k.sunward = float2(dot(sunward, along), dot(sunward, side));
    float km = _HighFront.x + clamp(dot(reach, _HighFront.yz), -FrontFarthest, FrontFarthest) * FrontLies * 0.001, frays = FrontFrays * 0.5;
    bool first = abs(km - 0.5 * (SheetNearer + ThreadsFull)) < 0.5 * (ThreadsFull - SheetNearer) + frays, last = abs(km - 0.5 * (VeilFull + SheetPast)) < 0.5 * (SheetPast - VeilFull) + frays;
    [branch] if (_HighFront.w > 0.0 && (first || last)) km += HighNoise(k.p, FrontPatch) * FrontFrays;
    float threads = smoothstep(SheetNearer, ThreadsFull, km), veil = smoothstep(SheetPast, VeilFull, km), ripples = step(1.0, _HighShares.x);
    [branch] if (_HighShares.x > 0.0 && _HighShares.x < 1.0)
    {
        float patches = saturate(HighNoise(k.p, StormPatch) * 1.4 + 0.5), edge = _HighShares.x * 1.3 - 0.15;
        ripples = 1.0 - smoothstep(edge - 0.15, edge + 0.15, patches);
    }
    float front = (1.0 - ripples) * saturate(_HighFront.w / max(_HighFront.w + _HighShares.y, 1e-4));
    float plume = (1.0 - ripples) - front;
    float3 fronts = front * float3(threads, 1.0 - threads - veil, veil);
    float2 all = 0.0;
    [branch] if (fronts.x > 0.0) all += fronts.x * ThreadsThere(k);
    [branch] if (fronts.y > 0.0) all += fronts.y * SheetThere(k);
    [branch] if (fronts.z > 0.0) all += fronts.z * VeilThere(k);
    [branch] if (ripples > 0.0) all += ripples * RipplesThere(k);
    [branch] if (plume > 0.0) all += plume * PlumeThere(k);
    return float2(all.x * smoothstep(StrandsFrom, StrandsWhole, k.thick) * smoothstep(LineGone, LineWhole, d.y), all.y * smoothstep(EdgeFrom, EdgeWhole, d.y));
}

float HighCover(float3 d, bool fine)
{
    return 1.0 - exp(-HighDepth(d, fine).x);
}

float3 HighGlow(float3 d, float3 sun, float2 there)
{
    float thin = exp(-GlowThick * there.x), glows = saturate(GlowEdgeFrom + GlowEdge * there.y) * exp(-GlowEdgeThick * there.x);
    float3 violet = GlowOnHigh(d, sun, CirrusHeight) * (lerp(GlowBodyKept, 1.0, thin) + GlowEdgeMore * glows);
#ifdef SKY_CLEAR_EVENING
    float toward = GlowToward(d, sun), till = GlowHighTill + GlowHighToward * toward;
    violet = lerp(violet, ClearOnHighThick(d, toward, smoothstep(-GlowHighSoft, GlowHighSoft, till - _Afterglow.y), thin, glows), _Afterglow.w);
#endif
    return violet;
}

float3 HighSeen(float3 d, float3 sun, float3 sky)
{
    float2 there = HighDepth(d, true);
    float depth = there.x;
    [branch] if (depth <= 0.0) return sky;
    float left = exp(-depth), cover = 1.0 - left, mu = dot(d, sun), high = smoothstep(CombedWhiteFrom, CombedWhiteWhole, sun.y), edge = clamp(1.0 + HighEdge * there.y, 0.55, 1.6);
    float3 above = float3(sun.x, sun.y < 0.0 ? sun.y * CombedLingers : sun.y, sun.z), light = SunAt(CirrusHeight, above);
    light = lerp(light, dot(light, Lum), high) * smoothstep(HighNight, HighDusk, sun.y);
    float thrown = HighAround + HighForwardShare * Phase(mu, HighForward) + HighWideShare * Phase(mu, HighWideLobe);
    light *= 1.0 + HighLowLift * smoothstep(0.5, 0.15, sun.y) * saturate(0.6 - mu);
    float3 lit = light * edge * (thrown * depth * exp(-HighThrough * depth) + HighBounced * cover * exp(-HighDims * depth)) + _AmbientTop * (HighSky * cover);
    [branch] if (_Afterglow.x > 0.0)
    {
        cover = lerp(cover, 1.0 - exp(-HighDuskThick * depth * (1.0 + HighDuskThin * exp(-HighDuskFine * depth))), _Afterglow.x);
        lit = lerp(lit, HighGlow(d, sun, there) * cover, _Afterglow.x);
        left = 1.0 - cover;
    }
    return sky * left + lit;
}

#endif
