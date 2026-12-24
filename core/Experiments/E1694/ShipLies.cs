// Experiment #1694, the ship while we are there: the anchorage ShipAccess picks off each made island, and the sea that comes to it on ordinary days (the far swell behind the island's own lee, and the wind's sea), at twenty moments over twenty game days.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class ShipLies
{
    public static void Say(int each)
    {
        var found = new List<(int seed, float usual, float worst, float best, float share)>();
        int none = 0;
        foreach (int seed in new[] { 1, 2, 3 })
        {
            var placed = IslandLayout.All(seed).Where(p => !p.recipe.Grown).OrderBy(p => Seeded.Unit(seed, p.key, 1694)).Take(each).ToList();
            Parallel.ForEach(placed, p =>
            {
                var shape = IslandMaker.Fitted(p.recipe, out _);
                var lies = ShipAccess.Best(shape);
                if (lies == null)
                {
                    lock (found) none++;
                    return;
                }
                var seas = new List<float>();
                float Sea(Vector2 at, double world)
                {
                    var pace = PaceSettings.Default;
                    var m = WeatherAhead.At(seed, p.centre + at, world, pace, 0f, 15f, new WeatherCells.Systems());
                    var w = WeatherHere.Felt(default, m.own, m.local, m.still, seed, m.weather, pace);
                    var bend = new SwellBend();
                    float wide = p.recipe.radius;
                    float lee = SwellBend.LeeLength(wide);
                    bend.Set(w.swellToward, new SwellBend.Island { centre = Vector2.zero, width = wide, lee = lee, reach = lee * SwellBend.ReachPerLee, seed = p.key });
                    var waves = new SeaWaves();
                    float swell = w.swellHeight;
                    w.swellHeight = 0f;
                    waves.Build(seed, w);
                    float wind = waves.SignificantHeight;
                    waves.Set(new float[SeaWaves.BankSize], new SeaWeather { swellHeight = swell, swellLength = w.swellLength, swellToward = w.swellToward });
                    float far = waves.SignificantHeight * bend.Lee(at);
                    return Mathf.Sqrt(wind * wind + far * far);
                }
                for (int k = 0; k < 20; k++) seas.Add(Sea(lies.at, 900.0 + k * 1260.0));
                seas.Sort();
                float best = ShipAccess.All(shape).Min(a => Sea(a.at, 900.0 + 10 * 1260.0));
                lock (found) found.Add((seed, seas[10], seas[^1], best, seas.Count(s => s >= 2f) / 20f));
            });
        }
        Console.WriteLine($"{found.Count} islands with an anchorage, {none} without; the usual sea there (the middle of twenty moments): under 0.5 m at {Share(found, f => f.usual < 0.5f)}, 0.5 to 1.5 m at {Share(found, f => f.usual is >= 0.5f and < 1.5f)}, 1.5 to 2 m at {Share(found, f => f.usual is >= 1.5f and < 2f)}, 2 m and more at {Share(found, f => f.usual >= 2f)}");
        Console.WriteLine($"2 m or more at one moment in five or oftener: {Share(found, f => f.share >= 0.2f)}; at some moment of the twenty: {Share(found, f => f.worst >= 2f)}");
        Console.WriteLine($"another of the island's own anchorages would have had under 1 m where hers has more: {found.Count(f => f.usual >= 1f && f.best < 1f)} of {found.Count(f => f.usual >= 1f)}");
    }

    static string Share<T>(List<T> of, Func<T, bool> where) => $"{of.Count(where)} ({100f * of.Count(where) / Mathf.Max(1, of.Count):0}%)";
}
