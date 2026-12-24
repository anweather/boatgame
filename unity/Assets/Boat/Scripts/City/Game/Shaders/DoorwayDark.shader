// The dark of a doorway seen from afar (C66, the owner: an open doorway far off shows darkness that clears as the player nears): a city's doorways as one mesh, a quad a doorway just inside its leaves, its outer face only, unlit and dark, clear within the first of _Clear and wholly dark past the second, in the scene's fog as the kit's buildings are; so a far doorway never looks open, its leaf drawn or not.
Shader "Boat/DoorwayDark"
{
    Properties
    {
        _Dark ("Dark", Color) = (0.03, 0.025, 0.02, 1)
        _Clear ("Clear within, dark from (m)", Vector) = (8, 24, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-20" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "ForwardDark"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #define AIR_LOOKS
            #pragma dynamic_branch _ FOG_EXP FOG_EXP2

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../../../Air/Shaders/AiredLit.hlsl"

            CBUFFER_START(UnityPerMaterial)
            half4 _Dark;
            float4 _Clear;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float fog : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS = BentClip(o.positionWS);
                o.fog = ComputeFogFactor(o.positionCS.z);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float far = distance(input.positionWS, _WorldSpaceCameraPos);
                half dark = smoothstep(_Clear.x, _Clear.y, far);
                return half4(AiredOrSceneFog(_Dark.rgb, input.positionWS, input.fog), dark);
            }
            ENDHLSL
        }
    }
}
