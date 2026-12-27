// A great city's lit windows near (F53, CityWindowsShown): every window part of its buildings as one mesh, each pane's colour its house's light now (black when dark), added warm over what is behind it, both its faces, thinned by the air as the far lights are and faded out from _Fade.x to _Fade.y metres, where the far points take over.
Shader "Boat/City Windows"
{
    Properties
    {
        _Bright ("Brightness", Float) = 0.45
        _Leaded ("A pane's own light: none (a flame), 0 plain, 1 in lead", Float) = -1
        _Fade ("Fades out from, gone by (m)", Vector) = (300, 500, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-10" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../../../Air/Shaders/Air.hlsl"
            #include "PaneLight.hlsl"

            CBUFFER_START(UnityPerMaterial)
            float _Bright;
            float _Leaded;
            float4 _Fade;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS = BentClip(o.positionWS);
                o.color = input.color;
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float far = distance(input.positionWS, _WorldSpaceCameraPos);
                half shown = 1.0 - smoothstep(_Fade.x, _Fade.y, far);
                half seen = AirSeenAt(input.positionWS);
                float pane = PaneLight(input.positionWS, input.normalWS, saturate(_Leaded));
                return half4(input.color.rgb * (_Bright * shown * seen * (_Leaded < 0.0 ? 1.0 : pane)), 0.0);
            }
            ENDHLSL
        }
    }
}
