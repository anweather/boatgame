// The sea's far water (F07, D20): what water past the near water's reach is drawn with, from the world and never from the screen: a far flash's light under its cloud, the whitecaps too far off to see a crest break, and how far the eye's ray is taken to go into water the near water's sums do not reach.
#ifndef BOAT_SEA_FAR_INCLUDED
#define BOAT_SEA_FAR_INCLUDED

static const float FarWhiteMost = 0.35, FarWaterAlong = 10000.0;

float FarFlashAlong(float3 ray, out float glow)
{
    glow = 0.0;
    float kept = _SeaFarFlash.w;
    if (kept <= 0.001) return 0.0;
    float2 toFlash = _SeaFarFlash.xz - _WorldSpaceCameraPos.xz;
    float away = max(length(toFlash), 1.0);
    float across = acos(clamp(dot(normalize(ray.xz + 1e-6), toFlash / away), -1.0, 1.0));
    float aside = 1.0 - smoothstep(FarFlashCloudInner / away, FarFlashCloudOuter / away, across);
    glow = kept * FarFlashGlow * aside;
    return saturate(kept * 4.0) * (1.0 - smoothstep(FarFlashBelow, FarFlashGone, ray.y));
}

static const float SkyLobeNode = 1.7320508, SkyLobeSideWeight = 0.1666667, SkyLobeMiddleWeight = 0.6666667;

half3 SkyMirrored(float3 mirrored, float3 p, float sigma, float alpha, float nv, float2 screen)
{
    float rise = asin(saturate(mirrored.y));
    float2 way = normalize(mirrored.xz + float2(1e-6, 0.0));
    float spread = 2.0 * sigma * (1.0 - nv) * SkyLobeNode;
    half perceptual = sqrt(alpha * nv);
    half3 sum = 0.0;
    [unroll] for (int k = -1; k <= 1; k++)
    {
        float e = min(abs(rise + k * spread), 1.5707963);
        float3 d = float3(way.x * cos(e), sin(e), way.y * cos(e));
        sum += GlossyEnvironmentReflection(d, p, perceptual, 1.0, screen) * (k == 0 ? SkyLobeMiddleWeight : SkyLobeSideWeight);
    }
    return sum;
}

float FarWhite(float wind, float lumps, float seenFrom)
{
    float cover = min(3.84e-6 * pow(max(wind, 0.0), 3.41) * 2.5, FarWhiteMost);
    return cover * (0.4 + 1.2 * lumps) * saturate((seenFrom - 350.0) / 700.0);
}

#endif
