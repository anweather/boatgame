// The sheet at the line with -under-clear (UnderwaterClear.cs, drawn by Waterline.shader while the water cuts the view and while drops run after): below the line what is
// under water a little larger and nearer, read again from the screen's picture of what is solid; the line itself, a bright thread over a dark one, where the water climbs
// the glass; on the air's side, where the sea is drawn a little over or under the line and leaves a gap, the bed
// seen through the water (UnderSkin); and the film that runs off and the drops that run down, each showing the view upside down.
#ifndef BOAT_UNDER_LINE
#define BOAT_UNDER_LINE

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

float4 _UnderLineLook;

static const float ThreadBright = 0.0009, ThreadDark = 0.006, FilmFor = 0.45, SkinHigh = 0.02, SkinOverTheBed = 0.06, ShowsOverTheSea = 0.3;

float2 UnderScreenAt(float3 far, float3 own, float2 screen)
{
    float2 there = ComputeNormalizedDeviceCoordinates(own, GetWorldToHClipMatrix()), at = ComputeNormalizedDeviceCoordinates(far, GetWorldToHClipMatrix());
    if (abs(there.y - screen.y) > abs(1.0 - there.y - screen.y)) at.y = 1.0 - at.y;
    return at;
}

float3 UnderNearer(float2 view, float3 right, float3 up, float3 ahead)
{
    const float step_ = 0.3;
    float middle = UnderLineOver(ahead);
    float2 rise = (float2(UnderLineOver(ahead + right * step_), UnderLineOver(ahead + up * step_)) - middle) / step_;
    float2 fixed_ = middle > 0.0 ? 0.0 : -middle * rise / max(dot(rise, rise), 1e-6);
    float2 at = fixed_ + (view - fixed_) / (1.0 + _UnderLineLook.y);
    return ahead + right * at.x + up * at.y;
}

float3 UnderDropHash(float2 cell)
{
    float3 q = frac(float3(cell.xyx) * float3(0.1031, 0.1030, 0.0973));
    q += dot(q, q.yzx + 33.33);
    return frac((q.xxy + q.yzz) * q.zyx);
}

float3 UnderDrop(float2 uv, float size, float aspect, float since, float salt)
{
    float2 at = float2(uv.x * aspect, uv.y) / size;
    float lane = floor(at.x);
    float3 own = UnderDropHash(float2(lane, salt));
    at.y += since * (0.4 + 5.0 * own.x * own.x) + 0.12 * sin(since * 7.0 + own.y * 20.0) + own.y * 7.0;
    float2 cell = float2(lane, floor(at.y));
    float3 roll = UnderDropHash(cell + salt * 7.0);
    float big = lerp(0.05, 0.3, roll.x * roll.x) * step(roll.y, 0.3);
    float2 off = frac(at) - 0.5 - (roll.zx - 0.5) * float2(0.4, 0.3);
    float turn = atan2(off.y, off.x), edge = big * (1.0 + 0.1 * sin(turn * 2.0 + roll.z * 6.0) + 0.06 * sin(turn * 3.0 + roll.x * 9.0));
    off.y *= off.y > 0.0 ? 0.8 : 1.0;
    float away = length(off), drop = smoothstep(edge, edge * 0.82, away) * step(0.01, big);
    float trail = smoothstep(big * 0.4, 0.0, abs(off.x + 0.02 * sin(off.y * 30.0))) * smoothstep(0.0, big, off.y) * smoothstep(0.5, 0.1, off.y) * 0.22 * own.x * step(0.01, big);
    return float3(off / max(big, 1e-3) * drop, max(drop, trail));
}

float3 UnderSolidAt(float2 at, float3 dir)
{
    float ahead = LinearEyeDepth(SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, at, 0).r, _ZBufferParams);
    return _WorldSpaceCameraPos + dir * (ahead / max(-mul((float3x3)UNITY_MATRIX_V, dir).z, 1e-3));
}

half3 UnderOverTheSea(half3 color, float2 at, float3 dir)
{
    float3 p = UnderSolidAt(at, dir);
    return p.y > _SeaLevel + ShowsOverTheSea ? UnderSeen(color, p) : color;
}

half3 UnderBeyond(float2 at, float3 dir)
{
    float2 texel = _ScreenSize.zw * 0.5;
    float2 snapped = (floor(at * _ScreenSize.xy) + 0.5) * _ScreenSize.zw;
#if UNITY_REVERSED_Z
    #define UNDER_SOLID(uv) (SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, uv, 0).r > 1e-6)
#else
    #define UNDER_SOLID(uv) (SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, uv, 0).r < 1.0 - 1e-6)
#endif
    bool all_ = UNDER_SOLID(at + texel) && UNDER_SOLID(at - texel) && UNDER_SOLID(at + float2(texel.x, -texel.y)) && UNDER_SOLID(at + float2(-texel.x, texel.y));
    [branch] if (all_) return UnderOverTheSea(SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, at, 0).rgb, at, dir);
    [branch] if (UNDER_SOLID(snapped)) return UnderOverTheSea(SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_PointClamp, snapped, 0).rgb, snapped, dir);
    return UnderOpen(dir);
}

half4 UnderSkin(float3 world, float2 screen)
{
    float3 toward = world - _WorldSpaceCameraPos, dir = normalize(toward), solid = UnderSolidAt(screen, dir);
    float over = UnderLineOver(toward), high = solid.y < _SeaLevel ? SkinOverTheBed : SkinHigh;
    float cover = over <= 0.0 && solid.y < _SeaLevel + ShowsOverTheSea ? smoothstep(-high * 1.6, -high, over) * smoothstep(0.004, -0.004, dir.y) : 0.0;
    if (cover <= 0.0) discard;
    if (!UNDER_SOLID(screen)) return half4(UnderOpen(dir), cover);
    return half4(UnderSeen(SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_PointClamp, screen, 0).rgb, solid), cover);
}

half4 UnderSheet(float3 world, float2 uv, float2 screen)
{
    float3 toward = world - _WorldSpaceCameraPos, right = UNITY_MATRIX_V[0].xyz, up = UNITY_MATRIX_V[1].xyz, ahead = -UNITY_MATRIX_V[2].xyz;
    float2 view = float2(dot(toward, right), dot(toward, up)) / dot(toward, ahead);
    bool cut = _SeaUnder > 1.5;
    float over = cut ? UnderLineOver(toward) : (_SeaUnder > 0.5 ? 1.0 : -1.0), pixel = cut ? max(fwidth(over), 1e-5) : 1e-5;
    half3 color = 0.0;
    float cover = 0.0;
    [branch] if (cut && over > 0.0)
    {
        float3 nearer = UnderNearer(view, right, up, ahead), dir = normalize(nearer);
        float2 at = UnderScreenAt(_WorldSpaceCameraPos + nearer * 4.0, world, screen);
        color = UnderBeyond(at, dir);
        cover = smoothstep(0.07, 0.004, dir.y);
    }
    half3 day = UnderDayLight(GetMainLight());
    [branch] if (over <= 0.0 && _UnderLineLook.x > 0.0)
    {
        float since = _UnderLineLook.z, left = _UnderLineLook.x;
        float3 a = UnderDrop(uv, 0.16, _UnderLineLook.w, since, 3.0), b = UnderDrop(uv + 0.37, 0.075, _UnderLineLook.w, since * 0.7, 11.0);
        float3 drop = a.z > b.z ? a : b;
        float film = saturate(1.0 - since / FilmFor), wavy = sin(uv.x * 21.0 + sin(uv.y * 9.0 + since * 14.0) * 1.7) * 0.5 + sin(uv.x * 47.0 - uv.y * 6.0) * 0.3;
        float hangs = smoothstep(0.3, -0.2, uv.y - (1.0 - since / FilmFor) * 1.3 + 0.2 + wavy * 0.12) * film;
        float2 bend = drop.z > hangs ? drop.xy * 0.55 : float2(wavy * 0.05, 0.02);
        float3 seen = ahead + right * (view.x * 0.7 - bend.x) + up * (view.y * 0.7 - bend.y);
        float2 at = saturate(UnderScreenAt(_WorldSpaceCameraPos + seen * 4.0, world, screen));
        seen = normalize(seen);
        half3 sky = GlossyEnvironmentReflection(float3(seen.x, abs(seen.y) + 0.02, seen.z), world, 0.4, 1.0, screen);
        half3 beyond = SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, at, 0).rgb;
        half3 run = lerp(day * half3(0.03, 0.12, 0.17) + sky * 0.2, beyond, smoothstep(-0.05, 0.03, seen.y));
        float rim = dot(drop.xy, drop.xy);
        run *= lerp(1.0, 0.55, smoothstep(0.4, 1.0, rim) * step(hangs, drop.z));
        run += day * 0.5 * smoothstep(0.05, 0.0, length(drop.xy - float2(-0.35, 0.4)) - 0.08) * step(0.5, drop.z);
        float ropes = 0.25 + 0.75 * saturate(0.5 + wavy);
        float wet = saturate(max(drop.z * saturate(left * 1.6) * 0.92, hangs * ropes * 0.45));
        cover = wet + cover * (1.0 - wet);
        color = lerp(color, run, wet / max(cover, 1e-3));
    }
    [branch] if (cut)
    {
        float bright = smoothstep(-ThreadBright - pixel, -ThreadBright, over) * smoothstep(pixel, 0.0, over);
        float dark = smoothstep(-pixel, pixel, over) * smoothstep(ThreadDark + pixel, 0.0, over);
        color = lerp(color, color * 0.35 + day * half3(0.004, 0.02, 0.035), dark * 0.8);
        cover = max(cover, dark * 0.75);
        color = lerp(color, day * half3(0.62, 0.74, 0.8), bright);
        cover = max(cover, bright * 0.85);
    }
    return half4(color, cover);
}

#endif
