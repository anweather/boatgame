// A great city's ways as a map to look at (#1794, brief 630): every street with its height at each point, every house, every fault the walk found, and the floor as it is walked, half a metre a cell. Told by E1794 (`map <kind> <folder> <world> ...`), drawn by map.py beside it.
using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class WayMap
{
    const float Cell = 0.5f, Round = 25f;

    public static void Write(CityPlan plan, IslandShape shape, int world, string to)
    {
        var read = new WayRead(plan, shape, world);
        var floor = new FloorAsLaid(plan, shape);
        var rows = new StringBuilder(read.Rows()).Append('\n');
        rows.Append(FormattableString.Invariant($"market\t{plan.market.x:0.00}:{plan.market.y:0.00}\n"));
        var homes = plan.plots.Select(p => p.at).ToList();
        foreach (var s in plan.streets) rows.Append($"way\t{s.name}\t{s.kind}\t{s.way.halfWidth}\t{string.Join(" ", s.way.points.Select(p => FormattableString.Invariant($"{p.x:0.00}:{p.y:0.00}:{p.z:0.00}")))}\n");
        foreach (var p in plan.plots) rows.Append(FormattableString.Invariant($"plot\t{p.type.name}\t{p.at.x:0.00}\t{p.at.y:0.00}\t{p.front.x:0.000}\t{p.front.y:0.000}\t{p.width}\t{p.depth}\t{p.floor:0.00}\n"));
        foreach (var f in plan.furniture) rows.Append(FormattableString.Invariant($"thing\t{f.kind}\t{f.at.x:0.00}\t{f.at.y:0.00}\n"));
        Vector2 low = new(homes.Min(h => h.x) - Round, homes.Min(h => h.y) - Round), high = new(homes.Max(h => h.x) + Round, homes.Max(h => h.y) + Round);
        int wide = Mathf.CeilToInt((high.x - low.x) / Cell), tall = Mathf.CeilToInt((high.y - low.y) / Cell);
        rows.Append(FormattableString.Invariant($"floor\t{low.x}\t{low.y}\t{wide}\t{tall}\t{Cell}\n"));
        File.WriteAllText(to + ".txt", rows.ToString());
        using var cells = new BinaryWriter(File.Create(to + ".floor"));
        for (int j = 0; j < tall; j++)
            for (int i = 0; i < wide; i++) cells.Write(floor.WalkedAt(low + new Vector2(i, j) * Cell));
    }
}
