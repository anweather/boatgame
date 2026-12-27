using System.Collections.Generic;
using UnityEngine;

// Where a made island's ground has been worked more sharply than its grid can draw (#1783: a square's shelf with its walls and cuts, a raised street): a cell of the grid near a city's beds whose drawn face lies more than Rough off the ground as it was cut and filled (RoughByAStreet along a street away from the squares) is worked (asked once a cell, as it is first read), its height is then the worked ground's own (Finely, the streets carried on a grid of FineGround.Step), and Fine gives those cells to the ground's fine skin, which draws them, holds the feet on them and grows grass there.
public sealed partial class MadeGround : IWorkedLand
{
    public const float Rough = 0.3f, RoughByAStreet = 0.6f, CoarsestWorked = 6f;
    public const int LooksAcross = 5;
    byte[] workedCells;
    int cellsWide;

    float Finely(Vector2 p) => shape.beds.Drawn(p, shape.banks.Drawn(p, shape.Height(p), FineGround.Step), FineGround.Step, shape.banks.ByAWall(p, FineGround.Step));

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
        var low = new Vector2(i * cell - reach, j * cell - reach);
        if (!shape.beds.Works(low, cell, out bool shelf)) return false;
        float rough = shelf ? Rough : RoughByAStreet;
        float At(int x, int y)
        {
            var tile = TileAt(x, y, out int k);
            return tile.heights[k];
        }
        float a = At(i, j), b = At(i + 1, j), c = At(i, j + 1), d = At(i + 1, j + 1);
        if (Mathf.Max(Mathf.Max(a, b), Mathf.Max(c, d)) <= 0f) return false;
        for (int y = 0; y < LooksAcross; y++)
            for (int x = 0; x < LooksAcross; x++)
            {
                float u = (x + 0.5f) / LooksAcross, v = (y + 0.5f) / LooksAcross;
                if (Mathf.Abs(Finely(low + new Vector2(u, v) * cell) - IslandPlan.Between(a, b, c, d, u, v)) > rough) return true;
            }
        return false;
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
