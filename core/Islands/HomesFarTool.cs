// The island tool's homes-far [first seed] [last seed] [nearest]: how many of the nearest ordinary islands are lived on, how high their landings' lamps stand and how many other lived-on islands lie within 14 km of each, and why a view from their seats does or does not take one (D36).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[PlaceTool("homes-far")]
public static class HomesFarTool
{
    public static int Run(string[] args)
    {
        int first = args.Length > 1 ? int.Parse(args[1]) : 1, last = args.Length > 2 ? int.Parse(args[2]) : 1, nearest = args.Length > 3 ? int.Parse(args[3]) : 40;
        for (int seed = first; seed <= last; seed++)
        {
            var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
            var sites = WorldSites.Make(seed, placed);
            var near = placed.Where(p => World.Distance(p.centre, World.HomeCentre) < 60000f && sites.GrantOf(p) != SiteGrant.City).ToList();
            var homes = new System.Collections.Concurrent.ConcurrentDictionary<int, LitHomes>();
            int s = seed;
            near.AsParallel().WithDegreeOfParallelism(4).ForAll(p =>
            {
                var (shape, on) = IslandsKeptInTheCore.Settled(s, p, sites);
                if (LitHomes.Of(s, p, sites, shape, on) is { } lit) homes[p.key] = lit;
            });
            var asked = near.OrderBy(p => World.Distance(p.centre, World.HomeCentre)).Take(nearest).ToList();
            var lamps = homes.Values.SelectMany(h => h.lamps).Select(l => l.y).OrderBy(y => y).ToList();
            var around = asked.Select(p => near.Count(o => o != p && homes.ContainsKey(o.key) && World.Distance(o.centre, p.centre) < ViewTrails.HomesFarthest)).OrderBy(n => n).ToList();
            Console.WriteLine($"world {seed}: {homes.Count} of {near.Count} islands within 60 km lived on, {asked.Count(p => homes.ContainsKey(p.key))} of the nearest {asked.Count}; lamps {lamps[0]:0.0} to {lamps[^1]:0.0} m up, middle {lamps[lamps.Count / 2]:0.0}; lived-on neighbours within 14 km: least {around[0]}, middle {around[around.Count / 2]}, most {around[^1]}");
        }
        return 0;
    }
}
