// The ice wall's shared drawing (W03): its sea level, the clip of what the curve of the world hides behind the sea, and the hashed noise both the face (IceWall.shader) and its mist (IceMist.shader) are painted with.
#ifndef BOAT_ICE_WALL_INCLUDED
#define BOAT_ICE_WALL_INCLUDED

#define ICE_SEA_LEVEL 0.0

void ClipBehindTheSea(float3 trueWS)
{
    float2 flat = trueWS.xz - _WorldSpaceCameraPos.xz;
    float away = length(flat);
    float eye = EyeOver(ICE_SEA_LEVEL);
    float bentY = trueWS.y - WorldDrop(away);
    float below = (_WorldSpaceCameraPos.y - bentY) / max(away, 1.0);
    float met = SeaMetBy(below, eye);
    clip(met > 0.0 && met < away ? -1.0 : 1.0);
}

float IceHash(float i)
{
    return frac(sin(fmod(i, 997.0) * 12.9898 + floor(i / 997.0) * 78.233) * 43758.5453);
}

float IceNoise(float x)
{
    float i = floor(x), f = frac(x);
    return lerp(IceHash(i), IceHash(i + 1.0), f * f * (3.0 - 2.0 * f));
}

float IceNoise2(float2 at)
{
    float2 i = floor(at), f = frac(at);
    f = f * f * (3.0 - 2.0 * f);
    float a = IceHash(i.x + i.y * 57.0), b = IceHash(i.x + 1.0 + i.y * 57.0);
    float c = IceHash(i.x + (i.y + 1.0) * 57.0), d = IceHash(i.x + 1.0 + (i.y + 1.0) * 57.0);
    return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
}

#endif
