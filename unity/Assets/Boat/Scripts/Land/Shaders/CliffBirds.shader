// The white birds of the Evening Door's cliffs (#1660, LandPlan/CliffBirds.cs, whose sums these are number for number): every bird of them in one mesh, six corners each, laid
// where the clock says it is in its ring before the face, banked and beating, or sitting on its ledge; folded away to nothing when they are not out (_BirdsOut). One draw, nothing
// asked of a pixel but the light.
Shader "Boat/Cliff Birds"
{
    SubShader
    {
        Tags { "Queue" = "Geometry" "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #define PEAK_CLOUD
            #define AIR_LOOKS
            #include "../../Air/Shaders/Air.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 corner : TEXCOORD0; float4 ring : TEXCOORD1; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 world : TEXCOORD0; half shade : TEXCOORD1; };

            static const float Period = 3600.0, Shallow = 0.5, Rises = 2.6, Beat = 9.0, Stroke = 0.45, Sat = 0.44, Level = 0.77, Banked = 0.64, SeenAt = 0.0024, SeenMost = 3.0;

            float _BirdsClock, _BirdsOut;

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 outward = v.normalOS, along = float3(-outward.z, 0.0, outward.x), at = v.positionOS.xyz;
                float wide = v.ring.x, phase = v.ring.y, rounds = v.ring.z, size = v.ring.w;
                size = size < 0.0 ? -size : size * clamp(length(TransformObjectToWorld(at) - _WorldSpaceCameraPos) * SeenAt, 1.0, SeenMost);
                if (wide <= 0.0)
                {
                    float3 right = float3(outward.z, 0.0, -outward.x);
                    at += (right * (0.45 * v.corner.x) + float3(0.0, v.corner.y, 0.0)) * (Sat * size);
                }
                else
                {
                    float turn = 6.2832 * (phase + frac(rounds * (_BirdsClock / Period))), c = cos(turn), s = sin(turn);
                    float3 ahead = normalize((along * -s + outward * (Shallow * c)) * sign(rounds)), right = float3(ahead.z, 0.0, -ahead.x) * Level + float3(0.0, -Banked * sign(rounds), 0.0);
                    at += along * (wide * c) + outward * (Shallow * wide * s) + float3(0.0, Rises * sin(2.0 * turn + 6.2832 * phase), 0.0);
                    float beats = Stroke * 0.5 * sin(Beat * _BirdsClock + 40.0 * phase) * saturate(3.0 * sin(0.7 * _BirdsClock + 90.0 * phase));
                    at += (right * (0.5 * v.corner.x) + ahead * (0.42 * v.corner.y) + float3(0.0, abs(v.corner.x) * beats, 0.0)) * (size * step(frac(7.77 * phase), _BirdsOut));
                }
                o.world = TransformObjectToWorld(at);
                o.shade = (0.75 + 0.25 * frac(13.0 * phase)) * (v.ring.w < 0.0 && v.ring.w > -0.6 ? 0.13 : 1.0);
                o.positionCS = TransformWorldToHClip(WorldBent(o.world));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half3 lit = half3(0.86, 0.86, 0.83) * i.shade * (SampleSH(half3(0, 1, 0)) * 0.8 + _MainLightColor.rgb * 0.5);
                return half4(Aired(lit, i.world), 1.0);
            }
            ENDHLSL
        }
    }
}
