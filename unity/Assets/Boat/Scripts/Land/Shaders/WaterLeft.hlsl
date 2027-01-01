// What the water left, near the eye (#1819, -dirt-stays, LAND_LEFT): gravel as stones, mud wet and paler where it dries, with the runnels that drain it
// (MudRunnels.cs: squares of ground, each dot how far off and which way the nearest one lies, how broad it is there).
// LeftAt is what the water left read finer than the ground's triangles (LeftFine.cs: a metre between dots), its edges broken up as real ones are.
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

TEXTURE2D(_LeftFine);
TEXTURE2D(_LeftFineAt);
float4 _LeftFineRect, _LeftFineSize, _LeftGravel, _LeftMud, _LeftWater;

static const float LeftDots = 16.0, LeftBank = 4.0;

struct LeftHere
{
    float2 lies;
    float water, deep, said;
};

float LeftNoise(float2 p)
{
    float2 i = floor(p), f = p - i, u = f * f * (3.0 - 2.0 * f);
    i = i - 512.0 * floor(i / 512.0);
    float2 j = i + 1.0;
    j = j - 512.0 * step(512.0, j);
    return lerp(lerp(TroddenHashWithin(i), TroddenHashWithin(float2(j.x, i.y)), u.x), lerp(TroddenHashWithin(float2(i.x, j.y)), TroddenHashWithin(j), u.x), u.y);
}

LeftHere LeftAt(float2 q, float pixel)
{
    LeftHere here = (LeftHere)0;
    float2 on = (q - _LeftFineRect.xy) * _LeftFineRect.z, tile = floor(on);
    [branch] if (_LeftFineRect.z <= 0.0 || any(tile < 0.0) || any(tile >= _LeftFineSize.xy)) return here;
    float4 slot = LOAD_TEXTURE2D(_LeftFineAt, int2(tile));
    [branch] if (slot.a < 0.5) return here;
    here.said = 1.0;
    float2 dots = floor(slot.xy * 255.0 + 0.5) * (LeftDots + 2.0) + 1.0 + (on - tile) * LeftDots;
    float4 there = SAMPLE_TEXTURE2D_LOD(_LeftFine, sampler_LinearClamp, dots * _LeftFineSize.zw, 0);
    float ragged = (LeftNoise(q * 0.37 + 11.0) - 0.5) * 0.45 + (LeftNoise(q * 1.3 + 47.0) - 0.5) * 0.3 + (LeftNoise(q * 4.7 + 5.0) - 0.5) * 0.18 * saturate(1.5 - pixel * 5.0);
    float gravel = there.x * 2.0, mud = there.y - 0.35 * saturate(gravel), soft = 0.13 + pixel;
    here.lies = smoothstep(0.4 - soft, 0.4 + soft, float2(gravel, mud) + ragged * smoothstep(0.0, 0.15, float2(gravel, mud)));
    here.lies.x = here.lies.x * (1.0 - here.lies.y) * max(1.0, gravel);
    here.deep = (there.z - 0.5) * 2.0 * LeftBank + ragged * 0.55;
    here.water = smoothstep(-0.05 - pixel, 0.05 + pixel, here.deep) * step(0.01, there.z);
    return here;
}

void LeftUnder(LeftHere left, inout float4 made, inout float4 over)
{
    float cover = saturate(left.lies.x + left.lies.y);
    made.rgb = lerp(made.rgb, lerp(_LeftGravel.rgb, _LeftMud.rgb, left.lies.y / max(left.lies.x + left.lies.y, 0.001)), cover);
    made.a = lerp(made.a, min(made.a, 1.0), cover);
    over.w = min(over.w, lerp(16.0, 6.5, smoothstep(0.3, 0.6, cover)));
    if (over.z < 0.5) over.xy = left.lies;
    made.rgb = lerp(made.rgb, lerp(_LeftGravel.rgb * 0.45, _LeftWater.rgb, smoothstep(0.0, 1.5, left.deep)), left.water);
    made.a = lerp(made.a, 1.0, left.water);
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
        float dries = smoothstep(0.42, 0.68, s.broad.x + (s.high - 0.5) * 0.25) * (1.0 - runs);
        half3 slick = ground * lerp(half3(0.82, 0.82, 0.84), half3(1.32, 1.29, 1.22), dries) * lerp(1.0, 0.62, runs);
        float share = smoothstep(0.38, 0.6, mud / max(mud + gravel, 0.01) + (s.high - 0.5) * 0.5);
        here.color = lerp(here.color, slick, share);
        here.lean = lerp(here.lean, s.broad.yz * -0.04 + way.yz, share);
        here.gloss = lerp(lerp(0.3, 0.05, dries), 0.6, runs) * share;
    }
    return here;
}

#endif
