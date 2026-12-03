// A puff of smoke (Land/Village): a soft round cloud in its particle's colour, lit by the sky and the
// sun as they are now (so it is pale by day and all but gone at night), and hazed with distance; with _Glow 1 its colour
// is its own, unlit (F55: a kelp hut's smoke lit from its smoke hole at night).
Shader "Boat/Smoke"
{
    Properties
    {
        [HideInInspector] _Glow ("", Float) = 0
    }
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            struct Attributes { float4 positionOS : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float4 color : COLOR; float3 uv : TEXCOORD0; };

            float4 _FogLook;
            float _Glow;

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(world);
                float far = _FogLook.y * distance(world, _WorldSpaceCameraPos);
                o.color = v.color;
                o.color.a *= exp(-far * far);
                o.uv = float3(v.uv, length(world - _WorldSpaceCameraPos));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float d = length(i.uv.xy - 0.5) * 2.0;
                float puff = saturate(1.0 - d);
                puff = puff * puff * (3.0 - 2.0 * puff);
                half3 lit = lerp(i.color.rgb * (SampleSH(half3(0, 1, 0)) * 1.1 + _MainLightColor.rgb * 0.45), i.color.rgb, _Glow);
                // (Hazed only half as much as the land under it: a column of smoke stands up out of the haze
                // that lies on the sea, which is how it is seen from further off than its island.)
                return half4(lerp(lit, AiredBy(lit, i.uv.z), 0.5), i.color.a * puff);
            }
            ENDHLSL
        }
    }
}
