// The valley isle's cells as the ground and its grass draw them (I26b, ValleyChemShown, ValleyCellLook): a texture of
// the isle's 1728 x 1728 cells (r burning, g wet, b scorched, a smoke) set for the whole game by GroundCells with its place in the world
// (_ValleyCellsRect: the isle's west and north edges, then one over its width and minus one over its height in metres;
// none while its z is 0), read at a point warped at three scales and softened over four taps, so no cell's square shows
// (X31). Burning ground glows and flickers (on the effects' clock passed in, X49: each noise tiling along time over its loop); burnt ground is a ragged patch of char, black and stubbled where the fire has
// just been and paling to grey ash in broad soft drifts as it ages over a minute (its scorch from FreshAsh up, X44), with clumps of singed
// tufts left standing in it and embers glowing in the smoking char behind the front (X32); farther back mottled grey and black with bare earth
// and streaks the fire spared along the wind (_ValleyCellsWind, X33); its colour from the ground's own noise, not each cell's, its finest grain let go where a pixel is wider than it; wet ground
// darker and, where water stands, dark and glossy; the grass is gone where the ground burnt and darker where it is wet.
// Nothing changes where every channel is 0.
#ifndef BOAT_VALLEY_CELLS
#define BOAT_VALLEY_CELLS

#include "../../World/Shaders/EffectClock.hlsl"

TEXTURE2D(_ValleyCells);
float4 _ValleyCellsRect;
float4 _ValleyCellsWind;

float ValleyCellsHash(float2 p)
{
    p = frac(p * float2(0.1031, 0.1030));
    p += dot(p, p.yx + 33.33);
    return frac((p.x + p.y) * p.y);
}

float ValleyCellsNoise(float2 p, float2 cells)
{
    float2 i = floor(p), f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(ValleyCellsHash(EffectTile(i, cells)), ValleyCellsHash(EffectTile(i + float2(1, 0), cells)), u.x), lerp(ValleyCellsHash(EffectTile(i + float2(0, 1), cells)), ValleyCellsHash(EffectTile(i + float2(1, 1), cells)), u.x), u.y);
}

float ValleyCellsNoise(float2 p)
{
    return ValleyCellsNoise(p, float2(0.0, 0.0));
}

float ValleyCellsMoving(float2 at, float time, float2 rate)
{
    return ValleyCellsNoise(at + time * EffectRate(rate), EffectCells(rate));
}

float ValleyCellsRagged(float2 xz)
{
    return ValleyCellsNoise(xz * 0.35) * 0.5 + ValleyCellsNoise(xz * 1.3 + 7.1) * 0.3 + ValleyCellsNoise(xz * 4.7 - 3.3) * 0.2;
}

half4 ValleyCellsAt(float2 xz)
{
    half4 cells = half4(0, 0, 0, 0);
    [branch] if (_ValleyCellsRect.z != 0.0)
    {
        float2 warp = (float2(ValleyCellsNoise(xz * 0.085 + 5.3), ValleyCellsNoise(xz * 0.085 + 31.7)) - 0.5) * 7.0
                    + (float2(ValleyCellsNoise(xz * 0.31), ValleyCellsNoise(xz * 0.31 + 17.3)) - 0.5) * 2.2
                    + (float2(ValleyCellsNoise(xz * 1.7 + 4.1), ValleyCellsNoise(xz * 1.7 - 9.2)) - 0.5) * 0.7;
        float2 uv = (xz + warp - _ValleyCellsRect.xy) * _ValleyCellsRect.zw;
        [branch] if (all(uv >= 0.0) && all(uv <= 1.0))
        {
            float2 tap = abs(_ValleyCellsRect.zw) * 1.2;
            cells = SAMPLE_TEXTURE2D_LOD(_ValleyCells, sampler_LinearClamp, uv + float2(tap.x, tap.y * 0.4), 0)
                  + SAMPLE_TEXTURE2D_LOD(_ValleyCells, sampler_LinearClamp, uv - float2(tap.x, tap.y * 0.4), 0)
                  + SAMPLE_TEXTURE2D_LOD(_ValleyCells, sampler_LinearClamp, uv + float2(-tap.x * 0.4, tap.y), 0)
                  + SAMPLE_TEXTURE2D_LOD(_ValleyCells, sampler_LinearClamp, uv + float2(tap.x * 0.4, -tap.y), 0);
            cells *= 0.25;
        }
    }
    return cells;
}

float ValleyCellsFireNear(float2 xz)
{
    float near = 0.0;
    [branch] if (_ValleyCellsRect.z != 0.0)
    {
        float2 uv = (xz - _ValleyCellsRect.xy) * _ValleyCellsRect.zw;
        float2 m = _ValleyCellsRect.zw;
        [unroll] for (int k = 0; k < 8; k++)
        {
            float a = k * 0.785398 + 0.39;
            float reach = (k & 1) ? 4.5 : 1.8;
            near += SAMPLE_TEXTURE2D_LOD(_ValleyCells, sampler_LinearClamp, uv + float2(cos(a), sin(a)) * reach * m, 0).r * ((k & 1) ? 0.5 : 1.0);
        }
    }
    return saturate(near * 0.4);
}

struct ValleyGround
{
    half3 color;
    half3 glow;
    float sheen;
};

static const float FreshAsh = 200.0 / 255.0, LineFrom = 0.06, LineBy = 0.12, RimBright = 1.25, RimPixels = 3.0;

float ValleyCellsLead(half4 cells)
{
    return cells.r * (1.0 - smoothstep(0.05, 0.4, cells.b));
}

ValleyGround ValleyCellsOnGround(half4 cells, half3 color, float2 xz, float time, float pixel, float leadStep)
{
    ValleyGround g;
    float ragged = ValleyCellsRagged(xz);
    float burnt = max(cells.b, cells.r * 0.8);
    float scorched = smoothstep(0.3, 0.55, burnt + (ragged - 0.5) * 0.45);
    float fine = 1.0 - smoothstep(0.03, 0.12, pixel);
    float middling = 1.0 - smoothstep(0.1, 0.35, pixel);
    float front = saturate(cells.a * 2.5 + cells.r * 3.0);
    float broad = ValleyCellsNoise(xz * 0.05 + 3.7) * 0.6 + ValleyCellsNoise(xz * 0.19 + 8.1) * 0.4;
    float drifts = broad * 0.85 + ValleyCellsNoise(xz * 0.8 + 21.0) * 0.15;
    float mottle = ValleyCellsNoise(xz * 0.33 + 2.0) * 0.65 + ValleyCellsNoise(xz * 1.2 - 7.0) * 0.35;
    float behind = (1.0 - front) * smoothstep(0.5, 0.75, cells.b);
    float aged = saturate((cells.b - FreshAsh) / (1.0 - FreshAsh));
    float ashy = behind * smoothstep(0.42, 0.85, mottle * 0.65 + drifts * 0.35 + (aged - 0.5) * 0.8) * lerp(0.12, 0.85, aged);
    float earth = 0.4 * behind * smoothstep(0.68, 0.86, ValleyCellsNoise(xz * 0.27 + 40.0) * 0.65 + ValleyCellsNoise(xz * 1.3 + 3.0) * 0.35);
    float2 wind = dot(_ValleyCellsWind.xy, _ValleyCellsWind.xy) > 0.01 ? normalize(_ValleyCellsWind.xy) : float2(0.97, 0.26);
    float2 along = float2(dot(xz, wind), dot(xz, float2(-wind.y, wind.x)));
    float streak = ValleyCellsNoise(along * float2(0.025, 0.09) + 13.0) * 0.75 + ValleyCellsNoise(along * float2(0.08, 0.4) - 5.0) * 0.25;
    float spared = behind * smoothstep(0.72, 0.8, streak) * 0.85;
    float2 slant = float2(xz.x * 0.97 + xz.y * 0.26, xz.y * 0.97 - xz.x * 0.26);
    float stubble = lerp(0.5, ValleyCellsNoise(slant * float2(9.0, 2.2)) * 0.6 + ValleyCellsNoise(xz * 23.0) * 0.4, fine);
    float clumps = ValleyCellsNoise(xz * 2.1 + 11.0) * 0.7 + ValleyCellsNoise(xz * 6.7 - 4.0) * 0.3;
    float tufts = smoothstep(0.7, 0.82, lerp(0.5, clumps, middling)) * (1.0 - 0.6 * smoothstep(0.6, 0.95, burnt)) * (1.0 - ashy);
    half3 charry = lerp(half3(0.02, 0.017, 0.015), half3(0.065, 0.054, 0.044), stubble) * lerp(0.85, 1.25, broad);
    half3 ashen = lerp(half3(0.085, 0.082, 0.078), half3(0.165, 0.16, 0.152), stubble);
    float flecks = behind * smoothstep(0.72, 0.82, lerp(0.5, ValleyCellsNoise(xz * 5.3 + 3.3), middling)) * 0.5;
    half3 charred = lerp(charry, ashen, saturate(ashy + flecks));
    charred = lerp(charred, lerp(half3(0.2, 0.15, 0.1), half3(0.13, 0.095, 0.065), stubble), earth * 0.85);
    charred = lerp(charred, lerp(half3(0.3, 0.22, 0.1), half3(0.16, 0.11, 0.05), stubble), tufts * 0.85);
    float singe = smoothstep(0.1, 0.35, burnt + (ragged - 0.5) * 0.3) * (1.0 - scorched);
    color = lerp(color, color * half3(0.55, 0.45, 0.32), singe);
    color = lerp(color, charred, scorched * (1.0 - 0.85 * spared));
    color = lerp(color, color * half3(0.62, 0.52, 0.34), spared * scorched);
    float damp = saturate(cells.g * 2.0), standing = smoothstep(0.5, 0.75, cells.g);
    color *= lerp(1.0, 0.5, damp);
    color = lerp(color, color * 0.4, standing);
    float flicker = ValleyCellsMoving(xz * 0.9, time, float2(1.7, 1.1)) * ValleyCellsMoving(xz * 2.3, time, float2(-2.9, -2.9));
    float embers = smoothstep(0.5, 0.9, ValleyCellsMoving(xz * 1.6, time, float2(0.25, 0.25)) * 0.7 + ValleyCellsMoving(xz * 4.3, time, float2(-0.4, -0.4)) * 0.3);
    g.color = color;
    float dying = saturate(cells.a * 2.5 - 0.5) * (1.0 - saturate(cells.r * 3.0)) * smoothstep(0.84, 0.95, ValleyCellsMoving(xz * 6.5, time, float2(0.08, 0.08)) * 0.7 + ValleyCellsMoving(xz * 17.0, time, float2(-0.3, -0.3)) * 0.3) * middling;
    float lead = ValleyCellsLead(cells);
    float far = smoothstep(LineFrom, LineBy, pixel);
    float rim = (1.0 - saturate(abs(lead - 0.3) / max(leadStep * RimPixels, 0.01))) * (1.0 - smoothstep(0.02, 0.15, cells.b));
    half3 nearGlow = half3(1.0, 0.32, 0.06) * lead * (0.25 + 0.55 * flicker + 0.3 * embers) * 0.7;
    half3 farGlow = half3(1.0, 0.2, 0.04) * (rim * (0.8 + 0.4 * flicker) * RimBright + lead * 0.4);
    g.glow = lerp(nearGlow, farGlow, far) + half3(1.0, 0.16, 0.03) * dying * 1.1;
    g.sheen = damp * 0.25 + standing * 1.2;
    return g;
}

#endif
