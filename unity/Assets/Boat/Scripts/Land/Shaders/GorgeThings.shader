// What people made in a gorge (#203, GorgeThings.cs): grey split planks with their grain, laid rope, barked posts, split granite with its crystals
// and chisel marks, the pale pecked map, red ochre, small carved boats and ash, told apart by a number at each corner; what hangs on the rope
// bridge is moved here as RopeBridge.Place moves it, from the six numbers of its pose; lit by the sun with its shadows and by the sky, darker in
// the cave.
Shader "Boat/Gorge Things"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../Air/Shaders/CloudShadow.hlsl"
        #include "../../World/Shaders/LowSun.hlsl"
        #include "../../Air/Shaders/Air.hlsl"

        float4 _BridgeFrom, _BridgeWay, _BridgeGive, _BridgeSwing, _CaveAt;

        struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 color : COLOR; float2 uv : TEXCOORD0; float4 more : TEXCOORD1; };

        void Hung(inout float3 p, inout float3 n, float along)
        {
            if (along < 0.0) return;
            float u = saturate(along / _BridgeWay.w), s1 = sin(3.14159265 * u), s2 = sin(6.2831853 * u), s3 = sin(9.424778 * u);
            float swing = _BridgeSwing.x * s1 + _BridgeSwing.y * s2, turn = _BridgeSwing.z * s1 - 0.22 * swing, c = cos(turn), s = sin(turn);
            float3 across = float3(-_BridgeWay.z, 0.0, _BridgeWay.x);
            float rest = lerp(_BridgeFrom.y, _BridgeFrom.w, u) - _BridgeWay.y * 4.0 * u * (1.0 - u);
            float side = dot(p - _BridgeFrom.xyz, across), up = p.y - rest;
            p += across * (side * c - up * s + swing - side);
            p.y = rest + _BridgeGive.x * s1 + _BridgeGive.y * s2 + _BridgeGive.z * s3 + 0.18 * swing * swing + side * s + up * c;
            float ns = dot(n, across), nu = n.y;
            n += across * (ns * c - nu * s - ns);
            n.y = ns * s + nu * c;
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
            #pragma multi_compile_fragment _ DARK_PLACES
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include "../../World/Shaders/FireLight.hlsl"
            #define DARK_HAND_SHADOW FireLightShadow
            #include "../../Air/Shaders/DarkPlaces.hlsl"

            struct Varyings { float4 positionCS : SV_POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; float2 kind : TEXCOORD1; float3 world : TEXCOORD2; };

            float Hash(float2 p) { p = frac(p * float2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.y); }

            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1.0), f.x), f.y);
            }

            float2 Cells(float2 q)
            {
                float2 base = floor(q);
                float best = 9.0, second = 9.0, own = 0.0;
                [unroll] for (int j = -1; j <= 1; j++)
                    [unroll] for (int i = -1; i <= 1; i++)
                    {
                        float2 g = base + float2(i, j);
                        float d = length(q - g - 0.1 - 0.8 * float2(Hash(g + 3.1), Hash(g.yx + 17.7)));
                        if (d < best)
                        {
                            second = best;
                            best = d;
                            own = Hash(g + 5.3);
                        }
                        else second = min(second, d);
                    }
                return float2(second - best, own);
            }

            float Hewn(float2 q) { return 0.5 * Noise(q * 2.6) + 0.3 * Noise(q * 7.0 + 3.0) + 0.2 * Noise(float2(q.x * 26.0 + q.y * 11.0, q.y * 9.0 - q.x * 4.0)); }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.positionOS.xyz);
                o.normal = v.color.rgb * 2.0 - 1.0;
                Hung(o.world, o.normal, v.color.a > 0.5 ? v.more.x : -1.0);
                o.positionCS = TransformWorldToHClip(WorldBent(o.world));
                o.uv = v.uv;
                o.kind = v.more.yz;
                return o;
            }

            half4 Frag(Varyings i, bool front : SV_IsFrontFace) : SV_Target
            {
                float3 n = normalize(i.normal), p = i.world;
                float footprint = length(fwidth(p)), fine = saturate(1.4 - footprint / 0.012), tone = i.kind.y;
                int kind = (int)(i.kind.x + 0.5);
                float2 q = i.uv;
                half3 c = half3(0.3, 0.27, 0.22);
                float bump = 0.0;
                if (kind == 0 || kind == 2 || kind == 6)
                {
                    float2 g = float2(q.x * 1.3, q.y * (kind == 2 ? 9.0 : 26.0) + 1.2 * Noise(float2(q.x * 1.7, q.y * 3.0 + tone * 9.0)));
                    float grain = Noise(g) * 0.55 + Noise(g * float2(3.0, 2.7) + 5.0) * 0.45, check = smoothstep(0.72, 0.85, Noise(float2(q.x * 2.1 + tone * 31.0, q.y * 34.0)));
                    half3 grey = lerp(half3(0.2, 0.18, 0.15), half3(0.37, 0.345, 0.3), tone), brown = half3(0.23, 0.145, 0.08);
                    c = lerp(grey, brown, kind == 6 ? 0.8 : 0.35 * Noise(q * 1.1 + tone * 7.0)) * lerp(1.0, 0.62 + 0.66 * grain, fine) * (1.0 - 0.6 * check * fine);
                    if (kind == 0) c = lerp(c, half3(0.075, 0.1, 0.03), 0.55 * smoothstep(0.55, 0.8, Noise(p.xz * 2.3 + 3.0) * 0.7 + 0.3 * Noise(p.xz * 11.0)) * saturate(n.y));
                    if (kind == 2) c *= 0.75;
                    bump = grain * fine;
                }
                else if (kind == 1)
                {
                    float lay = frac(q.x * 11.0 + q.y * 3.0), strand = smoothstep(0.0, 0.25, lay) * smoothstep(1.0, 0.75, lay), hair = Noise(float2(q.x * 160.0, q.y * 40.0));
                    c = lerp(half3(0.26, 0.21, 0.14), half3(0.4, 0.35, 0.26), tone) * lerp(0.75, 0.45 + 0.65 * strand, fine) * lerp(1.0, 0.8 + 0.4 * hair, fine);
                }
                else if (kind == 3)
                {
                    float3 side = abs(n);
                    float2 s = side.y > max(side.x, side.z) ? p.xz : side.x > side.z ? p.zy : p.xy, crystal = Cells(s / 0.011), chip = Cells(s / 0.34 + 0.25 * Noise(s * 9.0));
                    float hewn = Hewn(s), seen = saturate(1.6 - footprint / 0.005), near = saturate(1.5 - footprint / 0.05);
                    float3 leant = float3(Hewn(s + float2(0.02, 0.0)) - hewn, Hewn(s + float2(0.0, 0.02)) - hewn, 0.0) / 0.02 * 0.16 * near;
                    n = normalize(n - (side.y > max(side.x, side.z) ? leant.xzy : side.x > side.z ? leant.zyx : leant));
                    c = half3(0.15, 0.143, 0.132) * (0.5 + 0.8 * tone) * (0.68 + 0.6 * hewn) * (0.93 + 0.14 * chip.y) * lerp(1.0, 0.6 + 0.4 * smoothstep(0.0, 0.05, chip.x), 0.3 * near);
                    c *= lerp(1.0, crystal.y < 0.18 ? 0.45 : crystal.y < 0.62 ? 0.95 : 1.35, 0.55 * seen);
                    c = lerp(c, half3(0.05, 0.055, 0.035), 0.55 * smoothstep(0.55, 0.8, Noise(s * 1.7 + 9.0)) * saturate(0.6 + 0.6 * n.y));
                }
                else if (kind == 4) c = half3(0.6, 0.56, 0.47) * (0.6 + 0.5 * lerp(0.6, Noise(q * 17.0), fine));
                else if (kind == 5) c = half3(0.36, 0.085, 0.035) * (0.75 + 0.4 * Noise(p.xy * 40.0 + p.zz * 33.0));
                else c = lerp(half3(0.03, 0.028, 0.026), half3(0.24, 0.235, 0.225), smoothstep(0.35, 0.7, Noise(p.xz * 9.0)) * (1.0 - tone));
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                float deep = _CaveAt.w > 0.0 ? saturate(1.4 - length(p - _CaveAt.xyz) / _CaveAt.w) : 0.0;
                float open = lerp(0.8, 1.35, deep) * saturate(0.68 + 0.32 * n.y);
                half3 lit = light.color * (saturate(dot(n, light.direction)) * light.shadowAttenuation * CloudShadow(p.xz) * (1.0 - deep)) + SampleSH(n) * open;
                #ifdef DARK_PLACES
                DarkHere dark = DarkAt(p, n, light.color, 0.0);
                if (dark.here > 0.5) lit = light.color * (saturate(dot(n, light.direction)) * light.shadowAttenuation * CloudShadow(p.xz) * dark.sun) + SampleSH(n) * (open * dark.sky);
                lit += dark.lamps + HandLampsOn(p, n, GetNormalizedScreenSpaceUV(i.positionCS));
                return half4(DarkAired(c * lit, Aired(c * lit, p), p, dark.sky), 1.0);
                #else
                return half4(Aired(c * lit, p), 1.0);
                #endif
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
                float3 p = TransformObjectToWorld(v.positionOS.xyz), n = v.color.rgb * 2.0 - 1.0;
                Hung(p, n, v.color.a > 0.5 ? v.more.x : -1.0);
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
