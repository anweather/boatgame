// Black water that stands still in a dark place (the hollow's lake, City/Game/Hollow/HollowLaid.cs): it has no waves, so it shows the hall over it a
// second time, and that second hall is drawn, upside down under it, from the same meshes; this sheet lies over it and lets through what such water
// throws back, little where one looks down and nearly all along it, by Fresnel's sum for water, broken by a slow ripple of a few millimetres
// (StillRipple.hlsl). What is left is its own black, a breath of the lamps' light in it, and where the sun's beam falls on it a pale spot. None of the
// sea's shader is in it but that sum.
Shader "Boat/Still Water"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-20" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "Still Water"
            Tags { "LightMode" = "UniversalForward" }
            Blend Off
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #define DARK_PLACES
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
            #define AIR_LOOKS
            #include "../../Air/Shaders/Air.hlsl"
            #include "DarkPlaces.hlsl"
            #include "StillRipple.hlsl"

            static const half3 WaterDeep = half3(0.012, 0.02, 0.019);
            static const float WaterStraight = 0.2, WaterMost = 0.96, SpotSeen = 0.09;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings Vert(float4 at : POSITION)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(at.xyz);
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 view = normalize(_WorldSpaceCameraPos - i.positionWS);
                float steep = 1.0 - saturate(view.y), two = steep * steep;
                half back = min(WaterStraight + (1.0 - WaterStraight) * two * two * steep, WaterMost);
                DarkHere dark = DarkAt(i.positionWS + float3(0.0, 0.5, 0.0), half3(0.0, 1.0, 0.0), _MainLightColor.rgb, 1.0);
                half3 own = WaterDeep * (dark.lamps + SampleSH(half3(0.0, 1.0, 0.0)) * dark.sky) + WaterDeep * _MainLightColor.rgb * (DarkBeam(i.positionWS) * SpotSeen / WaterDeep.g);
                half3 under = RippledUnder(i.positionWS, i.positionCS.xy, GetNormalizedScreenSpaceUV(i.positionCS));
                return half4(DarkAired(own, Aired(own, i.positionWS), i.positionWS, dark.sky) * (1.0 - back) + under * back, 1.0);
            }
            ENDHLSL
        }
    }
}
