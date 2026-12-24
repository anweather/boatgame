// The clouds golden in a low sun (#1526, -cloud-gold, CloudGold.cs): the sun on a cloud drawn toward a deep gold (Golden), and the gold-lit light
// held under white by a soft shoulder (GoldHeld). On a heap lit from the front, the sun behind the eye (FacesTheSun), the gold is gentler, the sky's
// light in its hollows is kept, and the light falls off slowly into the cloud (GoldInFront), so its bulges and hollows show in the light.
#ifndef BOAT_CLOUD_GOLD
#define BOAT_CLOUD_GOLD

static const float3 GoldLight = float3(1.0, 0.5, 0.13);
static const float GoldShoulder = 0.62, GoldShoulderSpan = 0.3, GoldTakesOver = 0.5;
static const float FrontFrom = 0.7, FrontWhole = 0.2, FrontSkyKept = 0.8, FrontSun = 1.9, FrontRich = 0.65, FrontShoulder = 0.3, FrontSpan = 0.62;
static const float FrontSoftShare = 0.36, FrontFalls = 1.5, FrontSoftFalls = 0.22;
static const float GoldStormFrom = 0.16, GoldStormGone = 0.36, GoldStormyFrom = 0.02, GoldStormyGone = 0.15;

float FacesTheSun(float mu)
{
    return smoothstep(FrontFrom, FrontWhole, mu);
}

float GoldInFront(float od)
{
    return lerp(exp(-FrontFalls * od), exp(-FrontSoftFalls * od), FrontSoftShare);
}

struct GoldOnRay
{
    float sky, gilds, rich, sun, shoulder, span;
};

GoldOnRay GoldOnRayOf(float front)
{
    GoldOnRay g;
    g.sky = lerp(_CloudGold.y, FrontSkyKept, front) - 1.0;
    g.gilds = _CloudGold.y - 1.0;
    g.rich = _CloudGold.w * lerp(1.0, FrontRich, front);
    g.sun = lerp(_CloudGold.z, FrontSun, front) - 1.0;
    g.shoulder = lerp(GoldShoulder, FrontShoulder, front);
    g.span = lerp(GoldShoulderSpan, FrontSpan, front);
    return g;
}

float3 Golden(float3 c, float gold, GoldOnRay g)
{
    float most = max(c.r, max(c.g, c.b));
    return lerp(c, GoldLight * most, g.rich * gold) * (1.0 + g.sun * gold);
}

float3 GoldHeld(float3 c, float gold, GoldOnRay g)
{
    float most = max(c.r, max(c.g, c.b));
    if (most <= g.shoulder) return c;
    float held = g.shoulder + g.span * (1.0 - exp(-(most - g.shoulder) / g.span));
    return c * lerp(1.0, held / most, gold);
}

float3 GoldHeld(float3 c, float gold, float front) { return GoldHeld(c, gold, GoldOnRayOf(front)); }

#endif
