// The night's stars as unlike as real ones (#1713, #1715, #1599; ManyStars.cs, StarTable.cs, EveningStar.cs), compiled in only where the game asks for them (STARS_MANY:
// SkyParts.hlsl, SeaLooks.hlsl). A pixel reads its own cell of the one table and asks only the stars listed there. The brush: a faint star is a single soft point two pixels to
// its edge, the width whose light stays the same wherever between the pixels it falls; one past white keeps its colour at its middle, grows a little wider and has a soft glow,
// since a screen has nothing brighter to give it. Low down the air dims and reddens it and makes it flicker; dusk and the moon put the faint ones out first. The evening star is
// drawn by the same brush and never flickers.
#ifndef BOAT_MANY_STARS
#define BOAT_MANY_STARS

TEXTURE2D(_StarTable);
float4 _StarLook, _EveningStar;

static const int StarTableCells = 64, StarTableWidth = 512;
static const float StarSpotReach = 0.006, StarGlowReach = 0.022;
static const float StarPixels = 2.0, StarLeastWide = 0.0014, StarMiddleMost = 1.05, StarWidens = 0.45, StarWidensFrom = 0.25, StarWidestPlain = 1.38;
static const float StarGlow = 0.06, StarGlowHeld = 1.4, StarGlowHeart = 0.0024;
static const float3 StarAir = float3(0.05, 0.08, 0.115);
static const float StarAirLow = 0.03, StarMirroredWide = 0.62, StarLowFlicker = 0.28, StarFlickerLow = 0.12, StarFlickerHigh = 0.5;

float4 StarTexel(int n)
{
    return LOAD_TEXTURE2D(_StarTable, int2(n % StarTableWidth, n / StarTableWidth));
}

int2 StarsNear(float2 uv, float face)
{
    int2 cell = clamp(int2(floor((uv * 0.5 + 0.5) * StarTableCells)), 0, StarTableCells - 1);
    return int2(StarTexel((int(face) * StarTableCells + cell.y) * StarTableCells + cell.x).xy + 0.5);
}

float StarWide(float light, float pixel)
{
    return min(max(StarPixels * pixel, StarLeastWide), StarSpotReach / StarWidestPlain) * sqrt(1.0 + StarWidens * log2(max(light / StarWidensFrom, 1.0)));
}

float StarBrush(float light, float awaySquared, float pixel)
{
    float wide = StarWide(light, pixel), spot = saturate(1.0 - awaySquared / (wide * wide));
    float seen = min(light, StarMiddleMost) * spot * spot;
    float glow = saturate(1.0 - awaySquared / (StarGlowReach * StarGlowReach));
    float spilt = StarGlow * max(light - 1.0, 0.0);
    return seen + spilt / (1.0 + StarGlowHeld * spilt) * glow * glow / (1.0 + awaySquared / (StarGlowHeart * StarGlowHeart));
}

float3 StarThroughAir(float up)
{
    return exp(-StarAir / (max(up, 0.0) + StarAirLow)) * smoothstep(0.0, StarAirLow, up);
}

float StarFlicker(float up, float phase)
{
    float share = lerp(StarLowFlicker, _StarLook.y, smoothstep(StarFlickerLow, StarFlickerHigh, up));
    return 1.0 + share * (0.6 * sin(_StarLook.z * floor(5.0 + 4.0 * phase) + phase * 40.0) + 0.4 * sin(_StarLook.z * floor(8.0 + 5.0 * frac(phase * 7.0)) + phase * 90.0));
}

float3 ManyStars(float3 s, float up, float pixel)
{
    float2 uv;
    float face;
    StarFace(s, uv, face);
    int2 near = StarsNear(uv, face);
    float3 seen = 0.0;
    [branch] if (near.y == 0) return seen;
    float3 air = StarThroughAir(up);
    float spot = StarWide(1.0, pixel);
    [loop] for (int k = 0; k < near.y; k++)
    {
        float4 star = StarTexel(near.x + k * 2);
        float3 off = star.xyz - s;
        float away = dot(off, off), reach = star.w > 1.0 ? StarGlowReach : spot;
        [branch] if (away < reach * reach)
        {
            float4 look = StarTexel(near.x + k * 2 + 1);
            float light = max(star.w * air.g * StarFlicker(up, look.w) - _StarLook.x, 0.0);
            seen += look.rgb * StarBrush(light, away, pixel);
        }
    }
    return seen * air / max(air.g, 1e-3);
}

float3 EveningStarSeen(float3 d, float pixel)
{
    float3 off = _EveningStar.xyz - d, air = StarThroughAir(d.y);
    float away = dot(off, off);
    [branch] if (away > StarGlowReach * StarGlowReach) return 0.0;
    return float3(1.0, 0.97, 0.86) * StarBrush(_EveningStar.w * air.g, away, pixel) * air / max(air.g, 1e-3);
}

#endif
