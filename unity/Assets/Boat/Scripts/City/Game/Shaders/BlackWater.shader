// Water that runs through a dark place (the black river, City/Game/Hollow/WaysLaid.cs): black, for nothing lights it but what is carried over it. One sees
// the lamp that hangs on the raft again in it, drawn out by the current, the wet walls it lights, the day at a mouth and the city's lamps where they reach;
// where it is shallow the bed under it; and foam where it falls, gone round with it, white only as far as the light goes. Each corner says how it runs,
// how deep and how near a wall it is and how white (WaysWater). What stands still has no flow. Where a second cave or hall is drawn upside down under it
// (WaysPlace.Mirror) it lets that through: as such water throws it back, or, over the city's lake, whole, for the lake's own sheet (StillWater.shader) lies there.
Shader "Boat/Black Water"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-19" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "Black Water"
            Tags { "LightMode" = "UniversalForward" }
            Blend One SrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #pragma target 4.5
            #define DARK_PLACES
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #define AIR_LOOKS
            #include "../../../Air/Shaders/Air.hlsl"
            #include "../../../Dark/Shaders/DarkPlaces.hlsl"
            #include "CaveStone.hlsl"

            static const half3 BlackDeep = half3(0.012, 0.02, 0.019), BlackWall = half3(0.055, 0.056, 0.056), BlackFoam = half3(0.62, 0.64, 0.62);
            static const float BlackThick = 1.7, BlackClear = 0.2, BlackLoop = 2.6;

            float _CaveClock;

            struct Attributes { float4 positionOS : POSITION; float4 uv : TEXCOORD0; float4 more : TEXCOORD1; };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 place : TEXCOORD1;
                float4 uv : TEXCOORD2;
                float4 more : TEXCOORD3;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.place = v.positionOS.xyz + (TransformObjectToWorld(float3(0.0, 0.0, 0.0)) - _CaveMiddle.xyz);
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                o.uv = v.uv;
                o.more = v.more;
                return o;
            }

            float Lap(float2 p, float2 along, float fast, float t)
            {
                float2 q = float2(dot(p, float2(along.y, -along.x)), dot(p, along));
                float still = CaveNoise(float3(p * 1.1, t * 0.35)) * 0.6 + CaveNoise(float3(p * 3.3, t * 0.7)) * 0.4;
                float run = CaveNoise(float3(q.x * 2.1, q.y * 0.8, 7.0)) * 0.55 + CaveNoise(float3(q.x * 5.3, q.y * 2.3, t * 0.6)) * 0.3 + CaveNoise(float3(q * 9.0, 3.0)) * 0.15;
                return lerp(still, run, saturate(fast * 1.6));
            }

            float3 Ruffled(float2 p, float2 flow, float rough, float fine)
            {
                float fast = length(flow), t = _CaveClock;
                float2 along = fast > 0.02 ? flow / fast : float2(0.0, 1.0), slope = 0.0;
                [unroll] for (int k = 0; k < 2; k++)
                {
                    float turn = t / BlackLoop + 0.5 * k, f = frac(turn), share = 1.0 - abs(2.0 * f - 1.0);
                    float2 q = p - flow * ((f - 0.5) * BlackLoop) + 13.7 * floor(turn) * float2(0.31, 0.57);
                    float h = Lap(q, along, fast, t);
                    slope += share * float2(Lap(q + float2(0.06, 0.0), along, fast, t) - h, Lap(q + float2(0.0, 0.06), along, fast, t) - h) / 0.06;
                }
                return normalize(float3(-slope.x * rough * fine, 1.0, -slope.y * rough * fine));
            }

            float Foam(float2 p, float2 flow, float white)
            {
                [branch] if (white < 0.03) return 0.0;
                float sum = 0.0, t = _CaveClock;
                [unroll] for (int k = 0; k < 2; k++)
                {
                    float turn = t / BlackLoop + 0.5 * k, f = frac(turn), share = 1.0 - abs(2.0 * f - 1.0);
                    float2 q = p - flow * ((f - 0.5) * BlackLoop) + 9.1 * floor(turn);
                    float lace = 1.0 - abs(2.0 * CaveNoise(float3(q * 2.7, t * 0.5)) - 1.0), fine = CaveNoise(float3(q * 11.0, t));
                    sum += share * smoothstep(1.36 - 0.72 * white, 1.62 - 0.72 * white, lace * 0.72 + fine * 0.42);
                }
                return saturate(sum);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 p = i.positionWS, toEye = _WorldSpaceCameraPos - p;
                float far = length(toEye), mirror = abs(i.uv.x), clear = i.uv.y, deep = i.uv.z, wall = i.uv.w, white = i.more.z;
                float3 view = toEye / max(far, 1e-3);
                float2 flow = i.more.xy;
                float footprint = length(fwidth(i.place.xz)), fine = saturate(1.35 - footprint * 4.0);
                float3 n = Ruffled(i.place.xz, flow, lerp(0.035, 0.11, saturate(length(flow) * 0.5)) + 0.3 * white, fine);
                float steep = 1.0 - saturate(abs(dot(view, n))), two = steep * steep, back = min(0.02 + 0.98 * two * two * steep, 0.96);
                float3 bounced = reflect(-view, n);
                bounced.y = abs(bounced.y);
                Light light = GetMainLight();
                DarkHere dark = DarkAt(p + float3(0.0, 0.5, 0.0), half3(0.0, 1.0, 0.0), light.color, 1.0), beyond = DarkAt(p + bounced * 6.0, half3(0.0, 1.0, 0.0), light.color, 1.0);
                half3 seen = SampleSH(bounced) * max(dark.sky, beyond.sky * beyond.here) + beyond.lamps * BlackWall;
                seen *= 1.0 - mirror;
                half3 lit = dark.lamps + SampleSH(half3(0.0, 1.0, 0.0)) * dark.sky;
                float reaches = clamp(wall / max(length(bounced.xz), 0.12), 0.6, 9.0);
                int many = min((int)_HandLamps, 8);
                [loop] for (int k = 0; k < many; k++)
                {
                    float3 to = _HandLampAt[k].xyz - p;
                    float far2 = dot(to, to);
                    half3 strong = _HandLampOf[k].rgb;
                    seen += HandLampOne(k, p + bounced * reaches, -bounced) * BlackWall;
                    float runs = lerp(900.0, 220.0, saturate(length(flow) + white));
                    seen += strong * (pow(saturate(dot(bounced, to * rsqrt(max(far2, 1e-4)))), runs) * 1.5 * saturate(1.0 - sqrt(far2) / _HandLampAt[k].w));
                    lit += HandLampOne(k, p, half3(0.0, 1.0, 0.0)) * ((far2 + DarkHandWide2) / (far2 + CaveSoft));
                }
                float through = exp(-lerp(BlackThick, BlackClear, clear) * max(deep, 0.0) / max(abs(view.y), 0.25)), foam = Foam(i.place.xz, flow, white) * saturate(white * 3.0);
                half3 colour = seen * back + BlackDeep * lit * (1.0 - through) * (1.0 - back);
                half shows = lerp(through * (1.0 - back), i.uv.x < 0.0 ? back : 1.0, mirror);
                colour = lerp(colour, BlackFoam * lit, 0.85 * foam);
                shows *= 1.0 - 0.95 * foam;
                return half4(DarkAired(colour, Aired(colour, p), p, dark.sky), shows);
            }
            ENDHLSL
        }
    }
}
