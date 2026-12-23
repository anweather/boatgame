// The combed cirrus (#1491, -cirrus-combed; CirrusCombed.cs, its drawings CirrusWisps.cs): mares' tails of three sizes in loose groups, each a
// drawn bundle standing in the sky seen from its own side, and the sheets ahead of a front; none stands under some fourteen degrees, where its bundle seen from the side was
// a tick or a comma; what light they take (CombedLight).
#ifndef BOAT_COMBED_CIRRUS
#define BOAT_COMBED_CIRRUS

static const float2 WispCell = float2(24000.0, 12000.0), SmallCell = float2(12000.0, 6000.0), SheetCell = float2(30000.0, 20000.0);
static const float2 WispLong = float2(13000.0, 24000.0), SmallLong = float2(5000.0, 12500.0), SheetLong = float2(40000.0, 54000.0);
static const float WispHead = 0.11, WispMiddle = 0.25, WispViews = 7.0, WispBundles = 10.0, WispSheets = 4.0;
static const float2 WispTilt = float2(0.98058, 0.19612), WispReach = float2(-3400.0, 600.0), WispAlong = float2(0.86, 0.10);
static const float2 PartedWithin = float2(21000.0, 13500.0);
static const float2 PartedNarrow = float2(0.32, 0.60), PartedLong = float2(0.50, 1.0), PartedBack = float2(-0.03, 0.27);
static const float PartedApart = 0.085, PartedTurn = 0.13, PartedBody = 0.62;
static const float WispAcross = 0.17, WispLowest = 0.24, WispTurn = 0.5, WispOwnTurn = 0.25, WispTurnSize = 90000.0;
static const float2 WispLow = float2(0.24, 0.52), SmallLow = float2(0.45, 0.65), WispEndOn = float2(0.08, 0.30);
static const float SheetRaised = 0.38, SheetTurn = 0.05, SheetFall = 0.03, SheetFallBend = 1.4, SheetLeanMost = 1.8;
static const float2 WispsShown = float2(0.3, 0.38), SmallShown = float2(0.08, 0.14), SheetsShown = float2(0.35, 0.9);
static const float2 WispStrength = float2(0.28, 0.7), SmallStrength = float2(0.15, 0.45), SheetStrength = float2(0.7, 1.0);
static const float2 GroupSize = float2(45000.0, 24000.0), GroupFrom = float2(5.0, 4.0);
static const float GroupLeast = 0.43, FlowAlong = 120000.0, FlowReach = 16000.0;
static const float CombedWhite = 1.45, CombedShade = 1.0, CombedDeep = 1.4, CombedSunward = 0.03, CombedLingers = 0.6, CombedEvening = 0.72, CombedFromUnder = 0.3;
static const float CombedWhiteFrom = 0.3, CombedWhiteWhole = 0.7;

TEXTURE2D_ARRAY(_CirrusWisps); SAMPLER(sampler_CirrusWisps);
static float CirrusLit = 1.0;
static float CombedLowSun = 0.0;
static float3 CombedToSun = 0.0;

float WispHash(float2 p)
{
    p = frac(p * float2(0.1031, 0.1030));
    p += dot(p, p.yx + 33.33);
    return frac((p.x + p.y) * p.x);
}

float ClumpNoise(float2 p, float2 period)
{
    float2 i = floor(p), f = p - i, s = f * f * (3.0 - 2.0 * f);
    float2 j = i + 1.0;
    i -= period * floor(i / period);
    j -= period * floor(j / period);
    float a = WispHash(float2(i.x, i.y) + 0.37), b = WispHash(float2(j.x, i.y) + 0.37);
    float c = WispHash(float2(i.x, j.y) + 0.37), e = WispHash(float2(j.x, j.y) + 0.37);
    return lerp(lerp(a, b, s.x), lerp(c, e, s.x), s.y);
}

float2 CellKey(float2 cell, float along, float row)
{
    float2 n = float2(CirrusGridPeriod / along, CirrusGridPeriod / row);
    return cell - n * floor(cell / n);
}

struct WispRay
{
    float2 eye;
    float3 d;
    float high, pixel;
};

float WispTexel(float2 place, float slice, float2 x, float2 y)
{
    float2 share = float2(1.0, 2.0);
    return SAMPLE_TEXTURE2D_ARRAY_GRAD(_CirrusWisps, sampler_CirrusWisps, place * share, slice, x * share, y * share).r;
}

float WispShaded(float2 place, float2 sunward, float slice, float2 x, float2 y)
{
    [branch] if (CombedLowSun <= 0.0) return 0.0;
    float2 toward = clamp(place + sunward * CombedSunward, 0.001, float2(0.999, 0.499));
    float deep = WispTexel(toward, slice, max(abs(x), float2(CombedSunward, 0.0)), max(abs(y), float2(0.0, CombedSunward)));
    return CombedLowSun * (1.0 - exp(-CombedDeep * deep));
}

float3 WispFrame(float3 v, float2 turn)
{
    float along = v.x * turn.x + v.y * turn.y;
    return float3(along * WispTilt.x - v.z * WispTilt.y, v.y * turn.x - v.x * turn.y, along * WispTilt.y + v.z * WispTilt.x);
}

float2 WispMoved(float3 by, float3 ray, float2 facing, float toward)
{
    float3 p = by - ray * (dot(by.yz, facing) / toward);
    return float2(p.x, p.z * facing.x - p.y * facing.y);
}

float WispParted(float2 place, float kind, float first, float next, float parted, float h2, float2 x, float2 y, float2 sunward, float shows, inout float2 lit)
{
    float clear = 1.0;
    [loop] for (int k = 0; k < 3; k++)
    {
        float side = k == 0 ? 0.0 : k * 2.0 - 3.0;
        float3 own = frac(h2 * float3(97.3, 41.7, 173.9) + k * float3(0.381966, 0.618034, 0.271828));
        float narrow = lerp(1.0, lerp(PartedNarrow.x, PartedNarrow.y, own.x), parted), whole = lerp(1.0, k == 0 ? 1.0 : lerp(PartedLong.x, PartedLong.y, own.y), parted);
        float past = place.x - WispHead - (k == 0 ? 0.0 : parted * lerp(PartedBack.x, PartedBack.y, own.z));
        float beside = place.y - WispMiddle - parted * (side * PartedApart * (0.7 + 0.8 * own.z) + (own.y - 0.5) * PartedTurn * past);
        float2 at = float2(WispHead + past / whole, WispMiddle + beside / narrow), size = float2(1.0 / whole, 1.0 / narrow);
        if (at.x <= 0.0 || at.x >= 1.0 || at.y <= 0.0 || at.y >= 0.5) continue;
        float slice = fmod(kind + k * 3.0, WispBundles) * WispViews + first;
        float here = lerp(WispTexel(at, slice, x * size, y * size), WispTexel(at, slice + 1.0, x * size, y * size), next) * shows * (k == 0 ? 1.0 : parted * lerp(0.6, 1.0, own.x));
        here = lerp(here, PartedBody * here * sqrt(max(here, 0.0)), parted * smoothstep(-0.02, 0.13, past));
        lit += here * float2(1.0 - (here > 0.0 ? WispShaded(at, sunward, slice + round(next), x * size, y * size) : 0.0), 1.0);
        clear *= 1.0 - here;
    }
    return 1.0 - clear;
}

float Wisp(float2 cell, bool small, WispRay ray, float shown, inout float2 lit)
{
    float2 size = small ? SmallCell : WispCell, longs = small ? SmallLong : WispLong, strength = small ? SmallStrength : WispStrength;
    float salt = small ? 7.41 : 1.37;
    float2 key = CellKey(cell, size.x, size.y);
    if (WispHash(key + float2(salt, 0.17)) >= shown) return 0.0;
    float h1 = WispHash(key + float2(0.31 + salt, 0.6)), h2 = WispHash(key + float2(0.77 + salt, 0.23));
    float2 head = (cell + float2(0.12 + 0.73 * h2, 0.2 + 0.6 * frac(h1 * 57.93 + 0.13))) * size, turn;
    if (ClumpNoise(head / GroupSize + GroupFrom, CirrusGridPeriod / GroupSize) < GroupLeast) return 0.0;
    float alike = ClumpNoise(head / WispTurnSize + 0.5, CirrusGridPeriod / WispTurnSize.xx) * 2.0 - 1.0;
    sincos(alike * WispTurn + (frac(h2 * 89.31 + 0.53) * 2.0 - 1.0) * WispOwnTurn, turn.y, turn.x);
    float3 to = WispFrame(float3(head - ray.eye, ray.high), turn), d = WispFrame(ray.d, turn);
    float off = length(to.yz);
    float2 facing = to.yz / off;
    float toward = dot(d.yz, facing);
    if (to.z <= 0.0 || toward < 0.02) return 0.0;
    float whole = longs.x * pow(longs.y / longs.x, h1), scale = off / (toward * whole);
    float2 place = float2(d.x, d.z * facing.x - d.y * facing.y) * scale - float2(to.x / whole, 0.0) + float2(WispHead, WispMiddle);
    if (place.x <= 0.0 || place.x >= 1.0 || place.y <= 0.0 || place.y >= 0.5) return 0.0;
    float3 beside = normalize(float3(0.0, d.z, -d.y));
    float2 x = WispMoved(beside, d, facing, toward) * scale * ray.pixel, y = WispMoved(cross(beside, d), d, facing, toward) * scale * ray.pixel;
    float3 sun = WispFrame(CombedToSun, turn);
    float2 sunward = float2(sun.x, sun.z * facing.x - sun.y * facing.y);
    float around = atan2(to.z, to.y) / PI;
    if (frac(h1 * 311.7 + 0.41) < 0.5)
    {
        place.y = 0.5 - place.y;
        around = 1.0 - around;
        sunward.y = -sunward.y;
        x.y = -x.y;
        y.y = -y.y;
    }
    float view = clamp(around * (WispViews - 1.0), 0.0, WispViews - 1.001), first = floor(view);
    float kind = floor(frac(h1 * 131.7 + 0.29) * WispBundles * 0.9999), slice = kind * WispViews + first, next = smoothstep(0.15, 0.85, view - first);
    float shows = lerp(strength.x, strength.y, frac(h2 * 211.37 + 0.61)) * smoothstep(WispEndOn.x, WispEndOn.y, sqrt(saturate(1.0 - d.x * d.x)))
        * (small ? smoothstep(SmallLow.x, SmallLow.y, ray.d.z) : 1.0);
    float parted = small ? 0.0 : smoothstep(PartedWithin.x, PartedWithin.y, length(float2(off, max(to.x, max(-to.x - 0.6 * whole, 0.0)))));
    [branch] if (parted > 0.0) return WispParted(place, kind, first, next, parted, h2, x, y, sunward, shows, lit);
    float here = lerp(WispTexel(place, slice, x, y), WispTexel(place, slice + 1.0, x, y), next) * shows;
    lit += here * float2(1.0 - (here > 0.0 ? WispShaded(place, sunward, slice + round(next), x, y) : 0.0), 1.0);
    return here;
}

struct SheetSeen
{
    float2 lean, away, beside;
    float pixelAway, pixelBeside;
};

float Sheet(float2 p, float2 cell, SheetSeen seen, float front, inout float2 lit)
{
    float2 key = CellKey(cell, SheetCell.x, SheetCell.y);
    float h1 = WispHash(key + float2(10.01, 0.6)), h2 = WispHash(key + float2(10.47, 0.23));
    float2 head = (cell + float2(0.25 + 0.6 * h2, 0.2 + 0.6 * frac(h1 * 57.93 + 0.13))) * SheetCell;
    float whole = SheetLong.x * pow(SheetLong.y / SheetLong.x, h1);
    float s, c;
    sincos((frac(h2 * 89.31 + 0.53) - 0.5) * 2.0 * SheetTurn, s, c);
    float2 axis = float2(c, s), across = float2(-s, c);
    float2 at = float2(dot(p - head, axis), dot(p - head, across)) / whole;
    float2 lean = float2(dot(seen.lean, axis), dot(seen.lean, across));
    float fall = SheetFall * pow(saturate(at.x), SheetFallBend);
    fall = SheetFall * pow(saturate(at.x - lean.x * fall), SheetFallBend);
    float2 place = at - lean * fall + float2(WispHead, WispMiddle);
    if (place.x <= 0.0 || place.x >= 1.0 || place.y <= 0.0 || place.y >= 0.5) return 0.0;
    float2 x = float2(dot(seen.away, axis), dot(seen.away, across)) * seen.pixelAway / whole;
    float2 y = float2(dot(seen.beside, axis), dot(seen.beside, across)) * seen.pixelBeside / whole;
    float slice = WispBundles * WispViews + floor(frac(h1 * 131.7 + 0.29) * WispSheets * 0.9999);
    float here = WispTexel(place, slice, x, y) * lerp(SheetStrength.x, SheetStrength.y, frac(h2 * 211.37 + 0.61)) * front;
    float2 sun = CombedToSun.xy / max(length(CombedToSun.xy), 1e-4);
    lit += here * float2(1.0 - (here > 0.0 ? WispShaded(place, float2(dot(sun, axis), dot(sun, across)), slice, x, y) : 0.0), 1.0);
    return here;
}

float CombedSheets(float2 eye, float2 flat, float up, float front, float blur, inout float2 lit)
{
    float over = abs(CirrusHeight - _WorldSpaceCameraPos.y) * (1.0 + SheetRaised) / (up + SheetRaised);
    float2 p = eye + flat * over;
    float2 flowPeriod = float2(CirrusGridPeriod / FlowAlong, CirrusGridPeriod / FlowAlong);
    p.y += (ClumpNoise(p / FlowAlong + 0.5, flowPeriod) - 0.5) * 2.0 * FlowReach;
    SheetSeen seen;
    seen.away = flat / max(length(flat), 1e-4);
    seen.beside = float2(-seen.away.y, seen.away.x);
    seen.lean = seen.away * min(length(flat) / (up + SheetRaised), SheetLeanMost);
    seen.pixelBeside = over * SkyPixelSpread * blur;
    seen.pixelAway = seen.pixelBeside * (1.0 + SheetRaised * up) / (up + SheetRaised);
    float clear = 1.0;
    [loop] for (int n = 0; n < 9; n++) clear *= 1.0 - Sheet(p, floor(p / SheetCell) + float2(n % 3 - 2, n / 3 - 1), seen, front, lit);
    return (1.0 - clear) * smoothstep(0.03, 0.25, up);
}

void WispCells(WispRay ray, float2 size, float whole, out int2 from, out int2 count)
{
    float2 nearer = ray.d.xy * max(ray.high + WispReach.x, 0.0) / ray.d.z, farther = ray.d.xy * (ray.high + WispReach.y) / ray.d.z;
    from = (int2)floor((ray.eye + min(nearer, farther) - whole * float2(WispAlong.x, WispAcross)) / size);
    count = (int2)floor((ray.eye + max(nearer, farther) + whole * float2(WispAlong.y, WispAcross)) / size) - from + 1;
}

float CombedCirrus(float3 d, bool fine)
{
    if (d.y < 0.03) return 0.0;
    float2 along = _CirrusGrid.zw, side = float2(-along.y, along.x), camera = _WorldSpaceCameraPos.xz;
    float thick = saturate((_CirrusCover - 0.3) / 0.55), front = smoothstep(SheetsShown.x, SheetsShown.y, thick), blur = fine ? 1.0 : 4.0;
    CombedLowSun = 1.0 - smoothstep(0.02, 0.3, _SunDirection.y);
    float2 sunFlat = float2(dot(_SunDirection.xz, along), dot(_SunDirection.xz, side));
    CombedToSun = float3(sunFlat / max(length(sunFlat), 1e-4), -CombedFromUnder);
    WispRay ray;
    ray.eye = float2(dot(camera, along), dot(camera, side)) + _CirrusGrid.xy;
    ray.d = float3(dot(d.xz, along), dot(d.xz, side), d.y);
    ray.high = CirrusHeight - _WorldSpaceCameraPos.y;
    ray.pixel = SkyPixelSpread * blur;
    float clear = 1.0;
    float2 lit = 0.0, sheetsLit = 0.0;
    [branch] if (d.y > WispLowest && ray.high > 0.0)
    {
        int2 from, count, fromSmall, countSmall;
        WispCells(ray, WispCell, WispLong.y, from, count);
        WispCells(ray, SmallCell, SmallLong.y, fromSmall, countSmall);
        int large = count.x * count.y, all = large + (d.y > SmallLow.x ? countSmall.x * countSmall.y : 0);
        [loop] for (int n = 0; n < min(all, 64); n++)
        {
            bool small = n >= large;
            int m = small ? n - large : n, row = small ? countSmall.x : count.x;
            float2 cell = (small ? fromSmall : from) + int2(m % row, m / row);
            clear *= 1.0 - Wisp(cell, small, ray, small ? lerp(SmallShown.x, SmallShown.y, thick) : lerp(WispsShown.x, WispsShown.y, thick), lit);
        }
    }
    float low = smoothstep(WispLow.x, WispLow.y, d.y), wisps = (1.0 - clear) * low, sheets = 0.0;
    [branch] if (front > 0.0) sheets = CombedSheets(ray.eye, ray.d.xy, d.y, front, blur, sheetsLit);
    lit = lit * low + sheetsLit;
    CirrusLit = lit.y > 0.0 ? lit.x / lit.y : 1.0;
    return (1.0 - (1.0 - wisps) * (1.0 - sheets)) * 0.97;
}

float3 CirrusSunlight(float3 d, float3 sun);

float3 CombedLight(float3 d, float3 sun)
{
    float3 above = float3(sun.x, sun.y < 0.0 ? sun.y * CombedLingers : sun.y, sun.z);
    float white = CombedWhite * lerp(1.0, CombedEvening, CombedLowSun);
    float3 sunlight = CirrusSunlight(d, above);
    sunlight = lerp(sunlight, dot(sunlight, Lum), smoothstep(CombedWhiteFrom, CombedWhiteWhole, sun.y));
    return lerp(_AmbientTop * CombedShade, sunlight * white + _AmbientTop * 0.5, CirrusLit);
}

#endif
