// The sums of falling water (#1707, FallingWater.shader): where a strand's corner stands in the wind, the bolts that fall down it, the mist's puffs and the bow in them, the pool's white and green.
#ifndef BOAT_FALLING_WATER
#define BOAT_FALLING_WATER

float4 _FallsWind;
float4 _FallsFacing;

float FallingLeft(float seen)
{
    return seen * (1.0 - _FallsFacing.w);
}

float FallsHash(float2 p)
{
    float3 q = frac(p.xyx * float3(0.1031, 0.1030, 0.0973));
    q += dot(q, q.yzx + 33.33);
    return frac((q.x + q.y) * q.z);
}

float FallsNoise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(FallsHash(i), FallsHash(i + float2(1, 0)), f.x), lerp(FallsHash(i + float2(0, 1)), FallsHash(i + 1.0), f.x), f.y);
}

float FallsLet(float since)
{
    return frac((_FallsWind.w - since) / 128.0) * 128.0;
}

void FallingLit(float3 world, out half3 lit, out half3 through)
{
    float3 sun = _MainLightPosition.xyz, toEye = normalize(_WorldSpaceCameraPos - world);
    half seen = smoothstep(-0.12, 0.2, dot(sun.xz, _FallsFacing.xy) + 0.35 * sun.y) * smoothstep(-4.0, 6.0, world.y - _FallsFacing.z);
    half3 toward = SampleSH(normalize(half3(toEye.x, 0.35, toEye.z))), over = SampleSH(half3(0, 1, 0));
    half facing = 0.5 + 0.5 * dot(sun, toEye), behind = pow(saturate(-dot(sun, toEye)), 5.0);
    lit = 0.5 * toward + 0.42 * over + _MainLightColor.rgb * seen * (0.16 + 0.3 * facing);
    through = _MainLightColor.rgb * seen * behind * 0.55;
}

float2 FallingBlown(float drifts)
{
    return _FallsWind.xy * (min(length(_FallsWind.xy), 14.0) * 0.012 * drifts);
}

float3 FallingStrung(float3 world, float3 run, float4 along, float4 own)
{
    float free = along.w, let = _FallsWind.w - along.y;
    float2 blown = FallingBlown(own.z * (0.75 + 0.5 * FallsNoise(float2(let * 0.45, 3.0))));
    world.xz += blown * free * free;
    run.xz += 2.0 * blown * free;
    float2 strays = float2(FallsNoise(float2(let * 1.7, own.x * 71.0)), FallsNoise(float2(let * 1.7, own.x * 71.0 + 19.0))) - 0.5;
    world.xz += strays * (0.35 * free * own.z);
    float3 aside = cross(normalize(run + float3(0, -0.01, 0)), normalize(_WorldSpaceCameraPos - world));
    return world + aside / max(length(aside), 0.25) * (along.x * along.z);
}

float FallsBolts(float x, float let, float own, float often)
{
    float u = let * often + own * 37.0, cell = floor(u), f = u - cell;
    float a = FallsHash(float2(cell, own * 91.0)), b = FallsHash(float2(cell + 0.5, own * 53.0));
    float wide = (0.1 + 0.55 * sqrt(f)) * (0.55 + 0.6 * b), off = (x - 1.1 * (a - 0.5)) / wide;
    return saturate(1.0 - off * off) * (1.0 - f) * smoothstep(0.0, 0.07, f) * (0.6 + 0.8 * a);
}

half4 FallingBolts(float4 along, float4 own, half3 lit, half3 through)
{
    float x = along.x, let = FallsLet(along.y), free = along.w, m = x * along.z, late = fwidth(along.y), broad = fwidth(m);
    m += own.x * 47.0;
    float seen = saturate(1.3 - max(late * 7.0, broad * 1.5)), fine = saturate(1.3 - max(late * 29.0, broad * 4.5)), finest = saturate(1.3 - max(late * 180.0, broad * 15.0));
    float lumps = lerp(0.5, FallsNoise(float2(m * 1.7, let * 5.5)), seen), rags = lerp(0.5, FallsNoise(float2(m * 5.2 + 9.0, let * 23.0)), fine), drops = 0.5;
    [branch] if (finest > 0.01) drops = lerp(0.5, FallsNoise(float2(m * 17.0 + 3.0, let * 150.0)), finest);
    float bolts = lerp(0.36, 1.5 * FallsBolts(x, let, own.x, 3.7), seen);
    float ragged = (lumps - 0.5) * 0.9 + (rags - 0.5) * 0.5 + (drops - 0.5) * 0.3;
    float torn = 0.16 + 0.84 * smoothstep(0.0, 1.0, bolts * 1.05 + 0.2 + ragged), slides = smoothstep(0.25, 0.8, 0.42 + 0.5 * bolts + 1.2 * ragged);
    float body = lerp(slides, torn, saturate(free * 2.2)), edge = smoothstep(0.0, 0.75, 1.0 - abs(x) + (0.55 * (lumps - 0.5) + 0.2 * (rags - 0.5)) * saturate(abs(x) * 1.6));
    half3 c = lerp(half3(0.4, 0.47, 0.51), half3(0.94, 0.96, 0.97), saturate(0.02 + 0.6 * body + 1.15 * ragged)) * lit + through * (1.1 - 0.6 * body);
    return half4(c, saturate(0.9 * body * edge * own.y));
}

float3 FallingPuffed(float3 home, float3 run, inout float4 along, inout float4 own)
{
    float life = along.w, turn = _FallsWind.w / life + own.x, age = frac(turn), t = age * life;
    float size = along.z * (0.45 + 0.85 * age);
    float3 centre = home + run * (1.0 - exp(-1.2 * t)) + float3(0, own.z * sqrt(age), 0);
    centre.xz += _FallsWind.xy * (0.4 * t * saturate(t * 0.4));
    float3 right = UNITY_MATRIX_V[0].xyz, up = UNITY_MATRIX_V[1].xyz;
    own.y *= sin(age * 3.14159) * saturate(age * 5.0);
    own.w = own.x + floor(turn) * 0.137;
    own.z = size;
    own.y *= smoothstep(0.7, 1.9, distance(centre, _WorldSpaceCameraPos) / size);
    if (own.y < 0.012) size = 0.0;
    return centre + (right * along.x + up * along.y) * size;
}

half3 FallsBow(float t)
{
    float h = (1.0 - t) * 0.78;
    return saturate(abs(frac(h + float3(0.0, 2.0 / 3.0, 1.0 / 3.0)) * 6.0 - 3.0) - 1.0);
}

half4 FallingMist(float2 at, float4 own, half3 lit, half3 through, float3 view, float far)
{
    float round = saturate(1.0 - dot(at, at));
    [branch] if (round * own.y < 0.004) return 0.0;
    float2 q = at * (0.7 + 0.28 * own.z) + frac(own.w * 7.31) * 61.0;
    float clump = FallsNoise(q) * 0.62 + FallsNoise(q * 2.7 + 5.0) * 0.38;
    float puff = round * round * saturate(0.15 + 1.35 * clump);
    float away = 40.0 + (0.76604 + dot(view, _MainLightPosition.xyz)) * 86.8;
    float band = smoothstep(39.6, 40.6, away) * (1.0 - smoothstep(42.0, 43.0, away));
    half3 bow = FallsBow(saturate((away - 40.0) / 2.5)) * (band * smoothstep(-0.02, 0.06, _MainLightPosition.y)) * _MainLightColor.rgb;
    return half4(0.95 * lit + 0.7 * through + (0.06 + 0.3 * clump) * bow, saturate(own.y * puff * (1.0 + 0.5 * band) * smoothstep(0.6, 5.0, far)));
}

half4 FallingPool(float4 along, float4 own, half3 lit, float3 view, float3 world, float behind)
{
    float clock = _FallsWind.w, r = along.w, deep = along.z, foam, rough;
    float2 off = along.xy;
    bool runs = r > 60.0;
    float wide = length(fwidth(world.xz)), near = saturate(1.35 - wide * 1.6), close = saturate(1.35 - wide * 5.0);
    float laced = 0.0;
    float4 before = 0.0;
    float2 e = float2(0.12, 0.0), ripple = float2(off.x, off.y - frac(clock / 64.0) * 83.2);
    float turn = frac(clock / 5.0), other = frac(turn + 0.5), swap = abs(2.0 * turn - 1.0);
    [branch] if (!runs)
    {
        float2 outward = off / max(r, 0.3), second = off - outward * (other * 4.5) + 31.0;
        ripple = off - outward * (turn * 4.5);
        before = float4(FallsNoise(second * 1.1), FallsNoise((second + e.xy) * 1.1), FallsNoise((second + e.yx) * 1.1), FallsNoise(second * 2.9 + 7.0));
        laced = FallsNoise(second * 0.8 + 3.0);
    }
    else swap = 0.0;
    float h = FallsNoise(ripple * 1.1), hx = FallsNoise((ripple + e.xy) * 1.1), hz = FallsNoise((ripple + e.yx) * 1.1), broken = lerp(0.5, FallsNoise(ripple * 2.9 + 7.0), close);
    h = lerp(h, before.x, swap);
    hx = lerp(hx, before.y, swap);
    hz = lerp(hz, before.z, swap);
    broken = lerp(broken, lerp(0.5, before.w, close), swap);
    float lace = 1.0 - abs(2.0 * lerp(0.5, lerp(FallsNoise(ripple * 0.8 + 3.0), laced, swap), near) - 1.0);
    if (runs)
    {
        foam = saturate(1.5 * own.x * (0.3 + broken) + 0.6 * smoothstep(0.9, 1.0, lace) * broken * near);
        rough = 0.3 + own.x;
    }
    else
    {
        float about = r * (0.7 + 0.35 * h + 0.35 * broken), churn = exp(-about * about / 24.0), spreads = exp(-r / 8.0);
        foam = saturate(1.7 * churn * (0.45 + 0.8 * broken) + 1.1 * spreads * smoothstep(0.55, 1.0, lace) * smoothstep(0.3, 0.75, broken) * (0.4 + 0.6 * h));
        rough = 0.1 + 0.7 * spreads;
    }
    float under = max(behind, 0.0) * saturate(-view.y + 0.08), shore = smoothstep(0.34, 0.05, under + 0.16 * (broken - 0.5) + 0.05 * sin(clock * 0.9 + 3.0 * h));
    foam = max(foam, 0.5 * shore * broken);
    float2 fine = close * (float2(FallsNoise(ripple * 5.7 + 11.0), FallsNoise(ripple * 5.7 + 37.0)) - 0.5);
    float3 n = normalize(lerp(float3(0, 1, 0), normalize(float3(h - hx + 0.03 * fine.x, e.x * 1.8 / rough, h - hz + 0.03 * fine.y)), near));
    half milky = runs ? 0.15 : exp(-r / 9.0);
    half3 body = lerp(half3(0.05, 0.11, 0.07), half3(0.012, 0.075, 0.052), saturate(deep / 1.6));
    body = lerp(body, half3(0.2, 0.36, 0.32), 0.75 * milky) * lit;
    float glance = 0.02 + 0.98 * pow(1.0 - saturate(dot(-view, n)), 5.0);
    half3 mirrored = GlossyEnvironmentReflection(reflect(view, n), world, 0.15, 1.0, 0.0) * 0.6;
    half3 c = lerp(lerp(body, mirrored, glance * (1.0 - 0.6 * milky)), half3(0.9, 0.93, 0.93) * lit, foam);
    return half4(c, own.y * smoothstep(0.0, 0.22, under) * saturate(0.55 + 0.35 * deep + foam + glance));
}

#endif
