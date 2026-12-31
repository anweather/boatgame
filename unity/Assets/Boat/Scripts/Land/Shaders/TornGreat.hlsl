// What only a great fall one can walk behind has (634, -great-fall), for RiverWater.shader with _RIVER_GREAT beside all of TornFall.hlsl: from behind, the
// world outside is seen through the clear water and torn up by it, the white parts glow with the daylight in front of them and the thick ones are amber; a
// lamp held near lights the drops; and in the spray a piece of rainbow, only where the sun reaches it and only 40 to 42 degrees from the eye's own shadow.
#ifndef BOAT_TORN_GREAT
#define BOAT_TORN_GREAT

#include "../../Light/Shaders/FireLight.hlsl"

TEXTURE2D_X(_CameraOpaqueTexture);

half3 GreatBow(float3 view, float3 sun, half3 light)
{
    float across = dot(view, -sun);
    [branch] if (across < 0.72 || across > 0.79) return half3(0.0, 0.0, 0.0);
    float t = saturate((0.7716 - across) * 32.0), h = t * 0.78;
    half3 hues = saturate(abs(frac(h + float3(0.0, 2.0 / 3.0, 1.0 / 3.0)) * 6.0 - 3.0) - 1.0);
    return hues.bgr * light * (smoothstep(0.735, 0.744, across) * smoothstep(0.777, 0.768, across));
}

half4 GreatBehind(half4 fallen, float4 spot, float3 view, float2 way, float2 leans, float lit, half3 light, half3 sky, float peat)
{
    float behind = smoothstep(0.0, 0.25, dot(view, float3(way.x, 0.0, way.y)));
    [branch] if (behind <= 0.0) return fallen;
    float2 at = clamp(spot.xy / _ScaledScreenParams.xy + leans * float2(0.055, 0.09), float2(0.002, 0.002), float2(0.998, 0.998));
    half3 beyond = SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, at, 0.0).rgb;
    half3 through = beyond * lerp(half3(0.86, 0.93, 0.9), half3(0.9, 0.7, 0.42), peat);
    half3 glows = (sky * 0.75 + light * 0.3) * (0.1 + 1.25 * lit * lit) * lerp(half3(0.95, 0.98, 1.0), half3(1.0, 0.82, 0.5), 0.75 * peat);
    half3 seen = lerp(through, glows, saturate(fallen.a * (0.45 + 0.75 * lit) - 0.12));
    return half4(lerp(fallen.rgb, seen * fallen.a, behind), fallen.a);
}

half3 GreatLamp(float3 world, float3 view) { return FireLightOn(world, -view, 0.6, _RiverClock); }

#endif
