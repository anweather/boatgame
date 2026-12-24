// The test ground's river water (C143's overnight round 5): a still river, not a mirror: its surface rippled by a fixed hash of the place at three scales (stretched along the flow), each faded where a pixel spans it; the sky it reflects (its colour low and high from the hour, _TestGroundSkyLow and _TestGroundSkyHigh, set by TestGroundSky) by the angle it is seen at, and low down the dark of the banks and the hill beyond (_Banks, a band above the horizon that wanders with the place); under it the river's body, turbid brown-green, the bed showing through where it is shallow and dark where it is deep (the depth under the water from the ground's own picture, _TestGroundDepth, set by TestGroundDrawn); the bank's shadow on it; the sun's glint broken by the ripples; the haze.
Shader "Boat/Test ground water"
{
    Properties
    {
        _Shallow("Shallow", Color) = (0.27, 0.24, 0.16, 1)
        _Body("Body", Color) = (0.07, 0.09, 0.06, 1)
        _Deep("Deep", Color) = (0.025, 0.04, 0.035, 1)
        _Ripple("Ripple", Float) = 1
        _Banks("Banks", Color) = (0.1, 0.12, 0.06, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ AIR_LOOKS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../../Air/Shaders/AiredLit.hlsl"

            CBUFFER_START(UnityPerMaterial)
            half4 _Shallow;
            half4 _Body;
            half4 _Deep;
            float _Ripple;
            half4 _Banks;
            CBUFFER_END

            TEXTURE2D(_TestGroundDepth);
            SAMPLER(sampler_TestGroundDepth);
            float4 _TestGroundDepthArea;
            half4 _TestGroundSkyLow;
            half4 _TestGroundSkyHigh;
            half4 _TestGroundSkyRound;

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float fog : TEXCOORD1; };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS = BentClip(o.positionWS);
                o.fog = ComputeFogFactor(o.positionCS.z);
                return o;
            }

            float WHash(float2 p)
            {
                float3 q = frac(float3(p.xyx) * 0.1031);
                q += dot(q, q.yzx + 33.33);
                return frac((q.x + q.y) * q.z);
            }

            float WNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(WHash(i), WHash(i + float2(1, 0)), u.x), lerp(WHash(i + float2(0, 1)), WHash(i + float2(1, 1)), u.x), u.y);
            }

            float Ripples(float2 p, float footprint)
            {
                float2 along = float2(p.x * 0.55 + p.y * 0.2, p.y * 1.1 - p.x * 0.15);
                float h = 0.0;
                h += 0.09 * WNoise(along / 6.0 + 1.7) * saturate(1.5 - footprint / 3.0);
                h += 0.03 * WNoise(along / 1.4 + 5.3) * saturate(1.5 - footprint / 0.7);
                h += 0.01 * WNoise(along / 0.35 + 9.1) * saturate(1.5 - footprint / 0.18);
                return h * _Ripple;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 p = input.positionWS;
                float footprint = max(length(fwidth(p.xz)), 1e-4);
                float e = max(0.02, footprint * 0.5);
                float hx = Ripples(p.xz + float2(e, 0), footprint) - Ripples(p.xz - float2(e, 0), footprint);
                float hz = Ripples(p.xz + float2(0, e), footprint) - Ripples(p.xz - float2(0, e), footprint);
                float3 n = normalize(float3(-hx / (2.0 * e), 1.0, -hz / (2.0 * e)));
                float3 view = normalize(GetWorldSpaceViewDir(p));

                float2 uv = (p.xz - _TestGroundDepthArea.xy) / _TestGroundDepthArea.zw;
                float inside = all(uv > 0.0) && all(uv < 1.0) ? 1.0 : 0.0;
                float depth = lerp(2.0, SAMPLE_TEXTURE2D(_TestGroundDepth, sampler_TestGroundDepth, saturate(uv)).r * 3.0, inside);

                float4 shadowCoord = TransformWorldToShadowCoord(p);
                Light sun = GetMainLight(shadowCoord);
                half shade = sun.shadowAttenuation;
                half3 ambient = SampleSH(float3(0, 1, 0));
                half3 lit = sun.color * saturate(sun.direction.y) * shade * 0.6 + ambient;

                half3 body = lerp(_Shallow.rgb, _Body.rgb, saturate(depth / 0.9));
                body = lerp(body, _Deep.rgb, saturate((depth - 0.9) / 1.6));
                body *= lit;

                float3 r = reflect(-view, n);
                half3 sky = lerp(_TestGroundSkyLow.rgb, _TestGroundSkyHigh.rgb, sqrt(saturate(r.y))) * 0.85;
                float toward = saturate(dot(normalize(float3(r.x, max(r.y, 0.0) * 0.45, r.z)), normalize(float3(sun.direction.x, sun.direction.y * 0.45, sun.direction.z))));
                sky += _TestGroundSkyRound.rgb * (0.35 * pow(toward, 8.0) + 1.1 * pow(toward, 90.0));
                float skyline = 0.03 + 0.07 * WNoise(p.xz / 40.0 + 3.3) + 0.04 * WNoise(p.xz / 9.0 + 7.1);
                half3 land = _Banks.rgb * (0.7 + 0.15 * sun.color);
                half3 bank = lerp(land, sky, smoothstep(skyline - 0.03, skyline + 0.03, r.y)) * lerp(0.6, 1.0, shade);
                float cosv = saturate(dot(n, view));
                half fresnel = 0.02 + 0.98 * pow(1.0 - cosv, 5.0);

                half glint = pow(saturate(dot(r, sun.direction)), 600.0) * 6.0 + pow(saturate(dot(r, sun.direction)), 60.0) * 0.25;
                half3 colour = lerp(body, bank, fresnel) + sun.color * glint * shade;
                colour = AiredOrSceneFog(colour, input.positionWS, input.fog);
                return half4(colour, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../../../Air/Shaders/Air.hlsl"
            float4 Vert(float4 positionOS : POSITION) : SV_POSITION { return BentClip(TransformObjectToWorld(positionOS.xyz)); }
            half Frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
