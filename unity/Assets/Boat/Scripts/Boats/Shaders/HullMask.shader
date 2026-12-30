// An open hull's lid, never drawn: it marks the pixels where you look down into a boat, so the sea
// (Sea.shader, drawn after it) leaves them alone. Without it the sea's surface shows inside any hull
// that sits below the waterline. It's tested against the depth already drawn, so a hull's own side in
// front of it still hides it. Only its upper face marks (B198): an eye below the gunwale looks out
// through the lid from beneath, and the sea beyond the far side is drawn.
Shader "Boat/Hull Mask"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "AlphaTest+35" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "HullMask"
            Tags { "LightMode" = "UniversalForward" }
            ColorMask 0
            ZWrite Off
            ZTest LEqual
            Cull Back
            Stencil
            {
                Ref 8
                ReadMask 8
                WriteMask 8
                Comp Always
                Pass Replace
            }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            float4 Vert(float3 position : POSITION) : SV_POSITION
            {
                return BentClip(TransformObjectToWorld(position));
            }

            half4 Frag() : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }
    }
}
