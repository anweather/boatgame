// A storm seen from some 20 to 70 km off (-cloud-fluff, StormsAfar.cs): drawn as one shape standing on the sea and not marched, for out there the weather map's texel is a
// tenth of a tower and a step of the march a third of one, so it stood as a box and then not at all. A tower of a few columns run together, its skin heads upon heads (three
// reads of the clouds' fine noise, and their slope lit by the sun), broken at its edge; over it the ice, laid as the level sheet it is and so seen from beneath, streaked
// along the wind up there and thin at its rim; a dark flat floor, also seen from beneath, and rain leaning from it; blue grey in the shade and paler the farther off. From
// 34 to 20 km it fills out to the marched storm's own shape, so that the march can grow before it (22 to 17 km) and it can go behind (17 to 15). HeapsDensity.hlsl lets the
// marched storm go over the same distances, storm by storm (StormMarched), and what cloud is marched before it hides it.
#ifndef BOAT_STORM_AFAR
#define BOAT_STORM_AFAR

static const int StormsAfarMost = 3;
float4 _StormAfar[3];
float4 _StormAfarWay;

static const float AfarFrom = 15000.0, AfarWhole = 17000.0, AfarMarchGoes = 17000.0, AfarMarchGone = 22000.0, AfarFullFrom = 34000.0, AfarFullWhole = 20000.0, AfarGoes = 62000.0, AfarGone = 76000.0;
static const float AfarHeads = 11000.0, AfarHeadsFine = 2900.0, AfarHeadsFinest = 800.0, AfarHeadsHigh = 2300.0, AfarHeadsFineHigh = 420.0, AfarHeadsFinestHigh = 85.0,
    AfarTexels = 32.0, AfarRound = 0.46, AfarOut = 0.85, AfarBends = 0.24, AfarJoins = 0.24;
static const float AfarWaist = 0.24, AfarFlares = 0.22, AfarLeans = 2500.0;
static const float AfarIceReach = 2.35, AfarIceBack = 0.75, AfarIceWide = 1.3, AfarIceWider = 0.3, AfarIceMost = 0.96, AfarIceHighest = 2.6;
static const float AfarSunGain = 1.7, AfarSunPale = 0.85, AfarSkyGain = 1.2, AfarCrease = 0.6, AfarGlowDims = 0.34, AfarBaseDark = 0.2, AfarBaseTo = 0.2;
static const float AfarRainWide = 0.72, AfarRainMost = 0.88, AfarRainLeans = 0.55;
static const float AfarAirFrom = 5000.0, AfarAirFalls = 44000.0, AfarAirLow = 1.3, AfarAirHigh = 0.6, AfarAirMost = 0.92;
static const float3 AfarFringe = float3(1.0, 2.2, 5.0);
static const float3 AfarShade = float3(0.7, 0.9, 1.3);
static const float AfarMarchedWithin = 4000.0, AfarClearsFrom = 2.4, AfarClearsTo = 3.6;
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
        [unroll] for (int k = 0; k < StormsAfarMost; k++) left = min(left, 1.0 - _StormAfar[k].w * smoothstep(AfarMarchGoes, AfarMarchGone, length(_StormAfar[k].xy - _WorldSpaceCameraPos.xz))
            * (1.0 - smoothstep(_StormAfar[k].z * AfarClearsFrom, _StormAfar[k].z * AfarClearsTo, length(xz - _StormAfar[k].xy))));
    }
    return left;
}

float AfarDomes(float3 at, float size, float pixel)
{
    float v = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, at / size, max(log2(pixel * AfarTexels / size), 0.0)).r;
    return sqrt(saturate(v * (2.0 - v)) + 0.06) - 0.03;
}

float3 AfarHeadsAt(float2 at, float3 aside, float3 above, float slice, float pixel)
{
    return float3(AfarDomes(float3(at.x + aside.x, at.y + above.x, slice * AfarHeads), AfarHeads, pixel),
        AfarDomes(float3((at.x + aside.y) * 0.8 - (at.y + above.y) * 0.6, (at.x + aside.y) * 0.6 + (at.y + above.y) * 0.8, slice * AfarHeadsFine), AfarHeadsFine, pixel),
        AfarDomes(float3(at.y + above.z, at.x + aside.z, slice * AfarHeadsFinest), AfarHeadsFinest, pixel));
}

float AfarLoose(float3 at)
{
    return SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, at, 0.0).r;
}

struct AfarTower
{
    float deep;
    float3 out_;
};

AfarTower AfarColumn(AfarTower before, float2 at, float foot, float wide, float roof, float cap, float joins)
{
    float2 from = float2((at.x - foot) / wide, max(at.y - roof + cap, 0.0) / cap);
    float off = length(from), deep = wide * (1.0 - off), share = saturate(0.5 + 0.5 * (deep - before.deep) / joins);
    AfarTower o;
    o.deep = lerp(before.deep, deep, share) + joins * share * (1.0 - share);
    o.out_ = lerp(before.out_, float3(from, sqrt(saturate(1.0 - off * off)) + 0.12), share);
    return o;
}

AfarTower AfarTowerAt(float2 at, float radius, float top, float runs, float slice, float full)
{
    float tall = top - _CloudBase, rise = saturate((at.y - _CloudBase) / tall), leans = runs * AfarLeans, many = frac(slice * 7.3), side = many < 0.5 ? -1.0 : 1.0, joins = radius * AfarJoins;
    AfarTower o;
    o.deep = -1e6;
    o.out_ = float3(0.0, 0.0, 1.0);
    o = AfarColumn(o, at, leans * rise, radius * (lerp(0.84, 1.06, full) - lerp(AfarWaist, 0.42, full) * smoothstep(0.0, 0.7, rise) + AfarFlares * smoothstep(0.68, 0.98, rise)), top,
        tall * 0.2, joins);
    o = AfarColumn(o, at, side * radius * 0.5 + leans * 0.2, radius * lerp(0.52, 0.6, full), _CloudBase + tall * lerp(0.5 + 0.2 * many, 0.8, full), tall * 0.36, joins);
    o = AfarColumn(o, at, -side * radius * 0.6 + leans * 0.1, radius * lerp(0.42, 0.5, full), _CloudBase + tall * lerp(0.36 - 0.14 * many, 0.55, full), tall * 0.26, joins);
    return AfarColumn(o, at, side * radius * 0.9, radius * 0.26, _CloudBase + tall * 0.2, tall * 0.13, joins);
}

float AfarBaseAt(float2 at, float base, float slice, float pixel)
{
    float rag = (AfarLoose(float3(at.x / 5200.0, at.y / 2600.0, slice)) - 0.4) * 420.0 + (AfarLoose(float3(at.x / 1300.0, at.y / 1000.0, slice + 0.4)) - 0.4) * 160.0;
    return smoothstep(-90.0 - pixel, 90.0 + pixel, at.y - base + rag);
}

float AfarLooseAt(float3 at, float size, float pixel)
{
    return SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, at, max(log2(pixel * 64.0 / size), 0.0)).r - 0.4;
}

float AfarIceAt(float2 lies, float2 way, float radius, float slice, float pixel, out float thick)
{
    float along = dot(lies, way), across = lies.y * way.x - lies.x * way.y, part = along / (radius * (along > 0.0 ? AfarIceReach : AfarIceBack));
    float aside = across / (radius * (AfarIceWide + AfarIceWider * saturate(part))), off = sqrt(part * part + aside * aside);
    float broad = AfarLooseAt(float3(along / 26000.0, across / 21000.0, slice + 0.1), 21000.0, pixel), streaks = AfarLooseAt(float3(along / 15000.0, across / 7500.0, slice + 0.6), 7500.0, pixel),
        fine = AfarLooseAt(float3(along / 5200.0, across / 2000.0, slice + 0.2), 2000.0, pixel);
    float left = 1.0 - off + broad * 0.34 - (0.24 * streaks + 0.12 * fine) * smoothstep(0.3, 0.9, off);
    thick = saturate(left * 1.35 + 0.8 * streaks + 0.35 * fine + 0.8 * broad);
    return AfarIceMost * smoothstep(0.0, 0.55, left);
}

float AfarRainAt(float2 at, float radius, float runs, float slice, float full)
{
    float falls = saturate((_CloudBase - at.y) / _CloudBase), x = at.x + (_CloudBase - at.y) * AfarRainLeans * runs;
    float shafts = AfarLoose(float3(x / 7000.0, 0.2, slice)), fine = AfarLoose(float3(x / 1500.0, at.y / 30000.0, slice + 0.5));
    float wide = smoothstep(1.0, lerp(0.25, 0.7, full), abs(x) / (radius * AfarRainWide) + (shafts - 0.4) * 0.7);
    return AfarRainMost * wide * lerp(0.55 + 0.9 * shafts * fine + 0.3 * fine, 1.1, 0.8 * full) * lerp(1.0, lerp(0.18, 0.7, full), falls * falls) * step(at.y, _CloudBase * 1.15);
}

float3 AfarHeldLight(float3 l, float3 d, float3 sun)
{
    l = lerp(l, TowerHeld(max(l, 1e-4)), smoothstep(AfarNoonFrom, AfarNoonWhole, LightStands(sun)));
    [branch] if (_CloudGold.x > 0.0) l = GoldHeld(l, _CloudGold.x, FacesTheSun(dot(d, sun)));
    return l;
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
        if (abs(across) > radius * (AfarIceReach + 1.0) * max(1.0, high / top) || high > top * AfarIceHighest || high < 0.0) continue;
        float runs = dot(_StormAfarWay.xy, side), pixel = max(SkyPixelSpread * away, 15.0), slice = frac(dot(_StormAfar[k].xy, float2(1.3e-6, 2.1e-6)) + k * 0.37);
        float2 at = float2(across, high);
        float rise = saturate((high - _CloudBase) / (top - _CloudBase));
        float air = AfarAirMost * (1.0 - exp(-max(away - AfarAirFrom, 0.0) / AfarAirFalls * lerp(AfarAirLow, AfarAirHigh, saturate(high / 9000.0))));
        float2 sunFlat = sun.xz / max(length(sun.xz), 1e-4);
        float3 toSun = float3(dot(sunFlat, side) * length(sun.xz), sun.y, -dot(sunFlat, toward) * length(sun.xz));
        float3 sunlight = SunAt(max(high, 4000.0), sun) * _CloudLight * AfarSunGain, ambient = lerp(_AmbientBottom, _AmbientTop, 0.25 + 0.6 * rise);
        sunlight = lerp(sunlight, dot(sunlight, Luminance709), AfarSunPale * smoothstep(AfarNoonFrom, AfarNoonWhole, sun.y));
        ambient = dot(ambient, Luminance709) * AfarShade * (AfarSkyGain * lerp(1.0, AfarGlowDims, _Afterglow.x));
        float3 far = lerp(behind, dot(behind, Luminance709) * AfarShade, 0.5 * saturate(-toSun.z)), l;
        float full = smoothstep(AfarFullFrom, AfarFullWhole, away), under = 0.0, ice = 0.0, meets = top * 0.97 / max(high, 1.0);
        [branch] if (meets < 2.0) ice = AfarIceAt(float2(across * meets, away * (meets - 1.0)), float2(runs, dot(_StormAfarWay.xy, toward)), radius, slice, pixel * away / max(high, 1.0), under);
        float rain = AfarRainAt(at, radius, runs, slice, full);
        [branch] if (rain > 0.004) sky = lerp(sky, lerp(ambient * 0.36, behind, air), rain * shown);
        float inTower = 0.0, tips = max(_CloudBase - _WorldSpaceCameraPos.y, 0.0) * radius / away;
        float lies = (across * across) / (radius * radius * 1.06) + (high - _CloudBase) * (high - _CloudBase) / max(tips * tips, 1.0);
        float floor_ = smoothstep(1.2, 0.55, lies + 1.1 * (AfarLoose(float3(at.x / 3100.0, at.y / 900.0, slice + 0.8)) - 0.4)) * smoothstep(20.0, 120.0, tips);
        [branch] if (floor_ > 0.004) sky = lerp(sky, lerp(ambient * (AfarBaseDark + 0.08), behind, 0.85 * air), 0.92 * floor_ * shown);
        [branch] if (abs(across) < radius * 1.9 && high > _CloudBase - 500.0)
        {
            float3 steps = max(pixel, float3(AfarHeads, AfarHeadsFine, AfarHeadsFinest) / 40.0), tall = float3(AfarHeadsHigh, AfarHeadsFineHigh, AfarHeadsFinestHigh);
            float3 heads = AfarHeadsAt(at, 0.0, 0.0, slice, pixel);
            float bends = 0.5 * (AfarLoose(float3(at / 16000.0, slice + 0.7)) + AfarLoose(float3(at.yx / 21000.0, slice + 0.35))) - 0.4;
            AfarTower tower = AfarTowerAt(at + radius * AfarBends * float2(0.3 * (heads.x - 0.6) + 1.2 * bends, 0.3 * (heads.y - 0.6) - bends), radius, top, runs, slice, full);
            float iced = smoothstep(0.72, 0.97, rise), soft = pixel * 0.9 + 70.0 + 420.0 * iced * iced, cloud = smoothstep(-soft, soft, tower.deep + AfarOut * dot(heads - 0.62,
                tall * AfarFringe)) * AfarBaseAt(at, _CloudBase + 0.25 * tips, slice, pixel);
            inTower = cloud * (1.0 - 0.85 * iced);
            [branch] if (cloud > 0.004)
            {
                float3 aside = (AfarHeadsAt(at, steps, 0.0, slice, pixel) - heads) / steps, above = (AfarHeadsAt(at, 0.0, steps, slice, pixel) - heads) / steps;
                float3 body = normalize(tower.out_), n = normalize(body - AfarRound * (1.0 - 0.6 * iced) * float3(dot(aside, tall), dot(above, tall), 0.0));
                float broad = dot(body, toSun), lit = smoothstep(-0.55, 1.0, dot(n, toSun)) * smoothstep(-0.4, 0.3, broad + 0.6 * (heads.x - 0.6)) * lerp(0.5, 1.0, smoothstep(0.35,
                    0.8, 0.65 * heads.x + 0.35 * heads.y));
                float open = lerp(1.0 - AfarCrease, 1.0, saturate(0.5 * heads.x + 0.4 * heads.y + 0.25 * heads.z)), foot = smoothstep(-0.03, AfarBaseTo, rise + 0.22 * (heads.x - 0.6));
                float rim = pow(saturate(-toSun.z), 3.0) * (1.0 - smoothstep(0.0, 500.0, tower.deep + dot(heads - 0.62, tall)));
                l = sunlight * (lit * open * lerp(AfarBaseDark, 1.0, foot) + 0.5 * rim) + ambient * (lerp(open, 1.15 * open * open, 0.6) * (0.75 + 0.5 * n.y + 0.25 * dot(n.xy,
                    body.xy)) * lerp(AfarBaseDark, 1.0, foot));
                [branch] if (_FlashColor.r > 0.0) l += _FlashColor.rgb * FlashGain * exp(-length(_FlashPlace.xz - _StormAfar[k].xy) / radius) * exp(-abs(high - 4000.0) / 3000.0) * 0.5;
                sky = lerp(sky, lerp(AfarHeldLight(l, d, sun), far, air), cloud * shown);
            }
        }
        [branch] if (ice > 0.004)
        {
            float through = pow(saturate(-toSun.z), 2.0);
            l = sunlight * lerp(0.8, 0.36 + 0.25 * through, under) + ambient * lerp(1.0, 0.75, under);
            l = AfarHeldLight(l, d, sun);
            sky = lerp(sky, lerp(l, far, air), ice * (1.0 - inTower) * shown);
        }
    }
    return sky;
}

#endif
