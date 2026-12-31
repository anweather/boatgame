// A storm as one solid body, near and far (-cloud-fluff, StormsAfar.cs), and how it is drawn from some 24 to 76 km off: walked to its skin and not marched, for out there the weather map's
// texel is a tenth of a tower and a step of the march a third of one. The shape is four columns run together and leaning downwind under a lens of ice, lumped by two sizes of head (the clouds'
// fine noise); each look is walked to its skin in a few strides, bare of the noise till it is near, and the light asked by how the skin stands toward the sun a little way and a long way on. So
// folds hide and shade one another as a real tower's do, from every side. It has no floor and no foot: low down it goes soft into the air and into one grey veil of rain, which is gone at the
// sea's line. The air before it is the sky's own colour there, thickest low. It is drawn in the clouds' own pass (BeforeStormsAfar in SkyCommon.hlsl), behind every marched cloud: a part of the
// pixels a frame, kept with theirs, so it is as soft as they are and costs a part of what it would in the skybox. The march draws the same body near by (StormBody.hlsl), on a dark base with its
// rain under it, and comes in before this from 31 to 26 km; this goes from 26 to 24. (Until 25 December 2026 from 22 and 17: the first storm a new world shows stands 22 km off, and had no foot.)
// By day (AfarDay; the Day numbers) it is a white top over a slate foot with its rain down to the line, seen to 90 km; under a low sun and by night none of that is in it.
// Under a low sun what is low of a storm past 30 km is lost in the thick air there and its foot's ends are soft (the LowFoot numbers, brief 687): behind a nearer heap only the foot is seen, and it stood on the line like a red box.
#ifndef BOAT_STORM_AFAR
#define BOAT_STORM_AFAR

#include "StormShade.hlsl"

static const float AfarFrom = 24000.0;
static const float AfarWhole = 26000.0;
static const float AfarMarchGoes = 26000.0;
static const float AfarMarchGone = 31000.0;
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
static const int AfarSteps = 9, AfarBareSteps = 7, DaySteps = 16;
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
static const float DayGoes = 80000.0, DayGone = 90000.0, DayAirAway = 78000.0, DayAirHigh = 4500.0, DayAirLeast = 900.0, DayFootFrom = -250.0, DayFootTo = 250.0, DayFootRags = 1000.0;
static const float DaySoftLow = 110.0, DaySoftIced = 90.0, DaySoftLeast = 20.0, DaySunGain = 2.6, DayRainMost = 1.0, DayRainDark = 0.55, DayRainMeets = 30.0,
    DayRainFoot = 0.85, DayBaseDark = 0.16, DayBaseTo = 0.62, DayCrease = 0.62;
static const float DayAnvilOut = 0.85, DayAnvilLong = 1.3, DayAnvilThin = 0.9, DayDeckRain = 0.5;
static const float3 DayFootSlate = float3(0.8, 0.95, 1.18);
static const float LowFootLost = 5.0, LowFootLostFrom = 30000.0, LowFootLostWhole = 58000.0, LowFootLostHigh = 4000.0, LowFootEnds = 0.25, LowFootEndsGone = 1.0, LowFootEndsTo = 0.5;
static const float DayRainSides = 0.15, DayRainRags = 0.45, DayRainWide = 1.2, DayPinch = 0.45, DayHeadsTill = 900.0, DayShoulders = 0.1, DayFullLeast = 0.3,
    DayLumps = 1.0, DayAnvilJoins = 2.2, DayShadeTop = 0.36, DayCorners = 800.0, DayUnderIce = 0.55, DayIce = 1.5, DayFootLostFrom = 48000.0, DayFootLost = 84000.0,
        DayFootLostBy = 1.1, DayUnderDeck = 200.0;
static const float3 DayAirTakes = float3(0.8, 1.0, 1.22), DayRainSlate = float3(0.78, 0.95, 1.16);
static const float AfarFlashReach = 1700.0, AfarFlashWide = 0.05;
static const float AfarFlashGain = 0.9;
static const float AfarLumpsSmall = 0.6;
static const float StormAirAway = 52000.0;
static const float StormAirHigh = 9000.0;
static bool StormsAfarSeen = true;
static float AfarSeenAt = 1.0e7;

float3 TowerHeld(float3 l);
float3 GoldHeld(float3 c, float gold, float front);
float FacesTheSun(float mu);

float AfarDay(float3 sun)
{
    return smoothstep(AfarNoonFrom, AfarNoonWhole, sun.y) * _SunDisc;
}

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

float StormKept(float2 xz)
{
    float left = 1.0;
    [branch] if (_StormAfarWay.w > 0.0 && _CloudFluff > 0.0)
    {
        [loop] for (int k = 0; k < (int)_StormAfarWay.w; k++) left = min(left, StormKeptBy(k, length(xz - _StormAfar[k].xy) / max(_StormAfar[k].z, 1.0)));
    }
    return left;
}

float StormMarched(float2 xz)
{
    float left = 1.0;
    [branch] if (_StormAfarWay.w > 0.0 && _CloudFluff > 0.0)
    {
        [loop] for (int k = 0; k < (int)_StormAfarWay.w; k++) left = min(left, 1.0 - _StormAfar[k].w * smoothstep(AfarMarchGoes, AfarMarchGone, length(_StormAfar[k].xy - _WorldSpaceCameraPos.xz))
            * (1.0 - smoothstep(_StormAfar[k].z * AfarClearsFrom, _StormAfar[k].z * AfarClearsTo, length(xz - _StormAfar[k].xy))));
    }
    return left;
}

float AfarLoose(float3 at)
{
    return SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, at, 0.0).r;
}

#include "StormAfarShape.hlsl"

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

float AfarRainAt(float2 at, float radius, float runs, float slice, float day)
{
    float falls = saturate((_CloudBase - at.y) / _CloudBase), x = at.x + (_CloudBase - at.y) * AfarRainLeans * runs;
    float broad = AfarLoose(float3(x / 16000.0, 0.2, slice)), fine = AfarLoose(float3(x / 4200.0, at.y / 30000.0, slice + 0.5));
    return lerp(AfarRainMost, DayRainMost, day) * smoothstep(1.0, lerp(0.1, DayRainSides, day), abs(x) / (radius * lerp(AfarRainWide, DayRainWide,
        day)) + (broad - 0.4) * lerp(0.6, DayRainRags, day)) * lerp(0.75, 1.1, fine) * lerp(1.0, lerp(0.45, DayRainFoot, day), falls)
        * smoothstep(AfarFootTo, lerp(AfarFootFrom, DayFootTo, day), at.y - _CloudBase);
}

float3 AfarHeldLight(float3 l, float3 d, float3 sun)
{
    l = lerp(l, TowerHeld(max(l, 1e-4)), smoothstep(AfarNoonFrom, AfarNoonWhole, LightStands(sun)));
    [branch] if (_CloudGold.x > 0.0) l = GoldHeld(l, _CloudGold.x, FacesTheSun(dot(d, sun)));
    return l;
}

float3 AfarFlash(float3 p, float2 storm)
{
    if (_FlashColor.r <= 0.0) return 0.0;
    float off = length(float3(p.x + storm.x, p.y, p.z + storm.y) - _FlashPlace.xyz);
    return _FlashColor.rgb * _FlashColor.rgb / max(_FlashColor.a, 0.01) * (AfarFlashGain * (exp(-off / AfarFlashReach) + AfarFlashWide * exp(-off / (4.0 * AfarFlashReach))));
}

float4 AfarOver(float4 behind, float3 light, float share)
{
    return float4(behind.rgb * (1.0 - share) + light * share, behind.a * (1.0 - share));
}

float4 StormsAfar(float3 d, float3 sun, float3 haze, float3 air, float deck)
{
    float4 seen = float4(0.0, 0.0, 0.0, 1.0);
    if (_StormAfarWay.w <= 0.0 || _CloudFluff <= 0.0 || !StormsAfarSeen || SeaOfCloudSeen()) return seen;
    float level = max(length(d.xz), 1e-4), climbs = d.y / level, dips = HorizonDip(_WorldSpaceCameraPos.y);
    float low = (1.0 - smoothstep(AfarLowFrom, AfarLowTo, sun.y)) * _SunDisc;
    float held = min(1.0, AfarAirHeld * dot(haze, Luminance709) / max(dot(air, Luminance709), 1e-5));
    air = lerp(haze, lerp(haze * AfarAirHeld, air * held, smoothstep(0.2, 0.7, held)), smoothstep(0.0, 0.06, d.y));
    [branch] if (_Night.x > 0.001) air += NightGlowAt(d) * smoothstep(0.0, 0.06, d.y);
    float2 ahead = d.xz / level;
    float day = AfarDay(sun);
    int steps = day > 0.0 ? DaySteps : AfarSteps;
    float footSinks = (1.0 - day) * _SunDisc * (1.0 - saturate(_Night.x));
    [loop] for (int k = 0; k < (int)_StormAfarWay.w; k++)
    {
        float2 off = _StormAfar[k].xy - _WorldSpaceCameraPos.xz;
        float away = length(off);
        AfarStorm s = AfarStormOf(k);
        float2 toward = off / max(away, 1.0), side = float2(toward.y, -toward.x);
        float straight = dot(ahead, toward), shown = _StormAfar[k].w * StormAfarShare(away) * (1.0 - smoothstep(lerp(AfarGoes, DayGoes, day), lerp(AfarGone, DayGone, day), away));
        if (shown <= 0.0 || straight < 0.3) continue;
        float across = dot(ahead, side) / straight * away, high = _WorldSpaceCameraPos.y + climbs / straight * away + away * away * 0.5 / Earth;
        if (abs(across) > s.radius * (AfarIceReach + 1.0) * max(1.0, high / s.top) || high > s.top * AfarIceHighest || high < 0.0) continue;
        shown *= 1.0 - deck * smoothstep(_CloudBase - DayUnderDeck, _CloudBase, high);
        if (shown <= 0.0) continue;
        s.pixel = max(SkyPixelSpread * away, 15.0);
        float2 at = float2(across, high);
        float rise = saturate((high - _CloudBase) / (s.top - _CloudBase));
        float3 clear = exp(-lerp(AfarAirTakes, DayAirTakes, day) * (away / lerp(AfarAirAway, DayAirAway, day) * exp(-max(high, lerp(AfarAirLeast, DayAirLeast,
            day)) / lerp(AfarAirHigh, DayAirHigh, day)) + 0.08
            + day * DayFootLostBy * smoothstep(DayFootLostFrom, DayFootLost, away) * exp(-max(high, 0.0) / 2500.0)
            + footSinks * LowFootLost * smoothstep(LowFootLostFrom, LowFootLostWhole, away) * exp(-max(high, 0.0) / LowFootLostHigh)));
        shown *= 1.0 - footSinks * (1.0 - smoothstep(0.0, LowFootEndsTo, rise)) * smoothstep(LowFootEnds, LowFootEndsGone, abs(across) / s.radius);
        if (shown <= 0.0) continue;
        float back = saturate(dot(toward, sun.xz));
        float over = (climbs + dips) * away;
        float3 far = air * lerp(1.0, AfarAirDims, smoothstep(0.0, 0.35, rise) * back * low);
        float3 sunlight = SunAt(max(high, 1500.0), sun) * _CloudLight * lerp(AfarSunGain, DaySunGain, day), ambient = lerp(_AmbientBottom, _AmbientTop, 0.25 + 0.6 * rise);
        sunlight = lerp(sunlight, dot(sunlight, Luminance709), AfarSunPale * smoothstep(AfarNoonFrom, AfarNoonWhole, sun.y))
            * lerp(1.0, lerp(AfarLowFoot, lerp(AfarLowMiddle, AfarLowTop, smoothstep(0.35, 0.95, rise)), smoothstep(0.0, 0.45, rise)), low);
        ambient = dot(ambient, Luminance709) * lerp(AfarShade, AfarLowShade, low) * AfarSkyGain;
        float under = 0.0, ice = 0.0, meets = s.top * 0.97 / max(high, 1.0), inTower = 0.0, reaches = s.radius * AfarReaches + AfarLeans + 900.0;
        reaches /= max(1.0 - reaches / away, 0.4);
        [branch] if (meets < 2.0) ice = AfarIceAt(float2(across * meets, away * (meets - 1.0)), float2(dot(s.way, side), dot(s.way, toward)), s.radius, s.slice, s.pixel
            * away / max(high, 1.0), under);
        float4 sky = float4(0.0, 0.0, 0.0, 1.0);
        [branch] if (high < _CloudBase + AfarFootTo)
        {
            float rain = AfarRainAt(at, s.radius, dot(s.way, side), s.slice, day);
            float3 rainLight = ambient * lerp(lerp(AfarRainDark, 0.36, s.full), DayRainDark * DayRainSlate, day);
            sky = AfarOver(sky, lerp(far, lerp(rainLight, min(rainLight, haze * DayDeckRain), deck), clear * lerp(rain, 1.0, day) * smoothstep(0.0, lerp(900.0,
                DayRainMeets, day), over)), smoothstep(0.0, lerp(AfarRainHides, 1.0, day), rain) * s.rains * shown);
        }
        [branch] if (abs(across) < reaches && high > _CloudBase + AfarFootFrom - 400.0 && high < s.top * (1.0 + reaches / away) + 600.0)
        {
            float3 ray = float3(ahead.x, climbs + away / Earth, ahead.y) / straight, middle = float3(side.x * across, high, side.y * across), p = middle;
            float upTo = lerp(1.7 * s.radius, reaches, smoothstep(0.55, 0.65, rise)), t = -upTo, least = 1e6, best = t, before = t, stood = 1e6;
            bool bare = true;
            int asked = 0;
            [loop] for (int i = 0; i < AfarBareSteps + steps; i++)
            {
                asked += bare ? 0 : 1;
                if (asked > steps) break;
                float3 at_ = middle + ray * t;
                float out_ = AfarBody(s, at_);
                [branch] if (bare)
                {
                    float skin = out_ - AfarBareUpTo * AfarLumpy(s, high);
                    bare = i < AfarBareSteps - 1 && skin >= 0.0 && t <= upTo;
                    t += skin >= 0.0 && t <= upTo ? max(skin, AfarLeastStride) : 0.0;
                    continue;
                }
                out_ = AfarSkinOf(s, at_, out_);
                [branch] if (out_ < least)
                {
                    least = out_;
                    best = t;
                }
                [branch] if (out_ < 0.0)
                {
                    best = stood < 1e5 ? lerp(before, t, stood / (stood - out_)) : t;
                    break;
                }
                if (t > upTo) break;
                before = t;
                stood = out_;
                t += max(out_ * AfarStride, AfarLeastStride);
            }
            p = middle + ray * best;
            float iced = smoothstep(0.75, 1.0, rise), soft = s.pixel + lerp(AfarSoft, DaySoftLeast, day) + lerp(AfarSoftLow, DaySoftLow, day) * (1.0 - smoothstep(0.1,
                0.65, rise)) + lerp(AfarSoftIced, DaySoftIced, day) * iced;
            float finest = AfarHeadsOf(p.yzx, AfarHeadsFinest, s.pixel) * (1.0 - 0.8 * day * smoothstep(0.55, 0.85, rise));
            float cloud = smoothstep(reaches, reaches * 0.9, abs(across)) * smoothstep(soft, -soft * 0.2, least - AfarHeadsFinestHigh * AfarLumpy(s, high) * finest)
                * smoothstep(lerp(AfarFootFrom, DayFootFrom, day), lerp(AfarFootTo, DayFootTo, day), high - _CloudBase - day * DayCorners * smoothstep(0.55, 1.25,
                    abs(across) / s.radius) + lerp(AfarFootRags, DayFootRags, day) * (AfarLoose(float3(at / 9000.0, s.slice)) - 0.4));
            inTower = cloud * (1.0 - 0.6 * iced * (1.0 - day));
            [branch] if (cloud > 0.004)
            {
                float here = 0.0, own = 0.0, near = 0.0, mid = 0.0, wide = 0.0, high_ = 0.0;
                [loop] for (int b = 0; b < 5; b++)
                {
                    float3 asks = p + (b == 4 ? float3(0.0, 900.0, 0.0) : sun * (b == 0 ? 0.0 : b == 1 ? 450.0 : b == 2 ? 1700.0 : 4500.0));
                    float body = AfarBody(s, asks), skin = 0.0;
                    [branch] if (b < 3) skin = AfarSkinOf(s, asks, body);
                    own = b == 0 ? body : own;
                    here = b == 0 ? skin : here;
                    near = b == 1 ? skin : near;
                    mid = b == 2 ? skin : mid;
                    wide = b == 3 ? body : wide;
                    high_ = b == 4 ? body : high_;
                }
                float stands = own - here, up = clamp((high_ - stands - here) / 900.0 + stands / 1500.0, -1.0, 1.0);
                near = (near - here) / 450.0;
                mid = (mid - here) / 1700.0;
                wide /= 4500.0;
                float lit = lerp(lerp(lerp(AfarShadeLeast, 0.5, s.full), DayShadeTop, day * smoothstep(0.3, 0.85, rise)), 1.0, smoothstep(-900.0, 300.0,
                    stands) * smoothstep(-0.8, 1.0, near) * smoothstep(-0.7, 0.45, mid)) * lerp(smoothstep(-0.7, 0.25, wide), 1.0, day * DayUnderIce * smoothstep(0.3, 0.85, rise));
                float foot = lerp(lerp(AfarBaseDark, DayBaseDark, day), 1.0, smoothstep(-0.05, lerp(AfarBaseTo, DayBaseTo, day), rise));
                float3 l = sunlight * (lit * foot * (0.85 + 0.3 * finest)) + ambient * lerp(1.0, lerp(DayFootSlate, 1.0, smoothstep(0.0, DayBaseTo, rise)),
                    day) * (lerp(foot, 0.4 + 0.6 * foot, day) * (0.75 + 0.35 * up + 0.25 * finest));
                l *= lerp(lerp(lerp(AfarCrease, 0.85, s.full), DayCrease, day), 1.0, smoothstep(-900.0, 500.0, stands));
                [branch] if (_Afterglow.x > 0.0) l = lerp(l, lerp(AfarGlowBody * _Afterglow.z * (0.75 + 0.55 * up) * smoothstep(-1300.0, 900.0, stands), GlowOnHigh(d, sun, high),
                    smoothstep(0.1, 1.0, rise) * lerp(0.12, 0.85, saturate(0.5 + 0.5 * near) * smoothstep(-900.0, 700.0, stands))), _Afterglow.x);
                l += AfarFlash(p, _StormAfar[k].xy) * lerp(0.45, 1.0, smoothstep(-1100.0, 700.0, stands));
                sky = AfarOver(sky, lerp(far, AfarHeldLight(l, d, sun), clear * smoothstep(0.0, lerp(700.0, DayRainMeets, day), over)), cloud * shown);
                [branch] if (sky.a < 0.5) AfarSeenAt = min(AfarSeenAt, away);
            }
        }
        [branch] if (ice > 0.004)
        {
            float3 l = sunlight * lerp(0.8, 0.45, under) + ambient * lerp(1.0, 0.8, under);
            [branch] if (_Afterglow.x > 0.0) l = lerp(l, GlowOnHigh(d, sun, s.top), _Afterglow.x);
            sky = AfarOver(sky, lerp(far, AfarHeldLight(l, d, sun), clear), ice * s.iced * (1.0 - inTower) * lerp(1.0 - s.full, DayIce * smoothstep(0.0, 0.3, ice), day) * shown);
        }
        seen = float4(seen.rgb + seen.a * sky.rgb, seen.a * sky.a);
        if (seen.a < 0.01) break;
    }
    return seen;
}

#endif
