using System.Collections.Generic;
using UnityEngine;

// The home village's own ground as the island's ground takes it (C149), in the island's frame: a map of four bytes a texel (how trodden, how worn bare, how damp at a foot, how shaded and wet under a drip line) that the land's shader reads over its own look; its ways and the trodden ground at its doors and seats as worn paths and trodden areas for the path kit (paths, in the world's frame, handed on by IslandPlan.WornPaths); the ground the grass keeps off (bare: where it is trodden); and the small plants tucked at the homes' feet (their kind 0 a fern, 1 a bush, 2 a flowering bush, 3 a screwpine), which the island's plants lay with their own. Filled by whoever lays the village (IslandPlan.VillageGroundOf); none, and the village's round is kept bare as before.
public sealed class VillageGroundMap
{
    public Vector2 corner;
    public float texel;
    public int width, height;
    public byte[] rgba;
    public Vector4 crown;
    public KeptGround bare;
    public TroddenMap trodden;
    public System.Func<System.Func<Vector2, float>, TroddenBits> loose;
    public readonly List<WornPath> paths = new();
    public readonly List<(Vector2 local, float size, float turn, int kind)> plants = new();

    public Vector4 Rect => new(corner.x, corner.y, 1f / (texel * width), 1f / (texel * height));

    public float TroddenAt(Vector2 at)
    {
        int i = Mathf.FloorToInt((at.x - corner.x) / texel), j = Mathf.FloorToInt((at.y - corner.y) / texel);
        return i < 0 || j < 0 || i >= width || j >= height ? 0f : rgba[(j * width + i) * 4] / 255f;
    }

    public bool Any(Vector2 lo, Vector2 hi)
    {
        int i0 = Mathf.Max(0, Mathf.FloorToInt((lo.x - corner.x) / texel) - 1), i1 = Mathf.Min(width - 1, Mathf.FloorToInt((hi.x - corner.x) / texel) + 1);
        int j0 = Mathf.Max(0, Mathf.FloorToInt((lo.y - corner.y) / texel) - 1), j1 = Mathf.Min(height - 1, Mathf.FloorToInt((hi.y - corner.y) / texel) + 1);
        for (int j = j0; j <= j1; j++)
            for (int k = (j * width + i0) * 4; k < (j * width + i1 + 1) * 4; k++)
                if (rgba[k] > 0) return true;
        return false;
    }

    public static KeptGround Trodden(Vector2 corner, float texel, int width, int height, byte[] rgba)
    {
        var lo = corner + Vector2.one * (texel * 2.5f);
        var kept = new KeptGround(lo, lo + new Vector2(width - 4, height - 4) * texel, texel);
        for (int j = 0; j < Mathf.Min(height, kept.deep); j++)
            for (int i = 0; i < Mathf.Min(width, kept.wide); i++)
                kept.cells[j * kept.wide + i] = rgba[(j * width + i) * 4];
        return kept;
    }
}
