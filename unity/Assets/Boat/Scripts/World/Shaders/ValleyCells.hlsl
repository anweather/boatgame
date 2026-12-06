// The valley isle's cells as the ground and its grass draw them (I26b, ValleyChemShown, ValleyCellLook): a texture of
// the isle's 1728 x 1728 cells (r burning, g wet, b scorched, a smoke) set for the whole game by GroundCells with its place in the world
// (_ValleyCellsRect: the isle's west and north edges, then one over its width and minus one over its height in metres;
// none while its z is 0), read at a point a little warped so a cell's square edge is ragged. Burning ground glows and
// flickers, scorched ground is charred black with grey ash, wet ground darker and, where water stands, dark and glossy;
// the grass is gone where the ground burnt and darker where it is wet. Nothing changes where every channel is 0.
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

half4 ValleyCellsAt(float2 xz)
{
    half4 cells = half4(0, 0, 0, 0);
    [branch] if (_ValleyCellsRect.z != 0.0)
    {
        float2 warp = float2(ValleyCellsNoise(xz * 0.7), ValleyCellsNoise(xz * 0.7 + 17.3)) - 0.5;
        float2 uv = (xz + warp * 1.1 - _ValleyCellsRect.xy) * _ValleyCellsRect.zw;
        [branch] if (all(uv >= 0.0) && all(uv <= 1.0)) cells = SAMPLE_TEXTURE2D_LOD(_ValleyCells, sampler_LinearClamp, uv, 0);
    }
    return cells;
}

struct ValleyGround
{
    half3 color;
    half3 glow;
    float sheen;
};

ValleyGround ValleyCellsOnGround(half4 cells, half3 color, float2 xz, float time)
{
    ValleyGround g;
    float ashen = smoothstep(0.45, 0.8, ValleyCellsNoise(xz * 0.22)) * cells.b;
    half3 charred = lerp(half3(0.03, 0.026, 0.022), half3(0.16, 0.155, 0.15), ashen) * (0.85 + 0.3 * ValleyCellsNoise(xz * 4.1));
    float scorched = smoothstep(0.05, 0.55, max(cells.b, cells.r * 0.8));
    color = lerp(color, charred, scorched);
    float damp = saturate(cells.g * 2.0), standing = smoothstep(0.5, 0.75, cells.g);
    color *= lerp(1.0, 0.5, damp);
    color = lerp(color, color * 0.4, standing);
    float flicker = ValleyCellsNoise(xz * 0.9 + float2(time * 1.7, time * 1.1)) * ValleyCellsNoise(xz * 2.3 - time * 2.9);
    g.color = color;
    g.glow = half3(1.0, 0.36, 0.07) * (cells.r * (0.35 + 2.4 * flicker) * 2.2);
    g.sheen = damp * 0.25 + standing * 1.2;
    return g;
}

#endif
