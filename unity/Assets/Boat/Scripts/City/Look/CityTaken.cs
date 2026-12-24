using System.Collections.Generic;
using UnityEngine;

// The ground a great city's front pieces find taken (C51): every building, plot, doorway and piece as an oblong turned to its front, kept by squares of 8 m, asked whether any lies within a reach of a spot.
public sealed class CityTaken
{
    const float Cell = 8f;

    readonly Dictionary<long, List<(Vector2 mid, Vector2 front, float wide, float deep)>> grid = new();

    public static long Key(int x, int y) => ((long)x << 32) ^ (uint)y;

    public void Put((Vector2 mid, Vector2 front, float wide, float deep) k)
    {
        float r = (k.wide + k.deep) * 0.5f;
        for (int x = Mathf.FloorToInt((k.mid.x - r) / Cell); x <= Mathf.FloorToInt((k.mid.x + r) / Cell); x++)
            for (int y = Mathf.FloorToInt((k.mid.y - r) / Cell); y <= Mathf.FloorToInt((k.mid.y + r) / Cell); y++)
            {
                if (!grid.TryGetValue(Key(x, y), out var list)) grid[Key(x, y)] = list = new();
                list.Add(k);
            }
    }

    public bool Near(Vector2 at, float within)
    {
        for (int x = Mathf.FloorToInt((at.x - within) / Cell); x <= Mathf.FloorToInt((at.x + within) / Cell); x++)
            for (int y = Mathf.FloorToInt((at.y - within) / Cell); y <= Mathf.FloorToInt((at.y + within) / Cell); y++)
                if (grid.TryGetValue(Key(x, y), out var list))
                    foreach (var k in list)
                        if (CityBlocks.Distance(k, at) <= within) return true;
        return false;
    }
}
