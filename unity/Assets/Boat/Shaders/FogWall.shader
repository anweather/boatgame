// The grey wall of a fog coming over the water (Sky's FogWall, B66): a band standing on the sea where the fog lies, in the fog's own grey, thick at the water and thinning into ragged tops, hazed with distance less than a shape is (_FogWallHazed of its fog factor), as a bank of fog stands out of the haze before it.
Shader "Boat/Fog Wall"
{
    SubShader
    {
        Tags { "Queue" = "Transparent-50" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Air.hlsl"

            float4 _FogWallColor;
            float _FogWallHazed;

            struct Attributes { float4 positionOS : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float4 color : COLOR; float3 uvFog : TEXCOORD0; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(world);
                o.color = v.color;
                o.uvFog = float3(v.uv, length(world - _WorldSpaceCameraPos));
                return o;
            }

            float Ragged(float x)
            {
                return 0.5 + 0.25 * sin(x * 6.2832 * 11.0) + 0.15 * sin(x * 6.2832 * 29.0 + 1.3) + 0.1 * sin(x * 6.2832 * 67.0 + 4.1);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float y = i.uvFog.y, top = 0.75 + 0.25 * Ragged(i.uvFog.x);
                float a = saturate(i.color.a * 1.5) * (1.0 - smoothstep(top * 0.8, top, y));
                return half4(AiredBy(_FogWallColor.rgb, i.uvFog.z * _FogWallHazed), a);
            }
            ENDHLSL
        }
    }
}
