// The kit bench's stand-ins for what lies round a settlement, no game code: a clear sky from its horizon's colour to its zenith's with a glow about the sun (BenchSky), still water that mirrors the scene drawn upside down under it (BenchWater: the more the flatter it is seen, shaken by a few small ripples, brown where it is shallow), and a thin haze that grows with distance, with a soft bloom about lit lamps (BenchHaze). They are there to show a place's reflections and depth, not how the game's sea and air look.
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

TEXTURE2D(_BenchMirror);
TEXTURE2D(_BenchLit);
TEXTURE2D(_BenchFacings);
float4x4 _BenchFromClip;
float4 _BenchForward;
float4 _BenchHorizon, _BenchZenith, _BenchShallow, _BenchDeep;
float4 _BenchFlip;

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

float4 BenchSky(Whole input) : SV_Target
{
    float3 ray = BenchRay(input.positionCS.xy / _ScreenParams.xy);
    ray.y *= _BenchFlip.x;
    return float4(BenchSkyAt(ray), 1.0);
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

float4 BenchSmoke(float3 ray, float away)
{
    float4 sum = 0.0;
    float2 flat = normalize(ray.xz + 1e-5);
    for (int k = 0; k < (int)_BenchWeather.x; k++)
    {
        float3 from = _BenchSmokes[k].xyz;
        float strong = abs(_BenchSmokes[k].w), black = _BenchSmokes[k].w < 0.0 ? 1.0 : 0.0;
        float t = dot(from.xz - _WorldSpaceCameraPos.xz, flat) / max(dot(ray.xz, flat), 1e-3);
        if (t <= 0.5) continue;
        for (int m = 0; m < 2; m++)
        {
            float3 at = _WorldSpaceCameraPos + ray * t;
            float up = at.y - from.y;
            if (up <= 0.0) break;
            float2 drift = float2(0.86, -0.5) * (0.42 * pow(up, 1.12)) + float2(sin(up * 0.9 + k * 2.1), cos(up * 0.7 + k)) * 0.035 * min(up, 6.0);
            t += dot(from.xz + drift - at.xz, flat) / max(dot(ray.xz, flat), 1e-3);
        }
        float3 at = _WorldSpaceCameraPos + ray * t;
        float up = at.y - from.y;
        if (up <= 0.0 || t <= 0.5) continue;
        float2 drift = float2(0.86, -0.5) * (0.42 * pow(up, 1.12)) + float2(sin(up * 0.9 + k * 2.1), cos(up * 0.7 + k)) * 0.035 * min(up, 6.0);
        float off = dot(at.xz - from.xz - drift, float2(-flat.y, flat.x)), wide = 0.2 + 0.3 * pow(up, 0.85);
        float curl = 0.74 + 0.26 * sin(up * 2.3 / (0.6 + 0.12 * up) + off * 3.0 / wide + sin(up * 1.1 + k * 1.7) * 2.0);
        float thick = strong * 0.55 * exp(-off * off / (wide * wide)) * exp(-up / (black > 0.5 ? 17.0 : 9.0)) * saturate(up * 2.5) * curl;
        thick *= saturate((away - t) * 0.6 + 0.5);
        float3 c = lerp(_BenchHorizon.rgb * 0.75 + _BenchSunLight.rgb * 0.1 + 0.03, _BenchHorizon.rgb * 0.14, black);
        float a = saturate(thick);
        sum = float4(lerp(sum.rgb, c, a), 1.0 - (1.0 - sum.a) * (1.0 - a));
    }
    return sum;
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
    float away = deep <= 0.0 ? 5000.0 : deep / max(dot(ray, _BenchForward.xyz), 0.05);
    float4 smoke = _BenchWeather.x > 0.0 ? BenchSmoke(ray, away) : 0.0;
    if (deep > 0.0)
    {
        float3 level = ray;
        level.y = max(level.y, 0.02);
        c = lerp(BenchSkyAt(normalize(level)), c, exp(-max(away - 25.0, 0.0) / _BenchFlip.y));
    }
    c = lerp(c, smoke.rgb, smoke.a);
    if (_BenchWeather.y > 0.0) c = lerp(c, _BenchHorizon.rgb * 1.15, BenchFlakes(input.positionCS.xy, away) * saturate(_BenchWeather.y) * 0.9);
    return float4(c, 1.0);
}
