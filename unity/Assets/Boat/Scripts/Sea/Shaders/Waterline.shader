// The waterline across the view (Waterline.cs, #1506): while the eye is within a hand or two of the surface, a sheet just past the near plane cuts the view where the water stands on it, the water's side drawn as the water (Underwater.hlsl) and the air's side as the sky's reflection probe, a bright wobbling edge between, and drops running down the air's side for a moment after coming up. Under it (Skin), where the sea has drawn nothing (its stencil's lowest bit unset) and the bed would show dry just over the line, the bed seen through the water.
Shader "Boat/Waterline"
{
    SubShader
    {
        Tags { "Queue" = "Overlay" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Name "Skin"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Stencil
            {
                Ref 1
                ReadMask 1
                Comp NotEqual
            }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #define AIR_LOOKS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"
            #include "Underwater.hlsl"

            float _SeaLevel, _SeaUnder;
            TEXTURE2D(_SeaSmall0); SAMPLER(sampler_SeaSmall0);
            #include "UnderClear.hlsl"
            #include "UnderLine.hlsl"

            struct Varyings { float4 positionCS : SV_POSITION; float3 world : TEXCOORD0; };

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                o.world = TransformObjectToWorld(positionOS);
                o.positionCS = _UnderClear.x > 0.0 && _SeaUnder > 1.5 ? TransformWorldToHClip(WorldBent(o.world)) : 0.0;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                return UnderSkin(i.world, GetNormalizedScreenSpaceUV(i.positionCS));
            }
            ENDHLSL
        }

        Pass
        {
            Name "Line"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #define AIR_LOOKS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Air/Shaders/Air.hlsl"
            #include "Underwater.hlsl"

            float _SeaLevel, _SeaUnder;
            TEXTURE2D(_SeaSmall0); SAMPLER(sampler_SeaSmall0);
            #include "UnderClear.hlsl"
            #include "UnderLine.hlsl"

            float4 _Waterline;
            float4 _WaterlineLook;
            static const float EdgeWide = 0.0012, EdgeBright = 0.55, WobbleHigh = 0.012, WobbleLong = 0.09, WobbleRate = 1.7;
            static const float AirSeenThrough = 0.92, WaterSeenThrough = 0.97, DropsAcross = 23.0, DropFall = 0.35;

            struct Varyings { float4 positionCS : SV_POSITION; float3 world : TEXCOORD0; float2 uv : TEXCOORD1; };

            Varyings Vert(float3 positionOS : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings o;
                o.world = TransformObjectToWorld(positionOS);
                o.positionCS = TransformWorldToHClip(WorldBent(o.world));
                o.uv = uv;
                return o;
            }

            float WaterAt(float3 p)
            {
                float2 off = p.xz - _WorldSpaceCameraPos.xz;
                float wobble = sin(dot(off, float2(0.8, 0.6)) / WobbleLong + _EffectTime * WobbleRate) * 0.6 + sin(dot(off, float2(-0.5, 0.87)) / (WobbleLong * 0.63) - _EffectTime * WobbleRate * 1.3) * 0.4;
                return _Waterline.x + dot(off, _Waterline.yz) + wobble * WobbleHigh;
            }

            float Drops(float2 uv)
            {
                float col = floor(uv.x * DropsAcross);
                float seed = frac(sin(col * 12.9898) * 43758.5453);
                float x = frac(uv.x * DropsAcross) - 0.5 - (seed - 0.5) * 0.5;
                float y = frac(uv.y + seed * 3.1 - _WaterlineLook.y * DropFall * (0.6 + seed));
                float head = exp(-(x * x) / 0.012 - (y - 0.5) * (y - 0.5) / 0.004);
                float trail = exp(-(x * x) / 0.004) * smoothstep(0.5, 0.75, y) * (1.0 - smoothstep(0.75, 1.0, y)) * 0.5;
                return saturate(head + trail) * step(0.45, seed);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                [branch] if (_UnderClear.x > 0.0) return UnderSheet(i.world, i.uv, GetNormalizedScreenSpaceUV(i.positionCS));
                float3 dir = normalize(i.world - _WorldSpaceCameraPos);
                float below = WaterAt(i.world) - i.world.y;
                float px = max(fwidth(below), 1e-5);
                float wet = smoothstep(-px, px, below);
                bool eyeUnder = _Waterline.w > 0.5;
                half3 water = UnderWater(dir, _EffectTime);
                half3 sky = DecodeHDREnvironment(SAMPLE_TEXTURECUBE_LOD(unity_SpecCube0, samplerunity_SpecCube0, dir, 1.0), unity_SpecCube0_HDR);
                float edge = exp(-below * below / (EdgeWide * EdgeWide));
                half3 colour;
                float alpha;
                if (eyeUnder)
                {
                    colour = sky;
                    alpha = (1.0 - wet) * AirSeenThrough;
                }
                else
                {
                    colour = water;
                    alpha = wet * WaterSeenThrough;
                }
                float drops = eyeUnder ? 0.0 : Drops(i.uv) * _WaterlineLook.x * (1.0 - wet);
                colour = lerp(colour, half3(0.85, 0.95, 1.0), saturate(edge * EdgeBright + drops * 0.5));
                alpha = saturate(max(alpha, max(edge * EdgeBright, drops * 0.6)));
                return half4(colour, alpha * _WaterlineLook.z);
            }
            ENDHLSL
        }
    }
}
