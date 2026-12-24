// The dots of the clouds' traced picture, and a low sun's rays at one of them: where a dot looks and how far along its ray it starts. CloudPass.shader draws the dots, Resources/Sky's jobs
// compute them (CloudsComputed.cs says which, #1647); both ask here, and TracedClouds.hlsl for the clouds, so the two pictures are one.
#ifndef BOAT_CLOUD_TRACED
#define BOAT_CLOUD_TRACED

float _CloudFrame;
float4 _CloudTexel;
float4 _CloudSparse;

static const float JitterStep = 0.618034;

float2 TracedSize() { return ceil(_CloudTexel.zw / _CloudSparse.z); }

float Scattered(float2 at)
{
    uint s = (uint)at.x + (uint)at.y * 65536u;
    s = s * 747796405u + 2891336453u;
    uint w = ((s >> ((s >> 28u) + 4u)) ^ s) * 277803737u;
    return ((w >> 22u) ^ w) * (1.0 / 4294967296.0);
}

float3 TracedRay(float2 block, out float2 whole, out float jitter)
{
    whole = block * _CloudSparse.z + _CloudSparse.xy;
    jitter = frac(Scattered(block) + _CloudFrame * JitterStep);
    SkyPixelSpread = 2.0 * _CloudViewTan.y * _CloudTexel.y;
    return ViewDirection((whole + 0.5) * _CloudTexel.xy);
}

float LowSunRaysTraced(float2 block)
{
    float2 whole;
    float jitter;
    float3 d = TracedRay(block, whole, jitter), sun = normalize(_SunDirection);
    if (!RaysSeen(d, sun)) return 1.0;
    DeckOnRay over;
    float3 air = UnderDeck(d, Atmosphere(d, sun), sun, true, over);
    return RaysShade(d, sun, jitter, air, over.shut);
}

#endif
