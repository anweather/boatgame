// The sky's part of a storm over the sea (#1725, -storm-on-the-sea), compiled in by SKY_STORM only while one is about (StormOnTheSeaShown.cs). Under a great one the one bright thing is
// low over the water where the rain is thinnest before the open air: a grey-green light, the day outside come in under the base through rain and dark water-cloud, brighter the
// nearer that edge is. And where the rain strikes the sea its foot is pale with what it throws up.
#ifndef BOAT_STORM_WAY_OUT
#define BOAT_STORM_WAY_OUT

#ifdef SKY_STORM
static const float WayOutAway = 2600.0, WayOutHigh = 0.03, WayOutBright = 0.2, WayOutLeast = 0.012, WayOutWithin = 1.0, WayOutWhole = 0.82, WayOutRain = 0.89, WayOutTowers = 0.55;
static const float3 WayOutGreen = float3(0.74, 0.86, 0.72);
static const float3 FootGrey = float3(0.96, 1.0, 1.03);
static const float StormVeilWide = 20000.0, StormVeilFine = 6000.0, StormVeilLong = 15000.0, StormVeilThin = 10000.0;
static const float VeilRags = 14000.0, VeilThinnest = 0.15;
static const float FootHigh = 45.0, FootPale = 0.3, FootThick = 0.0016;

float3 StormWayOut(float3 d)
{
    float3 seen = 0.0;
    float level = max(length(d.xz), 1e-3);
    float2 ahead = d.xz / level;
    [loop] for (int k = 0; k < (int)_StormAfarWay.w; k++)
    {
        float2 off = _StormAfar[k].xy - _WorldSpaceCameraPos.xz;
        float wide = _StormAfar[k].z * WayOutRain, along = dot(off, ahead), aside = dot(off, off) - along * along, out_ = length(off) / wide;
        float under = (1.0 - smoothstep(WayOutWhole, WayOutWithin, out_)) * _StormAfar[k].w * _StormAfarLife[k].y;
        [branch] if (under <= 0.0) continue;
        float leaves = along + sqrt(max(wide * wide - aside, 0.0)), tall = StormTall(k) / 9000.0;
        float low = exp(-max(d.y, 0.0) / (WayOutHigh * (0.45 + 2.0 * _CloudBase / max(leaves, 1500.0)))), rags = 0.85 + 0.3 * Noise2((_WorldSpaceCameraPos.xz + ahead * leaves) / 9000.0, 0.23);
        seen += _HorizonColor * lerp(1.0, WayOutGreen, saturate(tall * 1.2 - WayOutTowers * 0.3)) * (under * low * rags * (WayOutBright * exp(-leaves / WayOutAway) + WayOutLeast));
    }
    return seen;
}

float StormFootThick(float y, float middle)
{
    return FootThick * exp(-max(y, 0.0) / FootHigh) * (0.35 + 0.65 * middle);
}

float StormFootPale(float y)
{
    return FootPale * exp(-max(y, 0.0) / FootHigh);
}

float2 StormVeilRags(float2 xz)
{
    float2 with_ = xz + _CloudWind.xz * 2.0 + _CloudBy.xz;
    float2 broad = float2(Noise2(with_ / StormVeilWide, 0.31), Noise2(with_ / StormVeilWide, 0.77)) - 0.5;
    float2 fine = float2(Noise2(with_ / StormVeilFine, 0.13), Noise2(with_ / StormVeilFine, 0.59)) - 0.5;
    return broad * VeilRags + fine * (VeilRags * 0.4);
}

float StormVeilThick(float2 xz)
{
    float2 with_ = xz + _CloudWind.xz * 2.0 + _CloudBy.xz;
    return lerp(VeilThinnest, 1.0, smoothstep(0.3, 0.65, Noise2(with_ / float2(StormVeilLong, StormVeilThin), 0.41)));
}

float3 StormFootLit()
{
    return dot(_AmbientTop, Luminance709) * FootGrey;
}

float StormShadeAfar(float2 xz, float3 sun)
{
    float left = 1.0;
    [loop] for (int k = 0; k < (int)_StormAfarWay.w; k++) left = min(left, 1.0 - StormHidesSun(k, xz, sun) * (1.0 - StormMarchedShare(k)));
    return left;
}
#else
float3 StormWayOut(float3 d) { return 0.0; }
float StormFootThick(float y, float middle) { return 0.0; }
float StormFootPale(float y) { return 0.0; }
float3 StormFootLit() { return 0.0; }
float2 StormVeilRags(float2 xz) { return 0.0; }
float StormVeilThick(float2 xz) { return 1.0; }
float StormShadeAfar(float2 xz, float3 sun) { return 1.0; }
#endif

#endif
