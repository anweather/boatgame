// A storm as one solid body, near and far (-cloud-fluff, StormsAfar.cs), and how it is drawn from some 15 to 76 km off: walked to its skin and not marched, for out there the weather map's
// texel is a tenth of a tower and a step of the march a third of one. The shape is four columns run together and leaning downwind under a lens of ice, lumped by two sizes of head (the clouds'
// fine noise); each look is walked to its skin in a few strides, bare of the noise till it is near, and the light asked by how the skin stands toward the sun a little way and a long way on. So
// folds hide and shade one another as a real tower's do, from every side. It has no floor and no foot: low down it goes soft into the air and into one grey veil of rain, which is gone at the
// sea's line. The air before it is the sky's own colour there, thickest low. It is drawn in the clouds' own pass (BeforeStormsAfar in SkyCommon.hlsl), behind every marched cloud: a part of the
// pixels a frame, kept with theirs, so it is as soft as they are and costs a part of what it would in the skybox. The march draws the same body near by (StormBody.hlsl) and comes in before
// this from 22 to 17 km; this goes from 17 to 15.
#ifndef BOAT_STORM_AFAR
#define BOAT_STORM_AFAR

static const int StormsAfarMost = 4;
float4 _StormAfar[4];
float4 _StormAfarLife[4];
float4 _StormAfarWay;

static const float AfarFrom = 15000.0;
static const float AfarWhole = 17000.0;
static const float AfarMarchGoes = 17000.0;
static const float AfarMarchGone = 22000.0;
static const float AfarFullFrom = 34000.0;
static const float AfarFullWhole = 21000.0;
static const float AfarFullLeast = 0.1;
static const float AfarFullMost = 0.35;
static const float AfarGoes = 62000.0;
static const float AfarGone = 76000.0;
static const float AfarTexels = 32.0;
static const float AfarHeads = 9000.0;
static const float AfarHeadsFine = 3300.0;
static const float AfarHeadsFinest = 1150.0;
static const float AfarHeadsHigh = 1700.0;
static const float AfarHeadsFineHigh = 420.0;
static const float AfarHeadsFinestHigh = 170.0;
static const float AfarHeadsMiddle = 0.55;
static const float AfarAnvilOut = 0.55, AfarAnvilLong = 1.25, AfarAnvilWide = 1.05, AfarAnvilThick = 0.12, AfarLumpsIced = 0.36, AfarLumpsFull = 0.75, AfarBareUpTo = 1100.0;
static const int AfarSteps = 9, AfarBareSteps = 7;
static const float AfarStride = 0.7, AfarLeastStride = 260.0, AfarLeans = 2500.0, AfarJoins = 0.22, AfarReaches = 2.0;
static const float AfarSoft = 60.0, AfarSoftLow = 420.0, AfarSoftIced = 260.0, AfarFootFrom = -900.0, AfarFootTo = 1300.0, AfarFootRags = 1500.0;
static const float AfarIceReach = 2.5, AfarIceBack = 0.9, AfarIceWide = 1.35, AfarIceWider = 0.35, AfarIceMost = 0.6, AfarIceHighest = 2.6;
static const float AfarSunGain = 1.7, AfarSunPale = 0.85, AfarSkyGain = 1.15, AfarBaseDark = 0.3, AfarBaseTo = 0.3;
static const float AfarRainWide = 0.95, AfarRainMost = 0.7, AfarRainLeans = 0.55, AfarRainDark = 0.3, AfarRainHides = 0.5;
static const float AfarAirAway = 62000.0, AfarAirHigh = 6000.0, AfarAirLeast = 2200.0;
static const float3 AfarAirTakes = float3(0.75, 1.0, 1.4);
static const float AfarAirHeld = 1.15, AfarLowFrom = 0.02, AfarLowTo = 0.22, AfarShadeLeast = 0.22, AfarCrease = 0.4;
static const float3 AfarAirDims = float3(0.5, 0.6, 0.95);
static const float3 AfarLowFoot = float3(0.42, 0.3, 0.42);
static const float3 AfarLowMiddle = float3(1.0, 0.78, 0.74);
static const float3 AfarLowTop = float3(1.15, 1.3, 1.45);
static const float3 AfarLowShade = float3(0.72, 0.62, 0.92);
static const float3 AfarGlowBody = float3(0.05, 0.022, 0.055);
static const float3 AfarShade = float3(0.7, 0.9, 1.3);
static const float AfarClearsFrom = 1.7, AfarClearsTo = 2.5;
static const float AfarNoonFrom = 0.15, AfarNoonWhole = 0.4;
static const float AfarFlashReach = 1700.0, AfarFlashWide = 0.05;
static const float AfarFlashGain = 0.9;
static const float AfarShowerHigh = 0.4;
static const float AfarYoungHigh = 0.45;
static const float AfarLumpsSmall = 0.6;
static const float StormAirAway = 52000.0;
static const float StormAirHigh = 9000.0;
static const float AfarShowerWide = 1900.0;
static const float AfarTowerWide = 3000.0;
static bool StormsAfarSeen = true;
static float AfarSeenAt = 1.0e7;

float3 TowerHeld(float3 l);

float StormAfarShare(float away)
{
    return smoothstep(AfarFrom, AfarWhole, away);
}

float StormMarchedShare(int k)
{
    return 1.0 - smoothstep(AfarMarchGoes, AfarMarchGone, length(_StormAfar[k].xy - _WorldSpaceCameraPos.xz));
}

float StormKeptBy(int k, float out_)
{
    return 1.0 - _StormAfar[k].w * (1.0 - smoothstep(AfarClearsFrom, AfarClearsTo, out_));
}

float StormKeptAmong(float2 xz)
{
    float left = 1.0;
    [loop] for (int k = 0; k < StormsAfarMost; k++) left = min(left, StormKeptBy(k, length(xz - _StormAfar[k].xy) / max(_StormAfar[k].z, 1.0)));
    return left;
}

float StormKept(float2 xz)
{
    float left = 1.0;
    [branch] if (_StormAfarWay.w > 0.0 && _CloudFluff > 0.0) left = StormKeptAmong(xz);
    return left;
}

float StormMarched(float2 xz)
{
    float left = 1.0;
    [branch] if (_StormAfarWay.w > 0.0 && _CloudFluff > 0.0)
    {
        [loop] for (int k = 0; k < StormsAfarMost; k++) left = min(left, 1.0 - _StormAfar[k].w * smoothstep(AfarMarchGoes, AfarMarchGone, length(_StormAfar[k].xy - _WorldSpaceCameraPos.xz))
            * (1.0 - smoothstep(_StormAfar[k].z * AfarClearsFrom, _StormAfar[k].z * AfarClearsTo, length(xz - _StormAfar[k].xy))));
    }
    return left;
}

float AfarLoose(float3 at)
{
    return SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, at, 0.0).r;
}

struct AfarStorm
{
    float2 way, iceMiddle, leans, headsLod;
    float3 lensPer, lensTwicePer;
    float4 wide, roof, cap, standsX, standsZ;
    float radius, top, slice, pixel, full, iced, rains, tall, joins, narrows, narrowsBy, swells, iceUnder, lumps, shelf, shelfWide, shelfThick, tallPer, sharp;
};

static const float4 AfarColumnsRound = float4(0.0, -0.58, 0.5, 0.3), AfarColumnsOver = float4(0.0, 0.0, -0.4, 0.7), AfarColumnsCap = float4(0.2, 0.3, 0.26, 0.2);
static const float ShelfWide = 0.3, ShelfThick = 330.0, ShelfFromWide = 2000.0, ShelfWholeWide = 3000.0;

float AfarFull(float away)
{
    return lerp(AfarFullLeast, AfarFullMost, smoothstep(AfarFullFrom, AfarFullWhole, away));
}

AfarStorm AfarSeenBy(AfarStorm s, float pixel)
{
    s.pixel = pixel;
    s.headsLod = max(log2(pixel * AfarTexels / float2(AfarHeads, AfarHeadsFine)), 0.0);
    return s;
}

float AfarOne(int k) { return step(-1.0, _StormAfar[k].z); }

AfarStorm AfarStormOf(int k)
{
    AfarStorm s;
    s.full = AfarFull(length(_StormAfar[k].xy - _WorldSpaceCameraPos.xz));
    s.radius = _StormAfar[k].z;
    s.way = _StormAfarWay.xy;
    s.top = _CloudBase + (_StormAfarWay.z * AfarOne(k) - _CloudBase) * lerp(AfarShowerHigh, 1.0, smoothstep(AfarShowerWide, AfarTowerWide, s.radius)) * lerp(1.0, 0.94, s.full)
        * lerp(AfarYoungHigh, 1.0, _StormAfarLife[k].x);
    s.iced = _StormAfarLife[k].z;
    s.rains = _StormAfarLife[k].y;
    s.slice = frac(dot(_StormAfar[k].xy, float2(1.3e-6, 2.1e-6)) + k * 0.37);
    s = AfarSeenBy(s, 15.0);
    s.tall = s.top - _CloudBase;
    s.joins = s.radius * AfarJoins;
    float2 round_ = float2(cos(s.slice * 6.283), sin(s.slice * 6.283)) * s.radius;
    s.standsX = AfarColumnsRound * round_.x - AfarColumnsOver * round_.y;
    s.standsZ = AfarColumnsRound * round_.y + AfarColumnsOver * round_.x;
    s.wide = s.radius * lerp(float4(0.92, 0.5, 0.48, 0.42), float4(1.04, 0.56, 0.58, 0.54), s.full);
    s.narrows = s.radius * lerp(0.24, 0.42, s.full);
    s.narrowsBy = 1.0 / lerp(0.6, 0.95, s.full);
    s.swells = s.radius * lerp(0.14, 0.06, s.full);
    s.roof = float4(s.top, _CloudBase + s.tall * lerp(float3(0.72, 0.54, 0.33), float3(0.72, 0.66, 0.5), s.full));
    s.cap = s.tall * AfarColumnsCap;
    float3 lens = float3(s.radius * lerp(AfarAnvilLong, 0.95, s.full), s.tall * AfarAnvilThick, s.radius * lerp(AfarAnvilWide, 0.75, s.full));
    s.iceUnder = s.top - lens.y;
    s.iceMiddle = s.way * (s.radius * AfarAnvilOut * lerp(0.15, 1.0, s.iced));
    s.lensPer = 1.0 / (lens * lerp(0.45, 1.0, s.iced));
    s.lensTwicePer = s.lensPer * s.lensPer;
    s.leans = s.way * (AfarLeans * AfarOne(k));
    s.tallPer = 1.0 / s.tall;
    s.sharp = 0.5 / s.joins;
    s.shelfWide = ShelfWide * 0.45 * s.radius;
    s.shelfThick = ShelfThick * s.rains;
    s.lumps = lerp(AfarLumpsSmall, 1.0, smoothstep(AfarShowerWide, AfarTowerWide + 700.0, s.radius)) * lerp(1.0, AfarLumpsFull, s.full);
    s.shelf = smoothstep(0.15, 0.6, s.rains) * smoothstep(ShelfFromWide, ShelfWholeWide, s.radius);
    return s;
}

float AfarHeadsOf(float3 p, float size, float pixel)
{
    return SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, p / size, max(log2(pixel * AfarTexels / size), 0.0)).r - AfarHeadsMiddle;
}

float AfarOf(float4 four, float4 at) { return four.x * at.x + four.y * at.y + four.z * at.z + four.w * at.w; }

float AfarColumn(float before, float2 from, float y, float wide, float roof, float cap, float joins, float sharp)
{
    float deep = (length(float2(length(from) / wide, max(y - roof + cap, 0.0) / cap)) - 1.0) * wide, share = saturate(0.5 + (before - deep) * sharp);
    return lerp(before, deep, share) - joins * share * (1.0 - share);
}

float AfarBody(AfarStorm s, float3 p)
{
    float rise = saturate((p.y - _CloudBase) * s.tallPer);
    float2 from = p.xz - s.leans * rise;
    float4 wide = s.wide;
    wide.x += s.swells * smoothstep(0.7, 0.98, rise) - s.narrows * smoothstep(0.0, 1.0, rise * s.narrowsBy);
    float out_ = 1e6;
    [loop] for (int column = 0; column < 4; column++)
    {
        float4 at = float4(column == 0, column == 1, column == 2, column == 3);
        out_ = AfarColumn(out_, from + float2(AfarOf(s.standsX, at), AfarOf(s.standsZ, at)), p.y, AfarOf(wide, at), AfarOf(s.roof, at), AfarOf(s.cap, at), s.joins, s.sharp);
    }
    float2 lies = from - s.iceMiddle;
    float3 in_ = float3(dot(lies, s.way), p.y - s.iceUnder, lies.y * s.way.x - lies.x * s.way.y);
    float far = length(in_ * s.lensPer), anvil = far * (far - 1.0) / max(length(in_ * s.lensTwicePer), 1e-6), share = saturate(0.5 + (out_ - anvil) * s.sharp);
    return lerp(out_, anvil, share) - s.joins * share * (1.0 - share);
}

float AfarLumpy(AfarStorm s, float y)
{
    return s.lumps * lerp(1.0, AfarLumpsIced, smoothstep(0.68, 0.9, (y - _CloudBase) * s.tallPer));
}

float2 AfarSkinHeads(AfarStorm s, float3 p)
{
    return float2(SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, p / AfarHeads + s.slice, s.headsLod.x).r, SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, p.zxy / AfarHeadsFine, s.headsLod.y).r)
        - AfarHeadsMiddle;
}

float AfarSkinOf(float solid, float lumpy, float2 heads)
{
    return solid - lumpy * (AfarHeadsHigh * heads.x + AfarHeadsFineHigh * heads.y);
}

float AfarSkin(AfarStorm s, float3 p)
{
    return AfarSkinOf(AfarBody(s, p), AfarLumpy(s, p.y), AfarSkinHeads(s, p));
}

float AfarLooseAt(float3 at, float size, float pixel)
{
    return SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, at, max(log2(pixel * 64.0 / size), 0.0)).r - 0.4;
}

float AfarIceOf(float2 lies, float2 way, float radius, float broad, float streaks, float fine, out float thick)
{
    float along = dot(lies, way), across = lies.y * way.x - lies.x * way.y, part = along / (radius * (along > 0.0 ? AfarIceReach : AfarIceBack));
    float aside = across / (radius * (AfarIceWide + AfarIceWider * saturate(part))), off = sqrt(part * part + aside * aside);
    float left = 1.0 - off + broad * 0.34 - (0.24 * streaks + 0.12 * fine) * smoothstep(0.3, 0.9, off);
    thick = saturate(left * 1.35 + 0.8 * streaks + 0.35 * fine + 0.8 * broad);
    return AfarIceMost * smoothstep(0.0, 0.55, left);
}

float AfarIceAt(float2 lies, float2 way, float radius, float slice, float pixel, out float thick)
{
    float along = dot(lies, way), across = lies.y * way.x - lies.x * way.y;
    float broad = AfarLooseAt(float3(along / 26000.0, across / 21000.0, slice + 0.1), 21000.0, pixel), streaks = AfarLooseAt(float3(along / 15000.0, across / 7500.0, slice + 0.6), 7500.0, pixel),
        fine = AfarLooseAt(float3(along / 5200.0, across / 2000.0, slice + 0.2), 2000.0, pixel);
    return AfarIceOf(lies, way, radius, broad, streaks, fine, thick);
}

float AfarRainAt(float2 at, float radius, float runs, float slice)
{
    float falls = saturate((_CloudBase - at.y) / _CloudBase), x = at.x + (_CloudBase - at.y) * AfarRainLeans * runs;
    float broad = AfarLoose(float3(x / 16000.0, 0.2, slice)), fine = AfarLoose(float3(x / 4200.0, at.y / 30000.0, slice + 0.5));
    return AfarRainMost * smoothstep(1.0, 0.1, abs(x) / (radius * AfarRainWide) + (broad - 0.4) * 0.6) * lerp(0.75, 1.1, fine) * lerp(1.0, 0.45, falls)
        * smoothstep(AfarFootTo, AfarFootFrom, at.y - _CloudBase);
}

float3 AfarHeldLight(float3 l, float held, GoldOnRay gold)
{
    l = lerp(l, TowerHeld(max(l, 1e-4)), held);
    [branch] if (_CloudGold.x > 0.0) l = GoldHeld(l, _CloudGold.x, gold);
    return l;
}

float3 AfarFlash(float3 p, float2 storm)
{
    if (_FlashColor.r <= 0.0) return 0.0;
    float off = length(float3(p.x + storm.x, p.y, p.z + storm.y) - _FlashPlace.xyz);
    return _FlashColor.rgb * _FlashColor.rgb * (AfarFlashGain * (exp(-off / AfarFlashReach) + AfarFlashWide * exp(-off / (4.0 * AfarFlashReach))));
}

float4 AfarOver(float4 behind, float3 light, float share)
{
    return float4(behind.rgb * (1.0 - share) + light * share, behind.a * (1.0 - share));
}

float4 StormsAfar(float3 d, float3 sun, float3 haze, float3 air)
{
    float4 seen = float4(0.0, 0.0, 0.0, 1.0);
    if (_StormAfarWay.w <= 0.0 || _CloudFluff <= 0.0 || !StormsAfarSeen || SeaOfCloudSeen()) return seen;
    float level = max(length(d.xz), 1e-4), climbs = d.y / level, dips = HorizonDip(_WorldSpaceCameraPos.y);
    float low = (1.0 - smoothstep(AfarLowFrom, AfarLowTo, sun.y)) * _SunDisc;
    float held = min(1.0, AfarAirHeld * dot(haze, Luminance709) / max(dot(air, Luminance709), 1e-5));
    air = lerp(haze, lerp(haze * AfarAirHeld, air * held, smoothstep(0.2, 0.7, held)), smoothstep(0.0, 0.06, d.y));
    [branch] if (_Night.x > 0.001) air += NightGlowAt(d) * smoothstep(0.0, 0.06, d.y);
    float2 ahead = d.xz / level;
    float gilded = smoothstep(AfarNoonFrom, AfarNoonWhole, LightStands(sun)), pales = AfarSunPale * smoothstep(AfarNoonFrom, AfarNoonWhole, sun.y);
    float3 shadeTint = lerp(AfarShade, AfarLowShade, low) * AfarSkyGain;
    GoldOnRay gold = GoldOnRayOf(FacesTheSun(dot(d, sun)));
    float glows = GlowToward(d, sun);
    [loop] for (int k = 0; k < (int)_StormAfarWay.w; k++)
    {
        float2 off = _StormAfar[k].xy - _WorldSpaceCameraPos.xz;
        float away = length(off);
        AfarStorm s = AfarStormOf(k);
        float2 toward = off / max(away, 1.0), side = float2(toward.y, -toward.x);
        float straight = dot(ahead, toward), shown = _StormAfar[k].w * StormAfarShare(away) * (1.0 - smoothstep(AfarGoes, AfarGone, away));
        if (shown <= 0.0 || straight < 0.3) continue;
        float across = dot(ahead, side) / straight * away, high = _WorldSpaceCameraPos.y + climbs / straight * away + away * away * 0.5 / Earth;
        if (abs(across) > s.radius * (AfarIceReach + 1.0) * max(1.0, high / s.top) || high > s.top * AfarIceHighest || high < 0.0) continue;
        s = AfarSeenBy(s, max(SkyPixelSpread * away, 15.0));
        float2 at = float2(across, high);
        float rise = saturate((high - _CloudBase) / (s.top - _CloudBase));
        float3 clear = exp(-AfarAirTakes * (away / AfarAirAway * exp(-max(high, AfarAirLeast) / AfarAirHigh) + 0.08));
        float back = saturate(dot(toward, sun.xz));
        float over = (climbs + dips) * away;
        float3 far = air * lerp(1.0, AfarAirDims, smoothstep(0.0, 0.35, rise) * back * low);
        float3 sunlight = SunAt(max(high, 1500.0), sun) * _CloudLight * AfarSunGain, ambient = lerp(_AmbientBottom, _AmbientTop, 0.25 + 0.6 * rise);
        sunlight = lerp(sunlight, dot(sunlight, Luminance709), pales)
            * lerp(1.0, lerp(AfarLowFoot, lerp(AfarLowMiddle, AfarLowTop, smoothstep(0.35, 0.95, rise)), smoothstep(0.0, 0.45, rise)), low);
        ambient = dot(ambient, Luminance709) * shadeTint;
        float under = 0.0, ice = 0.0, meets = s.top * 0.97 / max(high, 1.0), inTower = 0.0, reaches = s.radius * AfarReaches + AfarLeans + 900.0;
        reaches /= max(1.0 - reaches / away, 0.4);
        [branch] if (meets < 2.0) ice = AfarIceAt(float2(across * meets, away * (meets - 1.0)), float2(dot(s.way, side), dot(s.way, toward)), s.radius, s.slice, s.pixel
            * away / max(high, 1.0), under);
        float4 sky = float4(0.0, 0.0, 0.0, 1.0);
        [branch] if (high < _CloudBase + AfarFootTo)
        {
            float rain = AfarRainAt(at, s.radius, dot(s.way, side), s.slice);
            sky = AfarOver(sky, lerp(far, ambient * lerp(AfarRainDark, 0.36, s.full), clear * rain * smoothstep(0.0, 900.0, over)), smoothstep(0.0, AfarRainHides, rain) * s.rains * shown);
        }
        [branch] if (abs(across) < reaches && high > _CloudBase + AfarFootFrom - 400.0 && high < s.top * (1.0 + reaches / away) + 600.0)
        {
            float3 ray = float3(ahead.x, climbs + away / Earth, ahead.y) / straight, middle = float3(side.x * across, high, side.y * across), p = middle;
            float upTo = lerp(1.7 * s.radius, reaches, smoothstep(0.55, 0.65, rise)), t = -upTo, least = 1e6, best = t, before = t, stood = 1e6;
            bool bare = true;
            float bareUpTo = AfarBareUpTo * AfarLumpy(s, high);
            int walked = 0;
            [loop] for (int j = 0; j < AfarBareSteps + AfarSteps; j++)
            {
                float3 stop = middle + ray * t;
                float body = AfarBody(s, stop), off_ = body - bareUpTo;
                [branch] if (bare && off_ >= 0.0 && t <= upTo)
                {
                    t += max(off_, AfarLeastStride);
                    bare = j < AfarBareSteps - 1;
                }
                else
                {
                    bare = false;
                    float out_ = AfarSkinOf(body, AfarLumpy(s, stop.y), AfarSkinHeads(s, stop));
                    [flatten] if (out_ < least)
                    {
                        least = out_;
                        best = t;
                    }
                    [flatten] if (out_ < 0.0) best = stood < 1e5 ? lerp(before, t, stood / (stood - out_)) : t;
                    walked++;
                    if (out_ < 0.0 || t > upTo || walked >= AfarSteps) break;
                    before = t;
                    stood = out_;
                    t += max(out_ * AfarStride, AfarLeastStride);
                }
            }
            p = middle + ray * best;
            float iced = smoothstep(0.75, 1.0, rise), soft = s.pixel + AfarSoft + AfarSoftLow * (1.0 - smoothstep(0.1, 0.65, rise)) + AfarSoftIced * iced;
            float finest = AfarHeadsOf(p.yzx, AfarHeadsFinest, s.pixel);
            float cloud = smoothstep(reaches, reaches * 0.9, abs(across)) * smoothstep(soft, -soft * 0.2, least - AfarHeadsFinestHigh * AfarLumpy(s, high) * finest)
                * smoothstep(AfarFootFrom, AfarFootTo, high - _CloudBase + AfarFootRags * (AfarLoose(float3(at / 9000.0, s.slice)) - 0.4));
            inTower = cloud * (1.0 - 0.6 * iced);
            [branch] if (cloud > 0.004)
            {
                float2 headsHere = AfarSkinHeads(s, p), headsNear = AfarSkinHeads(s, p + sun * 450.0), headsMid = AfarSkinHeads(s, p + sun * 1700.0);
                float here = 0.0, stands = 0.0, near = 0.0, mid = 0.0, up = 0.0, wide = 0.0;
                [loop] for (int ask = 0; ask < 5; ask++)
                {
                    float3 at_ = p + (ask == 3 ? float3(0.0, 900.0, 0.0) : sun * (ask == 1 ? 450.0 : ask == 2 ? 1700.0 : ask == 4 ? 4500.0 : 0.0));
                    float body = AfarBody(s, at_), skin = AfarSkinOf(body, AfarLumpy(s, at_.y), ask == 0 ? headsHere : ask == 1 ? headsNear : headsMid);
                    here = ask == 0 ? skin : here;
                    stands = ask == 0 ? body - skin : stands;
                    near = ask == 1 ? (skin - here) / 450.0 : near;
                    mid = ask == 2 ? (skin - here) / 1700.0 : mid;
                    up = ask == 3 ? clamp((body - stands - here) / 900.0 + stands / 1500.0, -1.0, 1.0) : up;
                    wide = ask == 4 ? body / 4500.0 : wide;
                }
                float lit = lerp(lerp(AfarShadeLeast, 0.5, s.full), 1.0, smoothstep(-900.0, 300.0, stands) * smoothstep(-0.8, 1.0, near) * smoothstep(-0.7, 0.45, mid)) * smoothstep(-0.7, 0.25, wide);
                float foot = lerp(AfarBaseDark, 1.0, smoothstep(-0.05, AfarBaseTo, rise));
                float3 l = sunlight * (lit * foot * (0.85 + 0.3 * finest)) + ambient * (foot * (0.75 + 0.35 * up + 0.25 * finest));
                l *= lerp(lerp(AfarCrease, 0.85, s.full), 1.0, smoothstep(-900.0, 500.0, stands));
                [branch] if (_Afterglow.x > 0.0) l = lerp(l, lerp(AfarGlowBody * _Afterglow.z * (0.75 + 0.55 * up) * smoothstep(-1300.0, 900.0, stands), GlowOnHighOf(glows, high),
                    smoothstep(0.1, 1.0, rise) * lerp(0.12, 0.85, saturate(0.5 + 0.5 * near) * smoothstep(-900.0, 700.0, stands))), _Afterglow.x);
                l += AfarFlash(p, _StormAfar[k].xy) * lerp(0.45, 1.0, smoothstep(-1100.0, 700.0, stands));
                sky = AfarOver(sky, lerp(far, AfarHeldLight(l, gilded, gold), clear * smoothstep(0.0, 700.0, over)), cloud * shown);
                [branch] if (sky.a < 0.5) AfarSeenAt = min(AfarSeenAt, away);
            }
        }
        [branch] if (ice > 0.004)
        {
            float3 l = sunlight * lerp(0.8, 0.45, under) + ambient * lerp(1.0, 0.8, under);
            [branch] if (_Afterglow.x > 0.0) l = lerp(l, GlowOnHighOf(glows, s.top), _Afterglow.x);
            sky = AfarOver(sky, lerp(far, AfarHeldLight(l, gilded, gold), clear), ice * s.iced * (1.0 - inTower) * (1.0 - s.full) * shown);
        }
        seen = float4(seen.rgb + seen.a * sky.rgb, seen.a * sky.a);
        if (seen.a < 0.01) break;
    }
    return seen;
}

#endif
