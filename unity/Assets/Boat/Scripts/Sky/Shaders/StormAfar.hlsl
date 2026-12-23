// A storm seen from some 20 to 70 km off (-cloud-fluff, StormsAfar.cs): drawn as one shape standing on the sea and not marched, for out there the weather map's texel is a tenth of a tower and a step of the march a third of one, so it stood as a box and then not at all. A tower swelling like a cauliflower, its anvil flat and crisp against the wind up there and drawn out thin and frayed the way the storm goes, a dark shelf under it and the rain hanging from that to the sea, all paling into the air with distance and height as the sun's side of it glows. HeapsDensity.hlsl lets the marched storm go over the same distances, storm by storm (StormMarched), and what cloud is marched before it hides it.
#ifndef BOAT_STORM_AFAR
#define BOAT_STORM_AFAR

static const int StormsAfarMost = 3;
float4 _StormAfar[3];
float4 _StormAfarWay;

static const float AfarFrom = 15000.0, AfarWhole = 21000.0, AfarGoes = 62000.0, AfarGone = 76000.0;
static const float AfarBroad = 21000.0, AfarFine = 7300.0, AfarFinest = 3900.0, AfarFinestShare = 0.42, AfarFinestReach = 0.4, AfarAnvilLong = 15000.0, AfarAnvilBack = 1.35, AfarAnvilThick = 0.42, AfarAnvilWindward = 0.12, AfarAnvilThin = 0.075, AfarDome = 0.055;
static const float AfarRelief = 330.0, AfarSunGain = 2.7, AfarSkyGain = 0.95, AfarGlowDims = 0.34, AfarBaseDark = 0.3, AfarShelfHigh = 0.075, AfarShelfWide = 1.28, AfarRainWide = 0.8, AfarRainMost = 0.62;
static const float AfarAirFrom = 9000.0, AfarAirTo = 78000.0, AfarAirMost = 0.85, AfarAirHighLess = 0.5;
static const float AfarMarchedWithin = 4000.0, AfarClearsFrom = 2.4, AfarClearsTo = 3.6;
static const float AfarSmooth = 0.6, AfarSmoothFine = 1.0, AfarRagged = 0.27, AfarMean = 0.3, AfarBroadShare = 1.6, AfarFineShare = 0.65;
static const float AfarNoonFrom = 0.15, AfarNoonWhole = 0.4;
static bool StormsAfarSeen = true;

float3 TowerHeld(float3 l);
float3 GoldHeld(float3 c, float gold, float front);
float FacesTheSun(float mu);

float StormAfarShare(float away)
{
    return smoothstep(AfarFrom, AfarWhole, away);
}

float StormMarched(float2 xz)
{
    float left = 1.0;
    [branch] if (_StormAfarWay.w > 0.0 && _CloudFluff > 0.0 && length(xz - _WorldSpaceCameraPos.xz) > AfarMarchedWithin)
    {
        [unroll] for (int k = 0; k < StormsAfarMost; k++) left = min(left, 1.0 - _StormAfar[k].w * StormAfarShare(length(_StormAfar[k].xy - _WorldSpaceCameraPos.xz))
            * (1.0 - smoothstep(_StormAfar[k].z * AfarClearsFrom, _StormAfar[k].z * AfarClearsTo, length(xz - _StormAfar[k].xy))));
    }
    return left;
}

float AfarLumps(float2 at, float size, float slice, float pixel, float smooth_)
{
    return SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(at / size, slice), max(log2(pixel * 64.0 / size), smooth_)).r - AfarMean;
}

struct AfarShape
{
    float cloud, rain, rise, side, lumps;
};

AfarShape AfarShapeAt(float2 at, float radius, float top, float runs, float slice, float pixel)
{
    AfarShape o;
    float base = _CloudBase, rise = (at.y - base) / (top - base);
    float broad = AfarLumps(at, AfarBroad, slice, pixel, AfarSmooth), fine = AfarLumps(at + 700.0, AfarFine, slice + 0.31, pixel, AfarSmoothFine);
    float lumps = broad * AfarBroadShare + fine * AfarFineShare + AfarLumps(at + 1900.0, AfarFinest, slice + 0.57, pixel, 0.0) * AfarFinestShare, soft = max(pixel * 1.5, 110.0);
    float leans = runs * radius * 0.45 * rise * rise;
    float wide = radius * (0.96 - 0.36 * saturate(rise) + 0.2 * smoothstep(0.6, 0.9, rise)) + lumps * radius * AfarRagged;
    float tower = smoothstep(-soft, soft, wide - abs(at.x - leans)) * smoothstep(-0.01, 0.015, rise);
    float shelf = smoothstep(-soft * 2.0, soft * 2.0, radius * AfarShelfWide + lumps * radius * 0.35 - abs(at.x)) * smoothstep(-0.012, 0.004, rise + lumps * 0.012) * (1.0 - smoothstep(0.35, 1.0, (rise / AfarShelfHigh + lumps * 0.5) / max(1.35 - abs(at.x) / (radius * AfarShelfWide), 0.1)));
    float along = (runs < 0.0 ? -at.x : at.x) , reach = AfarAnvilLong * abs(runs) + radius * 1.9, back = radius * AfarAnvilBack;
    float part = saturate((along + back) / (reach + back));
    float roof = top * (1.0 - 0.035 * part) + top * AfarDome * exp(-(at.x - leans) * (at.x - leans) / (radius * radius * 0.3)) * (1.0 + lumps * 0.6);
    tower *= 1.0 - smoothstep(roof - soft, roof + soft * 0.4, at.y);
    float combed = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(at.x / 34000.0, at.y / 5200.0, slice + 0.6), max(log2(pixel * 64.0 / 5200.0), 1.5)).r - AfarMean;
    float under = roof - top * (along < 0.0 ? lerp(AfarAnvilThick, AfarAnvilWindward, saturate(-along / back)) : lerp(AfarAnvilThick, AfarAnvilThin, pow(saturate(along / reach), 0.65))) * (1.0 + lumps * 0.5);
    float anvil = smoothstep(under - top * 0.07 * (0.6 + part), under + top * 0.09, at.y + combed * top * 0.04) * (1.0 - smoothstep(roof - soft, roof + soft * 0.4, at.y));
    anvil *= smoothstep(-back - soft, -back + radius * 0.22, along + lumps * radius * 0.3 - (1.0 - saturate((at.y - under) / max(roof - under, 1.0))) * radius * 0.45) * (1.0 - smoothstep(0.42, 1.0, part + combed * 0.9 * part));
    o.cloud = max(max(tower, shelf), anvil);
    o.rise = saturate(rise);
    o.side = clamp((at.x - leans) / max(wide, radius * 0.4), -1.0, 1.0) * (1.0 - 0.7 * anvil * (1.0 - tower));
    o.lumps = lumps;
    float hang = saturate((base * 1.3 - at.y) / (base * 0.5));
    float streaks = 0.75 + 0.5 * (SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3((at.x + at.y * 0.5 * runs) / 5200.0, 0.2, slice), 1.5).r);
    o.rain = hang * smoothstep(radius * AfarRainWide * 1.15, radius * AfarRainWide * 0.45, abs(at.x + (base - at.y) * 0.6 * runs) + broad * radius * 0.5) * AfarRainMost * streaks;
    return o;
}

float3 StormsAfar(float3 d, float3 sun, float3 sky, float3 behind)
{
    if (_StormAfarWay.w <= 0.0 || _CloudFluff <= 0.0 || !StormsAfarSeen || SeaOfCloudSeen()) return sky;
    float level = max(length(d.xz), 1e-4);
    float2 ahead = d.xz / level;
    [loop] for (int k = 0; k < (int)_StormAfarWay.w; k++)
    {
        float2 off = _StormAfar[k].xy - _WorldSpaceCameraPos.xz;
        float away = length(off), radius = _StormAfar[k].z;
        float2 toward = off / max(away, 1.0), side = float2(toward.y, -toward.x);
        float straight = dot(ahead, toward), shown = _StormAfar[k].w * StormAfarShare(away) * (1.0 - smoothstep(AfarGoes, AfarGone, away));
        if (shown <= 0.0 || straight < 0.3) continue;
        float across = dot(ahead, side) / straight * away, high = _WorldSpaceCameraPos.y + d.y / level / straight * away + away * away * 0.5 / Earth;
        float top = _StormAfarWay.z * lerp(0.8, 1.0, saturate((radius - 1700.0) / 3500.0));
        if (abs(across) > AfarAnvilLong + radius * 2.2 || high > top * 1.12 || high < 0.0) continue;
        float runs = dot(_StormAfarWay.xy, side), pixel = max(SkyPixelSpread * away, 15.0), slice = frac(dot(_StormAfar[k].xy, float2(1.3e-6, 2.1e-6)) + k * 0.37);
        AfarShape shape = AfarShapeAt(float2(across, high), radius, top, runs, slice, pixel);
        float air = AfarAirMost * smoothstep(AfarAirFrom, AfarAirTo, away) * (1.0 - AfarAirHighLess * smoothstep(1500.0, 8000.0, high));
        [branch] if (shape.rain > 0.004)
        {
            float3 grey = dot(lerp(_AmbientBottom, _AmbientTop, 0.4), Luminance709) * float3(0.4, 0.46, 0.56);
            sky = lerp(sky, lerp(grey, behind, saturate(air * 1.05)), saturate(shape.rain) * shown);
        }
        [branch] if (shape.cloud > 0.004)
        {
            float2 sunFlat = sun.xz / max(length(sun.xz), 1e-4);
            float aside = dot(sunFlat, side) * length(sun.xz), front = -dot(sunFlat, toward) * length(sun.xz);
            float faces = shape.side * aside + sqrt(1.0 - shape.side * shape.side) * front + (0.25 + 0.5 * shape.rise) * max(sun.y, 0.0);
            float2 nearer = float2(aside, max(sun.y, 0.15)) * AfarRelief;
            float relief = shape.lumps - AfarLumps(float2(across, high) + nearer, AfarBroad, slice, pixel, AfarSmooth) * AfarBroadShare - AfarLumps(float2(across, high) + nearer + 700.0, AfarFine, slice + 0.31, pixel, AfarSmoothFine) * AfarFineShare
                - AfarLumps(float2(across, high) + nearer * AfarFinestReach + 1900.0, AfarFinest, slice + 0.57, pixel, 0.0) * AfarFinestShare;
            float lit = smoothstep(-0.45, 1.15, faces + relief * 1.9) * lerp(AfarBaseDark, 1.0, smoothstep(0.02, 0.3, shape.rise));
            float rim = pow(saturate(-front), 3.0) * exp(-abs(1.0 - shape.cloud) * 2.0) * (1.0 - smoothstep(0.5, 1.0, shape.cloud));
            float3 l = SunAt(max(high, 4000.0), sun) * _CloudLight * (lit * AfarSunGain * 0.5 + rim) + lerp(_AmbientBottom, _AmbientTop, shape.rise) * (AfarSkyGain * lerp(1.0, AfarGlowDims, _Afterglow.x))
                * lerp(AfarBaseDark, 1.0, smoothstep(0.0, 0.35, shape.rise)) * clamp(0.85 + 1.2 * relief, 0.5, 1.4);
            [branch] if (_FlashColor.r > 0.0) l += _FlashColor.rgb * FlashGain * exp(-length(_FlashPlace.xz - _StormAfar[k].xy) / radius) * exp(-abs(high - 4000.0) / 3000.0) * 0.5;
            l = lerp(l, TowerHeld(max(l, 1e-4)), smoothstep(AfarNoonFrom, AfarNoonWhole, LightStands(sun)));
            [branch] if (_CloudGold.x > 0.0) l = GoldHeld(l, _CloudGold.x, FacesTheSun(dot(d, sun)));
            sky = lerp(sky, lerp(l, behind, air), shape.cloud * shown);
        }
    }
    return sky;
}

#endif
