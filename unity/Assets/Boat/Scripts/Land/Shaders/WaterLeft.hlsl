// What the water left, near the eye (#1819, -dirt-stays, LAND_LEFT): gravel as stones, mud dark and wet with runnels. On Underfoot.hlsl and TroddenGround.hlsl.
#ifndef BOAT_WATER_LEFT
#define BOAT_WATER_LEFT

void LeftStones(inout FloorHere here, float2 q, half3 stone, float size, float salt, float share, FloorSums s)
{
    float tint;
    float4 on = TroddenPebbles(q, size, salt, share, s.pixel, tint);
    half3 own = stone * lerp(0.6, 1.5, tint) * lerp(half3(1.06, 1.0, 0.92), half3(0.94, 1.0, 1.05), frac(tint * 7.3)) * (0.85 + 0.3 * s.grit.x);
    here.color *= 1.0 - 0.42 * on.y * (1.0 - on.x);
    here.color = lerp(here.color, own, on.x);
    here.lean = lerp(here.lean, on.zw * 1.35, on.x);
}

float3 LeftRunnel(float2 q, float2 often, float wide)
{
    float3 way = TroddenNoise(q * often);
    float2 rise = way.yz * often;
    float steep = max(length(rise), 0.02);
    float off = (way.x - 0.5) / steep / wide;
    float in01 = saturate(1.0 - abs(off));
    float wall = smoothstep(0.0, 0.3, in01) * smoothstep(1.0, 0.5, in01) * sign(off) * -0.32;
    return float3(smoothstep(0.0, 0.85, in01), rise / steep * wall);
}

float3 LeftRunnels(float2 q)
{
    float2 bent = q + (TroddenNoise(q * 0.42 + 71.0).yz + 0.4 * TroddenNoise(q * 1.3 + 11.0).yz) * float2(0.1, 0.22);
    float wide = TroddenNoise(q * 0.31 + 29.0).x, deep = smoothstep(0.25, 0.5, TroddenNoise(q * 0.23 + 43.0).x);
    float3 main = LeftRunnel(bent + 17.0, float2(0.07, 0.4), lerp(0.05, 0.17, wide)) * lerp(0.35, 1.0, deep);
    float3 small = LeftRunnel(bent + 53.0, float2(0.21, 0.95), lerp(0.03, 0.07, wide)) * smoothstep(0.7, 0.4, wide);
    return main.x > small.x * 0.7 ? main : small * 0.7;
}

FloorHere FloorLeft(float2 q, half3 ground, float2 lies, float2 fall, FloorSums s)
{
    FloorHere here;
    float gravel = saturate(lies.x), coarse = saturate(lies.x - 1.0), mud = saturate(lies.y);
    here.color = ground;
    here.lean = s.lean * 0.6;
    here.gloss = 0.0;
    [branch] if (gravel > 0.01)
    {
        here.color = ground * (0.5 + 0.55 * s.high) * (0.8 + 0.4 * s.grit.x);
        LeftStones(here, q, ground, 0.09, 37.0, 0.9, s);
        LeftStones(here, q + 0.31, ground, 0.17, 29.0, 0.7, s);
        LeftStones(here, q, ground, 0.29, 17.0, 0.3 + 0.45 * coarse, s);
        LeftStones(here, q, ground, 0.62, 5.0, 0.04 + 0.4 * coarse, s);
    }
    [branch] if (mud > 0.01)
    {
        float turned = saturate(0.5 + 2.5 * (abs(fall.y) - abs(fall.x)) / max(abs(fall.x) + abs(fall.y), 0.001));
        float3 along = turned < 0.99 ? LeftRunnels(q) : 0.0, across = turned > 0.01 ? LeftRunnels(q.yx) : 0.0;
        float3 way = lerp(along, float3(across.x, across.z, across.y), turned);
        float runs = way.x;
        half3 slick = ground * lerp(0.8, 1.06, s.broad.x) * lerp(1.0, 0.5, runs);
        float share = smoothstep(0.38, 0.6, mud / max(mud + gravel, 0.01) + (s.high - 0.5) * 0.5);
        here.color = lerp(here.color, slick, share);
        here.lean = lerp(here.lean, s.broad.yz * -0.04 + way.yz, share);
        here.gloss = lerp(0.34, 0.68, runs) * share;
    }
    return here;
}

#endif
