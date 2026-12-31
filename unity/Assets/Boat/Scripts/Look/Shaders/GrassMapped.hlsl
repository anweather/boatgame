// The grass near the eye with what grows where read from a map (brief 605, GRASS_MAPPED), the look of the eight layers of Grass.shader for about a quarter of their sums: how tall and thick
// it is at a place
// stands in the ground map (GrassGround.hlsl, laid once as the eye walks) and is not worked out anew at every dot of every layer, and each layer drawn looks through two depths, itself and
// the one under it, from
// above down, stopping at the first blade. The blades are the same ones, by the same numbers at the same places; only at a worn path's edge is each asked for at its root.
#ifndef BOAT_GRASS_MAPPED
#define BOAT_GRASS_MAPPED

TEXTURE2D(_GrassMap);

struct Varyings
{
    centroid noperspective float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    float2 local : TEXCOORD1;
    half4 turf : TEXCOORD2;
    half4 ambient : TEXCOORD3;
    float4 grow : TEXCOORD4;
    float4 lay : TEXCOORD5;
    float3 normalWS : TEXCOORD6;
};

Varyings Vert(Attributes input)
{
    Varyings o;
    GrassFoot f = GrassFootOf(input);
    GrassStand stand = GrassStandOf(f, input.color.b);
    GrassWindHere wind = stand.wind;
    float h = _GrassShell;
    float lay = (0.12 + 1.1 * wind.bend + 0.25 * stand.sway) * stand.tall * (0.5 + 0.9 * stand.grown) * lerp(2.2, 1.0, smoothstep(0.2, 0.9, f.cover));
    float stands = stand.tall * (1.0 - (0.25 + 0.3 * stand.grown) * wind.bend);
    float3 p = f.ground + f.n * (stands * h) + float3(wind.way.x, 0.0, wind.way.y) * (lay * h * h);
    o.positionWS = p;
    o.positionCS = TransformWorldToHClip(WorldBent(p));
    o.local = f.q;
    o.turf = half4(GrassTurfOf(f, input.made) * (1.0 - f.palmShade.r), wind.bend);
    half3 sky = SampleSH(half3(0, 1, 0)) * (1.0 - f.palmShade.g);
    SkyOpened(sky, f.q);
    float3 toSun = GetMainLight().direction;
    o.ambient = half4(sky, CloudShadow(f.ground.xz));
    o.grow = float4(stand.fade, GrassLawn(f.cover, f.green, f.layer), saturate(dot(normalize(f.n + half3(0, 1.5, 0)), toSun)), min(f.cover * f.share, f.green));
    o.lay = float4(wind.way * lay, stands, h);
    o.normalWS = f.n;
    return o;
}

struct GrassTip
{
    float inside, s, top;
};

struct GrassSlice
{
    float h, slab, from, falls, thinner, grown, tufted;
    bool byRoot;
};

half4 GrassMapAt(float2 q)
{
    return SAMPLE_TEXTURE2D_LOD(_GrassMap, sampler_LinearClamp, (q - _GrassMapRect.xy) * _GrassMapRect.zw, 0);
}

void GrassTipAt(float2 cell, float2 reach, float2 id, float4 lattice, float round, GrassSlice band, inout GrassTip best)
{
    float2 off = cell - (id - lattice.w) - 0.5;
    if (any(abs(off + 0.5 * reach) > round)) return;
    float s = GroundHash(id + 71.3);
    if (s > band.grown) return;
    float top = (0.3 + 0.7 * GroundHash(id)) * band.tufted, thin = band.thinner;
    float2 jitter = float2(GroundHash(id + 13.1), GroundHash(id + 29.7)) - 0.5;
    if (band.h - band.slab > top * (band.byRoot ? GrassVergeTuftMost : 1.0)) return;
    if (band.byRoot)
    {
        float2 root = id - 2.0 * lattice.w + 0.5 + jitter * 0.55;
        half4 there = GrassMapAt(float2(root.x * lattice.x - root.y * lattice.y, root.x * lattice.y + root.y * lattice.x) / lattice.z + _GrownLook.zw);
        float from = there.b * GrassVergeSpan - GrassVergeFrom;
        if (s > band.grown * there.a) return;
        top *= GrassVergeTuft(from);
        thin *= lerp(0.6, 1.0, saturate(from / 0.8));
        if (band.h - band.slab > top) return;
    }
    float from = clamp(band.from, 0.0, top) / top, falls = min(band.falls / top, from);
    float2 lean = 0.6 * (float2(GroundHash(id + 43.9), GroundHash(id + 57.3)) - 0.5);
    float c, sn;
    sincos(GroundHash(id + 5.7) * 6.2832, sn, c);
    float2 a = off - jitter * 0.55 - lean * from, b = reach + lean * falls;
    a = float2(a.x * c + a.y * sn, (a.y * c - a.x * sn) * 4.5);
    b = float2(b.x * c + b.y * sn, (b.y * c - b.x * sn) * 4.5);
    float along = saturate(-dot(a, b) / max(dot(b, b), 1e-6));
    float inside = (0.55 * (1.0 - from + falls * along) + 0.04) * thin - length(a + b * along);
    if (inside > best.inside)
    {
        best.inside = inside;
        best.s = s;
        best.top = top;
    }
}

void GrassTipIn(float2 q, float2 down, float4 lattice, GrassSlice band, bool fourCells, inout GrassTip best)
{
    float2x2 toCell = float2x2(lattice.x, lattice.y, -lattice.y, lattice.x) * lattice.z;
    float2 cell = mul(toCell, q) + lattice.w, reach = mul(toCell, down), middle = cell + 0.5 * reach;
    float round = 0.275 + max(0.55 * band.thinner, 0.3) + 0.04 * band.thinner;
    float2 corner = (fourCells ? floor(middle - 0.5) : floor(middle)) + lattice.w;
    int cells = fourCells ? 4 : 1;
    [loop] for (int k = 0; k < cells; k++) GrassTipAt(cell, reach, corner + float2(k & 1, k >> 1), lattice, round + 0.5 * max(abs(reach.x), abs(reach.y)), band, best);
}

static const float4 GrassLattices[3] = { float4(1.0, 0.0, 17.0, 0.0), float4(0.8191, 0.5736, 13.3, 37.7), float4(-0.2588, 0.9659, 21.7, 91.3) };
static const int GrassDepths = 2;
static const float GrassFourCellsWithin = 8.0, GrassMarched = 0.3, GrassReadAgain = 0.05, GrassTuftNear = 0.1, GrassUnderMost = 1.0, GrassBareWithin = -0.3, GrassMatFrays = 0.45, GrassMatWhole = 0.9;

bool NothingRound(float inside)
{
    float here = inside < 0.0 ? 0.0 : 1.0;
    return here + abs(ddx_fine(here)) + abs(ddy_fine(here)) < 0.5;
}

half4 Frag(Varyings input, out float depth : SV_DepthLessEqual) : SV_Target
{
    depth = input.positionCS.z;
    float slab = _GrassSlab, h = input.lay.w, lawn = input.grow.y;
    float2 q = input.local;
    half4 here = GrassMapAt(q);
    float asked = min(min(input.grow.x - 1e-6, input.grow.w - 1e-6), here.r * (here.b < 0.99 ? GrassVergeTuftMost : 1.0) + GrassTuftNear - (h - GrassDepths * slab));
    clip(asked);
    [branch] if (NothingRound(asked)) return half4(0.0, 0.0, 0.0, 1.0);
    float3 view = input.positionWS - _WorldSpaceCameraPos;
    float away = length(view);

    half4 cellsHere = ValleyCellsAt(input.positionWS.xz);
    bool worked = any(cellsHere > 0.0);
    float ragged = 0.5;
    [branch] if (worked) ragged = ValleyCellsRagged(input.positionWS.xz);
    clip(0.3 - max(max(cellsHere.b, cellsHere.r * 0.5) + (ragged - 0.5) * 0.45, cellsHere.g - 0.45));
    float2 trodden = TreadAt(input.positionWS.xz);
    float laid = 0.0;
    [branch] if (trodden.x > 0.0) laid = trodden.x * (0.8 + 0.4 * GroundNoise((input.local - _GrownLook.zw) * 45.0));

    float3 n = normalize(input.normalWS);
    float into = -dot(view, n), stands = input.lay.z;
    float2 slide = into > 1e-4 ? view.xz * (stands / into) : float2(0.0, 0.0);
    float2 down = slide * slab;
    float lower = stands * slab / (into < 0.0 ? min(into, -1e-4) : max(into, 1e-4));
    lower *= min(1.0, GrassUnderMost / max(abs(lower) * away, 1e-5));
    float2 under = view.xz * lower + n.xz * (stands * slab);
    float downLength = length(down), marched = min(1.0, GrassMarched / max(downLength, 1e-5));
    int steps = lawn < 0.5 ? clamp((int)ceil(downLength * marched / 0.09), 1, 4) : 1;
    down *= min(marched, steps * 0.09 / max(downLength, 1e-5)) / steps;
    float covered = min(1.0, length(down) / max(downLength, 1e-5));

    GrassTip best;
    best.inside = -1.0;
    best.s = 0.0;
    best.top = 1.0;
    GrassSlice band;
    band.slab = slab;
    band.falls = slab * covered;
    float thinner = lerp(0.36, 1.0, lawn);
    #if defined(GROUND_UNDERFOOT)
    thinner *= 1.2;
    #endif
    float grow = 0.0;
    float2 readAt = q;
    [loop] for (int b = 0; b < GrassDepths && best.inside < 0.0; b++)
    {
        h = input.lay.w - b * slab;
        q = input.local + under * b + input.lay.xy * (input.lay.w * input.lay.w - h * h);
        float bare = here.a <= 0.0 ? GrassBareWithin - (here.b * GrassVergeSpan - GrassVergeFrom) : 0.0;
        [branch] if (dot(q - readAt, q - readAt) > max(GrassReadAgain, bare) * max(GrassReadAgain, bare))
        {
            here = GrassMapAt(q);
            readAt = q;
        }
        float from = here.b * GrassVergeSpan - GrassVergeFrom;
        bool nearPath = here.b < 0.99;
        band.h = h;
        band.byRoot = nearPath && from < 0.5;
        band.tufted = here.r * (nearPath && !band.byRoot ? GrassVergeTuft(from) : 1.0);
        band.thinner = thinner * (nearPath && !band.byRoot ? lerp(0.6, 1.0, saturate(from / 0.8)) : 1.0);
        band.grown = here.g * (lawn < 0.5 ? saturate(input.grow.x * 1.6) : input.grow.x);
        grow = band.grown;
        [branch] if (h > 1.02 - laid || here.g <= 0.0 || here.a <= 0.0 && from < GrassBareWithin || band.tufted * (band.byRoot ? GrassVergeTuftMost : 1.0) < h - slab) continue;
        bool fourCells = (nearPath || lawn < 0.5) && away < GrassFourCellsWithin;
        float2 asToday = q - _GrownLook.zw;
        [loop] for (int k = 0; k < steps && best.inside < 0.0; k++)
        {
            band.from = h - slab * covered * k;
            [loop] for (int l = 0; l < 3; l++) GrassTipIn(asToday + down * k, down, GrassLattices[l], band, fourCells, best);
        }
    }
    float2 asToday = q - _GrownLook.zw;
    #if defined(GROUND_UNDERFOOT)
    const bool mat = false;
    float matShare = 0.0, blades = best.inside;
    #else
    bool mat = best.inside < 0.0 && h <= slab + 1e-3;
    float matShare = 0.0, blades = best.inside;
    [branch] if (mat)
    {
        float3 verge = PathVergeAt(q, PathAt(q, _PathNearRect));
        matShare = smoothstep(0.1, 0.45, grow * verge.z) * lawn;
        [branch] if (matShare < GrassMatWhole)
            matShare -= (1.0 - smoothstep(GrassMatFrays, GrassMatWhole, matShare)) * (0.12 + 0.75 * (GroundNoise(asToday * 15.0 + 6.1) * 0.55 + GroundNoise(asToday * 38.0 + 2.7) * 0.45));
        blades = min(matShare, 1.0 - PathEarth(verge)) - 0.02;
    }
    #endif
    clip(blades);
    [branch] if (NothingRound(blades)) return half4(0.0, 0.0, 0.0, 1.0);

    float3 p = input.positionWS;
    [branch] if (input.lay.w - h > 0.5 * slab)
    {
        p += view * lower;
        float4 clipped = TransformWorldToHClip(WorldBent(p));
        depth = min(depth, clipped.z / clipped.w);
    }
    [branch] if (!worked) ragged = ValleyCellsRagged(input.positionWS.xz);
    float charred = smoothstep(0.08, 0.35, cellsHere.r + (ragged - 0.5) * 0.3), up = saturate(h / best.top);
    clip(lerp(1.0, 0.3, smoothstep(0.3, 0.7, cellsHere.r)) - up * charred);
    Light light = GetMainLight(TransformWorldToShadowCoord(p));
    half3 turf = GrassBent(input.turf.rgb, input.turf.w * h);
    half3 blade = turf * (0.85 + 0.3 * best.s) * lerp(half3(1, 1, 1), half3(0.92, 1.04, 0.95), frac(best.s * 3.7)) * lerp(0.42, 1.32, up);
    blade = lerp(blade, blade * half3(1.35, 1.2, 0.8), step(0.72, frac(best.s * 13.7)) * up);
    blade = lerp(blade, blade * half3(1.12, 1.06, 0.82), step(0.8, frac(best.s * 7.3)) * smoothstep(0.6, 0.85, GroundNoise(asToday * 0.45 + 11.3)) * up);
    blade *= lerp(half3(1.75, 1.5, 1.0), half3(1.0, 1.0, 1.0), lawn);
    half3 c = mat ? lerp(turf * 0.8, GrassThatch(turf, asToday), saturate(matShare * 3.0)) : blade;
    c *= 1.0 - 0.5 * saturate(cellsHere.g * 2.0);
    c = lerp(c, half3(0.018, 0.014, 0.01), charred);
    half sun = (input.grow.z + h * LowSunUpright(light.direction)) * input.ambient.w;
    half3 lit = light.color * (sun * GreatShadow(p) * light.shadowAttenuation * lerp(0.8, 1.2, GroundNoise(asToday * 0.45 + 2.2))) + input.ambient.rgb * GroundShadeAt(input.positionCS)
        + FireLightOn(p, float3(0.0, 1.0, 0.0), 0.8, _EffectTime) * saturate(0.4 + h / best.top) * (1.0 - 0.9 * charred)
        + half3(1.0, 0.36, 0.08) * (ValleyCellsFireNear(p.xz) * NearFireLights * saturate(0.3 + h / best.top) * (1.0 - charred)) + TreadLight(trodden.y, h / best.top) / max(c, 0.02);
    half3 through = half3(0.0, 0.0, 0.0);
    [branch] if (LeafLit() && !mat && LeafSeen(-view, light.direction))
    {
        float3 toEye = -view / away;
        through = LeafThrough(c, light.color * (light.shadowAttenuation * input.ambient.w * GreatShadow(p)), SampleSH(-toEye), toEye, toEye, light.direction, BladeLets * up * up, 1.0);
    }
    return half4(Aired(c * lit + through, p), 1.0);
}

#endif
