// A tall thin fall in a gorge (#203, GorgeWater.cs): every thread of it is known by the moment it left the lip, so it stretches as it speeds up and
// tears into falling clumps with thin tails, ragged at its edges, the dark rock seen between; lit by the sky from above, grey in its own shade,
// bright where the sun reaches it and with the sun behind it, and hazed with distance.
Shader "Boat/Gorge Falls"
{
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ AIR_LOOKS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 color : COLOR; float2 uv : TEXCOORD0; float4 more : TEXCOORD1; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float4 more : TEXCOORD1; float3 world : TEXCOORD2; };

            float _FallsClock;
            float4 _SunDirection;

            float Hash(float2 p) { p = frac(p * float2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.y); }

            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1.0), f.x), f.y);
            }

            float Clumps(float2 p)
            {
                float col = floor(p.x), u = frac(p.x) - 0.5, v = p.y + Hash(float2(col, 3.7)) * 9.0, row = floor(v), head = frac(v);
                float own = Hash(float2(col, row));
                float body = smoothstep(0.0, 0.3, head) * exp(-head * lerp(3.2, 1.4, own));
                float wide = lerp(0.42, 0.12, head) * (0.7 + 0.6 * own);
                return body * smoothstep(wide, wide * 0.25, abs(u + (own - 0.5) * 0.35)) * (0.5 + 0.8 * own);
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

            float Thick(float2 q, float fallen, float salt, float seen)
            {
                float left = q.y, x = q.x + 0.35 * (Noise(float2(left * 1.1, salt)) - 0.5) * fallen;
                float ribs = Noise(float2(x * 4.5 + salt, left * 0.6)) * 0.5 + Noise(float2(x * 11.0, left * 1.9 + salt)) * 0.3 + Noise(float2(x * 27.0, left * 6.0)) * 0.2 * seen;
                float clumps = Clumps(float2(x * 1.9 + salt, left * 2.6)) + 0.8 * Clumps(float2(x * 3.7 + 5.0 + salt, left * 3.7)) + 0.5 * Clumps(float2(x * 7.9 + 11.0, left * 6.0)) * seen;
                float grit = Noise(float2(x * 60.0, left * 46.0)) * seen;
                return lerp(ribs * 1.25, 0.5 * ribs * ribs + 0.62 * clumps * (0.85 + 0.3 * grit) * (0.55 + 0.9 * Noise(float2(x * 0.8 + salt, left * 1.7))), smoothstep(0.02, 0.42, fallen));
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float far = length(i.world - _WorldSpaceCameraPos);
                float3 view = (i.world - _WorldSpaceCameraPos) / max(far, 1e-3), sun = normalize(_SunDirection.xyz);
                float fallen = i.more.x, side = abs(i.more.y), salt = i.more.w * 17.0;
                float2 q = float2(i.uv.x, _FallsClock - i.more.z);
                float seen = saturate(1.5 - fwidth(i.uv.x) * 14.0);
                float t = Thick(q, fallen, salt, seen), beside = Thick(q + float2(0.09, 0.012), fallen, salt, seen);
                float edge = 1.0 - smoothstep(0.1, 0.95, side + 0.7 * (Noise(float2(i.uv.x * 2.0 + 7.0, q.y * 1.7)) - 0.5));
                float reach = lerp(0.95, 0.3 + 0.75 * Noise(float2(i.uv.x > 0.0 ? 3.0 : 41.0, q.y * 5.0 + salt)) * (0.45 + 0.9 * Noise(float2(i.uv.x > 0.0 ? 9.0 : 57.0, q.y *
                    14.0 + salt))), smoothstep(0.03, 0.3, fallen));
                float core = 1.0 - smoothstep(reach * 0.25, reach, side);
                float surge = 0.35 + 1.3 * Noise(float2(i.uv.x * 0.9 + salt, q.y * 3.1)) * (0.5 + Noise(float2(i.uv.x * 0.4, q.y * 1.3 + salt)));
                float body = t * core * lerp(1.1, surge * 1.25, smoothstep(0.05, 0.3, fallen)) + 0.05 * edge * t;
                float mean = lerp(0.6, 0.3, fallen) * edge * core;
                body = lerp(mean, body, saturate(1.3 - fwidth(i.uv.x) * 3.0));
                float a = 1.0 - exp(-max(body, 0.0) * lerp(3.4, 1.9, fallen));
                float shade = saturate(0.5 + (t - beside) * 2.2);
                half3 sky = SampleSH(half3(0, 1, 0)), level = SampleSH(half3(-view.x, 0.2, -view.z));
                float through = pow(saturate(dot(view, sun)), 8.0);
                half3 sunny = _MainLightColor.rgb * GetMainLight(TransformWorldToShadowCoord(i.world)).shadowAttenuation;
                half3 lit = level * 0.5 + sky * (0.28 + 0.34 * shade) + sunny * (0.1 + 0.22 * shade + 0.9 * through);
                half3 c = lerp(half3(0.42, 0.5, 0.52), half3(0.8, 0.84, 0.85), saturate(body * 1.1)) * lit;
                a *= smoothstep(0.0, 0.02, fallen + 0.012) * 0.96 * (1.0 - smoothstep(0.93, 1.0, fallen + 0.05 * (Noise(float2(i.uv.x * 3.0, q.y * 6.0)) - 0.5)));
                return half4(AiredBy(c, far), saturate(a));
            }
            ENDHLSL
        }
    }
}
