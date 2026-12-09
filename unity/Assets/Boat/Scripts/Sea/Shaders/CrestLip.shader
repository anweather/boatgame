// The lip of a breaking crest (CrestLips.cs, B161): a thin sheet of water thrown forward over the crest's face and curling down it, green where the light comes through it and white where it tears to foam at its tip, lit by the sun and the sky and lightning, in the air's haze.
Shader "Boat/CrestLip"
{
    Properties
    {
        _Water ("Water", Color) = (0.03, 0.13, 0.14, 1)
        _Through ("Light through the sheet", Color) = (0.1, 0.42, 0.36, 1)
        _Foam ("Foam", Color) = (0.93, 0.96, 0.96, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-10" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "CrestLip"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite On
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            half4 _Water, _Through, _Foam;
            float4 _SeaFlash;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                float3 world : TEXCOORD1;
                float3 normal : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.world = TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(input.normalOS);
                o.color = input.color;
                o.uv = input.uv;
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

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                float3 view = normalize(_WorldSpaceCameraPos - input.world);
                float3 n = normalize(input.normal) * (front ? 1.0 : -1.0);
                Light sun = GetMainLight();
                half3 sky = SampleSH(half3(0, 1, 0));
                half facing = saturate(dot(n, sun.direction));
                half through = pow(saturate(dot(-view, sun.direction)), 3.0) * 0.8 + 0.25;
                half3 water = _Water.rgb * (sky * 1.4 + sun.color * facing * 0.6) + _Through.rgb * (sun.color * through * 0.5 + sky * 0.35);
                half fresnel = pow(1.0 - saturate(abs(dot(n, view))), 4.0);
                water += sky * fresnel * 0.6;
                float t = input.uv.y;
                half torn = Lump(float2(input.uv.x * 0.9, t * 3.0)) * 0.6 + Lump(float2(input.uv.x * 2.7 + 3.1, t * 7.0)) * 0.4;
                half foam = saturate((t - 0.2 - 0.3 * torn) * 3.0 + input.color.g * 0.7 - 0.2);
                half3 white = _Foam.rgb * (sky * 1.7 + sun.color * 0.5);
                half3 color = lerp(water, white, foam) + _SeaFlash.rgb * (0.3 + 0.7 * foam);
                half edge = saturate((1.0 - t) * 6.0) * saturate(t * 8.0 + 0.2);
                half ragged = saturate(1.0 - saturate((t - 0.82) * 6.0) * (1.0 - torn * 1.4));
                half alpha = input.color.a * edge * ragged * lerp(0.92, 0.8, foam);
                return half4(AiredBy(color, length(input.world - _WorldSpaceCameraPos)), alpha);
            }
            ENDHLSL
        }
    }
}
