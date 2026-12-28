// A soft round of light about a lamp in rain or cloud (LampsInTheGrey): drawn apart in the eye's plane, wider with distance, fading over some hundred metres and close to the eye.
Shader "Boat/LampInTheGrey"
{
    Properties
    {
        _Much ("How much of it", Range(0, 2)) = 0
        _Wide ("How wide, in metres", Float) = 1.5
        _Far ("Gone at, in metres", Float) = 160
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+30" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Lamp"
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../../../Air/Shaders/Air.hlsl"

            CBUFFER_START(UnityPerMaterial)
            float _Much;
            float _Wide;
            float _Far;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 corner : TEXCOORD0;
                half4 colour : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 corner : TEXCOORD0;
                half3 colour : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 lamp = TransformObjectToWorld(input.positionOS.xyz), toEye = _WorldSpaceCameraPos - lamp;
                float far = max(length(toEye), 0.01), wide = min(_Wide + 0.025 * far, 6.0);
                float3 way = toEye / far, right = normalize(cross(float3(0.0, 1.0, 0.0), way) + float3(1e-4, 0.0, 0.0)), up = cross(way, right);
                float3 at = lamp + way * min(0.35, far * 0.5) + (right * input.corner.x + up * input.corner.y) * wide;
                o.positionCS = TransformWorldToHClip(WorldBent(at));
                o.corner = input.corner;
                o.colour = input.colour.rgb * (_Much * saturate(1.0 - far / _Far) * saturate((far - 0.4) / 2.0));
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half off = dot(input.corner, input.corner), edge = saturate(1.0 - off);
                return half4(input.colour * (edge * edge * (0.1 + 0.3 * exp(-9.0 * off))), 0.0);
            }
            ENDHLSL
        }
    }
}
