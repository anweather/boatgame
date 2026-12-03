// Spray and rain (Spray.cs): soft round specks, lit by the sun and the sky, drawn over the sea; far crest spray as thin torn wisps along their flight that fade into the air; rain and its sheets drawn as streaks along their fall, each parallel to the view so none fan out from a point.
Shader "Boat/Spray"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "Spray"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_local _ _FALLING _MIST
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            float4 _SeaFlash; // lightning's light now (Lightning.cs)
            float4 _NearFade;
            float4 _Fall;

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float4 uv : TEXCOORD0;
                float2 centerAndSize : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                float airDist : TEXCOORD1;
                half nearby : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(input.positionOS.xyz);
            #if defined(_FALLING)
                float3 center = TransformObjectToWorld(float3(input.uv.zw, input.centerAndSize.x));
                float width = input.centerAndSize.y;
                float3 facing = -UNITY_MATRIX_V[2].xyz;
                float3 along = _Fall.xyz - dot(_Fall.xyz, facing) * facing;
                float sweep = length(along) * _Fall.w;
                float3 alongWay = sweep > 1e-4 ? normalize(along) : UNITY_MATRIX_V[1].xyz;
                float3 acrossWay = normalize(cross(facing, alongWay));
                world = center + alongWay * ((input.uv.y - 0.5) * (sweep + width)) + acrossWay * ((input.uv.x - 0.5) * width);
            #endif
                o.positionCS = TransformWorldToHClip(world);
                o.nearby = _NearFade.y > 0.0 ? saturate((distance(world, _WorldSpaceCameraPos) - _NearFade.x) / _NearFade.y) : 1.0;
                // Water in the air takes the light there is: the sun's and the sky's.
                half3 lit = GetMainLight().color * 0.45 + SampleSH(half3(0, 1, 0)) * 1.5 + _SeaFlash.rgb * 0.5;
                o.color = half4(input.color.rgb * lit, input.color.a);
                o.uv = input.uv.xy;
                o.airDist = length(world - _WorldSpaceCameraPos);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 d = input.uv - 0.5;
            #if defined(_MIST)
                half across = saturate(1.0 - d.y * d.y * 4.0);
                half along = saturate(1.0 - d.x * d.x * 4.0);
                half wisp = across * across * across * along;
                half thins = lerp(1.0, 0.45, saturate((input.airDist - 40.0) / 110.0));
                return half4(AiredBy(input.color.rgb, input.airDist), input.color.a * wisp * thins * input.nearby);
            #else
                half soft = saturate(1.0 - dot(d, d) * 4.0);
                return half4(AiredBy(input.color.rgb, input.airDist), input.color.a * soft * soft * input.nearby);
            #endif
            }
            ENDHLSL
        }
    }
}
