// The reef's rock under the city of the deep, painted (DeepRock.shader, brief 361): the stone's grain and cracks are the broken cliffs' own (BrokenRock.hlsl); its joints, colours, the
// crust that grows on it and the light laid in its corners are the reef's (DeepRockMade.cs); its sand lies in small ripples.
#ifndef BOAT_DEEP_ROCK
#define BOAT_DEEP_ROCK

#include "DeepGrain.hlsl"
#include "DeepLit.hlsl"

struct Attributes
{
    float4 positionOS : POSITION;
    half4 colour : COLOR;
    float4 way : TEXCOORD0;
    half4 light : TEXCOORD1;
    half4 what : TEXCOORD2;
};

struct Varyings
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    float3 normalWS : TEXCOORD1;
    float3 local : TEXCOORD2;
    half4 colour : TEXCOORD3;
    half4 light : TEXCOORD4;
};

Varyings Vert(Attributes input)
{
    Varyings o;
    o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
    o.normalWS = TransformObjectToWorldNormal(normalize(input.way.xyz * 2.0 - 1.0));
    o.local = input.positionOS.xyz;
    o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
    o.colour = half4(input.colour.rgb, saturate(input.what.r * 255.0));
    o.light = input.light;
    return o;
}

float DeepJoints(float3 p, float footprint)
{
    float3 leant = p + 2.2 * float3(RockNoise(p / 13.0), RockNoise(p / 17.0 + 5.0), RockNoise(p / 13.0 + 9.0));
    float wide = 0.02 + footprint * 0.09;
    float upright = 1.0 - saturate(abs(RockNoise(leant / float3(6.5, 21.0, 6.5) + 3.0)) / wide);
    float level = 1.0 - saturate(abs(RockNoise(leant / float3(26.0, 4.6, 26.0) + 13.0)) / wide);
    return max(upright, level) * RockSeen(3.5, footprint) * saturate(0.55 + 1.3 * RockNoise(p / 15.0 + 31.0));
}

float3 DeepStone(float3 p, float3 n, float3 base, float footprint, out float3 bent)
{
    float grain = RockGrain(p, footprint), crack = RockCracks(p, footprint) * 0.5, joint = DeepJoints(p, footprint) * 0.35, near = RockSeen(0.31, footprint);
    float4 broad = DeepNoise(p / 1.3), cups = 0.0;
    [branch] if (near > 0.0) cups = DeepCups(p * 9.0) * DeepFades(footprint, 9.0);
    float crust = smoothstep(0.52, 0.68, DeepNoise(p / 0.62 + 7.0).w) * near;
    float3 c = base * (0.8 + 0.42 * broad.w + 0.5 * grain);
    c = lerp(c, c * float3(1.25, 0.86, 0.92), 0.7 * crust);
    c *= (1.0 - 0.55 * crack) * (1.0 - 0.3 * joint) * lerp(1.0, 0.74 + 0.5 * cups.w, near);
    float e = max(0.05, footprint * 0.7);
    float3 rise = float3(RockGrain(p + float3(e, 0, 0), footprint), RockGrain(p + float3(0, e, 0), footprint), RockGrain(p + float3(0, 0, e), footprint)) - grain;
    bent = DeepLeant(n, broad.xyz * 0.13 + rise / e * 0.1 + cups.xyz * (0.16 * near));
    return c;
}

float3 DeepSand(float3 p, float3 n, float3 base, float footprint, out float3 bent)
{
    float turn = dot(p.xz, float2(5.2, 2.6)) + 9.4 * DeepNoise(float3(p.xz / 3.4, 3.0)).w, seen = 1.0 - smoothstep(0.5, 1.6, footprint * 5.8);
    float4 fine = DeepNoise(p * 21.0) * DeepFades(footprint, 21.0);
    bent = DeepLeant(n, float3(5.2, 0.0, 2.6) * (cos(turn) * 0.022 * seen) + fine.xyz * 0.06);
    return base * (0.9 + 0.075 * (sin(turn) + 1.0) * seen + 0.14 * (fine.w - 0.5));
}

half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
{
    float3 p = input.positionWS, n = normalize(input.normalWS), base = SRGBToLinear(input.colour.rgb), bent, sandBent;
    float footprint = max(length(ddx(input.local)), length(ddy(input.local))), sandy = smoothstep(0.3, 0.7, input.colour.a);
    float3 c = 0.0;
    bent = sandBent = n;
    [branch] if (sandy < 1.0) c = DeepStone(input.local, n, base, footprint, bent);
    [branch] if (sandy > 0.0)
    {
        float3 sand = DeepSand(input.local, n, base, footprint, sandBent);
        c = lerp(c, sand, sandy);
        bent = normalize(lerp(bent, sandBent, sandy));
    }
    Light light = GetMainLight(TransformWorldToShadowCoord(p));
    DeepSurface s;
    s.albedo = c;
    s.n = bent;
    s.p = p;
    s.lamps = input.light.gba;
    s.sky = input.light.r;
    s.gives = 0.0;
    s.shine = 0.02;
    s.sunHere = light.shadowAttenuation;
    s.pixel = footprint * 2.0;
    return half4(DeepSeen(DeepLitThing(s) * (front ? 1.0 : 0.25), p), 1.0);
}

#endif
