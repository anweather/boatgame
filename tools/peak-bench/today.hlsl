// What the game draws of the clouds over land with no mountain's keyword on, for the peak bench's pictures from before: CloudPass.shader's Over by the same sums (the eye over the clouds' floor alone): the kept clouds under the horizon laid over whatever stands beyond where the look enters the clouds.
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "SkyCommon.hlsl"

TEXTURE2D(_BenchLit);
TEXTURE2D(_BenchDeep);
TEXTURE2D(_BenchClouds); SAMPLER(sampler_BenchClouds);
float4 _CloudSolidSize;

float4 Today(float4 at : SV_POSITION) : SV_Target
{
    int3 pixel = int3(at.xy, 0);
    float4 lit = float4(_BenchLit.Load(pixel).rgb, 1.0);
    float raw = _BenchDeep.Load(pixel).r, start, end;
    float2 uv = float2(at.x, _CloudSolidSize.y - at.y) * _CloudSolidSize.zw;
    float3 d = ViewDirection(uv);
    if (raw <= 1.0e-9 || !SeaOfCloudSeen() || !UnderTheHorizon(d - float3(0.0, SeaOverReachesUp, 0.0))) return lit;
    if (!CloudLayerAlong(float3(0.0, Earth + _WorldSpaceCameraPos.y, 0.0), d, start, end)) return lit;
    if (1.0 / ((_ZBufferParams.z * raw + _ZBufferParams.w) * max(dot(d, _CloudViewForward), 0.05)) < max(start, 1.0)) return lit;
    float4 c = SAMPLE_TEXTURE2D_LOD(_BenchClouds, sampler_BenchClouds, uv, 0);
    return float4(c.rgb + lit.rgb * c.a, 1.0);
}
