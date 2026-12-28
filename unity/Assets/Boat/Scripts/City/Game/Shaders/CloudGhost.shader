// One's own shadow on the cloud with its ring of light (CloudGhostShown): one square before the eye that darkens by the picture's alpha and adds its colour, both by _Much, over everything else.
Shader "Boat/CloudGhost"
{
    Properties
    {
        [NoScaleOffset] _GhostTex ("The shadow and its ring", 2D) = "black" {}
        _Much ("How much of it", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+40" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Ghost"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../../../Air/Shaders/Air.hlsl"

            TEXTURE2D(_GhostTex);
            SAMPLER(sampler_GhostTex);

            CBUFFER_START(UnityPerMaterial)
            float _Much;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionCS = TransformWorldToHClip(WorldBent(TransformObjectToWorld(input.positionOS.xyz)));
                o.uv = input.uv;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 ghost = SAMPLE_TEXTURE2D(_GhostTex, sampler_GhostTex, input.uv);
                return half4(ghost.rgb * _MainLightColor.rgb, ghost.a) * _Much;
            }
            ENDHLSL
        }
    }
}
