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
            Costs(seed, asked, sites, placed, homes);
        }
        return 0;
    }

    static void Costs(int seed, List<PlacedIsland> asked, WorldSites sites, List<PlacedIsland> placed, IReadOnlyDictionary<int, LitHomes> homes)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        TrailFinds.DealtOut(seed, placed, sites);
        Console.WriteLine($"  the finds of {placed.Count} islands dealt in {clock.Elapsed.TotalMilliseconds:0} ms, once a world");
        var took = new List<double>();
        foreach (var p in asked.Take(20))
        {
            var (shape, on) = IslandsKeptInTheCore.Settled(seed, p, sites);
            var growth = IslandGrowth.For(shape, on, seed, WorldSites.WeatherFrom(seed));
            clock.Restart();
            ViewTrails.Of(seed, p, sites, placed, shape, growth, o => homes.TryGetValue(o.key, out var h) ? h : null, null);
            took.Add(clock.Elapsed.TotalMilliseconds);
        }
        took.Sort();
        Console.WriteLine($"  a trail worked out in {took[took.Count / 2]:0} ms, {took[^1]:0} at the most, the neighbours' lamps known");
        var sight = new FarSight { kind = FarSightKind.Smoke, at = new Vector3(0f, 20f, 0f), high = 240f, wide = 20f, stormHides = 0.45f, seed = 3 };
        var specks = new List<FarSpeck>();
        for (int k = 0; k < 200; k++) FarSights.At(sight, k, Vector2.right * 6f, 1f, specks);
        clock.Restart();
        for (int k = 0; k < 2000; k++) FarSights.At(sight, k * 0.1, Vector2.right * 6f, 1f, specks);
        Console.WriteLine($"  the smoke of twenty villages worked out in {clock.Elapsed.TotalMilliseconds / 2000.0 * 20.0:0.00} ms, ten times a second, {specks.Count} specks each; none by night");
    }
}
