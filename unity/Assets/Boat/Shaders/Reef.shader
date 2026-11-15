// What grows on a reef (Reef.cs, ReefShape.cs): coral, sea fans, sea grass, weed. Each point has its
// own colour and, in its uv, how much it sways and when: the water's surge moves the grass and the
// fans to and fro, the grass most at its tips. Lit by the sun through the clouds and the water, with
// the waves' gathered light playing on it seen from under water, and lost in the water with distance.
Shader "Boat/Reef"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        UsePass "Universal Render Pipeline/Lit/ShadowCaster"

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "CloudShadow.hlsl"
            #include "Underwater.hlsl"

            float _SeaLevel, _SeaUnder;
            TEXTURE2D(_SeaSmall0); SAMPLER(sampler_SeaSmall0);
            TEXTURE2D(_SeaSmall1);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                half4 color : COLOR;
                half fogFactor : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 p = input.positionOS.xyz;
                // The surge: to and fro along one way, a slower drift across it, each thing in its own time.
                float t = _Time.y;
                float along = sin(t * 1.1 + input.uv.y + p.x * 0.35) + 0.4 * sin(t * 2.3 + input.uv.y * 1.7);
                float across = 0.5 * sin(t * 0.7 + input.uv.y * 2.1 + p.z * 0.3);
                p.x += along * input.uv.x * 0.22;
                p.z += across * input.uv.x * 0.22;
                o.positionWS = TransformObjectToWorld(p);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.color = input.color;
                o.fogFactor = ComputeFogFactor(o.positionCS.z);
                return o;
            }

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                float3 p = input.positionWS;
                float3 n = normalize(input.normalWS) * (front ? 1.0 : -1.0);
                Light light = GetMainLight();
                float sunHere = CloudShadow(p.xz);
                float deep = _SeaLevel - p.y;
                if (_SeaUnder > 0.5 && deep > 0.0)
                {
                    float squeeze = SAMPLE_TEXTURE2D(_SeaSmall0, sampler_SeaSmall0, p.xz / 37.0).a + SAMPLE_TEXTURE2D(_SeaSmall1, sampler_SeaSmall0, p.xz / 7.3).a;
                    float gathered = clamp(1.0 + squeeze * 0.4 * saturate(deep / 0.7) * exp(-deep / 6.0), 0.75, 1.6);
                    sunHere *= gathered * gathered * 1.2;
                }
                // (Soft: light under water comes from all round.)
                half3 lit = light.color * ((saturate(dot(n, light.direction)) * 0.55 + 0.3) * sunHere) + SampleSH(n) * 1.1;
                // (What faces down gets little of it: the underside of a table of coral, the roof of a tunnel.)
                lit *= lerp(0.16, 1.0, smoothstep(-0.7, 0.25, n.y));
                half3 color = input.color.rgb * lit;
                if (_SeaUnder > 0.5)
                    return half4(lerp(UnderWater(normalize(p - _WorldSpaceCameraPos), _Time.y), color, ComputeFogIntensity(input.fogFactor)), 1.0);
                return half4(MixFog(color, input.fogFactor), 1.0);
            }
            ENDHLSL
        }
    }
}
