// The open sea's blue (-sea-blue, SeaBlue.cs, on since D65): the water's own colour as light come back up from deep inside it, strong
// and saturated, eased so an overcast sea is still blue; the sky mirrored only where a slope faces it; turquoise light through the thin
// top of a steep wave; and a low sun's glitter held to gold. Sea.shader's fragment calls these inside its _SeaBlue branches and nowhere
// else.
#ifndef BOAT_SEA_BLUE_INCLUDED
#define BOAT_SEA_BLUE_INCLUDED

float4 _SkyHere;
float _SunDim;
static float BlueBehind = 0.0, BlueShut = 0.0, BlueUp = 1.0;
float4 _Afterglow;
float4 _SunsetBlue;
half4 _SeaDusk;

static const half3 BlueLum = half3(0.2126, 0.7152, 0.0722);
static const half3 BlueDeep = half3(0.0125, 0.074, 0.172), BlueDull = half3(0.0155, 0.059, 0.14), BlueDullStirred = half3(0.0135, 0.059, 0.112);
static const float BlueNoonLight = 1.4, BlueEased = 0.2, BlueGainMost = 2.0, BlueNightKept = 0.32, BlueStormKept = 0.55;
static const float BlueSunLow = 0.03, BlueSunHigh = 0.3;
static const half3 BlueDusk = half3(0.0050, 0.0054, 0.0092), BlueBacks = half3(0.0, 0.0065, 0.0075), BlueAway = half3(0.0, 0.0055, 0.0125), BlueBehindLit = half3(0.003, 0.026, 0.031),
    BlueRose = half3(1.34, 0.91, 0.98);
static const float BlueMirrorNear = 0.45, BlueMirrorFrom = 0.08, BlueMirrorFull = 0.6, BlueMirrorMost = 0.6, BlueGrazingFull = 0.04, BlueGrazingNone = 0.3, BlueSoft = 0.22;
static const half3 BlueOverSand = half3(1.0, 1.3, 1.05), BlueThin = half3(0.11, 0.43, 0.62);
static const float BlueThinFrom = 0.3, BlueThinFull = 1.2, BlueThinSteepFrom = 0.07, BlueThinSteepFull = 0.24;
static const float BlueIntoEye = 2.6, BlueIntoSun = 0.8, BlueIntoLit = 0.42, BlueIntoDark = 0.62;
static const half3 BlueIntoTurn = half3(0.3, 0.1, 0.0), BlueStirred = half3(0.009, 0.084, 0.184);
static const float BlueLiftLow = 0.35, BlueLiftAway = 0.9, BlueLiftBehind = 0.42, BlueLiftHigh = 0.2;
static const half3 BlueSkyTint = half3(0.5, 1.01, 1.68), BlueSkyWarm = half3(2.3, 0.86, 0.36);
static const float BlueBehindFrom = 0.62, BlueBehindWhole = -0.55, BlueGreyFrom = 0.25, BlueGreyWhole = 0.5, BlueGreyHides = 0.88;
static const float BlueSkyGain = 1.75, BlueSkyFalls = 0.35, BlueWarmed = 0.7, BlueWarmFrom = 0.8, BlueWarmWhole = 0.98;
static const float BlueLowMirrors = 0.6, BlueBehindMirrors = 0.85, BlueRosy = 0.7, BlueLowGrazing = 0.3, BlueLowSunward = 0.06, BlueLowFrom = 0.2, BlueLowFull = 0.5, BlueGrazingMore = 1.55;
static const float BlueDarkFrom = 0.55, BlueDarkTaken = 0.5, BlueShoalKept = 0.8, BlueShoal = 2.0, BlueOpen = 14.0;
static const float BlueSkyTinted = 0.88, BlueDuskMirrors = 0.9, BlueDuskBacks = 0.6;
static const half3 BlueGold = half3(1.3, 0.83, 0.36), BlueCopper = half3(0.34, 0.18, 0.075), BlueMoonDim = half3(0.02, 0.032, 0.07), BlueMoon = half3(0.29, 0.36, 0.55);
static const half3 BlueSparkle = half3(0.3, 0.5, 0.58);
static const float BlueGlintHalf = 1.8, BlueGlintHalfHigh = 3.0, BlueMoonHalf = 0.35, BlueMoonGain = 22.0, BlueMoonLow = 0.4;
static const float BlueMoonHigh = 0.15, BlueMoonWide = 1.15, BlueMoonLine = 0.45, BlueGlintSeen = 0.05, BlueGlintWider = 3.0, BlueGlintWide = 1.9, BlueGlintLevel = 4.0, BlueGreySunMost = 0.36;

static const float BlueNightOver = 3.3, BlueNightBreeze = 6.5, BlueNightSoft = 0.15;
static const half3 BlueSlate = half3(0.034, 0.070, 0.084);
static const float BlueShutFrom = 0.2, BlueShutUnlit = -0.08, BlueShutWhole = 0.5, BlueDimFrom = 0.3, BlueDimWhole = 0.6, BlueGreyAbove = 1.35, BlueBlueAbove = 1.9, BlueThinShut = 0.12;

float BlueShutUnder(half3 above, float sunY)
{
    float grey = 1.0 - smoothstep(BlueGreyAbove, BlueBlueAbove, above.b / max(above.r * (1.0 + _SkyHere.w), 1e-3));
    float gloom = smoothstep(BlueShutFrom, BlueShutWhole, _SkyHere.x) * smoothstep(BlueShutUnlit, 0.0, sunY);
    float dimmed = smoothstep(BlueDimFrom, BlueDimWhole, 1.0 - _SunDim) * smoothstep(BlueSunLow, BlueSunHigh, sunY);
    return max(gloom, dimmed) * grey * (1.0 - saturate(_Night.x));
}

float BlueSunUp(float sunY)
{
    return max(smoothstep(BlueSunLow, BlueSunHigh, sunY), saturate(_Night.x));
}

float BlueInto(float2 slope, float3 v, float3 toSun)
{
    float2 toEye = v.xz / max(length(v.xz), 1e-4), sunward = toSun.xz / max(length(toSun.xz), 1e-4);
    float turned = -dot(slope, toEye), lit = -dot(slope, sunward) * length(toSun.xz);
    return clamp(turned * BlueIntoEye + lit * BlueIntoSun, -1.0, 1.0);
}

half3 BlueSeen(half3 wanted)
{
    if (_SunsetBlue.y <= 0.0) return wanted;
    float share = saturate(dot(wanted, BlueLum) / max(_SunsetBlue.z, 1e-3));
    float before = pow(max(share, 1e-5), 1.0 / (1.0 + _SunsetBlue.y));
    return wanted / max(pow(before, _SunsetBlue.y), _SunsetBlue.w);
}

float BlueDim(float gloom)
{
    return lerp(1.0, BlueNightKept, saturate(_Night.x)) * lerp(1.0, BlueStormKept, saturate(gloom));
}

half3 BlueLowWater(float into, float sunward)
{
    float glow = saturate(_Afterglow.x);
    return BlueSeen(BlueDusk * (1.0 + 0.5 * into) + BlueAway * ((1.0 - sunward) * (1.0 - glow)) + BlueBehindLit * ((1.0 + 0.6 * into) * BlueBehind * (1.0 - glow)) + BlueBacks *
        saturate(into) * lerp(1.0, BlueDuskBacks, glow));
}

half3 BlueWater(half3 light, float into, float stirred, float gloom, float sunward)
{
    float level = max(dot(light, BlueLum), 1e-3);
    float gain = min(pow(level / BlueNoonLight, -BlueEased), BlueGainMost);
    half3 white = lerp(light, level.xxx, 0.6);
    half3 water = lerp(lerp(BlueDull, BlueDullStirred, stirred), lerp(BlueDeep, BlueStirred, stirred), smoothstep(0.2, 0.7, level / BlueNoonLight)
        * (1.0 - saturate(gloom))) * (1.0 + into * BlueIntoTurn);
    float seen = 1.0 + into * (into > 0.0 ? BlueIntoLit : BlueIntoDark);
    half3 open = water * white * gain * seen * BlueDim(gloom);
    [branch] if (BlueUp < 1.0) open = lerp(BlueLowWater(into, sunward), open, BlueUp);
    [branch] if (BlueShut > 0.0) open = lerp(open, BlueSlate * light * seen, BlueShut);
    return open;
}

float2 BlueMean(float rough)
{
    return float2(5.0 * exp(-2.69 * rough), 1.0 / (1.0 + 22.7 * rough * sqrt(rough)));
}

float BlueShare(float soft, float2 meanFacets)
{
    return 0.02 + 0.98 * pow(saturate(1.0 - soft), meanFacets.x) * meanFacets.y;
}

float BlueRough(float speed)
{
    return _Ripple * sqrt(0.5 * (0.003 + 0.00512 * speed));
}

float BlueNightCalm()
{
    return min(BlueShare(BlueNightSoft, BlueMean(BlueRough(BlueNightBreeze))) / BlueShare(BlueNightSoft, BlueMean(BlueRough(_SeaWind.w))), 1.0);
}

float BlueMirror(float facing, float2 meanFacets, float into, float up, float sunward)
{
    float soft = 0.5 * (facing + sqrt(facing * facing + BlueSoft * BlueSoft));
    float share = BlueShare(soft, meanFacets);
    float grazing = 1.0 - smoothstep(BlueGrazingFull, BlueGrazingNone, up);
    float mirrored = min(share, BlueMirrorMost) * lerp(lerp(BlueMirrorNear, BlueGrazingMore, grazing), lerp(1.0, BlueGrazingMore, grazing),
        smoothstep(BlueMirrorFrom, BlueMirrorFull, share)) * (1.0 - 0.5 * max(into, 0.0));
    [branch] if (BlueUp < 1.0)
    {
        float low = share * lerp(lerp(lerp(lerp(BlueLowMirrors, BlueBehindMirrors, BlueBehind), BlueLowSunward, sunward), BlueDuskMirrors, saturate(_Afterglow.x)), 1.0,
            smoothstep(BlueLowFrom, BlueLowFull, share))
            + BlueLowGrazing * grazing * BlueBehind * (1.0 - saturate(_Afterglow.x)) * (1.0 - saturate(_Night.x));
        mirrored = lerp(low, mirrored, BlueUp);
    }
    return lerp(mirrored, share, BlueShut);
}

float3 BlueMirrored(float3 way, float into, float sunward)
{
    float lift = BlueLiftHigh;
    [branch] if (BlueUp < 1.0) lift = lerp(lerp(lerp(BlueLiftAway, BlueLiftBehind, BlueBehind), BlueLiftLow, sunward) * saturate(0.5 + into), BlueLiftHigh, BlueUp);
    return way + float3(0.0, lift, 0.0);
}

float BlueUnderDark(half3 sky, half3 up)
{
    float dark = 1.0 - saturate(dot(sky, BlueLum) / max(BlueDarkFrom * dot(up, BlueLum), 1e-3));
    return 1.0 - BlueDarkTaken * dark * BlueUp * (1.0 - saturate(_Night.x));
}

float BlueSunward(float3 way, float3 toSun)
{
    float2 lies = way.xz / max(length(way.xz), 1e-4), sun = toSun.xz / max(length(toSun.xz), 1e-4);
    float toward = dot(lies, sun);
    BlueBehind = smoothstep(BlueBehindFrom, BlueBehindWhole, toward) * (1.0 - 0.6 * smoothstep(BlueGreyFrom, BlueGreyWhole, _SkyHere.z));
    return smoothstep(BlueWarmFrom, BlueWarmWhole, toward);
}

half3 BlueLowSky(half3 sky, float level, float sunY, float sunward)
{
    float dusk = saturate(_Afterglow.x);
    sky = lerp(sky, level * BlueRose, BlueRosy * BlueBehind * (1.0 - dusk) * (1.0 - saturate(_Night.x)));
    return lerp(sky, lerp(lerp(sky, level * BlueSkyWarm, BlueWarmed * sunward), sky, dusk) * _SeaDusk.rgb, max(smoothstep(-0.05, 0.03, sunY), dusk));
}

half3 BlueSky(half3 sky, half3 light, float sunY, float sunward)
{
    [branch] if (BlueShut >= 1.0) return sky;
    float level = dot(sky, BlueLum), bright = max(dot(light, BlueLum), 1e-3);
    float gain = BlueSkyGain * min(pow(bright / BlueNoonLight, BlueSkyFalls), 1.0);
    half3 open = lerp(sky, level * BlueSkyTint, BlueSkyTinted) * lerp(gain, 1.0, saturate(_Night.x));
    [branch] if (BlueUp < 1.0) open = lerp(BlueLowSky(sky, level, sunY, sunward), open, BlueUp);
    return lerp(open, sky, BlueShut);
}

float BlueStarry()
{
    return saturate(_Night.x) * saturate(2.0 * _Night.y - 1.0);
}

half3 BlueByNight(half3 light, float3 toward, bool mirrored)
{
    float starry = BlueStarry();
    [branch] if (starry > 0.0)
    {
        float allowed = BlueNightOver * max(FarHazeWide(toward), 1e-4) * (mirrored ? BlueNightCalm() : 1.0);
        light *= lerp(1.0, min(allowed / max(dot(light, BlueLum), 1e-4), 1.0), starry);
    }
    return light;
}

half3 BlueCrest(half3 color, half3 light, float height, float steep, float into)
{
    float thin = smoothstep(BlueThinFrom, BlueThinFull, height) * smoothstep(BlueThinSteepFrom, BlueThinSteepFull, steep) * smoothstep(-0.1, 0.7, into) * BlueUp;
    float level = dot(light, BlueLum);
    float shut = BlueShut;
    return lerp(color, BlueThin * pow(level / BlueNoonLight, 1.0 - BlueEased * (1.0 - shut)) * lerp(1.0, BlueThinShut, shut), thin * 0.8);
}

float BlueFacets(float nh, float mss, float up)
{
    float level = 1.0 - smoothstep(0.02, 0.16, up), wide = mss * lerp(lerp(BlueGlintWide, BlueGlintWider, level), BlueMoonWide, saturate(_Night.x));
    float was = nh * nh * (mss - 1.0) + 1.0, is = nh * nh * (wide - 1.0) + 1.0;
    return wide / mss * was * was / (is * is) * lerp(1.3, BlueGlintLevel, level);
}

float BlueMoonPath(float3 v, float3 toMoon)
{
    float2 seen = -v.xz / max(length(v.xz), 1e-4), lies = toMoon.xz / max(length(toMoon.xz), 1e-4);
    float aside = acos(clamp(dot(seen, lies), -1.0, 1.0)) / lerp(BlueMoonLow, BlueMoonHigh, smoothstep(0.2, 0.85, toMoon.y));
    return exp(-aside * aside) * lerp(BlueMoonLine, 1.0, smoothstep(0.0, 0.05, v.y));
}

half3 BlueGlint(half3 color, half3 glint, half3 sun, float facing, float3 v, float3 toSun)
{
    float sunY = toSun.y;
    [branch] if (sunY < BlueGreySunMost)
        glint *= 1.0 - BlueGreyHides * smoothstep(BlueGreyFrom, BlueGreyWhole, _SkyHere.z) * smoothstep(0.02, 0.07, sunY)
            * (1.0 - smoothstep(0.14, BlueGreySunMost, sunY)) * (1.0 - saturate(_Night.x));
    glint *= saturate(facing) / (saturate(facing) + BlueGlintSeen);
    float strength = dot(glint, half3(0.5, 0.4, 0.1)), night = saturate(_Night.x), over = smoothstep(0.6, 0.95, sunY);
    half3 sunlit = color + glint * BlueSparkle;
    [branch] if (over < 1.0 && night < 1.0)
    {
        float high = smoothstep(0.06, 0.4, sunY), cover = strength / (strength + lerp(BlueGlintHalf, BlueGlintHalfHigh, high));
        half3 day = lerp(BlueGold, lerp(half3(1.0, 1.0, 1.0), sun / max(max(sun.r, max(sun.g, sun.b)), 1e-3), 0.35) * 1.1, high);
        half3 dim = lerp(BlueCopper, color + day * half3(0.1, 0.13, 0.16), high);
        sunlit = lerp(lerp(color, lerp(dim, day, cover), smoothstep(0.0, 0.35, cover)), sunlit, over);
    }
    [branch] if (night <= 0.0) return sunlit;
    float moon = strength * BlueMoonGain * BlueMoonPath(v, toSun), moonlit = moon * moon / (moon * moon + BlueMoonHalf * BlueMoonHalf), moonSoft = moon / (moon + BlueMoonHalf);
    return lerp(sunlit, color + lerp(BlueMoonDim, BlueMoon, moonlit) * moonSoft, night);
}

#endif
