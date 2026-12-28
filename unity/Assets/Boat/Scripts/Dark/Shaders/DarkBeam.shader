// The sun's beam through the hole in a dark place's roof, seen in the dust it lights (Dark/SunBeam.cs, Dark/DarkPlacesShown.cs): the far side of the
// beam's own cylinder is drawn and nothing else, and how far a line of sight runs through it is worked out at once (SunBeam.Through), not marched;
// the dust hangs in it in slow drifts, brighter toward the sun. Drawn only while a beam falls.
Shader "Boat/Dark Beam"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-10" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "Dark Beam"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            ZTest Always
            Cull Front

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "../../Air/Shaders/Air.hlsl"
            #include "DarkBeam.hlsl"

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings Vert(float4 at : POSITION)
            {
                Varyings o;
                o.positionWS = BeamCorner(at.xyz);
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = i.positionCS.xy / _ScreenParams.xy;
                float3 look = normalize(i.positionWS - _WorldSpaceCameraPos), ahead = -UNITY_MATRIX_V[2].xyz;
                float till = LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams) / max(dot(look, ahead), 0.05);
                return half4(BeamSeen(_WorldSpaceCameraPos, look, till, _MainLightColor.rgb), 0.0);
            }
            ENDHLSL
        }
    }
}
