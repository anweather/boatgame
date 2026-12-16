// The fire's experiments as Flame.shader draws them (X40, World/FireOption, _FireMode): 1 X37's baked flipbook blended along its motion, 2 a rising volume marched through each big particle, 3 domain-warped noise cards cut into thin sheets, 4 the flipbook carved by the cards' sheets.
#ifndef BOAT_FIRE_OPTIONS
#define BOAT_FIRE_OPTIONS

TEXTURE2D(_FireSheet); SAMPLER(sampler_FireSheet);
TEXTURE2D(_FireMotion); SAMPLER(sampler_FireMotion);

float FireDay()
{
    return saturate(dot(_MainLightColor.rgb, float3(0.3, 0.59, 0.11)) * 1.5);
}

float FireFbm(float3 p)
{
    return FlameNoise(p) * 0.5 + FlameNoise(p * 2.03 + 11.7) * 0.3 + FlameNoise(p * 4.1 + 23.1) * 0.2;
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
    float t = _Time.y * _FireFps + seed * 64.0;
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

float CardsAspect(Varyings i)
{
    float3 alongU, alongV, centre;
    FlameAxes(i, alongU, alongV, centre);
    return length(alongU) / max(length(alongV), 1e-4);
}

float Sheets(float2 uv, float aspect, float seed, out float cut, out float hot)
{
    float t = _Time.y;
    float2 s = float2((uv.x - 0.5) * aspect, uv.y);
    float2 p = float2(s.x, s.y * 0.5 - t * 0.55);
    float2 warp = float2(FlameNoise(float3(p * 1.7, t * 0.35 + seed)), FlameNoise(float3(p * 1.7 + 5.2, t * 0.35 + seed + 3.3))) - 0.5;
    p += warp * 0.45;
    float n1 = FireFbm(float3(p * 2.0, t * 0.3 + seed));
    float n2 = FireFbm(float3(p * 4.0, t * 0.6 + seed + 17.0));
    float v = n1 * n2 * 4.0;
    float taper = abs(s.x) / max(0.5 * aspect * (1.0 - 0.6 * uv.y), 0.02);
    float edge = 0.55 + 0.9 * uv.y + 1.6 * taper * taper;
    float e = fwidth(v) + 0.02;
    float core = smoothstep(edge - e, edge + e, v);
    float band = 1.0 - smoothstep(0.0, e + 0.03, abs(v - edge * 0.8));
    cut = smoothstep(0.0, 0.1, 0.78 + (n1 - 0.5) * 0.7 - uv.y) * smoothstep(0.0, 0.06, uv.y);
    hot = saturate((v - edge) * 1.2) * core;
    return max(core, band * 0.6) * cut;
}

half4 FireOut(Varyings i, float heat, float lick, float soot, float day)
{
    float soft = i.color.a * SoftOnTheGround(i);
    half3 rgb = FireAt(heat) * (1.0 + DayLift * day);
    float cover = saturate(soot * 0.55 + lick * _Cover * (1.0 + day) * (0.4 + heat));
    return half4(rgb * lick * soft, cover * soft);
}

float TornByDay(float heat, float2 uv, float seed, float tear)
{
    float t = _Time.y;
    float3 p = float3(uv.x * 3.2, uv.y * 2.0 - t * 2.6, seed * 17.0 + t * 0.5);
    float n = FireFbm(p * 2.2);
    float fine = FlameNoise(float3(uv.x * 14.0, uv.y * 9.0 - t * 5.5, seed * 5.0));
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

half4 FireHybrid(Varyings i)
{
    float2 uv = FlippedUv(i);
    float2 hs = Baked(uv, i.uv.z);
    float cut, hot;
    float sheets = Sheets(uv, CardsAspect(i), i.uv.z * 61.0, cut, hot);
    float heat = saturate(hs.x * lerp(0.6, 1.5, sheets));
    return FireOut(i, heat, smoothstep(0.02, 0.2, hs.x) * lerp(0.45, 1.0, sheets), hs.y * (1.0 - heat), FireDay());
}

half4 FireCards(Varyings i)
{
    float cut, hot;
    float sheets = Sheets(i.uv.xy, CardsAspect(i), i.uv.z * 61.0, cut, hot);
    clip(sheets - 1e-3);
    float heat = saturate((0.25 + hot) * (1.0 - 0.6 * i.uv.y)) * cut;
    return FireOut(i, heat, sheets, 0.0, FireDay());
}

half4 FireVolume(Varyings i)
{
    float3 alongU, alongV, centre;
    FlameAxes(i, alongU, alongV, centre);
    float R = max(length(alongU) * 0.5, 0.02) * 0.92, H = max(length(alongV) * 0.5, 0.02) * 0.95;
    float3 u = normalize(alongU), v = normalize(alongV), w = cross(u, v);
    float3 ro = _WorldSpaceCameraPos - centre;
    float3 rd = normalize(i.world - _WorldSpaceCameraPos);
    float3 o = float3(dot(ro, u) / R, dot(ro, v) / H, dot(ro, w) / R);
    float3 d = float3(dot(rd, u) / R, dot(rd, v) / H, dot(rd, w) / R);
    float a = dot(d, d), b = dot(o, d), c = dot(o, o) - 1.0;
    float disc = b * b - a * c;
    clip(disc);
    float sq = sqrt(max(disc, 0.0));
    float t0 = max((-b - sq) / a, 0.0), t1 = (-b + sq) / a;
    float2 suv = i.screen.xy / i.screen.w;
    float scene = LinearEyeDepth(SampleSceneDepth(suv), _ZBufferParams);
    float3 forward = -UNITY_MATRIX_V[2].xyz;
    t1 = min(t1, scene / max(dot(rd, forward), 1e-3));
    clip(t1 - t0);
    const int Steps = 20;
    float dt = (t1 - t0) / Steps;
    float dl = dt / R;
    float seed = i.uv.z * 37.0;
    float t = _Time.y;
    float jitter = FlameHash(float3(i.positionCS.xy, frac(t * 7.0) * 61.0));
    float trans = 1.0;
    float3 light = 0.0;
    [loop] for (int k = 0; k < Steps; k++)
    {
        float3 q = o + d * (t0 + (k + jitter) * dt);
        float h = q.y * 0.5 + 0.5;
        float3 n = float3(q.x * 1.3, q.y * 0.9 - t * 1.3, q.z * 1.3) + seed;
        float2 sway = float2(FlameNoise(n * 0.8), FlameNoise(n * 0.8 + 7.7)) - 0.5;
        float2 across = q.xz + sway * 0.9 * h;
        float fb = FireFbm(float3(across.x * 2.4, q.y * 1.5 - t * 2.6, across.y * 2.4) + seed);
        float shape = 1.0 - length(across) / max(0.85 * pow(saturate(1.0 - h), 0.5), 0.02);
        float dens = saturate((shape + (fb - 0.5) * 2.0 - 0.25 * h) * 3.0) * smoothstep(0.0, 0.08, h);
        float temp = saturate((shape * 0.8 + (fb - 0.5) * 1.2) * (1.05 - h * 0.85));
        light += trans * FireAt(temp) * dens * dl * 1.1;
        trans *= exp(-dens * dl * 0.9);
        if (trans < 0.02) break;
    }
    float day = FireDay();
    float soft = i.color.a;
    float lick = 1.0 - trans;
    return half4(light * (1.0 + DayLift * day) * soft, saturate(lick * _Cover * (1.0 + day) * 0.8) * soft);
}

half4 FireOption(Varyings i)
{
    [branch] if (_FireMode < 1.5) return FireFlipbook(i);
    [branch] if (_FireMode < 2.5) return FireVolume(i);
    [branch] if (_FireMode < 3.5) return FireCards(i);
    return FireHybrid(i);
}

#endif
