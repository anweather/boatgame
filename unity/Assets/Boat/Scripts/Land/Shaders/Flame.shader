// A flame's particle (Land/Village, X31, X39): the game's baked fire flipbook (FireOptions.hlsl, World/FireOption) on the effects' clock (EffectClock.hlsl, X49), coloured by its heat as a hot body glows (FireHeat, _FireRamp), soft where it meets the ground or a deck, a faint shimmer of the air over it (drawn before its light, so it never hides its own fire); with _Round 1 a soft round glow instead, no shimmer (the village fire's glow seen from afar or through fog, a torch's in fog, the meteor's specks); added to what is behind it and lost in a fog with distance as a shape is (Sky's FogAdded); the fire's glow through the fog (_FogThrough) is not.
Shader "Boat/Flame"
{
    Properties
    {
        _Tint ("Tint", Color) = (1, 1, 1, 1)
        _FogThrough ("Through fog", Float) = 0
        _Shimmer ("Shimmer", Float) = 1
        _Round ("Round glow", Float) = 0
        _Cover ("Cover", Float) = 0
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
                float body = saturate(1.0 - abs(c.x) * 2.2) * smoothstep(0.35, 0.75, i.uv.y) * (1.0 - smoothstep(0.9, 1.0, i.uv.y));
                float near = saturate(1.0 - distance(i.world, _WorldSpaceCameraPos) / HazeReach);
                float strength = body * body * near * _Shimmer * i.color.a * (1.0 - _Round);
                clip(strength - 0.01);
                float2 wobble = float2(FlameNoiseMoving(float3(i.world.xz * 5.0, i.world.y * 4.0), float3(0.0, 0.0, -5.0)), FlameNoiseMoving(float3(i.world.zx * 5.0 + 3.1, i.world.y * 4.0), float3(0.0, 0.0, -4.3))) - 0.5;
                float2 suv = i.screen.xy / i.screen.w + wobble * HazeBends * strength;
                return half4(SampleSceneColor(suv), saturate(strength * 0.5) * SoftOnTheGround(i));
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
                return FireFlipbook(i);
            }
            ENDHLSL
        }
    }
}
