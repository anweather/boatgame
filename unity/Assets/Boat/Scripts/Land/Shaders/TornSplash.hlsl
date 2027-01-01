// The splash where a torn fall lands (-torn-falls), a part of TornFall.hlsl, and what a great fall's water has otherwise: its edge, its peat, how it leans, its sun.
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

struct TornBody { float4 holds, tears, looks, grain; float2 fine; };

TornBody TornRopes(float x, float since, float down, float high, float narrow, float edge, float hangs, float thicker, float2 stirs, float low, float broad, float away)
{
    TornBody m;
    float cell = TornCell(high), hung = max(hangs * (1.0 + 0.3 * stirs.x * low) + thicker * stirs.y * (0.1 + 0.55 * low), 0.0), torn = saturate(down * 0.36 + 0.35 * stirs.y - 0.05),
        film = 0.9 - down - 0.7 * stirs.y, second = saturate(3.0 - away * 0.28);
    [branch] if (narrow > 0.0)
    {
        torn = lerp(torn, saturate(down * 0.42 + 0.15 * stirs.y - 0.14), narrow);
        film = lerp(film, 0.9 - 3.0 * down - 0.6 * stirs.y, narrow);
        second *= 1.0 - narrow;
    }
    hung *= max(smoothstep(-0.25, 0.3, edge + 0.2 * stirs.x), narrow);
    float swells = (0.72 + 0.28 * second + 0.63 * narrow) / (0.55 + 0.5 * min(hung, 1.4));
    float3 one = TornStrand(x, cell, since, 0.13), two = float3(9.0, 0.0, 0.0);
    [branch] if (second > 0.0) two = TornStrand(x + 0.37 * cell, cell * 0.71, since, 0.61);
    one.x *= swells;
    two.x *= swells;
    [branch] if (narrow > 0.0) one.x += narrow * (one.z - 0.5) * 0.34 * since / one.y;
    float over = saturate(1.0 - one.x * one.x), under = saturate(1.0 - two.x * two.x) * second, hidden = two.y * under * second, front = one.y * over - hidden,
        halo = saturate(1.4 - 0.55 * min(abs(one.x), abs(two.x))), rope = max(over, under), lies = saturate(film);
    float full = saturate(hung * 1.5), soft = saturate(stirs.x * 1.6 + 0.6 * low + 0.35 * torn - 0.3) * (1.0 - 0.75 * saturate(hung - 0.5));
    m.holds = float4(hung, max(0.3 * hung + rope, hung * lies * lies * (3.0 - 2.0 * lies)) - 0.42 - 0.08 * torn, halo * full * torn, full * torn * halo * halo);
    m.tears = float4((0.225 + 1.025 * torn) * (1.0 + 0.5 * soft), 0.05 + 0.14 * torn + 0.2 * saturate(broad * 5.0) + 0.22 * soft, torn, 1.3 * soft);
    m.looks = float4(rope, 0.9 * saturate(rope * 3.0) * clamp(front > 0.0 ? one.x : two.x, -1.2, 1.2), (1.0 - 0.45 * saturate(min(hidden * 14.0,
        1.0 - abs(front) * 30.0))) * (1.0 - saturate(hung * 1.4 - 0.6) * (0.45 - 0.55 * rope)), 0.3);
    m.grain = float4(0.75, 0.5, 1.0, 1.2);
    m.fine = float2(saturate(2.5 - 0.25 * away), TornSmall);
    return m;
}

TornBody TornCurtain(float x, float since, float down, float edge, float hangs, float thicker, float2 stirs, float low, float broad, float away)
{
    TornBody m;
    half4 clot = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, float2(x * 0.31 + stirs.y * 0.05, (_RiverClock - since) * 1.55 + x * 0.05 + 0.4), 1.9);
    float fallen = smoothstep(0.0, 0.7, down + 0.5 * stirs.y), frays = abs(thicker) * fallen;
    float thrown = max(hangs + thicker * fallen * (stirs.y * (0.16 + 0.4 * low) + (clot.r - 0.5) * (0.5 + 0.5 * low) + (clot.b - 0.5) * 1.8), 0.0), hung = thrown * lerp(1.0,
        0.45 + 0.9 * clot.r + 0.5 * stirs.x, fallen * 0.85) * smoothstep(-0.4, 0.35, edge + 0.4 * (clot.r - 0.5));
    float dense = saturate((0.55 * hung + 0.45 * thrown - 0.6) * 2.0), soft = saturate(stirs.y * 1.4 + 0.5 * low - 0.2 + 0.6 * dense);
    m.holds = float4(thrown, hung * 0.95 + 0.95 * dense - 0.56 + 0.8 * saturate(hangs * 2.2 - 0.2) * smoothstep(1.5, 0.1, down + 0.5 * stirs.y),
        saturate(0.25 + 1.3 * hung + 0.25 * frays) * saturate(hung * 14.0) * fallen,
        saturate(1.6 * thrown * hung * (0.6 + 0.6 * low) - 0.06 + 0.45 * low * saturate(thrown * 3.0 - 0.3) * clot.r * smoothstep(-0.1, 0.8, edge)) * fallen);
    m.tears = float4(1.0 + 0.35 * min(frays, 1.0) - 0.45 * dense, 0.16 + 0.12 * dense + 0.15 * saturate(broad * 5.0) + 0.22 * soft, saturate(down * 1.3 + 0.6 * stirs.y + 0.3 * (thrown - 0.6)),
        1.2 * soft - 0.55 + 0.6 * low);
    m.looks = float4(dense, (clot.b - 0.5) * 2.2 * dense, lerp(1.0, 0.34 + 0.9 * clot.r + 0.34 * saturate(0.5 + stirs.x), max(dense, 0.35)), 0.8);
    m.grain = float4(0.95 - 0.3 * low, 0.62, 0.35 + 0.35 * low, 0.0);
    m.fine = float2(smoothstep(26.0, 14.0, away), TornSmall * (1.15 + 0.65 * smoothstep(9.0, 4.0, away)));
    return m;
}

#endif
