// The light the sea throws up onto rock that hangs over it (brief 420), in the nets the game's sea draws on its own bottom (UnderNets, UnderClear.hlsl, whose sum this is line for
// line, slowed): asked for a place, it says where on the water its light comes from (ThrownFrom) and how much comes (ThrownNets); whoever asks looks whether the sun is on the
// water there. Low over the water the net is
// fine, high over it wide. ThrownSky is the sky's own light sent up by the pale shallow under the land, turquoise, there where no sun is on the water too.
#ifndef BOAT_SEA_THROWN
#define BOAT_SEA_THROWN

#include "../../World/Shaders/EffectClock.hlsl"

static const float ThrownTo = 95.0, ThrownNear = 2.4, ThrownFar = 8.0, ThrownStrong = 2.1, ThrownGlow = 0.95, ThrownSlow = 0.7;

float3 ThrownFrom(float3 p, float3 toSun)
{
    float high = max(p.y, 0.0), low = max(toSun.y, 0.16);
    return float3(p.x + toSun.x / low * high, 0.4, p.z + toSun.z / low * high);
}

float ThrownIn(float lies)
{
    return saturate(3.2 * lies - 0.5);
}

float ThrownNet(float2 at, float time, float slow)
{
    at = fmod(at + 62831.853, 6.2831853) - 250.0;
    float2 i = at;
    float sum = 1.0;
    [unroll] for (int k = 0; k < 4; k++)
    {
        float t = 23.0 + time * EffectTurns(slow * (k == 0 ? -1.25 : k == 1 ? -0.42 : k == 2 ? -0.13 : 0.09));
        i = at + float2(cos(t - i.x) + sin(t + i.y), sin(t - i.y) + cos(t + i.x));
        sum += rcp(max(length(at * 0.005 / float2(sin(i.x + t), cos(i.y + t))), 1e-3));
    }
    float bright = abs(1.17 - pow(sum * 0.25, 1.4)), square = bright * bright;
    return min(square * square * bright / 0.268, 5.0);
}

float ThrownAt(float2 at, float wide, float time, float slow, float footprint)
{
    float2 warp = 0.3 * wide * float2(sin(at.y / (2.3 * wide) + time * EffectTurns(0.31 * slow)), sin(at.x / (2.9 * wide) - time * EffectTurns(0.27 * slow)));
    float net = 0.7 * ThrownNet((at + warp) * 1.4 / wide, time, slow) + 0.3 * ThrownNet((at - warp) * 0.9 / wide + 2.1, time, slow * 0.6);
    return lerp(1.0, net, saturate(1.5 - 4.0 * footprint / wide));
}

float ThrownNets(float3 p, float3 n, float3 toSun, float time, float footprint)
{
    float high = max(p.y, 0.0), low = max(toSun.y, 0.16);
    float faces = saturate(0.3 + 0.8 * dot(n, normalize(float3(toSun.x, -low, toSun.z))) + 0.35 * saturate(-n.y)) * (1.0 + 1.9 * pow(1.0 - saturate(toSun.y), 4.0));
    [branch] if (faces <= 0.0 || high > ThrownTo * 1.6 || toSun.y < 0.01) return 0.0;
    float2 at = ThrownFrom(p, toSun).xz;
    float net = lerp(ThrownAt(at, ThrownNear, time, ThrownSlow, footprint), ThrownAt(at, ThrownFar, time, ThrownSlow * 0.7, footprint), smoothstep(8.0, 45.0, high));
    return ThrownStrong * faces * net * exp(-high / ThrownTo);
}

float3 ThrownSky(float3 p, float3 n, float time, float footprint, float3 sky)
{
    float high = max(p.y, 0.0), under = saturate(0.25 - n.y) * exp(-high / 120.0);
    [branch] if (under <= 0.0) return 0.0;
    float net = lerp(ThrownAt(p.xz, ThrownNear, time, ThrownSlow, footprint), ThrownAt(p.xz, ThrownFar, time, ThrownSlow * 0.7, footprint), smoothstep(8.0, 45.0, high));
    return sky * float3(0.30, 0.86, 0.80) * (ThrownGlow * under * (0.3 + 0.7 * net));
}

#endif
