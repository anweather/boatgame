// The white of a rogue wave (SeaRingWaves.hlsl gives its water), worked out at every dot and not at the sea mesh's corners, whose triangles stretched it into small squares: the same crest and the same steepness it breaks over, and from them how white the dot is and how many bubbles are under it, with no texture read; where it is all but whole (RingHides) what the water under it mirrors and shows is not asked. A crest torn along its length, its lip hung down the front in tongues; where it is steeper than it breaks over a boiling band over its face and behind it; streaks down its back along the way it runs, lying still in the water as it passes under them, and older and thinner the farther behind: a crest runs twice as fast as its group, so what it was as it passed a place is the group's height half that far on. The water it sends up a beach (SeaFlood.hlsl) rolls in as a white wall torn the same way. Asked only while a rogue or its flood is on the sea, and past its reach nothing but how far off it is.
#ifndef BOAT_SEA_RING_FOAM_INCLUDED
#define BOAT_SEA_RING_FOAM_INCLUDED

static const float RingTrail = 50.0, RingFades = 40.0, RingLip = 0.9, RingBoils = 7.0, SeaFloodWhiteBehind = 1.6, RingHides = 0.85;

float SeaRingPassed(float stands, float off, float halfWide, float breaksOver)
{
    return abs(off) < halfWide ? smoothstep(0.45, 1.15, stands * (0.5 + 0.5 * cos(3.14159265 * off / halfWide)) / breaksOver) : 0.0;
}

float RingCrumbs(float2 at, float kept)
{
    [branch] if (kept <= 0.0) return 0.5;
    return lerp(0.5, GustNoise(at), kept);
}

float2 RingFine(float2 dx, float2 dy)
{
    return 1.0 - smoothstep(float2(0.25, 0.07), float2(0.7, 0.22), sqrt(max(length(dx), length(dy)) * min(length(dx), length(dy))));
}

float2 SeaRingFoamOf(int i, float2 world, float depth, float2 dx, float2 dy)
{
    float4 place = _SeaRingPlaces[i], crests = _SeaRingCrests[i], way = _SeaRingWays[i], more = _SeaRingMore[i];
    float white = _SeaRingWhite[i].x;
    [branch] if (more.y <= 0.0 || way.w <= 0.0 || white <= 0.0) return 0.0;
    float2 from = world - place.xy;
    float along = dot(from, way.xy), cross = from.x * way.y - from.y * way.x, across = abs(cross);
    float share = across / sqrt(along * along * way.z * way.z + way.w * way.w);
    [branch] if (share >= 1.0 || abs(along) > place.w + RingTrail + abs(place.z) + way.w) return 0.0;
    float past = max(across - way.w, 0.0);
    float c2 = crests.w > 0.0 ? crests.w * crests.w : 4.0 * way.w * way.w;
    float rs = along * sqrt((along * along + past * past) / (along * along + c2)), off = rs - place.z;
    [branch] if (off < -place.w || off > place.w + RingTrail) return 0.0;

    float sector = share <= more.z ? 1.0 : 0.5 + 0.5 * cos(3.14159265 * (share - more.z) / max(1.0 - more.z, 0.001));
    float stands = crests.x * crests.y * sector * (more.x > 0.0 ? saturate(depth / more.x) : 1.0), metres = 6.28318531 / crests.y;
    float behind = frac((rs - crests.z) / metres) * metres, front = more.w * metres, nears = metres - behind < front + 1.0 ? behind - metres : behind;
    float high = off < place.w ? stands * (0.5 + 0.5 * cos(3.14159265 * off / place.w)) : 0.0, breaks = saturate((high - 0.9 * more.y) / (more.y * 0.25));
    float topped = saturate(high / (more.y * 0.3)) * white, back = lerp(1.7, RingBoils, breaks), aged = behind / RingFades;
    float age = aged < 1.0 + metres / RingFades ? white * max(SeaRingPassed(stands, off - 0.5 * behind, place.w, more.y), SeaRingPassed(stands, off - 0.5 * (behind + metres), place.w, more.y) * exp(-metres / RingFades)) * exp(-aged) : 0.0;
    bool tops = topped > 0.02 && nears > -RingLip * 2.9 - front * breaks && nears < 2.0 * back;
    [branch] if (age <= 0.03 && !tops) return 0.0;
    float2 fine = RingFine(dx, dy);

    float broad = GustNoise(float2(cross / 13.0 + 7.0, along / 31.0)), crumbs = RingCrumbs(float2(cross / 0.83 + 61.0, nears / 0.9 + along / 9.0), fine.x);
    float specks = 0.55 * crumbs + 0.45 * RingCrumbs(float2(cross, nears + 0.3 * along) / 0.27 + 17.0, fine.y), crest = 0.0, streaks = 0.0;
    [branch] if (tops)
    {
        float torn = GustNoise(float2(cross / 3.1 + 31.0, nears / 2.6 + along / 23.0)), rough = 0.45 * broad + 0.35 * torn + 0.2 * crumbs;
        breaks = saturate(breaks + 0.6 * (rough - 0.5) * step(0.001, breaks));
        float lip = RingLip * (0.3 + 1.9 * torn * broad + 0.7 * crumbs);
        back *= 0.2 + 0.6 * broad + torn * torn + 0.4 * crumbs;
        crest = topped * smoothstep(-lip - front * breaks, 0.15 - lip, nears) * (1.0 - smoothstep(0.35 * back, back, nears)) * smoothstep(0.2, 0.62, rough + 0.5 * breaks + 0.12 * topped);
        crest = smoothstep(0.12, 0.6, crest * (0.55 + 0.9 * specks)) * (1.0 - 0.6 * smoothstep(0.6, 0.3, 0.3 * broad + 0.35 * torn + 0.35 * specks));
    }
    [branch] if (age > 0.03)
    {
        float bent = cross + 7.0 * (broad - 0.5), strands = GustNoise(float2(bent / 1.9 + 11.0, along / 19.0)), hairs = RingCrumbs(float2(bent / 0.63 + 91.0, along / 7.0), fine.x), holes = GustNoise(float2(cross / 2.3, along / 2.9) + 131.0);
        streaks = smoothstep(-0.1, 0.16, 0.42 * strands + 0.33 * hairs + 0.25 * holes + 0.15 * (specks - 0.5) - lerp(0.82, 0.42, age)) * lerp(0.35, 0.85, age) * smoothstep(0.03, 0.15, age);
    }
    return float2(max(0.94 * crest, streaks), max(0.6 * crest, age * (0.25 + 0.5 * broad)));
}

float2 SeaFloodFoam(float2 xz, float offshore, float2 dx, float2 dy)
{
    float wide, since;
    float stands = SeaFloodStands(xz, offshore, wide, since);
    [branch] if (stands <= 0.02) return 0.0;
    float2 at = xz - _SeaFlood.xy, turned = float2(at.x * _SeaFloodWay.y - at.y * _SeaFloodWay.x, dot(at, _SeaFloodWay.xy));
    float2 fine = RingFine(dx, dy);
    float broad = GustNoise(turned / float2(7.0, 11.0) + 23.0), torn = GustNoise(turned / float2(2.3, 3.7) + 5.0), crumbs = RingCrumbs(turned / float2(0.7, 1.1) + 47.0, fine.x), specks = RingCrumbs(turned / 0.27 + 71.0, fine.y);
    float rough = 0.5 + 1.5 * (0.27 * broad + 0.31 * torn + 0.27 * crumbs + 0.15 * specks - 0.5), behind = since - 1.4 * (rough - 0.5);
    float breaking = saturate(stands) * smoothstep(-2.2, -0.3, behind) * (1.0 - smoothstep(0.3 * SeaFloodWhiteBehind, 1.4 * SeaFloodWhiteBehind, behind));
    float thick = max(breaking, 0.6 * saturate(stands * 2.0) * smoothstep(0.0, 0.8, since) * exp(-max(since, 0.0) / 3.5)), needs = lerp(0.92, 0.27, thick);
    return float2(smoothstep(needs - 0.13, needs + 0.13, rough) * lerp(0.5, 0.94, thick) * (1.0 - 0.5 * smoothstep(0.62, 0.3, rough)), 0.6 * thick);
}

float2 SeaRingFoam(float2 world, float depth, float2 dx, float2 dy)
{
    float2 laid = 0.0;
    int count = min((int)_SeaRingCount, SEA_MOST_RINGS);
    [loop] for (int i = 0; i < count; i++) laid = max(laid, SeaRingFoamOf(i, world, depth, dx, dy));
    return laid;
}

#endif
