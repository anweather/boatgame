// The sea between two walls (brief 421): in a cut through an island the water is dark green and still, and the walls stand on their heads in it.
// The walls are not looked up in a picture but followed: the cut's middle and its two half-widths every few metres (_SeaWallsLine, CutWallsPacked),
// leaning out with height as the island's own rule has them. A mirrored ray is walked up between them till it meets one, and what it meets is the
// rock's own bands, in the sun or in the shade. Compiled in only with SEA_WALLS, which is on only near such an island (SeaWalls.cs).
#ifndef BOAT_SEA_WALLS
#define BOAT_SEA_WALLS
#if defined(SEA_WALLS)

#define SEA_WALLS_MOST 96
float4 _SeaWallsAt;
float4 _SeaWallsBy;
float4 _SeaWallsHigh;
float4 _SeaWallsRock;
float4 _SeaWallsLine[SEA_WALLS_MOST];

static const float RingCrestFalls = 0.68, RingGreen = 0.45, RingFoot = 0.62;
static const float WallsStraight = 0.55, WallsStraightFrom = 4.0, WallsStraightBy = 95.0, WallsLean = 0.13, WallsBand = 13.0, WallsFine = 3.1;

float2 WallsPlace(float2 world)
{
    float2 q = world - _SeaWallsAt.xy;
    return float2(q.x * _SeaWallsAt.w - q.y * _SeaWallsAt.z, dot(q, _SeaWallsAt.zw));
}

float3 WallsLineAt(float v)
{
    float k = clamp((v - _SeaWallsBy.x) / _SeaWallsBy.y, 0.0, _SeaWallsBy.z - 1.001);
    int i = (int)k;
    return lerp(_SeaWallsLine[i].xyz, _SeaWallsLine[i + 1].xyz, k - i);
}

float WallsPast(float u, float v, float y)
{
    float3 at = WallsLineAt(v);
    float off = u - at.x * (1.0 - WallsStraight * smoothstep(WallsStraightFrom, WallsStraightBy, y));
    return (off > 0.0 ? off - at.y : -off - at.z) - WallsLean * max(y, 0.0);
}

float SeaBetweenWalls(float2 world, out float2 place)
{
    place = WallsPlace(world);
    float past = abs(place.y) - _SeaWallsBy.w;
    if (past > 60.0) return 0.0;
    float3 at = WallsLineAt(place.y);
    float off = place.x - at.x;
    return smoothstep(30.0, 17.0, off > 0.0 ? off - at.y : -off - at.z) * smoothstep(60.0, -40.0, past);
}

float WallsHash(float a, float b)
{
    float2 q = frac(float2(a, b) * float2(0.1031, 0.1137));
    q += dot(q, q.yx + 33.33);
    return frac((q.x + q.y) * q.x);
}

float WallsMet(float3 from, float3 way, float most, out float t)
{
    float before = -1.0, was = 0.0;
    t = 0.0;
    float stride = 1.6;
    for (int i = 0; i < 18; i++)
    {
        t += stride;
        stride *= 1.34;
        float3 q = from + way * t;
        if (t > most || q.y > _SeaWallsHigh.y || abs(q.z) > _SeaWallsBy.w) return 0.0;
        float past = WallsPast(q.x, q.z, q.y);
        if (past > 0.0)
        {
            t = lerp(was, t, saturate(before / min(before - past, -1e-3)));
            return 1.0;
        }
        before = past;
        was = t;
    }
    return 0.0;
}

half4 SeaWallSeen(float2 world, float2 place, float3 mirrored, float3 sunWay, half3 sun, half3 skyLight)
{
    float2 across = float2(_SeaWallsAt.w, -_SeaWallsAt.z), along = _SeaWallsAt.zw;
    float3 way = float3(dot(mirrored.xz, across), max(mirrored.y, 0.02), dot(mirrored.xz, along)), toSun = float3(dot(sunWay.xz, across), sunWay.y, dot(sunWay.xz, along));
    float3 at = WallsLineAt(place.y);
    place.x = clamp(place.x, at.x - at.z + 0.6, at.x + at.y - 0.6);
    float t;
    if (WallsMet(float3(place.x, 0.0, place.y), way, 900.0, t) < 0.5) return 0.0;
    float3 q = float3(place.x, 0.0, place.y) + way * t;
    float side = q.x > WallsLineAt(q.z).x ? 1.0 : -1.0;
    float level = q.y + _SeaWallsHigh.x * (world.x + mirrored.x * t - _SeaWallsAt.x);
    float tone = 0.62 * WallsHash(floor(level / WallsBand), 3.0) + 0.38 * WallsHash(floor(level / WallsFine), 7.0), foot = frac(level / WallsBand);
    float dark = lerp(0.55, 1.0, smoothstep(0.0, 0.12, foot)) * lerp(0.7, 1.0, saturate(frac(level / WallsFine) * 5.0));
    float past;
    half lit = toSun.y > 0.02 && toSun.x * side < 0.15 ? 1.0 - WallsMet(q - float3(side * 1.5, 0.0, 0.0), toSun, 600.0, past) : 0.0;
    half3 stone = lerp(dot(_SeaWallsRock.rgb, 0.3333).xxx, _SeaWallsRock.rgb, 0.7);
    half3 rock = stone * (0.6 + 0.55 * tone) * dark, open = lerp(0.62, 1.15, saturate(q.y / _SeaWallsHigh.y));
    return half4(rock * (skyLight * open + sun * lit * max(0.25, saturate(-toSun.x * side) * 0.9) + sun * _SeaWallsRock.rgb * 0.1), 1.0);
}

bool SeaRound() { return _SeaWallsBy.z < 0.0; }

float RingRim(float2 way)
{
    float k = frac(atan2(way.x, way.y) * 0.15915494 + 1.0) * SEA_WALLS_MOST * 4;
    int i = (int)k, j = (i + 1) % (SEA_WALLS_MOST * 4);
    return lerp(_SeaWallsLine[i / 4][i % 4], _SeaWallsLine[j / 4][j % 4], k - i);
}

float SeaInRing(float2 world)
{
    return smoothstep(_SeaWallsBy.x + 6.0, _SeaWallsBy.x - 14.0, length(world - _SeaWallsAt.xy)) * (1.0 - _SeaWallsHigh.w);
}

half4 SeaRingSeen(float2 world, float3 mirrored, float3 sunWay, half3 sun, half3 skyLight)
{
    float2 from = world - _SeaWallsAt.xy, way = normalize(mirrored.xz + 1e-5);
    float rise = max(mirrored.y, 1e-3) / max(length(mirrored.xz), 1e-3), along = dot(from, way), off = dot(from, from) - along * along;
    float r = _SeaWallsBy.x, y = 0.0, rim = 1.0;
    float2 q = from;
    for (int i = 0; i < 5; i++)
    {
        q = from + way * (sqrt(max(r * r - off, 0.0)) - along);
        y = rise * length(q - from);
        rim = RingRim(normalize(q));
        float up = saturate(y / rim), crest = _SeaWallsBy.y - RingCrestFalls * rim;
        float foot = lerp(_SeaWallsBy.x, crest, RingFoot);
        r = up < RingGreen ? lerp(_SeaWallsBy.x + 24.0, foot, up / RingGreen) : lerp(foot, crest, (up - RingGreen) / (1.0 - RingGreen));
    }
    float2 inward = -normalize(q);
    float level = y + _SeaWallsHigh.x * q.x, lit = saturate(dot(sunWay, normalize(float3(inward.x, 0.75, inward.y))));
    float tone = 0.62 * WallsHash(floor(level / WallsBand), 3.0) + 0.38 * WallsHash(floor(level / WallsFine), 7.0);
    half3 stone = _SeaWallsRock.rgb * (0.55 + 0.6 * tone), green = half3(0.055, 0.085, 0.024) * (0.7 + 0.5 * tone);
    half3 slope = lerp(green, stone, smoothstep(RingGreen - 0.12, RingGreen + 0.08, y / rim + 0.16 * (tone - 0.5)));
    return half4(slope * (skyLight * 0.9 + sun * lit), smoothstep(1.02, 0.98, y / rim));
}

half3 SeaWallsWater(half3 open, float between, float depth, half3 skyLight, half3 sun, float shadow)
{
    half3 deep = half3(0.006, 0.02, 0.016) * (skyLight * 0.55 + sun * shadow * 0.5);
    return lerp(open, deep, between * smoothstep(1.2, 7.0, depth));
}

#endif
#endif
