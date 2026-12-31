// Which generated islands could hold the pass through broken ledges (699), and where on them: each world's islands of a wooded kind that no city has, asked by LedgesSpot. Usage: ledgesspots <seed> ...
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class LedgesSpots
{
    static readonly string[] Wooded = { "pines", "jungle", "bamboo", "moor", "downs", "palms", "thorn" };

    public static void Main(string[] args)
    {
        var pass = new LedgesPass(6991);
        foreach (int seed in args.Select(int.Parse))
        {
            var clock = Stopwatch.StartNew();
            var source = MadeIslands.Use();
            var home = IslandPlan.Home(seed).centre;
            var all = source.PlacedIn(seed).Where(p => Wooded.Contains(p.recipe.biome.id) && p.recipe.radius >= 90f && p.recipe.peak >= 18f && source.GrantOf(seed, p) != SiteGrant.City).ToList();
            var found = new List<(string kind, float far, string said)>();
            var took = new List<double>();
            Parallel.ForEach(all, p =>
            {
                var (shape, sites) = source.SettledOf(seed, p);
                var one = Stopwatch.StartNew();
                bool Free(Vector2 at) => !sites.sites.Exists(s => (s.at - at).magnitude < 60f) && !shape.rivers.Exists(r => r.plan.river.Exists(q => (q.at - at).sqrMagnitude < 16f * 16f));
                var spot = LedgesSpot.Of(pass, shape.Height, p.recipe.Reach, Free);
                lock (found)
                {
                    took.Add(one.Elapsed.TotalSeconds);
                    if (spot != null) found.Add((p.recipe.biome.id, (p.centre - home).magnitude, FormattableString.Invariant($"  {p.recipe.biome.id} {p.key}: {(p.centre - home).magnitude / 1000f:0.0} km from home, r {p.recipe.radius:0}, at {spot.at.x:0}:{spot.at.y:0} turned {spot.turn * Mathf.Rad2Deg:0}, {spot.level + 10.2f:0} m over the sea, off {spot.off:0.0}")));
                }
            });
            Console.WriteLine($"world {seed}: {found.Count} of {all.Count} islands could: {string.Join(", ", all.GroupBy(p => p.recipe.biome.id).Select(g => $"{g.Key} {found.Count(f => f.kind == g.Key)} of {g.Count()}"))}; {clock.Elapsed.TotalSeconds:0} s, an island {took.Average():0.00} s, at most {took.Max():0.0}");
            foreach (var f in found.OrderBy(f => f.far).Take(4)) Console.WriteLine(f.said);
        }
    }
}
