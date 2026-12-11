using System.Collections.Generic;
using UnityEngine;

// The home village's own ground as the island's ground takes it (C149), in the island's frame: a map of four bytes a texel (how trodden, how worn bare, how damp at a foot, how shaded and wet under a drip line) and one of its ways (how far the nearest way's middle is, its wear and its half width there, over WayReach) that the land's shader reads over its own look; the ground the plants and the rocks keep off (where it is trodden) and the grass keeps off (grassOff: trodden but for the ways, which the grass's shader edges from the ways' map); and the small plants tucked at the homes' feet (their kind 0 a fern, 1 a bush, 2 a flowering bush, 3 a screwpine), which the island's plants lay with their own. Filled by whoever lays the village (IslandPlan.VillageGroundOf); none, and the village's round is kept bare as before.
public sealed class VillageGroundMap
{
    public Vector2 corner;
    public float texel;
    public int width, height;
    public byte[] rgba, ways;
    public KeptGround bare, grassOff;
    public readonly List<(Vector2 local, float size, float turn, int kind)> plants = new();

    public const float WayReach = 2f;

    public Vector4 Rect => new(corner.x, corner.y, 1f / (texel * width), 1f / (texel * height));

    public static KeptGround Trodden(Vector2 corner, float texel, int width, int height, byte[] rgba, int stride = 4)
    {
        var lo = corner + Vector2.one * (texel * 2.5f);
        var kept = new KeptGround(lo, lo + new Vector2(width - 4, height - 4) * texel, texel);
        for (int j = 0; j < Mathf.Min(height, kept.deep); j++)
            for (int i = 0; i < Mathf.Min(width, kept.wide); i++)
                kept.cells[j * kept.wide + i] = rgba[(j * width + i) * stride];
        return kept;
    }
}
