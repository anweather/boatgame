using System.Collections.Generic;
using UnityEngine;

// The ground against the walls of a fresh city (#1794): a wall that was moved back, brought forward or parted in two (Levelled.HeldBack, SteppedWalls) left strips of ground as high as its old top standing before its face, and trenches behind its head. Before the banks are laid the ground before every wall lies no higher than its foot, and behind it as high as its head.
public static class WallsFaced
{
    public const float Every = 0.25f, From = 0.25f, Before = 1.25f, FootAt = 1.5f, Behind = 1.4f, Spare = 0.1f, HouseClear = 0.3f;

    public static void All(Levelled level, List<FreshPlot> plots)
    {
        var houses = plots.ConvertAll(p => new SquareOblong(p.at, p.front, p.wide, p.deep));
        var ground = level.ground;
        var low = new Dictionary<int, float>();
        var high = new Dictionary<int, float>();
        foreach (var r in level.runs)
            for (int k = 1; k < r.line.Count; k++)
            {
                Vector2 a = new(r.line[k - 1].x, r.line[k - 1].z), b = new(r.line[k].x, r.line[k].z);
                int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / Every));
                for (int j = 0; j <= n; j++)
                {
                    float t = j / (float)n, top = Mathf.Lerp(r.line[k - 1].y, r.line[k].y, t);
                    Vector2 on = Vector2.Lerp(a, b, t), way = Vector2.Lerp(r.outward[k - 1], r.outward[k], t).normalized;
                    float foot = Mathf.Min(top, ground[on + way * FootAt]);
                    for (float off = From; off <= Before; off += Every) Least(low, ground.CellOf(on + way * off), foot, ground.v[ground.CellOf(on + way * off)] > top + Spare);
                    for (float off = From; off <= Behind; off += Every) Most(high, ground.CellOf(on - way * off), top);
                }
            }
        foreach (var (c, y) in low)
            if (!high.ContainsKey(c) && ground.v[c] > y && Free(level, houses, ground.At(c))) ground.v[c] = y;
        foreach (var (c, y) in high)
            if (!low.ContainsKey(c) && ground.v[c] < y - Spare && Free(level, houses, ground.At(c))) ground.v[c] = y;
    }

    static void Least(Dictionary<int, float> of, int c, float y, bool asks)
    {
        if (asks && (!of.TryGetValue(c, out float was) || y < was)) of[c] = y;
    }

    static void Most(Dictionary<int, float> of, int c, float y)
    {
        if (!of.TryGetValue(c, out float was) || y > was) of[c] = y;
    }

    static bool Free(Levelled level, List<SquareOblong> houses, Vector2 p) => !level.OnAWay(p) && !houses.Exists(h => (h.mid - p).sqrMagnitude < 900f && h.Off(p) < HouseClear) && !level.courts.Exists(c => c.Off(p) < 0f) && !level.corners.Exists(c => c.Off(p) < 0f);
}
