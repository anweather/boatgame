// The tone curve of our own (#1113, ToneCurve): after the glow, the brightest channel held under white by a soft shoulder from ToneCurve.Knee with the colour scaled with it, so a hue is kept and nothing clips; past white the colour eases toward a cream white of the same height (ToneCurve.WhiteSpread), so a fire's core rolls white and its rim stays orange. The low sun's deepened darks (SunsetBlue) fall on the sky and the sea, not on what stands over the water near by (OnTheLand, by the scene's depth): the land has its own shade. Land behind the cloud on its own peak counts as the sky behind that cloud, by as much as the cloud hides it (CapBefore, asked only while the sun is low and only where land stands in the cloud's box).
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
            #pragma multi_compile_fragment _ NIGHT_EYE
            #pragma multi_compile_fragment _ DARK_PLACES
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "../../Air/Shaders/Air.hlsl"

            TEXTURE3D(_CloudShape); SAMPLER(sampler_CloudShape);
            float _CloudDensity;
            #include "PeakCapForm.hlsl"

            float _ToneKnee;
            float _ToneWhiteSpread;
            float4 _SunsetBlue;
            float _LandOver;
            #if defined(NIGHT_EYE)
            float4 _NightEye;
            static const float3 AsRodsSee = float3(0.62, 0.86, 1.5);

            float3 WithoutColour(float3 c)
            {
                float bright = dot(c, float3(0.06, 0.62, 0.32));
                return lerp(c, bright * AsRodsSee, _NightEye.x * (1.0 - smoothstep(_NightEye.y, _NightEye.z, bright)));
            }
            #endif
            #ifdef DARK_PLACES
            float _EyeOpens, _EyeBlackness;
            #endif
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
                float3 unbent = float3(from.x, from.y + WorldDrop(length(from.xz)), from.z);
                float land = smoothstep(-WaterLine, WaterLine, _WorldSpaceCameraPos.y + unbent.y - _LandOver) * (1.0 - smoothstep(LandTill, LandGone, length(from)));
                [branch] if (land > 0.0 && _PeakCapAt.w > 0.0) land *= 1.0 - CapBefore(unbent);
                return land;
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
                #if defined(NIGHT_EYE)
                c = WithoutColour(c);
                #endif
                #ifdef DARK_PLACES
                c *= _EyeOpens;
                float dim = max(c.r, max(c.g, c.b));
                c *= dim / max(dim + _EyeBlackness, 1e-5);
                #endif
                float m = max(c.r, max(c.g, c.b));
                float k = _ToneKnee;
                float held = m <= k ? m : k + (1.0 - k) * (1.0 - exp(-(m - k) / (1.0 - k)));
                float3 kept = m > 1e-5 ? c * (held / m) : c;
                float toWhite = m <= 1.0 ? 0.0 : 1.0 - exp(-(m - 1.0) / _ToneWhiteSpread);
                return half4(lerp(kept, held.xxx, toWhite), 1.0);
            }
            ENDHLSL
        }
    }
}
