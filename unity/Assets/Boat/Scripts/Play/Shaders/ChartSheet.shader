// The crew's chart as a sheet of bark cloth (H11, Play/ChartSheet): the newer drawing inked over the older from the middle out as _Blend goes from 0 to 1, a ragged edge to the ink, the whole lit by the daylight (_Light); unlit, seen from both sides, near only.
Shader "Boat/ChartSheet"
{
    Properties
    {
        _Old ("Older drawing", 2D) = "white" {}
        _New ("Newer drawing", 2D) = "white" {}
        _Blend ("Inked", Range(0, 1)) = 1
        _Light ("Daylight", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            TEXTURE2D(_Old); SAMPLER(sampler_Old);
            TEXTURE2D(_New); SAMPLER(sampler_New);
            CBUFFER_START(UnityPerMaterial)
                float _Blend;
                float _Light;
                float4 _Old_ST;
                float4 _New_ST;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = BentClip(TransformObjectToWorld(v.positionOS.xyz));
                o.uv = v.uv;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half3 older = SAMPLE_TEXTURE2D(_Old, sampler_Old, i.uv).rgb;
                half3 newer = SAMPLE_TEXTURE2D(_New, sampler_New, i.uv).rgb;
                float2 c = (i.uv - 0.5) * float2(1.333, 1.0);
                float ragged = 0.08 * sin(i.uv.x * 41.0 + sin(i.uv.y * 23.0) * 2.0) + 0.06 * sin(i.uv.y * 57.0 + i.uv.x * 13.0);
                float reach = _Blend * 1.05 - length(c) * 1.4 - ragged + 0.05;
                float inked = _Blend >= 1.0 ? 1.0 : saturate(reach * 12.0);
                half3 col = lerp(older, newer, inked);
                return half4(col * _Light, 1.0);
            }
            ENDHLSL
        }
    }
}
