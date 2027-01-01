// What stands in the ground near the eye, told to that ground (676, LandPlan/FootMap.cs: a square round the eye laid once as one walks): red the soil banked against a
// stone's upper side, green the bare hollow under its lower side and below whatever leans out, blue what the wind and the slope have brought and left against it, alpha
// how close the foot is. One look; its edges are torn by the noises the near ground has already worked out. Nought all over while no map is handed in.
#ifndef BOAT_STONE_FEET
#define BOAT_STONE_FEET

TEXTURE2D(_StoneFeet);
float4 _StoneFeetRect;

static const float FeetCrown = 0.12, FeetBankHigh = 0.16, FeetHollowDeep = 0.1, FeetOnSand = 0.6;

half4 StoneFeetAt(float2 at)
{
    half4 feet = SAMPLE_TEXTURE2D_LOD(_StoneFeet, sampler_LinearClamp, (at - _StoneFeetRect.xy) * _StoneFeetRect.zw, 0);
    return _StoneFeetRect.z > 0.0 ? feet : 0.0;
}

half3 StoneFootSoil(half3 sand, half3 earth, half3 worn, half3 grass, float above)
{
    half3 soil = lerp(min(earth, worn), grass, 0.25);
    return lerp(sand, lerp(soil, dot(soil, half3(0.3, 0.59, 0.11)), 0.4) * 0.52, smoothstep(1.7, 2.6, above));
}

float2 StoneFootLean(float2 rises, float2 dx, float2 dy)
{
    float across = dx.x * dy.y - dx.y * dy.x;
    float2 slope = float2(rises.x * dy.y - rises.y * dx.y, rises.y * dx.x - rises.x * dy.x) / (abs(across) > 1e-9 ? across : 1e-9);
    return -slope * min(1.0, 0.8 / max(length(slope), 1e-3));
}

float StoneFootOnSand(half4 feet, float high)
{
    return 1.0 - 0.2 * smoothstep(0.3, 0.9, feet.g + 0.7 * (high - 0.5)) - 0.16 * feet.a * feet.a;
}

void StoneFootOn(half4 feet, half3 soil, float high, float grit, float clod, float wide, float onSand, float rained, inout half3 color, inout float gloss)
{
    float torn = (high - 0.5) * 1.6 + (grit - 0.5) * 0.35 + (wide - 0.5) * 0.7;
    float bank = smoothstep(0.34, 0.6, feet.r + 0.4 * torn), hollow = smoothstep(0.4, 0.72, feet.g + 0.45 * torn);
    half3 fresh = soil * max(0.15, 0.45 + 0.8 * high + 1.3 * (grit - 0.5) + 1.1 * (clod - 0.5));
    color = lerp(color, fresh, max(bank * (1.0 - 0.75 * feet.b), hollow) * lerp(0.86, 0.35, onSand));
    color *= 1.0 - (0.34 * hollow + 0.2 * feet.a * feet.a) * lerp(1.0, 0.6, onSand);
    float soaked = rained * saturate(1.4 * feet.a - 0.2 + 0.5 * torn) * lerp(1.0, 0.4, bank);
    color *= 1.0 - 0.38 * soaked;
    gloss = max(gloss, 0.35 * soaked * hollow);
}

#endif
