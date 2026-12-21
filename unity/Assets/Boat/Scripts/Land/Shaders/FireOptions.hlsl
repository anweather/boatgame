// The game's fire as Flame.shader draws it (X40's B, chosen in X38, the only fire since X39; World/FireOption): X37's baked flipbook blended along its motion, cooled, sooted and torn by day, on the effects' clock (X49: its frames a whole number of loops over the clock's loop).
#ifndef BOAT_FIRE_OPTIONS
#define BOAT_FIRE_OPTIONS

TEXTURE2D(_FireSheet); SAMPLER(sampler_FireSheet);
TEXTURE2D(_FireMotion); SAMPLER(sampler_FireMotion);

float FireDay()
{
    return saturate(dot(_MainLightColor.rgb, float3(0.3, 0.59, 0.11)) * 1.5);
}

float FireFbm(float3 p, float3 rate)
{
    return FlameNoiseMoving(p, rate) * 0.5 + FlameNoiseMoving(p * 2.03 + 11.7, rate * 2.03) * 0.3 + FlameNoiseMoving(p * 4.1 + 23.1, rate * 4.1) * 0.2;
}

static const float EdgeHeat = 0.26, DayTorn = 0.2;

float2 SheetAt(float frame, float2 uv)
{
    uv = clamp(uv, 0.004, 0.996);
    return float2((fmod(frame, 8.0) + uv.x) / 8.0, (7.0 - floor(frame / 8.0) + uv.y) / 8.0);
}

float2 Baked(float2 uv, float seed)
{
    float2 gx = ddx(uv) / 8.0, gy = ddy(uv) / 8.0;
    float t = _EffectTime * EffectFrames(_FireFps, 64.0) + seed * 64.0;
    float f = frac(t);
    float a = fmod(floor(t), 64.0), b = fmod(a + 1.0, 64.0);
    float2 ma = (SAMPLE_TEXTURE2D_GRAD(_FireMotion, sampler_FireMotion, SheetAt(a, uv), gx, gy).rg - 0.5) * 0.5;
    float2 mb = (SAMPLE_TEXTURE2D_GRAD(_FireMotion, sampler_FireMotion, SheetAt(b, uv), gx, gy).rg - 0.5) * 0.5;
    float2 ha = SAMPLE_TEXTURE2D_GRAD(_FireSheet, sampler_FireSheet, SheetAt(a, uv - ma * f), gx, gy).rg;
    float2 hb = SAMPLE_TEXTURE2D_GRAD(_FireSheet, sampler_FireSheet, SheetAt(b, uv + mb * (1.0 - f)), gx, gy).rg;
    float side = smoothstep(0.0, 0.14, uv.x) * smoothstep(1.0, 0.86, uv.x) * smoothstep(1.0, 0.86, uv.y);
    return lerp(ha, hb, f) * side;
}

float2 FlippedUv(Varyings i)
{
    return float2(frac(i.uv.z * 7.31) > 0.5 ? 1.0 - i.uv.x : i.uv.x, i.uv.y);
}

float TornByDay(float heat, float2 uv, float seed, float tear)
{
    float3 p = float3(uv.x * 3.2, uv.y * 2.0, seed * 17.0);
    float n = FireFbm(p * 2.2, float3(0.0, -2.6, 0.5) * 2.2);
    float fine = FlameNoiseMoving(float3(uv.x * 14.0, uv.y * 9.0, seed * 5.0), float3(0.0, -5.5, 0.0));
    float rim = 1.0 - smoothstep(0.55, 0.95, heat);
    float bite = saturate((0.5 - n) * 1.8 + (0.5 - fine) * 0.7) * rim * tear * smoothstep(0.0, 0.25, uv.y + 0.05);
    return heat * (1.0 - bite);
}

half4 FireFlipbook(Varyings i)
{
    float2 uv = FlippedUv(i);
    float2 hs = Baked(uv, i.uv.z);
    float day = FireDay();
    float eaten = smoothstep(0.5, 1.0, i.uv.w) * 0.55;
    float soft = i.color.a * SoftOnTheGround(i);
    float cools = lerp(1.0, _FireCools, smoothstep(0.12, 0.85, uv.y));
    [branch] if (_FireLayer > 0.5)
    {
        float licks = smoothstep(0.3 + eaten, 0.5 + eaten, hs.x);
        float hot = lerp(0.35, _FireHot, smoothstep(0.4, 1.0, hs.x)) * cools;
        return half4(FireAt(hot) * licks * soft * (1.0 + DayLift * day) * 0.45, 0.0);
    }
    float tear = _DayTear * day;
    float core = smoothstep(0.45, 0.85, hs.x) * (1.0 - smoothstep(0.15, 0.45, uv.y));
    hs.x = TornByDay(hs.x, uv, i.uv.z, tear);
    float heat = lerp(EdgeHeat, _FireHot * lerp(1.0, _DayCools, day * (1.0 - core * tear)) * cools, pow(saturate(hs.x), 1.8));
    heat = lerp(heat, max(heat, _FireHot), core * tear);
    float rises = (_Torn + DayTorn * day) * smoothstep(0.3, 1.0, uv.y);
    float lick = smoothstep(0.07 + eaten + rises + 0.1 * tear, 0.22 + eaten + rises + 0.02 * tear, hs.x);
    float sooty = saturate(hs.y * (1.0 - heat) * (0.55 + _Soot * 2.5 * smoothstep(0.25, 0.85, uv.y)));
    half3 rgb = FireAt(heat) * (1.0 + DayLift * day) * lick * (1.0 - 0.75 * sooty);
    float seeThrough = lerp(1.0, lerp(0.12, 1.0, smoothstep(0.35, 0.9, hs.x)), tear);
    float cover = saturate(sooty * (1.0 + 0.3 * day) * (1.0 - 0.8 * tear) + lick * _Cover * (1.0 + day) * (0.55 + 0.6 * heat) * lerp(1.0, 0.45, smoothstep(0.5, 0.95, uv.y)) * seeThrough);
    half3 underlit = FireAt(0.25) * 0.25 * sooty * (1.0 - smoothstep(0.4, 0.95, uv.y)) * (1.0 - day) + half3(0.07, 0.06, 0.05) * sooty * day;
    return half4((rgb + underlit) * soft, cover * soft);
}

#endif
