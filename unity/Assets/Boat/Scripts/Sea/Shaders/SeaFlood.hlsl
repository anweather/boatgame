// The water a great wave sends up a beach, its height drawn at the sea's corners and its white at every dot (SeaRingFoam.hlsl) (SeaFlood.cs, the same sums, says what each number is):
// from where the shallows take the wave down it rolls in as a white wall, torn along its front, and runs up the sand, the normal tipped by its slope;
// nothing is worked out while no flood runs.
#ifndef BOAT_SEA_FLOOD
#define BOAT_SEA_FLOOD

float4 _SeaFlood;
float4 _SeaFloodSince;
float4 _SeaFloodWay;

float SeaFloodStands(float2 xz, float offshore, out float wide, out float since)
{
    float breaks = _SeaFloodSince.z;
    float2 to = xz - _SeaFlood.xy;
    float inland = max(-offshore, 0.0), rolled = clamp(offshore, 0.0, breaks);
    float aside = sqrt(max(dot(to, to) - max(offshore, 0.0) * max(offshore, 0.0), 0.0));
    wide = 1.0 - smoothstep(_SeaFlood.z * 0.55, _SeaFlood.z, aside);
    since = _SeaFloodSince.x + rolled / _SeaFloodSince.w - inland / 4.5 - aside / 14.0 * (1.0 - rolled / breaks);
    float u = saturate(since < 0.0 ? 1.0 + since / lerp(2.2, 0.8, saturate(rolled / 15.0)) : 1.0 - since / lerp(11.0, 2.5, rolled / breaks));
    float takes = 1.0 - smoothstep(breaks * 0.92, breaks * 1.1, offshore);
    return max(_SeaFlood.w * wide * takes * (u * u * (3.0 - 2.0 * u)) - 0.035 * inland, 0.0);
}

float SeaFloodOver(float2 xz, float offshore, float wave, inout float3 normal)
{
    float wide, since, wideBy, sinceBy;
    float stands = SeaFloodStands(xz, offshore, wide, since);
    [branch] if (stands > max(wave, 0.0))
    {
        float slope = (SeaFloodStands(xz + _SeaFloodWay.xy * 0.4, offshore + 0.4, wideBy, sinceBy) - SeaFloodStands(xz - _SeaFloodWay.xy * 0.4, offshore - 0.4, wideBy, sinceBy)) / 0.8;
        normal = normalize(normal - float3(slope * _SeaFloodWay.x, 0.0, slope * _SeaFloodWay.y));
    }
    float back = wide * (1.0 - smoothstep(0.0, 26.0, offshore)) * _SeaFloodSince.y;
    return max(stands - max(wave, 0.0), 0.0) - min(wave, 0.0) * saturate(stands / 0.5) - back;
}

#endif
