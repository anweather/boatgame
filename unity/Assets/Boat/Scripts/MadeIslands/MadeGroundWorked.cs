using System.Collections.Generic;
using UnityEngine;

// Where a made island's ground has been worked more sharply than its grid can draw (#1783: a square's shelf with its walls and cuts, a street held up or cut in): the cells of the grid a wall or a cut runs through or by (EarthRuns, StreetBeds.Works) are drawn on FineGround's half-metre skin (Fine) and answered from the ground as it was cut and filled. The corners of those cells are drawn that finely too (Node), or as low as the wide grid must lie to stay under a street, so the two grids meet at one height and no splinter stands by a wall. Only where the grid itself is no wider than CoarsestWorked.
public sealed partial class MadeGround : IWorkedLand
{
    public const float CoarsestWorked = 6f;
    byte[] workedCells;
    float[][] metres;
    int cellsWide;

    float Finely(Vector2 p) => Drawn(p, shape.Height(p), FineGround.Step);

    float Node(Vector2 p, float h)
    {
        if (cell <= CoarsestWorked && Streeted(p)) return Drawn(p, h, FineGround.Step);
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

    bool Worked(int i, int j) => How(i, j) > 1;

    int How(int i, int j)
    {
        if (cell > CoarsestWorked || shape.beds.Count == 0 && !Left) return 1;
        if (workedCells == null)
        {
            cellsWide = Mathf.CeilToInt(2f * reach / cell) + 2;
            System.Threading.Interlocked.CompareExchange(ref workedCells, new byte[cellsWide * cellsWide], null);
            System.Threading.Interlocked.CompareExchange(ref metres, new float[cellsWide * cellsWide][], null);
        }
        int at = j * cellsWide + i;
        byte known = workedCells[at];
        if (known == 0) workedCells[at] = known = (byte)(Looked(i, j) ? Halves : StreetIn(i, j) || Shored(i, j) ? Metres : 1);
        return known;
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

    public const int Halves = 2, Metres = 3, Every = 2;
    public const float Departs = 0.06f;

    bool Streeted(Vector2 p) => shape.beds.byTheMetre && shape.beds.StreetNear(p, cell * 1.5f);

    bool StreetIn(int i, int j)
    {
        if (!shape.beds.byTheMetre) return false;
        var low = new Vector2(i, j) * cell - Vector2.one * reach;
        if (!shape.beds.StreetNear(low + Vector2.one * (cell * 0.5f), cell * 0.75f)) return false;
        float a = Finely(low), b = Finely(low + new Vector2(cell, 0f)), c = Finely(low + new Vector2(0f, cell)), d = Finely(low + new Vector2(cell, cell));
        if (Mathf.Max(Mathf.Max(a, b), Mathf.Max(c, d)) <= 0f) return false;
        if (ByRock(low)) return true;
        for (int y = 0; y <= 4; y++)
            for (int x = 0; x <= 4; x++)
                if (Mathf.Abs(Finely(low + new Vector2(x, y) * (cell * 0.25f)) - IslandPlan.Between(a, b, c, d, x * 0.25f, y * 0.25f)) > Departs) return true;
        return false;
    }

    public const float RockSlope = 0.75f;

    bool ByRock(Vector2 low)
    {
        for (int y = -1; y <= 1; y++)
            for (int x = -1; x <= 1; x++)
            {
                var p = low + new Vector2(x + 0.5f, y + 0.5f) * cell;
                float a = Finely(p), slope = Mathf.Max(Mathf.Abs(Finely(p + new Vector2(cell, 0f)) - a), Mathf.Abs(Finely(p + new Vector2(0f, cell)) - a)) / cell;
                if (slope > RockSlope) return true;
            }
        return false;
    }

    float ByTheMetre(int i, int j, float u, float v, float wa, float wb, float wc, float wd)
    {
        int many = Mathf.Max(1, Mathf.CeilToInt(cell / FineGround.Step - 0.01f)) / Every, at = j * cellsWide + i;
        var known = System.Threading.Volatile.Read(ref metres[at]);
        if (known == null)
        {
            known = new float[(many + 1) * (many + 1)];
            for (int y = 0; y <= many; y++)
                for (int x = 0; x <= many; x++)
                {
                    float s = x / (float)many, t = y / (float)many, wide = IslandPlan.Between(wa, wb, wc, wd, s, t), into = FineShare(i, j, s, t);
                    known[y * (many + 1) + x] = into > 0f ? Mathf.Lerp(wide, Shorely(i, j, s, t, wide), into) : wide;
                }
            System.Threading.Volatile.Write(ref metres[at], known);
        }
        float fx = Mathf.Min(u * many, many - 0.0001f), fy = Mathf.Min(v * many, many - 0.0001f);
        int gx = (int)fx, gy = (int)fy, k = gy * (many + 1) + gx;
        return IslandPlan.Between(known[k], known[k + 1], known[k + many + 1], known[k + many + 2], fx - gx, fy - gy);
    }

    public System.Func<Vector2, float, Vector2> Edges => SeaFace.Is(shape.recipe) && shape.beds.byTheMetre && shape.beds.planned ? shape.beds.OntoAnEdge : null;

    public bool StreetWithin(Vector2 local, float away) => shape.beds.StreetNear(local, away);

    public List<FineArea> Fine(Vector2 centre)
    {
        var areas = new List<FineArea>();
        if (cell > CoarsestWorked || shape.beds.Count == 0 && !Left) return areas;
        int n = Mathf.CeilToInt(2f * reach / cell);
        var rows = new List<FineArea>[n];
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < n; i++)
                if (How(i, j) is var how && how > 1) (rows[j] ??= new List<FineArea>()).Add(new FineArea(centre + new Vector2((i + 0.5f) * cell - reach, (j + 0.5f) * cell - reach), cell * 0.5f, cell * 0.5f, 0f, true, how == Metres ? Every : 1));
        });
        foreach (var row in rows)
            if (row != null) areas.AddRange(row);
        return areas;
    }
}
