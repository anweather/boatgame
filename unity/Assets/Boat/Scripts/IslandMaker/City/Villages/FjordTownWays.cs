using UnityEngine;

// The fjord town's ways among its walls: the path from each door to its street, the openings where a way meets a wall.
public static class FjordTownWays
{
    public static float Reach(FjordTownPlan plan, Vector2 p, int ways)
    {
        var g = plan.ground;
        float best = float.MaxValue;
        for (int i = 0; i < ways; i++)
        {
            var w = plan.ways[i];
            best = Mathf.Min(best, Mathf.Max(0f, FjordVillage.ToLine(w.line, p) - w.width * 0.5f));
        }
        return best;
    }

    public static bool Outbuilding(FjordTownUse use) => use is FjordTownUse.Loft or FjordTownUse.Barn or FjordTownUse.Byre or FjordTownUse.Woodshed or FjordTownUse.Boathouse or FjordTownUse.FireHouse or FjordTownUse.Mill or FjordTownUse.Sawmill;

    internal static void DoorPaths(FjordTownPlan plan)
    {
        var g = plan.ground;
        int ways = plan.ways.Count;
        foreach (var b in plan.buildings)
        {
            if (Outbuilding(b.use) || Reach(plan, b.door, ways) <= FjordTown.DoorReach) continue;
            var step = b.door + b.outward * (0.7f + b.porch);
            float far = float.MaxValue;
            var end = step;
            for (int i = 0; i < ways; i++)
            {
                var w = plan.ways[i];
                if (w.kind == FjordTownWayKind.Bridge || w.kind == FjordTownWayKind.Steps) continue;
                float d = FjordVillage.ToLine(w.line, step);
                if (d < far)
                {
                    far = d;
                    end = FjordVillage.NearestOn(w.line, step);
                }
            }
            plan.ways.Add(new FjordTownWay($"{b.name}'s path", FjordTownWayKind.Path, 1f, b.door, step, end));
        }
    }

    static FjordTownOpeningKind OpeningFor(FjordTownBoundKind bound, FjordTownPlotKind plot) => bound switch
    {
        FjordTownBoundKind.RetainingWall => FjordTownOpeningKind.Steps,
        FjordTownBoundKind.DryStoneWall when plot == FjordTownPlotKind.Field || plot == FjordTownPlotKind.Terrace => FjordTownOpeningKind.Stile,
        _ => FjordTownOpeningKind.Gate,
    };

    internal static void Openings(FjordTownPlan plan)
    {
        var g = plan.ground;
        foreach (var w in plan.ways)
        {
            foreach (var p in plan.plots)
            {
                if (!System.Array.Exists(w.line, p.Holds)) continue;
                for (int i = 0; i < p.edge.Length; i++)
                {
                    if (p.bounds[i] == FjordTownBoundKind.None) continue;
                    foreach (var at in FjordTown.Crossings(w.line, p.edge[i], p.edge[(i + 1) % p.edge.Length]))
                    {
                        var kind = OpeningFor(p.bounds[i], p.kind);
                        float wide = w.kind == FjordTownWayKind.Track ? 3.2f : kind == FjordTownOpeningKind.Stile ? 0.9f : Mathf.Max(1.2f, w.width + 0.2f);
                        plan.openings.Add(new FjordTownOpening(kind, p.name, w.name, at, wide));
                    }
                }
            }
        }
    }
}
