// A flame's speck (Land/Village): a soft round glow in its particle's colour, added to what is behind it, and lost in a fog with distance as a shape is (Sky's FogAdded); the fire's glow through the fog (_FogThrough) is not.
Shader "Boat/Flame"
{
    Properties
    {
        _Tint ("Tint", Color) = (1, 1, 1, 1)
        _FogThrough ("Through fog", Float) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha One
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 positionOS : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };

            float4 _FogLook;
            float4 _Tint;
            float _FogThrough;

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(world);
                float far = _FogLook.y * distance(world, _WorldSpaceCameraPos);
                o.color = v.color * _Tint;
                o.color.a *= lerp(exp(-far * far), 1.0, _FogThrough);
                o.uv = v.uv;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float d = length(i.uv - 0.5) * 2.0;
                float glow = saturate(1.0 - d);
                glow *= glow;
                return half4(i.color.rgb * 2.2, i.color.a * glow);
            }
            ENDHLSL
        }
    }
}
