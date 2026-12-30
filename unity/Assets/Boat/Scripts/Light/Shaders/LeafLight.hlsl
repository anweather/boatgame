// The light that comes through a leaf (#1122, LeafLight.cs, whose sums these are; -leaf-light): what is added to a leaf as its own shader lights it, for
// the palms, the forest's trees, the islands' plants, the flame tree and the grass. _LeafLight is the strength, the share of the sky's light let through
// once the sun is low, the gaps between a crown's leaves that let the sun lie in spots under it (LeafGap, for the shadow passes: a crown of ours is a
// lump, whose shadow was one slab; the gaps hang on the tree, so the spots sway with it), and how far a leaf low in a wood is opened to the sky once the
// sun is down (LeafSkyShare). _LeafDusk is the same for a leaf cut from a sheet (CutLight.hlsl): what its share of the sky is multiplied by, what is added to
// it, how much the closed parts of a crown take under a low sun, and how much sky comes through from behind. Both are the sky's to write, so -woods-at-dusk
// makes no other form of a shader. It is everybody's since D65, so it needs no word of LooksCompiled's; left out (-not leaf-light) it is skipped by its number.
#ifndef BOAT_LEAF_LIGHT_INCLUDED
#define BOAT_LEAF_LIGHT_INCLUDED

float4 _LeafLight, _LeafDusk;

static const float LeafBroad = 0.3, LeafSharp = 0.7, LeafEdge = 0.5, LeafTurned = 0.8, LeafBright = 5.5;
static const float LeafYellower = 0.2, LeafBluer = 0.5, LeafHeld = 2.3, LeafGreener = 0.35, LeafSoft = 0.8, LeafDense = 1.3;
static const float LeafCrownFrom = 0.7, LeafCrownWhole = 1.5, LeafBushDense = 0.35;
static const float LeafGapCell = 0.6, LeafGapLeast = 0.06, LeafGapMost = 0.36, LeafGapsTill = 40.0;

bool LeafLit()
{
    return _LeafLight.x > 0.0;
}

bool LeafSeen(float3 view, float3 toSun)
{
    return _LeafLight.y > 0.0 || dot(view, toSun) < 0.0;
}

float LeafToward(float3 view, float3 toSun)
{
    float a = saturate(-dot(view, toSun)), a2 = a * a, a4 = a2 * a2;
    return LeafBroad * a2 * a + LeafSharp * a4 * a4 * a2;
}

float3 LeafToEye(float3 n, float3 view)
{
    return dot(n, view) < 0.0 ? -n : n;
}

float LeafFacing(float3 toEye, float3 view, float3 toSun)
{
    return saturate(LeafEdge - LeafTurned * dot(toEye, toSun)) * LeafToward(view, toSun);
}

float LeafStands(float wide)
{
    return smoothstep(LeafCrownFrom, LeafCrownWhole, wide);
}

float LeafOwnShade(float own, float wide)
{
    return own > 1.0 ? own - 1.0 : own * LeafStands(wide);
}

float LeafCrown(float3 from, float3 toSun)
{
    float a = dot(toSun, toSun), b = dot(from, toSun), c = dot(from, from) - 1.0;
    float under = b * b - a * c;
    return under <= 0.0 ? 1.0 : exp(-LeafDense * max((sqrt(under) - b) / a, 0.0) * sqrt(a));
}

half3 LeafTint(half3 leaf)
{
    half3 through = half3(leaf.r + max(leaf.g - leaf.r, 0.0) * LeafYellower, leaf.g, leaf.b * LeafBluer) * LeafBright;
    return through / (1.0 + LeafHeld * max(through.r, max(through.g, through.b)));
}

float LeafSkyShare(float share)
{
    return lerp(share, 1.0, _LeafLight.w);
}

half3 LeafThrough(half3 leaf, half3 sun, half3 skyBehind, float3 toEye, float3 view, float3 toSun, float lets, float crown)
{
    half3 light = sun * (_LeafLight.x * crown * LeafFacing(toEye, view, toSun)) + skyBehind * _LeafLight.y;
    half3 through = LeafTint(leaf) * lerp(light, dot(light, half3(0.2126, 0.7152, 0.0722)).xxx, LeafGreener) * lets;
    return through / (1.0 + LeafSoft * max(through.r, max(through.g, through.b)));
}

half3 LeafGleam(half3 sun, float3 n, float3 view, float3 toSun, float wax)
{
    float3 across = normalize(view + toSun);
    float glancing = 1.0 - saturate(dot(view, across));
    return sun * (_LeafLight.x * wax * LeafToward(view, toSun) * pow(saturate(dot(n, across)), 24.0) * (0.1 + 0.9 * glancing * glancing));
}

float LeafGap(float3 fromFoot, float3 toSun, float away)
{
    float open = _LeafLight.z * smoothstep(LeafGapsTill, LeafGapsTill * 0.5, away);
    if (open <= 0.0) return 1.0;
    float3 across = normalize(cross(float3(0.0, 1.0, 0.0), toSun)), up = cross(toSun, across);
    float2 at = float2(dot(fromFoot, across), dot(fromFoot, up)) / LeafGapCell, cell = floor(at);
    float2 r = frac(sin(float2(dot(cell, float2(12.9898, 78.233)), dot(cell, float2(39.3467, 11.135)))) * float2(43758.5453, 24634.6345));
    float2 off = at - cell - (0.18 + 0.64 * r);
    return length(off * float2(0.75 + 0.8 * r.y, 0.65 + 0.9 * r.x)) - open * lerp(LeafGapLeast, LeafGapMost, r.y * r.y) * step(0.4, frac(r.x * 7.3 + r.y * 3.1));
}

#endif
