// The open sea's blue (-sea-blue, SeaBlue.cs, off by default): the water's own colour as light come back up from deep inside it, strong and saturated, eased so an overcast sea is still blue; the sky mirrored only where a slope faces it; turquoise light through the thin top of a steep wave; and a low sun's glitter held to gold. Sea.shader's fragment calls these inside its _SeaBlue branches and nowhere else.
#ifndef BOAT_SEA_BLUE_INCLUDED
#define BOAT_SEA_BLUE_INCLUDED

float _SeaBlue;

static const half3 BlueLum = half3(0.2126, 0.7152, 0.0722);
static const half3 BlueDeep = half3(0.012, 0.076, 0.172);
static const float BlueNoonLight = 1.4, BlueEased = 0.72, BlueGainMost = 4.0;
static const float BlueSunLow = 0.03, BlueSunHigh = 0.3, BlueLowKept = 0.04;
static const float BlueMirrorNear = 0.35, BlueMirrorFrom = 0.08, BlueMirrorFull = 0.6;
static const half3 BlueThin = half3(0.11, 0.43, 0.62);
static const float BlueThinFrom = 0.95, BlueThinFull = 1.6, BlueThinSteepFrom = 0.14, BlueThinSteepFull = 0.34;
static const half3 BlueGold = half3(0.86, 0.47, 0.16);

float BlueSunUp(float sunY)
{
    return max(smoothstep(BlueSunLow, BlueSunHigh, sunY), saturate(_Night.x));
}

half3 BlueWater(half3 light, float sunY, float facing)
{
    float level = max(dot(light, BlueLum), 1e-3);
    float gain = min(pow(level / BlueNoonLight, -BlueEased), BlueGainMost);
    half3 white = lerp(light, level.xxx, 0.6);
    return BlueDeep * white * gain * lerp(BlueLowKept, 1.0, BlueSunUp(sunY)) * lerp(0.8, 1.15, facing);
}

float BlueMirror(float share)
{
    return share * lerp(BlueMirrorNear, 1.0, smoothstep(BlueMirrorFrom, BlueMirrorFull, share));
}

half3 BlueCrest(half3 color, half3 light, float height, float steep, float facing, float sunY)
{
    float thin = smoothstep(BlueThinFrom, BlueThinFull, height) * smoothstep(BlueThinSteepFrom, BlueThinSteepFull, steep) * lerp(0.35, 1.0, facing) * BlueSunUp(sunY);
    float level = dot(light, BlueLum);
    return lerp(color, BlueThin * pow(level / BlueNoonLight, 1.0 - BlueEased), thin * 0.7);
}

half3 BlueGlint(half3 color, half3 glint, float sunY)
{
    float low = 1.0 - smoothstep(0.08, 0.3, sunY);
    float cover = 1.0 - exp(-dot(glint, half3(0.5, 0.4, 0.1)) * 1.2);
    return lerp(color + glint, lerp(color, BlueGold, cover), low);
}

#endif
