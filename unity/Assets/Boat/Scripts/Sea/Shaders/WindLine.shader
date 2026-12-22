// A line of wind in the air (WindLines.cs): a pale streak, soft across its width, faded by its
// colour's alpha along its length. Unlit, over everything behind it, and it writes no depth.
Shader "Boat/Wind Line"
{
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../../Air/Shaders/Air.hlsl"
            #include "SeaKeptOut.hlsl"

            struct Attributes { float4 positionOS : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; float3 positionWS : TEXCOORD1; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = BentClip(o.positionWS);
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                if (KeptOutOfAHull(i.positionWS)) discard;
                float across = 1.0 - abs(i.uv.y * 2.0 - 1.0);
                return half4(i.color.rgb, i.color.a * smoothstep(0.0, 0.8, across));
            }
            ENDHLSL
        }
    }
}
