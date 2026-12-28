// The land the sea bench draws when it is handed one (--land, #1625): one mesh lit by the sky bench's sun and sky through the game's own air and clouds' shadows, with its own shadow map. The ground's shading here is a stand-in, not the game's Land.shader: colours and covers read from two pictures of the island, stone worked out from the place, moving water as white streaks.
#define AIR_LOOKS
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "../../unity/Assets/Boat/Scripts/Air/Shaders/CloudShadow.hlsl"
#include "../../unity/Assets/Boat/Scripts/Air/Shaders/Air.hlsl"
#define _ROCK_COLUMNS 1
#define _ROCK_GORGE 1
#define _ROCK_PEAK 1
#include "../../unity/Assets/Boat/Scripts/Land/Shaders/PeakRock.hlsl"
#define _ROCK_LAYERS 1
#include "../../unity/Assets/Boat/Scripts/Land/Shaders/BrokenRock.hlsl"
#include "../../unity/Assets/Boat/Scripts/Land/Shaders/PoolRock.hlsl"
#include "../../unity/Assets/Boat/Scripts/Land/Shaders/PoolWater.hlsl"

TEXTURE2D(_LandSoft);
TEXTURE2D(_LandCover);
TEXTURE2D(_LandShadowNear);
TEXTURE2D(_LandShadowFar);
[[vk::binding(__COUNTER__ + 100)]] SamplerComparisonState sampler_LinearClampCompare;
float4 _LandCorner;
float4 _LandStone, _LandStoneDark;
float4 _LandRockOld, _LandRockDark, _LandRockFresh, _LandRockSoft, _LandRockTurf, _LandRockLaid, _LandRockBedded, _LandRockParted, _LandRockLined, _LandRockWatered;
float4x4 _LandShadowNearMap, _LandShadowFarMap;
float4 _LandShadowTexels;
float4 _LandCasting;
float4 _LandFire;
float4x4 _LandCastClip;

struct LandVertex
{
    [[vk::location(0)]] float3 position : POSITION;
    [[vk::location(1)]] float3 normal : NORMAL;
    [[vk::location(2)]] float2 more : TEXCOORD0;
};

struct LandSeen
{
    float4 positionCS : SV_POSITION;
    float3 trueWS : TEXCOORD0;
    float3 normalWS : TEXCOORD1;
    nointerpolation float2 flatMore : TEXCOORD2;
    float more : TEXCOORD3;
};

LandSeen LandVert(LandVertex v)
{
    LandSeen o;
    o.trueWS = v.position;
    o.normalWS = v.normal;
    o.flatMore = v.more;
    o.more = v.more.x;
    o.positionCS = TransformWorldToHClip(WorldBent(v.position));
    return o;
}

struct LandCast
{
    float4 positionCS : SV_POSITION;
    float3 trueWS : TEXCOORD0;
    nointerpolation float kind : TEXCOORD1;
};

LandCast CastVert(LandVertex v)
{
    LandCast o;
    o.positionCS = mul(_LandCastClip, float4(v.position, 1.0));
    o.trueWS = v.position;
    o.kind = v.more.y;
    return o;
}

void CastFrag(LandCast i)
{
    if (i.kind > 2.5 && i.kind < 4.5 || i.kind > 5.5 && i.kind < 8.5 || i.kind > 13.5) discard;
}

float3 FireLight(float3 p, float3 n)
{
    float3 to = _LandFire.xyz - p;
    float off = dot(to, to);
    return _LandFire.w * float3(1.0, 0.42, 0.12) * saturate(dot(n, to) / sqrt(off) * 0.8 + 0.2) / (1.0 + off * 0.12);
}

float Hash3(float3 p)
{
    p = frac(p * float3(0.1031, 0.1030, 0.0973));
    p += dot(p, p.yxz + 33.33);
    return frac((p.x + p.y) * p.z);
}

float Noise3(float3 p)
{
    float3 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float4 low = float4(Hash3(i), Hash3(i + float3(1, 0, 0)), Hash3(i + float3(0, 1, 0)), Hash3(i + float3(1, 1, 0)));
    float4 high = float4(Hash3(i + float3(0, 0, 1)), Hash3(i + float3(1, 0, 1)), Hash3(i + float3(0, 1, 1)), Hash3(i + float3(1, 1, 1)));
    float4 at = lerp(low, high, f.z);
    float2 y = lerp(at.xz, at.yw, f.x);
    return lerp(y.x, y.y, f.y) * 2.0 - 1.0;
}

float Fading(float across, float footprint)
{
    return saturate(across / max(footprint, 1e-4) * 0.6 - 0.6);
}

float Rough3(float3 p, float across, float footprint)
{
    float sum = 0.0, share = 0.55;
    for (int k = 0; k < 4; k++)
    {
        sum += share * Noise3(p / across + 11.3 * k) * Fading(across, footprint);
        share *= 0.55;
        across *= 0.43;
    }
    return sum;
}

float StoneHigh(float3 p, float footprint)
{
    float3 leant = p + 5.0 * float3(Noise3(p / 23.0), Noise3(p / 19.0 + 7.0), Noise3(p / 23.0 + 3.0));
    float beds = Rough3(float3(leant.x * 0.12, leant.y, leant.z * 0.12), 7.0, footprint);
    float flutes = Rough3(float3(p.x, p.y * 0.11, p.z), 6.0, footprint);
    return beds * 0.9 + flutes * 1.1 + Rough3(p, 2.8, footprint) * 0.6;
}

float Shaded(Texture2D map, float4x4 into, float3 p, float texel, out float inside)
{
    float3 at = mul(into, float4(p, 1.0)).xyz;
    float2 edge = min(at.xy, 1.0 - at.xy);
    inside = saturate(min(edge.x, edge.y) * 20.0) * step(0.0, at.z) * step(at.z, 1.0);
    float sum = 0.0;
    for (int j = -1; j <= 1; j++)
        for (int i = -1; i <= 1; i++) sum += map.SampleCmpLevelZero(sampler_LinearClampCompare, at.xy + float2(i, j) * texel, at.z);
    return sum / 9.0;
}

float SunSeen(float3 p, float3 n)
{
    float leaning = 1.0 - saturate(dot(n, _MainLightPosition.xyz));
    float nearInside, farInside;
    float nearSeen = Shaded(_LandShadowNear, _LandShadowNearMap, p + n * _LandShadowTexels.x * (1.0 + 2.0 * leaning) + _MainLightPosition.xyz * _LandShadowTexels.x, _LandShadowTexels.z, nearInside);
    float farSeen = Shaded(_LandShadowFar, _LandShadowFarMap, p + n * _LandShadowTexels.y * (1.0 + 2.0 * leaning) + _MainLightPosition.xyz * _LandShadowTexels.y, _LandShadowTexels.z, farInside);
    return lerp(lerp(1.0, farSeen, farInside), nearSeen, nearInside);
}

half3 Unpacked(float packed)
{
    float3 c = float3(floor(packed / 65536.0), floor(fmod(packed, 65536.0) / 256.0), fmod(packed, 256.0)) / 255.0;
    return c * c;
}

#include "../../unity/Assets/Boat/Scripts/Land/Shaders/SeaThrown.hlsl"
#define _LandCornerTime abs(_LandCorner.w)
#define _LandCornerLit step(0.0, _LandCorner.w)

BrokenStone StoneOfTheLand()
{
    BrokenStone stone;
    stone.old = _LandRockOld.rgb;
    stone.dark = _LandRockDark.rgb;
    stone.pale = _LandRockFresh.rgb;
    stone.rust = _LandRockSoft.rgb;
    stone.turfDeep = _LandRockTurf.rgb * 0.75;
    stone.turfPale = _LandRockTurf.rgb * 1.3;
    return stone;
}

float3 PeakRockLit(float kept, float3 local, float3 p, float3 n, float3 v, float away, float footprint, float3 sun, float3 toSun, bool front)
{
    float wet = fmod(kept, 32.0) / 31.0, tone = fmod(floor(kept / 32.0), 32.0) / 31.0, kind = fmod(floor(kept / 1024.0), 8.0) / 4.0, open = floor(kept / 8192.0) / 63.0, lies = open * open;
    float3 flat_ = n;
    float beds = PeakBeds(local, away, kind, n);
    bool soil = kind > 0.1 && kind < 0.3;
    half3 shares = half3(soil ? tone : 0.0, kind > 0.3 && kind < 0.7 ? 1.0 : 0.0, kind > 0.7 ? 1.0 : 0.0);
    BrokenRock rock = GorgeRockOf(StoneOfTheLand(), local, local, n, wet, soil ? 0.5 : tone, shares, lies, footprint);
    PeakFloor(local, flat_, kind, footprint, _LandRockOld.rgb, rock);
    float3 bent = normalize(n - (rock.bump - n * dot(rock.bump, n))), smooth = normalize(lerp(n, bent, 0.3));
    float seen = SunSeen(p, flat_), sky = saturate(0.78 + 0.3 * n.y) * lerp(0.52, 1.25, lies);
    float3 lit = sun * (saturate(dot(bent, toSun)) * saturate(dot(n, toSun) * 6.0 + 0.3) * seen) + SampleSH(bent) * sky + sun * (0.14 * saturate(0.3 - n.y * 0.7) * saturate(toSun.y) * lerp(0.4, 1.0, lies));
    float3 glint = sun * (pow(saturate(dot(bent, normalize(toSun + v))), 40.0) * seen * 0.35) + SampleSH(reflect(-v, smooth)) * ((0.03 + 0.2 * pow(1.0 - saturate(dot(smooth, v)), 5.0)) * sky);
    float thrown = ThrownNets(p, n, toSun, _LandCornerTime, footprint) * ThrownIn(lies) * _LandCornerLit;
    [branch] if (thrown > 0.0) lit += sun * float3(0.8, 1.0, 0.92) * (thrown * SunSeen(ThrownFrom(p, toSun), float3(0.0, 1.0, 0.0)));
    lit += ThrownSky(p, n, _LandCornerTime, footprint, SampleSH(float3(0.0, 1.0, 0.0))) * ThrownIn(lies) * _LandCornerLit;
    return (rock.colour * beds * lit + glint * rock.wet) * (front ? 1.0 : 0.25);
}

void ClipBehindTheSea(float3 trueWS)
{
    float away = length(trueWS.xz - _WorldSpaceCameraPos.xz);
    float met = SeaMetBy((_WorldSpaceCameraPos.y - trueWS.y + WorldDrop(away)) / max(away, 1.0), EyeOver(0.0));
    clip(away > 5000.0 && met > 0.0 && met < away ? -1.0 : 1.0);
}

float3 PoolStoneLit(LandSeen i, float3 local, float3 p, float3 n, float3 v, float footprint, float3 sun, float3 toSun, bool front)
{
    float mark = floor(i.flatMore.x), lies = saturate((i.more - mark) / 0.9);
    BrokenRock rock = PoolRockOf(StoneOfTheLand(), local, n, fmod(floor(mark / 16.0), 16.0) / 15.0, fmod(mark, 16.0) / 15.0, floor(mark / 256.0), lies, footprint);
    float3 bent = normalize(n - (rock.bump - n * dot(rock.bump, n))), smooth = normalize(lerp(n, bent, 0.4));
    float seen = SunSeen(p, n), sky = saturate(0.78 + 0.3 * n.y) * lerp(0.35, 1.2, lies);
    float3 bounce = sun * (0.3 * saturate(0.65 - n.y * 0.7) * saturate(toSun.y) * lerp(0.3, 1.0, lies)) * float3(1.0, 0.93, 0.82);
    float3 lit = sun * (saturate(dot(bent, toSun)) * saturate(dot(n, toSun) * 6.0 + 0.3) * seen) + SampleSH(bent) * sky + bounce;
    float3 glint = sun * (pow(saturate(dot(bent, normalize(toSun + v))), 60.0) * seen * 0.5) + SampleSH(reflect(-v, smooth)) * ((0.03 + 0.3 * pow(1.0 - saturate(dot(smooth, v)), 5.0)) * sky);
    glint += sun * (PoolFlash(bent, toSun, v) * seen);
    return (rock.colour * lit + glint * rock.wet) * (front || mark > 767.0 ? 1.0 : 0.3);
}

float3 PoolWaterLit(LandSeen i, float3 local, float3 p, float3 v, float footprint, float3 sun, float3 toSun)
{
    float old = floor(i.flatMore.x / 8.0) / 15.0, deep = i.more - 8.0 * floor(i.flatMore.x / 8.0);
    float3 n = PoolFace(local.xz, 40.0, footprint);
    float seen = SunSeen(p, float3(0, 1, 0)), glancing = 0.02 + 0.98 * pow(1.0 - saturate(dot(n, v)), 5.0);
    float3 body = PoolAt(local.xz, deep, old, 40.0, footprint) * (SampleSH(float3(0, 1, 0)) * 0.95 + sun * (0.95 * saturate(toSun.y) * lerp(0.25, 1.0, seen)));
    float3 mirrored = GlossyEnvironmentReflection(reflect(-v, n), p, 0.05, 1.0, 0.0);
    return lerp(body, mirrored, glancing) + sun * (pow(saturate(dot(reflect(-v, n), toSun)), 400.0) * seen * 4.0);
}

float3 PoolVeilLit(LandSeen i, float3 p, float3 sun)
{
    float2 veil = PoolVeil(i.more, i.normalWS.y, 40.0, max(fwidth(i.more), fwidth(i.normalWS.y)));
    if (veil.x < VeilFrom) discard;
    return lerp(VeilDeep, VeilTint, veil.y) * (SampleSH(float3(0, 1, 0)) * 0.9 + sun * (0.6 * lerp(0.2, 1.0, SunSeen(p, _MainLightPosition.xyz))));
}

float4 LandFrag(LandSeen i, bool front : SV_IsFrontFace) : SV_Target
{
    ClipBehindTheSea(i.trueWS);
    float3 p = i.trueWS, local = p - float3(_LandCorner.x, 0.0, _LandCorner.y) - float3(_LandCorner.z, 0.0, _LandCorner.z) * 0.5;
    float3 toEye = _WorldSpaceCameraPos - p;
    float away = length(toEye);
    float3 v = toEye / max(away, 1e-3);
    float footprint = max(length(ddx(p)), length(ddy(p)));
    float kind = i.flatMore.y;
    float3 n = normalize(i.normalWS);
    float2 uv = (p.xz - _LandCorner.xy) / _LandCorner.z;
    float lod = clamp(log2(max(away * 0.0009, 1e-3)), 0.0, 4.0);
    half4 soft = SAMPLE_TEXTURE2D_LOD(_LandSoft, sampler_LinearClamp, uv, lod);
    half4 cover = SAMPLE_TEXTURE2D_LOD(_LandCover, sampler_LinearClamp, uv, lod);
    float3 sun = _MainLightColor.rgb * CloudShadow(p.xz), toSun = _MainLightPosition.xyz;
    float3 color;
    float seenOpen = soft.a;

    [branch] if (kind > 14.5) return float4(AiredToward(PoolVeilLit(i, p, sun), p), 1.0);
    [branch] if (kind > 13.5) return float4(AiredToward(PoolWaterLit(i, local, p, v, footprint, sun, toSun), p), 1.0);
    [branch] if (kind > 12.5) return float4(AiredToward(PoolStoneLit(i, local, p, n, v, footprint, sun, toSun, front), p), 1.0);
    if (kind > 11.5) return float4(lerp(float3(0.0, 0.0, 0.0), float3(1.0, 0.72, 0.42), exp(-away / 60000.0)) * 0.5, 1.0);
    [branch] if (kind > 10.5) return float4(AiredToward(PeakRockLit(i.flatMore.x, local, p, n, v, away, footprint, sun, toSun, front), p), 1.0);
    if (kind > 8.5)
    {
        float mark = floor(i.flatMore.x), lies = saturate((i.more - mark) / 0.9);
        lies *= lies;
        float4 look = float4(fmod(mark, 4.0) / 3.0, fmod(floor(mark / 4.0), 8.0) / 7.0, fmod(floor(mark / 32.0), 2.0), mark > 127.5 ? 1.0 : mark > 63.5 ? 0.5 : 0.0);
        BrokenRock rock;
        [branch] if (kind > 9.5)
        {
            float bed = floor(mark / 128.0);
            look = float4(fmod(mark, 16.0) / 15.0, fmod(floor(mark / 16.0), 8.0) / 7.0, bed == 2.0 ? 1.0 : 0.0, bed == 3.0 ? 1.0 : bed == 1.0 ? 0.5 : 0.0);
            RockPage page;
            page.laid = _LandRockLaid;
            page.bedded = _LandRockBedded;
            page.parted = _LandRockParted;
            page.lined = _LandRockLined;
            page.watered = _LandRockWatered;
            [branch] if (_LandRockLaid.x > 0.0) rock = LayeredRockOf(StoneOfTheLand(), page, local, n, look, lies, footprint);
            else rock = BrokenRockOf(StoneOfTheLand(), local, n, look, lies, footprint);
        }
        else rock = BrokenRockAt(local, n, look, lies, footprint);
        float3 bent = normalize(n - (rock.bump - n * dot(rock.bump, n)));
        float seen = SunSeen(p, n), open = saturate(0.78 + 0.3 * n.y) * lerp(0.16, 1.05, lies);
        half3 bounce = sun * saturate(toSun.y + 0.12) * 0.13 * saturate(0.7 - n.y * 0.6);
        color = rock.colour * (SampleSH(bent) * open + sun * saturate(dot(bent, toSun)) * saturate(dot(n, toSun) * 6.0) * seen + bounce * lerp(0.4, 1.0, lies) * half3(0.55, 0.47, 0.38) + FireLight(p, bent));
        float glance = pow(1.0 - saturate(dot(bent, v)), 5.0);
        color += rock.wet * ((0.02 + 0.16 * glance) * SampleSH(reflect(-v, n)) + sun * seen * 0.05 * pow(saturate(dot(n, normalize(toSun + v))), 24.0));
        return float4(lerp(HazeToward(-toEye), color, AirSeen(away) * (kind < 9.5 ? ColumnUnsprayed(p.y, away) : 1.0)), 1.0);
    }
    if (kind > 3.25 && kind < 3.75)
    {
        float side = i.normalWS.x, age = i.normalWS.y * 10.0, left = i.normalWS.z, across = side * (0.6 + 0.42 * age), run = i.more - 7.0 * 1234.0;
        float strands = 0.6 * (0.5 + 0.5 * Noise3(float3(3.1 * across, 0.09 * run, 1.0))) + 0.4 * (0.5 + 0.5 * Noise3(float3(7.3 * across + 5.0, 0.31 * run, 9.0)));
        float parted = lerp(0.12, 0.62, 1.0 - left * exp2(-0.12 * age));
        float thick = 0.72 * smoothstep(parted, parted + 0.3, strands) * (1.0 - side * side) * lerp(1.0, 0.75, saturate(0.3 * age)) * saturate(3.0 * left);
        if (thick < InterleavedGradientNoise(i.positionCS.xy, 0)) discard;
        return float4(AiredToward(half3(0.88, 0.92, 0.94) * (SampleSH(float3(0, 1, 0)) + sun * 0.45), p), 1.0);
    }
    if (kind > 7.5)
    {
        float hot = 1.0 - i.more * 0.75 + 0.35 * Noise3(local * 5.0);
        return float4(AiredToward(_LandFire.w * lerp(half3(1.0, 0.16, 0.02), half3(1.4, 0.95, 0.35), saturate(hot)) * 1.3, p), 1.0);
    }
    if (kind > 6.5)
    {
        float thick = i.more * (0.65 + 0.7 * Noise3(local / float3(4.0, 7.0, 4.0)) + 0.35 * Noise3(local / 1.7));
        if (thick * 0.75 < Hash3(float3(i.positionCS.xy, i.flatMore.x * 917.0))) discard;
        color = 0.5 * (SampleSH(float3(0, 1, 0)) + sun * 0.5) + 0.35 * FireLight(p, normalize(_LandFire.xyz - p));
    }
    else if (kind > 5.5)
    {
        float thick = i.more * i.more * (0.75 + 0.5 * Noise3(local / 3.0));
        if (thick * 0.85 < InterleavedGradientNoise(i.positionCS.xy, 0)) discard;
        color = 0.8 * (SampleSH(float3(0, 1, 0)) + sun * 0.55 * SunSeen(p, float3(0, 1, 0)));
    }
    else if (kind > 4.5 || kind < 0.5)
    {
        bool bare = kind > 4.5;
        float stone = bare ? 1.0 : saturate(cover.r + 0.35 * Noise3(local / 4.0) * cover.r * (1.0 - cover.r) * 4.0);
        float3 grain = 0.0;
        half3 rock = 0.0;
        if (stone > 0.01)
        {
            float e = max(0.12, footprint * 0.7);
            float here = StoneHigh(local, footprint);
            float3 rise = float3(StoneHigh(local + float3(e, 0, 0), footprint), StoneHigh(local + float3(0, e, 0), footprint), StoneHigh(local + float3(0, 0, e), footprint)) - here;
            grain = rise / e * 1.1;
            float stains = saturate(0.5 + 0.9 * Rough3(float3(local.x, local.y * 0.07, local.z), 11.0, footprint));
            float patches = 0.5 + 0.5 * Noise3(local / 31.0) + 0.35 * here;
            rock = lerp(_LandStoneDark.rgb, _LandStone.rgb, saturate(0.2 + 0.75 * patches)) * lerp(0.72, 1.05, stains) * (1.0 + 0.3 * Rough3(local, 1.3, footprint));
            float layers = _LandStoneDark.a > 1.5 ? (local.y + 7.0 * Noise3(local / 210.0) + 3.0 * Noise3(float3(local.x / 90.0, local.y / 13.0, local.z / 90.0)) + 0.3 * Noise3(local / 17.0)) / _LandStoneDark.a : 0.0;
            float joint = 1.0 - smoothstep(0.04, 0.16 + footprint / max(_LandStoneDark.a, 1.0), min(frac(layers), 1.0 - frac(layers)));
            rock *= 1.0 + step(1.5, _LandStoneDark.a) * Fading(_LandStoneDark.a, footprint * 0.6) * (0.34 * (Hash3(floor(layers).xxx + 3.7) - 0.5) - 0.42 * joint * saturate(0.35 + 1.3 * Noise3(float3(local.x / 34.0, local.y / 5.0, local.z / 34.0))));
            float ledge = smoothstep(0.25, 0.75, n.y + 0.28 * here + 0.3 * Noise3(local / 13.0)) * (bare && n.y < 0.0 ? 0.0 : 1.0) * smoothstep(3.0, 9.0, local.y);
            float clinging = _LandStone.a * smoothstep(0.62 - 0.6 * _LandStone.a, 1.0 - 0.45 * _LandStone.a, 0.5 + 0.55 * Noise3(local / float3(26.0, 44.0, 26.0)) + 0.4 * Rough3(local, 8.0, footprint)) * (bare && n.y < 0.0 ? 0.0 : 1.0) * smoothstep(5.0, 16.0, local.y);
            rock = lerp(rock, half3(0.06, 0.105, 0.026) * (0.75 + 0.6 * saturate(0.5 + here)), 0.85 * max(ledge, clinging));
            rock *= lerp(0.55, 1.0, smoothstep(0.3, 2.6, local.y));
            #if defined(BOAT_ROCK_LAYERS)
            [branch] if (_LandRockLaid.x > 0.0)
            {
                BrokenStone laid;
                laid.old = _LandRockOld.rgb;
                laid.dark = _LandRockDark.rgb;
                laid.pale = _LandRockFresh.rgb;
                laid.rust = _LandRockSoft.rgb;
                laid.turfDeep = _LandRockTurf.rgb * 0.75;
                laid.turfPale = _LandRockTurf.rgb * 1.3;
                RockPage page;
                page.laid = _LandRockLaid;
                page.bedded = _LandRockBedded;
                page.parted = _LandRockParted;
                page.lined = _LandRockLined;
                page.watered = _LandRockWatered;
                BrokenRock layered = LayeredRockOf(laid, page, local, n, float4(0.35, 0.4, 0.0, 0.0), 1.0, footprint);
                rock = layered.colour;
                grain = layered.bump / 0.6;
            }
            #endif
        }
        half3 ground = soft.rgb;
        float fine = Rough3(local, 1.6, footprint), broad = Rough3(local, 9.0, footprint);
        ground *= 1.0 + 0.34 * fine * (1.0 - 0.75 * cover.g) + 0.22 * broad;
        ground *= 1.0 + 0.22 * cover.g * Rough3(local * float3(1.0, 1.0, 0.45), 0.35, footprint);
        float wet = saturate((0.55 - local.y + 0.25 * broad) / 0.4) * cover.g;
        ground *= lerp(1.0, 0.52, wet);
        color = lerp(ground, rock, stone);
        float3 bumps = grain * stone;
        if (!bare)
        {
            float e = max(0.05, footprint * 0.7), here = Rough3(local, 0.9, footprint);
            bumps += (1.0 - stone) * 0.09 * float3(Rough3(local + float3(e, 0, 0), 0.9, footprint) - here, 0.0, Rough3(local + float3(0, 0, e), 0.9, footprint) - here) / e;
        }
        n = normalize(n - (bumps - n * dot(bumps, n)) * 0.6);
        float light = saturate(dot(n, toSun)) * SunSeen(p, normalize(i.normalWS));
        float open = bare ? (n.y < -0.1 ? 0.45 : 0.85) : seenOpen;
        half3 bounce = sun * saturate(toSun.y) * 0.12 * saturate(0.6 - n.y * 0.6);
        color *= SampleSH(n) * open + sun * light + bounce * (0.6 * _LandStone.rgb + 0.2) + FireLight(p, n);
    }
    else if (kind > 3.5)
    {
        float3 ripple = float3(Rough3(local * float3(1, 0, 1) + 3.0, 0.8, footprint), 0.0, Rough3(local * float3(1, 0, 1) + 21.0, 0.8, footprint));
        n = normalize(float3(0, 1, 0) + ripple * (0.12 + 0.5 * i.more));
        float glancing = 0.02 + 0.98 * pow(1.0 - saturate(dot(n, v)), 5.0);
        half3 deep = lerp(half3(0.03, 0.1, 0.09), soft.rgb * 0.4, 0.35) * (SampleSH(n) + sun * 0.5 * SunSeen(p, n));
        half3 mirrored = GlossyEnvironmentReflection(reflect(-v, n), p, 0.12, 1.0, 0.0) * 0.75;
        float white = smoothstep(0.35, 0.8, i.more + 0.5 * Rough3(local, 0.7, footprint));
        color = lerp(lerp(deep, mirrored, glancing), 0.75 * (SampleSH(n) + sun * 0.5 * SunSeen(p, n)), white);
    }
    else if (kind > 2.5)
    {
        float sheet = floor(i.more), edge = frac(i.more);
        float3 q = float3(local.x * 1.7 + sheet * 5.0, local.y * 0.09, local.z * 1.7);
        float strands = 0.5 + 0.5 * Rough3(q * 2.2, 1.0, footprint * 0.5) + 0.35 * Rough3(float3(q.x * 5.0, local.y * 0.35, q.z * 5.0), 1.4, footprint);
        if (strands < 0.16 + 0.6 * edge * edge * edge + 0.09 * sheet) discard;
        n = normalize(n + 0.5 * float3(Noise3(q * 3.0), 0.2, Noise3(q * 3.0 + 9.0)));
        color = lerp(0.34, 0.86, saturate(strands * 0.9)) * (SampleSH(n) * 0.95 + sun * (0.35 + 0.5 * saturate(dot(n, toSun))) * SunSeen(p, n));
    }
    else
    {
        half3 own = Unpacked(i.flatMore.x);
        bool leaf = kind < 1.5;
        if (dot(n, v) < 0.0) n = -n;
        float facing = dot(n, toSun), seen = SunSeen(p, n * 0.5);
        if (leaf)
        {
            float through = saturate(-facing * 0.8 + 0.2) * 0.55;
            color = own * (SampleSH(normalize(n + float3(0, 0.6, 0))) * lerp(0.55, 1.0, seenOpen) * 0.95 + sun * seen * (0.25 + 0.75 * saturate(facing * 0.8 + 0.2)) + sun * seen * through * half3(1.2, 1.35, 0.5));
        }
        else color = own * (SampleSH(n) * 0.9 + sun * seen * saturate(facing));
        color += own * FireLight(p, n);
    }
    return float4(AiredToward(color, p), 1.0);
}
