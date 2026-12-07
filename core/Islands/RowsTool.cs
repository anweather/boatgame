// The island tool's `rows [seed:which ...] [--core m] [--all] [--terrace] [--main] [--gaps]` (C118): lays each city and prints its core streets (CityRows: within the plan rules' rowCore, or --core metres, of the market's edge, the ground TownCore lays in blocks), each with the share of its two sides' length a building fronts at the building line and its widest gap, and the summary: how many hold over the share wanted and how many have no gap wider than a lane's mouth; --all prints every street of the core, not only those short; --terrace measures only the market's terrace's lanes (CityPlan.terraceLanes, the ground the share wanted is judged on, the user's answer of 2026-12-05); --main measures the main street's pieces (CityStreet.main, C123) wherever they run; --gaps prints each gap over a lane's mouth, its ground's height and the buildings by it.
using System;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class RowsTool
{
    public const float ShareWanted = 0.8f;

    public static int Run(string[] args)
    {
        float core = -1f;
        bool all = false, terrace = false, gaps = false, main = false;
        var chosen = new System.Collections.Generic.List<(int, string)>();
        for (int k = 1; k < args.Length; k++)
        {
            if (args[k] == "--core") { core = float.Parse(args[++k], CultureInfo.InvariantCulture); continue; }
            if (args[k] == "--all") { all = true; continue; }
            if (args[k] == "--terrace") { terrace = true; continue; }
            if (args[k] == "--gaps") { gaps = true; continue; }
            if (args[k] == "--main") { main = true; continue; }
            chosen.Add((int.Parse(args[k].Split(':')[0]), args[k].Split(':')[1]));
        }
        if (chosen.Count == 0) chosen.Add((6, "chalk"));
        foreach (var (seed, which) in chosen)
        {
            var (_, shape, sites, _) = CityTool.Settled(seed, which);
            var plan = sites.city;
            if (plan == null) { Console.WriteLine($"seed {seed} has no {which} city"); continue; }
            float reach = core >= 0f ? core : main ? float.PositiveInfinity : plan.Rules.rowCore;
            float mouth = CityRows.Mouth(plan);
            var streets = main ? plan.streets.FindAll(s => s.main && s.way.points.Count >= 2) : terrace ? CityRows.TerraceLanes(plan) : CityRows.CoreStreets(plan, reach);
            Console.WriteLine($"## {plan.name} ({plan.theme.id}, seed {seed}): the core within {reach:0} m of the market's edge; a lane's mouth {mouth:0.0} m; {plan.plots.Count(CityPlans.Home)} homes, {plan.plots.Count(p => p.row)} buildings in the core's rows");
            int good = 0, closed = 0, lanes = 0;
            float measured = 0f, fronted = 0f;
            foreach (var s in streets.OrderBy(s => (CityRows.Middle(s) - plan.market).magnitude))
            {
                var found = gaps ? new System.Collections.Generic.List<(Vector2 from, float length)>() : null;
                var f = CityRows.Fronted(plan, s, reach, found);
                bool share = f.Share > ShareWanted, gap = f.widestGap <= mouth;
                if (s.rank == RoadRank.Lane) lanes++;
                if (share) good++;
                if (gap) closed++;
                measured += f.measured;
                fronted += f.fronted;
                if (all || !share || !gap)
                    Console.WriteLine($"  {s.name ?? "(unnamed)"} ({s.rank}, {s.Length:0} m, middle at {CityRows.Middle(s).x - plan.market.x:0},{CityRows.Middle(s).y - plan.market.y:0}): fronted {f.Share * 100f:0}% of {f.measured:0} m, widest gap {f.widestGap:0} m at {f.gapAt.x - plan.market.x:0},{f.gapAt.y - plan.market.y:0}");
                if (found != null)
                    foreach (var (from, length) in found.Where(g => g.length > mouth))
                    {
                        var by = plan.plots.Where(p => (p.Building - from).magnitude < 20f).OrderBy(p => (p.Building - from).magnitude).Take(3);
                        Console.WriteLine($"    a gap of {length:0} m from {from.x - plan.market.x:0},{from.y - plan.market.y:0}, ground {shape.Height(from):0.0} m; by it: {string.Join(", ", by.Select(p => $"{p.type.name}{(p.row ? " (row)" : "")}{(p.Open ? " (open)" : "")} {(p.Building - from).magnitude:0} m"))}");
                    }
            }
            Console.WriteLine($"{streets.Count} core streets ({lanes} lanes): {good} fronted over {ShareWanted * 100f:0}%, {closed} with no gap wider than a lane's mouth; in all {(measured > 0f ? fronted / measured * 100f : 100f):0.0}% of {measured:0} m of their sides fronted");
        }
        return 0;
    }
}
