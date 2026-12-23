// The least that shows a rip going out (#1685, a trial, not in the game): torn scraps of foam and sand stirred into the water, carried out to sea at 0.75 m/s where the shore's way holds a rip's strength in its fourth number. Laid by shaders.mjs into a copy of Sea.shader.
#ifndef BOAT_RIP
#define BOAT_RIP

static const float RipSpeed = 0.75;
static const half3 RipSand = half3(0.30, 0.29, 0.19);

void RipLaid(float2 world, float3 lit, float holes, inout half3 color, inout float foam)
{
    float2 from = world - _SeaBedRect.xy, outward = -normalize(_SeaSurfPhase.zw);
    float strong = SAMPLE_TEXTURE2D_LOD(_SeaShoreWay, sampler_SeaBed, from * _SeaBedRect.z, 0).w;
    [branch] if (strong <= 0.0) return;
    float2 at = float2(dot(from, float2(outward.y, -outward.x)), dot(from, outward) - RipSpeed * _EffectTime);
    float broad = WashNoise(at / float2(7.0, 14.0), 41.0);
    float torn = 0.6 * WashNoise(at / float2(1.6, 9.0), 31.0) + 0.4 * WashNoise(at / float2(0.6, 2.5), 37.0) + 0.35 * broad;
    color = lerp(color, lit * RipSand, strong * (0.45 + 0.2 * broad));
    foam = max(foam, strong * smoothstep(0.15, 0.6, torn) * saturate(1.05 - 1.1 * holes));
}

#endif
