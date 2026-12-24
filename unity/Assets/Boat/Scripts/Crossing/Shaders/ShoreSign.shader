// The signs a shore gives a crew at sea, drawn far off (ShoreSignCards, ShoreSignsShown): a farm's smoke, straight and bent over at the top; a cone's dark plume; steam going up white
// and gone; dust drawn out down the wind; a cloud that stands over one summit; a light under the clouds; the sun winking off glass; a shore breathing spray;
// and the path a low light lays on still water. One mesh of cards that
// never changes: each card knows four numbers of its own and its order, and works out where it is from the island's foot, the wind and the world's clock, so every machine draws the
// same. Lit by the sun and the sky, bent over the world's edge as the far islands are and thinned by the same air, so a sign is lost in haze when its island is.
Shader "Boat/Shore Sign"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-10" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ShoreSign"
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

            float4 _SignAt;
            float4 _SignKind;
            float4 _SignWind;
            float4 _SignColour;
            float4 _SignClock;

            static const float Smoke = 1.0, Cloud = 2.0, Dust = 3.0, Plume = 5.0, Steam = 6.0, Glow = 7.0, Glints = 8.0, Spouts = 9.0, Path = 10.0;
            static const float Turn = 6.2831853;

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
                float2 kind : TEXCOORD3;
            };

            bool Is(float kind) { return abs(_SignKind.x - kind) < 0.5; }

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float4 own = float4(input.positionOS, input.normalOS.x);
                float order = input.normalOS.y, high = _SignKind.y, half_ = _SignAt.w, seconds = _SignClock.y;
                float3 foot = _SignAt.xyz, wind = float3(_SignWind.x, 0.0, _SignWind.z);
                float age = frac(order + _SignClock.x), turn = own.x * Turn, alpha = 0.0, wide = 1.0, tall = 1.0, soft = 0.0;
                float3 at = foot;
                float2 round_ = float2(sin(turn), cos(turn)) * sqrt(own.y);
                if (Is(Smoke) || Is(Plume))
                {
                    bool dark = Is(Plume);
                    float up = 1.0 - pow(1.0 - age, 1.5), over = smoothstep(0.3, 1.0, age);
                    wide = high * (dark ? lerp(0.045, 0.36, pow(age, 0.75)) : lerp(0.022, 0.13, pow(age, 0.8))) * (0.7 + 0.6 * own.z);
                    float3 sways = float3(sin(up * 9.0 + seconds * 0.01), 0, cos(up * 7.0 + seconds * 0.008)) * high * 0.03 * up;
                    at = foot + float3(0, high * up, 0) + wind * (high * (dark ? 0.42 : 0.34) * over * over) + sways;
                    at += float3(round_.x, own.w - 0.5, round_.y) * wide * (dark ? 0.62 : 0.4);
                    alpha = saturate(age * 60.0 + 0.5) * pow(1.0 - age, dark ? 0.8 : 1.2) * (dark ? 0.85 : 0.6);
                    tall = wide;
                }
                else if (Is(Steam))
                {
                    float vent = floor(own.y * 4.0), from = frac(vent * 0.618 + 0.17) * Turn;
                    float rises = frac(age * 3.0 + vent * 0.29);
                    wide = high * lerp(0.07, 0.42, rises) * (0.7 + 0.6 * own.z);
                    float3 vented = foot + float3(sin(from), 0, cos(from)) * half_ * 0.45 * frac(vent * 0.37 + 0.2);
                    at = vented + float3(0, high * (1.0 - pow(1.0 - rises, 1.7)), 0) + wind * (high * 0.3 * rises * rises);
                    at += float3(sin(turn), own.w - 0.5, cos(turn)) * wide * 0.3;
                    alpha = saturate(rises * 10.0) * (1.0 - rises) * (1.0 - rises) * 0.85;
                    tall = wide;
                }
                else if (Is(Dust))
                {
                    float3 blows = wind / max(length(wind), 0.1), across = float3(blows.z, 0, -blows.x);
                    wide = high * lerp(0.7, 3.2, age) * (0.6 + 0.8 * own.z);
                    tall = high * lerp(0.22, 0.75, age) * (0.6 + 0.8 * own.w);
                    at = foot + across * ((own.x - 0.5) * 1.5 * half_ * (1.0 + age));
                    at += blows * (high * 11.0 * age - half_ * 0.5) + float3(0, high * (0.06 + 1.05 * own.y * own.y * sqrt(age)), 0);
                    alpha = saturate(age * 9.0) * pow(1.0 - age, 1.6) * 0.3;
                }
                else if (Is(Cloud))
                {
                    float reach = _SignKind.w, dome = 1.0 - own.y, drift = sin(seconds * 0.011 + own.z * 40.0) * 0.05;
                    wide = reach * lerp(0.34, 0.8, own.z * own.z) * (1.15 - 0.35 * own.y);
                    tall = wide * 0.8;
                    at = foot + float3(round_.x * reach * 0.95, high + reach * (0.05 + 0.55 * dome * own.w + 0.08 * sin(own.x * 31.0) + drift), round_.y * reach * 0.95);
                    alpha = 0.8 * saturate(1.35 - own.y);
                }
                else if (Is(Glow))
                {
                    wide = _SignKind.w * lerp(1.2, 7.0, order * order);
                    tall = high * lerp(0.5, 3.4, order * order);
                    at = foot + float3((own.y - 0.5) * wide * 0.25, tall * 0.12, 0);
                    alpha = lerp(0.2, 0.055, order) * (0.9 + 0.1 * sin(seconds * 0.23 + own.x * 9.0));
                    soft = 1.0;
                }
                else if (Is(Glints))
                {
                    float beat = sin(seconds * lerp(0.35, 0.8, own.z) + own.w * 50.0);
                    at = foot + float3(round_.x * half_ * 0.85, high * (0.2 + 0.8 * own.w), round_.y * half_ * 0.85);
                    wide = tall = 60.0;
                    alpha = pow(saturate(beat), 90.0);
                    soft = 2.0;
                }
                else if (Is(Spouts))
                {
                    float hole = floor(own.y * 5.0), every = lerp(9.0, 17.0, frac(hole * 0.618)), from = frac(hole * 0.618 + 0.4) * Turn;
                    float t = frac(seconds / every + hole * 0.31) * every - order * 1.3, shot = own.z;
                    float goes = 4.2, up = high * (0.35 + 0.65 * shot) * (1.0 - (t / goes * 2.0 - 0.75) * (t / goes * 2.0 - 0.75) * 0.8);
                    wide = high * lerp(0.08, 0.36, saturate(t / goes)) * (0.7 + 0.6 * own.w);
                    tall = wide * 1.5;
                    at = foot + float3(sin(from), 0, cos(from)) * half_ * 0.96 + float3(0, max(up, 0.0), 0) + wind * (t * 0.6) + float3(sin(turn), 0, cos(turn)) * wide * 0.3;
                    alpha = (t > 0.0 && t < goes ? 1.0 : 0.0) * saturate(t * 4.0) * pow(saturate(1.0 - t / goes), 0.8) * 0.75;
                }
                else if (Is(Path))
                {
                    float gone = half_ * pow(high / half_, order), beat = sin(seconds * lerp(1.1, 2.6, own.z) + own.w * 50.0 + order * 400.0);
                    float3 ahead = float3(_SignWind.x, 0.0, _SignWind.z), across = float3(ahead.z, 0, -ahead.x);
                    wide = gone * _SignKind.w * lerp(0.8, 2.4, own.y);
                    tall = wide * 0.22;
                    at = foot + ahead * gone + across * ((own.x + own.w - 1.0) * gone * _SignKind.w * 3.2) + float3(0, 0.12 + tall * 0.5, 0);
                    alpha = saturate(beat * 0.8 + 0.35) * lerp(0.45, 1.0, order);
                    soft = 1.0;
                }
                float away = length(at - _WorldSpaceCameraPos), least = away * _SignKind.z * (soft > 1.5 ? 5.0 : 1.6);
                float grown = max(wide, least) / wide;
                alpha *= soft > 1.5 ? 1.0 : 1.0 / grown;
                float3 toward = normalize(_WorldSpaceCameraPos - at);
                float3 across_ = normalize(cross(float3(0, 1, 0), toward)), upward = normalize(cross(toward, across_));
                float spun = soft > 0.5 || Is(Dust) ? 0.0 : (own.w - 0.5) * 1.2;
                float2 corner = input.uv - 0.5, turned = float2(corner.x * cos(spun) - corner.y * sin(spun), corner.x * sin(spun) + corner.y * cos(spun));
                float3 world = at + across_ * (turned.x * wide * grown) + upward * (turned.y * tall * grown);
                o.positionCS = alpha > 0.002 ? TransformWorldToHClip(EarthBent(world)) : float4(0, 0, -1, 1);
                o.uv = input.uv;
                o.world = world;
                o.look = float4(alpha * _SignWind.w, own.z, own.w, saturate((world.y - foot.y - (Is(Cloud) ? high : 0.0)) / max(Is(Cloud) ? _SignKind.w * 0.5 : high, 1.0)));
                o.kind = float2(soft, age);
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
                float2 d = (input.uv - 0.5) * 2.0;
                float body = saturate(1.0 - dot(d, d)), away = length(input.world - _WorldSpaceCameraPos);
                Light sun = GetMainLight();
                half3 haze = HazeToward(input.world - _WorldSpaceCameraPos);
                float seen = AirSeenAt(input.world);
                if (input.kind.x > 1.5)
                {
                    float star = saturate(1.0 - abs(d.x)) * saturate(1.0 - abs(d.y) * 9.0) + saturate(1.0 - abs(d.y)) * saturate(1.0 - abs(d.x) * 9.0);
                    float core = pow(body, 6.0) * 2.0 + star * 0.5;
                    return half4(_SignColour.rgb * (sun.color * 2.5 + 0.6), saturate(core * input.look.x * sqrt(seen)));
                }
                if (input.kind.x > 0.5)
                {
                    float glow = body * sqrt(body) * input.look.x;
                    return half4(_SignColour.rgb * _SignColour.a, saturate(glow * sqrt(seen)));
                }
                float2 at = input.uv * 2.1 + input.look.yz * 47.0 + float2(0.0, -input.kind.y * 1.5);
                float rags = Lump(at) * 0.5 + Lump(at * 2.3 + 5.0) * 0.32 + Lump(at * 5.1 + 9.0) * 0.18;
                float alpha = input.look.x * smoothstep(0.1, 0.62, body * 0.55 + rags * 0.85 - 0.26) * saturate(body * 2.5);
                float3 looks = normalize(input.world - _WorldSpaceCameraPos);
                float through = pow(saturate(dot(looks, sun.direction)), 5.0);
                float3 side = normalize(cross(float3(0, 1, 0), looks)), up = cross(looks, side);
                float2 bump = d + (float2(Lump(at * 1.7 + 3.0), Lump(at * 1.7 + 13.0)) - 0.5) * (Is(Cloud) ? 0.7 : 1.1);
                float3 n = normalize(side * bump.x + up * bump.y - looks * (Is(Cloud) ? 1.1 : 0.35 + sqrt(body) * 0.6));
                float under = Is(Cloud) ? lerp(0.6, 1.0, smoothstep(0.0, 0.4, input.look.w + (rags - 0.5) * 0.35)) : lerp(0.8, 1.0, rags);
                half3 lit = _SignColour.rgb * under * (SampleSH((half3)n) + sun.color * (0.12 + 0.75 * saturate(dot(n, sun.direction) * 0.7 + 0.3) + 0.8 * through * (1.0 - alpha)));
                return half4(lerp(haze, lit, seen), alpha);
            }
            ENDHLSL
        }
    }
}
