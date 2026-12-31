// The light white water gives back by a low sun (with -foam-torn): the sun's share held to a pale gold and laid only where the foam faces it,
// the sky's share a clear blue in its own shade. Lit as the ground is, a low sun's deep orange alone reached it, and foam is dark where it is
// not white, so it lay on the water the colour of rust. Read by Sea.shader's torn foam and Spray.shader's torn rags.
#ifndef BOAT_FOAM_BY_LOW_SUN_INCLUDED
#define BOAT_FOAM_BY_LOW_SUN_INCLUDED

static const half3 FoamLum = half3(0.2126, 0.7152, 0.0722), FoamGold = half3(1.24, 0.97, 0.52), FoamShade = half3(0.9, 1.01, 1.17);
static const float FoamSunLow = 0.15, FoamSunHigh = 0.5, FoamGilded = 0.7, FoamFacesFrom = -0.05, FoamFacesWhole = 0.4, FoamSunLeast = 0.12, FoamSunMost = 0.95, FoamSkyMore = 3.1;

float FoamLowSun(float sunY)
{
    return (1.0 - smoothstep(FoamSunLow, FoamSunHigh, sunY)) * (1.0 - saturate(_Night.x));
}

half3 FoamLitLow(half3 lit, half3 skyUp, half3 sun, float faces, float sunY)
{
    float low = FoamLowSun(sunY);
    [branch] if (low <= 0.0) return lit;
    half3 gold = lerp(sun, dot(sun, FoamLum) * FoamGold, FoamGilded);
    half3 shade = lerp(skyUp, dot(skyUp, FoamLum) * FoamShade, 0.6) * FoamSkyMore;
    return lerp(lit, shade + gold * lerp(FoamSunLeast, FoamSunMost, smoothstep(FoamFacesFrom, FoamFacesWhole, faces)), low);
}

#endif
