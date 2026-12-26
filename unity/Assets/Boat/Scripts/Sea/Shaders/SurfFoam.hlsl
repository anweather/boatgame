// The surf's foam off a beach, past the wash's own lace (SeaShallows.hlsl), which is drawn only where one can wade, as the wake's is seen (WakeFoam.hlsl): how thick the surf lays it (0 to 1, thinning behind each breaker) is read as an age. Thick it is whole white with a torn rim (SurfFoamTear moves a breaker's front and back a metre or two here and there); thinner it parts into strands drawn along the shore and patches between them, of many sizes and with no cell of their own; at the last it is a soft film. It lies in the water, and is carried up and back a metre or two with the run of each wave. What is smaller than a pixel goes to its mean, so it is soft far off and does not flicker.
#ifndef BOAT_SURF_FOAM_INCLUDED
#define BOAT_SURF_FOAM_INCLUDED

static const float SurfFoamRuns = 1.7, SurfFoamLeast = 0.03, SurfFoamWander = 3.4, SurfFoamThinWhite = 0.4, SurfFoamRagged = 1.7, SurfFoamTorn = 0.13;

float SurfFoamNoise(float2 at, float size, float pixel, float salt)
{
    float kept = 1.0 - smoothstep(0.3, 1.0, pixel / size);
    [branch] if (kept <= 0.0) return 0.5;
    return lerp(0.5, GustNoise(at / size + salt), kept);
}

float SurfFoamTear(float2 world, float away)
{
    return SurfFoamTorn * saturate((away - 20.0) / 20.0) * (GustNoise(world / 3.1 + 9.0) - 0.5);
}

float SurfFoam(float2 still, float2 dx, float2 dy, float2 shoreward, float offshore, float wobble, float thick)
{
    [branch] if (thick <= SurfFoamLeast) return 0.0;
    thick = saturate(thick);
    float run = SurfFoamRuns * lerp(SurfRush(_SeaSurfPhase.x, wobble), SurfRush(_SeaSurfPhase.y, wobble), _SeaSurf.z), pixel = sqrt(max(length(dx), length(dy)) * min(length(dx), length(dy)));
    float2 at = still - shoreward * run;
    float broad = SurfFoamNoise(at, 11.0, pixel, 3.0), patches = SurfFoamNoise(at, 3.7, pixel, 41.0), crumbs = SurfFoamNoise(at, 1.1, pixel, 77.0);
    crumbs = lerp(crumbs, SurfFoamNoise(at, 0.29, pixel, 131.0), 0.45 * (1.0 - smoothstep(0.09, 0.29, pixel)));
    float strands = SurfFoamNoise(float2(offshore + run + SurfFoamWander * (broad + 0.5 * patches), dot(at, float2(0.09, 0.07))), 2.3, pixel, 19.0);
    strands = 1.0 - abs(2.0 * strands - 1.0);
    float rough = 0.5 + SurfFoamRagged * (0.18 * broad + lerp(0.4, 0.28, thick) * strands + lerp(0.1, 0.28, thick) * patches + lerp(0.32, 0.26, thick) * crumbs - 0.56), soft = lerp(0.17, 0.12, thick);
    float needs = lerp(0.88, 0.2, thick);
    return smoothstep(needs - soft, needs + soft, rough) * lerp(SurfFoamThinWhite, 1.0, thick) * smoothstep(SurfFoamLeast, 0.12, thick);
}

#endif
