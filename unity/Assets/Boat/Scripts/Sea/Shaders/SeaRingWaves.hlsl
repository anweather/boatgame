// The wave groups on rings added to the sea's surface (SeaHeightSources.Draw: D41's meteor ring, X23's rogue wave): for each its middle, the radius of its middle line and its half width, its crests' height, 2 pi over their length, how far they have run and how near a rogue's focus they bend; a rogue's way in, the tan of its sector's half angle and its waist's half width at the focus (a full ring has none; its crests run straight across the waist and bend round its ends beyond it, X23's wide wall), and the depth it dies under, the steepness it breaks over, where its sector's taper starts and its front's share of a wave length (a rogue's steep face, X23: the crest falls to the trough ahead over that share and rises from it over the rest; none is a plain swell). The height added at a place, the normal tipped by its slope, and the white along a rogue's crests (a line of foam along its top, as white as its white says: a freak wave's odds of breaking while it waits, B490; white water pouring down its front where it is steeper than it breaks over).
#ifndef BOAT_SEA_RING_WAVES
#define BOAT_SEA_RING_WAVES

#define SEA_MOST_RINGS 4

float4 _SeaRingPlaces[SEA_MOST_RINGS];
float4 _SeaRingCrests[SEA_MOST_RINGS];
float4 _SeaRingWays[SEA_MOST_RINGS];
float4 _SeaRingMore[SEA_MOST_RINGS];
float4 _SeaRingWhite[SEA_MOST_RINGS];
float _SeaRingCount;

float SeaRingWaves(float2 xz, float depth, inout float3 normal, out float white)
{
    float height = 0.0;
    float2 slope = 0.0;
    white = 0.0;
    int count = min((int)_SeaRingCount, SEA_MOST_RINGS);
    if (count <= 0) return 0.0;
    float steep = 0.0, breaksOver = 0.0, topWhite = 0.0;
    [loop] for (int i = 0; i < count; i++)
    {
        float4 place = _SeaRingPlaces[i], crests = _SeaRingCrests[i], way = _SeaRingWays[i], more = _SeaRingMore[i];
        float2 out_ = xz - place.xy;
        float r = length(out_);
        float rs = r;
        float sector = 1.0;
        float2 grad = out_ / max(r, 0.001);
        if (way.w > 0.0)
        {
            float along = dot(out_, way.xy);
            float cross = out_.x * way.y - out_.y * way.x;
            float across = abs(cross);
            float width = sqrt(along * along * way.z * way.z + way.w * way.w);
            float share = across / width;
            if (share >= 1.0) continue;
            sector = share <= more.z ? 1.0 : 0.5 + 0.5 * cos(3.14159265 * (share - more.z) / max(1.0 - more.z, 0.001));
            float c2 = crests.w > 0.0 ? crests.w * crests.w : 4.0 * way.w * way.w;
            float s = sqrt(along * along + c2);
            float past = max(across - way.w, 0.0);
            float d = sqrt(along * along + past * past);
            rs = along * d / s;
            float byAlong = d > 0.001 ? d / s + along * along / (d * s) - along * along * d / (s * s * s) : abs(along) / s;
            float byPast = d > 0.001 ? along * past / (d * s) * sign(cross) : 0.0;
            grad = byAlong * way.xy + byPast * float2(way.y, -way.x);
        }
        float off = rs - place.z;
        if (abs(off) >= place.w) continue;
        float shallow = more.x > 0.0 ? saturate(depth / more.x) : 1.0;
        float across_ = 3.14159265 * off / place.w;
        float ring = 0.5 + 0.5 * cos(across_);
        float ringSlope = -0.5 * 3.14159265 / place.w * sin(across_);
        float phase = crests.y * (rs - crests.z);
        float crest = cos(phase);
        float crestSlope = -crests.y * sin(phase);
        if (more.w > 0.0)
        {
            float u = frac(-phase / 6.28318531);
            float front = u < more.w;
            float turn = front ? 3.14159265 * u / more.w : 3.14159265 * (1.0 - u) / (1.0 - more.w);
            crest = cos(turn);
            crestSlope = (front ? 1.0 / more.w : -1.0 / (1.0 - more.w)) * 0.5 * crests.y * sin(turn);
        }
        float a = crests.x * sector * shallow;
        height += a * ring * crest;
        slope += a * (ringSlope * crest + ring * crestSlope) * grad;
        float stands = a * ring * crests.y;
        steep += stands * max(crest, 0.0);
        if (more.y > 0.0)
        {
            breaksOver = breaksOver > 0.0 ? min(breaksOver, more.y) : more.y;
            topWhite = max(topWhite, smoothstep(0.8, 0.97, crest) * saturate(stands / (more.y * 0.3)) * _SeaRingWhite[i].x);
        }
    }
    if (breaksOver > 0.0) white = max(topWhite * 0.85, saturate((steep - breaksOver) / (breaksOver * 0.25)));
    normal = normalize(normal - float3(slope.x, 0.0, slope.y));
    return height;
}

#endif
