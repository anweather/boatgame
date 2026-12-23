// The clouds under the horizon laid over the sea, for an eye above the clouds' base (CloudPass.shader's Over pass, its sum and its bounds, without the depth test): the skybox's picture before it, a plain dark blue standing in for the sea, no waves or land.
Shader "Hidden/Sky Bench/Over"
{
    SubShader
    {
        Pass
        {
            HLSLPROGRAM
            #pragma vertex BenchVert
            #pragma fragment Over
            #include "SkyCommon.hlsl"

            TEXTURE2D(_BenchSky); SAMPLER(sampler_BenchSky);
            TEXTURE2D(_CloudsOver); SAMPLER(sampler_CloudsOver);
            static const float3 SeaStandsIn = float3(0.035, 0.075, 0.14);
            static const float SeaHazeReach = 45000.0;

            struct OverVaryings
            {
                float4 positionCS : SV_POSITION;
                float3 direction : TEXCOORD0;
            };

            float4 Over(OverVaryings i) : SV_Target
            {
                float3 d = normalize(i.direction);
                bool inside;
                float2 uv = ViewUV(d, _CloudViewRight, _CloudViewUp, _CloudViewForward, _CloudViewTan, inside);
                float3 behind = SAMPLE_TEXTURE2D_LOD(_BenchSky, sampler_BenchSky, i.positionCS.xy / _ScaledScreenParams.xy, 0).rgb;
                float3 o = float3(0.0, Earth + _WorldSpaceCameraPos.y, 0.0);
                float sea = Enter(o, d, Earth);
                if (UnderTheHorizon(d) && sea > 0.0) behind = lerp(behind, _AmbientTop * SeaStandsIn, exp(-sea / SeaHazeReach));
                float start, end;
                if (!SeaOfCloudSeen() || !UnderTheHorizon(d - float3(0.0, SeaOverReachesUp, 0.0)) || !CloudLayerAlong(o, d, start, end)) return float4(behind, 1.0);
                float4 c = SAMPLE_TEXTURE2D_LOD(_CloudsOver, sampler_CloudsOver, uv, 0);
                float shown = saturate(_CloudSea);
                return float4(c.rgb * shown + behind * lerp(1.0, c.a, shown), 1.0);
            }
            ENDHLSL
        }
    }
}
