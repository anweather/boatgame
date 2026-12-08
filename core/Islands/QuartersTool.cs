// The island tool's `quarters [seed:which ...]` (C125): lays each city and prints each of its quarters as a player reads it at eye height: its homes and cottages, their floors and footprints, how far apart a home stands from the next building along its street's side, its lanes' width, its open plots and the things dressing its streets.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class QuartersTool
{
    public static int Run(string[] args)
    {
        var chosen = args.Skip(1).Where(a => !a.StartsWith("--")).Select(a => (int.Parse(a.Split(':')[0]), a.Split(':')[1])).ToList();
        if (chosen.Count == 0) chosen.Add((6, "chalk"));
        foreach (var (seed, which) in chosen)
        {
            var (_, _, sites, _) = CityTool.Settled(seed, which);
            var plan = sites.city;
            if (plan == null)
            {
                Console.WriteLine($"seed {seed} has no {which} city");
                continue;
            }
            Console.WriteLine($"## {plan.name} ({plan.theme.id}, seed {seed}): {plan.plots.Count(CityPlans.Home)} homes, {plan.plots.Where(CityPlans.Home).Sum(p => p.households?.Length ?? 0)} households of {plan.housesWanted} wanted");
            foreach (var q in plan.quarters)
            {
                var r = CityQuarterLooks.Read(plan, q.kind);
                Console.WriteLine($"  {q.name} ({q.kind}): {r.houses} houses and {r.cottages} cottages; floors {r.floors:0.00} on average ({string.Join(", ", r.byFloors.Select(f => $"{f.Value} of {f.Key}"))}); footprint {r.footprint:0} m2; apart {r.apart:0.0} m at the middle ({r.touching * 100f:0}% within 1 m); lanes {r.laneWidth:0.0} m wide on average over {r.laneMetres:0} m; open plots {r.open} ({r.gardens} of its look's gap); dressed by {(r.dressing.Count == 0 ? "nothing" : string.Join(", ", r.dressing.Select(d => $"{d.Key} {d.Value}")))}");
            }
        }
        return 0;
    }
}
