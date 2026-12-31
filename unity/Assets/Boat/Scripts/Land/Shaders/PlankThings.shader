// What a plank walk is made of (703, PlankShape and PlankStair): grey boards with their grain and nails, beams in square holes, rusted iron, stone hewn
// from the cliff in the cliff's own colour, laid rope, red cloth, green bronze, told apart by a number at each corner. The boards sink under whoever
// stands on them and the beams with them, by the numbers handed in each frame, and the cloths lie in the wind as it blows there.
Shader "Boat/Plank Things"
{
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
        #include "../../Light/Shaders/LowSun.hlsl"
        #define PEAK_CLOUD
        #include "../../Air/Shaders/Air.hlsl"

        float4 _PlankBeams[16], _PlankPressed[6], _PlankWind, _PlankRock, _PlankAt;

        struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 tint : TEXCOORD0; float4 more : TEXCOORD1; float4 sinks : TEXCOORD2; };

        float BeamAt(float b)
        {
            int i = (int)b, j = min(i + 1, 63);
            return lerp(_PlankBeams[i / 4][i % 4], _PlankBeams[j / 4][j % 4], b - i);
        }

        void Moved(inout float3 p, float3 n, float4 tint, float4 more, float4 sinks)
        {
            if (more.x < 4.5 || more.x > 5.5)
            {
                if (sinks.w > 0.0) p.y += BeamAt(sinks.z) * sinks.w;
                if (sinks.x > 0.5)
                    for (int k = 0; k < 6; k++)
                        if (abs(_PlankPressed[k].x - sinks.x) < 0.5) p.y += _PlankPressed[k].y * (0.25 + 3.0 * sinks.y * (1.0 - sinks.y));
            }
            if (more.x > 3.5 && more.x < 4.5)
            {
                float u = more.y, lift = _PlankWind.z * (0.55 + 0.45 * u), t = _PlankWind.w * (2.0 + 7.0 * _PlankWind.z) + tint.w * 17.0;
                float wave = sin(t - u * 6.0) * 0.06 + sin(t * 1.7 - u * 9.0) * 0.03;
                float3 gust = float3(_PlankWind.x, 0.0, _PlankWind.y);
                p.y += more.z * u * lift;
                p += gust * (more.z * u * sqrt(max(1.0 - (1.0 - lift) * (1.0 - lift), 0.0))) + (n * wave + gust * (wave * 0.4)) * (u * (0.25 + 2.2 * _PlankWind.z));
            }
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

            struct Varyings { float4 positionCS : SV_POSITION; float3 normal : NORMAL; float4 tint : TEXCOORD0; float4 more : TEXCOORD1; float3 world : TEXCOORD2; float size : TEXCOORD3; };

            float Hash(float2 p) { float3 q = frac(p.xyx * 0.1031); q += dot(q, q.yzx + 33.33); return frac((q.x + q.y) * q.z); }

            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1.0), f.x), f.y);
            }

            float Hash3(float3 p) { p = frac(p * 0.1031); p += dot(p, p.zyx + 31.32); return frac((p.x + p.y) * p.z); }

            float Noise3(float3 p)
            {
                float3 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float4 low = float4(Hash3(i), Hash3(i + float3(1, 0, 0)), Hash3(i + float3(0, 1, 0)), Hash3(i + float3(1, 1, 0)));
                float4 high = float4(Hash3(i + float3(0, 0, 1)), Hash3(i + float3(1, 0, 1)), Hash3(i + float3(0, 1, 1)), Hash3(i + float3(1, 1, 1)));
                float4 mid = lerp(low, high, f.z);
                float2 across = lerp(mid.xz, mid.yw, f.x);
                return lerp(across.x, across.y, f.y);
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.normal = v.normalOS;
                o.world = TransformObjectToWorld(v.positionOS.xyz);
                Moved(o.world, v.normalOS, v.tint, v.more, v.sinks);
                o.positionCS = TransformWorldToHClip(WorldBent(o.world));
                o.tint = v.tint;
                o.more = v.more;
                o.size = v.sinks.y;
                return o;
            }

            half3 Wood(float3 tint, float u, float w, float own, float3 p, float fine)
            {
                half3 c = tint * tint;
                if (w > 20.0)
                {
                    float2 q = float2(u, w - 40.0);
                    return c * (0.6 + 0.14 * sin(length(q) * 320.0 + 3.0 * Noise(q * 60.0)) * fine + 0.2 * Noise(q * 90.0));
                }
                float2 g = float2(u * 1.1 + own * 50.0, w * 34.0 + 1.6 * Noise(float2(u * 2.3 + own * 31.0, w * 7.0)));
                float grain = Noise(g) * 0.45 + Noise(g * float2(3.0, 2.7)) * 0.35 + Noise(g * float2(9.0, 6.0)) * 0.2, lines_ = smoothstep(0.32, 0.2, Noise(g * float2(0.6, 1.9) + 5.0));
                float2 k = float2(u * 1.3 + own * 9.0, w * 6.0), kn = frac(k) - 0.5;
                float knot = Hash(floor(k) + 3.0) > 0.86 ? smoothstep(0.32, 0.1, length(kn * float2(1.6, 0.9))) : 0.0;
                c *= lerp(1.1, 0.72 + 0.8 * grain, 0.4 + 0.6 * fine) * (1.0 - 0.38 * lines_ * fine) * (1.0 - 0.55 * knot * fine);
                c = lerp(c, half3(0.16, 0.17, 0.09), 0.4 * smoothstep(0.58, 0.8, Noise3(p * 4.0)));
                return c * (0.8 + 0.4 * Noise3(p * 1.3 + own * 9.0));
            }

            half3 Hewn(float own, float3 p, float worn, inout float3 n)
            {
                half3 c = _PlankRock.rgb * (0.55 + 0.4 * Noise3(p * 3.0) + 0.4 * Noise3(p * 13.0) + 0.25 * Noise3(p * 41.0)) * (0.75 + 0.5 * own);
                c = lerp(c, c * half3(1.42, 1.34, 1.18), worn);
                c *= 0.82 + 0.36 * Noise(float2(dot(p.xz, float2(7.0, 5.0)) + p.y * 9.0, p.y * 41.0 - dot(p.xz, float2(17.0, -23.0))));
                n = normalize(n + 0.3 * (float3(Noise3(p * 9.0), Noise3(p * 9.0 + 5.0), Noise3(p * 9.0 + 9.0)) - 0.5));
                return lerp(c, half3(0.09, 0.09, 0.035), (1.0 - worn) * 0.4 * smoothstep(0.6, 0.8, Noise3(p * 2.0)));
            }

            half4 Frag(Varyings i, bool front : SV_IsFrontFace) : SV_Target
            {
                float3 n = normalize(i.normal), p = i.world - _PlankAt.xyz, view = normalize(_WorldSpaceCameraPos - i.world);
                float u = i.more.y, w = i.more.z, own = i.tint.w, fine = saturate(1.3 - length(fwidth(p)) / 0.012), gloss = 0.03, sharp = 20.0, open = 0.68 + 0.32 * n.y;
                int kind = (int)(i.more.x + 0.5);
                half3 c;
                if (kind == 4 && dot(n, view) < 0.0) n = -n;
                if (kind == 0) c = Wood(i.tint.rgb, u, w, own, p, fine);
                else if (kind == 1)
                {
                    c = lerp(i.tint.rgb * 0.75, half3(0.2, 0.075, 0.025), Noise3(p * 60.0) * 0.6);
                    c = lerp(c, half3(0.11, 0.11, 0.11), smoothstep(0.62, 0.8, Noise3(p * 23.0)));
                    gloss = 0.2;
                    sharp = 40.0;
                }
                else if (kind == 2) c = Hewn(own, p, step(0.7, n.y), n);
                else if (kind == 7) c = Hewn(i.tint.r, p, i.tint.b * step(0.6, n.y), n);
                else if (kind == 3) c = i.tint.rgb * i.tint.rgb * (0.4 + 0.75 * smoothstep(0.0, 0.7, abs(frac(w * 3.0) - 0.5) * 2.0)) * (0.75 + 0.5 * Noise3(p * 90.0));
                else if (kind == 4) c = lerp(i.tint.rgb * i.tint.rgb * (1.05 + 0.56 * Noise(float2(u * 9.0, own * 40.0))), half3(0.5, 0.25, 0.2), 0.25 * u);
                else if (kind == 5)
                {
                    float3 t = normalize(cross(float3(0.0, 1.0, 0.0), n)), b = cross(n, t);
                    float2 q = float2(u, w);
                    float ragged = 0.1 * Noise3(p * 40.0), past = max(abs(q.x), abs(q.y)) - 0.92 + ragged;
                    clip(-past);
                    float3 d = float3(dot(-view, t), dot(-view, b), dot(-view, n));
                    float along = dot(ddx(p), t) * ddx(u) + dot(ddy(p), t) * ddy(u) < 0.0 ? -1.0 : 1.0;
                    q.x *= along;
                    d.x = abs(d.x) < 1e-3 ? 1e-3 : d.x;
                    d.y = abs(d.y) < 1e-3 ? 1e-3 : d.y;
                    float2 wall = (sign(d.xy) - q) * i.size * 0.5 / d.xy;
                    float go = min(wall.x, wall.y), deep = -d.z * go, shows = exp(-deep * 13.0) * (wall.y < wall.x ? (d.y < 0.0 ? 1.15 : 0.35) : 0.7);
                    c = _PlankRock.rgb * (0.7 + 0.5 * Noise3((p - view * go) * 30.0)) * shows * 0.55;
                    gloss = 0.0;
                }
                else
                {
                    c = lerp(i.tint.rgb * i.tint.rgb * 2.2, half3(0.1, 0.24, 0.18), 0.75 * smoothstep(0.42, 0.7, Noise3(p * float3(8.0, 2.2, 8.0))));
                    gloss = 0.4;
                    sharp = 50.0;
                }
                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float faces = saturate(dot(n, light.direction)), stands = light.shadowAttenuation * CloudShadow(i.world.xz);
                half3 around = SampleSH(n) * (open * saturate(i.more.w * 1.1));
                if (kind == 2 || kind == 7) around *= lerp(half3(1.0, 1.0, 1.0), _PlankRock.rgb / max(_PlankRock.r, 0.01), 0.4) * 0.8;
                if (kind == 4) faces = max(faces, 0.6 * saturate(-dot(n, light.direction)));
                half3 lit = c * (light.color * (faces * stands) + around);
                lit += gloss * light.color * (faces * stands * pow(saturate(dot(n, normalize(light.direction + view))), sharp));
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
                float3 p = TransformObjectToWorld(v.positionOS.xyz);
                Moved(p, v.normalOS, v.tint, v.more, v.sinks);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 toLight = normalize(_LightPosition - p);
                #else
                float3 toLight = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, v.normalOS, toLight)));
            }

            half4 Frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
