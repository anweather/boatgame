// A puff of smoke (Land/Village): a soft round cloud in its particle's colour, lit by the sky and the
// sun as they are now (so it is pale by day and all but gone at night), and hazed with distance.
Shader "Boat/Smoke"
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
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes { float4 positionOS : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float4 color : COLOR; float3 uv : TEXCOORD0; };

            float4 _FogLook;

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(world);
                float far = _FogLook.y * distance(world, _WorldSpaceCameraPos);
                o.color = v.color;
                o.color.a *= exp(-far * far);
                o.uv = float3(v.uv, ComputeFogFactor(o.positionCS.z));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float d = length(i.uv.xy - 0.5) * 2.0;
                float puff = saturate(1.0 - d);
                puff = puff * puff * (3.0 - 2.0 * puff);
                half3 lit = i.color.rgb * (SampleSH(half3(0, 1, 0)) * 1.1 + _MainLightColor.rgb * 0.45);
                // (Hazed only half as much as the land under it: a column of smoke stands up out of the haze
                // that lies on the sea, which is how it is seen from further off than its island.)
                return half4(lerp(lit, MixFog(lit, i.uv.z), 0.5), i.color.a * puff);
            }
            ENDHLSL
        }
    }
}
