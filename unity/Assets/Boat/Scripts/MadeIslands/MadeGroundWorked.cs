using System.Collections.Generic;
using UnityEngine;

// Where a made island's ground has been worked more sharply than its grid can draw (#1783: a square's shelf with its walls and cuts, a street held up or cut in): the cells of the grid a wall or a cut runs through or by (EarthRuns, StreetBeds.Works) are drawn on FineGround's half-metre skin (Fine) and answered from the ground as it was cut and filled. The corners of those cells are drawn that finely too (Node), or as low as the wide grid must lie to stay under a street, so the two grids meet at one height and no splinter stands by a wall. Only where the grid itself is no wider than CoarsestWorked.
public sealed partial class MadeGround : IWorkedLand
{
    public const float CoarsestWorked = 6f;
    byte[] workedCells;
    int cellsWide;

    float Finely(Vector2 p) => Drawn(p, shape.Height(p), FineGround.Step);

    float Node(Vector2 p, float h)
    {
        float wide = Drawn(p, h, cell);
        return cell <= CoarsestWorked && shape.beds.OnASeam(p, cell) ? Mathf.Min(wide, Drawn(p, h, FineGround.Step)) : wide;
    }

    float Drawn(Vector2 p, float h, float grid) => shape.beds.Drawn(p, shape.banks.Drawn(p, h, grid), grid, shape.banks.ByAWall(p, grid));

    float FineShare(int i, int j, float u, float v)
    {
        float near = float.MaxValue;
        for (int y = -1; y <= 1; y++)
            for (int x = -1; x <= 1; x++)
            {
                if (x == 0 && y == 0) continue;
                float dx = (x == 0 ? 0f : x > 0 ? 1f - u : u) * cell, dy = (y == 0 ? 0f : y > 0 ? 1f - v : v) * cell, away = dx * dx + dy * dy;
                if (away < near && away < FineGround.Blend * FineGround.Blend && !Worked(i + x, j + y)) near = away;
            }
        return near < float.MaxValue ? Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Sqrt(near) / FineGround.Blend)) : 1f;
    }

    bool Worked(int i, int j)
    {
        if (cell > CoarsestWorked || shape.beds.Count == 0) return false;
        if (workedCells == null)
        {
            cellsWide = Mathf.CeilToInt(2f * reach / cell) + 2;
            System.Threading.Interlocked.CompareExchange(ref workedCells, new byte[cellsWide * cellsWide], null);
        }
        int at = j * cellsWide + i;
        byte known = workedCells[at];
        if (known == 0) workedCells[at] = known = (byte)(Looked(i, j) ? 2 : 1);
        return known == 2;
    }

    bool Looked(int i, int j)
    {
        if (!shape.beds.Works(new Vector2(i * cell - reach, j * cell - reach), cell)) return false;
        float At(int x, int y)
        {
            var tile = TileAt(x, y, out int k);
            return tile.heights[k];
        }
        return Mathf.Max(Mathf.Max(At(i, j), At(i + 1, j)), Mathf.Max(At(i, j + 1), At(i + 1, j + 1))) > 0f;
    }

    public List<FineArea> Fine(Vector2 centre)
    {
        var areas = new List<FineArea>();
        if (cell > CoarsestWorked || shape.beds.Count == 0) return areas;
        int n = Mathf.CeilToInt(2f * reach / cell);
        var rows = new List<FineArea>[n];
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < n; i++)
                if (Worked(i, j)) (rows[j] ??= new List<FineArea>()).Add(new FineArea(centre + new Vector2((i + 0.5f) * cell - reach, (j + 0.5f) * cell - reach), cell * 0.5f, cell * 0.5f, 0f, true));
        });
        foreach (var row in rows)
            if (row != null) areas.AddRange(row);
        return areas;
    }
}
