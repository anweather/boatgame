// The sky bench's stand-in for CloudPass.shader's Over pass (-cloud-sea, the eye above the clouds): the kept clouds laid over the drawn sky under the horizon by the same sums, read and blended here since the bench has no blend state and no depth. With _BenchSea a plain sea stands in the holes: the sky's own light given back by its slant, the sun's glitter, and the air before it.
#include "SkyCommon.hlsl"

TEXTURE2D(_BenchSky); SAMPLER(sampler_BenchSky);
TEXTURE2D(_BenchClouds); SAMPLER(sampler_BenchClouds);

float _BenchSea;
static const float SeaClearAir = 60000.0, SeaRough = 0.09;

float3 PlainSea(float3 d, float3 seen)
{
    float away = Enter(float3(0.0, Earth + _WorldSpaceCameraPos.y, 0.0), d, Earth);
    if (away < 0.0) return seen;
    float3 sun = normalize(_SunDirection);
    float2 at = _WorldSpaceCameraPos.xz + d.xz * away;
    float slant = pow(1.0 - saturate(-d.y), 5.0), least = 0.02 + 0.98 * slant * 0.5;
    float3 up = normalize(float3(d.x, max(-d.y, 0.12), d.z)), half_ = normalize(sun - d), sky = Atmosphere(up, sun, 0.0);
    float glitter = exp(-dot(half_.xz, half_.xz) / (SeaRough * max(half_.y * half_.y, 1e-3))) * smoothstep(-0.02, 0.05, sun.y);
    float shade = 1.0, cast = 0.0;
    float2 toSun = at + sun.xz / max(sun.y, 0.12) * (_CloudBase + 200.0);
    float whole, open = CastShare(toSun, whole);
    [branch] if (open > 0.0)
    {
        [loop] for (int k = 0; k < 9; k++)
        {
            float local;
            float2 near = toSun + (float2(k % 3, k / 3) - 1.0) * 260.0;
            cast += FloorDensity(float3(near.x + _CloudWind.x + _CloudBy.x, _CloudBase + 220.0 - _CloudWind.y * 0.3, near.y + _CloudWind.z + _CloudBy.z), 220.0, 40000.0, whole, local) / (9.0 * FloorDense);
        }
        shade = 1.0 - 0.8 * cast * open;
    }
    float3 water = float3(0.012, 0.075, 0.15) * saturate(dot(_AmbientTop, Luminance709) * 6.0) * smoothstep(-0.16, 0.25, sun.y) * lerp(0.45, 1.0, shade);
    return lerp(HazeToward(d), lerp(water, sky, least) + SunAt(0.0, sun) * glitter * 0.3 * shade, exp(-away / SeaClearAir));
}

float4 BenchOver(float4 at : SV_POSITION, float3 direction : TEXCOORD0) : SV_Target
{
    float3 d = normalize(direction);
    bool inside;
    float2 uv = ViewUV(d, _CloudViewRight, _CloudViewUp, _CloudViewForward, _CloudViewTan, inside);
    float4 sky = _BenchSky.Load(int3(at.xy, 0));
    [branch] if (_BenchSea > 0.0 && UnderTheHorizon(d)) sky.rgb = PlainSea(d, sky.rgb);
    if (!SeaOfCloudSeen() || !UnderTheHorizon(d - float3(0.0, SeaOverReachesUp, 0.0))) return sky;
    float start, end;
    if (!CloudLayerAlong(float3(0.0, Earth + _WorldSpaceCameraPos.y, 0.0), d, start, end)) return sky;
    float4 c = SAMPLE_TEXTURE2D_LOD(_BenchClouds, sampler_BenchClouds, uv, 0);
    float shown = saturate(_CloudSea);
    return float4(c.rgb * shown + sky.rgb * lerp(1.0, c.a, shown), 1.0);
}
