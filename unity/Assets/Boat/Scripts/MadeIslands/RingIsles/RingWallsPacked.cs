using UnityEngine;

// The rim of the ring with one gap as the sea's shader is told it (brief 440, Sea/Shaders/SeaWalls.hlsl, the same numbers a cut's walls are told in): the island's middle, the lagoon's radius and the shore's, the rim's height at 384 bearings and its stone, so that the lagoon mirrors the very teeth that stand round it; and how much the wind that is left inside ruffles it. A count below nothing says it is round.
public sealed class RingWallsPacked
{
    public const float Near = 2600f, GlassTo = 0.6f, RuffledFrom = 2.4f;

    public readonly Vector4 by, high, rock;
    public readonly Vector4[] line = new Vector4[CutWallsPacked.Most];

    public RingWallsPacked(RingIsle isle, float windInside)
    {
        const int many = CutWallsPacked.Most * 4;
        float shore = 0f;
        for (int k = 0; k < many; k++) shore += isle.ShoreAt(k * 360f / many) / many;
        float Rim(int k) => isle.RimAt(k * 360f / many);
        for (int k = 0; k < line.Length; k++) line[k] = new Vector4(Rim(4 * k), Rim(4 * k + 1), Rim(4 * k + 2), Rim(4 * k + 3));
        by = new Vector4(isle.lagoon, shore, -1f, 0f);
        high = new Vector4(RingIsle.Dip, isle.peak, 0f, Mathf.Clamp01((windInside - GlassTo) / (RuffledFrom - GlassTo)));
        rock = new Vector4(isle.tint.r, isle.tint.g, isle.tint.b, 1f);
    }

    public Vector4 At(Vector2 centre) => new(centre.x, centre.y, 0f, 1f);
}
