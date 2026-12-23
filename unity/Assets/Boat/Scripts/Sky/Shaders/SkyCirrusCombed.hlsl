// The combed high cloud (experiment #1491, -cirrus-combed): wisps of falling threads, in clumps along a turning flow; read by SkyCommon.hlsl in its place.
#ifndef BOAT_SKY_COMBED
#define BOAT_SKY_COMBED

static const float2 WispCell = float2(24000.0, 12000.0), SmallCell = float2(12000.0, 6000.0), SheetCell = float2(30000.0, 20000.0);
static const float2 WispLong = float2(13000.0, 24000.0), SmallLong = float2(5000.0, 12500.0), SheetLong = float2(40000.0, 54000.0);
static const float WispHead = 0.11, WispMiddle = 0.25, WispSide = 1.0, WispTurn = 0.17, SheetTurn = 0.05;
static const float WispRaised = 0.38, WispFall = 0.10, SheetFall = 0.03, WispFallBend = 1.4, WispLeanMost = 1.8, WispBend = 0.09;
static const float2 WispsShown = float2(0.7, 0.45), SmallShown = float2(0.68, 0.25), SheetsShown = float2(0.35, 0.9);
static const float2 WispStrength = float2(0.6, 1.0), SmallStrength = float2(0.3, 0.85), SheetStrength = float2(0.7, 1.0);
static const float2 GroupSize = float2(45000.0, 24000.0), GroupFrom = float2(5.0, 4.0);
static const float GroupLeast = 0.43, FlowAlong = 120000.0, FlowReach = 16000.0;
static const float CombedWhite = 1.45, CombedShade = 1.0, CombedDeep = 3.0, CombedSunward = 0.03, CombedLingers = 0.6, CombedEvening = 0.62;
static const float2 WispTiles = float2(2.0, 6.0);
static const float WispTails = 8.0, WispSheets = 4.0;

TEXTURE2D(_CirrusWisps); SAMPLER(sampler_CirrusWisps);
float4 _CirrusGrid;
static float CirrusLit = 1.0;
static float CombedLowSun = 0.0;
static float2 CombedToSun = 0.0;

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

struct WispSeen
{
    float2 lean, away, beside;
    float pixelAway, pixelBeside, blur;
};

struct WispKind
{
    float2 cell, along, from, strength;
    float shown, group, salt, turn, fall, bend, first, shapes;
};

WispKind WispsOf(int n, float thick, float front)
{
    WispKind k;
    k.cell = n < 6 ? WispCell : n < 12 ? SmallCell : SheetCell;
    k.along = n < 6 ? WispLong : n < 12 ? SmallLong : SheetLong;
    k.from = n < 12 ? float2(0.12, 0.73) : float2(0.25, 0.6);
    k.strength = n < 6 ? WispStrength : n < 12 ? SmallStrength : SheetStrength * front;
    k.shown = n < 6 ? lerp(WispsShown.x, WispsShown.y, thick) : n < 12 ? lerp(SmallShown.x, SmallShown.y, thick) : 1.0;
    k.group = n < 12 ? GroupLeast : 0.0;
    k.salt = n < 6 ? 1.37 : n < 12 ? 7.41 : 9.7;
    k.turn = n < 12 ? WispTurn : SheetTurn;
    k.fall = n < 12 ? WispFall : SheetFall;
    k.bend = n < 12 ? WispBend : 0.0;
    k.first = n < 12 ? 0.0 : WispTails;
    k.shapes = n < 12 ? WispTails : WispSheets;
    return k;
}

float WispTexel(float2 place, float shape, float2 x, float2 y)
{
    float2 tile = float2(fmod(shape, WispTiles.x), floor(shape / WispTiles.x));
    float2 uv = (tile + float2(place.x, place.y * 2.0)) / WispTiles;
    float2 share = float2(1.0, -2.0) / WispTiles;
    return SAMPLE_TEXTURE2D_GRAD(_CirrusWisps, sampler_CirrusWisps, float2(uv.x, 1.0 - uv.y), x * share, y * share).r;
}

float Wisp(float2 p, float2 cell, WispKind kind, WispSeen seen, inout float sunlit)
{
    float2 key = CellKey(cell, kind.cell.x, kind.cell.y);
    if (WispHash(key + float2(kind.salt, 0.17)) >= kind.shown) return 0.0;
    float h1 = WispHash(key + float2(0.31 + kind.salt, 0.6)), h2 = WispHash(key + float2(0.77 + kind.salt, 0.23));
    float2 head = (cell + float2(kind.from.x + kind.from.y * h2, 0.2 + 0.6 * frac(h1 * 57.93 + 0.13))) * kind.cell;
    if (ClumpNoise(head / GroupSize + GroupFrom, CirrusGridPeriod / GroupSize) < kind.group) return 0.0;
    float longs = kind.along.x * pow(kind.along.y / kind.along.x, h1);
    float s, c;
    sincos((frac(h2 * 89.31 + 0.53) - 0.5) * 2.0 * kind.turn, s, c);
    float2 axis = float2(c, s), across = float2(-s, c) * WispSide;
    float2 at = float2(dot(p - head, axis), dot(p - head, across)) / longs;
    float2 lean = float2(dot(seen.lean, axis), dot(seen.lean, across));
    float fall = kind.fall * pow(saturate(at.x), WispFallBend);
    fall = kind.fall * pow(saturate(at.x - lean.x * fall), WispFallBend);
    float2 place = at - lean * fall + float2(WispHead, WispMiddle);
    float past = saturate(place.x - WispHead);
    place.y -= kind.bend * frac(h1 * 311.7 + 0.41) * past * past;
    if (place.x <= 0.0 || place.x >= 1.0 || place.y <= 0.0 || place.y >= 0.5) return 0.0;
    float2 x = float2(dot(seen.away, axis), dot(seen.away, across)) * seen.pixelAway / longs * seen.blur;
    float2 y = float2(dot(seen.beside, axis), dot(seen.beside, across)) * seen.pixelBeside / longs * seen.blur;
    float shape = kind.first + floor(frac(h1 * 131.7 + 0.29) * kind.shapes * 0.9999);
    float here = WispTexel(place, shape, x, y) * lerp(kind.strength.x, kind.strength.y, frac(h2 * 211.37 + 0.61));
    float shaded = 0.0;
    [branch] if (here > 0.0 && CombedLowSun > 0.0)
    {
        float2 toward = place + float2(dot(CombedToSun, axis), dot(CombedToSun, across)) * CombedSunward;
        float deep = WispTexel(clamp(toward, float2(0.001, 0.001), float2(0.999, 0.499)), shape, max(abs(x), float2(CombedSunward, 0.0)), max(abs(y), float2(0.0, CombedSunward)));
        shaded = CombedLowSun * (1.0 - exp(-CombedDeep * deep));
    }
    sunlit += here * (1.0 - shaded);
    return here;
}

float CombedCirrus(float2 eye, float3 d, bool fine)
{
    if (d.y < 0.03) return 0.0;
    float2 along = _CirrusGrid.zw, side = float2(-along.y, along.x);
    float thick = saturate((_CirrusCover - 0.3) / 0.55), front = smoothstep(SheetsShown.x, SheetsShown.y, thick);
    float over = abs(CirrusHeight - _WorldSpaceCameraPos.y) * (1.0 + WispRaised) / (d.y + WispRaised);
    float2 flat = float2(dot(d.xz, along), dot(d.xz, side));
    float2 p = float2(dot(eye, along), dot(eye, side)) + _CirrusGrid.xy + flat * over;
    float2 flowPeriod = float2(CirrusGridPeriod / FlowAlong, CirrusGridPeriod / FlowAlong);
    p.y += (ClumpNoise(p / FlowAlong + 0.5, flowPeriod) - 0.5) * 2.0 * FlowReach;
    WispSeen seen;
    seen.away = flat / max(length(flat), 1e-4);
    seen.beside = float2(-seen.away.y, seen.away.x);
    seen.lean = seen.away * min(length(flat) / (d.y + WispRaised), WispLeanMost);
    seen.pixelBeside = over * SkyPixelSpread;
    seen.pixelAway = seen.pixelBeside * (1.0 + WispRaised * d.y) / (d.y + WispRaised);
    seen.blur = fine ? 1.0 : 4.0;
    CombedLowSun = 1.0 - smoothstep(0.02, 0.3, _SunDirection.y);
    float2 sunFlat = float2(dot(_SunDirection.xz, along), dot(_SunDirection.xz, side));
    CombedToSun = sunFlat / max(length(sunFlat), 1e-4);
    float clear = 1.0, sunlit = 0.0, all = 0.0;
    int count = front > 0.0 ? 21 : 12;
    [loop] for (int n = 0; n < count; n++)
    {
        WispKind kind = WispsOf(n, thick, front);
        int m = n < 12 ? n % 6 : n - 12;
        float2 next = n < 12 ? float2(m % 2 - 1, m / 2 - 1) : float2(m % 3 - 2, m / 3 - 1);
        float one = Wisp(p, floor(p / kind.cell) + next, kind, seen, sunlit);
        clear *= 1.0 - one;
        all += one;
    }
    CirrusLit = all > 0.0 ? sunlit / all : 1.0;
    return (1.0 - clear) * 0.97;
}

#endif
