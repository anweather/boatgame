// The forest island's cloud cap (B148, ForestBeacon, ForestCap): soft white heaps lying over the peak and streaming off downwind, thinning evenly to nothing at their rims so no heap shows an edge over another (#1689), and in ragged holes that drift with the wind, lit by the sun on their sunward side and by the sky, by night (_FarCap.w, how deep it is) no brighter than the haze behind them, and thinned by the air (Air.hlsl) as the island is.
Shader "Boat/Far Cap"
{
    Properties
    {
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-20" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #define AIR_LOOKS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            float4 _FarCap;
            static const float CapNear = 700.0, RimWide = 0.85;
            static const half NightCap = 0.7;

            float NearOf(float given) { return given > 0.0 ? given : CapNear; }

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 trueWS : TEXCOORD1;
                float3 local : TEXCOORD2;
                half3 above : TEXCOORD3;
            };

            float Hash(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1);
                p *= 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            float Noise(float3 p)
            {
                float3 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(lerp(Hash(i), Hash(i + float3(1, 0, 0)), f.x), lerp(Hash(i + float3(0, 1, 0)), Hash(i + float3(1, 1, 0)), f.x), f.y),
                            lerp(lerp(Hash(i + float3(0, 0, 1)), Hash(i + float3(1, 0, 1)), f.x), lerp(Hash(i + float3(0, 1, 1)), Hash(i + float3(1, 1, 1)), f.x), f.y), f.z);
            }

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 w = TransformObjectToWorld(input.positionOS.xyz);
                o.trueWS = w;
                o.local = input.positionOS.xyz;
                o.positionCS = TransformWorldToHClip(EarthBent(w));
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.above = SkyLightBy(SampleSH(half3(0, 1, 0)) * 1.3, NightCap, w, _FarCap.w);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 n = normalize(input.normalWS);
                float3 toEye = normalize(_WorldSpaceCameraPos - input.trueWS);
                float facing = saturate(dot(n, toEye));
                float3 q = input.trueWS / 60.0 + float3(_FarCap.y, 0.0, 0.0);
                float puffs = Noise(q) * 0.6 + Noise(q * 2.3 + 7.1) * 0.3 + Noise(q * 5.1 + 3.3) * 0.1;
                float body = smoothstep(0.0, RimWide, facing * facing) * smoothstep(0.6, 0.85, puffs * 1.3 + facing * 0.45);
                float underside = smoothstep(-0.9, 0.2, input.local.y);
                Light light = GetMainLight();
                half3 lit = (light.color * (0.4 + 0.6 * saturate(dot(n, light.direction) * 0.5 + 0.5)) + input.above) * lerp(0.6, 1.0, underside);
                float dist = length(input.trueWS - _WorldSpaceCameraPos);
                half3 color = AiredToward(lit * 0.9, input.trueWS);
                return half4(color, saturate(body * 1.4 * _FarCap.x * (0.4 + 0.6 * AirSeenAt(input.trueWS)) * smoothstep(NearOf(_FarCap.z), NearOf(_FarCap.z) * 2.5, dist)));
            }
            ENDHLSL
        }
    }
    Fallback "Boat/Far Rain"
}
