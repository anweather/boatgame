// What is seen under the water where there is nothing to see (Underwater.cs): a ball round the view,
// drawn first, showing the water's colour each way and the sun's shafts. Everything else is drawn over
// it and fades into the same colour with distance (the haze, set to the water's colour down here).
Shader "Boat/Underwater"
{
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "RenderPipeline" = "UniversalPipeline" }
        Cull Front
        ZWrite Off
        ZTest Always

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #define AIR_LOOKS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Underwater.hlsl"

            float _SeaLevel, _SeaUnder;
            TEXTURE2D(_SeaSmall0); SAMPLER(sampler_SeaSmall0);
            #include "UnderClear.hlsl"

            struct Varyings { float4 positionCS : SV_POSITION; float3 dir : TEXCOORD0; };

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(positionOS);
                o.positionCS = TransformWorldToHClip(world);
                o.dir = world - _WorldSpaceCameraPos;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                [branch] if (_UnderClear.x > 0.0) return half4(UnderOpen(normalize(i.dir)) * (0.994 + 0.012 * InterleavedGradientNoise(i.positionCS.xy, 0)), 1.0);
                return half4(UnderWater(normalize(i.dir), _EffectTime), 1.0);
            }
            ENDHLSL
        }
    }
}
