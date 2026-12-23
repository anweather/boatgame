// The tone curve of our own (#1113, ToneCurve): after the glow, the brightest channel held under white by a soft shoulder from ToneCurve.Knee with the colour scaled with it, so a hue is kept and nothing clips; past white the colour eases toward a cream white of the same height (ToneCurve.WhiteSpread), so a fire's core rolls white and its rim stays orange.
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

            float _ToneKnee;
            float _ToneWhiteSpread;
            float4 _SunsetBlue;
            static const float Richer = 1.4, OverheadEased = 0.7, OverheadFrom = 0.05, OverheadWhole = 0.34;

            float Overhead(float2 pixel)
            {
                float3 look = ComputeWorldSpacePosition(pixel / _ScaledScreenParams.xy, 0.5, UNITY_MATRIX_I_VP) - _WorldSpaceCameraPos;
                return smoothstep(OverheadFrom, OverheadWhole, look.y / max(length(look), 1e-4));
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 c = max(SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, input.texcoord).rgb, 0.0);
                float share = saturate(dot(c, float3(0.2126, 0.7152, 0.0722)) / max(_SunsetBlue.z, 1e-3));
                [branch] if (_SunsetBlue.y > 0.0)
                {
                    float3 spread = pow(max(c / max(max(c.r, max(c.g, c.b)), 1e-5), 1e-4), _SunsetBlue.y * Richer * (1.0 - share));
                    c *= spread * max(pow(max(share, 1e-5), _SunsetBlue.y * (1.0 - OverheadEased * Overhead(input.positionCS.xy))), _SunsetBlue.w);
                }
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
