// The sky bench's stand-in for CloudPass.shader's LandLit pass (-find-the-way): the light an island throws on its own cloud's belly, by the pass's own sums (LandLit.hlsl), laid over the drawn sky here since the bench has no blend state.
#include "SkyCommon.hlsl"
#include "LandLit.hlsl"

TEXTURE2D(_BenchSky); SAMPLER(sampler_BenchSky);
TEXTURE2D(_BenchClouds); SAMPLER(sampler_BenchClouds);
TEXTURE2D(_BenchSeen); SAMPLER(sampler_BenchSeen);

float4 BenchLandLit(float4 at : SV_POSITION, float3 direction : TEXCOORD0) : SV_Target
{
    float3 d = normalize(direction);
    bool inside;
    float2 uv = ViewUV(d, _CloudViewRight, _CloudViewUp, _CloudViewForward, _CloudViewTan, inside);
    float4 sky = LOAD_TEXTURE2D(_BenchSky, int2(at.xy));
    if (!inside || d.y < 0.002) return sky;
    float cloud = LandLitBelly(SAMPLE_TEXTURE2D_LOD(_BenchClouds, sampler_BenchClouds, uv, 0));
    return float4(sky.rgb * lerp(1.0, LandLitTint(d, SAMPLE_TEXTURE2D_LOD(_BenchSeen, sampler_BenchSeen, uv, 0).g * 1000.0), cloud), sky.a);
}
