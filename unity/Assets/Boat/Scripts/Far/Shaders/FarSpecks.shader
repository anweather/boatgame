// The far islands' smoke and birds (#1672, FarSightsDrawn): soft quads turned to the eye, never under a pixel, aired, bent and cut off behind the sea as
// the far island is. A puff of cooking smoke (look.w over 0) is frayed by noise of its own and lets the sun through: it glows where the eye looks toward
// the sun.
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
            #include "../../Air/Shaders/BesideCrown.hlsl"

            float _Left;
            half4 _Glow;

            static const float LeastPixels = 0.7, GlowBright = 0.8, SunThrough = 1.5, FrayedBy = 1.5;

            float SpeckHash(float2 cell)
            {
                float3 p = frac(cell.xyx * 0.1031);
                p += dot(p, p.yzx + 33.33);
                return frac((p.x + p.y) * p.z);
            }

            float SpeckNoise(float2 x)
            {
                float2 i = floor(x), f = frac(x);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(SpeckHash(i), SpeckHash(i + float2(1, 0)), f.x), lerp(SpeckHash(i + float2(0, 1)), SpeckHash(i + 1.0), f.x), f.y);
            }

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
                half4 look : TEXCOORD2;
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
                o.positionCS = LaidBesideCrown(clip, w, frac(input.look.w * 7.0));
                o.trueWS = w + float3(0.0, input.corner.y * input.look.x, 0.0);
                o.color = input.color;
                o.corner = input.corner;
                o.look = half4(half2(input.look.y, input.look.z) * thin * _Left, input.look.w, 0.0);
                [branch] if (input.look.w > 0.0)
                {
                    float toward = saturate(dot(normalize(w - _WorldSpaceCameraPos), GetMainLight().direction) * 0.5 + 0.5);
                    o.look.w = SunThrough * pow(toward, 12.0);
                }
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float away = length(input.trueWS.xz - _WorldSpaceCameraPos.xz);
                float below = (_WorldSpaceCameraPos.y - (input.trueWS.y - WorldDrop(away))) / max(away, 1.0);
                float met = SeaMetBy(below, EyeOver(0.0));
                clip(met > 0.0 && met < away ? -1.0 : 1.0);
                float soft = saturate(1.0 - dot(input.corner, input.corner));
                [branch] if (input.look.z > 0.0)
                {
                    float2 own = input.look.z * float2(57.0, 91.0);
                    float torn = 0.65 * SpeckNoise(input.corner * 1.6 + own + 20.0) + 0.35 * SpeckNoise(input.corner * 3.7 + own + 60.0);
                    soft *= saturate(soft * 1.5 + (torn - 0.5) * FrayedBy - 0.25);
                }
                Light light = GetMainLight();
                half3 lit = light.color * (saturate(light.direction.y) + input.look.w) + SampleSH(half3(0.0, 1.0, 0.0));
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
