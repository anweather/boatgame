// A city person fading in or out at a door (C57 follow-on): its look's colour lit by the sky and the sun, hazed with distance, and cut away in a fine screen dither as much as it has faded, so it comes and goes over half a second without being drawn see-through; kept only from _FadeFrom of the pattern, so its whole shape and its far shape share the screen across their line (F51).
Shader "Boat/PersonFade"
{
    Properties
    {
        _BaseColor ("Colour", Color) = (1, 1, 1, 1)
        _BaseMap ("Look", 2D) = "white" {}
        _FadeFrom ("Shown from", Range(0, 1)) = 0
        _Fade ("Shown", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "Queue" = "AlphaTest" "RenderType" = "TransparentCutout" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #define AIR_LOOKS
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../../Air/Shaders/Air.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            float4 _BaseColor;
            float _Fade, _FadeFrom;
            static const float bayer[16] = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; float3 positionWS : TEXCOORD1; };

            Varyings Vert(Attributes v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = BentClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                uint2 px = (uint2)i.positionCS.xy % 4;
                float dither = (bayer[px.y * 4 + px.x] + 0.5) / 16.0;
                clip(_Fade - dither);
                clip(dither - _FadeFrom);
                float3 n = normalize(i.normalWS);
                Light sun = GetMainLight();
                half3 colour = _BaseColor.rgb * SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, float2(0, 0)).rgb;
                half3 lit = colour * (SampleSH(n) + sun.color * saturate(dot(n, sun.direction)));
                return half4(Aired(lit, i.positionWS), 1);
            }
            ENDHLSL
        }
    }
}
