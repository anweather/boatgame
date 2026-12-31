// What changes slowly over the water, worked out at the sea mesh's corners and read between them (624): the wind's gusts and the land's breeze, the lee, the weather over a place, what the clouds
// leave of the sun. A corner is trusted only where the corners stand close enough for the thing itself (its shortest wave, its map's texel); past that a dot works it out as before, and from
// the one to the other it goes over by the mesh's own spacing, so nothing swims with the mesh and no edge shows. And the air before water so near that there is hardly any.
#ifndef BOAT_SEA_CORNERS_INCLUDED
#define BOAT_SEA_CORNERS_INCLUDED

static const float GustCornersTo = 5.0, GustDotsFrom = 8.0, CloudCornersTo = 7.0, CloudDotsFrom = 11.0, WeatherCornersTo = 60.0, WeatherDotsFrom = 100.0, AirHardlyAny = 0.998;

struct SeaBlown
{
    float gust, breeze;
    float3 lee;
};

struct SeaWeathered
{
    float3 over;
    float sunOver;
};

float SeaDotsOwn(float spacing, float cornersTo, float dotsFrom)
{
    return saturate((spacing - cornersTo) / (dotsFrom - cornersTo));
}

SeaBlown SeaBlownAt(float2 xz)
{
    SeaBlown o;
    o.gust = Gust(xz);
    o.breeze = BreezeWater(xz);
    o.lee = SeaLeeWind(xz);
    return o;
}

SeaBlown SeaBlownHere(float4 corners, float breeze, float spacing, float seenFrom, float2 xz)
{
    SeaBlown o;
    o.gust = corners.x;
    o.breeze = breeze;
    o.lee = corners.yzw;
    float own = SeaDotsOwn(spacing, GustCornersTo, GustDotsFrom);
    [branch] if (own > 0.0)
    {
        float afar = smoothstep(GustsSeenWithin, GustsGoneBy, seenFrom), gust = 0.0;
        [branch] if (afar < 1.0) gust = Gust(xz) * (1.0 - afar);
        [branch] if (afar > 0.0) gust += GustsFar(xz) * afar;
        o.gust = lerp(o.gust, gust, own);
        o.breeze = lerp(o.breeze, BreezeWater(xz), own);
        o.lee = lerp(o.lee, SeaLeeWind(xz), own);
    }
    return o;
}

SeaWeathered SeaWeatheredAt(float2 xz, float3 toSun)
{
    SeaWeathered o;
    o.over = Weather(xz);
    o.sunOver = SunWayLight(xz, o.over.x, toSun);
    return o;
}

SeaWeathered SeaWeatheredHere(float4 corners, float spacing, float2 xz, float3 toSun)
{
    SeaWeathered o;
    o.over = corners.xyz;
    o.sunOver = corners.w;
    float own = SeaDotsOwn(spacing, WeatherCornersTo, WeatherDotsFrom);
    [branch] if (own > 0.0)
    {
        SeaWeathered at = SeaWeatheredAt(xz, toSun);
        o.over = lerp(o.over, at.over, own);
        o.sunOver = lerp(o.sunOver, at.sunOver, own);
    }
    return o;
}

float SeaCloudedAt(float2 xz, float3 toSun)
{
    return lerp(1.0, CloudShadow(xz), _DuskSteady < 0.5 ? 1.0 : smoothstep(ShadowsBlur, ShadowsWhole, toSun.y));
}

float SeaCloudedHere(float corners, float spacing, float2 xz, float3 toSun)
{
    float own = SeaDotsOwn(spacing, CloudCornersTo, CloudDotsFrom);
    [branch] if (own > 0.0) corners = lerp(corners, SeaCloudedAt(xz, toSun), own);
    return corners;
}

float SeaRoughHere(float corners, float spacing, float2 xz)
{
    float own = SeaDotsOwn(spacing, WeatherCornersTo, WeatherDotsFrom);
    [branch] if (own > 0.0) corners = lerp(corners, SeaRough(xz), own);
    return corners;
}

half3 SeaAired(half3 color, float3 trueWS, float seenFrom, float clear)
{
    [branch] if (clear >= 1.0 && AirSeen(seenFrom) > AirHardlyAny) color = AiredBy(color, seenFrom);
    else color = lerp(HazeBehind(trueWS - _WorldSpaceCameraPos), color, AirSeenAt(trueWS) * clear);
    return color;
}

#endif
