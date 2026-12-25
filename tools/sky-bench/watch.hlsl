// The sky bench's watch over a flight (bench.mjs draw --watch): one dot a frame that says of the clouds' traced picture and of the kept one how many dots (or their rays) are no number or without end, and the greatest number in each.
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

Texture2D<float4> _WatchTraced;
Texture2D<float4> _WatchKept;
Texture2D<float4> _WatchRaysTraced;
Texture2D<float4> _WatchRaysKept;

void Watched(Texture2D<float4> seen, Texture2D<float4> rays, out float bad, out float most)
{
    uint width, height;
    seen.GetDimensions(width, height);
    bad = 0.0;
    most = 0.0;
    [loop] for (uint i = 0; i < width * height; i++)
    {
        float4 c = seen.Load(int3(i % width, i / width, 0));
        bool4 wrong = (asuint(c) & 0x7f800000u) == 0x7f800000u;
        bool2 raysWrong = (asuint(rays.Load(int3(i % width, i / width, 0)).rg) & 0x7f800000u) == 0x7f800000u;
        if (any(wrong) || any(raysWrong)) bad += 1.0;
        else most = max(most, max(c.r, max(c.g, c.b)));
    }
}

float4 BenchWatch(float4 at : SV_POSITION) : SV_Target
{
    float2 traced, kept;
    Watched(_WatchTraced, _WatchRaysTraced, traced.x, traced.y);
    Watched(_WatchKept, _WatchRaysKept, kept.x, kept.y);
    return float4(traced, kept);
}
