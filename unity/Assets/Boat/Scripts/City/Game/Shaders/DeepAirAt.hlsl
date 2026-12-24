// The small volume that says, for each place in the water about the city under the sea, how much of the sky it sees and what the lamps give it there (brief 361, DeepMade.Water, DeepWaterShown.cs):
// what the veil is marched through and what the people are lit by.
#ifndef BOAT_DEEP_AIR_AT
#define BOAT_DEEP_AIR_AT

TEXTURE3D(_DeepAir); SAMPLER(sampler_DeepAir);
float4 _DeepAirLo, _DeepAirSize;

float4 DeepAirAt(float3 p)
{
    float3 q = (DeepOwn(p) - _DeepAirLo.xyz) / _DeepAirSize.xyz;
    float inside = min(min(q.x, 1.0 - q.x) * _DeepAirSize.x, (1.0 - q.z) * _DeepAirSize.z);
    return lerp(float4(0.0, 0.0, 0.0, 1.0), SAMPLE_TEXTURE3D_LOD(_DeepAir, sampler_DeepAir, saturate(q), 0), saturate(inside / DeepAirEnds));
}

#endif
