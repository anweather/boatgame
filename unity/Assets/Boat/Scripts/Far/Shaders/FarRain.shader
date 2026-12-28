// The rain on the forest island's weather side (B148, ForestBeacon, ForestCap): a grey curtain from under its cloud cap down to the sea, thickest in its middle, streaked and ragged at its edges and foot, drifting with the wind, by night (_FarRain.z) the haze's own colour, and thinned by the air (Air.hlsl) as the island itself is.
Shader "Boat/Far Rain"
{
    Properties
    {
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-10" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            float4 _FarRain;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 trueWS : TEXCOORD1;
            };

            float Hash(float2 p)
            {
                p = frac(p * float2(0.1031, 0.1030));
                p += dot(p, p.yx + 33.33);
                return frac((p.x + p.y) * p.y);
            }

            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), u.x), lerp(Hash(i + float2(0, 1)), Hash(i + float2(1, 1)), u.x), u.y);
            }

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 w = TransformObjectToWorld(input.positionOS.xyz);
                o.trueWS = w;
                o.positionCS = TransformWorldToHClip(EarthBent(w));
                o.uv = input.uv;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float drift = _FarRain.y;
                float streaks = Noise(float2(uv.x * 90.0 + uv.y * 6.0, uv.y * 3.0 - drift * 0.4));
                float bands = Noise(float2(uv.x * 7.0 - drift * 0.05, uv.y * 1.3 - drift * 0.1));
                float sides = smoothstep(0.0, 0.3, uv.x) * smoothstep(1.0, 0.7, uv.x);
                float ragged = smoothstep(0.0, 0.25 + 0.2 * bands, uv.y) * smoothstep(1.0, 0.75, uv.y);
                float body = saturate(sides * ragged * (0.55 + 0.6 * bands) * (0.75 + 0.25 * streaks));
                float dist = length(input.trueWS - _WorldSpaceCameraPos);
                half3 grey = lerp(FarHaze(input.trueWS - _WorldSpaceCameraPos), SampleSH(float3(0, 1, 0)) * 0.55, 0.6 * (1.0 - saturate(_FarRain.z)));
                return half4(grey, saturate(body * _FarRain.x * AirSeenAt(input.trueWS)));
            }
            ENDHLSL
        }
    }
    Fallback "Boat/Far Specks"
}
