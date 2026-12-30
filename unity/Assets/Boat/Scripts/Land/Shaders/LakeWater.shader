// The face of a planted isle's lake (#1770, LakeSheet.cs), a finger over the river's own sheet: clear over the shallows so that their ground shows,
// green over the shelf and deep blue in the middle; mirroring the sky more the lower one looks, dulled in streaks where a breath of wind runs over it.
Shader "Boat/Lake Water"
{
    SubShader
    {
        Tags { "Queue" = "Transparent-9" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Offset -1, -12
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #define AIR_LOOKS
            #define _MAIN_LIGHT_SHADOWS_CASCADE 1
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #define PEAK_CLOUD
            #include "../../Air/Shaders/Air.hlsl"

            struct Attributes { float4 positionOS : POSITION; float4 water : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 world : TEXCOORD0; float4 water : TEXCOORD1; float2 place : TEXCOORD2; };

            float _RiverClock;
            float4 _SunDirection;

            float Hash(float2 p) { p = frac(p * float2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.y); }

            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1.0), f.x), f.y);
            }

            float Ripples(float2 q)
            {
                float t = _RiverClock;
                return Noise(q * float2(0.8, 1.5) + float2(0.31, 0.12) * t) * 0.5 + Noise(q * float2(2.3, 3.4) - float2(0.21, 0.37) * t) * 0.3 + Noise(q * 6.1 + float2(0.7, -0.5) * t) * 0.2;
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(WorldBent(o.world));
                o.water = v.water;
                o.place = v.positionOS.xz;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 off = i.world - _WorldSpaceCameraPos, view = normalize(off);
                float2 q = i.place;
                float footprint = length(fwidth(q)), fine = saturate(1.3 - footprint * 1.4), deep = i.water.x, open = i.water.y;
                float breath = smoothstep(0.42, 0.68, Noise(q * float2(0.021, 0.055) + _RiverClock * float2(0.013, 0.006)) * 0.7 + Noise(q * float2(0.06, 0.19) + 7.0) * 0.3) * open;
                float2 e = float2(0.07 + footprint * 0.5, 0.0);
                float h = Ripples(q);
                float2 lean = float2(Ripples(q + e.xy) - h, Ripples(q + e.yx) - h) / e.x * lerp(0.018, 0.075, breath) * fine;
                float3 n = normalize(float3(-lean.x, 1.0, -lean.y)), sun = normalize(_SunDirection.xyz);
                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float lit = light.shadowAttenuation, down = max(-view.y, 0.16);
                half3 sky = SampleSH(half3(0, 1, 0)), day = sky + light.color * lit * 0.55;

                float through = max(deep, 0.0) * (0.75 + 0.45 / down), hides = 1.0 - exp(-through * 0.95);
                half3 shelf = half3(0.026, 0.062, 0.044), middle = half3(0.006, 0.038, 0.062);
                half3 body = lerp(shelf, middle, smoothstep(0.35, 1.7, deep)) * day;

                float3 bounced = reflect(view, n);
                bounced.y = max(abs(bounced.y), 0.02);
                bounced = normalize(bounced);
                half3 above = SampleSH(bounced);
                float grey = dot(above, half3(0.3, 0.59, 0.11));
                half3 mirrored = max(lerp(grey.xxx, above, 1.3), 0.0) * lerp(1.15, 0.95, breath);
                float glance = lerp(0.03, 1.0, pow(1.0 - saturate(dot(-view, n)), lerp(4.2, 3.4, breath)));
                float low = smoothstep(0.02, 0.2, bounced.y + 0.08 * (h - 0.5) + 0.15 * open);
                mirrored = lerp(half3(0.035, 0.05, 0.022) * day, mirrored, low);
                float gleam = pow(saturate(dot(bounced, sun)), lerp(900.0, 220.0, breath)) * lit * 2.0;

                float edge = smoothstep(0.0, 0.1, deep), f = saturate(glance) * edge;
                float a = 1.0 - (1.0 - hides) * (1.0 - f);
                half3 c = body * hides * (1.0 - f) + mirrored * f + light.color * gleam * edge;
                a *= edge;
                c *= edge;
                half3 cloud = (half3)PeakClouded(0.0, i.world), clear = (half3)PeakClouded(1.0, i.world) - cloud;
                return half4((half3)AiredByAt(cloud + clear * clear * c / max(a, 1e-3), i.world), a);
            }
            ENDHLSL
        }
    }
}
