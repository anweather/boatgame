using System.Collections.Generic;
using UnityEngine;

// The last work on a fresh city's ground (#1792): where a levelled strip ends or grows narrower and no wall stands, the step is spread into a bank of turf no steeper than people leave it, as far as the ways, the squares, the houses and the walls beside it give room. A hillside that was steep before anybody dug stays as it was.
public sealed class FreshBanks
{
    public const float Steepest = 0.8f, ByASquare = 0.42f, SquareKeeps = 6f, WallKeeps = 1.1f, HouseKeeps = 0.7f, Enough = 0.02f;
    public const int MostTurns = 3000000;

    readonly Levelled level;
    readonly LandField ground;
    readonly float rise;
    readonly bool[] kept, gentle;
    readonly bool[] waits;
    readonly Queue<int> next = new();

    public FreshBanks(Levelled level, List<FreshPlot> plots)
    {
        this.level = level;
        ground = level.ground;
        rise = Steepest * ground.cell;
        kept = new bool[ground.v.Length];
        waits = new bool[ground.v.Length];
        gentle = new bool[ground.v.Length];
        foreach (var c in level.corners)
            foreach (int o in level.Round(c.at, c.radius + SquareKeeps)) gentle[o] = true;
        Keep(plots);
        for (int o = 0; o < kept.Length; o++)
            if (Mathf.Abs(ground.v[o] - level.before.v[o]) > Enough) Asked(o);
        for (int turn = 0; turn < MostTurns && next.Count > 0; turn++) Spread(next.Dequeue());
    }

    void Keep(List<FreshPlot> plots)
    {
        for (int o = 0; o < kept.Length; o++)
        {
            int x = o % ground.wide, y = o / ground.wide;
            kept[o] = x == 0 || y == 0 || x == ground.wide - 1 || y == ground.wide - 1 || level.before.v[o] < Levelled.Shows || level.owner[o] >= 1000 && level.owner[o] < 2000;
        }
        foreach (var w in level.ways)
            for (int k = 1; k < w.line.Count; k++) Along(w.Flat(k - 1), w.Flat(k), w.half + Levelled.Shoulder * 0.6f);
        foreach (var r in level.runs)
            for (int k = 1; k < r.line.Count; k++) Along(new Vector2(r.line[k - 1].x, r.line[k - 1].z), new Vector2(r.line[k].x, r.line[k].z), WallKeeps);
        foreach (var p in plots)
        {
            var box = new SquareOblong(p.at, p.front, p.wide, p.deep);
            foreach (int o in level.Round(p.at, (p.wide + p.deep) * 0.5f + 1f))
                if (box.Off(ground.At(o)) < HouseKeeps) kept[o] = true;
        }
    }

    void Along(Vector2 a, Vector2 b, float half)
    {
        foreach (int o in level.Round((a + b) * 0.5f, (b - a).magnitude * 0.5f + half))
            if (FreshLines.Off(ground.At(o), a, b) < half) kept[o] = true;
    }

    void Asked(int o)
    {
        if (kept[o] || waits[o]) return;
        waits[o] = true;
        next.Enqueue(o);
    }

    void Spread(int o)
    {
        waits[o] = false;
        float low = float.MaxValue, high = float.MinValue;
        for (int side = 0; side < 4; side++)
        {
            int by = Beside(o, side);
            float natural = Mathf.Max(gentle[o] ? rise * ByASquare / Steepest : rise, Mathf.Abs(level.before.v[o] - level.before.v[by]));
            low = Mathf.Min(low, ground.v[by] + natural);
            high = Mathf.Max(high, ground.v[by] - natural);
        }
        float at = ground.v[o], to = low < high ? (low + high) * 0.5f : Mathf.Clamp(at, high, low);
        if (Mathf.Abs(to - at) < Enough) return;
        ground.v[o] = to;
        for (int side = 0; side < 4; side++) Asked(Beside(o, side));
    }

    int Beside(int o, int side) => side switch { 0 => o - 1, 1 => o + 1, 2 => o - ground.wide, _ => o + ground.wide };
}
