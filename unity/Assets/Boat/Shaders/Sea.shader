Shader "Boat/Sea"
{
    // The open sea (Sea.cs): a grid that follows the view, moved by the waves of SeaWaves.hlsl, the
    // same waves the CPU floats boats on (D3, D12). Its surface, near to far:
    //   - ripples: a tiling texture of small waves (Sea.cs paints it from numbers) laid three sizes
    //     deep at unrelated scales and turns, drifting with the wind, rougher the harder it blows;
    //   - the wake's ripples and foam round the view (Wake.cs);
    //   - how far you see into the water: light dies with the water it crosses (red first, so sand
    //     under a little water is turquoise and under a lot is gone), more water when you look along
    //     the surface than straight down, and less far in murky water;
    //   - the sky in the water at a glancing angle, the sun's glint (a wider, softer path far off) and
    //     its light through the thin tops of the crests;
    //   - foam where the crests fold (the waves' Jacobian), whitecaps on the highest crests in a
    //     strong wind, white water over reefs and at the sand.
    Properties
    {
        _Deep ("Deep", Color) = (0.015, 0.09, 0.14, 1)
        _Body ("Body (under the surface)", Color) = (0.03, 0.2, 0.26, 1)
        _Crest ("Light through the crests", Color) = (0.1, 0.55, 0.5, 1)
        _Sand ("The bed's colour (sand)", Color) = (0.8, 0.74, 0.56, 1)
        _Foam ("Foam", Color) = (0.93, 0.96, 0.96, 1)
        _FoamFold ("Foam starts where the Jacobian is under", Range(0, 1.2)) = 0.62
        _Ripple ("Ripple strength", Range(0, 4)) = 1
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
            half4 _Deep, _Body, _Crest, _Sand, _Foam;
            float _FoamFold, _Ripple;
            CBUFFER_END

            // The small waves (Sea.cs): rg a slope (x, z), b a height (0..1); it tiles.
            TEXTURE2D(_SeaDetail);
            SAMPLER(sampler_SeaDetail);
            float4 _SeaWind; // the way the wind blows toward (x, z), its strength (0 calm .. 4 gale), its speed (m/s)
            float4 _SeaDriftA, _SeaDriftB, _SeaDriftC; // how far each layer of ripples has drifted (in tiles)
            float _SeaMurk; // how fast light dies in the water, against clear water's 1

            // The wake round the view (Wake.cs): r the ripples' height (m), b foam.
            TEXTURE2D(_WakeTex);
            float4 _WakeRect; // the square's corner x, z; 1 / its side; 1 when there is one
            float4 _WakeTexel; // a texel in uv, and in metres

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

            // A layer of the small waves: tiles of a size (m), turned by an angle (its cos and sin) so
            // the layers never line up, drifted. Its slope in the world's x and z, and its height.
            float3 Detail(float2 xz, float size, float2 turn, float2 drift)
            {
                float2 uv = float2(xz.x * turn.x - xz.y * turn.y, xz.x * turn.y + xz.y * turn.x) / size + drift;
                float3 t = SAMPLE_TEXTURE2D(_SeaDetail, sampler_SeaDetail, uv).rgb;
                return float3(t.x * turn.x + t.y * turn.y, -t.x * turn.y + t.y * turn.x, t.z);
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
                float far = saturate(input.surf.z / 400.0);
                float wind = _SeaWind.w;

                // Ripples: three sizes of small waves, the two bigger each laid twice drifting apart so they
                // work against each other and never slide past as a sheet. As steep as the wind makes them
                // (Cox and Munk's slopes); far off the texture's own blur smooths them, and the light below
                // spreads to make up for it.
                float3 a0 = Detail(p.xz, 9.0, float2(1.0, 0.0), _SeaDriftA.xy);
                float3 a1 = Detail(p.xz, 9.0, float2(0.809, 0.588), _SeaDriftA.zw);
                float3 b0 = Detail(p.xz, 3.7, float2(0.857, 0.515), _SeaDriftB.xy);
                float3 b1 = Detail(p.xz, 3.7, float2(-0.342, 0.940), _SeaDriftB.zw);
                float3 c0 = Detail(p.xz, 1.3, float2(0.391, 0.921), _SeaDriftC.xy);
                float steep = _Ripple * sqrt(0.003 + 0.005 * wind);
                float2 slope = ((a0.xy + a1.xy) * 0.22 + (b0.xy + b1.xy) * 0.3 + c0.xy * 0.4 * (1.0 - far)) * steep * (1.0 - 0.6 * far);

                // And the wake: bow waves, rings, the trail astern.
                float wakeFoam;
                float2 wake = Wake(p.xz, wakeFoam);
                half3 n = normalize(input.normalWS - float3(slope.x + wake.x, 0, slope.y + wake.y));

                float3 v = GetWorldSpaceNormalizeViewDir(p);
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                half3 sun = light.color * (0.35 + 0.65 * light.shadowAttenuation);

                // The water's own colour, and the bed through it. Light crosses the water down to the bed and
                // back up to the eye, further when the eye looks along the surface than straight down; red
                // dies first, then green, then blue, faster in murky water. So sand shows pale turquoise
                // under a metre or two, green-blue under five, and not at all under twenty.
                float depth = input.surf.w;
                half3 body = lerp(_Body.rgb, _Deep.rgb, saturate(0.4 + far));
                float down = sqrt(1.0 - (1.0 - v.y * v.y) / 1.78); // the eye's ray bent into the water
                float water = depth * (1.0 + 1.0 / max(down, 0.2));
                half3 through = exp(-half3(0.3, 0.07, 0.045) * _SeaMurk * water);
                body = lerp(body, _Sand.rgb, through);
                half3 color = body * (SampleSH(n) * 0.7 + sun * saturate(dot(n, light.direction)) * 0.25);

                // Light through the crests: thin water facing away from the sun, toward the viewer, glows.
                float lift = saturate(input.surf.y / 1.5 + 0.2);
                float glow = pow(saturate(dot(v, -light.direction) * 0.6 + 0.4), 3.0) * lift * lift;
                color += _Crest.rgb * sun * glow * 0.6;

                // The sky in the water at a glancing angle, blurred where the ripples are too far to see
                // one by one; and the sun's glint, a hard sparkle near and a wide soft path far off.
                float rough = lerp(0.04, 0.3, far) + 0.03 * _SeaWind.z;
                half fresnel = 0.02 + 0.98 * pow(1.0 - saturate(dot(n, v)), 5.0);
                half3 sky = GlossyEnvironmentReflection(reflect(-v, n), p, rough, 1.0, GetNormalizedScreenSpaceUV(input.positionCS));
                color = lerp(color, sky, saturate(fresnel * 0.9));
                float3 h = normalize(light.direction + v);
                float shine = lerp(700.0, 90.0, saturate(far * 1.5 + 0.08 * _SeaWind.z));
                color += sun * pow(saturate(dot(n, h)), shine) * lerp(4.0, 0.9, far);

                // Foam: where the crest folds over, torn up by the small waves' heights, and a thinner lace
                // trailing off it.
                float lace = saturate(a0.z * b1.z * 2.6 + (b0.z - 0.5) * 0.6);
                float fold = saturate((_FoamFold - input.surf.x) / 0.35);
                float foam = saturate(fold * (0.55 + 1.1 * lace) - (1.0 - fold) * 0.1);
                // Whitecaps: in a strong wind the highest crests break, more of them the harder it blows.
                float white = saturate((_SeaWind.z - 2.0) / 2.0);
                float top = saturate(input.surf.y / max(_SeaHs * 0.5, 0.1));
                foam = max(foam, white * saturate((top - 1.05 + 0.5 * white) * 2.5) * (0.25 + 1.5 * lace));
                // White water: the waves break where the water is shallower than they are high (over the
                // reef and the rocks), most on the crests; and a fringe where the sea meets the sand.
                float breakDepth = max(_SeaHs * 0.9, 0.35);
                float breaking = saturate((breakDepth - depth) / breakDepth) * saturate(depth * 4.0);
                float crest = saturate(input.surf.y / max(_SeaHs * 0.5, 0.1) + 0.6);
                foam = max(foam, breaking * crest * (0.35 + 1.0 * lace));
                foam = max(foam, saturate((0.3 - depth) / 0.3) * (0.4 + 0.8 * lace));
                foam *= 1.0 - far * 0.5;
                // The wake's foam: churned water at the bow and a trail astern, breaking up as it fades.
                foam = max(foam, saturate(wakeFoam * (0.2 + 1.6 * lace) - (1.0 - wakeFoam) * 0.45));
                color = lerp(color, _Foam.rgb * (0.7 + 0.35 * sun), foam);

                return half4(MixFog(color, input.fogFactor), 1.0);
            }
            ENDHLSL
        }
    }
}
