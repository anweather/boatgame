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
            #pragma multi_compile_fragment _ LOW_HAZE
            #define AIR_LOOKS
            #pragma multi_compile_fragment _ GREAT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"
            #include "../../Air/Shaders/CloudShadow.hlsl"
            #include "../../Air/Shaders/GreatShadow.hlsl"
            #include "../../Sea/Shaders/Underwater.hlsl"

            float _SeaLevel, _SeaUnder;
            TEXTURE2D(_SeaSmall0); SAMPLER(sampler_SeaSmall0);
            TEXTURE2D(_SeaSmall1);
            #include "../../Sea/Shaders/UnderClear.hlsl"
            float _ReefAsInLife, _ReefShown;
            float4 _UnderSurge[3];
            static const float SurgeLeans = 1.0, SurgeMost = 0.42, FlutterKept = 0.3;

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
                float2 sways : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 p = input.positionOS.xyz;
                float t = _EffectTime;
                float along = sin(t * EffectTurns(1.1) + input.uv.y + p.x * 0.35) + 0.4 * sin(t * EffectTurns(2.3) + input.uv.y * 1.7);
                float across = 0.5 * sin(t * EffectTurns(0.7) + input.uv.y * 2.1 + p.z * 0.3);
                [branch] if (_SeaUnder > 0.5 && _UnderClear.x > 0.0)
                {
                    float2 off = TransformObjectToWorld(p).xz - _WorldSpaceCameraPos.xz, surge = 0.0;
                    [unroll] for (int k = 0; k < 3; k++) surge += normalize(_UnderSurge[k].xy + 1e-6) * (_UnderSurge[k].w * cos(dot(_UnderSurge[k].xy, off) + _UnderSurge[k].z));
                    float2 leans = surge * SurgeLeans * input.uv.x;
                    leans *= SurgeMost / (SurgeMost + length(leans));
                    p.xz += leans;
                    p.y -= dot(leans, leans) * 0.6;
                    along *= FlutterKept;
                    across *= FlutterKept;
                }
                p.x += along * input.uv.x * 0.22;
                p.z += across * input.uv.x * 0.22;
                o.positionWS = TransformObjectToWorld(p);
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.color = input.color;
                o.sways = float2(saturate(input.uv.x * 8.0), input.uv.y);
                return o;
            }

            half3 CoralGrain(half3 color, float3 p, float pixel)
            {
                float broad = sin(p.x * 11.0 + 2.0 * sin(p.z * 7.3 + p.y * 5.0)) * sin(p.z * 12.7 + 2.0 * sin(p.x * 6.1));
                float fine = sin(p.x * 83.0 + sin(p.z * 31.0) * 2.0) * sin(p.z * 79.0 + sin(p.x * 37.0) * 2.0) * saturate(1.5 - pixel * 90.0);
                return color * (1.0 + 0.16 * broad * saturate(1.5 - pixel * 12.0) + 0.24 * fine);
            }

            static const float SkinSeenFrom = 9.0, SkinSeenGone = 3.0, SkinDeep = 0.011, HolesMany = 0.3, FoldedSkin = 6.5, SkinBlurs = 30.0, BakedShade = 3.0, UndersideFrom = 0.05,
                UndersideWhole = -0.6;

            #if defined(AIR_LOOKS)
            float Knobs(float3 p)
            {
                float3 corner = floor(p - 0.5);
                float high = 0.0;
                [unroll] for (int k = 0; k < 8; k++)
                {
                    float3 at = corner + float3(k & 1, (k >> 1) & 1, (k >> 2) & 1), q = frac(at * float3(0.1031, 0.1030, 0.0973));
                    q += dot(q, q.yzx + 33.33);
                    q = frac((q.xxy + q.yzz) * q.zyx);
                    float3 off = at + 0.2 + 0.6 * q - p;
                    float near = saturate(1.0 - 2.04 * dot(off, off));
                    high += near * near * (q.x < HolesMany ? -1.3 : 0.6 + 0.6 * q.y);
                }
                return high;
            }

            float Folds(float3 p)
            {
                p += 0.9 * sin(p.yzx * 0.37 + 1.3);
                float3 s = sin(p), c = cos(p.yzx);
                return 0.5 + 0.5 * clamp(1.5 * dot(s, c), -1.0, 1.0);
            }

            float Skin(float3 p, float kind)
            {
                if (kind > FoldedSkin) return 0.7 * Folds(p * 88.0);
                return kind > 0.01 ? 0.35 * Knobs(p * 31.0) : Knobs(p * 13.0);
            }
            #endif

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                clip(_ReefShown - InterleavedGradientNoise(floor(input.positionCS.xy), 0) - 0.0001);
                float3 p = input.positionWS;
                float3 n = normalize(input.normalWS) * (front ? 1.0 : -1.0);
                bool under = _SeaUnder > 0.5;
                [branch] if (_ReefAsInLife > 0.0) input.color.rgb = CoralGrain(input.color.rgb, p, fwidth(p.x) + fwidth(p.z));
                [branch] if (under && _UnderClear.x > 0.0)
                {
                    under = UnderHere(p);
                    #if defined(AIR_LOOKS)
                    float3 dx = ddx(p), dy = ddy(p);
                    float pixel = length(dx) + length(dy), skin = _ReefAsInLife * (1.0 - input.sways.x) * smoothstep(SkinSeenFrom, SkinSeenGone,
                        length(p - _WorldSpaceCameraPos)) * saturate(1.6 - pixel * SkinBlurs);
                    [branch] if (under)
                    {
                        [branch] if (skin > 0.0)
                        {
                            float high = Skin(p, input.sways.y);
                            float3 aside = normalize(cross(n, abs(n.y) < 0.9 ? float3(0.0, 1.0, 0.0) : float3(1.0, 0.0, 0.0))), other = cross(n, aside);
                            const float step = 0.006;
                            float2 leans = float2(Skin(p + aside * step, input.sways.y), Skin(p + other * step, input.sways.y)) - high;
                            n = normalize(n - (aside * leans.x + other * leans.y) * (SkinDeep / step * skin));
                            input.color.rgb *= lerp(1.0, 0.68 + 0.6 * saturate(high + 0.15), skin);
                        }
                        float down = smoothstep(UndersideFrom, UndersideWhole, n.y) * _ReefAsInLife;
                        input.color.rgb *= lerp(1.0, BakedShade, down);
                        half3 lit = UnderLitThing(input.color.rgb, p, n, lerp(0.35, 1.0, smoothstep(-0.7, 0.25, n.y)), fwidth(p.x) + fwidth(p.z));
                        [branch] if (_ReefAsInLife > 0.0) lit += UnderOffTheSand(input.color.rgb, p, saturate(0.5 - 0.5 * n.y));
                        return half4(UnderSeen(lit, p), 1.0);
                    }
                    #else
                    [branch] if (under) return half4(UnderSeen(UnderLitThing(input.color.rgb, p, n, lerp(0.35, 1.0, smoothstep(-0.7, 0.25, n.y)), fwidth(p.x) + fwidth(p.z)), p), 1.0);
                    #endif
                }
                Light light = GetMainLight();
                float sunHere = CloudShadow(p.xz) * GreatShadow(p);
                float deep = _SeaLevel - p.y;
                if (under && deep > 0.0)
                {
                    float squeeze = SAMPLE_TEXTURE2D(_SeaSmall0, sampler_SeaSmall0, p.xz / 37.0).a + SAMPLE_TEXTURE2D(_SeaSmall1, sampler_SeaSmall0, p.xz / 7.3).a;
                    float gathered = clamp(1.0 + squeeze * 0.4 * saturate(deep / 0.7) * exp(-deep / 6.0), 0.75, 1.6);
                    sunHere *= gathered * gathered * 1.2;
                }
                half3 lit = light.color * ((saturate(dot(n, light.direction)) * lerp(0.55, 0.85, _ReefAsInLife) + lerp(0.3, 0.05, _ReefAsInLife)) * sunHere) + SampleSH(n) * lerp(1.1,
                    0.9, _ReefAsInLife);
                lit *= lerp(0.16, 1.0, smoothstep(-0.7, 0.25, n.y));
                half3 color = input.color.rgb * lit;
                if (under)
                    return half4(lerp(UnderWater(normalize(p - _WorldSpaceCameraPos), _EffectTime), color, AirSeenAt(p)), 1.0);
                return half4(Aired(color, p), 1.0);
            }
            ENDHLSL
        }
    }
}
