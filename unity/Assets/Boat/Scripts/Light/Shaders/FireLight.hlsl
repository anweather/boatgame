// The fires' light on the ground, its grass and the smoke (X32, FireLights.cs): up to eight fires, each a place, a reach and a
// colour, a tight pool falling off fast as a lamp as wide as the fire does and gone at its reach (X42), held close by (LampHeld.hlsl), wrapped round so a blade or a puff lit from the side still takes
// some, flickering a little by each fire's own beat (on the effects' clock, X49: each beat a whole number of turns over its loop), and on the ground shadowed where a Unity light casting shadows stands at its fire (FireLightShadowedOn).
#ifndef BOAT_FIRE_LIGHT
#define BOAT_FIRE_LIGHT

#include "../../World/Shaders/EffectClock.hlsl"
#include "LampHeld.hlsl"

float4 _FireLightAt[8];
float4 _FireLightOf[8];
float _FireLightSoft[8];
float4 _FireLightShadowAt[8];

float FireLightFlicker(float slot, float t)
{
    return 1.0 + 0.025 * sin(t * EffectTurns(10.7) + slot * 2.3) + 0.015 * sin(t * EffectTurns(23.1) + slot * 1.1) + 0.012 * sin(t * EffectTurns(4.3) + slot * 0.7) + 0.008 * sin(t * EffectTurns(37.0) + slot);
}

half3 FireLightOf(int i, float3 p, float3 n, float wrap, float t)
{
    float reach = _FireLightAt[i].w;
    float3 to = _FireLightAt[i].xyz - p;
    float d2 = dot(to, to);
    float r2 = reach * reach;
    [branch] if (reach <= 0.0 || d2 >= r2) return half3(0.0, 0.0, 0.0);
    float edge = 1.0 - d2 / r2;
    float facing = saturate((dot(n, to * rsqrt(max(d2, 1e-4))) + wrap) / (1.0 + wrap));
    float3 near = _FireLightOf[i].rgb * (edge * edge * edge / (d2 + max(_FireLightSoft[i], 1.0)));
    return near * (LampHeldShare(near) * facing * FireLightFlicker(_FireLightOf[i].w, t));
}

half3 FireLightUnder(float3 p, float high, float t)
{
    half3 sum = half3(0.0, 0.0, 0.0);
    [unroll] for (int i = 0; i < 8; i++) sum += FireLightOf(i, p, float3(0.0, -1.0, 0.0), 1.0, t) * exp(-max(p.y - _FireLightAt[i].y, 0.0) / high);
    return sum;
}

half3 FireLightOn(float3 p, float3 n, float wrap, float t)
{
    half3 sum = half3(0.0, 0.0, 0.0);
    [unroll] for (int i = 0; i < 8; i++) sum += FireLightOf(i, p, n, wrap, t);
    return sum;
}

#if USE_CLUSTER_LIGHT_LOOP && defined(ADDITIONAL_LIGHT_CALCULATE_SHADOWS)
half FireLightShadow(float3 at, float3 p, float2 screenUV)
{
    half shade = 1.0;
    ClusterIterator lights = ClusterInit(screenUV, p, 0);
    uint lightIndex;
    [loop] while (ClusterNext(lights, lightIndex))
    {
        lightIndex += URP_FP_DIRECTIONAL_LIGHTS_COUNT;
#if USE_STRUCTURED_BUFFER_FOR_LIGHT_DATA
        float3 there = _AdditionalLightsBuffer[lightIndex].position.xyz;
#else
        float3 there = _AdditionalLightsPosition[lightIndex].xyz;
#endif
        float3 off = there - at;
        [branch] if (dot(off, off) < 0.25)
        {
            float3 toward = there - p;
            shade = AdditionalLightRealtimeShadow(lightIndex, p, half3(toward * rsqrt(max(dot(toward, toward), 1e-4))));
        }
    }
    return shade;
}
#else
half FireLightShadow(float3 at, float3 p, float2 screenUV)
{
    return 1.0;
}
#endif

half3 FireLightShadowedOn(float3 p, float3 n, float wrap, float t, float2 screenUV)
{
    half3 sum = half3(0.0, 0.0, 0.0);
    [unroll] for (int i = 0; i < 8; i++)
    {
        half3 lit = FireLightOf(i, p, n, wrap, t);
        [branch] if (_FireLightShadowAt[i].w > 0.5 && any(lit > 0.0)) lit *= FireLightShadow(_FireLightShadowAt[i].xyz, p, screenUV);
        sum += lit;
    }
    return sum;
}

#endif
