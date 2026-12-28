// The heaps of the map and a storm's own body at one place: the thicker of the two is what stands there (HeapsDensity.hlsl, StormBody.hlsl).
#ifndef BOAT_HEAPS_AND_BODIES
#define BOAT_HEAPS_AND_BODIES

float HeapsDensity(float3 p, float dist, float thin, out float local, out float storm)
{
    StormHere body = (StormHere)0;
    body.kept = 1.0;
#ifdef SKY_STORM_ALOFT
    body.kept = AloftKept;
    body.local = 1.0;
#else
    [branch] if (_StormAfarWay.w > 0.0 && _CloudFluff > 0.0 && !FairHere) body = StormBodyAt(p, dist);
#endif
    local = body.local;
    storm = body.storm;
    float thick = body.thick;
    FairFound = false;
    [branch] if (body.kept > 0.0)
    {
        float localOfMap, stormOfMap, map = HeapsOfMap(p, dist, thin, body.kept, localOfMap, stormOfMap);
        [flatten] if (map >= thick)
        {
            local = localOfMap;
            storm = stormOfMap;
        }
        thick = max(thick, map);
    }
    return thick;
}

#endif
