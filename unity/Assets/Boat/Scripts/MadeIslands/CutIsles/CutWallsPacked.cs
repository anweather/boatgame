using UnityEngine;

// The walls of an island cut in two as the sea's shader is told them (brief 421, Sea/Shaders/SeaWalls.hlsl): the island's middle and the cut's way, the cut's middle and its half-width to either hand at the water every few metres, how far the layers dip, how high the walls stand and their stone's colour. The shader leans them out by the island's own numbers (CutWallsPackedTests holds the two together).
public sealed class CutWallsPacked
{
    public const int Most = 96;
    public const float Near = 2600f;

    public readonly Vector4 by, high, rock;
    public readonly Vector4[] line = new Vector4[Most];
    readonly CutIsle isle;

    public CutWallsPacked(CutIsle isle)
    {
        this.isle = isle;
        float from = -isle.longHalf * 1.1f, step = 2.2f * isle.longHalf / (Most - 1);
        for (int k = 0; k < Most; k++)
        {
            float v = from + step * k, mid = isle.Mid(v);
            line[k] = new Vector4(mid, isle.HalfWide(mid + 1f, v, 0.5f), isle.HalfWide(mid - 1f, v, 0.5f), 0f);
        }
        by = new Vector4(from, step, Most, isle.longHalf);
        high = new Vector4(CutIsle.Dip, isle.high, 0f, 0f);
        rock = new Vector4(isle.tint.r, isle.tint.g, isle.tint.b, 1f);
    }

    public Vector4 At(Vector2 centre) => new(centre.x, centre.y, isle.along.x, isle.along.y);
}
