// The tone curve of our own (#1113, ToneCurve): after the glow, the brightest channel held under white by a soft shoulder from ToneCurve.Knee with the colour scaled with it, so a hue is kept and nothing clips; past white the colour eases toward a cream white of the same height (ToneCurve.WhiteSpread), so a fire's core rolls white and its rim stays orange. The low sun's deepened darks (SunsetBlue) fall on the sky and the sea, not on what stands over the water near by (OnTheLand, by the scene's depth): the land has its own shade. Last of all a grain of a step or less of the screen's 256 is laid in (Grained, #1740), for this is the last pass of ours before the picture is rounded off, first to the frame's own short numbers and then, with the glow added, to the screen: a dark sky is then drawn without stripes. The grain is even over the picture, comes of the pixel's place alone, so it stands still from frame to frame, and leaves black black.
Shader "Hidden/Boat/Tone Curve"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off Blend Off
        Pass
        {
            Name "Tone Curve"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            float _ToneKnee;
            float _ToneWhiteSpread;
            float4 _SunsetBlue;
            float _LandOver;
            static const float LandTill = 2500.0, LandGone = 7000.0, WaterLine = 0.3;
            static const float Richer = 1.4, OverheadEased = 0.7, OverheadFrom = 0.05, OverheadWhole = 0.34;

            float Overhead(float2 uv)
            {
                float3 look = normalize(mul((float3x3)UNITY_MATRIX_I_V, float3((uv * 2.0 - 1.0) / abs(float2(UNITY_MATRIX_P._m00, UNITY_MATRIX_P._m11)), -1.0)));
                return smoothstep(OverheadFrom, OverheadWhole, look.y);
            }

            float OnTheLand(float2 uv)
            {
                float depth = SampleSceneDepth(uv);
#if UNITY_REVERSED_Z
                if (depth <= 0.0) return 0.0;
#else
                if (depth >= 1.0) return 0.0;
                depth = lerp(UNITY_NEAR_CLIP_VALUE, 1.0, depth);
#endif
                float3 from = ComputeWorldSpacePosition(uv, depth, UNITY_MATRIX_I_VP) - _WorldSpaceCameraPos;
                float up = _WorldSpaceCameraPos.y + from.y + WorldDrop(length(from.xz)) - _LandOver;
                return smoothstep(-WaterLine, WaterLine, up) * (1.0 - smoothstep(LandTill, LandGone, length(from)));
            }

            static const float ScreenSteps = 255.0;

            float3 Grained(float3 c, float2 pixel)
            {
                float3 even = frac(52.9829189 * frac(dot(pixel, float2(0.06711056, 0.00583715)) + float3(0.0, 0.375, 0.71))) * 2.0 - 1.0;
                float3 grain = sign(even) * (1.0 - sqrt(max(1.0 - abs(even), 0.0)));
                float3 oneStep = max(2.2749 * pow(max(c, 1e-6), 0.5833), 1.0 / 12.92) / ScreenSteps;
                return c + grain * min(oneStep, c);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 c = max(SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, input.texcoord).rgb, 0.0);
                float share = saturate(dot(c, float3(0.2126, 0.7152, 0.0722)) / max(_SunsetBlue.z, 1e-3));
                [branch] if (_SunsetBlue.y > 0.0)
                {
                    float deepened = _SunsetBlue.y * (1.0 - OnTheLand(input.texcoord));
                    float3 spread = pow(max(c / max(max(c.r, max(c.g, c.b)), 1e-5), 1e-4), deepened * Richer * (1.0 - share));
                    c *= spread * max(pow(max(share, 1e-5), deepened * (1.0 - OverheadEased * Overhead(input.texcoord))), _SunsetBlue.w);
                }
                float m = max(c.r, max(c.g, c.b));
                float k = _ToneKnee;
                float held = m <= k ? m : k + (1.0 - k) * (1.0 - exp(-(m - k) / (1.0 - k)));
                float3 kept = m > 1e-5 ? c * (held / m) : c;
                float toWhite = m <= 1.0 ? 0.0 : 1.0 - exp(-(m - 1.0) / _ToneWhiteSpread);
                return half4(Grained(lerp(kept, held.xxx, toWhite), floor(input.positionCS.xy)), 1.0);
            }
            ENDHLSL
        }
    }
}
