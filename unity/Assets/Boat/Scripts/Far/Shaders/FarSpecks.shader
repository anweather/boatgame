// The far islands' smoke and birds (#1672, FarSightsDrawn): soft quads turned to the eye, never under a pixel, aired, bent and cut off behind the sea as the far island is.
Shader "Boat/Far Specks"
{
    Properties
    {
        [HideInInspector] _Left ("", Float) = 1
        [HideInInspector] _Glow ("", Color) = (1, 0.3, 0.07, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #define AIR_LOOKS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            float _Left;
            half4 _Glow;

            static const float LeastPixels = 0.7, GlowBright = 0.8;

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float2 corner : TEXCOORD0;
                float4 look : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float2 corner : TEXCOORD0;
                float3 trueWS : TEXCOORD1;
                half2 look : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 w = TransformObjectToWorld(input.positionOS.xyz);
                float away = max(length(w - _WorldSpaceCameraPos), 1.0);
                float4 clip = TransformWorldToHClip(EarthBent(w));
                float pixels = input.look.x / away * abs(UNITY_MATRIX_P._m11) * _ScreenParams.y * 0.5;
                float drawn = max(pixels, LeastPixels);
                float thin = pixels * pixels / (drawn * drawn);
                float2 up = float2(input.corner.x, input.corner.y * _ProjectionParams.x);
                clip.xy += up * drawn * 2.0 / _ScreenParams.xy * clip.w;
                o.positionCS = clip;
                o.trueWS = w + float3(0.0, input.corner.y * input.look.x, 0.0);
                o.color = input.color;
                o.corner = input.corner;
                o.look = half2(input.look.y, input.look.z) * thin * _Left;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float away = length(input.trueWS.xz - _WorldSpaceCameraPos.xz);
                float below = (_WorldSpaceCameraPos.y - (input.trueWS.y - WorldDrop(away))) / max(away, 1.0);
                float met = SeaMetBy(below, EyeOver(0.0));
                clip(met > 0.0 && met < away ? -1.0 : 1.0);
                float soft = saturate(1.0 - dot(input.corner, input.corner));
                Light light = GetMainLight();
                half3 lit = light.color * saturate(light.direction.y) + SampleSH(half3(0.0, 1.0, 0.0));
                half3 colour = AiredToward(input.color.rgb * lit, input.trueWS);
                half shown = soft * input.look.x;
                half3 glow = _Glow.rgb * (GlowBright * soft * soft * input.look.y * AirSeenAt(input.trueWS));
                return half4(colour * shown + glow, shown);
            }
            ENDHLSL
        }
    }
    Fallback "Boat/Peak Cap"
}
