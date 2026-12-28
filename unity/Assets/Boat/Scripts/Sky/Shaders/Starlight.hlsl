// A cloud by starlight alone (with -cloud-fluff, no moon up): a soft place with no stars in it, a shade darker at its foot and lighter at its crown than the
// night sky behind it, so its edge is lost and only the stars it hides show it. A moon, or lightning inside it, gives it back its own light. The clouds
// (SkyCommon.hlsl Clouds) and an island's peak cap (PeakCap.shader) are both drawn by it.
#ifndef BOAT_STARLIGHT
#define BOAT_STARLIGHT

static const float StarlitFoot = 0.68, StarlitCrown = 1.1, StarlitFormFull = 0.8, StarlitOwnFrom = 1.3, StarlitOwnWhole = 3.0;
static const float StarlitHollow = 0.42, StarlitHill = 1.45, StarlitHollowAt = 0.35, StarlitHillAt = 1.0;

float StarlitShare()
{
    return saturate(_CloudFluff) * saturate(_Night.x) * saturate(2.0 * _Night.y - 1.0) * (SeaOfCloudSeen() ? GlowLeaves() : 1.0);
}

float3 Starlit(float3 own, float3 sky)
{
    float bright = dot(own, Luminance709) / max(dot(sky, Luminance709), 1e-6);
    float3 dim = sky * (SeaOfCloudSeen() ? lerp(StarlitHollow, StarlitHill, smoothstep(StarlitHollowAt, StarlitHillAt, bright))
        : lerp(StarlitFoot, StarlitCrown, smoothstep(0.0, StarlitFormFull, bright)));
    return lerp(own, dim, StarlitShare() * (1.0 - smoothstep(StarlitOwnFrom, StarlitOwnWhole, bright)));
}

#endif
