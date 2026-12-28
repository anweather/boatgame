// The swell meeting the ice wall's foot (W03, IceFoot.Surge): foam laced on the water that runs out from the notch as each swell comes in and drains back, and spray thrown up the face as it strikes in soft ragged plumes, each burst along the face in its own time, white lit by the sun and the sky, thinned by the air.
Shader "Boat/IceSurge"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-20" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #define AIR_LOOKS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/CloudShadow.hlsl"
            #include "../../Air/Shaders/Air.hlsl"
            #include "IceWall.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 trueWS : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 w = TransformObjectToWorld(input.positionOS.xyz);
                o.trueWS = w;
                o.positionCS = TransformWorldToHClip(EarthBent(w));
                o.uv = input.uv;
                return o;
            }

            float Swell(float x, float t, float late)
            {
                return 0.5 + 0.5 * sin(t * EffectTurns(6.2832 / 8.5) - x * 0.031 + IceNoise(x / 70.0) * 5.0 - late);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                ClipBehindTheSea(input.trueWS);
                float3 p = input.trueWS;
                float x = input.uv.x, t = _EffectTime;
                float alpha;
                if (input.uv.y < 1.5)
                {
                    float surge = pow(Swell(x, t, 0.0), 3.0);
                    float d = 1.0 - input.uv.y;
                    float reach = 0.12 + 0.7 * surge;
                    float lace = smoothstep(0.38, 0.72, IceNoiseMoving(p.xz * 0.55, float2(0.0, -0.4)) * 0.6 + IceNoiseMoving(p.xz * 1.9, float2(0.2, 0.0)) * 0.4);
                    alpha = (1.0 - smoothstep(reach * 0.6, reach, d)) * lerp(0.35, 1.0, lace) * (0.55 + 0.45 * surge);
                }
                else
                {
                    float h = input.uv.y - 2.0;
                    float burst = pow(saturate(Swell(x, t, 0.7) * 1.15 - 0.15), 6.0);
                    float tall = burst * (0.35 + 0.65 * IceNoise(x / 9.0 + floor(t * EffectTurns(6.2832 / 8.5) / 6.2832) * 3.7));
                    float2 m = float2(x, h * 11.0);
                    float2 q1 = float2(m.x * 0.8 - m.y * 0.6, m.x * 0.6 + m.y * 0.8);
                    float2 q2 = float2(m.x * 0.5 + m.y * 0.87, m.y * 0.5 - m.x * 0.87);
                    float2 r1 = float2(3.0, -4.0), r2 = float2(-4.35, -2.5);
                    float puffs = IceNoiseMoving(q1 / 2.1, r1 / 2.1) * 0.5 + IceNoiseMoving(q2 / 0.9 + 3.1, r2 / 0.9) * 0.3 + IceNoiseMoving(q1 / 0.37 + 7.7, r1 / 0.37) * 0.2;
                    float rim = 1.0 - smoothstep(tall * 0.4, tall + 0.02, h + (puffs - 0.5) * 0.25);
                    alpha = rim * smoothstep(0.28, 0.8, puffs) * 0.75 * saturate(burst * 3.0);
                }
                [branch] if (_IceBiteCount > 0.0)
                {
                    float deep;
                    IceBitten(p.x, deep);
                    alpha *= 1.0 - saturate(deep / 3.0);
                }
                clip(alpha - 0.01);
                Light light = GetMainLight();
                half3 sky = SampleSH(float3(0.0, 1.0, 0.0));
                half3 colour = half3(0.93, 0.96, 0.98) * (light.color * 0.55 * CloudShadow(p.xz) + sky * 1.05);
                return half4(AiredToward(DulledFar(colour, p, 0.0), p), alpha);
            }
            ENDHLSL
        }
    }
}
