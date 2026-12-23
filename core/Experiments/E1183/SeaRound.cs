// One seed's sea round home as #1183 asks of it: the grown home, the wreck's cay, the forest island and every made island's outline (IslandLayout, no island made), with the hills that cast a wind shadow (WindShadow) and the great cities' places.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class SeaRound
{
    public readonly int seed;
    public readonly IslandPlan home, wreck, forest;
    public readonly List<IslandPlan> made = new();
    public readonly List<(int key, IslandPlan plan, string theme)> cities = new();

    public SeaRound(int seed)
    {
        this.seed = seed;
        home = IslandPlan.Home(seed);
        wreck = IslandPlan.Wreck(seed);
        forest = IslandPlan.Forest(seed);
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
        var sites = WorldSites.Make(seed, placed);
        foreach (var p in placed)
        {
            var plan = MadeIslands.Outline(p);
            plan.peak = p.recipe.peak;
            made.Add(plan);
            if (sites.cityKeys.Contains(p.key)) cities.Add((p.key, plan, sites.ThemeOf(p.key)?.id ?? ""));
        }
    }

    public IEnumerable<IslandPlan> All => new[] { home, wreck, forest }.Concat(made);

    public WindShadow Near(Vector2 at)
    {
        var hills = new List<(float off, WindShadow.Hill hill)>();
        foreach (var p in All)
        {
            float x = World.Near(p.centre.x, at.x) - p.centre.x, off = (p.centre + new Vector2(x, 0f) - at).magnitude;
            if (off < WindShadow.Furthest && WindShadow.Of(new IslandSeen(p.Moved(x)), out var hill)) hills.Add((off, hill));
        }
        var s = new WindShadow();
        s.Lay(hills.OrderBy(h => h.off).Take(WindShadow.MostHills).Select(h => h.hill).ToArray());
        return s;
    }
}
