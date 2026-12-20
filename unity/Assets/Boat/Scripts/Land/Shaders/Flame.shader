// A flame's particle (Land/Village, X31): a tongue of fire, wide at its root and tapering up, its edges torn by noise rising through it at its own scale, each particle's own from where it stands, on the effects' clock (EffectClock.hlsl, X49: each noise tiling along time over its loop); coloured by its heat as a hot body glows (FireHeat, _FireRamp: past white at its hot root to orange and a dim red, X36), ragged and gone at its tips, soft where it meets the ground or a deck, a faint shimmer of the air over its tips (drawn before its light, so it never hides its own fire); with _Round 1 a soft round glow instead, no shimmer (the village fire's glow seen from afar or through fog, a torch's in fog, the meteor's specks); added to what is behind it and lost in a fog with distance as a shape is (Sky's FogAdded); the fire's glow through the fog (_FogThrough) is not.
Shader "Boat/Flame"
{
    Properties
    {
        _Tint ("Tint", Color) = (1, 1, 1, 1)
        _FogThrough ("Through fog", Float) = 0
        _Shimmer ("Shimmer", Float) = 1
        _Round ("Round glow", Float) = 0
        _Cover ("Cover", Float) = 0
        _FireMode ("Fire mode", Float) = 0
        _FireFps ("Fire frames a second", Float) = 16
        _FireLayer ("Fire layer", Float) = 0
        _FireHot ("Fire hot", Float) = 1
        _FireCools ("Fire cools", Float) = 0.7
        _Soot ("Soot", Float) = 0
        _TowardEye ("Toward the eye", Float) = 0
        _Torn ("Torn", Float) = 0
        _DayCools ("Cooler by day", Float) = 0.7
        _DayTear ("Torn by day", Float) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "../../Air/Shaders/Air.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
        #include "../../World/Shaders/EffectClock.hlsl"

        struct Attributes { float4 positionOS : POSITION; float4 color : COLOR; float4 uv : TEXCOORD0; };
        struct Varyings { float4 positionCS : SV_POSITION; float4 color : COLOR; float4 uv : TEXCOORD0; float3 world : TEXCOORD1; float4 screen : TEXCOORD2; };

        float4 _FogLook;
        float4 _Tint;
        float _FogThrough;
        float _Shimmer;
        float _Round;
        float _Cover;
        float _FireMode;
        float _FireFps;
        float _FireLayer;
        float _FireHot;
        float _FireCools;
        float _Soot;
        float _TowardEye;
        float _Torn;
        float _DayCools;
        float _DayTear;

        float FlameHash(float3 p)
        {
            p = frac(p * 0.3183099 + 0.1);
            p *= 17.0;
            return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
        }

        float FlameHashOn(float3 i, float3 cells)
        {
            return FlameHash(EffectTile(i, cells));
        }

        float FlameNoise(float3 x, float3 cells)
        {
            float3 i = floor(x), f = frac(x);
            f = f * f * (3.0 - 2.0 * f);
            return lerp(lerp(lerp(FlameHashOn(i, cells), FlameHashOn(i + float3(1, 0, 0), cells), f.x), lerp(FlameHashOn(i + float3(0, 1, 0), cells), FlameHashOn(i + float3(1, 1, 0), cells), f.x), f.y),
                        lerp(lerp(FlameHashOn(i + float3(0, 0, 1), cells), FlameHashOn(i + float3(1, 0, 1), cells), f.x), lerp(FlameHashOn(i + float3(0, 1, 1), cells), FlameHashOn(i + float3(1, 1, 1), cells), f.x), f.y), f.z);
        }

        float FlameNoiseMoving(float3 at, float3 rate)
        {
            return FlameNoise(at + EffectDrift(rate), EffectCells(rate));
        }

        Varyings Vert(Attributes v)
        {
            Varyings o;
            float3 world = TransformObjectToWorld(v.positionOS.xyz);
            world += normalize(_WorldSpaceCameraPos - world) * _TowardEye;
            o.positionCS = BentClip(world);
            float far = _FogLook.y * distance(world, _WorldSpaceCameraPos);
            o.color = v.color * _Tint;
            o.color.a *= lerp(exp(-far * far), 1.0, _FogThrough);
            o.uv = v.uv;
            o.world = world;
            o.screen = ComputeScreenPos(o.positionCS);
            return o;
        }

        void FlameAxes(Varyings i, out float3 alongU, out float3 alongV, out float3 centre)
        {
            float2 dux = ddx(i.uv.xy), duy = ddy(i.uv.xy);
            float3 dwx = ddx(i.world), dwy = ddy(i.world);
            float det = dux.x * duy.y - dux.y * duy.x;
            det = abs(det) < 1e-12 ? 1e-12 : det;
            alongU = (dwx * duy.y - dwy * dux.y) / det;
            alongV = (dwy * dux.x - dwx * duy.x) / det;
            centre = i.world - alongU * (i.uv.x - 0.5) - alongV * (i.uv.y - 0.5);
        }

        float3 FlameLocal(Varyings i)
        {
            float3 alongU, alongV, centre;
            FlameAxes(i, alongU, alongV, centre);
            float metres = max(length(alongU) * 0.5, 0.02);
            return (i.world - centre) / metres + centre * float3(0.8, 0.3, 0.8);
        }

        TEXTURE2D(_FireRamp); SAMPLER(sampler_FireRamp);
        static const float DayLift = 1.2, HazeReach = 70.0, HazeBends = 0.014;

        half3 FireAt(float heat)
        {
            return SAMPLE_TEXTURE2D_LOD(_FireRamp, sampler_FireRamp, float2(saturate(heat), 0.5), 0).rgb;
        }

        float SoftOnTheGround(Varyings i)
        {
            float2 suv = i.screen.xy / i.screen.w;
            float scene = LinearEyeDepth(SampleSceneDepth(suv), _ZBufferParams);
            float mine = LinearEyeDepth(i.positionCS.z, _ZBufferParams);
            return saturate((scene - mine) / 0.35);
        }

        #include "FireOptions.hlsl"
        ENDHLSL

        Pass
        {
            Name "Shimmer"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

            half4 Frag(Varyings i) : SV_Target
            {
                float2 c = i.uv.xy - 0.5;
                float big = step(0.5, _FireMode);
                float body = lerp(saturate(1.0 - length(c) * 2.0) * smoothstep(0.55, 0.85, i.uv.y), saturate(1.0 - abs(c.x) * 2.2) * smoothstep(0.35, 0.75, i.uv.y) * (1.0 - smoothstep(0.9, 1.0, i.uv.y)), big);
                float near = saturate(1.0 - distance(i.world, _WorldSpaceCameraPos) / lerp(40.0, HazeReach, big));
                float strength = body * body * near * _Shimmer * i.color.a * (1.0 - _Round);
                clip(strength - 0.01);
                float2 wobble = float2(FlameNoiseMoving(float3(i.world.xz * 5.0, i.world.y * 4.0), float3(0.0, 0.0, -5.0)), FlameNoiseMoving(float3(i.world.zx * 5.0 + 3.1, i.world.y * 4.0), float3(0.0, 0.0, -4.3))) - 0.5;
                float2 suv = i.screen.xy / i.screen.w + wobble * lerp(0.006, HazeBends, big) * strength;
                return half4(SampleSceneColor(suv), saturate(strength * lerp(0.8, 0.5, big)) * SoftOnTheGround(i));
            }
            ENDHLSL
        }

        Pass
        {
            Name "Flame"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            half4 Frag(Varyings i) : SV_Target
            {
                [branch] if (_Round > 0.5)
                {
                    float glow = saturate(1.0 - length(i.uv.xy - 0.5) * 2.0);
                    float ga = i.color.a * glow * glow;
                    return half4(i.color.rgb * 2.2 * ga, 0.0);
                }
                [branch] if (_FireMode > 0.5) return FireFlipbook(i);
                float3 p = FlameLocal(i);
                float y = i.uv.y;
                float x = (i.uv.x - 0.5) * 2.0;
                float root = sqrt(saturate((y + 0.03) / 0.3));
                float width = root * pow(saturate(1.0 - y), 0.75) * 0.92;
                float tear = 0.8 + 1.6 * y;
                float day = saturate(dot(_MainLightColor.rgb, float3(0.3, 0.59, 0.11)) * 1.5);
                float halo = saturate(1.0 - length(float2(x * 0.85, (y - 0.32) * 1.5)));
                halo *= halo * 0.22 * (1.0 - 0.85 * day);
                float bodyMost = 1.0 - max(abs(x) - 0.4 * y * y, 0.0) / max(width, 0.02);
                [branch] if (bodyMost + 0.5 * tear + 0.1 <= 0.0)
                {
                    float ha = halo * i.color.a * SoftOnTheGround(i);
                    clip(ha - 1e-4);
                    return half4(FireAt(0.2) * 2.0 * ha, 0.0);
                }
                float3 q = float3(p.x * 2.7, p.y * 1.26, p.z * 2.7);
                float3 rises = float3(0.0, -3.38, 0.0);
                float fine = FlameNoiseMoving(q * 4.3 + float3(-3.1, 0.0, 7.7), rises * 4.3 + float3(0.0, -4.03, 0.0));
                float n = FlameNoiseMoving(q, rises) * 0.55 + FlameNoiseMoving(q * 2.1 + float3(5.2, 0.0, 1.3), rises * 2.1 + float3(0.0, -2.21, 0.0)) * 0.3 + fine * 0.15;
                float sway = (FlameNoiseMoving(float3(p.x * 0.6, p.y * 0.8, p.z * 0.6), float3(0.0, -1.8, 0.0)) - 0.5) * 0.8 * y * y;
                float body = 1.0 - abs(x - sway) / max(width, 0.02);
                float torn = body + (n - 0.5) * tear + (fine - 0.5) * 0.35 * y;
                float fading = 1.0 - saturate(i.color.a * 1.3);
                float lick = smoothstep(-0.08 + 0.3 * fading + 0.12 * day, 0.75 + 0.2 * fading - 0.35 * day, torn) * smoothstep(0.0, 0.18 + 0.3 * fading, y + 0.02 - 0.55 * fading * fading);
                float wisp = lerp(1.0, smoothstep(0.3, 0.8, fine * 0.6 + n * 0.6), saturate(smoothstep(0.35, 0.9, y) + fading));
                lick *= wisp;
                float heat = saturate(torn * (1.2 - y * 1.05)) * saturate(i.color.a * 1.3);
                half3 rgb = FireAt(heat) * lerp(half3(1, 1, 1), i.color.rgb * 1.4, 0.35) * (1.0 + DayLift * day);
                half3 glow = FireAt(0.2) * halo * 2.0;
                float soft = i.color.a * SoftOnTheGround(i);
                float a = saturate(lick + halo) * soft;
                half3 lit = (rgb * lick + glow) / max(lick + halo, 1e-3);
                lit *= lerp(1.0, half3(0.75, 0.62, 0.5), day * step(1e-3, _Cover));
                return half4(lit * a, saturate(lick * _Cover * (1.0 + day) * (0.4 + heat)) * soft);
            }
            ENDHLSL
        }
    }
}
