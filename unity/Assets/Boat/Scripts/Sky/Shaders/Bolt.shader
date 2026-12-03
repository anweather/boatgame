// A lightning bolt (Lightning.cs): a line of light, brighter than white, added over what is behind it.
Shader "Boat/Bolt"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+10" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "Bolt"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                o.color = input.color;
                o.uv = input.uv;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                // A hot core with a soft glow either side of it.
                half across = 1.0 - abs(input.uv.y * 2.0 - 1.0);
                half glow = across * across * 0.25 + smoothstep(0.7, 1.0, across);
                return half4(half3(0.75, 0.85, 1.0) * input.color.a * glow * 14.0, 1.0);
            }
            ENDHLSL
        }
    }
}
