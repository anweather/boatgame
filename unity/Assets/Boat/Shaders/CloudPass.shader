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
        float4 _CloudTexel;   // the kept picture: 1 / width, 1 / height, width, height
        float4 _CloudSparse;  // which pixel of each block is traced this frame (x, y), and the block's side (1: every pixel)

        // The traced picture's size (a block of the kept picture's pixels to each of its own).
        float2 TracedSize() { return ceil(_CloudTexel.zw / _CloudSparse.z); }
        ENDHLSL

        Pass
        {
            Name "Trace"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Trace

            float4 Trace(Varyings i) : SV_Target
            {
                // The pixel of the kept picture this one is traced for: this frame's one of its block.
                float2 whole = floor(i.uv * TracedSize()) * _CloudSparse.z + _CloudSparse.xy;
                float3 d = ViewDirection((whole + 0.5) * _CloudTexel.xy);
                if (d.y < _SeaHidesBelow - 0.02) return float4(0.0, 0.0, 0.0, 1.0);
                float3 sun = normalize(_SunDirection);
                // Jimenez's interleaved gradient noise, moved on each frame.
                float2 pixel = whole + 0.5 + _CloudFrame * 5.588238;
                float jitter = frac(52.9829189 * frac(dot(pixel, float2(0.06711056, 0.00583715))));
                float3 air = Atmosphere(normalize(float3(d.x, max(d.y, 0.0), d.z)), sun);
                return CloudsAndRain(d, sun, whole + 0.5, jitter, air);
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
            float _CloudBlend;    // how much of the new frame goes in
            float _CloudHistoryValid;

            float4 Resolve(Varyings i) : SV_Target
            {
                // This pixel's block in the traced picture, and whether this frame traced this very pixel.
                float2 size = TracedSize();
                float2 pixel = floor(i.uv * _CloudTexel.zw);
                float2 block = floor(pixel / _CloudSparse.z);
                bool traced = all(abs(pixel - block * _CloudSparse.z - _CloudSparse.xy) < 0.5);
                float4 now = SAMPLE_TEXTURE2D_LOD(_CloudTraced, sampler_CloudTraced, (block + 0.5) / size, 0);
                // (Where there is nothing kept to go by: the traced picture, smoothed up to size.)
                float4 rough = SAMPLE_TEXTURE2D_LOD(_CloudTraced, sampler_CloudTraced, ((pixel - _CloudSparse.xy) / _CloudSparse.z + 0.5) / size, 0);
                if (_CloudHistoryValid < 0.5) return rough;
                // The new frame's neighbourhood: the kept value may not leave it.
                float4 lo = now, hi = now;
                [unroll] for (int y = -1; y <= 1; y++)
                [unroll] for (int x = -1; x <= 1; x++)
                {
                    float4 n = SAMPLE_TEXTURE2D_LOD(_CloudTraced, sampler_CloudTraced, (block + 0.5 + float2(x, y)) / size, 0);
                    lo = min(lo, n);
                    hi = max(hi, n);
                }
                bool inside;
                float2 before = ViewUV(ViewDirection(i.uv), _PrevViewRight, _PrevViewUp, _PrevViewForward, _PrevViewTan, inside);
                if (!inside) return rough;
                float4 kept = clamp(SAMPLE_TEXTURE2D_LOD(_CloudHistory, sampler_CloudHistory, before, 0), lo, hi);
                // Traced anew this frame: some of the new goes in. Not its turn: it keeps what it had.
                return traced ? lerp(kept, now, _CloudBlend) : kept;
            }
            ENDHLSL
        }

        Pass
        {
            // The clouds' shadows from above (Sky.cs): for each place round the view, how much of the sun
            // gets through the clouds between it and the sun.
            Name "Shadow"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Shadow

            float4 _CloudShadowRect; // corner x, z; 1 / side

            float4 Shadow(Varyings i) : SV_Target
            {
                float3 sun = normalize(_SunDirection);
                if (sun.y < 0.06) return 1.0;
                float3 p = float3(_CloudShadowRect.x + i.uv.x / _CloudShadowRect.z, 2.0, _CloudShadowRect.y + i.uv.y / _CloudShadowRect.z);
                // Up the sun's ray through the cloud layer: close steps low down, where most cloud is.
                float depth = 0.0, height = _CloudBase + 80.0, step = 260.0;
                for (int j = 0; j < 7; j++)
                {
                    float l, s;
                    depth += Density(p + sun * ((height - p.y) / sun.y), -1.0, l, s) * step / sun.y;
                    height += step;
                    step *= 1.55;
                }
                // (Never quite black: the light that comes round and through a cloud.)
                return max(exp(-depth * _CloudDensity * 0.45), 0.2);
            }
            ENDHLSL
        }
    }
}
