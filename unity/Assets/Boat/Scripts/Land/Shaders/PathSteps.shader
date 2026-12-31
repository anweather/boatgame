// What the steps in a path are made of (704, StepsShapes): slabs of the island's own stone, timbers, logs and drift wood, roots,
// pegs and the leaves that lie on them, told apart by a number at each corner. Dark where feet and rain keep them, earth rubbed
// into the tread and splashed on the front, moss at the ends where nobody steps, split along the grain. Lit by sun and sky.
Shader "Boat/Path Steps"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Back

        HLSLINCLUDE
        #define _MAIN_LIGHT_SHADOWS_CASCADE 1
        #define _SHADOWS_SOFT 1
        #define AIR_LOOKS
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../Air/Shaders/CloudShadow.hlsl"
        #define PEAK_CLOUD
        #include "../../Air/Shaders/Air.hlsl"

        struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 tint : TEXCOORD0; float4 told : TEXCOORD1; float2 grain : TEXCOORD2; };
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE

            float4 _TroddenWet;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normal : NORMAL;
                float4 tint : TEXCOORD0;
                float4 told : TEXCOORD1;
                float3 world : TEXCOORD2;
                float3 place : TEXCOORD3;
                float2 grain : TEXCOORD4;
            };

            float Hash(float3 p) { p = frac(p * float3(0.1031, 0.1030, 0.0973)); p += dot(p, p.yzx + 33.33); return frac((p.x + p.y) * p.z); }

            float Noise(float3 p)
            {
                float3 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float4 low = float4(Hash(i), Hash(i + float3(1, 0, 0)), Hash(i + float3(0, 1, 0)), Hash(i + float3(1, 1, 0)));
                float4 high = float4(Hash(i + float3(0, 0, 1)), Hash(i + float3(1, 0, 1)), Hash(i + float3(0, 1, 1)), Hash(i + float3(1, 1, 1)));
                float4 mid = lerp(low, high, f.z);
                float2 across = lerp(mid.xz, mid.yw, f.x);
                return lerp(across.x, across.y, f.y);
            }

            float Seen(float3 p, float share)
            {
                float v = 0.5;
                [branch] if (share > 0.002) v = lerp(0.5, Noise(p), share);
                return v;
            }

            float3 Tipped(float3 n, float3 p, float by)
            {
                [branch] if (by > 0.002) n = normalize(n + (float3(Noise(p), Noise(p + 17.3), Noise(p + 41.9)) - 0.5) * by);
                return n;
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(WorldBent(o.world));
                o.normal = v.normalOS;
                o.tint = v.tint;
                o.told = v.told;
                o.place = v.positionOS.xyz;
                o.grain = v.grain;
                return o;
            }

            half3 Stone(half3 own, float tone, float3 p, float3 n, float broad, float grit, float middling, float fine, inout float3 bent)
            {
                float bed = p.y * 21.0 + 1.6 * broad + 0.12 * (p.x + p.z), upright = 1.0 - smoothstep(0.45, 0.8, abs(n.y));
                float parted = smoothstep(0.16, 0.0, abs(frac(bed) - 0.5)) * smoothstep(0.42, 0.62, Noise(p * float3(2.6, 6.0, 2.6) + 9.0));
                float pit = Seen(p * 57.0, fine), patchy = Noise(p * 1.7 + 23.0);
                half3 c = own * (0.62 + 0.62 * tone) * (0.62 + 0.42 * broad + 0.38 * grit) * lerp(1.0, 0.68 + 0.64 * pit, 0.75);
                c = lerp(c, half3(0.2, 0.125, 0.07) * (0.6 + 0.5 * grit), 0.28 * smoothstep(0.55, 0.8, patchy));
                float crust = smoothstep(0.62, 0.74, 0.6 * Noise(p * 5.3 + 2.0) + 0.4 * grit) * middling;
                c = lerp(c, half3(0.3, 0.3, 0.255) * (0.7 + 0.5 * grit), 0.3 * crust);
                bent = Tipped(bent, p * 15.0, 0.55 * middling);
                return c * (1.0 - 0.6 * parted * upright * middling);
            }

            half3 Wood(half3 own, float tone, float2 grain, float3 p, float broad, float grit,
                float middling, float fine, bool cut, inout float3 bent)
            {
                float3 along = float3(grain.x * 2.1, grain.y * 31.0, tone * 57.0);
                float lines = lerp(0.5, Noise(along) * 0.6 + Noise(along * float3(2.3, 2.7, 1.0) + 7.0) * 0.4, middling);
                float split = smoothstep(0.64, 0.76, Noise(float3(grain.x * 1.1, grain.y * 15.0, tone * 31.0 + 3.0))) * middling;
                half3 grey = dot(own, half3(0.34, 0.4, 0.26)) * half3(1.62, 1.46, 1.26);
                half3 c = lerp(own, grey, saturate(0.25 + 0.75 * broad)) * (0.9 + 0.75 * tone) * (0.5 + 1.0 * lines) * (0.8 + 0.4 * grit);
                c *= 1.0 - 0.72 * split;
                float rings = cut ? 0.5 + 0.5 * sin(length(p.xz * 0.7 + p.y) * 160.0) : 0.5;
                c *= cut ? lerp(1.0, 0.75 + 0.35 * rings, fine) : 1.0;
                bent = Tipped(bent, float3(grain.x * 3.0, grain.y * 40.0, tone * 57.0), 0.5 * middling);
                return c;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 n = normalize(i.normal), p = i.place, off = i.world - _WorldSpaceCameraPos, view = off / max(length(off), 1e-3);
                float kind = i.tint.w, footprint = length(fwidth(p)), fine = saturate(1.4 - footprint * 60.0), middling = saturate(1.4 - footprint * 12.0);
                n = kind > 0.9 && dot(n, view) > 0.0 ? -n : n;
                float broad = Noise(p * 3.1), grit = Seen(p * 27.0, middling), level = saturate(n.y);
                half3 c;
                float damp = 0.3, gloss = 0.0;
                if (kind > 0.9)
                {
                    float rib = smoothstep(0.1, 0.0, abs(i.grain.y)) * middling;
                    c = i.tint.rgb * lerp(half3(0.42, 0.4, 0.45), half3(1.35, 1.25, 1.0), i.told.x) * (0.8 + 0.4 * grit) * (1.0 - 0.3 * rib);
                    gloss = 0.12;
                }
                else
                {
                    bool stone = kind > 0.4 && kind < 0.6;
                    [branch] if (stone) c = Stone(i.tint.rgb, i.told.x, p, n, broad, grit, middling, fine, n);
                    else c = Wood(i.tint.rgb, i.told.x, i.grain, p, broad, grit, middling, fine, i.grain.x < -0.5 && kind < 0.4, n);
                    float trodden = saturate(0.62 * i.told.z + 0.5 * (Noise(p * 4.7 + 5.0) - 0.42)) * smoothstep(0.35, 0.8, level);
                    float rubbed = trodden + 0.42 * (1.0 - level) * smoothstep(0.35, 0.75, Noise(p * float3(3.0, 1.2, 3.0) + 31.0));
                    c = lerp(c, half3(0.092, 0.066, 0.044) * (0.6 + 0.6 * grit) * (0.8 + 0.4 * broad), saturate(rubbed) * 0.72);
                    float moss = smoothstep(0.22, 0.5, i.told.y * (0.55 + 0.8 * broad) + 0.16 * (grit - 0.5)) * lerp(0.35, 1.0, level) * i.told.w;
                    c = lerp(c, lerp(half3(0.022, 0.042, 0.01), half3(0.085, 0.125, 0.025), grit * grit + 0.35 * broad), 0.85 * moss);
                    damp = saturate(smoothstep(0.35, 0.72, Noise(p * 1.35 + 13.0)) + _TroddenWet.x) * i.told.w * (1.0 - 0.8 * moss);
                    c *= lerp(1.0, 0.58, damp);
                    gloss = 0.22 * damp * level * (0.5 + 0.7 * grit);
                }
                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float sun = saturate(dot(n, light.direction)) * light.shadowAttenuation * CloudShadow(i.world.xz);
                half3 lit = c * (light.color * sun + SampleSH(n) * saturate(0.55 + 0.45 * n.y));
                float3 half_ = normalize(light.direction - view);
                float glint = pow(saturate(dot(n, half_)), 40.0) * light.shadowAttenuation * 0.35;
                lit += gloss * (light.color * glint + SampleSH(reflect(view, n)) * (0.03 + 0.4 * pow(1.0 - saturate(dot(-view, n)), 5.0)));
                return half4(Aired(lit, i.world), 1.0);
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
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            float4 Vert(Attributes v) : SV_POSITION
            {
                float3 p = TransformObjectToWorld(v.positionOS.xyz), n = v.normalOS;
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 toLight = normalize(_LightPosition - p);
                #else
                float3 toLight = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, n, toLight)));
            }

            half4 Frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
