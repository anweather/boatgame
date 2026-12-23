// The sea bench's own two passes: Behind lays the sky's picture down for the sea to be drawn over, and Probe turns the six pictures of the sky round the eye into the reflection probe the sea mirrors, seven roughnesses side by side, each the sky gathered through a GGX lobe as Unity gathers a probe's mips.
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

struct BenchWhole
{
    float4 positionCS : SV_POSITION;
    float2 uv : TEXCOORD0;
};

BenchWhole Whole(uint id : SV_VertexID)
{
    float2 corner = float2((id << 1) & 2, id & 2);
    BenchWhole o;
    o.positionCS = float4(corner * 2.0 - 1.0, 0.5, 1.0);
    o.uv = corner;
    return o;
}

TEXTURE2D(_BenchBehind);

float4 Behind(BenchWhole i) : SV_Target
{
    return float4(SAMPLE_TEXTURE2D_LOD(_BenchBehind, sampler_PointClamp, i.uv, 0).rgb, 1.0);
}

TEXTURE2D(_BenchFace0);
TEXTURE2D(_BenchFace1);
TEXTURE2D(_BenchFace2);
TEXTURE2D(_BenchFace3);
TEXTURE2D(_BenchFace4);
TEXTURE2D(_BenchFace5);

float2 OnFace(float3 way, float3 forward, float3 right, float3 up)
{
    float away = dot(way, forward);
    return float2(dot(way, right), -dot(way, up)) / away * 0.5 + 0.5;
}

float3 SkyToward(float3 way)
{
    float3 a = abs(way);
    if (a.y >= a.x && a.y >= a.z)
        return way.y > 0.0 ? SAMPLE_TEXTURE2D_LOD(_BenchFace4, sampler_LinearClamp, OnFace(way, float3(0, 1, 0), float3(1, 0, 0), float3(0, 0, -1)), 0).rgb
                           : SAMPLE_TEXTURE2D_LOD(_BenchFace5, sampler_LinearClamp, OnFace(way, float3(0, -1, 0), float3(1, 0, 0), float3(0, 0, 1)), 0).rgb;
    if (a.z >= a.x)
        return way.z > 0.0 ? SAMPLE_TEXTURE2D_LOD(_BenchFace0, sampler_LinearClamp, OnFace(way, float3(0, 0, 1), float3(1, 0, 0), float3(0, 1, 0)), 0).rgb
                           : SAMPLE_TEXTURE2D_LOD(_BenchFace2, sampler_LinearClamp, OnFace(way, float3(0, 0, -1), float3(-1, 0, 0), float3(0, 1, 0)), 0).rgb;
    return way.x > 0.0 ? SAMPLE_TEXTURE2D_LOD(_BenchFace1, sampler_LinearClamp, OnFace(way, float3(1, 0, 0), float3(0, 0, -1), float3(0, 1, 0)), 0).rgb
                       : SAMPLE_TEXTURE2D_LOD(_BenchFace3, sampler_LinearClamp, OnFace(way, float3(-1, 0, 0), float3(0, 0, 1), float3(0, 1, 0)), 0).rgb;
}

static const int BenchGathered = 512;

float4 Probe(BenchWhole i) : SV_Target
{
    float across = i.uv.x * BenchProbeLevels, level = floor(across);
    float2 at = float2(across - level, i.uv.y) * 2.0 - 1.0;
    float3 way = float3(at.x, 1.0 - abs(at.x) - abs(at.y), at.y);
    if (way.y < 0.0) way.xz = (1.0 - abs(way.zx)) * float2(way.x >= 0.0 ? 1.0 : -1.0, way.z >= 0.0 ? 1.0 : -1.0);
    way = normalize(way);
    if (level < 0.5) return float4(SkyToward(way), 1.0);
    float rough = saturate(1.7 / 1.4 - sqrt(2.89 / 1.96 - 2.8 / 1.96 * level / (BenchProbeLevels - 1.0)));
    float alpha = rough * rough;
    float3 side = normalize(cross(abs(way.y) < 0.99 ? float3(0, 1, 0) : float3(1, 0, 0), way)), over = cross(way, side);
    float3 sum = 0.0;
    float weight = 0.0;
    for (int k = 0; k < BenchGathered; k++)
    {
        float u = (k + 0.5) / BenchGathered, v = reversebits((uint)k) * 2.3283064365386963e-10;
        float c = sqrt((1.0 - u) / (1.0 + (alpha * alpha - 1.0) * u)), s = sqrt(1.0 - c * c);
        float3 h = side * (s * cos(2.0 * PI * v)) + over * (s * sin(2.0 * PI * v)) + way * c;
        float3 l = 2.0 * dot(way, h) * h - way;
        float nl = dot(way, l);
        if (nl <= 0.0) continue;
        sum += SkyToward(l) * nl;
        weight += nl;
    }
    return float4(sum / max(weight, 1e-4), 1.0);
}
