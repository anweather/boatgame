// The rain on built things and on the ground under them (#1110), off (_KitWetOn 0) unless a town's rain is handed in. Wet only where the sky is open along the way the rain falls:
// _KitRainRoof is the depth of everything seen from the rain's own side (drawn once for a town that stands still), read with a soft, ragged edge, and that edge is the drip line. Told
// by the stuff: the material carries how porous it is and how smooth under water (WetStuff, in URP's clear coat slots, which the kit does not use and the batcher already has): porous
// darkens and stays dull, sealed keeps its colour and shines. _KitWet is the weather's own state (WetWeather: spots, soak, film, pool), _KitWetNow the rain now, the clock in seconds,
// 1 while drying, and the lamps' strength. The first drops are dark spots that grow and join; after the rain dry patches grow from the smooth and high places; the ground's hollows
// hold puddles and its slopes runnels (_KitWetGround, WetGround: how deep a hollow is when full, how much runs, the ground's height). KitWetField.hlsl says where the rain falls and
// stands and mirrors the lamps; WetMirror.shader lays the sharp mirror in the puddles.
#ifndef BOAT_KIT_WET_INCLUDED
#define BOAT_KIT_WET_INCLUDED

#include "KitWetField.hlsl"

#define KitPorous _ClearCoatMask
#define KitShine _ClearCoatSmoothness

struct KitWetness
{
    float open;
    float drip;
    float wet;
    float film;
    float pool;
    float run;
    float grounded;
};

float KitSpots(float2 p, float share)
{
    float wet = 0.0;
    [unroll] for (int k = 0; k < 2; k++)
    {
        float across = k == 0 ? 0.045 : 0.09;
        float2 at = p / across + k * 31.7, cell = floor(at);
        float when = KitWetHash(cell + 7.3);
        float2 off = frac(at) - 0.5 - 0.5 * (float2(KitWetHash(cell + 1.9), KitWetHash(cell + 5.1)) - 0.5);
        float grown = saturate((share - when) * 4.0);
        float round = grown * lerp(0.2 + 0.18 * KitWetHash(cell + 11.0), 0.85, saturate(share * 2.4 - 1.4));
        wet = max(wet, step(0.001, grown) * (1.0 - smoothstep(round * 0.75, round, length(off))));
    }
    float across = max(length(fwidth(p)), 1e-5);
    return lerp(share * share, wet, saturate(1.5 - across / 0.03));
}

float2 KitFacePlane(float3 p, float3 n)
{
    float3 a = abs(n);
    return a.y >= a.x && a.y >= a.z ? p.xz : a.x >= a.z ? p.zy : p.xy;
}

KitWetness KitWetAt(float3 positionWS, float3 normalWS)
{
    KitWetness w = (KitWetness)0;
    w.open = KitRainOpen(positionWS, normalWS);
    float up = normalWS.y, faced = saturate(-dot(normalWS, _KitRainFall.xyz) * 1.6 + 0.25);
    float reached = w.open * lerp(faced, 1.0, saturate(up * 2.0));
    w.drip = saturate(4.0 * w.open * (1.0 - w.open)) * saturate(up * 2.0 - 0.6);
    float4 water = KitGroundWaterAt(positionWS.xz);
    w.grounded = saturate((KitGroundNear - abs(positionWS.y - water.z)) / 0.03) * saturate(up * 4.0 - 2.4);
    float2 face = KitFacePlane(positionWS, normalWS);
    float spots = KitSpots(face, _KitWet.x) * step(0.02, _KitWet.x);
    float soak = _KitWet.y;
    if (_KitWetNow.z > 0.5)
    {
        float hold = 0.34 * KitWetNoise(face / 0.8 + 5.5) + 0.16 * KitWetNoise(face / 0.21) + 0.3 * KitPorous;
        hold += 0.2 * saturate(water.x / KitPuddleFull) * w.grounded + 0.12 * (1.0 - saturate(up));
        soak = saturate((soak - 0.75 * (1.0 - hold)) / 0.14 + 0.5) * saturate(soak * 6.0);
        spots = 0.0;
    }
    else soak = saturate(soak * (1.25 + 0.5 * (KitWetNoise(face / 0.35) - 0.5)));
    w.wet = max(spots * 0.8, soak) * reached;
    w.wet = max(w.wet, w.drip * saturate(max(_KitWet.x, _KitWet.y) * 1.4) * 0.9 * step(0.01, _KitWet.x + _KitWet.y));
    w.film = _KitWet.z * reached * saturate(w.wet * 1.3);
    w.pool = KitPoolAt(water.x, positionWS.xz) * w.grounded * saturate(w.open * 1.6 + 0.0);
    w.run = water.y * w.grounded * _KitWet.z * saturate(w.open + 0.4);
    return w;
}

KitWetness ApplyKitWet(float3 positionWS, inout half3 normalWS, inout SurfaceData surface)
{
    KitWetness w = (KitWetness)0;
    if (_KitWetOn < 0.5 || KitShine <= 0.0) return w;
    if ((GetMeshRenderingLayer() & (KitIndoorNear | KitIndoorFar | KitIndoorFarthest | KitSheltered)) != 0u) return w;
    float3 n = normalize(normalWS);
    w = KitWetAt(positionWS, n);
    if (w.wet + w.pool + w.run <= 0.0) return w;
    half lum = dot(surface.albedo, half3(0.3, 0.59, 0.11));
    half3 drunk = lerp(lum.xxx, surface.albedo, 1.0 + 0.35 * KitPorous) * lerp(0.92, 0.32, KitPorous);
    float dark = saturate(w.wet + 0.25 * w.drip * w.wet);
    float upright = 1.0 - saturate(abs(n.y) * 1.6);
    if (upright > 0.0)
    {
        float along = dot(positionWS.xz, normalize(float2(-n.z, n.x) + 1e-4));
        float streak = smoothstep(0.52, 0.8, KitWetNoise(float2(along / 0.09, positionWS.y / 1.9 + _KitWetNow.y * 0.05)));
        dark = saturate(dark * lerp(1.0, 0.72 + 0.5 * streak, upright));
        w.film *= lerp(1.0, 0.45 + 0.75 * streak, upright);
    }
    surface.albedo = lerp(surface.albedo, max(drunk, 0.0), dark);
    surface.smoothness = lerp(surface.smoothness, max(surface.smoothness, KitShine * lerp(0.62, 1.0, w.film)), saturate(w.wet * 1.2));
    float far = length(positionWS - _WorldSpaceCameraPos);
    if (w.grounded > 0.0)
    {
        float2 p = mul(float2x2(0.8, 0.6, -0.6, 0.8), positionWS.xz);
        float2 rough = 0.05 * KitWetSlope(p / 0.33) * saturate(1.8 - far / 16.0);
        rough += 0.06 * KitWetSlope(p.yx / 0.11 + 4.1) * saturate(1.6 - far / 7.0) + 0.05 * KitWetSlope(p / 0.037) * saturate(1.5 - far / 2.6);
        n = normalize(n + float3(rough.x, 0.0, rough.y) * w.grounded * saturate(1.0 - w.pool));
        float rill = smoothstep(0.35, 0.75, w.run + 0.35 * (KitWetNoise(positionWS.xz / 0.16 + _KitWetNow.y * 0.4) - 0.5));
        surface.smoothness = max(surface.smoothness, 0.9 * max(w.pool, rill * w.film));
        surface.albedo *= 1.0 - 0.45 * max(w.pool, 0.6 * rill);
    }
    float rain = _KitWetNow.x * w.open;
    if (rain > 0.0 && n.y > 0.4)
    {
        float2 at = positionWS.xz / 0.12, cell = floor(at);
        float beat = _KitWetNow.y * 7.0 + KitWetHash(cell + 2.2) * 5.0, turn = floor(beat);
        float2 off = frac(at) - 0.5 - 0.6 * (float2(KitWetHash(cell + turn * 0.37), KitWetHash(cell + turn * 0.61 + 8.0)) - 0.5);
        float hit = step(KitWetHash(cell + turn * 0.91 + 3.3), rain * 0.09) * (1.0 - smoothstep(0.02, 0.09, length(off))) * saturate(1.4 - far / 9.0);
        surface.albedo += hit * 0.5;
    }
    normalWS = n;
    return w;
}

#endif
