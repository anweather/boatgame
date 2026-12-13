// A storm's own light (B159, StormGradeFeature): the camera's picture graded by _StormGrade, harder in contrast about a mid grey, its colour drawn toward a cold teal and a little toward grey, and darkened toward its corners.
Shader "Hidden/Boat/Storm Grade"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off Blend Off
        Pass
        {
            Name "Storm Grade"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Graded
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float _StormGrade;

            static const half3 Teal = half3(0.82, 1.02, 0.97);
            static const half3 Luma = half3(0.2126, 0.7152, 0.0722);
            static const half Middle = 0.06, Harder = 0.5, Greyer = 0.25, Corners = 0.32;

            half4 Graded(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                half3 c = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb;
                half g = saturate(_StormGrade);
                half l = max(dot(c, Luma), 1e-5);
                half3 toned = lerp(c, l.xxx, Greyer * g) * lerp(half3(1, 1, 1), Teal, g);
                half hard = clamp(pow(l / Middle, Harder * g), 0.7, 1.8);
                half3 graded = toned * hard;
                float2 off = (uv - 0.5) * float2(1.0, 0.8);
                half edge = smoothstep(0.25, 0.75, length(off) * 1.25);
                graded *= 1.0 - Corners * g * edge;
                return half4(graded, 1.0);
            }
            ENDHLSL
        }
    }
}
