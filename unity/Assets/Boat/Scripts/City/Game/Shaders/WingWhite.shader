// The white within a cloud, round whoever flies in it under a wing of sailcloth (brief 412; the page's rags,
// tools/walk-page/page/cloth-wing.js): three shells of rags at 9, 24 and 60 m, two noises each, that slide past at their own pace as one
// goes, lighter overhead and towards the sun, in the light the sky has.
// Drawn by City/Game/WingWhite only while the eye is within a cloud, over everything further off than its
// round; wholly within one it writes its depth before the sky is drawn, so that nothing behind it is worked out at all.
Shader "Boat/Wing White"
{
    Properties
    {
        [HideInInspector] _ZWrite ("Hides what is beyond", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+100" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "White"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite [_ZWrite]
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../../Air/Shaders/AiredLit.hlsl"

            CBUFFER_START(UnityPerMaterial)
            float _Deep;
            float _ZWrite;
            CBUFFER_END

            static const float RagsGo = 0.92, WhiteOverSky = 1.15, TowardsSun = 0.22;

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 way : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.way = input.positionOS.xyz;
                o.positionCS = BentClip(TransformObjectToWorld(input.positionOS.xyz));
                return o;
            }

            float Hash(float2 p)
            {
                p = frac(p * float2(0.1031, 0.1030));
                p += dot(p, p.yx + 33.33);
                return frac((p.x + p.y) * p.x);
            }

            float Noise(float2 p)
            {
                float2 i = floor(p), f = p - i;
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1.0, 0.0)), f.x), lerp(Hash(i + float2(0.0, 1.0)), Hash(i + 1.0), f.x), f.y);
            }

            float Shell(float3 ray, float off, float grain)
            {
                float3 p = (_WorldSpaceCameraPos * RagsGo + ray * off) / grain;
                return Noise(p.xz + p.y * float2(0.71, -0.43)) * 0.6 + Noise(p.xz * 2.3 - p.y * float2(0.9, 1.3)) * 0.4;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 ray = normalize(input.way);
                float thick = 0.22 * Shell(ray, 9.0, 5.5) + 0.38 * Shell(ray, 24.0, 15.0) + 0.4 * Shell(ray, 60.0, 41.0);
                float light = lerp(0.62, 1.0, smoothstep(0.12, 0.95, 0.5 + 0.5 * ray.y)) + 0.3 * (thick - 0.5);
                half3 sky = SampleSH(half3(0.0, 1.0, 0.0)), sun = _MainLightColor.rgb;
                half3 white = (sky * WhiteOverSky + sun * 0.12) * light + sun * TowardsSun * pow(saturate(dot(ray, _MainLightPosition.xyz)), 3.0);
                return half4(white, saturate(_Deep * (1.0 + thick)));
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite [_ZWrite]
            ColorMask 0
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../../../Air/Shaders/AiredLit.hlsl"

            CBUFFER_START(UnityPerMaterial)
            float _Deep;
            float _ZWrite;
            CBUFFER_END

            float4 Vert(float4 at : POSITION) : SV_POSITION
            {
                return BentClip(TransformObjectToWorld(at.xyz));
            }

            half4 Frag() : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }
    }
}
