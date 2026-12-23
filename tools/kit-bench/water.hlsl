// The kit bench's stand-ins for what lies round a settlement, no game code: a clear sky from its horizon's colour to its zenith's with a glow about the sun (BenchSky), still water that mirrors the scene drawn upside down under it (BenchWater: the more the flatter it is seen, shaken by a few small ripples, brown where it is shallow), and a thin haze that grows with distance, with a soft bloom about lit lamps (BenchHaze), and columns of smoke leaning with the wind, marched through in the picture and in the mirror: lit by the sun and the sky, and from under by a fire where one burns (BenchSmoke). They are there to show a place's reflections and depth, not how the game's sea and air look.
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

TEXTURE2D(_BenchMirror);
TEXTURE2D(_BenchLit);
TEXTURE2D(_BenchFacings);
float4x4 _BenchFromClip;
float4 _BenchForward;
float4 _BenchHorizon, _BenchZenith, _BenchShallow, _BenchDeep;
float4 _BenchFlip;

#define BENCH_SMOKES 12
float4 _BenchSmokes[BENCH_SMOKES];
float4 _BenchSmokeForms[BENCH_SMOKES];
float4 _BenchSmokeCount;

struct Whole
{
    float4 positionCS : SV_POSITION;
};

float3 BenchRay(float2 uv)
{
    float4 far = mul(_BenchFromClip, float4(uv * 2.0 - 1.0, 0.5, 1.0));
    return normalize(far.xyz / far.w - _WorldSpaceCameraPos);
}

float3 BenchSkyAt(float3 ray)
{
    if (_BenchGlow.w > 0.5) return BenchAir(ray);
    float up = saturate(ray.y);
    float3 c = lerp(_BenchHorizon.rgb, _BenchZenith.rgb, 1.0 - pow(1.0 - up, 3.2));
    float toSun = saturate(dot(ray, _BenchSunWay.xyz));
    float low = saturate(1.0 - _BenchSunWay.y * 1.6);
    c += _BenchSunLight.rgb * (0.16 * low * pow(toSun, 6.0) + 0.22 * pow(toSun, 90.0));
    return c;
}

float BenchHash(float3 p)
{
    p = frac(p * 0.3183099 + float3(0.1, 0.17, 0.13));
    p *= 17.0;
    return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
}

float BenchNoise(float3 p)
{
    float3 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(lerp(BenchHash(i), BenchHash(i + float3(1, 0, 0)), f.x), lerp(BenchHash(i + float3(0, 1, 0)), BenchHash(i + float3(1, 1, 0)), f.x), f.y),
        lerp(lerp(BenchHash(i + float3(0, 0, 1)), BenchHash(i + float3(1, 0, 1)), f.x), lerp(BenchHash(i + float3(0, 1, 1)), BenchHash(i + float3(1, 1, 1)), f.x), f.y), f.z);
}

float BenchSmokeAt(float3 p, float4 base, float4 form, bool rough)
{
    float h = (p.y - base.y) / form.x;
    if (h <= 0.0 || h >= 1.0) return 0.0;
    float round = base.w * (0.75 + 3.4 * pow(h, 0.75));
    float3 axis = float3(base.x + form.y * form.x * pow(h, 1.45), p.y, base.z + 0.1 * form.y * form.x * h);
    float off = length((p - axis) / float3(round * (1.0 + 0.5 * h), round, round));
    if (off > 1.35) return 0.0;
    float3 q = p / (base.w * 0.62) + float3(0.0, -h * 2.0, base.x * 0.37);
    float n = BenchNoise(q) * 0.6;
    n += rough ? 0.2 : BenchNoise(q * 2.3 + 7.1) * 0.27 + BenchNoise(q * 5.1 + 3.3) * 0.13;
    float body = saturate((n - 0.2 - 0.72 * off * off + 0.32) * 2.4);
    return body * saturate(h * 14.0 - 0.35) * (1.0 - h * h) * lerp(1.0, 0.3, h);
}

float3 BenchSmoke(float3 from, float3 ray, float most, float2 pixel, float3 behind)
{
    float turn = frac(52.9829189 * frac(dot(floor(pixel), float2(0.06711056, 0.00583715))));
    for (int k = 0; k < (int)_BenchSmokeCount.x; k++)
    {
        float4 base = _BenchSmokes[k], form = _BenchSmokeForms[k];
        float2 mid = base.xz + float2(form.y * form.x * 0.45, 0.0);
        float wide = form.y * form.x * 0.55 + base.w * 4.2;
        float2 o = from.xz - mid, d = ray.xz;
        float a = dot(d, d), b = dot(o, d), c = dot(o, o) - wide * wide, disc = b * b - a * c;
        if (disc <= 0.0) continue;
        float t0 = (-b - sqrt(disc)) / a, t1 = (-b + sqrt(disc)) / a;
        float y0 = (base.y - from.y) / ray.y, y1 = (base.y + form.x - from.y) / ray.y;
        t0 = max(max(t0, min(y0, y1)), 0.0);
        t1 = min(min(t1, max(y0, y1)), most);
        if (t1 <= t0) continue;
        const int steps = k == 0 ? 44 : 14;
        float each = (t1 - t0) / steps, left = 1.0;
        float3 sum = 0.0;
        float3 pale = lerp(float3(0.17, 0.15, 0.145), float3(0.86, 0.86, 0.88), form.z);
        for (int i = 0; i < steps && left > 0.03; i++)
        {
            float3 p = from + ray * (t0 + (i + turn) * each);
            float dense = BenchSmokeAt(p, base, form, false);
            if (dense <= 0.004) continue;
            float shade = BenchSmokeAt(p + _BenchSunWay.xyz * base.w * 0.8, base, form, true), up = (p.y - base.y);
            float3 lit = pale * (_BenchSunLight.rgb * exp(-shade * 1.9) * 0.5 + _BenchHorizon.rgb * 0.34 + _BenchZenith.rgb * 0.22);
            lit += float3(1.0, 0.26, 0.055) * (_BenchSmokeCount.y * frac(form.w) * 1.02 * (exp(-up / (base.w * 1.5)) * 1.35 + exp(-up / (base.w * 4.2)) * 0.34) * (0.35 + 0.65 * (1.0 - dense)));
            float gone = 1.0 - exp(-dense * each * 2.6 / base.w);
            sum += lit * gone * left;
            left *= 1.0 - gone;
        }
        behind = behind * left + sum;
    }
    return behind;
}

float4 BenchSky(Whole input) : SV_Target
{
    float3 ray = BenchRay(input.positionCS.xy / _ScreenParams.xy);
    ray.y *= _BenchFlip.x;
    float3 c = BenchSkyAt(ray);
    if (_BenchFlip.x < 0.0) c = BenchSmoke(float3(_WorldSpaceCameraPos.x, -_WorldSpaceCameraPos.y, _WorldSpaceCameraPos.z), ray, 9000.0, input.positionCS.xy, c);
    return float4(c, 1.0);
}

float4 BenchWater(Varyings input) : SV_Target
{
    float3 normal = normalize(input.normalWS), to = input.positionWS - _WorldSpaceCameraPos;
    float away = length(to), deep = input.uv.x;
    float3 ray = to / away;
    float2 uv = input.positionCS.xy / _ScreenParams.xy;
    float2 shaken = uv + float2(normal.x, normal.z) * float2(0.35, 0.9) / (1.0 + away * 0.02);
    float3 mirrored = SAMPLE_TEXTURE2D_LOD(_BenchMirror, sampler_PointClamp, saturate(shaken), 0).rgb;
    float facing = saturate(dot(-ray, normalize(float3(normal.x * 0.4, 1.0, normal.z * 0.4))));
    float fresnel = 0.03 + 0.97 * pow(1.0 - facing, 5.0);
    float sun = saturate(_BenchSunWay.y) * 0.6 + 0.25;
    float3 body = lerp(_BenchShallow.rgb, _BenchDeep.rgb, saturate(deep / _BenchShallow.w)) * (_BenchSunLight.rgb * sun * 0.7 + _BenchHorizon.rgb * 0.5);
    float edge = saturate(deep / 0.1);
    float3 c = lerp(body, mirrored, saturate(fresnel * 1.15 + 0.1) * lerp(0.6, 1.0, edge));
    return float4(BenchHazed(c, input.positionWS), 1.0);
}

float4 BenchHaze(Whole input) : SV_Target
{
    float2 uv = input.positionCS.xy / _ScreenParams.xy;
    float3 c = SAMPLE_TEXTURE2D_LOD(_BenchLit, sampler_PointClamp, uv, 0).rgb;
    if (_BenchFlip.z > 0.0)
        for (int i = 1; i <= 220; i++)
        {
            float turn = frac(52.9829189 * frac(dot(floor(input.positionCS.xy), float2(0.06711056, 0.00583715))));
            float reach = pow((i - turn) / 220.0, 1.2) * 0.045, a = i * 2.39996 + turn * 6.2831853;
            float2 to = uv + float2(cos(a) * _ScreenParams.y / _ScreenParams.x, sin(a)) * reach;
            float3 there = min(SAMPLE_TEXTURE2D_LOD(_BenchLit, sampler_PointClamp, saturate(to), 0).rgb, 12.0);
            c += max(there - 1.0, 0.0) * (0.024 * exp(-reach * 75.0));
        }
    float deep = SAMPLE_TEXTURE2D_LOD(_BenchFacings, sampler_PointClamp, uv, 0).w;
    float3 ray = BenchRay(uv);
    if (deep <= 0.0) return float4(BenchSmoke(_WorldSpaceCameraPos, ray, 9000.0, input.positionCS.xy, c), 1.0);
    float away = deep / max(dot(ray, _BenchForward.xyz), 0.05);
    float3 level = normalize(float3(ray.x, max(ray.y, 0.02), ray.z));
    c = lerp(BenchSkyAt(level), c, exp(-max(away - 25.0, 0.0) / _BenchFlip.y));
    return float4(BenchSmoke(_WorldSpaceCameraPos, ray, away, input.positionCS.xy, c), 1.0);
}
