// The clouds traced at low resolution and kept from frame to frame (CloudFeature; the technique is the
// shipped one, reports/Realistic sky and weather.md, phase 2):
//   0 Trace: march the clouds and the rain for each texel of a half-resolution view, starting each
//     march at a different offset every frame (an animated interleaved-gradient pattern: fixed, not
//     random, so it doesn't break D2);
//   1 Resolve: blend the new trace into what was kept, found where it was last frame by the camera's
//     turning alone (the sky is at infinity), clamped to the new frame's neighbourhood so moving clouds
//     don't smear. The grain averages out; the skybox (Sky.shader) looks the result up by direction.
Shader "Hidden/Boat/Cloud Pass"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off
        ZTest Always

        HLSLINCLUDE
        #pragma target 3.5
        #include "SkyCommon.hlsl"

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float2 uv : TEXCOORD0;
        };

        Varyings Vert(uint id : SV_VertexID)
        {
            Varyings o;
            o.positionCS = GetFullScreenTriangleVertexPosition(id);
            o.uv = GetFullScreenTriangleTexCoord(id);
            return o;
        }

        float _CloudFrame;
        ENDHLSL

        Pass
        {
            Name "Trace"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Trace

            float4 Trace(Varyings i) : SV_Target
            {
                float3 d = ViewDirection(i.uv);
                float3 sun = normalize(_SunDirection);
                // Jimenez's interleaved gradient noise, moved on each frame.
                float2 pixel = i.positionCS.xy + _CloudFrame * 5.588238;
                float jitter = frac(52.9829189 * frac(dot(pixel, float2(0.06711056, 0.00583715))));
                float3 air = Atmosphere(normalize(float3(d.x, max(d.y, 0.0), d.z)), sun);
                return CloudsAndRain(d, sun, i.positionCS.xy, jitter, air);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Resolve"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Resolve

            TEXTURE2D(_CloudTraced); SAMPLER(sampler_CloudTraced);
            TEXTURE2D(_CloudHistory); SAMPLER(sampler_CloudHistory);
            float4 _CloudTexel;   // 1 / width, 1 / height
            float _CloudBlend;    // how much of the new frame goes in
            float _CloudHistoryValid;

            float4 Resolve(Varyings i) : SV_Target
            {
                float4 now = SAMPLE_TEXTURE2D_LOD(_CloudTraced, sampler_CloudTraced, i.uv, 0);
                if (_CloudHistoryValid < 0.5) return now;
                // The new frame's neighbourhood: the kept value may not leave it.
                float4 lo = now, hi = now;
                [unroll] for (int y = -1; y <= 1; y++)
                [unroll] for (int x = -1; x <= 1; x++)
                {
                    float4 n = SAMPLE_TEXTURE2D_LOD(_CloudTraced, sampler_CloudTraced, i.uv + float2(x, y) * _CloudTexel.xy, 0);
                    lo = min(lo, n);
                    hi = max(hi, n);
                }
                bool inside;
                float2 before = ViewUV(ViewDirection(i.uv), _PrevViewRight, _PrevViewUp, _PrevViewForward, _PrevViewTan, inside);
                if (!inside) return now;
                float4 kept = clamp(SAMPLE_TEXTURE2D_LOD(_CloudHistory, sampler_CloudHistory, before, 0), lo, hi);
                return lerp(kept, now, _CloudBlend);
            }
            ENDHLSL
        }
    }
}
