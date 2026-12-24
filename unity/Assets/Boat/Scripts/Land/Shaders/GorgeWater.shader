// A gorge's running and standing water (#203, GorgeWater.cs): clear and brown over its gravel where it is shallow, green to black where it is deep, mirroring the strip of sky and
// the dark walls, rippled down its course on the world's clock, white where it drops and where the falls strike; lit by the sky and the sun as they are now and hazed with
// distance.
Shader "Boat/Gorge Water"
{
    SubShader
    {
        Tags { "Queue" = "Transparent-10" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ AIR_LOOKS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 color : COLOR; float2 uv : TEXCOORD0; float4 more : TEXCOORD1; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float4 more : TEXCOORD1; float3 world : TEXCOORD2; };

            float _FallsClock;
            float4 _FallsFoot, _SunDirection;

            float Hash(float2 p) { p = frac(p * float2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.y); }

            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1.0), f.x), f.y);
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(WorldBent(o.world));
                o.uv = v.uv;
                o.more = v.more;
                return o;
            }

            float Height(float2 q, float still, float rough)
            {
                float t = _FallsClock;
                float run = Noise(float2(q.x * 1.3, q.y * 0.55 - t * 0.9)) * 0.6 + Noise(float2(q.x * 3.4 + 7.0, q.y * 1.7 - t * 2.2)) * 0.3 + Noise(float2(q.x * 8.0, q.y * 5.0 - t * 4.0)) * 0.1;
                float lap = Noise(q * 0.8 + t * 0.21) * 0.5 + Noise(q * 2.1 - t * 0.33) * 0.3 + Noise(q * 5.0 + t * 0.7) * 0.2;
                return lerp(run, lap, still) * rough;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float far = length(i.world - _WorldSpaceCameraPos);
                float3 view = (i.world - _WorldSpaceCameraPos) / max(far, 1e-3), sun = normalize(_SunDirection.xyz);
                float drop = i.more.x, deep = i.more.y, still = i.more.z;
                float2 off = i.world.xz - _FallsFoot.xy;
                float from = length(off), churn = exp(-from * from / 11.0);
                float footprint = length(fwidth(i.uv)), fine = saturate(1.4 - footprint * 5.0);
                float rough = lerp(0.1, 0.035, still) + 0.22 * churn + 0.25 * drop + 0.05 * exp(-from / 5.0);
                float2 e = float2(0.05, 0.0), q = i.uv;
                float h = Height(q, still, rough);
                float2 slope = float2(Height(q + e.xy, still, rough) - h, Height(q + e.yx, still, rough) - h) / e.x * fine;
                float3 n = normalize(float3(-slope.x, 1.0, -slope.y));
                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float lit = light.shadowAttenuation;
                half3 sky = SampleSH(half3(0, 1, 0));
                float through = max(deep, 0.0) / max(-view.y, 0.25);
                half3 body = lerp(half3(0.05, 0.075, 0.045), half3(0.008, 0.022, 0.018), saturate(deep / 3.0)) * (sky + light.color * lit * 0.5);
                float hides = 1.0 - exp(-through * 0.5);
                float3 bounced = reflect(view, n);
                bounced.y = abs(bounced.y);
                float fresnel = 0.02 + 0.98 * pow(1.0 - saturate(dot(-view, n)), 5.0);
                float seesSky = smoothstep(0.35, 0.85, bounced.y);
                half3 mirrored = lerp(half3(0.035, 0.04, 0.03) * (sky + 0.1), SampleSH(bounced) * 0.85, seesSky);
                float gleam = pow(saturate(dot(bounced, sun)), 220.0) * lit * 3.0;

                float t = _FallsClock;
                float ropes = Noise(float2(q.x * 3.1, q.y * 0.9 - t * 2.6)) * 0.6 + Noise(float2(q.x * 9.0 + 3.0, q.y * 2.6 - t * 5.0)) * 0.4;
                float bubbles = Noise(q * 5.0 + float2(0.0, -t * 2.0)) * 0.6 + Noise(q * 11.0 + float2(t, -t * 3.0)) * 0.4;
                float crests = Noise(float2(q.x * 1.7 + 0.4 * Noise(q * 0.9), q.y * 1.1 - t * 0.8)) * 0.5 + Noise(float2(q.x * 4.3, q.y * 2.9 - t * 1.9)) * 0.3
                    + Noise(float2(q.x * 11.0, q.y * 7.0 - t * 3.7)) * 0.2;
                float torn = smoothstep(0.62 - 0.14 * drop, 0.95 - 0.12 * drop, lerp(0.5 + 0.12 * drop, crests, saturate(1.5 - footprint * 4.0)) + 0.12 * ropes) * saturate(drop * 2.5) * 0.75;
                float boil = Noise(off * 1.4 + t * 0.9) * 0.6 + Noise(off * 3.7 - t * 1.7) * 0.4;
                float white = saturate(torn + smoothstep(0.75, 0.25, 1.0 - churn - 0.35 * (boil - 0.5)) + 0.55 * exp(-from / 4.5) * smoothstep(0.5, 0.75, boil));
                float drift = smoothstep(0.52, 0.86, Noise(q * float2(1.1, 0.7) + float2(0.0, -t * 0.25)) * 0.7 + Noise(q * 4.0 - t * 0.2) * 0.3) * exp(-from / 11.0) * 0.6;
                float rim = smoothstep(0.1, 0.0, deep) * smoothstep(0.45, 0.7, Noise(q * 5.0 - float2(0.0, t * 0.8))) * lerp(0.35, 0.1, still);
                white = saturate(white + drift + rim) * lerp(0.6, 0.38 + 0.44 * bubbles, saturate(1.4 - footprint * 6.0));
                half3 foam = half3(0.86, 0.9, 0.9) * (sky * 0.95 + light.color * lit * 0.6);

                foam *= 0.82;
                float a = saturate(lerp(hides, 1.0, saturate(fresnel)));
                half3 c = lerp(body * hides, mirrored, saturate(fresnel)) / max(a, 1e-3) + light.color * gleam;
                c = lerp(c, foam, white);
                a = lerp(a, 1.0, white * 0.95) * smoothstep(-0.03, 0.05, deep);
                return half4(AiredBy(c, far), a);
            }
            ENDHLSL
        }
    }
}
