// A river's stones and drift wood (#1756, RiverThings.cs), told apart by a number at each corner: stones rolled smooth, flecked, dark and glossy where
// the water has wet them, pale where they dry, mossed on the top of the great ones in the steps, with lichen where no flood comes; wood grey and split
// along its grain, barked in places, black where it is wet and green above. Lit by the sun with its shadows and by the sky.
Shader "Boat/River Things"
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

        struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 tint : TEXCOORD0; float4 more : TEXCOORD1; };
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE

            struct Varyings { float4 positionCS : SV_POSITION; float3 normal : NORMAL; float4 tint : TEXCOORD0; float4 more : TEXCOORD1; float3 world : TEXCOORD2; float3 place : TEXCOORD3; };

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

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(WorldBent(o.world));
                o.normal = v.normalOS;
                o.tint = v.tint;
                o.more = v.more;
                o.place = v.positionOS.xyz;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 n = normalize(i.normal), p = i.place, off = i.world - _WorldSpaceCameraPos, view = off / max(length(off), 1e-3);
                float footprint = length(fwidth(p)), fine = saturate(1.4 - footprint * 60.0), middling = saturate(1.4 - footprint * 9.0);
                float over = i.more.x, broad = Noise(p * 2.7), grit = lerp(0.5, Noise(p * 23.0), middling);
                float wet = 1.0 - smoothstep(0.03, 0.12, over + 0.09 * (broad - 0.5) + 0.03 * (grit - 0.5));
                [branch] if (i.tint.w > 0.1 && i.tint.w < 0.5)
                {
                    float3 flat_ = cross(ddy(p), ddx(p));
                    flat_ *= dot(flat_, view) > 0.0 ? -1.0 : 1.0;
                    n = normalize(lerp(n, flat_ / max(length(flat_), 1e-6), 0.72));
                }
                half3 c;
                float gloss = 0.0;
                if (i.tint.w < 0.5)
                {
                    float fleck = lerp(0.5, Noise(p * 95.0), fine), vein = smoothstep(0.06, 0.0, abs(Noise(p * 1.9 + i.more.w * 40.0) - 0.5)) * step(0.6, i.more.y);
                    float great = saturate((i.more.z - 0.55) * 2.5);
                    c = i.tint.rgb * (0.68 + 0.34 * broad + 0.24 * (grit - 0.5)) * lerp(1.0, 0.72 + 0.56 * fleck, 0.55);
                    c = lerp(c, half3(0.5, 0.48, 0.44), 0.45 * vein * middling);
                    float dry = 1.0 - wet, moss = smoothstep(0.5, 0.78, broad * 0.5 + 0.35 * n.y + 0.25 * grit) * great * smoothstep(0.12, 0.45, over) * smoothstep(0.15, 0.6, n.y);
                    c = lerp(c, lerp(half3(0.05, 0.085, 0.018), half3(0.11, 0.15, 0.03), grit), 0.9 * moss);
                    float lichen = smoothstep(0.66, 0.72, Noise(p * 6.1 + 9.0)) * smoothstep(0.35, 0.8, over) * (1.0 - moss);
                    c = lerp(c, half3(0.42, 0.43, 0.36), 0.5 * lichen * middling);
                    c *= lerp(1.0, lerp(half3(0.42, 0.42, 0.40), half3(0.46, 0.45, 0.33), smoothstep(0.0, -0.3, over)), wet);
                    n = normalize(n + (float3(Noise(p * 23.0 + 0.7), Noise(p * 23.0 + 5.1), Noise(p * 23.0 + 9.7)) - 0.5) * (0.3 * middling * dry));
                    gloss = 0.5 * wet * smoothstep(-0.02, 0.01, over);
                }
                else
                {
                    float3 g = float3(i.tint.x * 26.0, i.tint.y * 1.9, i.tint.z * 31.0);
                    float grain = lerp(0.5, Noise(g) * 0.6 + Noise(g * float3(2.3, 2.9, 1.0) + 7.0) * 0.4, middling);
                    float split = smoothstep(0.66, 0.8, Noise(float3(i.tint.x * 13.0, i.tint.y * 0.8, i.tint.z * 17.0)));
                    float barked = smoothstep(0.5, 0.58, Noise(float3(i.tint.x * 2.2, i.tint.y * 0.55, i.tint.z * 9.0) + 3.0)) * step(0.09, i.more.w);
                    half3 bare = lerp(half3(0.25, 0.225, 0.19), half3(0.36, 0.335, 0.29), i.tint.z) * (0.6 + 0.75 * grain) * (1.0 - 0.6 * split * middling);
                    half3 bark = half3(0.105, 0.08, 0.055) * (0.5 + 1.0 * Noise(float3(i.tint.x * 15.0, i.tint.y * 4.0, 1.0)));
                    c = lerp(bare, bark, barked);
                    if (i.more.z > 1.5) c = half3(0.36, 0.27, 0.17) * (0.7 + 0.4 * grit);
                    float moss = smoothstep(0.52, 0.72, broad * 0.6 + 0.3 * n.y + 0.2 * grit) * smoothstep(0.2, 0.7, n.y) * smoothstep(0.05, 0.3, over) * step(0.14, i.more.w);
                    c = lerp(c, lerp(half3(0.045, 0.08, 0.018), half3(0.1, 0.14, 0.03), grit), 0.85 * moss);
                    c *= lerp(1.0, 0.4, wet);
                    gloss = 0.25 * wet * smoothstep(-0.02, 0.01, over);
                }
                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float sun = saturate(dot(n, light.direction)) * light.shadowAttenuation * CloudShadow(i.world.xz);
                float open = saturate(0.62 + 0.38 * n.y);
                half3 lit = c * (light.color * sun + SampleSH(n) * open);
                float3 half_ = normalize(light.direction - view);
                lit += gloss * (light.color * (pow(saturate(dot(n, half_)), 60.0) * light.shadowAttenuation * 0.9) + SampleSH(reflect(view, n)) *
                    (0.04 + 0.5 * pow(1.0 - saturate(dot(-view, n)), 5.0)));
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
