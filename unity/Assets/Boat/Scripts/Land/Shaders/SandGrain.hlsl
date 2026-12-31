// The grain of sand seen close up (brief 642), a part of BeachSand.hlsl: LandingSand.cs' shingle read twice, far smaller, so that a grain has a stone's outline; each
// of the two sizes fades before a grain is as small as a dot of the screen, where it would be a square and shimmer (667).
#ifndef BOAT_SAND_GRAIN
#define BOAT_SAND_GRAIN

static const float GrainAcross = 0.11, GrainRareAcross = 0.26, GrainGone = 0.0016, GrainRareGone = 0.0024;

half3 SandGrained(half3 color, float2 q, BeachStep s, float pixel, float strong, inout float2 rise)
{
    float rareSeen = strong * saturate(1.4 - 1.4 * pixel / GrainRareGone), seen = strong * saturate(1.4 - 1.4 * pixel / GrainGone);
    [branch] if (rareSeen <= 0.0) return color;
    BeachStep t;
    t.x = s.x.yx;
    t.y = s.y.yx;
    float4 rare = BeachWhole(q.yx + 0.13, t, LaidShingle, GrainRareAcross);
    float light = dot(color, half3(0.3, 0.59, 0.11)), shown = rareSeen * smoothstep(0.35, 0.7, rare.w), bright = 1.0 + rareSeen * 0.42 * (rare.z - 0.44);
    [branch] if (seen > 0.0)
    {
        float4 small = BeachWhole(q, s, LaidShingle, GrainAcross);
        rise += LaidLean(small.xy) * (0.3 * seen);
        bright += seen * (0.5 * (small.z - 0.44) + 0.3 * (small.w - 0.72));
    }
    color *= bright;
    color = lerp(color, half3(0.8, 0.74, 0.63) * (0.35 + 0.65 * light), 0.6 * shown * smoothstep(0.92, 0.96, rare.z));
    return color * (1.0 - 0.36 * shown * smoothstep(0.1, 0.06, rare.z));
}

#endif
