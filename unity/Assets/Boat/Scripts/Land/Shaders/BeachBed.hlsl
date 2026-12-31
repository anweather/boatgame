// The bed under the beach (-beach), a part of BeachSand.hlsl: ripples of sand, sea grass, coral heads, rock on the reef and the sun's moving nets, each worked out only where it lies.
// The nets are one tile laid over and over, which shows as rows from high up: with the eye from NetsLowEye to NetsHighEye
// metres over the sea they give way to soft uneven light of the same mean (457).
#ifndef BOAT_BEACH_BED
#define BOAT_BEACH_BED

static const float NetsKnee = 6.6, NetsDeep = 4.4, NetsFrom = 0.7, NetsWhole = 1.5, GrassFrom = 0.575, NetsGone = 24.0, NetsLowEye = 6.0, NetsHighEye = 18.0, NetsMean = 0.91, NetsUneven = 0.5;

float BeachNets(float2 warped, float time, float close)
{
    float2 at = fmod(warped * close + 62831.853, 6.2831853) - 250.0, i = at;
    float sum = 1.0;
    [unroll] for (int k = 0; k < 4; k++)
    {
        float t = 23.0 + time * EffectTurns(k == 0 ? -1.25 : k == 1 ? -0.42 : k == 2 ? -0.13 : 0.09);
        i = at + float2(cos(t - i.x) + sin(t + i.y), sin(t - i.y) + cos(t + i.x));
        sum += rcp(max(length(at * 0.005 / float2(sin(i.x + t), cos(i.y + t))), 1e-3));
    }
    float bright = abs(1.17 - pow(sum * 0.25, 1.4)), square = bright * bright;
    return min(square * square * bright / 0.268, 5.0);
}

float BeachGathered(float2 q, float deep, float2 toSun, float time)
{
    float2 uneven = float2(Noise(q * 0.9 + 3.0), Noise(q * 0.9 + 19.0)), warped = q + 0.35 * uneven + toSun * deep * 0.75;
    float high = smoothstep(NetsLowEye, NetsHighEye, _WorldSpaceCameraPos.y - _SeaLevel), low = 1.0 - high;
    float far = smoothstep(NetsFrom, NetsWhole, deep), nets = high * (NetsMean + NetsUneven * (uneven.x - uneven.y));
    [branch] if (low * (1.0 - far) > 0.0) nets += low * (1.0 - far) * BeachNets(warped, time, NetsKnee);
    [branch] if (low * far > 0.0) nets += low * far * BeachNets(warped, time, NetsDeep);
    return lerp(1.0, nets, 0.62 * saturate(deep * 5.0) * exp(-deep / 7.0));
}

void BeachUnder(inout BeachGround g, float2 q, BeachStep s, BeachWays ways, float deep, float reef, float pixel, float2 toSun, float time, float broad, float close)
{
    float rippled = smoothstep(-0.02, 0.1, deep) * smoothstep(9.0, 4.0, deep);
    [branch] if (rippled > 0.0)
    {
        float wider = smoothstep(1.0, 1.9, deep), kept = rippled * lerp(0.35, 1.0, smoothstep(0.3, 0.6, 0.5 * broad + 0.5 * close));
        float4 ribs = 0.0;
        [branch] if (wider < 1.0) ribs += (1.0 - wider) * BeachRun(q, s, ways, LaidRipples, RipplesAcross * 1.3);
        [branch] if (wider > 0.0) ribs += wider * BeachRun(q, s, ways, LaidRipples, RipplesAcross * 3.1);
        g.rise += ribs.xy * kept;
        g.color *= lerp(1.0, 0.7 + 0.56 * ribs.z, kept);
    }
    float grown = smoothstep(0.6, 1.4, deep) * smoothstep(8.0, 5.0, deep);
    [branch] if (grown > 0.0)
    {
        float patch_ = 0.62 * Noise(q * 0.11 + 27.0), grass = 0.0;
        [branch] if (patch_ > GrassFrom - 0.27 - 0.11 - 0.025) patch_ += 0.27 * Noise(q * 0.43 + 4.0);
        [branch] if (patch_ > GrassFrom - 0.11 - 0.025) grass = smoothstep(GrassFrom, 0.63, patch_ + 0.11 * Noise(q * 1.9) + 0.05 * (Noise(q * 9.0) - 0.5)) * grown;
        [branch] if (grass > 0.0)
        {
            float blades = Noise(float2(dot(q, float2(0.8, 0.6)) * 26.0, dot(q, float2(-0.6, 0.8)) * 7.0 + 0.5 * sin(time * EffectTurns(0.7) + q.x)));
            g.color = lerp(g.color, half3(0.035, 0.065, 0.022) * lerp(0.6, 1.5, blades), grass * 0.88);
        }
    }
    float rock = 0.0;
    [branch] if (reef >= 0.02)
    {
        float broken = 0.5 * Noise(q * 0.31 + 2.0) + 0.3 * Noise(q * 1.05 + 14.0) + 0.2 * Noise(q * 3.4);
        rock = smoothstep(0.0, 0.1, broken - 1.0 + 0.72 * reef + 0.02);
    }
    float2 at = q / 5.3, cell = floor(at), off = 0.0;
    float stands = step(0.62, Hash(cell + 85.0)) * smoothstep(0.7, 1.3, deep) * smoothstep(8.0, 6.0, deep), round = 1.0, head = 0.0;
    [branch] if (stands > 0.0)
    {
        off = frac(at) - 0.5 - (float2(Hash(cell + 81.0), Hash(cell + 83.0)) - 0.5) * 0.45;
        round = lerp(0.07, 0.2, Hash(cell + 87.0));
        float lumpy = 0.75 + 0.5 * Noise(q * 2.1 + cell);
        g.color *= 1.0 - 0.55 * stands * smoothstep(1.15, 0.6, length(off + toSun * round * 0.75) / (round * lumpy));
        head = stands * smoothstep(1.04, 0.94, length(off) / (round * lumpy));
    }
    float coral = max(head, rock);
    [branch] if (coral > 0.0)
    {
        float3 knob = BeachRise(q * 6.3), fine = BeachRise(q * 19.0);
        float hue = Hash(cell + 89.0 + (head > rock ? 0.0 : floor(q * 0.4)));
        half3 own = lerp(half3(0.16, 0.11, 0.05), half3(0.12, 0.13, 0.05), smoothstep(0.3, 0.6, hue));
        own = lerp(own, half3(0.2, 0.1, 0.11), smoothstep(0.75, 0.9, hue)) * (0.45 + 0.9 * knob.x) * (0.75 + 0.5 * fine.x);
        float2 dome = head > rock ? -off / max(round, 0.01) * 0.9 : 0.0;
        g.color = lerp(g.color, own, coral);
        g.rise = lerp(g.rise, dome * -1.0 - (knob.yz * 0.5 * BeachSeen(0.16, pixel) + fine.yz * 0.25 * BeachSeen(0.053, pixel)), coral);
    }
}

#endif
