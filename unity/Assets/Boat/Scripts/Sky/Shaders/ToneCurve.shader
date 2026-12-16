// The tone curve of our own (#1113, ToneCurve.Ours): after the glow, the brightest channel held under white by a soft shoulder from ToneCurve.Knee with the colour scaled with it, so a hue is kept and nothing clips; past white the colour eases toward a cream white of the same height (ToneCurve.WhiteSpread), so a fire's core rolls white and its rim stays orange.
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

            half4 Frag(Varyings input) : SV_Target
            {
                float3 c = max(SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, input.texcoord).rgb, 0.0);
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
