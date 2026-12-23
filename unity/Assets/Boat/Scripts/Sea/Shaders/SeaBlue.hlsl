// The open sea's blue (-sea-blue, SeaBlue.cs, off by default): the water's own colour as light come back up from deep inside it, strong and saturated, eased so an overcast sea is still blue; the sky mirrored only where a slope faces it; turquoise light through the thin top of a steep wave; and a low sun's glitter held to gold. Sea.shader's fragment calls these inside its _SeaBlue branches and nowhere else.
#ifndef BOAT_SEA_BLUE_INCLUDED
#define BOAT_SEA_BLUE_INCLUDED

float _SeaBlue;
float4 _SunsetBlue;

static const half3 BlueLum = half3(0.2126, 0.7152, 0.0722);
static const half3 BlueDeep = half3(0.0125, 0.074, 0.172), BlueDull = half3(0.011, 0.056, 0.158);
static const float BlueNoonLight = 1.4, BlueEased = 0.72, BlueGainMost = 4.0;
static const float BlueSunLow = 0.03, BlueSunHigh = 0.3;
static const half3 BlueDusk = half3(0.0050, 0.0054, 0.0092);
static const float BlueMirrorNear = 0.35, BlueMirrorFrom = 0.08, BlueMirrorFull = 0.6, BlueMirrorMost = 0.6, BlueGrazingFull = 0.04, BlueGrazingNone = 0.24, BlueSoft = 0.22;
static const half3 BlueThin = half3(0.11, 0.43, 0.62);
static const float BlueThinFrom = 0.7, BlueThinFull = 1.4, BlueThinSteepFrom = 0.1, BlueThinSteepFull = 0.3;
static const float BlueIntoEye = 2.6, BlueIntoSun = 0.8, BlueIntoLit = 0.22, BlueIntoDark = 0.5;
static const half3 BlueIntoTurn = half3(0.3, 0.1, 0.0), BlueStirred = half3(0.006, 0.079, 0.17);
static const float BlueLiftLow = 0.35, BlueLiftHigh = 0.35;
static const half3 BlueSkyTint = half3(0.68, 1.03, 1.42), BlueSkyWarm = half3(2.0, 0.8, 0.36);
static const float BlueSkyGain = 1.6, BlueSkyEased = 0.45, BlueWarmed = 0.6, BlueLowFrom = 0.12, BlueLowFull = 0.6;
static const float BlueSkyTinted = 0.85;
static const half3 BlueGold = half3(1.12, 0.68, 0.27), BlueCopper = half3(0.36, 0.13, 0.045);
static const half3 BlueSparkle = half3(0.3, 0.5, 0.58);
static const float BlueGlintHalf = 2.2, BlueGlintSeen = 0.12;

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

half3 BlueWater(half3 light, float sunY, float into, float stirred)
{
    float level = max(dot(light, BlueLum), 1e-3);
    float gain = min(pow(level / BlueNoonLight, -BlueEased), BlueGainMost);
    half3 white = lerp(light, level.xxx, 0.6);
    half3 water = lerp(BlueDull, lerp(BlueDeep, BlueStirred, stirred), smoothstep(0.2, 0.7, level / BlueNoonLight)) * (1.0 + into * BlueIntoTurn);
    float seen = 1.0 + into * (into > 0.0 ? BlueIntoLit : BlueIntoDark);
    return lerp(BlueSeen(BlueDusk * (1.0 + 0.5 * into)), water * white * gain * seen, BlueSunUp(sunY));
}

float BlueMirror(float facing, float sigma, float into, float up, float sunY)
{
    float soft = 0.5 * (facing + sqrt(facing * facing + BlueSoft * BlueSoft));
    float share = 0.02 + 0.98 * pow(saturate(1.0 - soft), 5.0 * exp(-2.69 * sigma)) / (1.0 + 22.7 * pow(sigma, 1.5));
    float grazing = 1.0 - smoothstep(BlueGrazingFull, BlueGrazingNone, up);
    float day = min(share, BlueMirrorMost) * lerp(lerp(BlueMirrorNear, 1.0, grazing), 1.0, smoothstep(BlueMirrorFrom, BlueMirrorFull, share)) * (1.0 - 0.5 * max(into, 0.0));
    float low = share * lerp(0.35, 1.0, smoothstep(BlueLowFrom, BlueLowFull, share));
    return lerp(low, day, BlueSunUp(sunY));
}

float3 BlueMirrored(float3 way, float into, float sunY)
{
    return normalize(way + float3(0.0, lerp(BlueLiftLow * saturate(0.5 + into), BlueLiftHigh, BlueSunUp(sunY)), 0.0));
}

half3 BlueSky(half3 sky, half3 light, float sunY)
{
    float level = dot(sky, BlueLum), bright = max(dot(light, BlueLum), 1e-3);
    float gain = BlueSkyGain * clamp(pow(bright / BlueNoonLight, -BlueSkyEased), 1.0, 2.0);
    half3 day = lerp(sky, level * BlueSkyTint, BlueSkyTinted) * lerp(gain, 1.0, saturate(_Night.x)), low = lerp(sky, level * BlueSkyWarm, BlueWarmed);
    return lerp(low, day, BlueSunUp(sunY));
}

half3 BlueCrest(half3 color, half3 light, float height, float steep, float into, float sunY)
{
    float thin = smoothstep(BlueThinFrom, BlueThinFull, height) * smoothstep(BlueThinSteepFrom, BlueThinSteepFull, steep) * saturate(0.45 + into) * BlueSunUp(sunY);
    float level = dot(light, BlueLum);
    return lerp(color, BlueThin * pow(level / BlueNoonLight, 1.0 - BlueEased), thin * 0.8);
}

half3 BlueGlint(half3 color, half3 glint, float facing, float sunY)
{
    glint *= saturate(facing) / (saturate(facing) + BlueGlintSeen);
    float low = 1.0 - smoothstep(0.08, 0.3, sunY);
    float strength = dot(glint, half3(0.5, 0.4, 0.1)), cover = strength / (strength + BlueGlintHalf);
    return lerp(color + glint * BlueSparkle, lerp(color, lerp(BlueCopper, BlueGold, cover), smoothstep(0.0, 0.35, cover)), low);
}

#endif
