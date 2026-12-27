// The brown water a stream carries out after rain (#1748, SeaRunOff.cs; LandPlan/RunOff.FanOf): before each of the nearest mouths a stain,
// thickest at the mouth and thinner outward, pulled to one side by the drift into a long tongue. On the side the drift
// presses against it begins at a line, thin there and thicker inward, with a few short threads of foam; on the other it is frayed; the sea shows
// through it, its waves run on, and it mirrors less of the sky, so that it is seen brown from a boat too. Compiled in by
// SEA_MET (LooksCompiled), only while something of the kind is about, and stepped over where no stain is near.
#ifndef BOAT_SEA_RUN_OFF_INCLUDED
#define BOAT_SEA_RUN_OFF_INCLUDED

#define SEA_FANS 4

float4 _SeaFans[SEA_FANS], _SeaFanWays[SEA_FANS];

static const half3 FanOchre = half3(0.4, 0.215, 0.06), FanThin = half3(0.21, 0.19, 0.095), FanAbsorbs = half3(2.2, 3.2, 4.6);
static const float FanMost = 0.76, FanWide = 0.13, FanBends = 0.95, FanEdge = 0.09, FanFrays = 0.07, FanDull = 0.45, LineWide = 0.2, LineMost = 0.4;
static const float FanBehind = -0.2, FanGone = 1.81, FanWanders = 0.12, FanWhole = 0.12, FanLeast = 0.01;

float FanLine(float metres, float2 near, float footprint)
{
    [branch] if (abs(metres) > 4.0 + 2.0 * footprint) return 0.0;
    float wide = LineWide * (0.4 + 1.2 * GustNoise(near / 1.7 + 23.0)), off = metres - 1.8 - 3.0 * (GustNoise(near / 2.6 + 9.0) - 0.5);
    float seen = saturate(1.0 - abs(off) / (wide + footprint)) * wide / (wide + footprint);
    [branch] if (seen <= 0.0) return 0.0;
    return seen * smoothstep(0.54, 0.7, GustNoise(near / 3.4 + 41.0)) * smoothstep(0.3, 0.6, GustNoise(near / 0.7 + 5.0) + saturate(footprint - 0.3));
}

float2 FanAt(float2 still, float2 near, float footprint)
{
    float thick = 0.0, foam = 0.0;
    [loop] for (int k = 0; k < SEA_FANS; k++)
    {
        float reach = _SeaFans[k].z;
        if (reach <= 0.0) break;
        float2 off = still - _SeaFans[k].xy, way = _SeaFanWays[k].xy, side = float2(-way.y, way.x), drift = _SeaFanWays[k].zw;
        side *= dot(drift, side) < 0.0 ? -1.0 : 1.0;
        float out_ = dot(off, way) / reach, down = dot(off, side) / reach, far = length(float2(out_, 0.6 * max(down, 0.0)));
        if (out_ < FanBehind || far > FanGone) continue;
        float bends = FanBends * (0.35 + 0.65 * saturate(4.0 * length(drift) / reach)), lies = max(out_, 0.0), line_ = (4.0 + 2.0 * footprint) / reach;
        float within = down + FanWide + 0.1 * sqrt(lies) - bends * lies * lies;
        if (within < -FanWanders - line_) continue;
        [branch] if (within < FanWanders + max(line_, FanWhole))
        {
            float fine = GustNoise(near / 7.0 + 3.7 * k) - 0.5, wander = 0.13 * (GustNoise(near / (0.21 * reach) + 3.1 * k) - 0.5) + 0.05 * (GustNoise(near / (0.06 * reach) + 17.0) - 0.5);
            within += wander + min(5.0 / reach, 0.06) * fine;
        }
        float2 streak = float2(down - 0.5 * out_, 5.0 * (out_ - 0.35 * down));
        float shreds = 0.6 * GustNoise(3.1 * streak + 7.0 * k + 40.0) + 0.4 * GustNoise(8.3 * streak + 61.0);
        float frayed = _SeaFans[k].w * (1.0 - smoothstep(0.55, 1.4, far + 0.9 * (shreds - 0.45) * saturate(2.5 * far)));
        float inside = saturate((within + FanFrays * (shreds - 0.5)) / FanEdge + 0.2) * smoothstep(FanBehind, 0.0, out_);
        inside *= smoothstep(-(0.4 + footprint) / reach, (0.4 + footprint) / reach, within);
        thick = max(thick, inside * frayed * exp(-1.05 * far) * (0.7 + 0.6 * shreds));
        [branch] if (frayed * (1.3 - far) > FanLeast) foam = max(foam, frayed * saturate(1.3 - far) * FanLine(within * reach, near, footprint));
    }
    return thick < FanLeast ? float2(0.0, foam) : float2(thick, foam);
}

half3 FanOver(half3 color, float2 fan, half3 light, inout half3 absorbed)
{
    absorbed += fan.x * FanAbsorbs;
    color = lerp(color, lerp(FanThin, FanOchre, saturate(1.25 * fan.x)) * light, FanMost * saturate(2.0 * fan.x));
    return lerp(color, 0.75 * light, LineMost * fan.y);
}

float FanHides(float2 fan, float depth)
{
    return saturate(2.2 * fan.x) * smoothstep(0.05, 0.6, depth);
}

float FanDulls(float2 fan) { return 1.0 - FanDull * saturate(1.6 * fan.x); }

#endif
