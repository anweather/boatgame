// A whale's breath and the water off her tail (#1502; WhaleDrops' specks, a mesh that never changes): each speck knows only its own four numbers and works out where it is
// from how long ago the breath began. The breath leaves the blowhole hard, two jets a little apart, is stopped by the air within half a second, hangs, leans and thins with
// the wind (_SpoutWind), its heavy drops falling out of it; bright as the sun behind it. Off the tail (_SpoutKind.x 1) the water falls in strings from the edge the flukes
// had when it left them (_TailWas). A speck is never drawn smaller than a share of a pixel wide, but paler, so a spout two kilometres off is still white, and it is drawn up
// to SpoutFarLarger times as tall out there, as the birds are drawn larger (_SpoutKind.y).
Shader "Boat/WhaleSpout"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "Spout"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            #define TAIL_WAS 12

            float4 _SpoutAt;
            float4 _SpoutWay;
            float4 _SpoutWind;
            float4 _SpoutKind;
            float4 _TailWas[TAIL_WAS * 2];
            float4 _Night;

            static const float SpoutFor = 1.15, SpoutFast = 19.0, SpoutStops = 0.5, SpoutSettles = 0.42, SpoutLasts = 6.5, SpoutTailEvery = 0.35, SpoutFarLarger = 4.5;

            static const half3 SpoutLuma = half3(0.2126, 0.7152, 0.0722);
            static const float SpoutPaler = 1.35, SpoutDarker = 0.5;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 world : TEXCOORD1;
                float4 look : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float4 own = float4(input.positionOS, input.normalOS.x);
                float heavy = input.normalOS.y, tail = _SpoutKind.x;
                float3 at, going;
                float size, alpha, longer;
                [branch] if (tail < 0.5)
                {
                    float began = own.x * own.x * SpoutFor, t = _SpoutAt.w - began, off = length(_SpoutAt.xyz - _WorldSpaceCameraPos);
                    float scale = _SpoutWay.w * lerp(1.0, SpoutFarLarger, smoothstep(150.0, 1600.0, off));
                    float push = (1.0 - 0.45 * own.x) * (0.35 + 0.65 * sqrt(own.y));
                    float turn = own.z * 6.2831853, wide = (0.05 + 0.16 * own.w) * (1.25 - 0.35 * push);
                    float3 fore = float3(_SpoutWay.x, 0.0, _SpoutWay.z), side = float3(fore.z, 0.0, -fore.x);
                    float jet = frac(own.w * 7.0) < 0.5 ? -1.0 : 1.0;
                    float3 v0 = normalize(float3(0, 1, 0) + fore * (0.1 + wide * sin(turn)) + side * (jet * 0.09 + wide * cos(turn))) * SpoutFast * push * scale / sqrt(max(_SpoutWay.w, 0.1));
                    float stops = lerp(SpoutStops, 1.6, heavy), falls = lerp(SpoutSettles, 9.0, heavy), age = max(t, 0.0);
                    float3 wind = _SpoutWind.xyz * (0.75 + 0.35 * frac(own.z * 13.0));
                    float slowed = stops * (1.0 - exp(-age / stops));
                    float3 drift = wind - float3(0, falls, 0);
                    at = _SpoutAt.xyz + drift * (age - slowed) + v0 * slowed;
                    going = drift + (v0 - drift) * exp(-age / stops);
                    float life = lerp(SpoutLasts * (0.45 + 0.55 * own.w), 2.2, heavy), left = saturate(1.0 - age / life);
                    size = lerp((0.16 + 0.95 * (1.0 - exp(-age / 1.1)) + 0.2 * age) * (0.65 + 0.7 * own.w), 0.035 + 0.03 * own.w, heavy) * lerp(1.0, scale, 0.7);
                    alpha = (t > 0.0 && left > 0.0 ? 1.0 : 0.0) * lerp(0.3 * left * left * saturate(age * 9.0) * (0.55 + 0.45 * exp(-age / 1.6)), 0.5, heavy);
                    longer = lerp(0.03, 0.06, heavy);
                }
                else
                {
                    float left = own.x * sqrt(own.x) * (TAIL_WAS - 1), t = left * SpoutTailEvery;
                    int i = min((int)left, TAIL_WAS - 2);
                    float3 middle = lerp(_TailWas[i * 2].xyz, _TailWas[i * 2 + 2].xyz, left - i), out_ = lerp(_TailWas[i * 2 + 1].xyz, _TailWas[i * 2 + 3].xyz, left - i);
                    float runs = lerp(_TailWas[i * 2].w, _TailWas[i * 2 + 2].w, left - i);
                    float across = own.y * 2.0 - 1.0, strings = (floor(across * 13.0) + 0.5 + 0.3 * (own.z - 0.5)) / 13.0;
                    across = lerp(across, strings, 0.75 * own.w);
                    float3 edge = middle + out_ * across + float3(0, 0.12 * sin(across * 9.0), 0);
                    float3 drift = _SpoutWind.xyz * 0.5;
                    going = drift + float3(0.4 * (own.w - 0.5), -0.4 - 9.0 * t, 0.4 * (own.z - 0.5));
                    at = edge + drift * t * t * 0.5 + float3(0.4 * (own.w - 0.5) * t, -0.4 * t - 4.6 * t * t, 0.4 * (own.z - 0.5) * t);
                    size = lerp(0.022 + 0.035 * own.w, 0.010 + 0.010 * own.w, heavy) * _SpoutWay.w * (1.0 + t * 1.6);
                    alpha = runs * step(_SpoutAt.y, at.y) * lerp(0.2, 0.4, heavy) * saturate(1.25 - t * 0.75);
                    longer = 0.05;
                }
                float away = length(at - _WorldSpaceCameraPos), least = away * _SpoutKind.y;
                float shown = max(size, least);
                alpha *= size > 0.0 ? lerp(1.0, saturate(size / shown), 0.5) : 0.0;
                alpha = lerp(alpha, saturate(alpha * 3.5), saturate((away - 60.0) / 500.0) * (1.0 - heavy));
                float3 toward = normalize(_WorldSpaceCameraPos - at), up = UNITY_MATRIX_V[1].xyz;
                float speed = length(going);
                float3 way = normalize(lerp(up, going, saturate(speed * 0.8)));
                float3 across_ = normalize(cross(toward, way) + 1e-5), along = normalize(cross(across_, toward));
                float stretch = min(speed * longer, shown * 5.0);
                float3 world = at + across_ * ((input.uv.x - 0.5) * shown) + along * ((input.uv.y - 0.5) * (shown + stretch));
                o.positionCS = alpha > 0.002 ? BentClip(world) : float4(0, 0, -1, 1);
                o.uv = input.uv;
                o.world = world;
                o.look = float4(alpha * saturate((away - 0.6) / 1.5), own.w, heavy, own.y);
                return o;
            }

            float Lump(float2 at)
            {
                float2 i = floor(at), f = frac(at);
                f = f * f * (3.0 - 2.0 * f);
                float a = frac(sin(dot(i, float2(127.1, 311.7))) * 43758.5453), b = frac(sin(dot(i + float2(1, 0), float2(127.1, 311.7))) * 43758.5453);
                float c = frac(sin(dot(i + float2(0, 1), float2(127.1, 311.7))) * 43758.5453), d = frac(sin(dot(i + float2(1, 1), float2(127.1, 311.7))) * 43758.5453);
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 d = input.uv - 0.5;
                float body = saturate(1.0 - dot(d, d) * 4.0), heavy = input.look.z;
                float2 at = input.uv * 2.6 + input.look.yw * 53.0;
                float rags = Lump(at) * 0.55 + Lump(at * 2.7 + 7.0) * 0.45;
                float alpha = input.look.x * lerp(body * smoothstep(0.1, 0.75, body * 0.65 + rags * 0.6 - 0.12), body, heavy);
                Light sun = GetMainLight();
                float3 looks = normalize(input.world - _WorldSpaceCameraPos);
                float through = pow(saturate(dot(looks, sun.direction)), 6.0);
                half3 white = lerp(sun.color, dot(sun.color, half3(0.3, 0.59, 0.11)), 0.55);
                half3 lit = white * (0.4 + 1.3 * through) + SampleSH(half3(0, 1, 0)) * 1.45;
                float away = length(input.world - _WorldSpaceCameraPos), told = dot(lit, SpoutLuma);
                float sky = dot(HazeToward(input.world - _WorldSpaceCameraPos), SpoutLuma);
                float apart = told < sky * SpoutPaler ? SpoutDarker * sky : told;
                lit *= lerp(1.0, apart / max(told, 1e-3), smoothstep(150.0, 700.0, away) * (1.0 - heavy));
                lit = lerp(lit, HazeToward(input.world - _WorldSpaceCameraPos) * 1.25 + sun.color * 0.45, saturate(_Night.x));
                return half4(AiredByAt(lit, input.world), alpha);
            }
            ENDHLSL
        }
    }
}
