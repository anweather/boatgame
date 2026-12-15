// The valley isle's cells as the ground and its grass draw them (I26b, ValleyChemShown, ValleyCellLook): a texture of
// the isle's 1728 x 1728 cells (r burning, g wet, b scorched, a smoke) set for the whole game by GroundCells with its place in the world
// (_ValleyCellsRect: the isle's west and north edges, then one over its width and minus one over its height in metres;
// none while its z is 0), read at a point warped at three scales and softened over four taps, so no cell's square shows
// (X31). Burning ground glows and flickers; burnt ground is a ragged patch of char, dark brown-black under a drift of grey
// ash with singed tufts left standing near its edge, its colour from the ground's own noise, not each cell's, its finest grain let go where a pixel is wider than it; wet ground
// darker and, where water stands, dark and glossy; the grass is gone where the ground burnt and darker where it is wet.
// Nothing changes where every channel is 0.
#ifndef BOAT_VALLEY_CELLS
#define BOAT_VALLEY_CELLS

TEXTURE2D(_ValleyCells);
float4 _ValleyCellsRect;

float ValleyCellsHash(float2 p)
{
    p = frac(p * float2(0.1031, 0.1030));
    p += dot(p, p.yx + 33.33);
    return frac((p.x + p.y) * p.y);
}

float ValleyCellsNoise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(ValleyCellsHash(i), ValleyCellsHash(i + float2(1, 0)), u.x), lerp(ValleyCellsHash(i + float2(0, 1)), ValleyCellsHash(i + float2(1, 1)), u.x), u.y);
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

struct ValleyGround
{
    half3 color;
    half3 glow;
    float sheen;
};

ValleyGround ValleyCellsOnGround(half4 cells, half3 color, float2 xz, float time, float pixel)
{
    ValleyGround g;
    float ragged = ValleyCellsRagged(xz);
    float burnt = max(cells.b, cells.r * 0.8);
    float scorched = smoothstep(0.3, 0.55, burnt + (ragged - 0.5) * 0.45);
    float fine = 1.0 - smoothstep(0.03, 0.12, pixel);
    float middling = 1.0 - smoothstep(0.1, 0.35, pixel);
    float tufts = smoothstep(0.62, 0.8, lerp(0.5, ValleyCellsNoise(xz * 3.1 + 11.0), middling)) * (1.0 - smoothstep(0.55, 0.9, burnt));
    float ash = smoothstep(0.5, 0.9, ValleyCellsNoise(xz * 0.45) * 0.6 + ValleyCellsNoise(xz * 2.6) * 0.4);
    half3 char = lerp(half3(0.022, 0.018, 0.015), half3(0.06, 0.047, 0.035), lerp(0.5, ValleyCellsNoise(xz * 6.3), fine));
    half3 ashen = lerp(half3(0.12, 0.118, 0.112), half3(0.24, 0.232, 0.22), lerp(0.5, ValleyCellsNoise(xz * 9.1), fine));
    half3 charred = lerp(char, ashen, ash * smoothstep(0.3, 0.7, cells.b) * 0.55);
    charred = lerp(charred, half3(0.2, 0.15, 0.08), tufts * 0.7);
    float singe = smoothstep(0.1, 0.35, burnt + (ragged - 0.5) * 0.3) * (1.0 - scorched);
    color = lerp(color, color * half3(0.55, 0.45, 0.32), singe);
    color = lerp(color, charred, scorched);
    float damp = saturate(cells.g * 2.0), standing = smoothstep(0.5, 0.75, cells.g);
    color *= lerp(1.0, 0.5, damp);
    color = lerp(color, color * 0.4, standing);
    float flicker = ValleyCellsNoise(xz * 0.9 + float2(time * 1.7, time * 1.1)) * ValleyCellsNoise(xz * 2.3 - time * 2.9);
    float embers = smoothstep(0.5, 0.9, ValleyCellsNoise(xz * 1.6 + time * 0.25) * 0.7 + ValleyCellsNoise(xz * 4.3 - time * 0.4) * 0.3);
    g.color = color;
    g.glow = half3(1.0, 0.36, 0.07) * (cells.r * (0.35 + 1.4 * flicker + 0.9 * embers) * 2.0);
    g.sheen = damp * 0.25 + standing * 1.2;
    return g;
}

#endif
