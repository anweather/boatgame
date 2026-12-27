// Where a direction lies in the small picture of the light of the cloud on a peak (_PeakLights, PeakCap.shader's second pass), and back: the whole
// ball of directions folded onto a square, straight up in its middle.
#ifndef BOAT_PEAK_WAY
#define BOAT_PEAK_WAY

static const float PeakWayTexels = 768.0;

float2 PeakWayFolded(float2 p)
{
    return (1.0 - abs(p.yx)) * float2(p.x < 0.0 ? -1.0 : 1.0, p.y < 0.0 ? -1.0 : 1.0);
}

float2 PeakWayTo(float3 d)
{
    float2 p = d.xz / (abs(d.x) + abs(d.y) + abs(d.z));
    return (d.y < 0.0 ? PeakWayFolded(p) : p) * 0.5 + 0.5;
}

float3 PeakWayAt(float2 uv)
{
    float2 p = uv * 2.0 - 1.0;
    float up = 1.0 - abs(p.x) - abs(p.y);
    if (up < 0.0) p = PeakWayFolded(p);
    return normalize(float3(p.x, up, p.y));
}

#endif
