// The water a great wave sends up a beach, drawn at the sea's corners alone (SeaFlood.cs, the same sums, says what each number is); nothing is worked out while no flood runs.
#ifndef BOAT_SEA_FLOOD
#define BOAT_SEA_FLOOD

float4 _SeaFlood;
float4 _SeaFloodSince;

float SeaFloodAt(float2 xz, float offshore)
{
    float off = length(xz - _SeaFlood.xy);
    float share = 1.0 - smoothstep(_SeaFlood.z * 0.55, _SeaFlood.z, off);
    share *= 1.0 - smoothstep(0.0, 26.0, offshore);
    float inland = max(-offshore, 0.0);
    float since = _SeaFloodSince.x - inland / 4.5 - off / 14.0;
    float u = saturate(since < 0.0 ? 1.0 + since / 2.2 : 1.0 - since / 11.0);
    float pulse = u * u * (3.0 - 2.0 * u);
    return max(_SeaFlood.w * share * pulse - 0.035 * inland, 0.0) - share * _SeaFloodSince.y;
}

#endif
