// A house of the city under the sea, drawn by the kit's own shader (Kit.shader, KIT_DEEP, brief 361): each corner says its colour, the light laid in it (red the sky's share, then the lamps') and what it is made of (DeepStuff:
// rock 0, sand 1, coral 2, bone 3, oak 4, silk 5, kelp 6, net 7, cord 8, glow 9, shell 10, ember 11, stave 12, iron 13) and how far it gives to the water. One draw a house; lit and seen by DeepLit.hlsl, as the reef is.
#ifndef BOAT_KIT_DEEP
#define BOAT_KIT_DEEP

#define DEEP_WATER
#include "../../World/Shaders/EffectClock.hlsl"
#include "../../Sea/Shaders/Underwater.hlsl"
float _SeaLevel, _SeaUnder;
TEXTURE2D(_SeaSmall0); SAMPLER(sampler_SeaSmall0);
#include "../../Sea/Shaders/UnderClear.hlsl"
#include "../../Sea/Shaders/DeepLit.hlsl"
#include "../../Look/Shaders/DeepGrain.hlsl"

static const int DeepCoral = 2, DeepBone = 3, DeepOak = 4, DeepSilk = 5, DeepKelp = 6, DeepNet = 7, DeepGlow = 9, DeepShell = 10, DeepStave = 12, DeepIron = 13;
static const float DeepGlowsBy = 7.0;

struct DeepAttributes
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    half4 colour : COLOR;
    half4 light : TEXCOORD0;
    half4 what : TEXCOORD1;
};

struct DeepVaryings
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    float3 normalWS : TEXCOORD1;
    float3 own : TEXCOORD2;
    half4 colour : TEXCOORD3;
    half4 light : TEXCOORD4;
    nointerpolation int stuff : TEXCOORD5;
};

float3 DeepSways(float3 p, float t)
{
    return float3(sin(t * EffectTurns(0.9) + p.x * 0.6 + p.y * 0.8) * 0.34, sin(t * EffectTurns(1.3) + p.x) * 0.06, cos(t * EffectTurns(0.75) + p.z * 0.6 + p.y * 0.7) * 0.34);
}

DeepVaryings KitForwardVertex(DeepAttributes input)
{
    DeepVaryings o;
    float3 p = input.positionOS.xyz, n = input.normalOS;
    float t = _EffectTime, g = input.what.g;
    o.own = p;
    o.stuff = (int)(input.what.r * 255.0 + 0.5);
    [branch] if (g > 0.0)
    {
        [branch] if (o.stuff >= DeepSilk && o.stuff <= DeepNet)
        {
            const float3 k = float3(1.9, 2.6, 2.1);
            float a = dot(p, k) - t * EffectTurns(2.3), b = dot(p, k.zxy * 0.43) - t * EffectTurns(1.27);
            p += n * (g * (sin(a) * 0.1 + sin(b) * 0.2));
            n = DeepLeant(n, g * (k * (cos(a) * 0.1) + k.zxy * (0.43 * cos(b) * 0.2)));
        }
        p += g * DeepSways(p, t);
    }
    o.positionWS = TransformObjectToWorld(p);
    o.normalWS = TransformObjectToWorldNormal(n);
    o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
    o.colour = input.colour;
    o.light = input.light;
    return o;
}

struct DeepDressed
{
    float3 albedo, n;
    float shine, gives;
};

DeepDressed DeepGrown(float3 p, float3 n, float3 base, float footprint)
{
    DeepDressed d;
    float4 broad = DeepNoise(p * 2.6), cups = DeepCups(p * 13.0) * DeepFades(footprint, 13.0), fine = 0.0;
    float close = DeepFades(footprint, 40.0);
    [branch] if (close > 0.0) fine = DeepCups(p * 40.0) * close;
    float seen = DeepFades(footprint, 13.0);
    d.n = DeepLeant(n, broad.xyz * 0.22 + cups.xyz * 0.36 + fine.xyz * 0.1);
    d.albedo = base * (0.85 + 0.42 * broad.w) * lerp(1.0, 0.72 + 0.55 * cups.w, seen) * lerp(1.0, 0.9 + 0.3 * fine.w, close);
    d.shine = 0.05;
    d.gives = 0.0;
    return d;
}

DeepDressed DeepPlain(float3 p, float3 n, float3 base, float3 by, float high, float2 tones, float shine, float footprint)
{
    DeepDressed d;
    float seen = DeepFades(footprint, max(by.x, max(by.y, by.z)));
    float4 grain = DeepNoise(p * by);
    d.n = DeepLeant(n, grain.xyz * by * (high * seen));
    d.albedo = base * lerp(tones.x + tones.y * 0.5, tones.x + tones.y * grain.w, seen);
    d.shine = shine;
    d.gives = 0.0;
    return d;
}

DeepDressed DeepPlanked(float3 p, float3 n, float3 base, float footprint)
{
    bool level = abs(n.y) > 0.7;
    float row = (level ? p.z : p.y) / 0.27, off = frac(row) - 0.5, seen = 1.0 - smoothstep(0.08, 0.4, footprint / 0.27), lip = saturate((abs(off) * 2.0 - 0.86) / 0.14);
    DeepDressed d = DeepPlain(p, n, base, level ? float3(1.6, 1.6, 17.0) : float3(1.6, 17.0, 1.6), 0.004, float2(0.7, 0.6), 0.02, footprint);
    float tilt = sign(off) * lip * (1.0 - lip) * 3.2 * seen;
    d.n = DeepLeant(d.n, level ? float3(0.0, 0.0, -tilt) : float3(0.0, -tilt, 0.0));
    d.albedo *= lerp(1.0, 1.0 - 0.75 * lip * lip, seen);
    return d;
}

DeepDressed DeepStaved(float3 p, float3 n, float3 base)
{
    DeepDressed d;
    float turn = atan2(p.z, abs(p.x) < 1e-5 ? 1e-5 : p.x) * 3.3423, stave = floor(turn), seam = abs(frac(turn) - 0.5) * 2.0, own = DeepRolledOne(float3(stave, 3.0, 5.0)), edge = saturate((seam - 0.9) / 0.1);
    float a = DeepNoise(float3(turn * 9.0, p.y * 1.4 + own * 7.0, stave)).w, b = DeepNoise(float3(turn * 31.0, p.y * 3.0, stave)).w;
    float2 round = float2(-p.z, p.x) / max(length(p.xz), 1e-3);
    d.albedo = base * ((0.62 + 0.45 * own) * (0.55 + 0.9 * a * b + 0.3 * b) * lerp(0.25, 1.0, smoothstep(1.0, 0.95, seam)));
    d.n = normalize(n + float3(round.x, 0.0, round.y) * (sign(frac(turn) - 0.5) * edge * (1.0 - edge) * 1.6));
    d.shine = 0.3;
    d.gives = 0.0;
    return d;
}

DeepDressed DeepNetted(float3 p, float3 n, float2 weave, float far)
{
    DeepDressed d;
    float2 q = weave * 6.0;
    q += 0.045 * float2(sin(q.y * 9.0 + p.x * 2.0), sin(q.x * 8.0 + p.z * 2.0));
    float2 k = abs(frac(float2(q.x + q.y, q.x - q.y) * 4.6) - 0.5);
    float cord = min(k.x, k.y) - lerp(0.045, 0.15, smoothstep(5.0, 24.0, far)), knot = length(k) - 0.13;
    clip(far < 44.0 ? -min(cord, knot) : 1.0);
    d.albedo = float3(0.485, 0.374, 0.164) * (0.87 + (knot < 0.0 ? 0.12 : 0.0));
    d.n = n;
    d.shine = 0.02;
    d.gives = 0.5;
    return d;
}

DeepDressed DeepWoven(float3 p, float3 n, float3 base, float edge, bool leaf)
{
    float torn = DeepNoise(p * (leaf ? 15.0 : 10.0)).w;
    clip(edge - (leaf ? 0.5 * torn - 0.14 : 0.75 * torn - 0.12));
    DeepDressed d = leaf ? DeepPlain(p, n, base, float3(24.0, 4.0, 24.0), 0.0, float2(0.55, 0.9), 0.1, 0.0) : DeepPlain(p, n, base, 19.0, 0.0, float2(0.85, 0.3), 0.16, 0.0);
    if (!leaf) d.albedo *= (edge < 0.62 && edge > 0.4 ? 1.35 : 1.0) * (0.9 + 0.1 * sin(p.y * 90.0));
    d.gives = leaf ? 0.7 : 0.55;
    return d;
}

DeepDressed DeepDress(int stuff, float3 p, float3 n, half4 colour, float footprint, float far)
{
    float3 base = SRGBToLinear(colour.rgb);
    [branch] if (stuff == DeepCoral) return DeepGrown(p, n, base, footprint);
    [branch] if (stuff == DeepOak) return DeepPlanked(p, n, base, footprint);
    [branch] if (stuff == DeepStave) return DeepStaved(p, n, base);
    #ifdef _ALPHATEST_ON
    [branch] if (stuff == DeepNet) return DeepNetted(p, n, colour.rg, far);
    [branch] if (stuff == DeepSilk || stuff == DeepKelp) return DeepWoven(p, n, base, colour.a, stuff == DeepKelp);
    #endif
    [branch] if (stuff == DeepBone) return DeepPlain(p, n, base, float3(13.0, 3.0, 13.0), 0.008, float2(0.8, 0.34), 0.12, footprint);
    [branch] if (stuff == DeepIron) return DeepPlain(p, n, base, 15.0, 0.0, float2(0.7, 0.7), 0.7, footprint);
    return DeepPlain(p, n, base, 11.0, 0.004, float2(0.85, 0.3), stuff == DeepShell ? 0.5 : 0.1, footprint);
}

void KitPassFragment(DeepVaryings input, out half4 outColor : SV_Target0
#ifdef _WRITE_RENDERING_LAYERS
    , out uint outRenderingLayers : SV_Target1
#endif
)
{
    float3 p = input.positionWS, toEye = _WorldSpaceCameraPos - p, n = normalize(input.normalWS);
    float footprint = max(length(ddx(input.own)), length(ddy(input.own))), far = length(toEye);
    #ifdef _ALPHATEST_ON
    n *= dot(n, toEye) < 0.0 ? -1.0 : 1.0;
    #endif
    #ifdef _WRITE_RENDERING_LAYERS
    outRenderingLayers = EncodeMeshRenderingLayer();
    #endif
    [branch] if (input.stuff == DeepGlow)
    {
        outColor = half4(DeepSeen(SRGBToLinear(input.colour.rgb) * DeepGlowsBy, p), 1.0);
        return;
    }
    DeepDressed d = DeepDress(input.stuff, input.own, n, input.colour, footprint, far);
    DeepSurface s;
    s.albedo = d.albedo;
    s.n = d.n;
    s.p = p;
    s.lamps = input.light.gba;
    s.sky = input.light.r;
    s.gives = d.gives;
    s.shine = d.shine;
    s.sunHere = GetMainLight(TransformWorldToShadowCoord(p)).shadowAttenuation;
    s.pixel = footprint * 2.0;
    outColor = half4(DeepSeen(DeepLitThing(s), p), 1.0);
}

#endif
