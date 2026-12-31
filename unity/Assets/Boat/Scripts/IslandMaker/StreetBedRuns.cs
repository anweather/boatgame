using System.Collections.Generic;
using UnityEngine;

// The lines of wall and cut a city's beds hold (#1783, brief 495: EarthRuns decides them), and which cells of the ground's grid they run through or by (Works), where the ground is drawn finely (MadeIslands/MadeGroundWorked); OnASeam is a corner such a cell shares with the wide grid.
public sealed partial class StreetBeds
{
    public readonly List<EarthRun> runs = new();
    readonly Dictionary<long, List<(Vector2 at, float round)>> runCells = new();

    public void Ran(EarthRun r)
    {
        runs.Add(r);
        float round = r.face ? EarthRun.Skirt + SquareShelf.FaceHigh * SquareShelf.Lean : EarthRun.Skirt;
        for (int k = 0; k < r.line.Count; k++)
        {
            var at = new Vector2(r.line[k].x, r.line[k].z) + (r.face ? r.outward[k] * (round - EarthRun.Skirt) * 0.5f : Vector2.zero);
            Stood(at, round);
        }
    }

    void Stood(Vector2 at, float round)
    {
        for (int j = Mathf.FloorToInt((at.y - round) / Cell); j <= Mathf.FloorToInt((at.y + round) / Cell); j++)
            for (int i = Mathf.FloorToInt((at.x - round) / Cell); i <= Mathf.FloorToInt((at.x + round) / Cell); i++)
            {
                long key = Key(i, j);
                if (!runCells.TryGetValue(key, out var list)) runCells[key] = list = new List<(Vector2, float)>();
                list.Add((at, round));
            }
    }

    public void ClearRuns(bool streets)
    {
        runs.RemoveAll(r => r.street == streets);
        var left = new List<EarthRun>(runs);
        runs.Clear();
        runCells.Clear();
        foreach (var r in left) Ran(r);
        if (streets)
            foreach (var b in all) b.walls[0] = b.walls[1] = null;
    }

    public bool Works(Vector2 low, float across)
    {
        for (int j = Mathf.FloorToInt(low.y / Cell); j <= Mathf.FloorToInt((low.y + across) / Cell); j++)
            for (int i = Mathf.FloorToInt(low.x / Cell); i <= Mathf.FloorToInt((low.x + across) / Cell); i++)
                if (runCells.TryGetValue(Key(i, j), out var list) && AnyBy(list, low, across)) return true;
        return false;
    }

    public bool StreetNear(Vector2 p, float within)
    {
        if (cells.TryGetValue(Key(p), out var list))
            foreach (var (bed, k) in list)
            {
                bed.Nearest(k, p, out float off, out _);
                if (off < within) return true;
            }
        return false;
    }

    public Vector2 OntoAnEdge(Vector2 p, float cell)
    {
        if (!cells.TryGetValue(Key(p), out var list)) return Vector2.zero;
        float least = float.MaxValue;
        var way = Vector2.zero;
        foreach (var (bed, k) in list)
        {
            Vector3 a = bed.path[Mathf.Min(k, bed.path.Count - 1)], b = bed.path[Mathf.Min(k + 1, bed.path.Count - 1)];
            float off = LedgeLine.Off(new Vector2(a.x, a.z), new Vector2(b.x - a.x, b.z - a.z), bed.half, p, out var away, out _);
            if (off < least) (least, way) = (off, away);
        }
        return Mathf.Abs(least) <= LedgeLine.Reaches(way, cell) ? way * -least : Vector2.zero;
    }

    static bool AnyBy(List<(Vector2 at, float round)> list, Vector2 low, float across)
    {
        foreach (var (at, round) in list)
        {
            float x = Mathf.Max(0f, Mathf.Max(low.x - at.x, at.x - low.x - across)), z = Mathf.Max(0f, Mathf.Max(low.y - at.y, at.y - low.y - across));
            if (x * x + z * z < round * round) return true;
        }
        return false;
    }

    public bool OnASeam(Vector2 p, float grid) => runCells.Count > 0 && Works(p - new Vector2(grid, grid), 2f * grid) && (Works(p, grid) || Works(p - new Vector2(grid, grid), grid) || Works(p - new Vector2(grid, 0f), grid) || Works(p - new Vector2(0f, grid), grid));
}
