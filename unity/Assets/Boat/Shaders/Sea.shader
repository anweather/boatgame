Shader "Boat/Sea"
{
    // The open sea (Sea.cs): a grid that follows the view, moved by the waves of SeaWaves.hlsl, the
    // same waves the CPU floats boats on. Deep water is dark blue-green; the sky's reflection comes in
    // at grazing angles; the sun glints and shines through the thin tops of the crests; foam gathers
    // where the crests fold (the waves' Jacobian) and drifts off them. The look is the 5e game's Ocean
    // shader (D1) without its shore: ripples and foam are noise worked out here.
    Properties
    {
        _Deep ("Deep", Color) = (0.015, 0.09, 0.14, 1)
        _Body ("Body (under the surface)", Color) = (0.03, 0.2, 0.26, 1)
        _Crest ("Light through the crests", Color) = (0.1, 0.55, 0.5, 1)
        _Shallow ("Over sand", Color) = (0.12, 0.62, 0.6, 1)
        _Foam ("Foam", Color) = (0.93, 0.96, 0.96, 1)
        _FoamFold ("Foam starts where the Jacobian is under", Range(0, 1.2)) = 0.62
        _Ripple ("Ripple strength", Range(0, 4)) = 1.6
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On
            Cull Back
            // Not inside an open hull (HullMask.shader marks it).
            Stencil
            {
                Ref 8
                ReadMask 8
                Comp NotEqual
            }

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            // Forward+ finds reflection probes per pixel: without these the sea reads a stale default sky
            // instead of the sky probe (Sky.cs), and never shows the sunset.
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "SeaWaves.hlsl"

            CBUFFER_START(UnityPerMaterial)
            half4 _Deep, _Body, _Crest, _Shallow, _Foam;
            float _FoamFold, _Ripple;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float4 surf : TEXCOORD2; // Jacobian, the crest's lift (m), distance from the view (m), depth (m)
                half fogFactor : TEXCOORD3;
            };

            // The wake round the view (Wake.cs): r the ripples' height (m), b foam.
            TEXTURE2D(_WakeTex);
            float4 _WakeRect; // the square's corner x, z; 1 / its side; 1 when there is one
            float4 _WakeTexel; // a texel in uv, and in metres

            // The ripples' slope (dy/dx, dy/dz) and the wake's foam at a place.
            float2 Wake(float2 xz, out float foam)
            {
                foam = 0.0;
                if (_WakeRect.w < 0.5) return 0.0;
                float2 uv = (xz - _WakeRect.xy) * _WakeRect.z;
                float2 e = min(uv, 1.0 - uv);
                float edge = saturate(min(e.x, e.y) * 16.0);
                if (edge <= 0.0) return 0.0;
                float t = _WakeTexel.x;
                float dx = SAMPLE_TEXTURE2D(_WakeTex, sampler_LinearClamp, uv + float2(t, 0)).r - SAMPLE_TEXTURE2D(_WakeTex, sampler_LinearClamp, uv - float2(t, 0)).r;
                float dz = SAMPLE_TEXTURE2D(_WakeTex, sampler_LinearClamp, uv + float2(0, t)).r - SAMPLE_TEXTURE2D(_WakeTex, sampler_LinearClamp, uv - float2(0, t)).r;
                foam = SAMPLE_TEXTURE2D(_WakeTex, sampler_LinearClamp, uv).b * edge;
                return float2(dx, dz) / (2.0 * _WakeTexel.y) * edge;
            }

            float Hash(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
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
                float3 p = TransformObjectToWorld(input.positionOS.xyz);
                float spacing = SeaSpacing(input.positionOS.xz);
                float3 offset, n;
                float jacobian;
                SeaDisplace(input.positionOS.xz, spacing, offset, n, jacobian);
                p.y = _SeaLevel;
                p += offset;
                o.positionWS = p;
                o.positionCS = TransformWorldToHClip(p);
                o.normalWS = n;
                o.surf = float4(jacobian, offset.y, length(p - _WorldSpaceCameraPos), SeaDepth(p.xz));
                o.fogFactor = ComputeFogFactor(o.positionCS.z);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 p = input.positionWS;
                float t = _Time.y;
                float far = saturate(input.surf.z / 400.0);

                // Ripples: two drifting noise layers bend the normal a little, less far off (they'd only shimmer).
                float2 rp = p.xz * 0.45;
                float2 drift = float2(t * 0.23, t * 0.11);
                float n1 = Noise(rp + drift);
                float dx = Noise(rp + float2(0.07, 0) + drift) - n1;
                float dz = Noise(rp + float2(0, 0.07) + drift) - n1;
                float2 rq = p.xz * 1.3 - float2(t * 0.31, -t * 0.19);
                float m1 = Noise(rq);
                float ex = Noise(rq + float2(0.05, 0)) - m1;
                float ez = Noise(rq + float2(0, 0.05)) - m1;
                float ripple = _Ripple * (1.0 - far * 0.85);
                // And the wake: bow waves, rings, the trail astern.
                float wakeFoam;
                float2 wake = Wake(p.xz, wakeFoam);
                half3 n = normalize(input.normalWS + float3(-dx - ex * 0.5, 0, -dz - ez * 0.5) * ripple - float3(wake.x, 0, wake.y));

                float3 v = GetWorldSpaceNormalizeViewDir(p);
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                half3 sun = light.color * (0.35 + 0.65 * light.shadowAttenuation);

                // The water's own colour, lit a little by the sky and the sun: pale over sand and rock (a sign
                // of the shallows), dark over the deep.
                float depth = input.surf.w;
                half3 body = lerp(_Body.rgb, _Deep.rgb, saturate(0.4 + far));
                float shoal = saturate(1.0 - depth / 9.0);
                body = lerp(body, _Shallow.rgb, shoal * shoal);
                half3 color = body * (SampleSH(n) * 0.7 + sun * saturate(dot(n, light.direction)) * 0.25);

                // Light through the crests: thin water facing away from the sun, toward the viewer, glows.
                float lift = saturate(input.surf.y / 1.5 + 0.2);
                float through = pow(saturate(dot(v, -light.direction) * 0.6 + 0.4), 3.0) * lift * lift;
                color += _Crest.rgb * sun * through * 0.6;

                // The sky in the water at a glancing angle, and the sun's glint.
                half fresnel = 0.02 + 0.98 * pow(1.0 - saturate(dot(n, v)), 5.0);
                half3 sky = GlossyEnvironmentReflection(reflect(-v, n), p, 0.1, 1.0, GetNormalizedScreenSpaceUV(input.positionCS));
                color = lerp(color, sky, saturate(fresnel * 0.9));
                float3 h = normalize(light.direction + v);
                color += sun * pow(saturate(dot(n, h)), 600.0) * 4.0;

                // Foam: where the crest folds over, torn up by noise, and a thinner lace trailing off it.
                float fold = saturate((_FoamFold - input.surf.x) / 0.35);
                float lace = Noise(p.xz * 1.9 + float2(t * 0.5, -t * 0.3)) * Noise(p.xz * 4.3 - t * 0.25);
                float foam = saturate(fold * (0.55 + 1.1 * lace) - (1.0 - fold) * 0.1);
                // White water: the waves break where the water is shallower than they are high (over the
                // reef and the rocks), most on the crests; and a fringe where the sea meets the sand.
                float breakDepth = max(_SeaHs * 0.9, 0.35);
                float breaking = saturate((breakDepth - depth) / breakDepth) * saturate(depth * 4.0);
                float crest = saturate(input.surf.y / max(_SeaHs * 0.5, 0.1) + 0.6);
                foam = max(foam, breaking * crest * (0.35 + 1.0 * lace));
                foam = max(foam, saturate((0.3 - depth) / 0.3) * (0.4 + 0.8 * lace));
                foam *= 1.0 - far * 0.5;
                // The wake's foam: churned water at the bow and a trail astern, breaking up as it fades.
                foam = max(foam, saturate(wakeFoam * (0.3 + 1.7 * lace) - (1.0 - wakeFoam) * 0.3));
                color = lerp(color, _Foam.rgb * (0.7 + 0.35 * sun), foam);

                return half4(MixFog(color, input.fogFactor), 1.0);
            }
            ENDHLSL
        }
    }
}
