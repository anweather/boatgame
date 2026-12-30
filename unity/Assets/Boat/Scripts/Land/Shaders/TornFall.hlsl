// A river's fall torn (-torn-falls, 597, 612, 620; its shape is LandPlan/Rivers/TornFall's, one sheet that knows how much water hangs at each place), for RiverWater.shader with
// _RIVER_TORN: glass bent over the lip, then lumps, strings and drops round holes, all read from one small picture (TornPicture). Two sets of them ride down with the water, each for half
// a life, so nothing is pulled long; a slow part of the same picture makes them coarse here and fine there, keen or veiled, and sends the water in pulses. Lit by the sky and the sun, lit
// through with the sun behind it, amber where it is thick with peat; and soft puffs of mist turned to the eye where it strikes. How much of a dot is covered is asked first, and a gap asks
// for no light. A number that varies slowly is taken from the picture's red or green and stretched: its two leans are flat once blurred.
#ifndef BOAT_TORN_FALL
#define BOAT_TORN_FALL

TEXTURE2D(_TornPicture);
SAMPLER(sampler_TornPicture);

static const float TornWhole = 24.0, TornPlain = 37.0, TornLeast = 0.012, TornLives = 0.42, TornSpeed = 1.25, TornSmall = 1.53, TornPull = 0.8;
static const float2x2 TornTurned = float2x2(0.55, 0.27, -0.27, 0.55);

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
    float a = round_ * round_ * (0.35 + 0.9 * clump) * saturate(4.0 * age * (1.0 - age)) * lerp(0.24, 0.52, i.froth.x);
    return half4((dot(sky, half3(0.35, 0.45, 0.2)) * half3(1.1, 1.08, 1.02) + sunlight * 0.16) * a, a);
}

float TornPath(float since)
{
    float q = max(since, 0.0);
    return TornSpeed * since + 4.905 * q * q;
}

half4 TornWater(Varyings i)
{
    half3 sky = i.sky.rgb;
    Light light = GetMainLight();
    [branch] if (i.run.w > 1.5) return TornMist(i, sky, light.color);
    float since = i.run.y, x = i.more.x, down = i.more.y, edge = i.more.z, peat = i.run.w, foot = i.froth.y;
    [branch] if (edge < -0.6) return 0.0;
    half4 slow = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, float2(x * 0.19, (_RiverClock - since) * 0.74), 4.0);
    float2 stirs = float2((slow.r - 0.5) * 2.4, (slow.g - 0.23) * 5.0);
    half4 rope = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, float2(x * 0.31 + stirs.y * 0.05, (_RiverClock - since) * 1.55 + x * 0.05 + 0.4), 1.9);
    float broad = max(fwidth(x), fwidth(down)), fallen = smoothstep(0.0, 0.7, down + 0.5 * stirs.y), low = saturate(down * 0.16);
    x += stirs.x * (0.03 + 0.13 * low);
    float hung = max(i.run.x * lerp(1.0, 0.3 + 1.15 * rope.r + 0.7 * stirs.x, fallen * 0.9) + clamp(i.run.z, -2.5, 2.5) * fallen * (stirs.y * (0.12 + 0.5 * low) + (rope.b - 0.5) * 0.7), 0.0);
    [branch] if (hung < 0.02 && fallen > 0.9) return 0.0;
    float turn = _RiverClock / TornLives + i.more.x * 0.11, first = floor(turn), a = turn - first, second = floor(turn + 0.5), b = turn + 0.5 - second;
    float wa = smoothstep(0.28, 0.72, 1.0 - abs(2.0 * a - 1.0)), wb = 1.0 - wa, even = 1.0 / sqrt(wa * wa + wb * wb);
    wa *= even;
    wb *= even;
    float2 atA = float2(x, TornPull * TornPath(since - a * TornLives)), atB = float2(x, TornPull * TornPath(since - b * TornLives));
    float2 offA = frac(first * float2(0.7548777, 0.5698403)), offB = frac(second * float2(0.7548777, 0.5698403) + 0.37);
    float dots = log2(max(broad, 0.0001) * 256.0), coarse = dots - 1.4, close_ = dots - 0.9;
    half4 bigA = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, mul(atA, TornTurned) + offA, coarse),
        bigB = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, mul(atB, TornTurned) + offB, coarse);
    float fine = saturate(1.35 - broad * 27.0);
    half4 smallA = 0.5, smallB = 0.5;
    [branch] if (fine > 0.0)
    {
        smallA = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, atA * TornSmall + offB, close_);
        smallB = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, atB * TornSmall + offA, close_);
    }
    half4 big = (bigA - 0.5) * wa + (bigB - 0.5) * wb, small_ = (smallA - 0.5) * wa + (smallB - 0.5) * wb;
    float whole = saturate(0.75 + 1.3 * stirs.x - 0.6 * low), soft = saturate(stirs.y * 1.6 + 0.9 * low - 0.35) * fallen;
    float lumps = 0.5 + big.r * lerp(0.95, 0.2 + 1.0 * whole, fine) + small_.r * (1.1 - 0.85 * whole) * fine;
    float drops = max(max(smallA.g, bigA.g) * saturate(wa * 1.6), max(smallB.g, bigB.g) * saturate(wb * 1.6));
    hung *= smoothstep(-0.4, 0.3, edge + big.r * 0.5);
    float amount = hung + fallen * (0.1 * big.r + clamp(abs(i.run.z), 0.0, 2.0) * (big.r * 0.24 + small_.r * 0.18));
    float blur = 0.26 + 0.4 * soft + 0.2 * saturate(broad * 5.0), breaks = smoothstep(0.08, 0.75, down + 0.55 * stirs.y + 0.3 * (hung - 0.6));
    float cover = smoothstep(1.0 - amount - blur, 1.0 - amount + blur, lumps) * breaks, thick = saturate((hung - 0.6) * 1.7);
    float single = smoothstep(0.84 - 0.45 * amount - 0.06 * min(abs(i.run.z), 2.0), 0.94 - 0.3 * amount, drops) * smoothstep(0.0, 0.12, amount) * fallen;
    float veil = saturate(hung * hung * 0.9 + 0.12 * hung) * (0.4 + 0.6 * lumps) * fallen + 0.3 * soft * saturate(hung * 1.5), shows = max(cover, single);
    float a_ = max(1.0 - (1.0 - shows) * (1.0 - veil), thick * lerp(0.7, 0.94, breaks));
    float mists = smoothstep(max(0.9, 0.17 * (foot + down)), 0.0, foot) * 0.7;
    a_ = lerp(a_, saturate(hung * 0.9), mists);
    float glassy = 0.0;
    [branch] if (breaks < 1.0)
    {
        glassy = (1.0 - breaks) * (1.0 - cover) * max(smoothstep(fallen - 0.25, fallen + 0.1, lumps), thick);
        a_ = max(a_, 0.55 * glassy);
    }
    [branch] if (a_ < TornLeast) return 0.0;
    float3 sun = normalize(_SunDirection.xyz), view = normalize(i.world - _WorldSpaceCameraPos), side = float3(i.place.w, 0.0, -i.place.z);
    half3 sunlight = light.color * GetMainLight(TransformWorldToShadowCoord(i.world)).shadowAttenuation;
    float3 n = float3(i.place.z, 0.35, i.place.w);
    [branch] if (fine > 0.0)
    {
        float2 leans = big.ba * 1.3 + small_.ba * 1.1;
        n += float3(0.0, leans.y + rope.a - 0.5, 0.0) - side * (leans.x + 1.5 * (rope.b - 0.5) + 0.45 * clamp(i.run.z, -1.5, 1.5));
    }
    n = normalize(n);
    half3 tint = lerp(half3(0.95, 0.94, 0.9), lerp(half3(0.95, 0.87, 0.66), half3(1.06, 0.82, 0.4), smoothstep(0.35, 1.0, thick) * saturate(0.75 + 1.2 * stirs.x)), peat);
    float lit = lerp(0.4, lerp(0.34 + 0.8 * lumps, 0.72 + 0.34 * lumps, thick), max(cover, thick * 0.8)) + single * (0.35 + 1.1 * smoothstep(0.7, 0.95, drops));
    half3 c = lit * lerp(1.0, 0.5 + 0.95 * rope.r, thick) * tint * (sky * (0.62 + 0.38 * n.y) + sunlight * (0.04 + 0.42 * saturate(0.2 + 0.8 * dot(n, sun))));
    float through = max(dot(view, sun), 0.0);
    c += tint * sunlight * (through * through * through * through * (0.9 - 0.45 * thick));
    [branch] if (glassy > 0.004)
    {
        float rim = 1.0 - abs(dot(n, view));
        half3 glass = lerp(half3(0.04, 0.07, 0.06), half3(0.09, 0.05, 0.015), peat) * (sky + sunlight * 0.5) + SampleSH(reflect(view, n)) * (0.08 + 0.5 * rim * rim * rim);
        c = lerp(c, glass, glassy);
    }
    return half4(c * a_, a_);
}

#endif
