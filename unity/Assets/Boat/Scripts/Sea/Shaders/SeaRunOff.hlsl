// The brown water a stream carries out after rain (#1748, SeaRunOff.cs; LandPlan/RunOff.FanOf): before each of the nearest mouths a stain,
// thickest at the mouth and thinner outward, pulled to one side by the drift into a long tongue. Its edge is sharp on the side the drift
// presses against, with a broken line of foam, and frayed on the other; the sea shows through it and its waves run on. Compiled in by
// SEA_MET (LooksCompiled), only while something of the kind is about, and stepped over where no stain is near.
#ifndef BOAT_SEA_RUN_OFF_INCLUDED
#define BOAT_SEA_RUN_OFF_INCLUDED

#define SEA_FANS 4

float4 _SeaFans[SEA_FANS], _SeaFanWays[SEA_FANS];

static const half3 FanOchre = half3(0.46, 0.245, 0.055), FanThin = half3(0.17, 0.2, 0.13), FanAbsorbs = half3(0.7, 1.1, 1.7);
static const float FanMost = 0.72, FanWide = 0.13, FanBends = 0.95;

float2 FanAt(float2 still, float2 near, float footprint)
{
    float thick = 0.0, foam = 0.0;
    [unroll] for (int k = 0; k < SEA_FANS; k++)
    {
        float reach = _SeaFans[k].z;
        float2 off = still - _SeaFans[k].xy;
        [branch] if (reach > 0.0 && dot(off, off) < 4.0 * reach * reach)
        {
            float2 way = _SeaFanWays[k].xy, side = float2(-way.y, way.x), drift = _SeaFanWays[k].zw;
            side *= dot(drift, side) < 0.0 ? -1.0 : 1.0;
            float out_ = dot(off, way) / reach, down = dot(off, side) / reach;
            float bends = FanBends * (0.35 + 0.65 * saturate(4.0 * length(drift) / reach)), lies = max(out_, 0.0);
            float wander = 0.13 * (GustNoise(near / (0.21 * reach) + 3.1 * k) - 0.5) + 0.05 * (GustNoise(near / (0.06 * reach) + 17.0) - 0.5) + 0.02 * (GustNoise(near / 4.0) - 0.5);
            float within = down + FanWide + 0.1 * sqrt(lies) - bends * lies * lies + wander, soft = 0.006 + 1.2 * footprint / reach;
            float far = length(float2(out_, 0.6 * max(down, 0.0)));
            float2 streak = float2(down - 0.5 * out_, 5.0 * (out_ - 0.35 * down));
            float shreds = 0.6 * GustNoise(3.1 * streak + 7.0 * k + 40.0) + 0.4 * GustNoise(8.3 * streak + 61.0);
            float frayed = 1.0 - smoothstep(0.55, 1.4, far + 0.9 * (shreds - 0.45) * saturate(2.5 * far));
            float inside = smoothstep(-soft, soft, within) * frayed * smoothstep(-0.2, 0.0, out_);
            thick = max(thick, _SeaFans[k].w * inside * exp(-1.05 * far) * (0.8 + 0.4 * shreds));
            float line_ = saturate(1.0 - abs(within - soft) / (0.007 + soft)) * smoothstep(0.4, 0.7, GustNoise(near / 9.0 + 41.0));
            foam = max(foam, _SeaFans[k].w * line_ * frayed * saturate(1.3 - far));
        }
    }
    return float2(thick, foam);
}

half3 FanOver(half3 color, float2 fan, half3 light, inout half3 absorbed)
{
    absorbed += fan.x * FanAbsorbs;
    color = lerp(color, lerp(FanThin, FanOchre, saturate(1.6 * fan.x)) * light, FanMost * saturate(2.0 * fan.x));
    return lerp(color, 0.8 * light, 0.6 * fan.y);
}

#endif
