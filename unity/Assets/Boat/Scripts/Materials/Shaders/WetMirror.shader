// The step over the picture that lays the mirror in a town's puddles and the soft balls of lit air round its lamps (#1110, WetMirror.hlsl), drawn after what is solid and after the
// sky, from the colour and the depth the sea already asks the pipeline to keep. Drawn only while a town's rain or fog is handed in (TownRain).
Shader "Hidden/Boat/Wet Mirror"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off Blend One OneMinusSrcAlpha
        Pass
        {
            Name "Wet Mirror"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
            #include "../../Air/Shaders/Air.hlsl"
            #include "KitWetField.hlsl"
            #include "WetMirror.hlsl"

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.texcoord;
                float3 at = ComputeWorldSpacePosition(uv, SampleSceneDepth(uv), UNITY_MATRIX_I_VP);
                float3 to = at - _WorldSpaceCameraPos;
                float away = length(to);
                float level = abs(normalize(cross(ddx(at), ddy(at)) + 1e-9).y);
                at.y += WorldDrop(length(at.xz - _WorldSpaceCameraPos.xz));
                half4 water = WetMirror(at, level);
                half3 lit = WetLampAir(to / max(away, 1e-3), min(away, 400.0));
                return half4(water.rgb * water.a + lit, water.a);
            }
            ENDHLSL
        }
    }
}
