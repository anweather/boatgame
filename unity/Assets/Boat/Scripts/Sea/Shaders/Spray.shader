// Spray and rain (Spray.cs): soft round specks, or with -foam-torn thin puffs torn to rags as they age (_TORN, SprayTorn.cs), lit by the sun and the sky, by night no brighter than a shade over the night's own haze behind them (lit as the ground is, they stood in the dark as pale discs), drawn over the sea; far crest spray as thin torn wisps along their flight that fade into the air; clouds of spray and cliff plumes (SprayClouds.cs) as lumpy soft puffs, brightest with the sun behind them and lit by lightning; rain and its sheets drawn as streaks along their fall, each parallel to the view so none fan out from a point.
Shader "Boat/Spray"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "Spray"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #define AIR_LOOKS
            #pragma multi_compile_local_vertex _ _FALLING _CLOUD _TORN
            #pragma multi_compile_local_fragment _ _MIST _CLOUD _TORN
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            float4 _SeaFlash;
            float4 _NearFade;
            float4 _Fall;
            float4 _Night;
            static const half NightSpray = 1.25;
            #include "FoamByLowSun.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color : COLOR;
                float4 uv : TEXCOORD0;
                float2 centerAndSize : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                float airDist : TEXCOORD1;
                half nearby : TEXCOORD2;
            #if defined(_TORN)
                float2 own : TEXCOORD3;
            #endif
            };

            half3 ByNight(half3 lit, half3 moon, float3 world)
            {
                return lerp(lit, HazeToward(world - _WorldSpaceCameraPos) * NightSpray + moon, saturate(_Night.x));
            }

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(input.positionOS.xyz);
            #if defined(_FALLING)
                float3 center = TransformObjectToWorld(float3(input.uv.zw, input.centerAndSize.x));
                float width = input.centerAndSize.y;
                float3 facing = -UNITY_MATRIX_V[2].xyz;
                float3 along = _Fall.xyz - dot(_Fall.xyz, facing) * facing;
                float sweep = length(along) * _Fall.w;
                float3 alongWay = sweep > 1e-4 ? normalize(along) : UNITY_MATRIX_V[1].xyz;
                float3 acrossWay = normalize(cross(facing, alongWay));
                world = center + alongWay * ((input.uv.y - 0.5) * (sweep + width)) + acrossWay * ((input.uv.x - 0.5) * width);
            #endif
                o.positionCS = BentClip(world);
                o.nearby = _NearFade.y > 0.0 ? saturate((distance(world, _WorldSpaceCameraPos) - _NearFade.x) / _NearFade.y) : 1.0;
            #if defined(_CLOUD)
                Light sun = GetMainLight();
                half behind = pow(saturate(dot(normalize(world - _WorldSpaceCameraPos), sun.direction)), 4.0);
                half3 lit = ByNight(sun.color * (0.4 + 0.9 * behind) + SampleSH(half3(0, 1, 0)) * 2.3, sun.color * (0.4 + 0.9 * behind), world) + _SeaFlash.rgb * 1.2;
            #else
                half3 lit = ByNight(GetMainLight().color * 0.45 + SampleSH(half3(0, 1, 0)) * 1.5, GetMainLight().color * 0.45, world) + _SeaFlash.rgb * 0.5;
            #endif
            #if defined(_TORN)
                Light low = GetMainLight();
                lit = FoamLitLow(lit, SampleSH(half3(0, 1, 0)), low.color, 0.5 * dot(normalize(world - _WorldSpaceCameraPos), low.direction), low.direction.y);
            #endif
                o.color = half4(input.color.rgb * lit, input.color.a);
                o.uv = input.uv.xy;
            #if defined(_TORN)
                o.own = input.uv.zw;
            #endif
                o.airDist = length(world - _WorldSpaceCameraPos);
                return o;
            }

            float Lump(float2 at)
            {
                float2 i = floor(at), f = frac(at);
                float2 u = f * f * (3.0 - 2.0 * f);
                float a = frac(sin(dot(i, float2(127.1, 311.7))) * 43758.5453);
                float b = frac(sin(dot(i + float2(1, 0), float2(127.1, 311.7))) * 43758.5453);
                float c = frac(sin(dot(i + float2(0, 1), float2(127.1, 311.7))) * 43758.5453);
                float e = frac(sin(dot(i + float2(1, 1), float2(127.1, 311.7))) * 43758.5453);
                return lerp(lerp(a, b, u.x), lerp(c, e, u.x), u.y);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 d = input.uv - 0.5;
            #if defined(_CLOUD)
                half lumps = Lump(input.uv * 4.0) * 0.6 + Lump(input.uv * 9.0 + 5.3) * 0.4;
                half body = saturate(1.0 - dot(d, d) * 4.0 * (1.3 - 0.6 * lumps));
                return half4(AiredBy(input.color.rgb, input.airDist), input.color.a * body * body * (0.45 + 0.75 * lumps) * input.nearby);
            #elif defined(_TORN)
                float2 at = float2(input.uv.x * 3.0, input.uv.y * 2.2) + input.own.x * float2(61.0, 37.0);
                half rags = Lump(at) * 0.5 + Lump(at * 2.3 + 7.1) * 0.3 + Lump(at * 5.1 + 3.7) * 0.2;
                half body = saturate(1.0 - dot(d, d) * 4.0);
                half whole = smoothstep(0.0, 0.28, body * (0.35 + rags) - 0.42 - 0.28 * input.own.y);
                half farther = lerp(1.0, 0.45, saturate((input.airDist - 40.0) / 110.0));
                return half4(AiredBy(input.color.rgb, input.airDist), input.color.a * whole * farther * input.nearby);
            #elif defined(_MIST)
                half across = saturate(1.0 - d.y * d.y * 4.0);
                half along = saturate(1.0 - d.x * d.x * 4.0);
                half wisp = across * across * across * along;
                half thins = lerp(1.0, 0.45, saturate((input.airDist - 40.0) / 110.0));
                return half4(AiredBy(input.color.rgb, input.airDist), input.color.a * wisp * thins * input.nearby);
            #else
                half soft = saturate(1.0 - dot(d, d) * 4.0);
                return half4(AiredBy(input.color.rgb, input.airDist), input.color.a * soft * soft * input.nearby);
            #endif
            }
            ENDHLSL
        }
    }
}
