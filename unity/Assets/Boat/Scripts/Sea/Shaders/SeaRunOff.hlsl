// The brown water a stream carries out after rain (#1748, SeaRunOff.cs; LandPlan/RunOff.FanOf): before each of the nearest mouths a fan as long as
// the water that has come down, thick near the mouth, bent and carried off by the drift, with a hard, wandering edge and a thin pale line of foam
// along it. Compiled in by SEA_RUN_OFF alone, which is on only while such a fan is near.
#ifndef BOAT_SEA_RUN_OFF_INCLUDED
#define BOAT_SEA_RUN_OFF_INCLUDED

#define SEA_FANS 4

float4 _SeaFans[SEA_FANS], _SeaFanWays[SEA_FANS];

static const half3 FanBrown = half3(0.33, 0.17, 0.05), FanThin = half3(0.17, 0.135, 0.065), FanAbsorbs = half3(1.1, 1.7, 2.6);

float2 FanAt(float2 still)
{
    float thick = 0.0, line_ = 0.0, footprint = length(fwidth(still));
    [unroll] for (int k = 0; k < SEA_FANS; k++)
    {
        float reach = _SeaFans[k].z;
        float2 off = still - _SeaFans[k].xy;
        [branch] if (reach > 0.0 && dot(off, off) < 3.0 * reach * reach)
        {
            float2 way = _SeaFanWays[k].xy;
            float out_ = dot(off, way), carried = saturate(out_ / reach);
            off -= _SeaFanWays[k].zw * carried;
            out_ = dot(off, way);
            float aside = off.y * way.x - off.x * way.y, wide = 0.16 * reach + 0.62 * reach * sqrt(saturate(out_ / reach + 0.02));
            float wander = 0.34 * (GustNoise(still / (0.24 * reach) + 3.1 * k) - 0.5) + 0.13 * (GustNoise(still / (0.07 * reach) + 17.0) - 0.5) + 0.05 * (GustNoise(still / 5.0) - 0.5);
            float r = length(float2(aside / wide, max(out_, 0.0) / reach)) + wander, soft = 0.012 + 1.2 * footprint / reach;
            float inside = 1.0 - smoothstep(1.0 - soft, 1.0 + soft, r);
            thick = max(thick, inside * _SeaFans[k].w * lerp(1.0, 0.62, saturate(r)));
            line_ = max(line_, _SeaFans[k].w * saturate(1.0 - abs(r - 1.0) / (0.02 + soft)) * smoothstep(0.35, 0.75, GustNoise(still / 7.0 + 41.0)));
        }
    }
    return float2(thick, line_);
}

half3 FanOver(half3 color, float2 fan, half3 light, inout half3 absorbed)
{
    absorbed += fan.x * FanAbsorbs;
    color = lerp(color, lerp(FanThin, FanBrown, fan.x) * light, 0.94 * saturate(1.5 * fan.x));
    return lerp(color, 0.75 * light, 0.65 * fan.y);
}

#endif
