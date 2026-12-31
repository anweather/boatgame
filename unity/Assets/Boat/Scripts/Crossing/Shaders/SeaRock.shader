// A rock at sea and what lies on it (-sea-on-the-way; Rocks/SeaRockMade.cs makes its corners as the broken cliffs' are laid): its sea's stone with its beds' tones, cracks and dark runs from
// the cliffs' own noise (BrokenRock.hlsl), whitened by the birds from the top down, and at the water the bands every rock in the tide has: a black lichen line, pale barnacles, blue-black
// mussels, weed that hangs. It is wet and dark up to where the last swell stood and white threads run off it as the water falls (_RockSea: the sea's height
// at it now, the height it lately reached, how fast it falls, its top). A corner's kind says stone, a soft bed, wet hide (a seal), wood, a thing of its own colour (its red, green and
// open are that colour) or a leaf. A lamp may hang by it (_RockLamp: its place and how bright). What is wet takes the light of the sky behind it along its edge, so that a
// seal or a mast stands out of a dark sea at dusk.
Shader "Boat/Sea Rock"
{
    Properties
    {
        _RockOld ("Old stone, as light", Vector) = (0.36, 0.3, 0.265, 1)
        _RockDark ("Weather's dark runs, as light", Vector) = (0.12, 0.11, 0.105, 1)
        _RockPale ("A clean face, as light", Vector) = (0.6, 0.5, 0.44, 1)
        _RockSoft ("A soft bed, as light", Vector) = (0.36, 0.3, 0.265, 1)
        _RockSea ("The sea at it: now, lately, falling, its top", Vector) = (0, 0.5, 0, 5)
        _RockLamp ("A lamp by it: its place, how bright", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #define _MAIN_LIGHT_SHADOWS_CASCADE 1
        #define _SHADOWS_SOFT 1
        #define AIR_LOOKS
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../Air/Shaders/CloudShadow.hlsl"
        #include "../../Sea/Shaders/Underwater.hlsl"
        #include "../../Air/Shaders/Air.hlsl"
        #include "../../Land/Shaders/BrokenRock.hlsl"
        #include "RockLight.hlsl"

        CBUFFER_START(UnityPerMaterial)
        float4 _RockOld, _RockDark, _RockPale, _RockSoft, _RockSea, _RockLamp;
        CBUFFER_END

        float _SeaLevel, _SeaUnder;
        TEXTURE2D(_SeaSmall0); SAMPLER(sampler_SeaSmall0);
        #include "../../Sea/Shaders/UnderClear.hlsl"

        float3 WayOf(float4 way)
        {
            return normalize(way.xyz * 2.0 - 1.0);
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #pragma target 4.5

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 look : COLOR;
                float4 way : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 local : TEXCOORD2;
                half2 whiteOpen : TEXCOORD3;
                nointerpolation half2 toneKind : TEXCOORD4;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(WayOf(input.way));
                o.local = input.positionOS.xyz;
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                o.whiteOpen = input.look.ra;
                o.toneKind = input.look.gb;
                return o;
            }

            static const float LichenTo = 1.25, BarnacleTo = 1.0, MusselTo = 0.78, WeedTo = 0.3;

            struct Seen
            {
                half3 colour;
                float3 bump;
                float wet;
            };

            float3 Oblique(float3 p)
            {
                return float3(dot(p, float3(0.7071, 0.5, 0.5)), dot(p, float3(-0.7071, 0.5, 0.5)), dot(p, float3(0.0, -0.7071, 0.7071)));
            }

            Seen StoneSeen(float3 p, float above, float3 n, half white, half tone, bool soft, half open, float footprint)
            {
                Seen s;
                float broad = RockNoise(p / 4.7 + 3.0), patch = RockNoise(p / 1.3 + 9.0), grain = RockGrain(Oblique(p), footprint), upright = 1.0 - saturate(abs(n.y));
                half3 c = lerp(_RockOld.rgb, _RockPale.rgb, saturate(0.34 + 0.34 * broad + 0.3 * (tone - 0.5)));
                c = soft ? lerp(c, _RockSoft.rgb, 0.75) : c;
                c *= 0.8 + 0.4 * tone + 0.16 * patch;
                float runs = RockNoise(float3(p.x / 0.7, p.y / 7.0, p.z / 0.7)) + 0.5 * RockNoise(float3(p.x / 0.23, p.y / 3.1, p.z / 0.23) + 8.0) * RockSeen(0.23, footprint);
                c = lerp(c, _RockDark.rgb, 0.6 * saturate(0.05 + 0.95 * runs + 0.4 * broad) * upright);
                c *= 1.0 - 0.45 * RockCracks(p * 1.7, footprint * 1.7);
                float2 bends = float2(RockNoise(p / float3(19.0, 26.0, 19.0)), RockNoise(p / 6.5 + 4.0));
                RockMiddle middle = RockMiddleAt(p, n, bends, footprint);
                float fine = 0.0;
                [branch] if (footprint < 0.027) fine = RockFine(Oblique(p), footprint);
                float leant = p.y + 0.1 * p.x;
                float beds = RockNoise(float3(p.x / 9.0, leant / 0.34, p.z / 9.0)) * RockSeen(0.34, footprint);
                beds += 0.6 * RockNoise(float3(p.x / 5.0, leant / 0.11, p.z / 5.0) + 4.0) * RockSeen(0.11, footprint);
                c *= (1.0 + 0.4 * grain + 0.55 * fine) * (1.0 + 0.2 * beds * upright) * (1.0 - 0.4 * smoothstep(0.1, 0.55, -fine));
                c *= 1.0 + 0.2 * (middle.own - 0.5) + 0.2 * middle.lip + 0.22 * middle.chip;
                float crust = smoothstep(0.3, 0.62, RockNoise(p / 0.5 + 40.0) * 0.5 + 0.6 * RockNoise(p / 2.1 + 17.0) + 0.3 * grain) * smoothstep(1.7, 3.0, above) * saturate(0.3 + 0.9 * open);
                c = lerp(c, half3(0.42, 0.23, 0.045) * (0.9 + 0.4 * grain), 0.5 * crust * (1.0 - white));

                float ragged = 0.5 * patch + 0.45 * grain + 0.5 * broad;
                float perched = smoothstep(0.35, 0.75, n.y + 0.2 * patch);
                float trickles = RockNoise(float3(p.x / 0.42, p.y / 3.4, p.z / 0.42) + 30.0), threads = RockNoise(float3(p.x / 0.13, p.y / 1.9, p.z / 0.13) + 5.0);
                float drips = smoothstep(-0.05, 0.75, 0.55 * grain + 0.75 * trickles + 0.45 * threads * RockSeen(0.13, footprint) + 0.8 * white - 0.42);
                float limed = saturate(white * 1.8 + 0.35 * ragged - 0.05) * max(perched, drips * saturate(upright * 1.5) * 0.85) * step(0.004, white);
                c = lerp(c, half3(0.8, 0.79, 0.73) * (1.0 + 0.14 * grain - 0.12 * saturate(-patch)), 0.9 * smoothstep(0.08, 0.85, limed));

                float edge = 0.34 * broad + 0.22 * patch + 0.12 * grain;
                float lichen = (1.0 - smoothstep(LichenTo - 0.35, LichenTo + 0.25, above + 1.3 * edge)) * 0.86;
                c = lerp(c, half3(0.022, 0.022, 0.02) * (1.0 + grain), lichen);
                float barnacles = smoothstep(MusselTo - 0.25, MusselTo, above + edge) * (1.0 - smoothstep(BarnacleTo - 0.05, BarnacleTo + 0.2, above + edge));
                float grains = saturate(0.55 + 0.8 * RockNoise(p / 0.06) * RockSeen(0.06, footprint) + 0.9 * patch);
                c = lerp(c, half3(0.45, 0.42, 0.35) * (0.75 + 0.5 * grains), 0.8 * barnacles * grains);
                float mussels = 1.0 - smoothstep(MusselTo - 0.2, MusselTo + 0.06, above + edge);
                float shells = RockNoise(p / 0.085 + 13.0) * RockSeen(0.085, footprint);
                c = lerp(c, half3(0.014, 0.017, 0.03) * (1.0 + 0.9 * shells), 0.95 * mussels);
                float weed = 1.0 - smoothstep(WeedTo - 0.25, WeedTo + 0.2, above + edge + 0.35 * RockNoise(float3(p.x / 0.19, p.y / 0.9, p.z / 0.19)));
                c = lerp(c, lerp(half3(0.075, 0.062, 0.012), half3(0.03, 0.045, 0.01), saturate(0.5 + patch)) * (1.0 + 0.7 * grain), 0.92 * weed);

                float e = max(0.03, footprint * 0.7);
                float east = RockGrain(Oblique(p + float3(e, 0, 0)), footprint), over = RockGrain(Oblique(p + float3(0, e, 0)), footprint);
                float ahead = RockGrain(Oblique(p + float3(0, 0, e)), footprint);
                float3 rise = float3(east, over, ahead) - grain;
                s.bump = rise / e * 0.06 + middle.bump * (1.0 - 0.5 * weed);
                [branch] if (footprint < 0.027)
                {
                    float3 finer = float3(RockFine(Oblique(p + float3(0.007, 0, 0)), footprint), RockFine(Oblique(p + float3(0, 0.007, 0)), footprint),
                        RockFine(Oblique(p + float3(0, 0, 0.007)), footprint));
                    s.bump += (finer - fine) * 1.1;
                }
                s.colour = c * lerp(0.6, 1.05, open) * (1.0 - 0.5 * middle.shade) * (1.0 - 0.6 * middle.joint);
                s.wet = 0.55 * weed + 0.35 * mussels;
                return s;
            }

            float Run(float3 p, float footprint)
            {
                float threads = RockNoise(float3(p.x / 0.075, p.y / 1.7 + _EffectTime * EffectRate(1.1), p.z / 0.075));
                float fine = RockNoise(float3(p.x / 0.03, p.y / 0.9 + _EffectTime * EffectRate(1.7), p.z / 0.03) + 7.0), wide = RockNoise(p / 0.6 + 21.0);
                return smoothstep(0.28, 1.05, 0.7 * threads * RockSeen(0.075, footprint) + 0.4 * fine * RockSeen(0.03, footprint) + 0.6 * wide + 0.12);
            }

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                float3 p = input.positionWS, n = normalize(input.normalWS), view = _WorldSpaceCameraPos - p;
                float away = length(view), footprint = max(length(ddx(input.local)), length(ddy(input.local)));
                view /= away;
                half white = input.whiteOpen.x, open = input.whiteOpen.y, tone = input.toneKind.x, kind = input.toneKind.y;
                float above = p.y - _SeaLevel;
                bool leaf = kind > 0.9, own = kind > 0.72 && !leaf, wood = kind > 0.6 && !leaf && !own, hide = kind > 0.45 && kind <= 0.6, stone = kind < 0.45;
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                float2 gets = RockLight(p.xz, light.direction.y);
                float sunHere = gets.x * light.shadowAttenuation, through = 0.0;
                Seen s;
                s.bump = 0.0;
                s.wet = 0.0;
                [branch] if (stone)
                {
                    s = StoneSeen(input.local, above, n, white, tone, kind > 0.2, open, footprint);
                    float ragged = 0.2 * RockNoise(input.local / 0.5 + 3.0) + 0.1 * RockNoise(input.local / float3(0.11, 0.3, 0.11) + 9.0) * RockSeen(0.11, footprint);
                    float soaked = 1.0 - smoothstep(0.0, 0.05 + footprint, above + ragged - 0.12 - _RockSea.y);
                    float runs = soaked * smoothstep(-0.1, 0.12, above - _RockSea.x) * saturate(_RockSea.z) * Run(input.local, footprint);
                    s.colour = lerp(s.colour * (1.0 - 0.42 * soaked), half3(0.62, 0.68, 0.72), 0.6 * runs * smoothstep(0.55, 0.95, 1.0 - abs(n.y)));
                    s.wet = max(s.wet, soaked);
                }
                else if (hide)
                {
                    float mottle = RockNoise(input.local / 0.11 + tone * 19.0) + 0.6 * RockNoise(input.local / 0.05);
                    half3 fur = lerp(lerp(half3(0.05, 0.045, 0.04), half3(0.17, 0.15, 0.125), tone), half3(0.42, 0.37, 0.29), white);
                    s.colour = fur * (1.0 + 0.28 * mottle * RockSeen(0.11, footprint)) * lerp(0.6, 1.0, open);
                    s.wet = 0.9;
                }
                else if (wood)
                {
                    float strands = RockNoise(float3(input.local.x / 0.05, input.local.y / 1.1, input.local.z / 0.05)) * RockSeen(0.05, footprint);
                    s.colour = lerp(half3(0.12, 0.1, 0.075), half3(0.32, 0.29, 0.24), tone) * (1.0 + 0.3 * strands) * lerp(0.6, 1.0, open);
                    s.wet = 0.55;
                }
                else if (own)
                {
                    s.colour = half3(white, tone, open) * half3(white, tone, open) * (1.0 + 0.16 * RockNoise(input.local / 0.03) * RockSeen(0.03, footprint));
                    open = 0.9;
                }
                else
                {
                    s.colour = lerp(half3(0.045, 0.075, 0.022), half3(0.13, 0.15, 0.06), tone) * lerp(0.4, 1.1, open);
                    through = 0.5;
                    n = dot(n, view) < 0.0 ? normalize(n + 0.4 * view) : n;
                }
                float3 bent = normalize(n - (s.bump - n * dot(s.bump, n)));
                float facing = saturate(dot(bent, light.direction)), over = saturate(dot(bent, -light.direction)) * through;
                half3 sky = SampleSH(bent) * gets.y, lit = light.color * ((facing + over) * sunHere) + sky * lerp(0.45, 1.0, open) * saturate(0.8 + 0.25 * n.y);
                lit += light.color * (0.07 * saturate(0.4 - n.y) * saturate(light.direction.y) * gets.x);
                float3 toLamp = _RockLamp.xyz - p;
                float lampOff = max(dot(toLamp, toLamp), 0.02);
                lit += half3(1.0, 0.55, 0.22) * (_RockLamp.w * saturate(0.25 + 0.75 * dot(bent, toLamp) / sqrt(lampOff)) / (0.25 + lampOff));
                lit += half3(1.0, 0.62, 0.26) * (own ? 7.0 * _RockLamp.w * saturate(1.0 - lampOff / 0.032) : 0.0);
                float graze = pow(1.0 - saturate(dot(bent, view)), 4.0), gleam = pow(saturate(dot(bent, normalize(light.direction + view))), 60.0) * sunHere * 0.5;
                float rim = pow(1.0 - saturate(abs(dot(n, view))), hide || wood ? 2.2 : 3.5) * (stone ? 0.1 * s.wet : hide ? 0.85 : wood ? 0.7 : 0.0) * saturate(0.55 + 0.6 * n.y);
                half3 behind = HazeToward(-view * 4000.0);
                half3 colour = s.colour * lit + (light.color * gleam + SampleSH(reflect(-view, bent)) * gets.y * (0.03 + (stone ? 0.13 : 0.3) * graze)) * s.wet * open + behind * rim;
                bool drowned = _SeaUnder > 0.5;
                [branch] if (drowned && _UnderClear.x > 0.0)
                {
                    drowned = UnderHere(p);
                    [branch] if (drowned) return half4(UnderSeen(UnderLitThing(s.colour, p, bent, sunHere, footprint), p), 1.0);
                }
                [branch] if (drowned) return half4(lerp(UnderWater(-view, _EffectTime), colour, AirSeenAt(p)), 1.0);
                return half4(Aired(DulledFar(colour, p, 0.0), p), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 way : TEXCOORD0;
            };

            float4 Vert(Attributes input) : SV_POSITION
            {
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz), normalWS = TransformObjectToWorldNormal(WayOf(input.way));
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 toLight = normalize(_LightPosition - positionWS);
                #else
                float3 toLight = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, toLight)));
            }

            half4 Frag(float4 positionCS : SV_POSITION) : SV_Target
            {
                return 0;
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

            float4 Vert(float4 positionOS : POSITION) : SV_POSITION
            {
                return TransformWorldToHClip(WorldBent(TransformObjectToWorld(positionOS.xyz)));
            }

            half4 Frag(float4 positionCS : SV_POSITION) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 way : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionCS = TransformWorldToHClip(WorldBent(TransformObjectToWorld(input.positionOS.xyz)));
                o.normalWS = TransformObjectToWorldNormal(WayOf(input.way));
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                return half4(normalize(input.normalWS), 0.0);
            }
            ENDHLSL
        }
    }
}
