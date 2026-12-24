// The rock and the sand of the reef the city under the sea is built on (DeepRock.hlsl, brief 361): painted with the broken cliffs' grain, cracks and joints, which throw its shade and lay
// its depth too (BrokenCliff.shader's own passes, whose corners it has: place, colour, way, then the light laid in it and whether it is sand). Both sides of a face are drawn, the inside
// dark, as theirs are.
Shader "Boat/Deep Rock"
{
    Properties
    {
        [HideInInspector] _RockBand ("", Vector) = (0, 1, 0, 0)
        [HideInInspector] _RockPlace ("", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../../Air/Shaders/Air.hlsl"
            #include "../../../Land/Shaders/BrokenRock.hlsl"
            #include "DeepRock.hlsl"
            ENDHLSL
        }

        UsePass "Boat/Broken Cliff/ShadowCaster"
        UsePass "Boat/Broken Cliff/DepthOnly"
        UsePass "Boat/Broken Cliff/DepthNormals"
    }
}
