// The forest island's falling and running water (B151, WaterfallStep): _Kind 0 the falling sheet, white streaks running down it on the world's clock; 1 the pool, dark still water that takes the sky's light at a low angle, white where the fall strikes it and rings spreading from there; 2 the stream, the same water running down its bed, streaked white where it runs steep; lit by the sky and the sun as they are now, and hazed with distance.
Shader "Boat/Falls Water"
{
    Properties
    {
        [HideInInspector] _Kind ("", Float) = 0
    }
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 color : COLOR; float2 uv : TEXCOORD0; float4 more : TEXCOORD1; };
            struct Varyings { float4 positionCS : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; float4 more : TEXCOORD1; float3 world : TEXCOORD2; float3 normal : TEXCOORD3; };

            float _Kind, _FallsClock;
            float4 _FallsFoot, _SunDirection;

            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }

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
                o.normal = TransformObjectToWorldNormal(v.normalOS);
                o.color = v.color;
                o.uv = v.uv;
                o.more = v.more;
                return o;
            }

            half3 Lit(half3 albedo, float3 n)
            {
                float3 sun = normalize(_SunDirection.xyz);
                half3 sky = SampleSH(half3(0, 1, 0));
                return albedo * (sky * 1.1 + _MainLightColor.rgb * (0.35 + 0.4 * saturate(abs(dot(n, sun)))));
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float clock = _FallsClock;
                float far = length(i.world - _WorldSpaceCameraPos);
                float3 view = (i.world - _WorldSpaceCameraPos) / max(far, 1e-3);
                if (_Kind < 0.5)
                {
                    float run = i.uv.y - clock * 7.0;
                    float streaks = Noise(float2(i.uv.x * 2.2, run * 0.35)) * 0.6 + Noise(float2(i.uv.x * 6.0, run * 1.1)) * 0.4;
                    float white = saturate(0.4 + 1.4 * (streaks - 0.45) + 0.4 * i.more.x);
                    half3 c = Lit(lerp(half3(0.55, 0.66, 0.68), half3(0.95, 0.97, 0.98), white), normalize(i.normal));
                    float a = i.color.a * saturate(0.3 + 0.95 * streaks + 0.3 * i.more.x);
                    return half4(AiredBy(c, far), a);
                }
                float facing = saturate(-view.y);
                float glance = pow(1.0 - facing, 4.0);
                half3 sky = SampleSH(half3(0, 1, 0)) * 1.15;
                half3 deep = half3(0.03, 0.06, 0.05) * (sky + _MainLightColor.rgb * 0.3);
                half3 water = lerp(deep, sky * 0.32, 0.05 + 0.4 * glance);
                float foam;
                if (_Kind < 1.5)
                {
                    float r = distance(i.world.xz, _FallsFoot.xy);
                    float ang = atan2(i.world.z - _FallsFoot.y, i.world.x - _FallsFoot.x);
                    float rings = Noise(float2(r * 1.4 - clock * 2.2, ang * 3.0)) * Noise(float2(r * 0.5 - clock * 0.8, ang * 7.0 + 3.0));
                    foam = saturate(exp(-r / _FallsFoot.z) * 1.2 + rings * exp(-r / 3.0) * 0.9 - 0.25);
                }
                else
                {
                    float run = i.uv.y - clock * 1.6;
                    float streaks = Noise(float2(i.uv.x * 2.5, run * 0.5)) * Noise(float2(i.uv.x * 5.0 + 7.0, run * 1.3));
                    foam = saturate(streaks * (0.35 + 2.4 * i.more.x) - 0.1 + 0.45 * i.more.x * i.more.x);
                }
                half3 c = lerp(water, Lit(half3(0.92, 0.95, 0.96), float3(0, 1, 0)), foam);
                float a = i.color.a * lerp(0.82 + 0.15 * glance, 0.95, foam);
                return half4(AiredBy(c, far), a);
            }
            ENDHLSL
        }
    }
}
