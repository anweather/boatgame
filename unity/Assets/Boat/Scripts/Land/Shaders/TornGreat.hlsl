// What only a great fall one can walk behind has (634, -great-fall), for RiverWater.shader with _RIVER_GREAT beside all of TornFall.hlsl: from behind, the
// world outside is seen through the clear water and torn up by it, the white parts glow with the daylight in front of them and the thick ones are amber; a
// lamp held near lights the drops; and in the spray a piece of rainbow, only where the sun reaches it and only 40 to 42 degrees from the eye's own shadow.
#ifndef BOAT_TORN_GREAT
#define BOAT_TORN_GREAT

#include "../../Light/Shaders/FireLight.hlsl"

TEXTURE2D_X(_CameraOpaqueTexture);

float4 _SeaWind;

static const float GreatPlumeFrom = 4.0, GreatPlumeRises = 46.0, GreatPlumeTurns = 0.045;

float GreatPlumeHigh(float age) { return GreatPlumeRises * age * (0.2 + 0.8 * age); }

float GreatPlumeFar(float3 off) { return smoothstep(70.0, 260.0, length(off.xz)); }

float GreatPlumeSeen(float3 centre) { return smoothstep(11.0, 24.0, distance(centre.xz, _WorldSpaceCameraPos.xz)); }

float3 GreatPlume(float3 centre, float4 run, float4 way, out float age)
{
    age = frac(_RiverClock * GreatPlumeTurns + run.z);
    float shows = GreatPlumeSeen(centre), size = way.w * (0.55 + 1.5 * age) * (1.0 + 1.1 * GreatPlumeFar(centre - _WorldSpaceCameraPos)) * (shows > 0.01 ? 1.0 : 0.0);
    float sways = sin(_RiverClock * 0.21 + run.z * 40.0);
    centre += float3(way.x, 0.0, way.y) * (1.5 * age + sways * age);
    centre += float3(_SeaWind.x, 0.0, _SeaWind.y) * (min(_SeaWind.w, 14.0) * 1.5 * age * age) + float3(0.0, GreatPlumeHigh(age), 0.0);
    return centre + UNITY_MATRIX_V[0].xyz * (run.x * size * 1.25) + UNITY_MATRIX_V[1].xyz * (run.y * size);
}

half3 GreatBow(float3 view, float3 sun, half3 light)
{
    float across = dot(view, -sun);
    [branch] if (across < 0.72 || across > 0.79) return half3(0.0, 0.0, 0.0);
    float t = saturate((0.7716 - across) * 32.0), h = t * 0.78;
    half3 hues = saturate(abs(frac(h + float3(0.0, 2.0 / 3.0, 1.0 / 3.0)) * 6.0 - 3.0) - 1.0);
    light *= smoothstep(0.35, 0.9, dot(light, half3(0.33, 0.34, 0.33)));
    return hues.bgr * light * (smoothstep(0.735, 0.744, across) * smoothstep(0.777, 0.768, across));
}

half4 GreatBehind(half4 fallen, float4 spot, float3 view, float2 way, float2 leans, float lit, half3 light, half3 sky, float peat)
{
    float behind = smoothstep(0.0, 0.25, dot(view, float3(way.x, 0.0, way.y)));
    [branch] if (behind <= 0.0) return fallen;
    float2 at = clamp(spot.xy / _ScaledScreenParams.xy + leans * float2(0.055, 0.09), float2(0.002, 0.002), float2(0.998, 0.998));
    half3 beyond = SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, at, 0.0).rgb;
    half3 through = beyond * lerp(half3(0.86, 0.93, 0.9), half3(0.9, 0.7, 0.42), peat);
    half3 glows = (sky * 0.62 + light * 0.2) * (0.1 + 1.25 * lit * lit) * lerp(half3(0.95, 0.98, 1.0), half3(1.0, 0.82, 0.5), 0.75 * peat);
    half3 seen = lerp(through, glows, saturate(fallen.a * (0.45 + 0.75 * lit) - 0.12));
    return half4(lerp(fallen.rgb, seen * fallen.a, behind), fallen.a);
}

half4 GreatShone(float3 world)
{
    half3 lamp = FireLightOn(world, normalize(_WorldSpaceCameraPos - world), 0.6, _RiverClock);
    return half4(lamp, GetMainLight(TransformWorldToShadowCoord(world)).shadowAttenuation);
}

#endif
