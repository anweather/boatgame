// The kit bench's stand-ins for rain in the air, no game code: the wet mirror's step laid over the picture (BenchWetOver), then the drops falling between the eye and what it sees (BenchFalling: nine rounds of thin streaks from 1.2 to 30 m off, falling at the game's own speed and slant, SprayFlecks.RainFall, hidden by what stands before them, none under a cap by the rain's own roof, lit by the sky and by the lamps they fall past), and the strings of drops off a cap's rim (BenchDrip, on thin upright strips the scene lays from the rim to what is under it). The game's drops are Spray's particles; judge where it rains and how the lamps light it, not the drops.
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
#include "KitWetField.hlsl"

TEXTURE2D(_BenchLit);
TEXTURE2D(_BenchFacings);
TEXTURE2D(_BenchWetOverlay);
float4x4 _BenchFromClip;
float4 _BenchForward;
float4 _BenchDrops;

struct Whole
{
    float4 positionCS : SV_POSITION;
};

float3 DropsLit(float3 at, float3 way)
{
    float3 lit = (_BenchHigh.rgb + _BenchLow.rgb) * 0.34 + _BenchSunLight.rgb * (0.05 + 0.5 * pow(saturate(dot(way, _BenchSunWay.xyz)), 8.0));
    for (int k = 0; k < (int)_KitWetLampCount; k++)
    {
        float3 to = _KitWetLampAt[k].xyz - at;
        float size = _KitWetLampAt[k].w, forward = pow(saturate(dot(normalize(to), way)), 4.0);
        lit += _KitWetLampColour[k].rgb * _KitWetNow.w * size * size * (0.5 + 2.2 * forward) / (dot(to, to) + 0.15);
    }
    return lit;
}

float4 BenchFalling(Whole input) : SV_Target
{
    float2 uv = input.positionCS.xy / _ScreenParams.xy;
    float3 c = SAMPLE_TEXTURE2D_LOD(_BenchLit, sampler_PointClamp, uv, 0).rgb;
    float4 over = SAMPLE_TEXTURE2D_LOD(_BenchWetOverlay, sampler_PointClamp, uv, 0);
    c = c * (1.0 - over.a) + over.rgb;
    if (_BenchDrops.x <= 0.0) return float4(c, 1.0);
    float4 far = mul(_BenchFromClip, float4(uv * 2.0 - 1.0, 0.5, 1.0));
    float3 ray = normalize(far.xyz / far.w - _WorldSpaceCameraPos);
    float eyeDepth = SAMPLE_TEXTURE2D_LOD(_BenchFacings, sampler_PointClamp, uv, 0).w;
    float away = eyeDepth <= 0.0 ? 1e4 : eyeDepth / max(dot(ray, _BenchForward.xyz), 0.05), level = max(length(ray.xz), 0.05);
    float pixel = 2.0 / (_ScreenParams.y * _BenchDrops.w);
    float around = atan2(ray.x, ray.z);
    float2 side = float2(ray.z, -ray.x) / level;
    float slant = dot(_BenchDrops.yz, side);
    float out_ = 1.2;
    for (int k = 0; k < 9; k++)
    {
        float s = out_ / level, across = 0.06 + 0.017 * out_, tall = 1.3;
        if (s > away) break;
        float3 at = _WorldSpaceCameraPos + ray * s;
        float u = around * out_ + slant * (at.y - _WorldSpaceCameraPos.y) + k * 7.13, column = floor(u / across);
        float falls = 8.6 + 2.2 * KitWetHash(float2(column, k + 0.5));
        float v = at.y + falls * _KitWetNow.y + 9.0 * KitWetHash(float2(column, k + 3.5)), row = floor(v / tall);
        float2 cell = float2(column + k * 91.0, fmod(row, 4096.0));
        if (KitWetHash(cell + 0.7) < _BenchDrops.x * 0.95)
        {
            float x = (frac(u / across) - 0.2 - 0.6 * KitWetHash(cell + 4.4)) * across, wide = max(0.0022, pixel * s * 0.5);
            float length_ = falls * 0.028 * (0.7 + 0.6 * KitWetHash(cell + 8.1)), y = frac(v / tall) * tall - 0.2;
            float streak = saturate(1.0 - abs(x) / wide) * smoothstep(0.0, 0.05, y) * (1.0 - smoothstep(length_ - 0.05, length_, y)) * min(0.0022 / (pixel * s * 0.5) * 1.8, 1.0);
            if (streak > 0.004 && KitRainOpen(at, float3(0, 1, 0)) > 0.5) c += DropsLit(at, ray) * streak * 0.8;
        }
        out_ *= 1.5;
    }
    return float4(c, 1.0);
}

float4 BenchDrip(Varyings input) : SV_Target
{
    float seed = floor(input.uv.x), x = frac(input.uv.x) * 2.0 - 1.0, fallen = input.uv.y, lit = 0.0;
    float2 often = float2(0.35 + 1.3 * KitWetHash(float2(seed, 1.3)), KitWetHash(float2(seed, 5.7)));
    for (int k = 0; k < 4; k++)
    {
        float t = frac(_KitWetNow.y * often.x * 0.5 + often.y + k * 0.25 + 0.12 * KitWetHash(float2(seed, k + 0.1))) * 2.0 / often.x;
        float y = 4.9 * t * t, long_ = 0.018 + 9.8 * t * 0.022;
        lit = max(lit, smoothstep(y - long_, y - long_ * 0.5, fallen) * (1.0 - smoothstep(y - 0.004, y, fallen)));
    }
    lit *= 1.0 - x * x;
    if (lit < 0.1) discard;
    float3 to = input.positionWS - _WorldSpaceCameraPos;
    return float4(BenchHazed(DropsLit(input.positionWS, normalize(to)) * lit * 1.3, input.positionWS), 1.0);
}
