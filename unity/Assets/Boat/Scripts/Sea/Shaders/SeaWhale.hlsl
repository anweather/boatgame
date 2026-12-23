// A whale in the sea (#1502; WhaleWater hands her over, and has the same sums for the hulls that float on it): the water heaped over her back and before her nose, the wash
// that runs along her where she breaks the skin of the sea, and the smooth water left where her tail beat or her back went under. Nothing where no whale is, and compiled in
// (SEA_WHALE, SeaBodies) only while one is near.
#ifndef BOAT_SEA_WHALE
#define BOAT_SEA_WHALE

#define SEA_MOST_WHALES 3
#define SEA_WHALE_JOINTS 13
#define SEA_MOST_WHALE_PRINTS 16

float4 _SeaWhaleBones[SEA_MOST_WHALES * SEA_WHALE_JOINTS];
float4 _SeaWhaleRounds[SEA_MOST_WHALES];
float4 _SeaWhaleBows[SEA_MOST_WHALES];
float4 _SeaWhalePrints[SEA_MOST_WHALE_PRINTS];
float4 _SeaWhales;

bool SeaHasWhales()
{
#ifdef SEA_WHALE
    return true;
#else
    return false;
#endif
}

static const float WhaleHeaps = 0.3, WhaleHeapFades = 2.1, WhaleHeapWide = 2.3, WhaleDips = 0.09, WhaleDipWide = 1.5, WhaleDipOut = 2.1;
static const float WhaleWashWide = 1.25, WhaleSlickLeft = 0.9, WhaleGlassOver = 1.08;

float WhaleBell(float d, float wide)
{
    return exp(-d * d / (wide * wide));
}

float WhaleNearest(float2 at, int whale, out float under, out float half_, out float along)
{
    float nearest = 1e9;
    under = 0.0;
    half_ = 0.0;
    along = 0.0;
    [loop] for (int i = 0; i + 1 < SEA_WHALE_JOINTS; i++)
    {
        float4 a = _SeaWhaleBones[whale * SEA_WHALE_JOINTS + i], b = _SeaWhaleBones[whale * SEA_WHALE_JOINTS + i + 1];
        float2 ab = b.xy - a.xy;
        float t = saturate(dot(at - a.xy, ab) / max(dot(ab, ab), 1e-4));
        float d = length(at - a.xy - ab * t) + 0.6 * max(lerp(a.z, b.z, t), 0.0);
        if (d >= nearest) continue;
        nearest = d;
        under = lerp(a.z, b.z, t);
        half_ = lerp(a.w, b.w, t);
        along = i + t;
    }
    return nearest - 0.6 * max(under, 0.0);
}

float SeaWhaleHeight(float2 xz)
{
    float high = 0.0;
    int whales = min((int)_SeaWhales.x, SEA_MOST_WHALES), prints = min((int)_SeaWhales.y, SEA_MOST_WHALE_PRINTS);
    [loop] for (int w = 0; w < whales; w++)
    {
        float4 round_ = _SeaWhaleRounds[w];
        float far = length(xz - round_.xy);
        if (far > round_.z) continue;
        float under, half_, along;
        float off = WhaleNearest(xz, w, under, half_, along);
        float fades = exp(-max(under, 0.0) / WhaleHeapFades) * (1.0 - smoothstep(round_.z * 0.7, round_.z, far));
        high += fades * round_.w * (WhaleHeaps * WhaleBell(off, WhaleHeapWide * round_.w) - WhaleDips * WhaleBell(off - WhaleDipOut * round_.w, WhaleDipWide * round_.w));
        float4 bow = _SeaWhaleBows[w];
        high += bow.z * WhaleBell(length(xz - bow.xy), bow.w);
    }
    [loop] for (int i = 0; i < prints; i++)
    {
        float4 p = _SeaWhalePrints[i];
        high += 0.05 * p.w * WhaleBell(length(xz - p.xy), p.z * 0.6);
    }
    return high;
}

float SeaWhaleWaves(float2 xz, inout float3 normal)
{
    if (_SeaWhales.x + _SeaWhales.y < 0.5) return 0.0;
    float high = SeaWhaleHeight(xz);
    const float e = 0.25;
    float2 slope = float2(SeaWhaleHeight(xz + float2(e, 0.0)) - SeaWhaleHeight(xz - float2(e, 0.0)), SeaWhaleHeight(xz + float2(0.0, e)) - SeaWhaleHeight(xz - float2(0.0, e))) / (2.0 * e);
    normal = normalize(normal - float3(slope.x, 0.0, slope.y));
    return high;
}

float SeaWhaleSlick(float2 xz, float ragged)
{
    float slick = 0.0;
    int prints = min((int)_SeaWhales.y, SEA_MOST_WHALE_PRINTS);
    [loop] for (int i = 0; i < prints; i++)
    {
        float4 p = _SeaWhalePrints[i];
        float d = length(xz - p.xy) / max(p.z, 0.1);
        slick = max(slick, p.w * (1.0 - smoothstep(0.72, 1.08, d + (ragged - 0.5) * 0.5)));
    }
    slick = saturate(slick * 1.6);
    int whales = min((int)_SeaWhales.x, SEA_MOST_WHALES);
    [loop] for (int w = 0; w < whales; w++)
    {
        float4 round_ = _SeaWhaleRounds[w];
        if (length(xz - round_.xy) > round_.z) continue;
        float under, half_, along;
        float off = WhaleNearest(xz, w, under, half_, along) / round_.w;
        float overHer = 1.0 - smoothstep(1.5, 3.3, off + (ragged - 0.5) * 0.8);
        float byDepth = smoothstep(-0.25, 0.2, under) * (1.0 - smoothstep(3.0, 7.0, under)) * lerp(1.0, 0.8, smoothstep(0.8, 2.2, under));
        slick = max(slick, WhaleGlassOver * overHer * byDepth);
    }
    return min(slick * WhaleSlickLeft, 0.97);
}

float SeaWhaleWash(float2 xz, float ragged, float holes)
{
    float wash = 0.0;
    int whales = min((int)_SeaWhales.x, SEA_MOST_WHALES);
    [loop] for (int w = 0; w < whales; w++)
    {
        float4 round_ = _SeaWhaleRounds[w];
        if (length(xz - round_.xy) > round_.z) continue;
        float under, half_, along;
        float off = WhaleNearest(xz, w, under, half_, along) - half_;
        float skin = 1.0 - smoothstep(-0.05, 0.3, under);
        float wide = WhaleWashWide * round_.w * (0.45 + 0.9 * ragged) * lerp(0.7, 1.5, saturate(along / 9.0));
        float line_ = 1.0 - smoothstep(0.0, wide, max(off, 0.0));
        wash = max(wash, skin * saturate(line_ * 1.35 - holes * (1.5 - 0.75 * line_ * line_)) * 0.9);
        float closing = smoothstep(-0.1, 0.35, under) * (1.0 - smoothstep(0.35, 1.5, under)) * (1.0 - smoothstep(0.2, 1.3 * round_.w, off));
        wash = max(wash, 0.75 * closing * saturate(1.15 - holes * 1.7) * ragged * 1.4);
    }
    return saturate(wash);
}

#endif
