// The ground under a flying bird (#1673): an island's height at any place, read between the corners of small squares, each corner asked of the island's plan once, when a bird first comes over it, and kept; on a steep place the highest corner, or the plan's own height for a bird landing there.
using UnityEngine;

public sealed class GroundBelow
{
    const float Square = 4f, Steep = 1f;
    const int Tile = 32;

    public readonly IslandPlan island;
    readonly float west, south;
    readonly int tiles;
    readonly float[][] corners;

    public GroundBelow(IslandPlan island)
    {
        this.island = island;
        west = island.centre.x - island.half;
        south = island.centre.y - island.half;
        tiles = Mathf.CeilToInt(island.half * 2f / Square) / Tile + 1;
        corners = new float[tiles * tiles][];
    }

    public bool Under(float x, float z)
    {
        float wide = island.half * 2f;
        x -= west;
        z -= south;
        return x > 0f && z > 0f && x < wide && z < wide;
    }

    public float At(float x, float z, bool landing)
    {
        var asked = new Vector2(x, z);
        x = (x - west) / Square;
        z = (z - south) / Square;
        int i = (int)x, j = (int)z;
        float u = x - i, v = z - j, a = Corner(i, j), b = Corner(i + 1, j), c = Corner(i, j + 1), d = Corner(i + 1, j + 1);
        float highest = Mathf.Max(Mathf.Max(a, b), Mathf.Max(c, d));
        if (highest - Mathf.Min(Mathf.Min(a, b), Mathf.Min(c, d)) > Steep) return landing ? island.Height(asked) : highest;
        return Mathf.Lerp(Mathf.Lerp(a, b, u), Mathf.Lerp(c, d, u), v);
    }

    float Corner(int i, int j)
    {
        ref var tile = ref corners[j / Tile * tiles + i / Tile];
        if (tile == null)
        {
            tile = new float[Tile * Tile];
            System.Array.Fill(tile, float.NaN);
        }
        ref float kept = ref tile[j % Tile * Tile + i % Tile];
        if (float.IsNaN(kept)) kept = island.Height(new Vector2(west + i * Square, south + j * Square));
        return kept;
    }
}
