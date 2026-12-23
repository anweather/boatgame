// The kit bench's stand-ins for what lies round a settlement, no game code: its sky (BenchSky, the one air of LitInput.hlsl, BenchAir), its water, still or lifted by a swell, that mirrors the scene drawn upside down under it (BenchWater: the more the flatter it is seen, shaken by a few small ripples, brown where it is shallow, dark where hulls and decks shut the sky out), a soft bloom about lit lamps, and the smoke of its hearths: soft puffs along a path the wind bends, torn by noise, hidden by what stands before them (both BenchBloom, the last step over the picture; a film's three steps for the same are FilmBright, FilmSoft and FilmWhole, a few taps on smaller pictures), and a mountain's one great column of smoke, marched through in the picture and in the water's mirror, lit by the sun and from under by its fire (BenchColumned). They are there to show a place's reflections and depth, not how the game's sea and air look. The open sea's is sea.hlsl.
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

TEXTURE2D(_BenchMirror);
TEXTURE2D(_BenchLit);
TEXTURE2D(_BenchFacings);
float4x4 _BenchFromClip;
float4 _BenchForward;
float4 _BenchShallow, _BenchDeepest;
float4 _BenchFlip;
float4 _BenchStill;
float _BenchStillIn;
#define BENCH_SMOKES 24
float4 _BenchSmokes[BENCH_SMOKES];
float4 _BenchWind;
float4 _BenchColumn;
float4 _BenchColumnForm;

TEXTURE2D(_BenchBrights);
TEXTURE2D(_BenchSoft);

struct Whole
{
    float4 positionCS : SV_POSITION;
};

float3 BenchRay(float2 uv)
{
    float4 far = mul(_BenchFromClip, float4(uv * 2.0 - 1.0, 0.5, 1.0));
    return normalize(far.xyz / far.w - _WorldSpaceCameraPos);
}

float BenchSmokeNoise(float3 p)
{
    float3 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float4 n = float4(0.0, 57.0, 113.0, 170.0) + dot(i, float3(1.0, 57.0, 113.0));
    float4 lo = frac(sin(n) * 43758.5453), hi = frac(sin(n + 1.0) * 43758.5453), at = lerp(lo, hi, f.x);
    float2 up = lerp(at.xz, at.yw, f.y);
    return lerp(up.x, up.y, f.z);
}

float BenchColumnAt(float3 p, bool rough)
{
    float rise = _BenchColumnForm.x, wide = _BenchColumn.w, h = (p.y - _BenchColumn.y) / rise;
    if (h <= 0.0 || h >= 1.0) return 0.0;
    float round = wide * (0.75 + 3.4 * pow(h, 0.75));
    float3 axis = float3(_BenchColumn.x + _BenchColumnForm.y * rise * pow(h, 1.45), p.y, _BenchColumn.z + 0.1 * _BenchColumnForm.y * rise * h);
    float off = length((p - axis) / float3(round * (1.0 + 0.5 * h), round, round));
    if (off > 1.35) return 0.0;
    float3 q = p / (wide * 0.62) + float3(0.0, -h * 2.0, _BenchColumn.x * 0.37);
    float n = BenchSmokeNoise(q) * 0.6;
    n += rough ? 0.2 : BenchSmokeNoise(q * 2.3 + 7.1) * 0.27 + BenchSmokeNoise(q * 5.1 + 3.3) * 0.13;
    return saturate((n - 0.2 - 0.72 * off * off + 0.32) * 2.4) * saturate(h * 14.0 - 0.35) * (1.0 - h * h) * lerp(1.0, 0.3, h);
}

float3 BenchColumned(float3 from, float3 ray, float most, float2 pixel, float3 behind)
{
    float rise = _BenchColumnForm.x, lean = _BenchColumnForm.y, foot = _BenchColumn.w;
    if (rise <= 0.0) return behind;
    float turn = frac(52.9829189 * frac(dot(floor(pixel), float2(0.06711056, 0.00583715)))), wide = lean * rise * 0.55 + foot * 4.2;
    float2 o = from.xz - _BenchColumn.xz - float2(lean * rise * 0.45, 0.0), d = ray.xz;
    float a = max(dot(d, d), 1e-6), b = dot(o, d), c = dot(o, o) - wide * wide, disc = b * b - a * c;
    if (disc <= 0.0) return behind;
    float level = abs(ray.y) < 1e-5 ? 1e-5 : ray.y, y0 = (_BenchColumn.y - from.y) / level, y1 = (_BenchColumn.y + rise - from.y) / level;
    float t0 = max(max((-b - sqrt(disc)) / a, min(y0, y1)), 0.0), t1 = min(min((-b + sqrt(disc)) / a, max(y0, y1)), most);
    if (t1 <= t0) return behind;
    float each = (t1 - t0) / 44.0, left = 1.0;
    float3 sum = 0.0, pale = lerp(float3(0.17, 0.15, 0.145), float3(0.86, 0.86, 0.88), _BenchColumnForm.z);
    for (int i = 0; i < 44 && left > 0.03; i++)
    {
        float3 p = from + ray * (t0 + (i + turn) * each);
        float dense = BenchColumnAt(p, false);
        if (dense <= 0.004) continue;
        float shade = BenchColumnAt(p + _BenchSunWay.xyz * foot * 0.8, true), up = p.y - _BenchColumn.y;
        float3 lit = pale * (_BenchSunLight.rgb * exp(-shade * 1.9) * 0.5 + _BenchLow.rgb * 0.34 + _BenchHigh.rgb * 0.22);
        lit += float3(1.0, 0.26, 0.055) * (_BenchColumnForm.w * (exp(-up / (foot * 1.5)) * 1.35 + exp(-up / (foot * 4.2)) * 0.34) * (0.35 + 0.65 * (1.0 - dense)));
        float gone = 1.0 - exp(-dense * each * 2.6 / foot);
        sum += lit * gone * left;
        left *= 1.0 - gone;
    }
    return behind * left + sum;
}

float4 BenchSky(Whole input) : SV_Target
{
    float3 ray = BenchRay(input.positionCS.xy / _ScreenParams.xy), c;
    ray.y *= _BenchFlip.x;
    c = BenchAir(ray);
    if (_BenchFlip.x < 0.0) c = BenchColumned(float3(_WorldSpaceCameraPos.x, -_WorldSpaceCameraPos.y, _WorldSpaceCameraPos.z), ray, 9000.0, input.positionCS.xy, c);
    return float4(c, 1.0);
}

float2 BenchRipple(float2 p, float far)
{
    float2 slope = 0.0;
    float turn = 0.7, long_ = 5.5, high = 0.028;
    for (int k = 0; k < 7; k++)
    {
        float2 way = float2(cos(turn), sin(turn));
        float at = dot(p, way) * 6.2832 / long_ + 1.7 * sin(dot(p, float2(-way.y, way.x)) * 6.2832 / (long_ * 2.3) + k * 1.9) + k * 2.4 - _BenchMoves.y * sqrt(61.6 / long_);
        slope += way * cos(at) * high * saturate(long_ * 90.0 / max(far, 1.0));
        turn += 2.17;
        long_ *= 0.64;
        high *= 0.93;
    }
    return slope;
}

float4 BenchWater(Varyings input) : SV_Target
{
    float3 normal = normalize(input.normalWS), to = input.positionWS - _WorldSpaceCameraPos;
    float away = length(to), deep = input.uv.x;
    if (_BenchFlip.w > 0.0)
    {
        float2 slope = BenchRipple(input.positionWS.xz, away) * _BenchFlip.w;
        normal = normalize(normal + float3(-slope.x, 0.0, -slope.y));
    }
    float3 ray = to / away;
    float2 uv = input.positionCS.xy / _ScreenParams.xy;
    float2 shaken = uv + float2(normal.x, normal.z) * float2(0.35, 0.9) / (1.0 + away * 0.02);
    float3 mirrored = SAMPLE_TEXTURE2D_LOD(_BenchMirror, sampler_PointClamp, saturate(shaken), 0).rgb;
    float facing = saturate(dot(-ray, normalize(float3(normal.x * 0.4, 1.0, normal.z * 0.4))));
    float fresnel = 0.03 + 0.97 * pow(1.0 - facing, 5.0);
    float sun = saturate(_BenchSunWay.y) * 0.6 + 0.25;
    float3 body = lerp(_BenchShallow.rgb, _BenchDeepest.rgb, saturate(deep / _BenchShallow.w)) * (_BenchSunLight.rgb * sun * 0.7 + _BenchLow.rgb * 0.5);
    float edge = saturate(deep / 0.1), shut = saturate(input.uv.y);
    float3 c = lerp(body * lerp(1.0, 0.2, shut), mirrored, saturate(fresnel * 1.15 + 0.1) * lerp(0.6, 1.0, edge) * lerp(1.0, 0.55, shut));
    if (_BenchStill.w > 0.0)
    {
        float lit = 0.5 + 0.5 * MainLightRealtimeShadow(input.positionWS);
        float2 stir = float2(sin(input.positionWS.x * 2.1 + input.positionWS.z * 0.9), sin(input.positionWS.z * 2.7 - input.positionWS.x * 0.8)) * float2(0.0005, 0.0011);
        float3 over = abs(input.positionWS.y - _BenchStillIn) < 0.5 ? SAMPLE_TEXTURE2D_LOD(_BenchMirror, sampler_PointClamp, saturate(uv + stir), 0).rgb : BenchAir(reflect(ray, float3(normal.x * 0.3, 1.0, normal.z * 0.3))) * 0.9;
        c = lerp(_BenchStill.rgb * (_BenchSunLight.rgb * sun * lit + _BenchLow.rgb * 0.42), over, saturate(fresnel * 1.25 + 0.13));
    }
    return float4(BenchHazed(c, input.positionWS), 1.0);
}

float3 BenchPlume(float t, float size)
{
    float high = (7.0 + 13.0 * size) * (1.0 - exp(-1.9 * t)), away = 34.0 * t * t + 5.0 * t;
    return float3(_BenchWind.x * away, high + 3.0 * t, _BenchWind.y * away);
}

float BenchSmokeOver(float3 ray, float away)
{
    float thick = 0.0;
    for (int k = 0; k < (int)_BenchWind.w; k++)
    {
        float3 foot = _BenchSmokes[k].xyz;
        float size = _BenchSmokes[k].w;
        float3 centre = foot + BenchPlume(0.5, size) - _WorldSpaceCameraPos;
        float along = max(dot(centre, ray), 0.0);
        if (length(centre - ray * along) > 34.0) continue;
        for (int j = 0; j < 22; j++)
        {
            float t = pow((j + 0.5) / 22.0, 1.5), round = size * 0.6 + (1.6 + 2.2 * size) * pow(t, 0.8);
            float3 at = foot + BenchPlume(t, size);
            at.xz += (float2(BenchSmokeNoise(float3(t * 9.0, k * 3.7, 1.0)), BenchSmokeNoise(float3(t * 9.0, k * 5.3, 7.0))) - 0.5) * (4.5 * t);
            float3 to = at - _WorldSpaceCameraPos;
            float s = dot(to, ray);
            if (s < 0.1) continue;
            float3 off = to - ray * s;
            float d2 = dot(off, off) / (round * round);
            if (d2 > 4.5) continue;
            float before = saturate((away - s) / round * 0.5 + 0.5);
            float3 seen = (_WorldSpaceCameraPos + ray * s - foot) / (0.35 + round * 0.55) - _BenchMoves.y * float3(_BenchWind.x * 0.5, 0.55, _BenchWind.y * 0.5);
            float torn = BenchSmokeNoise(seen * 1.3 + k * 7.0) * 0.6 + BenchSmokeNoise(seen * 3.1 + k) * 0.4;
            thick += before * exp(-1.7 * d2) * smoothstep(0.22, 0.72, torn) * size * 0.5 / (0.25 + round) * pow(1.0 - t, 0.9) * 1.6;
        }
    }
    return 1.0 - exp(-thick * _BenchWind.z);
}

float BenchFlakes(float2 pixel, float away)
{
    float sum = 0.0;
    for (int k = 0; k < 7; k++)
    {
        float deep = 1.2 * pow(1.75, k), cell = _ScreenParams.y * 0.34 / deep + 5.0;
        if (away < deep) break;
        float2 p = pixel + float2(pixel.y * (0.18 + 0.05 * k), k * 137.0);
        float2 c = floor(p / cell), r = frac(sin(float2(dot(c, float2(127.1, 311.7)) + k, dot(c, float2(269.5, 183.3)) + k)) * 43758.5453);
        float2 d = (frac(p / cell) - 0.2 - 0.6 * r) * cell;
        float size = max(1.0, _ScreenParams.y * 0.0052 / deep * (0.6 + r.x));
        sum += (r.y < 0.62 ? 1.0 : 0.0) * saturate(1.6 - length(d * float2(1.0, 0.72)) / size) * (0.85 - 0.06 * k);
    }
    return saturate(sum);
}

float3 BenchSnowing(float3 c, float2 uv, bool within)
{
    if (_BenchSnow <= 0.0 || within) return c;
    float deep = SAMPLE_TEXTURE2D_LOD(_BenchFacings, sampler_PointClamp, uv, 0).w;
    return lerp(c, _BenchLow.rgb * 1.15, BenchFlakes(uv * _ScreenParams.xy, deep <= 0.0 ? 5000.0 : deep) * saturate(_BenchSnow) * 0.9);
}

float3 BenchSmoked(float3 c, float2 uv)
{
    if (_BenchWind.w <= 0.0 && _BenchColumnForm.x <= 0.0) return c;
    float deep = SAMPLE_TEXTURE2D_LOD(_BenchFacings, sampler_PointClamp, uv, 0).w;
    float3 ray = BenchRay(uv);
    float away = deep <= 0.0 ? 1e5 : deep / max(dot(ray, _BenchForward.xyz), 0.05);
    c = BenchColumned(_WorldSpaceCameraPos, ray, min(away, 9000.0), uv * _ScreenParams.xy, c);
    if (_BenchWind.w <= 0.0) return c;
    float3 grey = BenchAir(normalize(float3(ray.x, 0.12, ray.z))) * 0.62 + _BenchSunLight.rgb * (0.1 + 0.16 * pow(saturate(dot(ray, _BenchSunWay.xyz)), 3.0));
    return lerp(c, grey, BenchSmokeOver(ray, away));
}

float4 BenchBloom(Whole input) : SV_Target
{
    float2 uv = input.positionCS.xy / _ScreenParams.xy;
    float3 c = SAMPLE_TEXTURE2D_LOD(_BenchLit, sampler_PointClamp, uv, 0).rgb;
    if (_BenchFlip.z <= 0.0) return float4(BenchSnowing(BenchSmoked(c, uv), uv, _BenchFlip.y > 0.0), 1.0);
    for (int i = 1; i <= 220; i++)
    {
        float turn = frac(52.9829189 * frac(dot(floor(input.positionCS.xy), float2(0.06711056, 0.00583715))));
        float reach = pow((i - turn) / 220.0, 1.2) * 0.045, a = i * 2.39996 + turn * 6.2831853;
        float2 to = uv + float2(cos(a) * _ScreenParams.y / _ScreenParams.x, sin(a)) * reach;
        float3 there = min(SAMPLE_TEXTURE2D_LOD(_BenchLit, sampler_PointClamp, saturate(to), 0).rgb, 12.0);
        c += max(there - 1.0, 0.0) * (0.024 * exp(-reach * 75.0));
    }
    return float4(BenchSnowing(BenchSmoked(c, uv), uv, _BenchFlip.y > 0.0), 1.0);
}

float4 FilmBright(Whole input) : SV_Target
{
    float3 sum = 0.0;
    int2 at = int2(input.positionCS.xy) * 4;
    for (int i = 0; i < 4; i++)
        for (int j = 0; j < 4; j++) sum += max(min(_BenchLit.Load(int3(min(at + int2(i, j), int2(_ScreenParams.xy) - 1), 0)).rgb, 12.0) - 1.0, 0.0);
    return float4(sum / 16.0, 1.0);
}

float4 FilmSoft(Whole input) : SV_Target
{
    float2 uv = input.positionCS.xy / (_ScreenParams.xy * 0.25);
    float3 sum = 0.0;
    float turn = frac(52.9829189 * frac(dot(floor(input.positionCS.xy), float2(0.06711056, 0.00583715))));
    for (int i = 1; i <= 90; i++)
    {
        float reach = pow((i - turn) / 90.0, 1.2) * 0.045, a = i * 2.39996 + turn * 6.2831853;
        float2 to = uv + float2(cos(a) * _ScreenParams.y / _ScreenParams.x, sin(a)) * reach;
        sum += SAMPLE_TEXTURE2D_LOD(_BenchBrights, sampler_PointClamp, saturate(to), 0).rgb * (0.024 * 220.0 / 90.0 * exp(-reach * 75.0));
    }
    float deep = SAMPLE_TEXTURE2D_LOD(_BenchFacings, sampler_PointClamp, uv, 0).w;
    float3 ray = BenchRay(uv);
    float smoke = _BenchWind.w > 0.0 ? BenchSmokeOver(ray, deep <= 0.0 ? 1e5 : deep / max(dot(ray, _BenchForward.xyz), 0.05)) : 0.0;
    return float4(sum, smoke);
}

float4 FilmWhole(Whole input) : SV_Target
{
    float2 uv = input.positionCS.xy / (_ScreenParams.xy * 0.5);
    int2 at = int2(input.positionCS.xy) * 2;
    float3 c = 0.0;
    for (int i = 0; i < 2; i++)
        for (int j = 0; j < 2; j++)
        {
            float3 one = _BenchLit.Load(int3(at + int2(i, j), 0)).rgb;
            c += min(one, 8.0) * 0.25;
        }
    float2 half_ = _ScreenParams.xy * 0.25, q = uv * half_ - 0.5, f = frac(q);
    int2 base = int2(floor(q));
    float4 soft = 0.0;
    for (int x = 0; x < 2; x++)
        for (int y = 0; y < 2; y++) soft += _BenchSoft.Load(int3(clamp(base + int2(x, y), int2(0, 0), int2(half_) - 1), 0)) * ((x ? f.x : 1.0 - f.x) * (y ? f.y : 1.0 - f.y));
    float3 ray = BenchRay(uv), grey = BenchAir(normalize(float3(ray.x, 0.12, ray.z))) * 0.62 + _BenchSunLight.rgb * (0.1 + 0.16 * pow(saturate(dot(ray, _BenchSunWay.xyz)), 3.0));
    return float4(lerp(c + soft.rgb, grey, saturate(soft.a)), 1.0);
}
