// The water under the surface clear and lit (-under-clear, UnderwaterClear.cs, _UnderClear.x its strength, 0 off): one sum for all that is seen through water, the light the
// water sends back along the way to a thing and what is left of the thing itself, red gone first; deep blue over the open sea and turquoise over near sand; the glow toward
// the sun and the shafts the small waves cut in it; the light's net on the bottom; a thing near the eye keeps its own colours, as an eye used to the water sees them
// (UnderUsedTo: red is red to six or seven metres, dusky to twelve), and only then fades to blue; and, at the line (_SeaUnder 2), whether a place on the screen is seen
// through the water or the air.
// Included after the file that uses it has named _SeaUnder, _SeaLevel, _SeaSmall0, _SeaSmall1 and sampler_SeaSmall0.
#ifndef BOAT_UNDER_CLEAR
#define BOAT_UNDER_CLEAR

#if defined(AIR_LOOKS) || defined(DEEP_WATER)
float4 _UnderClear;
#else
static const float4 _UnderClear = 0.0;
#endif
float4 _UnderBed;
float4 _UnderLine;
float4 _UnderLineBend;

static const float3 ClearLost = float3(0.3, 0.075, 0.045), ShoalLost = float3(0.2, 0.07, 0.056);
static const float3 ClearFalls = float3(0.24, 0.048, 0.026), ShoalFalls = float3(0.15, 0.046, 0.034);
static const float3 ClearSent = float3(0.004, 0.056, 0.17), ShoalSent = float3(0.022, 0.17, 0.29);
static const float ShoalReach = 14.0, ShoalFades = 6.0, OpenReach = 400.0;
static const float SkyEnters = 0.93, SunBent = 1.333, SunEnters = 0.9, SkySent = 1.9;
static const float3 SandMirrors = float3(0.3, 0.36, 0.17);
static const float SandUnder = 1.0;
static const float LeastAlong = 0.008, EyeUsedTo = 9.0, EyeUsedToDeep = 14.0, EyeEvensNear = 0.7;

struct UnderWay
{
    float3 lost, falls, sent;
};

float3 UnderSunWay(float3 toSun)
{
    float2 flat = toSun.xz / SunBent;
    return float3(flat.x, sqrt(saturate(1.0 - dot(flat, flat))), flat.y);
}

float UnderBedToward(float2 flat)
{
    flat *= 1.0 / max(length(flat) / 1.5, 1.0);
    return max(_UnderBed.x + dot(_UnderBed.yz, flat) * ShoalReach, 0.3);
}

UnderWay UnderWayToward(float2 flat)
{
    float shoal = exp(-UnderBedToward(flat) / ShoalFades);
    UnderWay way;
    way.lost = lerp(ClearLost, ShoalLost, shoal);
    way.falls = lerp(ClearFalls, ShoalFalls, shoal);
    way.sent = lerp(ClearSent, ShoalSent, shoal);
    return way;
}

float3 UnderSunLight(Light light)
{
    return light.color * (_UnderClear.z * pow(saturate(light.direction.y), SunEnters));
}

float3 UnderDayLight(Light light)
{
    return (SampleSH(half3(0.0, 1.0, 0.0)) + UnderSunLight(light)) * SkyEnters;
}

float UnderBeams(float3 dir, float3 sunWay, float reach)
{
    float2 down = sunWay.xz / sunWay.y, drift = dir.xz - down * dir.y;
    float2 from = _WorldSpaceCameraPos.xz + down * _UnderClear.y;
    float off = length(drift);
    float2 way = drift / max(off, 1e-3);
    float broad = SAMPLE_TEXTURE2D_LOD(_SeaSmall0, sampler_SeaSmall0, (from + way * (1.7 + 0.5 * off)) / 37.0, 1.5).a;
    float close = SAMPLE_TEXTURE2D_LOD(_SeaSmall0, sampler_SeaSmall0, (from + way * (4.6 + 1.1 * off)) / 37.0, 1.0).a;
    float fine = SAMPLE_TEXTURE2D_LOD(_SeaSmall0, sampler_SeaSmall0, (from - way * (9.0 + 0.7 * off)) / 37.0, 0.5).a;
    float shafts = broad * 1.1 + close * 0.9 + fine * 0.5;
    return shafts * smoothstep(0.03, 0.4, off) * saturate(reach * 0.25);
}

float UnderGlowToward(float3 dir, float3 sunWay, float reach, float through)
{
    float toward = saturate(dot(dir, sunWay)), deep = saturate(_UnderClear.y / 14.0);
    float level = saturate(dot(dir, normalize(sunWay * float3(1.0, 0.42, 1.0))));
    float wide = pow(level, 4.0) * 2.2 + pow(toward, lerp(22.0, 9.0, deep)) * lerp(2.4, 1.8, deep);
    float fine = pow(toward, lerp(160.0, 60.0, deep)) * lerp(2.4, 0.6, deep);
    float beams = 0.0;
    [branch] if (_UnderClear.z > 0.0) beams = UnderBeams(dir, sunWay, reach);
    return wide * clamp(1.0 + beams * 0.8 * through, 0.35, 3.0) + fine;
}

float3 UnderSent(float3 dir, float reach, UnderWay way, float3 fromSky, float3 fromSun, float3 sunWay)
{
    float up = dir.y;
    float3 left = max(way.lost - way.falls * up, LeastAlong);
    float3 along = way.lost * (1.0 - exp(-left * reach)) / left;
    float spread = up > 0.0 ? 1.0 + 0.7 * up : lerp(1.0, 0.42, smoothstep(0.0, 0.9, -up));
    float glow = UnderGlowToward(dir, sunWay, reach, exp(-_UnderClear.y / 26.0));
    return way.sent * along * (fromSky * SkySent * spread + fromSun * (0.55 * spread + glow));
}

float3 UnderLit(UnderWay way, float deep)
{
    return exp(-way.falls * max(deep, 0.0));
}

float3 UnderAlong(float3 dir, float reach, UnderWay way)
{
    Light light = GetMainLight();
    float3 sunWay = UnderSunWay(light.direction), sky = SampleSH(half3(0.0, 1.0, 0.0)) * SkyEnters, sun = UnderSunLight(light) * SkyEnters;
    float3 here = UnderLit(way, _UnderClear.y);
    return UnderSent(dir, reach, way, sky * here, sun * here, sunWay);
}

float3 UnderOpen(float3 dir)
{
    return UnderAlong(dir, OpenReach, UnderWayToward(dir.xz));
}

float3 UnderUsedTo(float3 loses, float away, float reach)
{
    float felt = away * away / (away + reach);
    return exp(-loses.y * away - (loses - loses.y) * float3(felt, away, away));
}

half3 UnderSeen(half3 color, float3 p)
{
    float3 toward = p - _WorldSpaceCameraPos;
    float away = max(length(toward), 1e-3);
    float3 dir = toward / away;
    UnderWay way = UnderWayToward(dir.xz);
    return color * UnderUsedTo(way.lost, away, EyeUsedTo) + UnderAlong(dir, away, way);
}

float UnderNets(float2 at, float time)
{
    at = fmod(at * 4.4 + 62831.853, 6.2831853) - 250.0;
    float2 i = at;
    float sum = 1.0;
    [unroll] for (int k = 0; k < 4; k++)
    {
        float t = 23.0 + time * EffectTurns(k == 0 ? -1.25 : k == 1 ? -0.42 : k == 2 ? -0.13 : 0.09);
        i = at + float2(cos(t - i.x) + sin(t + i.y), sin(t - i.y) + cos(t + i.x));
        sum += rcp(max(length(at * 0.005 / float2(sin(i.x + t), cos(i.y + t))), 1e-3));
    }
    float bright = abs(1.17 - pow(sum * 0.25, 1.4)), square = bright * bright;
    return min(square * square * bright / 0.268, 5.0);
}

float UnderGathered(float2 xz, float deep, float2 toSun, float pixel)
{
    float2 at = xz + toSun * deep;
    float slow = SAMPLE_TEXTURE2D_LOD(_SeaSmall0, sampler_SeaSmall0, at / 37.0, 2.0).a;
    float2 warp = 0.3 * float2(sin(at.y * 1.7 + slow), sin(at.x * 1.3 - slow));
    float nets = lerp(1.0, UnderNets(at + warp, _EffectTime), saturate(1.4 - pixel * 7.0));
    float strong = 0.8 * saturate(deep * 4.0) * exp(-deep / 7.0) * _UnderClear.z;
    return max(1.0 + (nets - 1.0) * strong + slow * 0.22 * saturate(deep) * exp(-deep / 16.0), 0.2);
}

half3 UnderLitThing(half3 color, float3 p, float3 n, float sunHere, float pixel)
{
    Light light = GetMainLight();
    float deep = max(_SeaLevel - p.y, 0.0);
    float3 sunWay = UnderSunWay(light.direction);
    UnderWay way = UnderWayToward((p.xz - _WorldSpaceCameraPos.xz) / ShoalReach);
    float gathered = UnderGathered(p.xz, deep, sunWay.xz / sunWay.y, pixel);
    float3 sun = UnderSunLight(light) / max(saturate(light.direction.y), 0.2) * (saturate(dot(n, sunWay)) * gathered * sunHere);
    float3 sky = SampleSH(half3(0.0, 1.0, 0.0)) * (0.55 + 0.45 * n.y);
    float3 round = way.sent * UnderDayLight(light) * (2.2 - 1.2 * n.y);
    float3 toward = p - _WorldSpaceCameraPos;
    round = lerp(round, dot(round, float3(0.3, 0.59, 0.11)), EyeEvensNear * EyeUsedTo * EyeUsedTo / (EyeUsedTo * EyeUsedTo + dot(toward, toward)));
    return color * ((sun + sky) * SkyEnters + round) * UnderUsedTo(way.falls, deep, EyeUsedToDeep);
}

half3 UnderOffTheSand(half3 color, float3 p, float down)
{
    Light light = GetMainLight();
    float deep = max(_SeaLevel - p.y, 0.0);
    UnderWay way = UnderWayToward((p.xz - _WorldSpaceCameraPos.xz) / ShoalReach);
    return color * (UnderDayLight(light) * SandMirrors * down) * UnderUsedTo(way.falls, deep + SandUnder, EyeUsedToDeep);
}

float UnderLineHigh(float2 off)
{
    float wobble = sin(dot(off, float2(23.0, 17.0)) + _EffectTime * EffectTurns(2.9)) * 0.55 + sin(dot(off, float2(-31.0, 38.0)) - _EffectTime * EffectTurns(4.3)) * 0.3
        + sin(dot(off, float2(71.0, -44.0)) + _EffectTime * EffectTurns(6.1)) * 0.15;
    float2 wide = off * _UnderLineBend.w;
    return _UnderLine.x + dot(off, _UnderLine.yz) + dot(_UnderLineBend.xyz, float3(wide.x * wide.x, wide.y * wide.y, wide.x * wide.y)) + wobble * 0.005;
}

float3 UnderLens(float3 toward)
{
    float ahead = -mul((float3x3)UNITY_MATRIX_V, toward).z;
    return toward * (_UnderLine.w / max(ahead, 1e-4));
}

float UnderLineOver(float3 toward)
{
    float3 lens = UnderLens(toward);
    return UnderLineHigh(lens.xz) - (_WorldSpaceCameraPos.y + lens.y);
}

bool UnderHere(float3 p)
{
    [branch] if (_SeaUnder > 1.5) return UnderLineOver(p - _WorldSpaceCameraPos) > 0.0;
    return _SeaUnder > 0.5;
}

#endif
