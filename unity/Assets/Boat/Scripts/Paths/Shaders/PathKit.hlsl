// The path kit's drawing (C172): every worn path's near map read where a shader draws (PathAt: how far the nearest
// path's middle is, its wear, its half width, the ground it crosses), its verge (PathVerge, PathVerge.cs the same in
// C#), how much of a place is its earth (PathEarth, past PathFar's distance a soft line of the mean width), and the
// earth's own colour by the ground it crosses (PathEarthColour: the trodden line, rougher sides, a dark line under
// the grass's edge, cracks, a rut and damp, PathEarthLook's table; the cracks' fineness, crackFine, is fwidth(q.x * 3.5) taken by the caller outside any branch). On a steep slope
// (PathOnASlope), or where it is worn little (PathFaint: a path along a hillside), its earth thins out into the ground at its sides (PathThinsOut), and a path is in the ground's own
// colour, cut into it: dark under the bank on its uphill side, paler on the lip below (PathCutIn), and from far off hardly seen (PathSlopeSeen). Included by the ground's and the grass's
// shaders; its noise is the ground's own (GroundLayers.hlsl), so the hill path is as it was.
#ifndef BOAT_PATH_KIT
#define BOAT_PATH_KIT

float PathHash(float2 p)
{
    p = frac(p * float2(0.1031, 0.1030));
    p += dot(p, p.yx + 33.33);
    return frac((p.x + p.y) * p.y);
}

float PathNoise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);
    float4 c = frac(float4(i, i + 1.0) * float2(0.1031, 0.1030).xyxy), x = c.xzxz, y = c.yyww, both = x + y, d = 2.0 * x * y + 33.33 * both;
    float4 h = frac((both + 2.0 * d) * (y + d));
    h.xy = lerp(h.xz, h.yw, u.x);
    return lerp(h.x, h.y, u.y);
}

TEXTURE2D(_PathNear);
TEXTURE2D(_PathKinds);

static const float PathRange = 4.0;
static const float PathMostHalfWide = 2.0;
static const float PathKindCount = 8.0;

struct PathHere
{
    float from;
    float wear;
    float halfWide;
    int kind;
    float mapped;
};

PathHere PathAt(float2 q, float4 rect)
{
    half4 map = SAMPLE_TEXTURE2D_LOD(_PathNear, sampler_LinearClamp, (q - rect.xy) * rect.zw, 0);
    PathHere here;
    here.from = map.r * PathRange;
    here.wear = map.g;
    here.halfWide = max(map.b * PathMostHalfWide, 0.05);
    here.kind = (int)round(map.a * (PathKindCount - 1.0));
    here.mapped = step(here.from, PathRange - 0.1);
    return here;
}

static const float PathVergeGrown = 0.4, PathVergeBare = -0.2;

float3 PathVerge(float2 q, float fromPath, float worn)
{
    float breathe = worn * (1.0 + (PathNoise(q * 0.12 + 6.6) - 0.5) * 0.6);
    float edge = fromPath - breathe - (PathNoise(q * 0.7 + 2.9) - 0.5) * 0.45 - (PathNoise(q * 5.0 + 8.1) - 0.5) * 0.14;
    if (edge >= PathVergeGrown) return float3(edge, 1.0, 1.0);
    if (edge <= PathVergeBare) return float3(edge, 0.0, 0.0);
    float cover = smoothstep(0.0, 0.3, edge + (PathNoise(q * 6.0 + 5.5) - 0.5) * 0.2);
    float fringe = smoothstep(0.4, 0.8, PathNoise(q * 4.5 + 1.1)) * smoothstep(-0.2, -0.02, edge);
    float stray = step(0.9, PathNoise(q * 7.3 + 9.3)) * smoothstep(-0.16, -0.08, edge) * step(edge, 0.0);
    return float3(edge, cover, max(cover, max(fringe, stray) * 0.7));
}

float3 PathVergeAt(float2 q, PathHere here)
{
    return PathVerge(q, here.from, here.halfWide);
}

float PathEarth(float3 verge)
{
    return 1.0 - smoothstep(0.55, 0.7, verge.y);
}

float PathEarthFar(PathHere here, float3 verge, float far, float4 look)
{
    float band = 1.0 - smoothstep(-look.w, look.w, here.from - here.halfWide - look.z);
    return lerp(PathEarth(verge), band, smoothstep(look.x, look.y, far));
}

static const float PathOwnGround = 0.45, PathFaintFrom = 0.54, PathFaintWhole = 0.22, PathSlopeFrom = 0.93, PathSlopeWhole = 0.76, PathSlopeOwn = 0.8,
    PathSlopeDark = 0.86, PathCutDark = 0.5, PathLipPale = 0.16, PathSlopeFadesFrom = 18.0, PathSlopeFaded = 75.0, PathSlopeLeft = 0.3;

float PathOnASlope(PathHere here, float upright)
{
    return here.mapped * smoothstep(PathSlopeFrom, PathSlopeWhole, upright);
}

float PathFaint(PathHere here)
{
    return here.mapped * smoothstep(PathFaintFrom, PathFaintWhole, here.wear);
}

float PathGrownOver(PathHere here, float2 q)
{
    float faint = PathFaint(here);
    [branch] if (faint <= 0.0) return 0.0;
    float tufts = PathNoise(q * 0.95 + 19.0) * 0.5 + PathNoise(q * 3.1 + 43.0) * 0.35 + PathNoise(q * 8.7 + 5.0) * 0.15;
    return faint * smoothstep(0.5, 0.6, tufts + 0.12 * saturate(here.from / here.halfWide));
}

float PathThinsOut(PathHere here, float2 q)
{
    float bare = PathNoise(q * 1.7 + 31.0) * 0.5 + PathNoise(q * 6.3 + 7.0) * 0.3 + PathNoise(q * 17.0 + 3.0) * 0.2;
    float out_ = smoothstep(0.3, 1.0, here.from / here.halfWide);
    return lerp(1.0, smoothstep(0.0, 0.35, bare + 0.25 - 0.75 * out_), PathFaint(here)) * (1.0 - PathGrownOver(here, q));
}

float PathSlopeSeen(float slope, float far)
{
    return lerp(1.0, PathSlopeLeft, slope * smoothstep(PathSlopeFadesFrom, PathSlopeFaded, far));
}

half3 PathCutIn(half3 trodden, half3 ground, float2 q, float4 rect, PathHere here, float2 downhill, float slope)
{
    float2 up = -downhill / max(length(downhill), 1e-3);
    float above = (PathAt(q + up * 0.3, rect).from - here.from) / 0.3, rim = smoothstep(0.35, 0.95, here.from / here.halfWide) * saturate(3.0 * length(downhill));
    half3 own = lerp(trodden, ground * PathSlopeDark, PathSlopeOwn);
    own *= 1.0 - PathCutDark * rim * smoothstep(0.1, 0.7, above);
    own *= 1.0 + PathLipPale * rim * smoothstep(0.1, 0.7, -above);
    return lerp(trodden, own, slope);
}

half3 PathEarthColour(float2 q, PathHere here, float3 verge, half3 trodden, half3 worn, float crackFine)
{
    half4 tint = LOAD_TEXTURE2D(_PathKinds, int2(here.kind, 0));
    half4 marks = LOAD_TEXTURE2D(_PathKinds, int2(here.kind, 1));
    half3 hue = LOAD_TEXTURE2D(_PathKinds, int2(here.kind, 2)).rgb * 4.0;
    float tread = (1.0 - smoothstep(0.25, 0.7, here.from / here.halfWide)) * here.mapped * here.wear;
    float grit = PathNoise(q * 7.0) * 0.6 + PathNoise(q * 19.0) * 0.4;
    half3 dust = dot(worn, half3(0.3, 0.59, 0.11)) * hue;
    half3 earth = lerp(worn * (0.7 + 0.35 * grit), lerp(worn * 1.15, dust, 0.4) * (0.97 + 0.06 * grit), tread);
    earth = lerp(earth * tint.rgb, dust * (0.97 + 0.06 * grit), tint.a);
    trodden = lerp(trodden, earth, here.mapped);
    trodden *= lerp(1.0, 0.62, smoothstep(-0.1, -0.01, verge.x) * (1.0 - verge.y) * here.mapped);
    trodden *= lerp(1.0, 0.68, smoothstep(0.62, 0.82, PathNoise(q * 0.5 + 4.4)) * (1.0 - 0.5 * tread) * here.mapped);
    float2 crackAt = q * 3.5;
    float2 crackCell = floor(crackAt);
    float first = 9.0, second = 9.0;
    for (int cy = -1; cy <= 1; cy++)
        for (int cx = -1; cx <= 1; cx++)
        {
            float2 cell = crackCell + float2(cx, cy);
            float2 seed = cell + float2(PathHash(cell + 1.7), PathHash(cell + 8.3));
            float d = length(crackAt - seed);
            second = d < first ? first : min(second, d);
            first = min(first, d);
        }
    float crack = (1.0 - smoothstep(0.0, 0.015 + crackFine * 1.5, second - first)) * smoothstep(0.62, 0.75, PathNoise(q * 0.4 + 9.1)) * smoothstep(0.35, 0.65, PathNoise(q * 6.0 + 4.2));
    float rut = (1.0 - smoothstep(0.03, 0.09, abs(here.from - here.halfWide * 0.3765 - (PathNoise(q * 0.5 + 2.2) - 0.5) * 0.15))) * smoothstep(0.45, 0.65, PathNoise(q * 0.25 + 7.7)) * here.wear;
    float damp = smoothstep(0.55, 0.8, PathNoise(q * 0.8 + 3.3)) * marks.b;
    trodden *= 1.0 - (0.2 * crack * tread * marks.r + 0.22 * rut * marks.g + 0.25 * damp) * here.mapped;
    return trodden;
}

#endif
