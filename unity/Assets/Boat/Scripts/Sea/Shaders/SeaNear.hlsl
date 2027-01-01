// The sea's near water (F07, D20): what is seen through the water and in it from the screen's own pictures (the hull, the bed, things reflected, the sky's stars), the wake, and where the near water ends; the only sea code that reads the screen, and only for water nearer than NearWaterReach.
#ifndef BOAT_SEA_NEAR_INCLUDED
#define BOAT_SEA_NEAR_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

static const float NearWaterReach = 3000.0, NearWaterFade = 1000.0;

float NearWaterShare(float seenFrom)
{
    return 1.0 - smoothstep(NearWaterReach - NearWaterFade, NearWaterReach, seenFrom);
}

static const float WakeFoamFades = 3.5;

float2 Wake(float2 xz, out float foam)
{
    foam = 0.0;
    if (_WakeRect.w < 0.5) return 0.0;
    float2 uv = (xz - _WakeRect.xy) * _WakeRect.z;
    float2 e = min(uv, 1.0 - uv);
    float edge = saturate(min(e.x, e.y) * 16.0);
    if (edge <= 0.0) return 0.0;
    float t = _WakeTexel.x;
    float dx = SAMPLE_TEXTURE2D(_WakeTex, sampler_LinearClamp, uv + float2(t, 0)).r - SAMPLE_TEXTURE2D(_WakeTex, sampler_LinearClamp, uv - float2(t, 0)).r;
    float dz = SAMPLE_TEXTURE2D(_WakeTex, sampler_LinearClamp, uv + float2(0, t)).r - SAMPLE_TEXTURE2D(_WakeTex, sampler_LinearClamp, uv - float2(0, t)).r;
    foam = saturate(SAMPLE_TEXTURE2D(_WakeTex, sampler_LinearClamp, uv).b + SAMPLE_TEXTURE2D(_WakeBurst, sampler_LinearClamp, uv).r) * smoothstep(0.0, 1.0, min(e.x, e.y) * WakeFoamFades);
    return float2(dx, dz) / (2.0 * _WakeTexel.y) * edge;
}

static const float MetWithin = 0.25;

float2 MirroredAt(float4 clip, bool flip)
{
    float2 at = clip.xy / clip.w * 0.5 + 0.5;
    return flip ? float2(at.x, 1.0 - at.y) : at;
}

static const float MirrorFirst = 0.3, MirrorGrows = 1.45, MirrorMoves = 1.5;
static const int MirrorSteps = 20;

half4 Mirrored(float3 from, float3 ray, float2 pixel, float2 screen)
{
    float4 clip = mul(GetWorldToHClipMatrix(), float4(from, 1.0)), clipOn = mul(GetWorldToHClipMatrix(), float4(ray, 0.0));
    float2 own = MirroredAt(clip, false);
    bool flip = abs(own.y - screen.y) > abs(1.0 - own.y - screen.y);
    float2 start = MirroredAt(clip, flip), runs = (clipOn.xy - clip.xy / clip.w * clipOn.w) * float2(0.5, flip ? -0.5 : 0.5);
    float2 leaves = (step(0.0, runs) - start) / (abs(runs) < 1e-9 ? 1e-9 : runs);
    float farthest = min(leaves.x, leaves.y), dots = max(abs(runs.x) * _ScreenSize.x, abs(runs.y) * _ScreenSize.y) / clip.w;
    float t = MirrorFirst * (0.8 + 0.4 * InterleavedGradientNoise(pixel, 0)), before = 0.0;
    int i = (int)clamp(log2(MirrorMoves / max(dots * t, 1e-6)) / log2(MirrorGrows), 0.0, MirrorSteps - 1.0);
    [branch] if (i > 0)
    {
        t *= pow(MirrorGrows, i);
        before = t / MirrorGrows;
    }
    bool found = false;
    [loop] for (; i < MirrorSteps; i++)
    {
        float eye = clip.w + t * clipOn.w, along = t / eye;
        if (eye < 0.05 || along > farthest) break;
        float raw = SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, start + runs * along, 0).r;
        if ((_ZBufferParams.z * raw + _ZBufferParams.w) * (eye - 0.05) > 1.0)
        {
            found = eye - LinearEyeDepth(raw, _ZBufferParams) < max(1.5, (t - before) * 1.5);
            break;
        }
        before = t;
        t *= MirrorGrows;
    }
    [branch] if (!found) return 0.0;
    float deep = mul(GetWorldToViewMatrix(), float4(from, 1.0)).z, deepOn = mul((float3x3)GetWorldToViewMatrix(), ray).z;
    float near = before, far = t;
    for (int j = 0; j < 4; j++)
    {
        float mid = 0.5 * (near + far);
        float2 uv = MirroredAt(clip + mid * clipOn, flip);
        float solid = LinearEyeDepth(SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, uv, 0).r, _ZBufferParams);
        if (solid < abs(deep + mid * deepOn)) far = mid;
        else near = mid;
    }
    float3 end = from + ray * far;
    float2 at = MirroredAt(clip + far * clipOn, flip);
    float2 edge = min(at, 1.0 - at);
    float past = LinearEyeDepth(end, GetWorldToViewMatrix()) - LinearEyeDepth(SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, at, 0).r, _ZBufferParams);
    float met = 1.0 - smoothstep(MetWithin, MetWithin * 3.0, past / (1.0 + 0.1 * far));
    return half4(SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, at, 0).rgb, saturate(min(edge.x, edge.y) * 10.0) * met);
}

bool ScreenFlipped(float3 from, float2 screen)
{
    float2 own = ComputeNormalizedDeviceCoordinates(from, GetWorldToHClipMatrix());
    return abs(own.y - screen.y) > abs(1.0 - own.y - screen.y);
}

half4 SkyOnScreen(float3 from, float3 ray, float2 screen, out float2 uv)
{
    uv = 0.0;
    bool flip = ScreenFlipped(from, screen);
    float3 far = _WorldSpaceCameraPos + ray * 50000.0;
    if (LinearEyeDepth(far, GetWorldToViewMatrix()) < 1.0) return 0.0;
    uv = ComputeNormalizedDeviceCoordinates(far, GetWorldToHClipMatrix());
    if (flip) uv.y = 1.0 - uv.y;
    float2 edge = min(uv, 1.0 - uv);
    float inside = saturate(min(edge.x, edge.y) * 12.0);
    if (inside <= 0.0) return 0.0;
    float raw = SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, uv, 0).r;
#if UNITY_REVERSED_Z
    bool open = raw <= 1e-6;
#else
    bool open = raw >= 1.0 - 1e-6;
#endif
    if (!open) return 0.0;
    return half4(SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, uv, 0).rgb, inside);
}

half3 WithoutStars(float2 uv, half3 here, float aside)
{
    float2 step = float2(aside * _ScreenSize.z, 0.0);
    half3 round = max(SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, uv + step, 0).rgb, SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, uv - step, 0).rgb);
    return min(here, round);
}

half3 StarOnScreen(float3 way, bool flip, float aside)
{
    float3 far = _WorldSpaceCameraPos + way * 50000.0;
    if (LinearEyeDepth(far, GetWorldToViewMatrix()) < 1.0) return 0.0;
    float2 uv = ComputeNormalizedDeviceCoordinates(far, GetWorldToHClipMatrix());
    if (flip) uv.y = 1.0 - uv.y;
    if (any(uv < 0.0) || any(uv > 1.0)) return 0.0;
    float raw = SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, uv, 0).r;
#if UNITY_REVERSED_Z
    if (raw > 1e-6) return 0.0;
#else
    if (raw < 1.0 - 1e-6) return 0.0;
#endif
    half3 peak = SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, uv, 0).rgb;
    return max(peak - WithoutStars(uv, peak, aside), 0.0);
}

float PixelsAwaySquared(float3 off, float3 sx, float3 sy, float pixel)
{
    float ease = StarEase * pixel * pixel;
    float xx = dot(sx, sx) + ease, yy = dot(sy, sy) + ease, xy = dot(sx, sy);
    float rx = dot(sx, off), ry = dot(sy, off);
    float det = xx * yy - xy * xy;
    float a = (yy * rx - xy * ry) / det, b = (xx * ry - xy * rx) / det;
    float3 left = off - a * sx - b * sy;
    return a * a + b * b + dot(left, left) / (pixel * pixel);
}

half3 StarSpot(float3 star, float3 s, float3 sx, float3 sy, float pixel, float radius, bool flip)
{
    float glow = exp(-PixelsAwaySquared(star - s, sx, sy, pixel) / (radius * radius));
    if (glow < 0.01) return 0.0;
    return StarOnScreen(FromStars(star), flip, StarAside * radius) * glow;
}

#ifdef STARS_MANY
half3 StarsInCell(float3 s, float3 sx, float3 sy, float pixel, bool flip)
{
    float2 uv;
    float face;
    StarFace(s, uv, face);
    int2 near = StarsNear(uv, face);
    half3 seen = 0.0;
    [loop] for (int k = 0; k < near.y; k++)
    {
        float4 star = StarTexel(near.x + k * 2);
        seen += StarSpot(star.xyz, s, sx, sy, pixel, StarMirroredWide * StarWide(star.w, pixel) / pixel, flip);
    }
    [branch] if (_EveningStar.w > 0.0) seen += StarSpot(ToStars(_EveningStar.xyz), s, sx, sy, pixel, StarMirroredWide * StarWide(_EveningStar.w, pixel) / pixel, flip);
    return seen;
}
#endif

half3 StarsInWater(float3 ray, float3 rayDx, float3 rayDy, bool flip, float pixel)
{
    float3 s = ToStars(ray), sx = ToStars(rayDx), sy = ToStars(rayDy);
    float spread = sqrt(max(dot(sx, sx), dot(sy, sy))) / pixel;
    float kept = 1.0 - smoothstep(StarsKeptTo, StarsGoneAt, spread);
    if (kept <= 0.0) return 0.0;
#ifdef STARS_MANY
    return StarsInCell(s, sx, sy, pixel, flip) * kept;
#else
    float2 uv;
    float face;
    StarFace(s, uv, face);
    float size = max(StarSmallest, StarSkyWidth * pixel) / pixel;
    half3 seen = 0.0;
    float2 off;
    float3 h;
    if (StarInCell(uv, face, StarCellsCoarse, StarShareCoarse, off, h))
    {
        float3 star = StarOffFace(uv - off, face);
        float3 a = abs(star);
        seen += StarSpot(star, s, sx, sy, pixel, size * StarCoarseLarger * max(a.x, max(a.y, a.z)), flip);
    }
    if (StarInCell(uv, face, StarCellsFine, StarShareFine, off, h))
    {
        float3 star = StarOffFace(uv - off, face);
        float3 a = abs(star);
        seen += StarSpot(star, s, sx, sy, pixel, size * max(a.x, max(a.y, a.z)), flip);
    }
    seen += StarSpot(_PoleStar.xyz, s, sx, sy, pixel, size * StarFigureWidth, flip);
    seen += StarSpot(_StarPointer0.xyz, s, sx, sy, pixel, size * StarFigureWidth, flip);
    seen += StarSpot(_StarPointer1.xyz, s, sx, sy, pixel, size * StarFigureWidth, flip);
    seen += StarSpot(_StarPointer2.xyz, s, sx, sy, pixel, size * StarFigureWidth, flip);
    return seen * kept;
#endif
}

half3 SeenThrough(half3 color, float2 screen, float here, float3 v, half3 n, Light light, float shade, half3 absorbed, float rain,
    float squeeze, float stirred, float deep, half3 soft, out float along)
{
    float behind = LinearEyeDepth(SampleSceneDepth(screen), _ZBufferParams);
    float facing = max(dot(-v, -UNITY_MATRIX_V[2].xyz), 0.2), down = sqrt(1.0 - (1.0 - v.y * v.y) / 1.78);
    float2 bent = screen + n.xz * 0.04 * saturate((behind - here) * 0.5);
    [branch] if (_BeachLook.x > 0.0) bent = screen + ShallowBend(n, soft, here, max(0.0, behind - here) / facing * down);
    float bentBehind = LinearEyeDepth(SampleSceneDepth(bent), _ZBufferParams);
    if (bentBehind > here) behind = bentBehind;
    else bent = screen;
    along = max(0.0, behind - here) / facing;
    float water = along + along * down / max(light.direction.y, 0.2);
    half3 through = exp(-absorbed * water) * (1.0 - 0.75 * rain);
    float under = along * down;
    [branch] if (_BeachLook.x > 0.0)
    {
        half3 lit = SampleSH(half3(0, 1, 0)) * sqrt(shade) + light.color * (light.shadowAttenuation * shade * max(light.direction.y, 0.0));
        return ShallowSeen(color, SampleSceneColor(bent), under, water, lit, absorbed, rain, stirred, min(along * abs(v.y), deep) / down);
    }
    float gathered = saturate(1.0 + squeeze * 2.2 * saturate(under / 0.7) * exp(-under / 5.0)) ;
    half3 bed = SampleSceneColor(bent) * lerp(1.0, gathered * gathered * 1.15, saturate(light.shadowAttenuation * shade) * 0.8);
    return lerp(color, bed, through);
}

static const float SheetStrays = 0.15, SheetGrazes = 0.05;

float SheetDeep(float along, float up, float stands)
{
    return max(along * saturate(up), (stands - SheetStrays) * (1.0 - smoothstep(0.0, SheetGrazes, up)));
}

float SeaEndsAtAStream(float4 bed)
{
    return saturate(1.5 + bed.z / 5e4);
}

half3 OnScreenAt(float2 at)
{
    return SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, at, 0).rgb;
}

half3 WetEdge(float2 screen, half3 drawn, float wetShown, float nearWater)
{
    if (nearWater <= 0.0 || wetShown >= 1.0) return drawn;
    return lerp(SampleSceneColor(screen), drawn, wetShown);
}

#endif
