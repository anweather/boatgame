using System.Collections.Generic;
using UnityEngine;

// The ground a city levelled, told only where it differs from the land it was levelled out of (#1794): tiles of Side cells, one kept when any of its cells was touched; everywhere else the land itself is asked, at the same cells the planner read it at, so what is answered is the planner's own field to the bit in a tenth of the room.
public sealed class LevelledTiles
{
    public const int Side = 32;
    public const float Touch = 0.001f;

    readonly LandField land;
    readonly int wide, across;
    readonly float cell;
    readonly Vector2 from;
    readonly int[] tiles;
    readonly float[] v;

    public LevelledTiles(LandField whole, LandField land)
    {
        this.land = land;
        (wide, cell, from) = (whole.wide, whole.cell, whole.from);
        across = (wide + Side - 1) / Side;
        tiles = new int[across * across];
        var kept = new List<float>();
        var touched = Touched(whole);
        for (int t = 0; t < tiles.Length; t++)
        {
            tiles[t] = -1;
            if (!touched[t]) continue;
            tiles[t] = kept.Count;
            for (int k = 0; k < Side * Side; k++) kept.Add(CellIn(t, k, out int c) ? whole.v[c] : 0f);
        }
        v = kept.ToArray();
    }

    public int Kept => v.Length;

    bool CellIn(int tile, int k, out int c)
    {
        int x = tile % across * Side + k % Side, y = tile / across * Side + k / Side;
        c = y * wide + x;
        return x < wide && y < wide;
    }

    bool[] Touched(LandField whole)
    {
        var touched = new bool[tiles.Length];
        var rows = new LandRows(land, whole);
        var was = new float[wide];
        for (int j = 0; j < wide; j++)
        {
            rows.Read(j, was, 0);
            for (int i = 0; i < wide; i++)
                if (whole.v[j * wide + i] != was[i]) touched[j / Side * across + i / Side] = true;
        }
        return touched;
    }

    public bool Holds(Vector2 p) => p.x >= from.x && p.y >= from.y && p.x <= from.x + (wide - 1) * cell && p.y <= from.y + (wide - 1) * cell;

    public bool Moved(Vector2 p) => Holds(p) && Mathf.Abs(this[p] - land[p]) > Touch;

    float At(int i, int j)
    {
        int at = tiles[j / Side * across + i / Side];
        return at >= 0 ? v[at + j % Side * Side + i % Side] : land[from + new Vector2(i, j) * cell];
    }

    public float this[Vector2 p]
    {
        get
        {
            float x = Mathf.Clamp((p.x - from.x) / cell, 0f, wide - 1.001f), y = Mathf.Clamp((p.y - from.y) / cell, 0f, wide - 1.001f);
            int i = (int)x, j = (int)y;
            return Mathf.Lerp(Mathf.Lerp(At(i, j), At(i + 1, j), x - i), Mathf.Lerp(At(i, j + 1), At(i + 1, j + 1), x - i), y - j);
        }
    }
}
