// A river's bank gives way to rock cut from under it (brief 716), by the square, as a brook's does (BrooksOnTheRock): the ground's fine skin beside a river is laid in long strips and kept the hill as it was before the rock was cut, so it hung over the cut like a shelf and one could get in behind it. A square of it that hangs more than SkinOffTheRock.Hangs over the rock is the rock's alone, and the skin beside it comes down onto that rock. A square the river's own water lies in or close by stays, and so does one a street lies in or by.
using System.Collections.Generic;
using UnityEngine;

public static class RiversOffTheRock
{
    public const float WaterKeeps = 0.5f;

    public static (FineGround.Truth truth, HashSet<int> rocks, System.Func<Vector2, float, float> sill) Laid(RaisedIsland island, List<FineArea> areas)
    {
        var (truth, rocks, sill) = BrooksOnTheRock.Laid(island);
        var plan = island.plan;
        if (areas == null || RiverGround.In(plan.made) is not { } river || island.Of<BrokenCliffsStep.Made>().rock is not { } rock) return (truth, rocks, sill);
        var hang = Hanging(river, areas, rock, p => truth(plan.centre + p, out _, out _), island.n, island.step, plan.half, plan.centre);
        if (rocks != null) hang.ExceptWith(rocks);
        if (hang.Count == 0) return (truth, rocks, sill);
        var before = sill;
        float OnTheRock(Vector2 local, float drawn)
        {
            if (before != null) drawn = before(local, drawn);
            return hang.Contains(Mathf.FloorToInt((local.y + plan.half) / island.step) * island.n + Mathf.FloorToInt((local.x + plan.half) / island.step)) ? Mathf.Min(drawn, rock.TopAt(local.x, local.y)) : drawn;
        }
        var all = new HashSet<int>(hang);
        if (rocks != null) all.UnionWith(rocks);
        return (truth, all, OnTheRock);
    }

    public static HashSet<int> Hanging(RiverGround river, List<FineArea> areas, IBrokenRock rock, System.Func<Vector2, float> ground, int n, float step, float half, Vector2 centre)
    {
        float corner = step * 0.70711f;
        var worked = river.before as IWorkedLand;
        var asked = new List<int>();
        foreach (int cell in FineGround.Squares(areas, n, step, half, centre))
            if (rock.Hole(cell % n, cell / n)) asked.Add(cell);
        asked.Sort();
        var hangs = new bool[asked.Count];
        LowWork.For(0, asked.Count, k =>
        {
            var low = new Vector2(asked[k] % n, asked[k] / n) * step - Vector2.one * half;
            var middle = low + Vector2.one * (step * 0.5f);
            hangs[k] = river.land.Reached(middle) && !river.land.WaterNear(middle, 0f, corner + WaterKeeps) && worked?.StreetWithin(middle, corner + FineGround.Blend) != true && SkinOffTheRock.Hanging(low, ground, step, rock);
        });
        var hang = new HashSet<int>();
        for (int k = 0; k < hangs.Length; k++)
            if (hangs[k]) hang.Add(asked[k]);
        return hang;
    }
}
