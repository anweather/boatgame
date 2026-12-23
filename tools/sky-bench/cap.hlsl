// The sky bench's stand-in for how PeakCap.shader is put on the screen: its box as one triangle over the whole picture, each corner far along its own look and the cap's light over it by its own vertex shader's sum, and the cap laid over the drawn sky as its blend state does; no peak stands in it and no overcast shades it.
#include "SkyCommon.hlsl"

TEXTURE2D(_BenchSky); SAMPLER(sampler_BenchSky);
TEXTURE2D(_BenchCap); SAMPLER(sampler_BenchCap);

float4 BenchCapOver(float4 at : SV_POSITION, float3 direction : TEXCOORD0) : SV_Target
{
    float4 cap = _BenchCap.Load(int3(at.xy, 0)), sky = _BenchSky.Load(int3(at.xy, 0));
    return float4(cap.rgb + sky.rgb * (1.0 - cap.a), 1.0);
}
