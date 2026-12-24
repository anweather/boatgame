// The rock home's waterfall comes down (#1709, HomeFallShape.cs's wall): dark bedded lava split in blocks, wet and near black beside the water and shining there as the light finds it, moss and
// small green in every crack and on every shelf the spray reaches, dry and brown at its far edges; under _BED the gravel, sand and mud its stream runs over, wet at the water and torn away into
// the grass, with its stones the same rock; in the sun's shadows, the clouds' shade, the sky's light and the haze.
Shader "Boat/Fall Rock"
{
    SubShader
    {
        Tags { "Queue" = "Geometry" "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../Air/Shaders/CloudShadow.hlsl"
        #include "../../Air/Shaders/GreatShadow.hlsl"
        #include "../../Air/Shaders/Air.hlsl"

        struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 color : COLOR; float2 uv : TEXCOORD0; float4 more : TEXCOORD1; };
        struct Varyings { float4 positionCS : SV_POSITION; float3 world : TEXCOORD0; float3 normal : TEXCOORD1; float4 wall : TEXCOORD2; float edge : TEXCOORD3; float stone : TEXCOORD4; };

        Varyings Vert(Attributes v)
        {
            Varyings o;
            o.world = TransformObjectToWorld(v.positionOS.xyz);
            o.positionCS = TransformWorldToHClip(WorldBent(o.world));
            o.normal = TransformObjectToWorldNormal(v.normalOS);
            o.wall = float4(v.uv, v.more.xy);
            o.edge = v.more.z;
            o.stone = v.more.w;
            return o;
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ AIR_LOOKS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_local _ _BED

            float _FallsClock, _FallFlow;

            float Hash(float2 p) { p = frac(p * float2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.y); }

            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1.0), f.x), f.y);
            }

            float Relief(float2 p, float fine)
            {
                float2 q = p + float2(0.6 * Noise(p * 0.4), 0.5 * Noise(p.yx * 0.35 + 9.0)) + 60.0;
                float beds = Noise(float2(q.x * 0.35, q.y * 1.9)), blocks = Noise(float2(q.x * 1.6, q.y * 0.8 + 4.0));
                float crack = smoothstep(-0.03, 0.17, abs(Noise(float2(q.x * 0.9, q.y * 0.33)) - 0.5)) * smoothstep(-0.03, 0.15, abs(Noise(float2(q.x * 0.21 + 7.0, q.y * 0.85)) - 0.5));
                return 0.42 * beds + 0.34 * blocks + 0.24 * crack + fine * (0.2 * Noise(q * 5.3) + 0.1 * Noise(q * 13.0));
            }

            #if defined(_BED)
            float2 Pebbles(float2 p)
            {
                float2 base = floor(p), at = frac(p);
                float near = 9.0, next = 9.0, own = 0.0;
                [unroll] for (int b = -1; b <= 1; b++)
                    [unroll] for (int a = -1; a <= 1; a++)
                    {
                        float2 cell = base + float2(a, b);
                        float d = length(float2(a, b) + 0.15 + 0.7 * float2(Hash(cell + 5.0), Hash(cell + 17.0)) - at);
                        if (d < near) { next = near; near = d; own = Hash(cell + 31.0); }
                        else next = min(next, d);
                    }
                float round_ = 0.22 + 0.24 * own;
                return float2(smoothstep(round_ + 0.06, round_ * 0.35, near) * smoothstep(0.0, 0.12, next - near), own);
            }

            half4 Gravel(Varyings i)
            {
                float2 at = i.wall.xy + 80.0;
                clip(0.92 - i.edge - 0.75 * Noise(at * 1.3) + 0.25 - 0.2 * Noise(at * 5.0));
                float3 p = i.world, view = normalize(_WorldSpaceCameraPos - p), n = normalize(i.normal);
                float fine = saturate(1.5 - length(fwidth(at)) * 9.0);
                float2 big = Pebbles(at * 4.3 + 0.5 * Noise(at * 2.0)), small_ = Pebbles(at * 11.0);
                float large = step(0.02, big.x) * step(0.35, big.y), shape = lerp(0.45, lerp(small_.x, big.x, large), fine), tone = lerp(0.5, frac(lerp(small_.y, big.y, large) * 7.3), fine);
                float mud = saturate(smoothstep(0.35, 0.7, Noise(at * 0.55 + 9.0) + 0.3 * i.edge) + 0.6 * (1.0 - smoothstep(0.0, 0.25, shape)));
                half3 stones = lerp(half3(0.085, 0.07, 0.055), half3(0.26, 0.22, 0.17), tone) * (0.35 + 0.65 * shape);
                half3 earth = lerp(half3(0.42, 0.33, 0.19), half3(0.095, 0.062, 0.034), i.wall.w) * (0.8 + 0.4 * Noise(at * 6.0));
                half3 albedo = lerp(stones, earth, mud) * lerp(1.0, 0.5, i.wall.z);
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                half3 sun = light.color * (light.shadowAttenuation * CloudShadow(p.xz) * GreatShadow(p));
                half3 lit = albedo * (sun * saturate(dot(n, light.direction)) + SampleSH(n));
                lit += i.wall.z * SampleSH(reflect(-view, n)) * (0.03 + 0.3 * pow(1.0 - saturate(dot(n, view)), 5.0));
                return half4(Aired(lit, p), 1.0);
            }
            #endif

            half4 Frag(Varyings i) : SV_Target
            {
                #if defined(_BED)
                if (i.stone < 0.5) return Gravel(i);
                #endif
                float3 p = i.world, view = normalize(_WorldSpaceCameraPos - p), n = normalize(i.normal);
                float2 at = i.wall.xy;
                float footprint = length(fwidth(at)), fine = saturate(1.6 - footprint * 14.0), bumps = saturate(1.5 - footprint * 2.2);
                float2 e = float2(max(0.04, footprint * 0.7), 0.0);
                float h = Relief(at, fine), hx = Relief(at + e.xy, fine), hy = Relief(at + e.yx, fine);
                float3 side = normalize(cross(float3(0, 1, 0), n) + float3(1e-4, 0, 0)), up = cross(n, side);
                n = normalize(n - (side * (hx - h) + up * (hy - h)) * (0.55 * bumps / e.x) * 0.5);
                float wet = saturate(i.wall.z * lerp(0.65, 1.15, _FallFlow) + 0.35 * (Noise(float2(at.x * 1.1, at.y * 0.16)) - 0.45));
                float grows = saturate(1.1 * n.y + 0.9 * i.wall.w + 0.85 * (Noise(at * 0.55 + 3.0) - 0.4) + 0.4 * (0.62 - h) + 0.35 * wet * (1.0 - wet) * 4.0 - 0.32);
                #if defined(_BED)
                grows *= saturate(i.stone - 1.0);
                #endif
                float moss = smoothstep(0.18, 0.5, grows - 0.55 * smoothstep(0.8, 1.0, i.wall.z));
                half3 rock = lerp(half3(0.052, 0.043, 0.036), half3(0.17, 0.135, 0.105), saturate(h * 0.9 + 0.35 * (Noise(at * float2(0.18, 0.5)) - 0.5)));
                rock = lerp(rock, rock * half3(1.35, 0.98, 0.72), 0.7 * smoothstep(0.5, 0.75, Noise(float2(at.x * 0.8, at.y * 0.12) + 20.0)));
                half3 green = lerp(half3(0.022, 0.05, 0.012), half3(0.075, 0.13, 0.025), saturate(0.5 * Noise(at * 1.7) + 0.6 * fine * Noise(at * 9.0) + 0.25 * n.y));
                half3 albedo = lerp(rock * lerp(1.0, 0.34, wet), green * lerp(1.0, 0.72, wet), moss);
                float turf = smoothstep(0.25, 0.8, i.edge + 0.5 * (Noise(at * 0.8 + 30.0) - 0.5) + 0.25 * n.y);
                albedo = lerp(albedo, lerp(half3(0.075, 0.05, 0.027), half3(0.028, 0.075, 0.012), smoothstep(0.3, 0.6, Noise(at * 0.35 + 5.0) + 0.3 * n.y)), turf);
                wet *= 1.0 - turf;
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                half3 sun = light.color * (light.shadowAttenuation * CloudShadow(p.xz) * GreatShadow(p));
                float held = lerp(0.45, 1.0, saturate(h * 1.3));
                half3 lit = albedo * (sun * saturate(dot(n, light.direction)) + SampleSH(n) * held);
                float3 half_ = normalize(light.direction + view), bounced = reflect(-view, n);
                float mirror = 0.03 + 0.5 * pow(1.0 - saturate(dot(n, view)), 5.0),
                    shines = wet * (1.0 - 0.8 * moss) * saturate(0.55 + 0.9 * (Noise(float2(at.x * 3.1, at.y * 0.45 + _FallsClock * 1.3)) - 0.4));
                lit += shines * (SampleSH(bounced) * mirror * 1.3 + sun * (0.35 * pow(saturate(dot(n, half_)), 42.0)));
                return half4(Aired(lit, p), 1.0);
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

            half4 Frag(Varyings i) : SV_Target { return 0; }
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

            half4 Frag(Varyings i) : SV_Target { return half4(normalize(i.normal), 0.0); }
            ENDHLSL
        }
    }
}
