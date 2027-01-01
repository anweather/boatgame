// The splash at the foot of a torn fall (TornFall.hlsl, which includes this in its middle, with _RIVER_TORN): drops thrown up along the foot and falling back, and the haze between them, with what
// a great fall has otherwise (_RIVER_GREAT): how soft its edge is, its peat, how its splash leans, and where its sunlight comes from.
#ifndef BOAT_TORN_SPLASH
#define BOAT_TORN_SPLASH

#ifdef _RIVER_GREAT
#define TORN_EDGE 1.6
#define TORN_PEAT half3(1.02, 0.77, 0.36)
#define TORN_LEANS(up) (0.09 * (up) + 0.06 * sin((up) * 2.3 + _RiverClock * 1.7))
#else
#define TORN_EDGE 0.05
#define TORN_PEAT half3(1.08, 0.74, 0.25)
#define TORN_LEANS(up) 0.0
#endif

half3 TornSun(Varyings i)
{
    #ifdef _RIVER_GREAT
    return GetMainLight().color * i.shone.a;
    #else
    Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
    return light.color * light.shadowAttenuation;
    #endif
}

half4 TornSplash(Varyings i, half3 sky)
{
    float x = i.more.x, up = i.run.z, high = i.more.w, great = i.froth.y, under = 0.0;
    [branch] if (i.more.z < -0.15) return 0.0;
    [branch] if (great < 1.0)
    {
        float cell = TornCell(i.more.y);
        float3 one = TornStrand(x, cell, i.run.y, 0.13), two = TornStrand(x + 0.37 * cell, cell * 0.71, i.run.y, 0.61);
        under = max(saturate(1.25 - 0.4 * one.x * one.x), saturate(1.25 - 0.4 * two.x * two.x) * 0.9) * smoothstep(0.0, 0.35, i.run.x);
    }
    float falls = saturate(i.run.x * 1.5 - 0.15), heaves = 0.0;
    [branch] if (great > 0.0) heaves = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, float2(x * 0.13 + TORN_LEANS(up), _RiverClock * 0.11), 3.5).r;
    under = lerp(under, falls * (0.25 + 0.75 * falls) * (0.15 + 1.9 * heaves * heaves + 0.3 * heaves), great) * smoothstep(-0.15, TORN_EDGE, i.more.z);
    float share = up / high, thins = 1.0 - share, amount = under * thins * lerp(thins, 1.0, great) * 1.35;
    [branch] if (amount < 0.06) return 0.0;
    float thrown = sqrt(19.62 * high), lives = thrown / 9.81, turn = _RiverClock / lives + x * 0.37, first = frac(turn), second = frac(turn + 0.5), a = first * lives, b = second * lives;
    float2 from = frac(float2(floor(turn), floor(turn + 0.5) + 0.37) * 0.7548777);
    #ifdef _RIVER_GREAT
    float finer = 1.9, broad = log2(max(fwidth(x), fwidth(up)) * (256.0 * finer) + 0.001) - 0.8;
    half4 dropsA = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, float2(x * finer + from.x, (up - thrown * a + 4.905 * a * a) * finer), broad);
    half4 dropsB = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, float2(x * finer + from.y, (up - thrown * b + 4.905 * b * b) * finer), broad);
    float shareA = saturate(1.6 - 1.6 * abs(2.0 * first - 1.0)), shareB = saturate(1.6 - 1.6 * abs(2.0 * second - 1.0));
    float lumps = max(max(dropsA.g, 0.8 * dropsA.r) * shareA, max(dropsB.g, 0.8 * dropsB.r) * shareB);
    float covers = smoothstep(0.95 - 0.42 * amount, 1.02 - 0.42 * amount, lumps) * lerp(0.95, 0.75, share);
    covers = max(covers, saturate(under) * thins * thins * saturate(up * 5.0) * (0.08 + 0.2 * heaves));
    #else
    half4 dropsA = SAMPLE_TEXTURE2D(_TornPicture, sampler_TornPicture, float2(x * 1.3 + from.x, (up - thrown * a + 4.905 * a * a) * 1.1));
    half4 dropsB = SAMPLE_TEXTURE2D(_TornPicture, sampler_TornPicture, float2(x * 1.3 + from.y, (up - thrown * b + 4.905 * b * b) * 1.1));
    float shareA = 1.0 - abs(2.0 * first - 1.0), lumps = max(dropsA.r * saturate(shareA * 1.6), dropsB.r * saturate(1.6 - shareA * 1.6));
    float covers = smoothstep(1.0 - amount, 1.12 - 0.8 * amount, lumps) * lerp(0.95, 0.7, share) * (1.0 - 0.35 * great), slow = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture,
        float2(x * 0.21, up * 0.17 - _RiverClock * 0.21), 4.0).r, haze = saturate(under * 1.4) * thins * lerp(thins, 1.0, great) * saturate(up * 9.0) * saturate(lerp(slow * 2.2 - 0.45,
        slow * 1.5 + 0.5 * lumps - 0.3, great));
    covers = 1.0 - (1.0 - covers) * (1.0 - lerp(0.72, 0.9, great) * haze);
    #endif
    #ifdef _RIVER_GREAT
    float3 seen = i.world - _WorldSpaceCameraPos;
    covers *= smoothstep(0.12, 0.5, abs(dot(seen, normalize(float3(i.place.z, -0.3, i.place.w)))) / max(length(seen), 0.01));
    #endif
    [branch] if (covers < 0.01) return 0.0;
    half3 sunlight = TornSun(i);
    return half4((0.55 + 0.5 * lumps) * lerp(half3(0.96, 0.95, 0.92), half3(0.96, 0.9, 0.76), i.run.w - 4.0) * (sky * 0.85 + sunlight * 0.4) * covers, covers);
}

#endif
