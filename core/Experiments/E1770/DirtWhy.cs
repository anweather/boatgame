// Why an island takes the chalk city or not, today's worn land beside the one where the dirt stays (#1819): the homes found of those wanted, where the harbour is, and what the ground round the market is, dry and level, flooded or steep. why <folder> <seed ...>
using System;
using System.Linq;
using UnityEngine;

public static class DirtWhy
{
    public static void Run(string[] seeds)
    {
        foreach (int seed in seeds.Select(int.Parse))
            foreach (bool stays in new[] { false, true })
            {
                var recipe = CityRecipes.Kept("chalk");
                recipe.land.DirtStays = stays;
                try
                {
                    var city = new FreshCity(FreshIsland.Shape(recipe.land, seed), WorldSites.WeatherFrom(WorldSites.GameSeed), 536674352, recipe);
                    var (read, d, h) = (city.read, city.districts, city.land.worn);
                    int near = 0, builds = 0, flood = 0, steep = 0, low = 0;
                    for (int c = 0; c < h.v.Length; c++)
                    {
                        if (h.v[c] <= 0f || (h.At(c) - d.market).magnitude > 220f) continue;
                        near++;
                        if (read.Builds(c)) builds++;
                        else if (h.v[c] <= read.WavesReach) low++;
                        else if (read.flood.v[c] > 0.5f) flood++;
                        else steep++;
                    }
                    var said = new CityPromises(city);
                    float dry = LandFirstCities.DryPier(p => city.land.bed[p], city.Plan);
                    var broken = said.all.Where(p => !p.Kept && LandFirstCities.CannotDoWithout.Contains(p.name)).Select(p => $"{p.name}: {string.Join("; ", p.wrong.Take(3))}").ToList();
                    if (dry > LandFirstCities.DryMost) broken.Add("dry pier");
                    Console.WriteLine($"| {seed} | {(stays ? "with it" : "today")} | {said.all[0].found} | {read.harbour.shore.x:0}:{read.harbour.shore.y:0}{(city.land.ages.start[h.CellOf(read.harbour.shore)] <= 0 ? " on new land" : "")} | {read.harbour.deepOff:0} | {near * 16 / 1e4:0.0} | {100f * builds / near:0} | {100f * flood / near:0} | {100f * steep / near:0} | {100f * low / near:0} | {city.level.ways.Sum(w => w.line.Count) * 2:0} | {(broken.Count == 0 ? "takes it" : string.Join(", ", broken))} |");
                }
                catch (Exception e) { Console.WriteLine($"| {seed} | {(stays ? "with it" : "today")} | {e.Message} |"); }
            }
    }
}
