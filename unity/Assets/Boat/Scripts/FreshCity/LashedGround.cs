using System.Collections.Generic;
using UnityEngine;

// How a city stands where nothing may be cut and nothing raised (#1794): the planner measures its rows on the ground as it would level it, and when every house has its place the ground is given back as it lies, with no wall, no bank and no bed: a way follows it, a house stands on its posts, or on stone footings of its own with steps to its door, over the highest of it under its floor.
public static class LashedGround
{
    public const float Off = 0.12f, Round = 0.7f, Ladder = 2.1f, Doorsteps = 1.3f, ToSpare = 0.1f, SetBack = 1.15f, SeatWithin = 1.1f;

    public static bool Of(CityRecipe r) => r.ground.by is LevelledBy.Ropes or LevelledBy.Footings;

    public static bool Ropes(CityRecipe r) => r.ground.by == LevelledBy.Ropes;

    static float LadderOf(CityRecipe r) => Ropes(r) ? Ladder : Doorsteps;

    public static float StepOf(CityRecipe r, float step) => Of(r) ? LadderOf(r) : step;

    public static void GivenBack(Levelled l, IEnumerable<FreshPlot> plots)
    {
        if (!Of(l.Recipe)) return;
        System.Array.Copy(l.before.v, l.ground.v, l.before.v.Length);
        l.runs.Clear();
        l.held.Clear();
        l.walls = null;
        l.cut = l.filled = 0f;
        foreach (var w in l.ways)
            for (int k = 0; k < w.line.Count; k++) w.line[k] = new Vector3(w.line[k].x, l.before[w.Flat(k)], w.line[k].z);
        foreach (var c in l.courts) c.y = l.before[c.at];
        foreach (var c in l.corners) c.y = l.before[c.at];
        foreach (var p in plots) p.y = l.main.districts.queen != null && p.role == BuildingRole.Great ? l.before[p.at + p.front * (p.deep * 0.5f + 0.4f)] : Highest(l.before, p) + Off;
    }

    public static bool TooHigh(Levelled l, FreshPlot p)
    {
        if (!Of(l.Recipe) || p.on == null) return false;
        p.on.Nearest(p.at + p.front * (p.deep * 0.5f), out _, out int k, out float share);
        return Mathf.Abs(Highest(l.before, p) + Off - Mathf.Lerp(l.before[p.on.Flat(k - 1)], l.before[p.on.Flat(k)], share)) > LadderOf(l.Recipe) - ToSpare;
    }

    static float Highest(LandField ground, FreshPlot p)
    {
        var box = new SquareOblong(p.at, p.front, p.wide, p.deep);
        int across = Mathf.CeilToInt(p.wide / Round), back = Mathf.CeilToInt(p.deep / Round);
        float high = float.MinValue;
        for (int j = 0; j <= back; j++)
            for (int i = 0; i <= across; i++) high = Mathf.Max(high, ground[box.At(i * 2f / across - 1f, j * 2f / back - 1f)]);
        return high;
    }
}
