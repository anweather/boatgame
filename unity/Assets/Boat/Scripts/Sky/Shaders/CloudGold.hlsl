// The clouds golden in a low sun (#1526, -cloud-gold, CloudGold.cs): the sun on a cloud drawn toward a deep gold (Golden), and the gold-lit light
// held under white by a soft shoulder (GoldHeld).
#ifndef BOAT_CLOUD_GOLD
#define BOAT_CLOUD_GOLD

static const float3 GoldLight = float3(1.0, 0.5, 0.13);
static const float GoldShoulder = 0.62, GoldShoulderSpan = 0.3, GoldTakesOver = 0.5;
static const float GoldStormFrom = 0.16, GoldStormGone = 0.36, GoldStormyFrom = 0.02, GoldStormyGone = 0.15;

float3 Golden(float3 c, float gold)
{
    float most = max(c.r, max(c.g, c.b));
    return lerp(c, GoldLight * most, _CloudGold.w * gold) * lerp(1.0, _CloudGold.z, gold);
}

float3 GoldHeld(float3 c, float gold)
{
    float most = max(c.r, max(c.g, c.b));
    if (most <= GoldShoulder) return c;
    float held = GoldShoulder + GoldShoulderSpan * (1.0 - exp(-(most - GoldShoulder) / GoldShoulderSpan));
    return c * lerp(1.0, held / most, gold);
}

#endif
