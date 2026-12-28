// How anything is lit and seen in the city under the sea (brief 361), by the game's own clear water (UnderClear.hlsl) and the numbers its page has too (DeepNumbers.hlsl): the sun bent down by the
// water with the nets and the shafts the waves cut in it, the sky by how much of it a place sees (laid in each corner once), the living lamps, what the water leaves of a thing on the way to the eye,
// and an eye that is used to where it is (DeepEye.cs, _DeepGain). The light the water itself sends back is laid over the whole picture afterwards (DeepVeil.shader).
// Only the deep's own shaders include it: nothing else in the game asks anything of it at any dot.
#ifndef BOAT_DEEP_LIT
#define BOAT_DEEP_LIT

#define DEEP_WATER
#include "../../../World/Shaders/EffectClock.hlsl"
#include "../../../Sea/Shaders/Underwater.hlsl"
float _SeaLevel, _SeaUnder;
TEXTURE2D(_SeaSmall0); SAMPLER(sampler_SeaSmall0);
#include "../../../Sea/Shaders/UnderClear.hlsl"
#include "DeepNumbers.hlsl"

float4 _DeepGain;
float4 _DeepFed;
float4 _DeepPlace;
float4 _DeepReachWay, _DeepReachLies;
TEXTURE2D(_DeepReach); SAMPLER(sampler_DeepReach);

float3 DeepLeft(float depth)
{
    return exp(-ClearFalls * max(depth, 0.0));
}

float3 DeepThrough(float metres)
{
    return exp(-ClearLost * DeepClearer * max(metres, 0.0));
}

float3 DeepOwn(float3 p)
{
    return (p - _DeepPlace.xyz) * float3(_DeepPlace.w, 1.0, _DeepPlace.w);
}

float DeepFedAt(float3 p)
{
    float3 own = DeepOwn(p);
    float street = smoothstep(DeepFedFrom, DeepFedWhole, own.y), done = smoothstep(_DeepFed.x - 2.0, _DeepFed.x + 2.0, own.x);
    return lerp(1.0, lerp(_DeepFed.y, 1.0 + _DeepFed.z * exp(-abs(own.x - _DeepFed.x) * DeepFedNear), done), street) * _DeepFed.w;
}

float DeepReached(float3 p)
{
    float3 own = DeepOwn(p);
    float2 uv = (own.xz - _DeepReachWay.xy * own.y - _DeepReachLies.xy) * _DeepReachLies.zw;
    float2 kept = SAMPLE_TEXTURE2D_LOD(_DeepReach, sampler_DeepReach, uv, 0).rg;
    float past = max(-own.y * DeepReachUnit - kept.x, 0.0), apart = max(kept.y - kept.x * kept.x, DeepReachSpread * DeepReachUnit * DeepReachUnit);
    float lit = saturate((apart / (apart + past * past) - 0.25) / 0.75);
    return any(abs(uv - 0.5) > 0.5) ? 1.0 : lit;
}

float DeepShafts(float3 p, float3 sunWay, float across)
{
    float2 q = p.xz + sunWay.xz / sunWay.y * (_SeaLevel - p.y);
    float soft = DeepShaftsSoft * log2(max(across, 1.0));
    float broad = SAMPLE_TEXTURE2D_LOD(_SeaSmall0, sampler_SeaSmall0, q / 61.0, 1.5 + soft).a, close = SAMPLE_TEXTURE2D_LOD(_SeaSmall0, sampler_SeaSmall0, q.yx / 43.0 + 0.37, 1.5 + soft).a;
    return min(exp(DeepShaftsSharp * (1.9 * broad + 1.5 * close) - DeepShaftsRare), DeepShaftsTo);
}

float3 DeepSun(Light light)
{
    return UnderSunLight(light) * float3(DeepSunRed, DeepSunGreen, DeepSunBlue) / max(saturate(light.direction.y), 0.2);
}

struct DeepSurface
{
    float3 albedo, n, p, lamps;
    float sky, gives, shine, sunHere, pixel;
};

float3 DeepLitThing(DeepSurface s)
{
    Light light = GetMainLight();
    float depth = max(_SeaLevel - s.p.y, 0.0);
    float3 sunWay = UnderSunWay(light.direction), left = DeepLeft(depth) * SkyEnters;
    float facing = dot(s.n, sunWay), face = max(facing, 0.0) + s.gives * max(-facing, 0.0), sun = 0.0;
    [branch] if (s.sunHere * face > 0.001)
    {
        float beams = DeepShaftsLeast + DeepShaftsMost * min(DeepShafts(s.p, sunWay, 1.0), DeepShaftsLand);
        sun = s.sunHere * DeepReached(s.p + s.n * 0.34) * face * lerp(1.0, beams, smoothstep(DeepShaftsFrom, DeepShaftsWhole, depth))
            * UnderGathered(s.p.xz, depth, sunWay.xz / sunWay.y, s.pixel);
    }
    float3 direct = DeepSun(light) * left * (exp(-depth / DeepSunFades) * sun);
    float above = DeepSkyFromBelow + (1.0 - DeepSkyFromBelow) * lerp(s.n.y, 1.0, s.gives), sees = DeepSkyLeast + DeepSkyMost * pow(max(s.sky, 0.0), DeepSkyCurve);
    float3 around = SampleSH(half3(0.0, 1.0, 0.0)) * left * (DeepSkyGain * sees * above);
    float3 lamp = s.lamps * s.lamps * (DeepLampGain * DeepFedAt(s.p));
    float3 v = normalize(_WorldSpaceCameraPos - s.p), h = normalize(v + sunWay);
    float rim = pow(saturate(1.0 - dot(s.n, v)), 4.0);
    return s.albedo * (direct + around + lamp) + s.shine * (direct * pow(saturate(dot(s.n, h)), DeepShineSharp) * DeepShineSun + (around + lamp) * rim * DeepShineRound);
}

float3 DeepSeen(float3 colour, float3 p)
{
    return colour * DeepThrough(length(p - _WorldSpaceCameraPos)) * _DeepGain.rgb;
}

#endif
