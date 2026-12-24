// What the creatures of legend leave on the ground (K43, K45), laid as footprints are (PrintQuads), its kind in
// the colour's red: 0 a hoof's print in the moss, darker for being pressed and glowing by itself, brightest in its
// deepest part, the moss's blades in it and round it each holding a little; 1 the rings on the water where it
// drank; 2 the place it lay, pressed flat and a little warm; 3 the great bird's white streak down a crag, lit as
// the crag is; 4 a faint breath of light standing over a print, so that a track in deep moss is seen from beside
// it. Each fades by its own time (the second uv's x) against _MarkNow as HoofPrint.Glow has it. Nothing here
// lights anything else. A print too small for a pixel is drawn a pixel or two across, thinned by as much.
Shader "Boat/Ground Marks"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Geometry+51" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Marks"
            Tags { "LightMode" = "UniversalForward" }
            Blend One SrcAlpha
            ZWrite Off
            Cull Off
            Offset -1, -1

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ AIR_LOOKS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../../Air/Shaders/Air.hlsl"
            #include "../../../Air/Shaders/CloudShadow.hlsl"
            #include "../../../Air/Shaders/GreatShadow.hlsl"

            static const float PrintSquare = 0.42, RingSquare = 2.2;
            static const float FarPixels = 2.2, HoofDrawn = 1.5, BreathNearer = 1.2;

            float _MarkNow, _MarkFades, _MarkNight, _MarkEyeSpan;
            float4 _HoofLight;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 times : TEXCOORD1;
                float3 corner : TEXCOORD2;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 mark : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
                float3 normalWS : TEXCOORD3;
                float2 local : TEXCOORD4;
            };

            float Hash(float2 p)
            {
                p = frac(p * float2(0.1031, 0.1030));
                p += dot(p, p.yx + 33.33);
                return frac((p.x + p.y) * p.y);
            }

            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p), u = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), u.x), lerp(Hash(i + float2(0, 1)), Hash(i + float2(1, 1)), u.x), u.y);
            }

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 middle = TransformObjectToWorld(input.positionOS.xyz);
                float away = length(middle - _WorldSpaceCameraPos);
                float grown = 1.0;
                if (input.color.r < 0.5) grown = clamp(away * _MarkEyeSpan * FarPixels / 0.12, 1.0, 6.0);
                float3 p = middle + input.corner * grown;
                float3 toward = normalize(_WorldSpaceCameraPos - middle);
                if (input.color.r > 3.5)
                {
                    float3 side = normalize(cross(float3(0, 1, 0), toward) + 1e-5);
                    p = middle + side * input.corner.x + cross(toward, side) * input.corner.z;
                }
                o.positionCS = TransformWorldToHClip(WorldBent(p));
                if (input.color.r > 3.5)
                {
                    float4 nearer = TransformWorldToHClip(WorldBent(p + toward * min(BreathNearer, away * 0.5)));
                    o.positionCS.z = nearer.z / nearer.w * o.positionCS.w;
                }
                o.positionWS = p;
                o.normalWS = input.normalOS;
                o.uv = input.uv;
                o.local = input.positionOS.xz + input.corner.xz;
                float age = _MarkNow - input.times.x, left = saturate(1.0 - age / max(_MarkFades, 1.0));
                float glow = age <= 0.0 ? 0.0 : left * left * (0.3 + 0.7 * exp(-age / 30.0)) * saturate(age / 0.4);
                o.mark = float4(input.color.r, glow, grown, age);
                return o;
            }

            float Hoof(float2 p)
            {
                float toe = saturate((p.y + 0.055) / 0.13);
                float2 q = float2(abs(p.x) - lerp(0.034, 0.0135, toe * toe), p.y);
                float2 size = float2(lerp(0.027, 0.009, toe * toe * toe), 0.07);
                float cleat = (length(q / size) - 1.0) * size.x;
                float dew = length(float2(abs(p.x) - 0.03, p.y + 0.092)) - 0.0095;
                return min(cleat, dew);
            }

            float Blades(float2 p, float fine)
            {
                float2 w = p + float2(Noise(p * 31.0), Noise(p * 31.0 + 17.0)) * 0.02;
                float a = Noise(float2(w.x * 260.0, w.y * 55.0)), b = Noise(float2(w.x * 60.0 + 9.0, w.y * 240.0));
                return lerp(0.55, smoothstep(0.25, 0.85, max(a, b * 0.92)), fine);
            }

            half4 PrintFrag(Varyings input)
            {
                float2 p = (input.uv - 0.5) * PrintSquare;
                float glow = input.mark.y * _MarkNight, grown = input.mark.z;
                float fine = saturate(1.5 - fwidth(p.x) * 260.0);
                float d = Hoof(p / HoofDrawn) * HoofDrawn;
                float inside = smoothstep(0.005, -0.004, d), deep = saturate(-d / 0.034);
                float blades = Blades(input.local, fine);
                float ragged = length(p) + 0.09 * (Noise(input.local * 23.0) - 0.5);
                float round = exp(-max(d, 0.0) / 0.03) * (1.0 - inside) * smoothstep(0.205, 0.1, ragged);
                float light = inside * (0.2 + 0.95 * deep * deep + 0.25 * deep) * lerp(0.8, 1.08, blades) + round * lerp(0.05, 0.32, blades);
                half3 tint = lerp(half3(0.13, 0.66, 0.64), half3(0.62, 1.0, 0.9), saturate(inside * (0.35 + 0.65 * deep) * sqrt(glow)));
                half3 lit = tint * (light * glow * _HoofLight.x / pow(grown, 0.7));
                float pressed = inside * 0.5 * saturate(glow * 6.0) / grown;
                return half4(lit * AirSeen(length(input.positionWS - _WorldSpaceCameraPos)), 1.0 - pressed);
            }

            half4 RingFrag(Varyings input)
            {
                float2 p = (input.uv - 0.5) * RingSquare;
                float r = length(p), rings = 0.0;
                [unroll] for (int k = 0; k < 3; k++)
                {
                    float out_ = frac(input.mark.w * 0.17 + k / 3.0);
                    float at = 0.12 + out_ * 0.9;
                    rings += exp(-pow((r - at) / (0.014 + 0.022 * out_), 2.0)) * (1.0 - out_) * saturate(out_ * 6.0);
                }
                float side = 0.45 + 0.55 * saturate(0.5 + 0.5 * dot(normalize(p + 1e-4), normalize(_WorldSpaceCameraPos.xz - input.positionWS.xz)));
                float left = sqrt(input.mark.y) * smoothstep(1.08, 0.7, r) * _MarkNight;
                half3 lit = (SampleSH(half3(0, 1, 0)) * 1.6 + half3(0.12, 0.5, 0.5) * (_HoofLight.x * 0.10)) * (rings * side * left);
                return half4(lit, 1.0 - 0.25 * saturate(rings) * left);
            }

            half4 LieFrag(Varyings input)
            {
                float2 p = (input.uv - 0.5) * 2.0;
                float edge = length(p) + (Noise(input.local * 5.0) - 0.5) * 0.22;
                float inside = smoothstep(1.0, 0.72, edge) * step(0.0, input.mark.w) * _MarkNight;
                float2 swirl = float2(atan2(p.y, p.x) * 5.0, length(p) * 3.0);
                float laid = Noise(float2(swirl.x * 6.0 + swirl.y * 2.0, swirl.y * 1.5));
                half3 warm = half3(0.62, 0.42, 0.24) * (_HoofLight.x * 0.07 * inside * lerp(0.4, 1.2, laid) * smoothstep(1.0, 0.0, edge));
                return half4(warm, 1.0 - inside * lerp(0.35, 0.6, laid));
            }

            half4 BreathFrag(Varyings input)
            {
                float out_ = length(input.uv - 0.5) * 2.0;
                float soft = saturate(1.0 - out_);
                float seen = input.mark.y * _MarkNight * soft * soft * AirSeen(length(input.positionWS - _WorldSpaceCameraPos));
                return half4(half3(0.12, 0.6, 0.58) * (seen * _HoofLight.x * 0.055), 1.0);
            }

            half4 StreakFrag(Varyings input)
            {
                float across = abs(input.uv.x - 0.5) * 2.0, along = input.uv.y;
                float2 m = float2(input.uv.x * 6.0, along * 26.0);
                float runs = Noise(float2(m.x * 2.3, m.y * 0.16)) * 0.6 + Noise(float2(m.x * 6.1, m.y * 0.35 + 7.0)) * 0.4;
                float ragged = 1.0 - across - 0.55 * runs * smoothstep(0.1, 1.0, along) + 0.1;
                float cover = smoothstep(0.0, 0.16, ragged) * smoothstep(1.0, 0.62, along + 0.5 * runs * along) * smoothstep(0.0, 0.03, along) * lerp(0.72, 0.96, smoothstep(0.25, 0.6, runs));
                float3 n = normalize(input.normalWS);
                Light light = GetMainLight();
                float3 p = input.positionWS;
                half3 lit = light.color * (saturate(dot(n, light.direction)) * CloudShadow(p.xz) * GreatShadow(p)) + SampleSH(n);
                half3 white = lerp(half3(0.62, 0.60, 0.52), half3(0.84, 0.83, 0.78), Noise(m * 3.1));
                return half4(Aired(white * lit, p) * cover, 1.0 - cover);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                if (input.mark.x < 0.5) return PrintFrag(input);
                if (input.mark.x < 1.5) return RingFrag(input);
                if (input.mark.x < 2.5) return LieFrag(input);
                if (input.mark.x < 3.5) return StreakFrag(input);
                return BreathFrag(input);
            }
            ENDHLSL
        }
    }
}
