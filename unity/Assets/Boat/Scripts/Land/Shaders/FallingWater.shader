// Falling water (#1707, FallingWaterStep; the shapes are LandPlan/FallingWater's): plain, the strands, each turned to the eye, broken into bolts with a round head and a torn tail
// that fall with the drops themselves (each corner holds the seconds a drop takes to it), opening and thinning as they go, leaning in the wind, lit by sky and sun, lit through
// with the sun behind them and out of the sun while the wall stands before it; _MIST, the clouds where it lands and strikes, carried off by the wind, with the bow in them 42
// degrees from the point straight away from the sun; _POOL, the pool's and the stream's water, white where it lands, then milky, then green, running out from there.
Shader "Boat/Falling Water"
{
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "Falling"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #define AIR_LOOKS
            #pragma multi_compile_local _ _MIST _POOL
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #define PEAK_CLOUD
            #include "../../Air/Shaders/Air.hlsl"
            #include "FallingWater.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 run : NORMAL;
                float4 along : TEXCOORD0;
                float4 own : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 world : TEXCOORD0;
                float4 along : TEXCOORD1;
                float4 own : TEXCOORD2;
                half3 lit : TEXCOORD3;
                half3 through : TEXCOORD4;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(v.positionOS.xyz), run = v.run;
                o.along = v.along;
                o.own = v.own;
                o.own.y = FallingLeft(v.own.y);
            #if defined(_MIST)
                world = FallingPuffed(world, run, o.along, o.own);
            #elif defined(_POOL)
                run.xz -= FallingBlown(1.0) * 12.0;
                o.along.xy = v.along.w > 0.5 ? v.along.xy : run.xz;
                o.along.w = v.along.w > 0.5 ? 99.0 : length(run.xz);
            #else
                world = FallingStrung(world, run, v.along, v.own);
            #endif
                o.world = world;
                o.positionCS = BentClip(world);
                FallingLit(world, o.lit, o.through);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 toward = i.world - _WorldSpaceCameraPos;
                float far = length(toward);
                float behind = LinearEyeDepth(SampleSceneDepth(GetNormalizedScreenSpaceUV(i.positionCS)), _ZBufferParams) - i.positionCS.w;
            #if defined(_MIST)
                half4 c = FallingMist(i.along.xy, i.own, i.lit, i.through, toward / max(far, 1e-3), far);
                c.a *= saturate(behind / (0.35 * i.own.z + 0.2));
            #elif defined(_POOL)
                half4 c = FallingPool(i.along, i.own, i.lit, toward / max(far, 1e-3), i.world, behind);
            #else
                half4 c = FallingBolts(i.along, i.own, i.lit, i.through);
                c.a *= lerp(saturate(behind * 2.5), 1.0, saturate(1.0 - 4.0 * i.along.w));
            #endif
                return half4(AiredToward(c.rgb, i.world), c.a);
            }
            ENDHLSL
        }
    }
}
