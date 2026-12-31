// How the leaves and the blossom of a tended garden are lit (#1823, CUT_GARDEN in CutLeaf.shader: the castle island's plants, CastlePlantsDrawn.cs). They darken with the sky, with none
// of the glow a wood is given at dusk (LeafLight.hlsl); a petal lets the day through, so blossom is pink in its own shade; and each plant takes the warm light of the two lanterns nearest
// it, whose numbers stand in the last row of its place.
#ifndef BOAT_GARDEN_LIGHT
#define BOAT_GARDEN_LIGHT

static const int GardenLampsMost = 128;
static const float GardenDusk = 0.5, GardenPetalDusk = 0.48, GardenLeastSky = 0.3, GardenBloom = 0.16, GardenReach = 8.5, GardenHeld = 1.6, GardenGlow = 9.0;
static const half3 GardenPetal = half3(1.09, 0.955, 0.97), GardenFlame = half3(1.0, 0.45, 0.15);

float4 _GardenLamps[128];
float _GardenNight;

half3 GardenLamp(float which, float3 p, float3 n)
{
    if (which < 0.5) return half3(0.0, 0.0, 0.0);
    float3 to = _GardenLamps[min((int)(which - 0.5), GardenLampsMost - 1)].xyz - p;
    float d2 = max(dot(to, to), 1e-3), edge = saturate(1.0 - d2 / (GardenReach * GardenReach));
    return GardenFlame * (edge * edge / (d2 + GardenHeld) * saturate(dot(n, to * rsqrt(d2)) * 0.6 + 0.4));
}

half3 GardenLamps(float4x4 place, float3 p, float3 n)
{
    if (_GardenNight <= 0.0) return half3(0.0, 0.0, 0.0);
    return (GardenLamp(place._m32, p, n) + GardenLamp(place._m33, p, n)) * (GardenGlow * _GardenNight);
}

half3 GardenLit(float3 n, float3 view, half3 albedo, half open, half3 sun, half3 clear, float3 toLight, half petal, half3 lamps)
{
    float toSun = dot(n, toLight), high = saturate(toLight.y / CutDuskFrom), low = 1.0 - high;
    half face = saturate((toSun + CutWrap) / (1.0 + CutWrap)), through = saturate(0.35 - 0.65 * toSun) * (CutThrough * CutLitThrough);
    half most = max(max(albedo.r, albedo.g), max(albedo.b, 0.02));
    half3 glows = albedo * albedo / most, sky = SampleSH(n) * (lerp(GardenLeastSky, 1.0, open) * lerp(1.0, lerp(GardenDusk, GardenPetalDusk, petal), low));
    sky = lerp(sky, dot(sky, half3(0.2126, 0.7152, 0.0722)) * GardenPetal, petal * 0.8 * high);
    half3 lit = albedo * (sun * (face * lerp(CutLeastSun, 1.0, open)) + sky + lamps) + glows * sun * (through * lerp(0.35, 1.0, open));
    lit += albedo * GardenPetal * clear * (petal * GardenBloom * high * lerp(0.5, 1.0, open));
    float3 toEye = LeafToEye(n, view);
    if (dot(view, toLight) < 0.0) lit += LeafThrough(albedo, sun, half3(0.0, 0.0, 0.0), toEye, view, toLight, CutLets, open) * high;
    return lit;
}

#endif
