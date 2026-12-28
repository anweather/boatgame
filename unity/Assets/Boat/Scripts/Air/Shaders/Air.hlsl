// The air between the eye and what it sees (B167, Air.cs, written by AirInPlay into _Air and the scene's fog colour): one model for every shader. Clear air thins a shape over tens of kilometres (less in damp air), the weather's thicker haze (rain, a fog bank) hides it as a gaussian, and under the water the water's own haze does; a shape is drawn toward the air's colour by what is left of it. The world is bent by the one radius the pace's dial gives (B175, _WorldShape from WorldShapes.Now: 1/R, the clouds' shell, 1 once written; the earth's until then), and past Reach.DrawnAt (_Air.z) a shape is drawn nearer and smaller. Looking steeply down, the haze is the air's mean colour, not the ring's (#1503). In a fog (-fog-drifts) the sky over the line is hidden by the same air as the land (_AirAloft, FogAloft.cs: x how much of it lies over an eye looking level, yzw the colour of the sky over it beside the line's), and what the land fades into is that sky, so what is hidden is not seen. With LOW_HAZE (-low-haze, LowHaze.cs, which holds the same numbers) the haze lies even up to LowHazeEven and thins above it, met along the whole line from the eye to the place (_AirLow: x the haze's share of _Air.x, y how much haze lies under the eye in metres of the sea's own, z the eye's height, w how the world's curve lowers a line's middle); under that height it is the same air.
#ifndef BOAT_AIR
#define BOAT_AIR

float4 _Air;
float4 _WorldShape;
#if defined(AIR_LOOKS)
float4 _AirAloft;
#else
static const float4 _AirAloft = 0.0;
#endif

static const int FarHazeWays = 256;
float4 _FarHaze[FarHazeWays];

static const float EarthUnwritten = 6371000.0;

float WorldBend()
{
    return _WorldShape.z > 0.5 ? _WorldShape.x : 1.0 / EarthUnwritten;
}

float WorldShell()
{
    return _WorldShape.z > 0.5 ? _WorldShape.y : EarthUnwritten;
}

#if defined(LOW_HAZE)
float4 _AirLow;
static const float LowHazeEven = 100.0, LowHazeHigh = 1200.0, ClearAirHigh = 8000.0;

float LowHazeMet(float high, float flatSq)
{
    float left = exp(-max(high - LowHazeEven, 0.0) / LowHazeHigh);
    float rise = high - _AirLow.z, filled = min(high, LowHazeEven) + LowHazeHigh * (1.0 - left);
    float level = abs(rise) < 1.0 ? 1.0 : rise;
    return min((abs(rise) < 1.0 ? left : (filled - _AirLow.y) / level) * (1.0 + flatSq * _AirLow.w), 1.0);
}

float ClearAirMet(float high, float flatSq)
{
    float thins = max(high + _AirLow.z - 2.0 * LowHazeEven, 0.0) * (0.5 / ClearAirHigh);
    return min((1.0 - thins * (1.0 - 0.5 * thins)) * (1.0 + flatSq * _AirLow.w * (LowHazeHigh / ClearAirHigh)), 1.0);
}
#endif

half AirSeen(float dist)
{
    float thick = max(dist - _Air.w, 0.0) * _Air.y;
    return (half)(exp(-dist * _Air.x) * exp(-thick * thick));
}

half AirSeenToward(float3 toward)
{
    float dist = length(toward);
    #if defined(LOW_HAZE)
    float high = toward.y + _WorldSpaceCameraPos.y, flatSq = dot(toward.xz, toward.xz);
    float thick = max(dist - _Air.w, 0.0) * _Air.y, clear = _Air.x - _AirLow.x;
    return (half)exp(-dist * (clear * ClearAirMet(high, flatSq) + _AirLow.x * LowHazeMet(high, flatSq)) - thick * thick);
    #else
    return AirSeen(dist);
    #endif
}

half AirSeenAt(float3 trueWS)
{
    return AirSeenToward(trueWS - _WorldSpaceCameraPos);
}

half3 AiredBy(half3 color, float dist)
{
    return lerp(unity_FogColor.rgb, color, AirSeen(dist));
}

half3 AiredByAt(half3 color, float3 trueWS)
{
    return lerp(unity_FogColor.rgb, color, AirSeenAt(trueWS));
}

half3 FarHaze(float3 direction)
{
    float turn = atan2(direction.z, direction.x) * 0.15915494;
    float way = frac(turn) * FarHazeWays;
    int below = (int)floor(way) % FarHazeWays;
    float3 before = _FarHaze[(below + FarHazeWays - 1) % FarHazeWays].rgb, from = _FarHaze[below].rgb;
    float3 to = _FarHaze[(below + 1) % FarHazeWays].rgb, after = _FarHaze[(below + 2) % FarHazeWays].rgb;
    float t = way - floor(way), t2 = t * t, t3 = t2 * t;
    float3 c = 0.5 * (2.0 * from + (to - before) * t + (2.0 * before - 5.0 * from + 4.0 * to - after) * t2 + (3.0 * from - before - 3.0 * to + after) * t3);
    return (half3)max(c, 0.0);
}

float FarHazeWide(float3 direction)
{
    float way = frac(atan2(direction.z, direction.x) * 0.15915494) * FarHazeWays;
    int below = (int)floor(way) % FarHazeWays;
    return lerp(_FarHaze[below].a, _FarHaze[(below + 1) % FarHazeWays].a, way - floor(way));
}

static const float RingSteepFrom = 0.015, RingSteepTo = 0.08, RingSteepFromInFog = 0.35, RingSteepToInFog = 0.95, RingWholeInFog = 0.5;

half3 HazeToward(float3 toward)
{
    float down = -toward.y / max(length(toward), 1e-4);
    float inFog = saturate(_AirAloft.x / RingWholeInFog);
    return lerp(FarHaze(toward), unity_FogColor.rgb, (half)smoothstep(lerp(RingSteepFrom, RingSteepFromInFog, inFog), lerp(RingSteepTo, RingSteepToInFog, inFog), down));
}

static const float AloftLowest = 0.004, AloftColoured = 0.15, AloftLeast = 0.02;

half SkyThroughFog(float up)
{
    float thick = _AirAloft.x / max(up, AloftLowest);
    return (half)max(exp(-thick * thick), AloftLeast);
}

half3 HazeBehind(float3 toward)
{
    half3 haze = HazeToward(toward);
    [branch] if (_AirAloft.x > 0.0 && toward.y > 0.0)
    {
        float up = toward.y / max(length(toward), 1e-4);
        haze *= lerp((half3)1.0, lerp((half3)1.0, (half3)_AirAloft.yzw, (half)saturate(up / AloftColoured)), SkyThroughFog(up));
    }
    return haze;
}

half3 SkyLightBy(half3 byDay, half byNight, float3 trueWS, float night)
{
    return lerp(byDay, HazeToward(trueWS - _WorldSpaceCameraPos) * byNight, (half)saturate(night));
}

#ifdef PEAK_CLOUD
#include "PeakCloud.hlsl"
#endif

half3 AiredToward(half3 color, float3 trueWS)
{
#ifdef PEAK_CLOUD
    color = (half3)PeakClouded(color, trueWS);
#endif
    float3 toward = trueWS - _WorldSpaceCameraPos;
    return lerp(HazeBehind(toward), color, AirSeenToward(toward));
}

half3 Aired(half3 color, float3 positionWS)
{
    return AiredToward(color, positionWS);
}

static const float DullFrom = 3000.0, DullSpan = 8000.0;
static const half3 DullLuma = half3(0.2126, 0.7152, 0.0722);

half3 DulledFar(half3 color, float3 trueWS, half dulls)
{
    float3 toward = trueWS - _WorldSpaceCameraPos;
    float through = max(length(toward.xz) - DullFrom, 0.0) / DullSpan;
    #if defined(LOW_HAZE)
    through *= LowHazeMet(trueWS.y, dot(toward.xz, toward.xz));
    #endif
    float dull = dulls * (1.0 - exp(-through));
    half3 sky = FarHaze(toward);
    half3 skyAsBright = sky * (dot(color, DullLuma) / max(dot(sky, DullLuma), 1e-4));
    return lerp(color, skyAsBright, dull);
}

float WorldDrop(float flat)
{
    return flat * flat * 0.5 * WorldBend();
}

float WorldDropSlope(float flat)
{
    float nearer = max(flat - 1.0, 0.0), further = flat + 1.0;
    return (WorldDrop(further) - WorldDrop(nearer)) / (further - nearer);
}

float3 WorldBent(float3 positionWS)
{
    positionWS.y -= WorldDrop(length(positionWS.xz - _WorldSpaceCameraPos.xz));
    return positionWS;
}

#ifdef UNITY_SPACE_TRANSFORMS_INCLUDED
float4 BentClip(float3 positionWS)
{
    return TransformWorldToHClip(WorldBent(positionWS));
}
#endif

float3 WorldBentNormal(float3 normalWS, float3 positionWS)
{
    float2 flat = positionWS.xz - _WorldSpaceCameraPos.xz;
    float away = length(flat);
    if (away < 1e-3) return normalWS;
    float2 out2 = flat / away * WorldDropSlope(away);
    return normalize(normalWS + float3(out2.x, 0.0, out2.y));
}

float3 EarthBent(float3 positionWS)
{
    positionWS = WorldBent(positionWS);
    float3 rel = positionWS - _WorldSpaceCameraPos;
    float far = length(rel);
    float drawn = _Air.z > 0.0 ? _Air.z : 7000.0;
    return far > drawn ? _WorldSpaceCameraPos + rel * (drawn / far) : positionWS;
}

static const float LowestEye = 0.5;

float EyeOver(float level)
{
    return max(_WorldSpaceCameraPos.y - level, LowestEye);
}

float HorizonDip(float height)
{
    return sqrt(2.0 * max(height, LowestEye) * WorldBend());
}

float HorizonAway(float height)
{
    return sqrt(2.0 * max(height, LowestEye) * WorldShell());
}

float SeaMetBy(float below, float height)
{
    float bend = WorldBend();
    if (bend <= 0.0) return below > 0.0 ? height / below : -1.0;
    float dip = HorizonDip(height);
    float k = below * below - dip * dip;
    return k > 0.0 ? WorldShell() * (below - sqrt(k)) : -1.0;
}

#endif
