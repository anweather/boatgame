// The ring waves added to the sea's surface (SeaHeightSources.Draw, D41's ring wave): for each ring its middle, the radius of its middle line and its half width, its crests' height, 2 pi over their length and how far they have run; the height added at a place and the normal tipped by its slope.
#ifndef BOAT_SEA_RING_WAVES
#define BOAT_SEA_RING_WAVES

#define SEA_MOST_RINGS 4

float4 _SeaRingPlaces[SEA_MOST_RINGS];
float4 _SeaRingCrests[SEA_MOST_RINGS];
float _SeaRingCount;

float SeaRingWaves(float2 xz, inout float3 normal)
{
    float height = 0.0;
    float2 slope = 0.0;
    int count = min((int)_SeaRingCount, SEA_MOST_RINGS);
    if (count <= 0) return 0.0;
    [loop] for (int i = 0; i < count; i++)
    {
        float4 place = _SeaRingPlaces[i], crests = _SeaRingCrests[i];
        float2 out_ = xz - place.xy;
        float r = length(out_);
        float off = r - place.z;
        if (abs(off) >= place.w) continue;
        float across = 3.14159265 * off / place.w;
        float ring = 0.5 + 0.5 * cos(across);
        float ringSlope = -0.5 * 3.14159265 / place.w * sin(across);
        float phase = crests.y * (r - crests.z);
        float crest = cos(phase);
        float crestSlope = -crests.y * sin(phase);
        height += crests.x * ring * crest;
        slope += crests.x * (ringSlope * crest + ring * crestSlope) * out_ / max(r, 0.001);
    }
    normal = normalize(normal - float3(slope.x, 0.0, slope.y));
    return height;
}

#endif
