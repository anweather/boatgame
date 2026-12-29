// What the water left, near the eye (#1819, -dirt-stays, LAND_LEFT): gravel as stones, mud dark and wet with the runnels that drain it
// (MudRunnels.cs: squares of ground, each dot how far off and which way the nearest one lies, how broad it is there).
// On Underfoot.hlsl and TroddenGround.hlsl.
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

TEXTURE2D(_MudRunnels);
TEXTURE2D(_MudRunnelsAt);
float4 _MudRunnelsRect, _MudRunnelsSize;

static const float RunnelDots = 32.0, RunnelReach = 1.6, RunnelHalf = 0.5, RunnelSlack = 0.26, RunnelSteep = 0.32;

float3 LeftRunnels(float2 q, float pixel)
{
    float2 on = (q - _MudRunnelsRect.xy) * _MudRunnelsRect.z, tile = floor(on);
    [branch] if (_MudRunnelsRect.z <= 0.0 || any(tile < 0.0) || any(tile >= _MudRunnelsSize.xy)) return 0.0;
    float4 slot = LOAD_TEXTURE2D(_MudRunnelsAt, int2(tile));
    [branch] if (slot.a < 0.5) return 0.0;
    float2 dots = floor(slot.xy * 255.0 + 0.5) * (RunnelDots + 2.0) + 1.0 + (on - tile) * RunnelDots;
    float4 there = SAMPLE_TEXTURE2D_LOD(_MudRunnels, sampler_LinearClamp, dots * _MudRunnelsSize.zw, 0);
    float2 way = (there.xy - 0.5) * 2.0 * RunnelReach;
    float off = max(length(way), there.w * RunnelReach - RunnelSlack), own = there.z * RunnelHalf, wide = max(own, pixel);
    float in01 = saturate(1.0 - off / max(wide, 0.001)) * step(0.002, own);
    float wall = smoothstep(0.0, 0.3, in01) * smoothstep(1.0, 0.5, in01) * RunnelSteep;
    float seen = saturate(own / max(wide, 0.001));
    return float3(smoothstep(0.0, 0.85, in01), way / max(off, 0.02) * wall) * seen;
}

FloorHere FloorLeft(float2 q, float2 map, half3 ground, float2 lies, FloorSums s)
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
        float3 way = LeftRunnels(map, s.pixel);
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
