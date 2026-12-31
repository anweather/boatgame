// A river's fall torn (-torn-falls, 597, 612, 620, 629, 631; its shape is LandPlan/Rivers/TornFall's, one sheet that knows how much water hangs at each
// place), for RiverWater.shader with _RIVER_TORN: by the size of the fall (TornFall.Great, told by each corner) a small one is ropes (TornRopes) and a
// wide or high one lumps, lace and drops in curtains round a dense one (TornCurtain), between them one goes over into the other. The ropes: glass over
// the lip, then ropes of water that lean over and under each other, two rows of them, each rope where the water that left the lip at that moment was
// sent, so its bends fall with it; torn into lumps, lace and drops by one small picture (TornPicture), sooner in a great fall than in a small one. Two
// sets of lumps ride down, each for half a life, so nothing is pulled long. Clear where it is whole, white where air is in it, amber where it is thick
// with peat; and soft puffs of mist turned to the eye where it strikes. How much of a dot is covered is asked first, and a gap asks for no light. A
// number that varies slowly is taken from the picture's red or green and stretched: its two leans are flat once blurred.
#ifndef BOAT_TORN_FALL
#define BOAT_TORN_FALL

TEXTURE2D(_TornPicture);
SAMPLER(sampler_TornPicture);

static const float TornWhole = 24.0, TornPlain = 37.0, TornLeast = 0.03, TornLives = 0.42, TornSpeed = 1.25, TornSmall = 1.53, TornPull = 0.8;
static const float2x2 TornTurned = float2x2(0.55, 0.27, -0.27, 0.55);

float TornCell(float high) { return 0.42 + 0.4 * sqrt(high * 0.2039); }

float3 TornStrand(float x, float wide, float since, float own)
{
    float cell = floor(x / wide), h = frac(cell * 0.7548777 + own), g = frac(cell * 0.5698403 + own * 1.7), from = _RiverClock - since;
    float2 bends = sin(from * (float2(7.0, 17.0) + float2(3.0, 6.0) * h) + 40.0 * g);
    float thick = min((0.1 + 0.3 * g * g + 0.03 * bends.y) * (1.0 + 0.25 * since), 0.42), room = 0.47 - thick, sways = (bends.x + 0.6 * bends.y) * (0.05 + 0.13 * since);
    return float3((x / wide - cell - 0.5 - clamp((h - 0.5) * 0.3 + sways, -room, room)) / thick, thick * wide, h);
}

#ifdef _RIVER_TORN
float TornBulges(float4 run, float4 more, float4 way)
{
    float cell = TornCell(way.w + more.y), since = max(run.y, 0.0);
    float3 one = TornStrand(more.x, cell, since, 0.13), two = TornStrand(more.x + 0.37 * cell, cell * 0.71, since, 0.61);
    return max(one.y * saturate(1.0 - one.x * one.x), two.y * saturate(1.0 - two.x * two.x)) * saturate(since * 4.0) * (0.4 + 0.5 * min(run.x, 1.2)) * (1.0 - more.w);
}

float TornNear(float3 p) { return smoothstep(TornPlain, TornWhole, distance(p, _WorldSpaceCameraPos)); }

float3 TornPuff(float3 centre, float4 run, float4 way, out float age)
{
    age = frac(_RiverClock * (0.2 + 0.08 * run.z) + run.z * 7.3);
    float size = way.w * (0.65 + 0.85 * age) * TornNear(centre);
    centre += float3(way.x, 0.0, way.y) * (0.7 * age) + float3(0.0, way.w * (0.25 + 0.7 * age), 0.0);
    return centre + UNITY_MATRIX_V[0].xyz * (run.x * size * 1.3) + UNITY_MATRIX_V[1].xyz * (run.y * size);
}

half4 TornMist(Varyings i, half3 sky, half3 sunlight)
{
    float2 q = i.run.xy;
    float age = i.more.w, round_ = saturate(1.0 - dot(q, q));
    [branch] if (round_ <= 0.0) return 0.0;
    float clump = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, q * 0.13 + i.run.z * 5.3 + float2(0.0, -_RiverClock * 0.03), 4.0).r;
    float a = round_ * round_ * (0.35 + 0.9 * clump) * saturate(4.0 * age * (1.0 - age)) * lerp(0.24, 0.52, i.froth.x) * (1.0 + 0.1 * i.more.z);
    #ifdef _RIVER_GREAT
    float3 off = i.world - _WorldSpaceCameraPos;
    float bows = 1.0, shines = 0.1;
    [branch] if (i.froth.y > GreatPlumeFrom)
    {
        float far = GreatPlumeFar(off), thins = lerp((1.0 - age) * (1.0 - age), 1.0 - age, far);
        a = round_ * round_ * (0.25 + 0.9 * clump) * saturate(6.0 * age) * thins * lerp(0.24, 0.95, far) * smoothstep(9.0, 26.0, length(off.xz));
        bows = smoothstep(17.0, 12.0, GreatPlumeHigh(age));
        shines = lerp(0.1, 0.5, far);
    }
    else
    {
        half4 flung = SAMPLE_TEXTURE2D(_TornPicture, sampler_TornPicture, q * float2(0.9, 0.7) + float2(i.run.z * 5.3, age * (2.6 * age - 1.9)));
        float near_ = smoothstep(1.5, 7.0, length(off));
        a = round_ * saturate(5.0 * age * (1.0 - age)) * max(round_ * near_ * (0.04 + 0.2 * clump * flung.r), 0.7 * smoothstep(0.74, 0.86, flung.g + 0.12 * round_));
        [branch] if (a < 0.004) return 0.0;
        return half4((dot(sky, half3(0.35, 0.45, 0.2)) * half3(1.1, 1.06, 0.97) + sunlight * (i.shone.a * 0.35)) * a, a);
    }
    half3 bow = GreatBow(off / max(length(off), 0.001), normalize(_SunDirection.xyz), sunlight) * saturate(round_ * 2.0) * saturate(5.0 * age * (1.0 - age));
    bow *= i.shone.a * bows;
    float shone = saturate(0.3 * dot(bow, half3(1.0, 1.0, 1.0)));
    half3 misty = (dot(sky, half3(0.35, 0.45, 0.2)) * half3(1.1, 1.06, 0.97) + sunlight * shines) * a;
    return half4(misty + bow * (0.18 * (0.4 + 0.6 * saturate(a * 6.0))), max(a, 0.2 * shone));
    #else
    return half4((dot(sky, half3(0.35, 0.45, 0.2)) * lerp(half3(1.1, 1.08, 1.02), half3(1.12, 1.0, 0.76), i.run.w - 2.0) + sunlight * 0.16) * a, a);
    #endif
}

void TornLumps(float2 at, float2 off, float2 other, float share, float even, float dots, float fine, float finer, inout half4 big, inout half4 small_, inout float drops)
{
    half4 one = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, mul(at, TornTurned) + off, dots - 1.4);
    big += (one - 0.5) * (share * even);
    float drop = one.g;
    [branch] if (fine > 0.0)
    {
        half4 less = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, at * finer + other, dots - 0.9 + log2(finer * 0.65));
        small_ += (less - 0.5) * (share * even);
        drop = max(drop, less.g);
    }
    drops = max(drops, drop * saturate(share * even * 1.6));
}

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
    float covers = smoothstep(1.0 - amount, 1.12 - 0.8 * amount, lumps) * lerp(0.95, 0.7, share) * (1.0 - 0.35 * great);
    float slow = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, float2(x * 0.21, up * 0.17 - _RiverClock * 0.21), 4.0).r;
    float haze = saturate(under * 1.4) * thins * lerp(thins, 1.0, great) * saturate(up * 9.0) * saturate(lerp(slow * 2.2 - 0.45, slow * 1.5 + 0.5 * lumps - 0.3, great));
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
    float cell = TornCell(high);
    float hung = max(hangs * (1.0 + 0.3 * stirs.x * low) + thicker * stirs.y * (0.1 + 0.55 * low), 0.0);
    float torn = saturate(down * 0.36 + 0.35 * stirs.y - 0.05);
    float film = 0.9 - down - 0.7 * stirs.y;
    float second = saturate(3.0 - away * 0.28);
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
    float over = saturate(1.0 - one.x * one.x);
    float under = saturate(1.0 - two.x * two.x) * second;
    float hidden = two.y * under * second;
    float front = one.y * over - hidden;
    float halo = saturate(1.4 - 0.55 * min(abs(one.x), abs(two.x)));
    float rope = max(over, under);
    float lies = saturate(film);
    float full = saturate(hung * 1.5), soft = saturate(stirs.x * 1.6 + 0.6 * low + 0.35 * torn - 0.3) * (1.0 - 0.75 * saturate(hung - 0.5));
    m.holds = float4(hung, max(0.3 * hung + rope, hung * lies * lies * (3.0 - 2.0 * lies)) - 0.42 - 0.08 * torn, halo * full * torn, full * torn * halo * halo);
    m.tears = float4((0.225 + 1.025 * torn) * (1.0 + 0.5 * soft), 0.05 + 0.14 * torn + 0.2 * saturate(broad * 5.0) + 0.22 * soft, torn, 1.3 * soft);
    m.looks = float4(
        rope,
        0.9 * saturate(rope * 3.0) * clamp(front > 0.0 ? one.x : two.x, -1.2, 1.2),
        (1.0 - 0.45 * saturate(min(hidden * 14.0, 1.0 - abs(front) * 30.0))) * (1.0 - saturate(hung * 1.4 - 0.6) * (0.45 - 0.55 * rope)),
        0.3);
    m.grain = float4(0.75, 0.5, 1.0, 1.2);
    m.fine = float2(saturate(2.5 - 0.25 * away), TornSmall);
    return m;
}

TornBody TornCurtain(float x, float since, float down, float edge, float hangs, float thicker, float2 stirs, float low, float broad, float away)
{
    TornBody m;
    half4 clot = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, float2(x * 0.31 + stirs.y * 0.05, (_RiverClock - since) * 1.55 + x * 0.05 + 0.4), 1.9);
    float fallen = smoothstep(0.0, 0.7, down + 0.5 * stirs.y), frays = abs(thicker) * fallen;
    float thrown = max(hangs + thicker * fallen * (stirs.y * (0.16 + 0.4 * low) + (clot.r - 0.5) * (0.5 + 0.5 * low) + (clot.b - 0.5) * 1.8), 0.0);
    float hung = thrown * lerp(1.0, 0.45 + 0.9 * clot.r + 0.5 * stirs.x, fallen * 0.85) * smoothstep(-0.4, 0.35, edge + 0.4 * (clot.r - 0.5));
    float dense = saturate((0.55 * hung + 0.45 * thrown - 0.6) * 2.0), soft = saturate(stirs.y * 1.4 + 0.5 * low - 0.2 + 0.6 * dense);
    m.holds = float4(
        thrown,
        hung * 0.95 + 0.95 * dense - 0.56 + 0.8 * saturate(hangs * 2.2 - 0.2) * smoothstep(1.5, 0.1, down + 0.5 * stirs.y),
        saturate(0.25 + 1.3 * hung + 0.25 * frays) * saturate(hung * 14.0) * fallen,
        saturate(1.6 * thrown * hung * (0.6 + 0.6 * low) - 0.06 + 0.45 * low * saturate(thrown * 3.0 - 0.3) * clot.r * smoothstep(-0.1, 0.8, edge)) * fallen);
    m.tears = float4(
        1.0 + 0.35 * min(frays, 1.0) - 0.45 * dense,
        0.16 + 0.12 * dense + 0.15 * saturate(broad * 5.0) + 0.22 * soft,
        saturate(down * 1.3 + 0.6 * stirs.y + 0.3 * (thrown - 0.6)),
        1.2 * soft - 0.55 + 0.6 * low);
    m.looks = float4(dense, (clot.b - 0.5) * 2.2 * dense, lerp(1.0, 0.34 + 0.9 * clot.r + 0.34 * saturate(0.5 + stirs.x), max(dense, 0.35)), 0.8);
    m.grain = float4(0.95 - 0.3 * low, 0.62, 0.35 + 0.35 * low, 0.0);
    m.fine = float2(smoothstep(26.0, 14.0, away), TornSmall * (1.15 + 0.65 * smoothstep(9.0, 4.0, away)));
    return m;
}

half4 TornWater(Varyings i)
{
    half3 sky = i.sky.rgb;
    Light light = GetMainLight();
    [branch] if (i.run.w > 3.5) return TornSplash(i, sky);
    [branch] if (i.run.w > 1.5) return TornMist(i, sky, light.color);
    float since = i.run.y, x = i.more.x, down = i.more.y, edge = i.more.z, great = i.more.w, peat = i.run.w, foot = i.froth.y, thicker = clamp(i.run.z, -2.5, 2.5);
    [branch] if (edge < -0.6) return 0.0;
    half4 slow = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, float2(x * 0.19, (_RiverClock - since) * 0.74), 4.0);
    float2 stirs = float2((slow.r - 0.5) * 2.4, (slow.g - 0.23) * 5.0);
    float3 seen = i.world - _WorldSpaceCameraPos;
    float broad = max(fwidth(x), fwidth(down)), low = saturate(down * 0.16), away = length(seen), narrow = smoothstep(0.4, 0.2, i.froth.x);
    x += stirs.x * (0.03 + 0.13 * low);
    TornBody m = (TornBody)0;
    [branch] if (great < 1.0) m = TornRopes(x, since, down, foot + down, narrow, edge, i.run.x, thicker, stirs, low, broad, away);
    [branch] if (great > 0.0)
    {
        TornBody g = TornCurtain(x, since, down, edge, i.run.x, thicker, stirs, low, broad, away);
        m.holds = lerp(m.holds, g.holds, great);
        m.tears = lerp(m.tears, g.tears, great);
        m.looks = lerp(m.looks, g.looks, great);
        m.grain = lerp(m.grain, g.grain, great);
        m.fine = lerp(m.fine, g.fine, great);
    }
    float hung = m.holds.x, near_ = m.holds.z, blur = m.tears.y, torn = m.tears.z, rope = m.looks.x, fine = m.fine.x;
    [branch] if (max(m.holds.y + 0.32 * m.tears.x + blur, m.holds.w * great - TornLeast) < 0.0 && near_ < 0.2 || hung < 0.02 && down > 0.7) return 0.0;
    float turn = _RiverClock / TornLives + i.more.x * 0.11, first = floor(turn), a = turn - first, second = floor(turn + 0.5), b = turn + 0.5 - second;
    float wa = smoothstep(0.28, 0.72, 1.0 - abs(2.0 * a - 1.0)), wb = 1.0 - wa, even = 1.0 / sqrt(wa * wa + wb * wb);
    float2 since2 = since - TornLives * float2(a, b), late = max(since2, 0.0), path = TornPull * (TornSpeed * since2 + 4.905 * late * late);
    float2 offA = frac(first * float2(0.7548777, 0.5698403)), offB = frac(second * float2(0.7548777, 0.5698403) + 0.37);
    float dots = log2(max(broad, 0.0001) * 256.0) + m.tears.w, drops = 0.0;
    half4 big = float4(0.0, 0.0, 0.0, 0.0), small_ = float4(0.0, 0.0, 0.0, 0.0);
    [branch] if (wa > 0.0) TornLumps(float2(x, path.x), offA, offB, wa, even, dots, fine, m.fine.y, big, small_, drops);
    [branch] if (wb > 0.0) TornLumps(float2(x, path.y), offB, offA, wb, even, dots, fine, m.fine.y, big, small_, drops);
    float lumps = 0.5 + big.r * m.grain.x + small_.r * m.grain.y * fine;
    float full = m.holds.y + (lumps - 0.5) * m.tears.x, cover = smoothstep(-blur, blur, full);
    float single = m.grain.z * smoothstep(0.9 - 0.4 * near_, 0.97 - 0.28 * near_, drops) * saturate(near_ * 6.0 - m.grain.w);
    float stirred = 0.9 * (lumps - 0.5) + 0.5 * stirs.y + 0.35 * (hung - 0.6), clearest = 0.62;
    [branch] if (narrow > 0.0)
    {
        stirred *= lerp(1.0, smoothstep(0.1, 0.5, torn), narrow);
        clearest = lerp(0.62, 0.45, narrow);
    }
    float air = saturate(torn * 1.5 - 0.25 + stirred), amber = hung - 0.35 + 0.4 * stirs.x, lit = lerp(0.28 + 0.85 * lumps, 0.95, single);
    half3 pale = half3(0.95, 0.85, 0.6);
    [branch] if (great > 0.0)
    {
        air = lerp(air, torn, great);
        amber = lerp(amber, 2.6 * hung - 1.95 + 0.25 * stirs.x, great);
        lit = lerp(lit, lerp(lerp(0.34 + 0.85 * lumps, 0.72 + 0.36 * lumps, rope), 0.5 + 0.7 * smoothstep(0.7, 0.95, drops), single), great);
        pale = lerp(pale, half3(0.98, 0.9, 0.72), great);
    }
    float veil = m.holds.w * (0.2 + 0.35 * lumps + 0.25 * stirs.x + 0.3 * great);
    float body = cover * lerp(clearest, 0.72 + 0.27 * saturate(full * 4.0), air), a_ = max(body + saturate(veil) * (1.0 - body), single * 0.9);
    a_ *= saturate(foot * 5.0);
    [branch] if (a_ < TornLeast) return 0.0;
    float3 sun = normalize(_SunDirection.xyz), view = seen / away;
    half3 sunlight = TornSun(i);
    float bulge = m.looks.y - m.looks.w * clamp(i.run.z, -1.5, 1.5);
    float2 leans = big.ba * 1.1 + small_.ba * 0.9 * fine;
    [branch] if (narrow > 0.0) leans *= lerp(1.0, 0.25 + 0.75 * air, narrow);
    bulge -= leans.x;
    float3 n = normalize(float3(i.place.z + i.place.w * bulge, 0.3 + leans.y, i.place.w - i.place.z * bulge));
    half3 tint = lerp(half3(0.95, 0.94, 0.9), lerp(pale, TORN_PEAT, saturate(amber)), peat);
    lit *= m.looks.z;
    half3 white = lit * tint * (sky * (0.55 + 0.45 * n.y) + sunlight * (0.05 + 0.5 * saturate(0.2 + 0.8 * dot(n, sun))));
    float through = dot(view, sun);
    [branch] if (through > 0.25)
    {
        through *= through;
        white += tint * sunlight * (through * through * (0.9 - 0.45 * rope));
    }
    half3 c = white;
    float clear_ = (1.0 - air) * (1.0 - single);
    [branch] if (clear_ > 0.01)
    {
        float rim = 1.0 - abs(dot(n, view));
        float3 mirrored = reflect(view, n);
        half3 glass = lerp(half3(0.05, 0.08, 0.07), half3(0.13, 0.07, 0.02), peat) * (sky + sunlight * 0.5) + SampleSH(mirrored) * (0.1 + 0.6 * rim * rim * rim);
        float shine = pow(saturate(dot(mirrored, sun)), 16.0);
        c = lerp(white, glass + sunlight * shine * 0.9, clear_);
    }
    #ifdef _RIVER_GREAT
    c += tint * i.shone.rgb;
    return GreatBehind(half4(c * a_, a_), i.positionCS, view, i.place.zw, leans + float2(stirs.x * 0.2, 0.0), lit, sunlight, sky, peat);
    #else
    return half4(c * a_, a_);
    #endif
}

#endif

#endif
