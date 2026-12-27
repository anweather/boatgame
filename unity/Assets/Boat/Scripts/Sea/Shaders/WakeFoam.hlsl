// How a wake's foam is seen (-foam-torn or not): what the wake's square keeps of it (Wake.shader) fades evenly, and here that is read as an age, so the band behind the logs is milk and
// bubbles, then torn patches, then the last strands, then only a smooth lane. Its shape is the square's own; the lace gives it no more than its bubbles, of an arm's length and under,
// which run together into their mean where a pixel holds many.
#ifndef BOAT_WAKE_FOAM_INCLUDED
#define BOAT_WAKE_FOAM_INCLUDED

static const float WakeWide = 2.3, WakeFine = 0.71, WakeWhiteLasts = 0.31, WakeSlickLasts = 0.17, WakeSlick = 0.3, WakeMilk = 0.16, WakeTears = 0.38, WakeSoft = 0.13, WakeThinWhite = 0.45;
static const float WakeHollow = 0.75;
static const half3 WakeStain = half3(0.15, 0.6, 0.5);

float WakeThick(float kept)
{
    return saturate(1.0 + WakeWhiteLasts * log(max(kept, 0.0001)));
}

float WakeSmoothed(float kept)
{
    return WakeSlick * saturate(1.0 + WakeSlickLasts * log(max(kept, 0.0001)));
}

float WakeBubbles(float2 still, float2 dx, float2 dy, float2 leans, float thick)
{
    float2 at = still + leans * NetSlides;
    float2 pulled = float2(GustNoise(at * 1.3 + 3.0), GustNoise(at * 1.3 + 53.0));
    at += 0.3 * pulled;
    thick += WakeTears * (pulled.x + pulled.y - 1.0);
    float2 turned = float2(at.x * 0.8 - at.y * 0.6, at.x * 0.6 + at.y * 0.8);
    float2 turnedDx = float2(dx.x * 0.8 - dx.y * 0.6, dx.x * 0.6 + dx.y * 0.8), turnedDy = float2(dy.x * 0.8 - dy.y * 0.6, dy.x * 0.6 + dy.y * 0.8);
    float wide = SAMPLE_TEXTURE2D_GRAD(_SeaLace, sampler_SeaDetail, at / WakeWide, dx / WakeWide, dy / WakeWide).r;
    float2 fine = SAMPLE_TEXTURE2D_GRAD(_SeaLace, sampler_SeaDetail, turned / WakeFine, turnedDx / WakeFine, turnedDy / WakeFine).rg;
    float walls = wide * 0.3 + fine.x * 0.35 + fine.y * 0.35;
    float soft = WakeSoft + 1.5 * sqrt(max(length(dx), length(dy)) * min(length(dx), length(dy)));
    return smoothstep(walls - soft, walls + soft, thick * 0.84 - 0.05) * smoothstep(0.0, 0.15, thick) * lerp(WakeThinWhite, 1.0, saturate(thick)) * (1.0 - WakeHollow * walls * walls);
}

float WakeWhite(float thick, float2 still, float2 dx, float2 dy, float2 leans)
{
    return max(WakeBubbles(still, dx, dy, leans, thick), WakeMilk * thick * thick);
}

#endif
