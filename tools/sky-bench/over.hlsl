// The sky bench's stand-in for CloudPass.shader's Over pass (-cloud-sea, the eye above the clouds): the kept clouds laid over the drawn sky under the horizon by the same sums, read and blended here since the bench has no blend state and no depth.
#include "SkyCommon.hlsl"

TEXTURE2D(_BenchSky); SAMPLER(sampler_BenchSky);
TEXTURE2D(_BenchClouds); SAMPLER(sampler_BenchClouds);

float4 BenchOver(float4 at : SV_POSITION, float3 direction : TEXCOORD0) : SV_Target
{
    float3 d = normalize(direction);
    bool inside;
    float2 uv = ViewUV(d, _CloudViewRight, _CloudViewUp, _CloudViewForward, _CloudViewTan, inside);
    float4 sky = _BenchSky.Load(int3(at.xy, 0));
    if (!SeaOfCloudSeen() || !UnderTheHorizon(d - float3(0.0, SeaOverReachesUp, 0.0))) return sky;
    float start, end;
    if (!CloudLayerAlong(float3(0.0, Earth + _WorldSpaceCameraPos.y, 0.0), d, start, end)) return sky;
    float4 c = SAMPLE_TEXTURE2D_LOD(_BenchClouds, sampler_BenchClouds, uv, 0);
    float shown = saturate(_CloudSea);
    return float4(c.rgb * shown + sky.rgb * lerp(1.0, c.a, shown), 1.0);
}
