// The wind shadow as the shaders read it (#1183): WindShadow.At's own sums on the numbers it hands over (WindShadow.Pack).
// _SeaWindLee: how many hills (0: none, and every sum here gives 1), the wind's own share, the two patches' phases.
// A shader that asks it at every pixel or texel names the keyword SEA_LEE (Sea.cs turns it on with -wind-shadow) and says SEA_LEE_COMPILED before it
// includes this; without the keyword nothing here is compiled into it. What asks once a vertex (the grass, the trees, the wake) goes by the number alone.
// SeaLeeWind: the wind's share at a place (x), how deep the shade is (y), how dark a cat's paw lies on it (z).
#ifndef BOAT_SEA_LEE
#define BOAT_SEA_LEE

#if defined(SEA_LEE_COMPILED) && !defined(SEA_LEE)

float3 SeaLeeWind(float2 world) { return float3(1.0, 0.0, 0.0); }
float SeaLeeGusted(float open, float3 lee) { return open; }
float SeaLeeLowered(float3 lee) { return 1.0; }
float SeaLeeGust(float open, float2 world) { return open; }
float SeaLeeWaves(float2 world) { return 1.0; }

#else

float4 _SeaWindLee;
float4 _SeaWindLeeWay;
float4 _SeaWindLeeHills[18];

float LeeS(float a, float b, float x)
{
    float t = saturate((x - a) / (b - a));
    return t * t * (3.0 - 2.0 * t);
}

float3 SeaLeeWind(float2 world)
{
    if (_SeaWindLee.x < 0.5) return float3(1.0, 0.0, 0.0);
    float open = 1.0, beside = 0.0, gust = 0.0, falls = 0.0;
    float2 way = _SeaWindLeeWay.xy;
    for (int i = 0; i < (int)_SeaWindLee.x; i++)
    {
        float4 A = _SeaWindLeeHills[i * 3], B = _SeaWindLeeHills[i * 3 + 1], C = _SeaWindLeeHills[i * 3 + 2];
        float2 d = world - A.xy;
        float along = dot(d, way), across = way.x * d.y - way.y * d.x, off = abs(across), high = A.z, wide = A.w;
        if (along <= -B.x - 2.0 * high || along >= 26.5 * high) continue;
        float outside = 1.5 * max(high, wide), lee = min(wide, 300.0), edge = 0.15 * lee + 0.09 * max(along, 0.0);
        if (off >= max(2.0 * wide + outside, lee + edge)) continue;
        beside += B.y * LeeS(1.0, 0.4, abs(along) / (B.x + 2.0 * high)) * LeeS(1.2 * wide, 2.0 * wide, off) * LeeS(2.0 * wide + outside, 2.0 * wide, off);
        float heights = along / high, behind = B.z * LeeS(0.5, 4.5, heights) * LeeS(26.0, 10.0, heights);
        if (behind <= 0.0) continue;
        float inside = LeeS(lee + edge, lee - edge, off);
        open *= 1.0 - 0.7 * behind * inside;
        float bends = B.w + 1.4 * sin(along / 170.0 + B.w);
        float a = sin(along * (6.2831853 / 420.0) - _SeaWindLee.z + B.w + 2.6 * sin(across / 30.0 + bends));
        float b = sin(along * (6.2831853 / 270.0) - _SeaWindLee.w + 1.8 * sin(across / 51.0 - 2.0 * bends));
        gust += 4.0 * inside * (1.0 - inside) * behind * (0.6 * a + 0.4 * b);
        if (C.z <= 0.0) continue;
        float past = along - C.w, ahead = C.y - past, spread = 22.0 + 0.3 * max(past, 0.0), length = 60.0 + 0.35 * C.y;
        falls = max(falls, C.z * LeeS(0.0, 12.0, ahead) * LeeS(length, 0.4 * length, ahead) * LeeS(spread, 0.5 * spread, abs(across - C.x)) * LeeS(-20.0, 20.0, past));
    }
    float own = _SeaWindLee.y, shade = own * (1.0 - open);
    float blown = (1.0 - shade) * (1.0 + own * min(beside, 0.6)) * (1.0 + own * 0.45 * clamp(gust, -1.0, 1.0));
    float paw = own * max(0.55 * smoothstep(0.05, 1.0, gust), falls);
    return float3(lerp(blown, max(blown, 1.2), own * falls), shade, paw);
}

float SeaLeeGusted(float open, float3 lee)
{
    return _SeaWindLee.x < 0.5 ? open : max(open * lee.x, 0.25);
}

float SeaLeeLowered(float3 lee)
{
    return _SeaWindLee.x < 0.5 ? 1.0 : lerp(1.0, 0.35, lee.y / 0.7);
}

float SeaLeeGust(float open, float2 world)
{
    return SeaLeeGusted(open, SeaLeeWind(world));
}

float SeaLeeWaves(float2 world)
{
    return SeaLeeLowered(SeaLeeWind(world));
}

#endif

#endif
