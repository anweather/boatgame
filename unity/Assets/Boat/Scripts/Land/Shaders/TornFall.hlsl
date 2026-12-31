// A river's fall torn (-torn-falls, 597, 612, 620, 629; its shape is LandPlan/Rivers/TornFall's, one sheet that knows how much water hangs at each place), for RiverWater.shader with _RIVER_TORN: glass over the lip, then ropes of water that lean over and under each other, two rows of them, each rope where the water that left the lip at that moment was sent, so its bends fall with it; torn into lumps, lace and drops by one small picture (TornPicture), sooner in a great fall than in a small one. Two sets of lumps ride down, each for half a life, so nothing is pulled long. Clear where it is whole, white where air is in it, amber where it is thick with peat; and soft puffs of mist turned to the eye where it strikes. How much of a dot is covered is asked first, and a gap asks for no light. A number that varies slowly is taken from the picture's red or green and stretched: its two leans are flat once blurred.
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
    return half4((dot(sky, half3(0.35, 0.45, 0.2)) * lerp(half3(1.1, 1.08, 1.02), half3(1.12, 1.05, 0.88), i.run.w - 2.0) + sunlight * 0.16) * a, a);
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

half4 TornSplash(Varyings i, half3 sky, half3 sunlight)
{
    float x = i.more.x, up = i.run.z, high = i.more.w, cell = TornCell(i.more.y);
    float3 one = TornStrand(x, cell, i.run.y, 0.13), two = TornStrand(x + 0.37 * cell, cell * 0.71, i.run.y, 0.61);
    float under = max(saturate(1.25 - 0.4 * one.x * one.x), saturate(1.25 - 0.4 * two.x * two.x) * 0.9) * smoothstep(0.0, 0.35, i.run.x);
    float great = i.froth.y, heaves = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, float2(x * 0.13, _RiverClock * 0.11), 3.5).r, falls = saturate(i.run.x * 1.5 - 0.15);
    under = lerp(under, falls * falls * (0.15 + 1.9 * heaves * heaves + 0.3 * heaves), great) * smoothstep(-0.15, 0.05, i.more.z);
    float share = up / high, thins = 1.0 - share, amount = under * thins * lerp(thins, 1.0, great) * 1.35;
    [branch] if (amount < 0.03) return 0.0;
    float thrown = sqrt(19.62 * high), lives = thrown / 9.81, turn = _RiverClock / lives + x * 0.37, first = frac(turn), second = frac(turn + 0.5), a = first * lives, b = second * lives;
    float2 from = frac(float2(floor(turn), floor(turn + 0.5) + 0.37) * 0.7548777);
    half4 dropsA = SAMPLE_TEXTURE2D(_TornPicture, sampler_TornPicture, float2(x * 1.3 + from.x, (up - thrown * a + 4.905 * a * a) * 1.1)), dropsB = SAMPLE_TEXTURE2D(_TornPicture, sampler_TornPicture, float2(x * 1.3 + from.y, (up - thrown * b + 4.905 * b * b) * 1.1));
    float shareA = 1.0 - abs(2.0 * first - 1.0), lumps = max(dropsA.r * saturate(shareA * 1.6), dropsB.r * saturate(1.6 - shareA * 1.6));
    float covers = smoothstep(1.0 - amount, 1.12 - 0.8 * amount, lumps) * lerp(0.95, 0.7, share) * (1.0 - 0.35 * great), slow = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, float2(x * 0.21, up * 0.17 - _RiverClock * 0.21), 4.0).r, haze = saturate(under * 1.4) * thins * lerp(thins, 1.0, great) * saturate(up * 9.0) * saturate(slow * 2.2 - 0.45);
    covers = 1.0 - (1.0 - covers) * (1.0 - lerp(0.72, 0.9, great) * haze);
    return half4((0.55 + 0.5 * lumps) * lerp(half3(0.96, 0.95, 0.92), half3(0.96, 0.9, 0.76), i.run.w - 4.0) * (sky * 0.85 + sunlight * 0.4) * covers, covers);
}

struct TornBody { float hung, amount, tears, blur, torn, near_, veil, rope, bulge, shade; };

TornBody TornRopes(float x, float since, float down, float high, float narrow, float hung, float2 stirs, float far, float away)
{
    TornBody m;
    float cell = TornCell(high);
    float3 one = TornStrand(x, cell, since, 0.13), two = TornStrand(x + 0.37 * cell, cell * 0.71, since, 0.61);
    float swells = lerp(1.0, 1.35, narrow) / (0.55 + 0.5 * min(hung, 1.4));
    one.x = one.x * swells + narrow * (one.z - 0.5) * 0.34 * since / one.y;
    two.y *= 1.0 - narrow;
    two.x *= swells;
    float over = saturate(1.0 - one.x * one.x), under = saturate(1.0 - two.x * two.x) * (1.0 - narrow), front = one.y * over - two.y * under, halo = saturate(1.4 - 0.55 * min(abs(one.x), abs(two.x)));
    m.hung = hung;
    m.rope = max(over, under);
    m.torn = saturate(down * lerp(0.36, 0.42, narrow) + lerp(0.35, 0.15, narrow) * stirs.y - lerp(0.05, 0.14, narrow));
    m.amount = max(0.3 * hung + m.rope, hung * smoothstep(lerp(0.9, 0.3, narrow), 0.0, down + lerp(0.7, 0.2, narrow) * stirs.y)) - 0.42 - 0.08 * m.torn;
    m.tears = lerp(0.225, 1.25, m.torn);
    m.blur = 0.05 + 0.14 * m.torn + 0.2 * far;
    m.near_ = halo * saturate(hung * 1.5) * m.torn;
    m.veil = saturate(hung * 1.2) * m.torn * halo * halo;
    m.bulge = 0.9 * saturate(m.rope * 3.0) * clamp(front > 0.0 ? one.x : two.x, -1.2, 1.2);
    m.shade = (1.0 - 0.45 * saturate(min(one.y * over, two.y * under) * 14.0) * saturate(1.0 - abs(front) * 30.0)) * lerp(1.0, 0.55 + 0.55 * m.rope, saturate(hung * 1.4 - 0.6));
    return m;
}

TornBody TornCurtain(float x, float since, float down, float edge, float hangs, float side_, float2 stirs, float far)
{
    TornBody m;
    half4 clot = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, float2(x * 0.31 + stirs.y * 0.05, (_RiverClock - since) * 1.55 + x * 0.05 + 0.4), 1.9);
    float low = saturate(down * 0.16), fallen = smoothstep(0.0, 0.7, down + 0.5 * stirs.y), frays = abs(side_) * fallen;
    float thrown = max(hangs + side_ * fallen * (stirs.y * (0.16 + 0.4 * low) + (clot.r - 0.5) * (0.5 + 0.5 * low) + (clot.b - 0.5) * 1.8), 0.0), hung = thrown * lerp(1.0, 0.45 + 0.9 * clot.r + 0.5 * stirs.x, fallen * 0.85) * smoothstep(-0.4, 0.35, edge + 0.4 * (clot.r - 0.5));
    float dense = saturate((0.4 * hung + 0.6 * thrown - 0.56) * 2.6);
    m.hung = thrown;
    m.torn = saturate(down * 1.3 + 0.6 * stirs.y + 0.3 * (hung - 0.6));
    m.amount = hung * 0.95 + 0.8 * dense - 0.56 + 0.55 * saturate(hangs * 2.0 - 0.3) * smoothstep(1.3, 0.1, down + 0.5 * stirs.y);
    m.tears = 1.0 + 0.35 * min(frays, 1.0) - 0.45 * dense;
    m.blur = 0.16 + 0.12 * dense + 0.15 * far;
    m.near_ = saturate(0.25 + 1.3 * hung + 0.25 * frays) * saturate(hung * 14.0) * fallen;
    m.veil = saturate(1.6 * thrown * hung * (0.6 + 0.6 * low) - 0.06) * fallen;
    m.rope = dense;
    m.bulge = 0.0;
    m.shade = lerp(1.0, 0.5 + 0.62 * clot.r + 0.3 * saturate(0.5 + stirs.x), max(dense, 0.35));
    return m;
}

half4 TornWater(Varyings i)
{
    half3 sky = i.sky.rgb;
    Light light = GetMainLight();
    [branch] if (i.run.w > 3.5) return TornSplash(i, sky, light.color * GetMainLight(TransformWorldToShadowCoord(i.world)).shadowAttenuation);
    [branch] if (i.run.w > 1.5) return TornMist(i, sky, light.color);
    float since = i.run.y, x = i.more.x, down = i.more.y, edge = i.more.z, great = i.more.w, peat = i.run.w, foot = i.froth.y, side_ = clamp(i.run.z, -2.5, 2.5);
    [branch] if (edge < -0.6) return 0.0;
    half4 slow = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, float2(x * 0.19, (_RiverClock - since) * 0.74), 4.0);
    float2 stirs = float2((slow.r - 0.5) * 2.4, (slow.g - 0.23) * 5.0);
    float broad = max(fwidth(x), fwidth(down)), low = saturate(down * 0.16), away = distance(i.world, _WorldSpaceCameraPos), far = saturate(broad * 5.0), narrow = smoothstep(0.4, 0.2, i.froth.x);
    x += stirs.x * (0.03 + 0.13 * low);
    TornBody m = (TornBody)0;
    [branch] if (great < 1.0) m = TornRopes(x, since, down, foot + down, narrow, max(i.run.x * (1.0 + 0.3 * stirs.x * low) + side_ * stirs.y * (0.1 + 0.55 * low), 0.0) * lerp(smoothstep(-0.25, 0.3, edge + 0.2 * stirs.x), 1.0, narrow), stirs, far, away);
    [branch] if (great > 0.0)
    {
        TornBody g = TornCurtain(x, since, down, edge, i.run.x, side_, stirs, far);
        m.hung = lerp(m.hung, g.hung, great);
        m.amount = lerp(m.amount, g.amount, great);
        m.tears = lerp(m.tears, g.tears, great);
        m.blur = lerp(m.blur, g.blur, great);
        m.torn = lerp(m.torn, g.torn, great);
        m.near_ = lerp(m.near_, g.near_, great);
        m.veil = lerp(m.veil, g.veil, great);
        m.rope = lerp(m.rope, g.rope, great);
        m.bulge = lerp(m.bulge, g.bulge, great);
        m.shade = lerp(m.shade, g.shade, great);
    }
    [branch] if (m.amount + 0.5 * m.tears + m.blur < 0.0 && m.near_ < 0.2 && m.veil < TornLeast) return 0.0;
    float turn = _RiverClock / TornLives + i.more.x * 0.11, first = floor(turn), a = turn - first, second = floor(turn + 0.5), b = turn + 0.5 - second;
    float wa = smoothstep(0.28, 0.72, 1.0 - abs(2.0 * a - 1.0)), wb = 1.0 - wa, even = 1.0 / sqrt(wa * wa + wb * wb);
    float2 since2 = since - TornLives * float2(a, b), late = max(since2, 0.0), path = TornPull * (TornSpeed * since2 + 4.905 * late * late);
    float2 offA = frac(first * float2(0.7548777, 0.5698403)), offB = frac(second * float2(0.7548777, 0.5698403) + 0.37);
    float soft = lerp(saturate(stirs.x * 1.6 + 0.6 * low + 0.35 * m.torn - 0.3) * (1.0 - 0.75 * saturate(m.hung - 0.5)), saturate(stirs.y * 1.4 + 0.5 * low - 0.2 + 0.6 * m.rope), great), dots = log2(max(broad, 0.0001) * 256.0) + lerp(1.3, 1.3, great) * soft - 0.5 * great, fine = lerp(smoothstep(10.0, 6.0, away), smoothstep(26.0, 14.0, away), great), drops = 0.0;
    half4 big = float4(0.0, 0.0, 0.0, 0.0), small_ = float4(0.0, 0.0, 0.0, 0.0);
    float finer = TornSmall * (1.0 + great * (0.25 + 0.65 * smoothstep(9.0, 4.0, away)));
    [branch] if (wa > 0.0) TornLumps(float2(x, path.x), offA, offB, wa, even, dots, fine, finer, big, small_, drops);
    [branch] if (wb > 0.0) TornLumps(float2(x, path.y), offB, offA, wb, even, dots, fine, finer, big, small_, drops);
    float lumps = 0.5 + big.r * lerp(0.75, 0.85 - 0.3 * low, great) + small_.r * lerp(0.5, 0.62 + 0.3 * low, great) * fine;
    m.blur += 0.22 * soft;
    float full = m.amount + (lumps - 0.5) * m.tears * (1.0 + 0.5 * soft * (1.0 - great)), cover = smoothstep(-m.blur, m.blur, full), torn = m.torn, rope = m.rope, hung = m.hung;
    float single = smoothstep(0.9 - 0.4 * m.near_, 0.97 - 0.28 * m.near_, drops) * saturate(m.near_ * 6.0 - 1.2 * (1.0 - great));
    float air = lerp(saturate(torn * 1.5 - 0.25 + (0.9 * (lumps - 0.5) + 0.5 * stirs.y + 0.35 * (hung - 0.6)) * lerp(1.0, smoothstep(0.1, 0.5, torn), narrow)), torn, great), veil = m.veil * (0.2 + 0.35 * lumps + 0.25 * stirs.x + 0.3 * great);
    float body = cover * lerp(lerp(0.62, 0.45, narrow), 0.72 + 0.27 * saturate(full * 4.0), air), a_ = max(1.0 - (1.0 - body) * (1.0 - saturate(veil)), single * 0.9);
    a_ *= saturate(foot * 5.0);
    [branch] if (a_ < TornLeast) return 0.0;
    float3 sun = normalize(_SunDirection.xyz), view = normalize(i.world - _WorldSpaceCameraPos), side = float3(i.place.w, 0.0, -i.place.z);
    half3 sunlight = light.color * GetMainLight(TransformWorldToShadowCoord(i.world)).shadowAttenuation;
    float bulge = m.bulge - lerp(0.3, 0.8, great) * clamp(i.run.z, -1.5, 1.5);
    float2 leans = big.ba * 1.1 + small_.ba * 0.9 * fine;
    leans *= lerp(1.0, 0.25 + 0.75 * air, narrow);
    float3 n = normalize(float3(i.place.z, 0.3, i.place.w) + side * (bulge - leans.x) + float3(0.0, leans.y, 0.0));
    half3 tint = lerp(half3(0.95, 0.94, 0.9), lerp(lerp(half3(0.95, 0.85, 0.6), half3(0.98, 0.9, 0.72), great), half3(1.08, 0.74, 0.25), saturate(lerp(hung - 0.35, 2.6 * hung - 1.95, great) + lerp(0.4, 0.25, great) * stirs.x)), peat);
    float lit = lerp(lerp(0.28 + 0.85 * lumps, lerp(0.34 + 0.85 * lumps, 0.72 + 0.36 * lumps, rope), great), lerp(0.95, 0.5 + 0.7 * smoothstep(0.7, 0.95, drops), great), single) * m.shade;
    half3 white = lit * tint * (sky * (0.55 + 0.45 * n.y) + sunlight * (0.05 + 0.5 * saturate(0.2 + 0.8 * dot(n, sun))));
    float through = max(dot(view, sun), 0.0);
    through *= through;
    white += tint * sunlight * (through * through * (0.9 - 0.45 * rope));
    half3 c = white;
    float clear_ = (1.0 - air) * (1.0 - single);
    [branch] if (clear_ > 0.01)
    {
        float rim = 1.0 - abs(dot(n, view));
        half3 glass = lerp(half3(0.05, 0.08, 0.07), half3(0.13, 0.07, 0.02), peat) * (sky + sunlight * 0.5) + SampleSH(reflect(view, n)) * (0.1 + 0.6 * rim * rim * rim);
        float shine = saturate(dot(reflect(view, n), sun));
        shine *= shine * shine * shine;
        shine *= shine;
        c = lerp(white, glass + sunlight * shine * shine * 0.9, clear_);
    }
    return half4(c * a_, a_);
}

#endif

#endif
