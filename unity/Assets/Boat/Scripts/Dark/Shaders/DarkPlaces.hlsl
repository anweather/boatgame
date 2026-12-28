// The dark of a cave, a hold and a shut room (-dark-places, Dark/DarkPlaces.cs), compiled in only while the eye is in one or near one (the keyword
// DARK_PLACES): how much of the sky a place sees and the lamps' light laid there once (Dark/LaidLight.cs), read from a corner's own sixteen bytes
// where it has them (Dark/LaidCorner.cs, TEXCOORD4 to 7) and from the box of cells round the place where it has none (Dark/DarkBox.cs: people,
// things, hands); by that share the sky's light, the sun and the haze go down to nothing; the sun through the hole in the roof (Dark/SunBeam.cs);
// and the lamps in hands, by the square of the distance, one of them with a shadow (Dark/HandLamps.cs).
#ifndef BOAT_DARK_PLACES
#define BOAT_DARK_PLACES

#if defined(DARK_PLACES)

#include "../../Air/Shaders/Air.hlsl"

static const float DarkBrightest = 6.0, DarkBrightestThrown = 0.25, DarkSunFrom = 0.03, DarkSunInHall = 0.35, DarkHandWide2 = 0.0144, DarkHandWrap = 0.12;

float4x4 _DarkToBox;
float4 _DarkCell;
float4 _DarkMoments;
float4 _DarkHaze;
float4 _DarkEye;
float4 _DarkMouth;
float4 _DarkToSun;
float4 _DarkGroups[32];
float4 _HandLampAt[8];
float4 _HandLampOf[8];
float _HandLamps;
TEXTURE3D(_DarkLight);
TEXTURE3D(_DarkWay);
TEXTURE3D(_DarkThrown);
SAMPLER(sampler_DarkLight);

struct DarkHere
{
    half here;
    half sky;
    half sun;
    half3 lamps;
};

float DarkGroup(float number)
{
    int g = (int)(number * 255.0 + 0.5);
    return _DarkGroups[(uint)g >> 2][(uint)g & 3u];
}

float3 DarkFrom(float2 packed)
{
    float2 q = (packed * 255.0 - 128.0) / 127.0;
    float3 way = float3(q.x, 1.0 - abs(q.x) - abs(q.y), q.y);
    if (way.y < 0.0) way.xz = (1.0 - abs(way.zx)) * float2(way.x < 0.0 ? -1.0 : 1.0, way.z < 0.0 ? -1.0 : 1.0);
    return normalize(way);
}

half DarkBright(half3 light) { return dot(light, half3(1.0, 1.0, 1.0)); }

static const float DarkLastGroup = 0.5;

bool DarkNoneLaid(float4 way) { return way.x < 0.002 || way.w > DarkLastGroup; }

void DarkLaid(float4 first, float4 second, float4 way, float4 thrown, half3 sun, out half4 light, out half4 from)
{
    if (DarkNoneLaid(way))
    {
        light = half4(0.0, 0.0, 0.0, 0.0);
        from = half4(0.0, 0.0, 0.0, -1.0);
        return;
    }
    half3 lamps = (first.rgb * first.rgb * DarkGroup(way.z) + second.rgb * second.rgb * DarkGroup(way.w)) * DarkBrightest;
    half3 back = sun * (dot(thrown * thrown, _DarkMoments) * DarkBrightestThrown);
    light = half4(lamps + back, first.a * first.a);
    from = half4(DarkFrom(way.xy), second.a * second.a * DarkBright(lamps) / max(DarkBright(light.rgb), 1e-5));
    #ifdef UNITY_MATRIX_M
    if (UNITY_MATRIX_M[1].y < 0.0) from.y = -from.y;
    #endif
}

float DarkBeam(float3 p)
{
    if (_DarkToSun.w <= 0.0) return 0.0;
    float along = (_DarkMouth.y - p.y) / _DarkToSun.y;
    float off = length(p.xz + _DarkToSun.xz * along - _DarkMouth.xz), soft = max(0.05, along * 0.00465);
    return saturate((_DarkMouth.w + soft - off) / (2.0 * soft)) * _DarkToSun.w;
}

half DarkSun(float3 p, half sky)
{
    return _DarkMouth.w > 0.0 ? max(smoothstep(DarkSunInHall * 0.6, DarkSunInHall, sky), DarkBeam(p)) : smoothstep(0.0, DarkSunFrom, sky);
}

float3 DarkIn(float3 p) { return mul(_DarkToBox, float4(p, 1.0)).xyz; }

DarkHere DarkAt(float3 p, half3 n, half3 sun, half known)
{
    DarkHere d;
    d.here = 0.0;
    d.sky = 1.0;
    d.sun = 1.0;
    d.lamps = half3(0.0, 0.0, 0.0);
    float3 at = DarkIn(p + (0.6 * n + normalize(_WorldSpaceCameraPos - p)) * _DarkCell.xyz);
    [branch] if (_DarkCell.w > 0.5 && all(at >= 0.0) && all(at <= 1.0))
    {
        half4 light = SAMPLE_TEXTURE3D_LOD(_DarkLight, sampler_DarkLight, at, 0);
        light *= light;
        half4 way = SAMPLE_TEXTURE3D_LOD(_DarkWay, sampler_DarkLight, at, 0);
        half3 toward = way.xyz * 2.0 - 1.0;
        half sure = length(toward);
        half within = max(smoothstep(0.2, 0.45, way.w), known);
        d.here = within > 0.0 ? 1.0 : 0.0;
        d.sky = lerp(1.0, light.a, within);
        d.lamps = light.rgb * (DarkBrightest * within);
        half share = lerp(0.5, saturate(dot(n, toward / max(sure, 1e-3)) * 0.88 + 0.12), saturate(sure));
        d.lamps *= share;
        [branch] if (_DarkToSun.w > 0.0)
        {
            half4 thrown = SAMPLE_TEXTURE3D_LOD(_DarkThrown, sampler_DarkLight, at, 0);
            d.lamps += sun * (dot(thrown * thrown, _DarkMoments) * DarkBrightestThrown);
        }
        d.sun = DarkSun(p, d.sky);
    }
    return d;
}

DarkHere DarkOf(half4 light, half4 from, float3 p, half3 n, half3 bent, half3 sun, half known)
{
    [branch] if (from.w < -0.5) return DarkAt(p, bent, sun, known);
    DarkHere d;
    d.here = 1.0;
    d.sky = light.a;
    d.sun = DarkSun(p, light.a);
    half3 toward = normalize(from.xyz + half3(0.0, 1e-4, 0.0));
    d.lamps = light.rgb * lerp(1.0, min(saturate(dot(bent, toward)) / max(dot(n, toward), 0.2), 2.0), saturate(from.w));
    return d;
}

half3 HandLampOne(int i, float3 p, half3 n)
{
    float3 to = _HandLampAt[i].xyz - p;
    float far2 = dot(to, to), share = far2 / (_HandLampAt[i].w * _HandLampAt[i].w), edge = saturate(1.0 - share * share);
    half facing = saturate((dot(n, to * rsqrt(max(far2, 1e-4))) + DarkHandWrap) / (1.0 + DarkHandWrap));
    return _HandLampOf[i].rgb * (edge * edge * facing / (far2 + DarkHandWide2));
}

half3 HandLampsOn(float3 p, half3 n, float2 screenUV)
{
    half3 sum = half3(0.0, 0.0, 0.0);
    int many = min((int)_HandLamps, 8);
    [loop] for (int i = 0; i < many; i++)
    {
        half3 lit = HandLampOne(i, p, n);
        #ifdef DARK_HAND_SHADOW
        [branch] if (_HandLampOf[i].w > 0.5 && any(lit > 0.0005)) lit *= DARK_HAND_SHADOW(_HandLampAt[i].xyz, p, screenUV);
        #endif
        sum += lit;
    }
    return sum;
}

float DarkInside(float3 eye, float3 p)
{
    float3 a = DarkIn(eye), way = DarkIn(p) - a + 1e-6;
    float3 one = -a / way, two = (1.0 - a) / way, near = min(one, two), far = max(one, two);
    return max(min(min(far.x, far.y), min(far.z, 1.0)) - max(max(near.x, near.y), max(near.z, 0.0)), 0.0);
}

half3 DarkAired(half3 plain, half3 aired, float3 p, half sky)
{
    half seen = AirSeenAt(p);
    half shut = _DarkCell.w * max(DarkInside(_WorldSpaceCameraPos, p) * (1.0 - 0.5 * (sky + _DarkEye.x)), (1.0 - sky) * (1.0 - _DarkEye.x));
    return lerp(aired, plain * seen + _DarkHaze.rgb * (1.0 - seen), saturate(shut));
}

#define DARK_CORNER float4 darkFirst : TEXCOORD4; float4 darkSecond : TEXCOORD5; float4 darkWay : TEXCOORD6; float4 darkThrown : TEXCOORD7;

#endif

#endif
