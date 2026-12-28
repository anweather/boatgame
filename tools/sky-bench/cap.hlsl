// The sky bench's stand-in for how PeakCap.shader is put on the screen: its box as one triangle over the whole picture, each corner far along its own look, the overcast's shade asked at each pixel, and the cap laid over the drawn sky as its blend state does, hidden where the bare island under it (the game's own heights, one plain colour) stands nearer than the cap begins, as the depth test hides it.
#include "SkyCommon.hlsl"
#define PEAK_STUFF _CloudShape
#define PEAK_SAMPLER sampler_CloudShape
#define _PeakDensity _CloudDensity
static float4 benchLights;
float4 PeakLights(float3 d) { return benchLights; }
#include "../../Air/Shaders/PeakCloud.hlsl"

TEXTURE2D(_BenchSky); SAMPLER(sampler_BenchSky);
TEXTURE2D(_BenchCap); SAMPLER(sampler_BenchCap);
TEXTURE2D(_BenchCapBegins); SAMPLER(sampler_BenchCapBegins);
TEXTURE2D(_PeakCapGround); SAMPLER(sampler_PeakCapGround);
float4 _PeakCapGroundAt;
static const int LandSteps = 400;
static const float3 LandGreen = float3(0.055, 0.085, 0.03);

float LandUp(float2 xz)
{
    float2 uv = (xz - _PeakCapGroundAt.xy) / (2.0 * _PeakCapGroundAt.z) + 0.5;
    float ground = any(uv < 0.0) || any(uv > 1.0) ? -50.0 : SAMPLE_TEXTURE2D_LOD(_PeakCapGround, sampler_PeakCapGround, uv, 0).r;
    float away = distance(xz, _WorldSpaceCameraPos.xz);
    return ground - away * away / (2.0 * Earth);
}

float LandMet(float3 d)
{
    float2 from = _WorldSpaceCameraPos.xz - _PeakCapGroundAt.xy, inverse = 1.0 / (abs(d.xz) < 1e-6 ? 1e-6 : d.xz);
    float2 a = (-_PeakCapGroundAt.z - from) * inverse, b = (_PeakCapGroundAt.z - from) * inverse, near = min(a, b), far = max(a, b);
    float start = max(max(near.x, near.y), 2.0), end = min(far.x, far.y), stride = (end - start) / LandSteps;
    if (end <= start) return -1.0;
    float lo = start;
    [loop] for (int i = 0; i <= LandSteps; i++)
    {
        float hi = start + stride * i;
        float3 p = _WorldSpaceCameraPos + d * hi;
        if (p.y < LandUp(p.xz))
        {
            [loop] for (int k = 0; k < 10; k++)
            {
                float mid = (lo + hi) * 0.5;
                p = _WorldSpaceCameraPos + d * mid;
                if (p.y < LandUp(p.xz)) hi = mid;
                else lo = mid;
            }
            return hi;
        }
        lo = hi;
    }
    return -1.0;
}

float4 BenchCapOver(float4 at : SV_POSITION, float3 direction : TEXCOORD0) : SV_Target
{
    float4 cap = _BenchCap.Load(int3(at.xy, 0)), sky = _BenchSky.Load(int3(at.xy, 0));
    benchLights = cap;
    float begins = _BenchCapBegins.Load(int3(at.xy, 0)).r;
    float3 d = normalize(direction), seen = sky.rgb;
    float met = _PeakCapGroundAt.z > 0.0 ? LandMet(d) : -1.0;
    if (met > 0.0)
    {
        float3 p = _WorldSpaceCameraPos + d * met, sun = normalize(_SunDirection);
        float e = 6.0;
        float3 n = normalize(float3(LandUp(p.xz - float2(e, 0)) - LandUp(p.xz + float2(e, 0)), 2.0 * e, LandUp(p.xz - float2(0, e)) - LandUp(p.xz + float2(0, e))));
        seen = AiredToward(PeakClouded(LandGreen * (SunAt(p.y, sun) * saturate(dot(n, sun)) * _SunDim + _AmbientTop * (0.6 + 0.4 * n.y)), p), p);
        if (p.y < 0.0) seen = sky.rgb;
        else if (begins > met) cap = 0.0;
        if (SeaOfCloudSeen() && d.y < 0.0 && FloorMet(d) < met) seen = sky.rgb;
    }
    return float4(cap.rgb + seen * (1.0 - cap.a), 1.0);
}
