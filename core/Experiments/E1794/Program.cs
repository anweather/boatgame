// Experiment #1794, cities made land first in the game's world. `choices <world> ...` writes the islands handed out with the game (Resources/CityRecipes/chosen.txt), with the kind that takes the city nearest home on its first line as it stands; `takes <kind> <seeds> [winds]` says which islands take a city, by seed and the way the weather comes; `stands <kind> <seeds>` lays each seed as the game's own world would, under its wind and with its slip, so that a recipe's seed is one the game can use. dotnet run --project core/Experiments/E1794 -c Release -- choices 1
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Program
{
    const string Folder = "unity/Assets/Resources/CityRecipes", Chosen = Folder + "/chosen.txt";

    public static void Main(string[] args)
    {
        if (args[0] == "choices") Choices(args.Skip(1).Select(int.Parse));
        if (args[0] == "takes") Takes(args[1], int.Parse(args[2]), args.Length > 3 ? int.Parse(args[3]) : 8);
        if (args[0] == "stands") Stands(args[1], int.Parse(args[2]));
    }

    static void Choices(IEnumerable<int> worlds)
    {
        string nearest = File.ReadLines(Chosen).First();
        LandFirst.By = new LandFirstCities(Directory.GetFiles(Folder, "*.json").OrderBy(f => f, StringComparer.Ordinal).Select(f => (Path.GetFileName(f), File.ReadAllText(f))), nearest);
        foreach (int world in worlds)
        {
            IslandWorld.Use(new IslandWorld());
            WorldSites.Make(world, IslandLayout.All(world, IslandWorld.Current.HandMade(world)));
        }
        var lines = FirstIslands.Lines();
        File.WriteAllText(Chosen, nearest + "\n" + string.Join("\n", lines) + "\n");
        Console.WriteLine($"{lines.Count} islands chosen");
    }

    static void Stands(string kind, int seeds)
    {
        var recipe = CityRecipes.Kept(kind);
        var rows = new string[seeds];
        Parallel.For(0, seeds, new ParallelOptions { MaxDegreeOfParallelism = 4 }, seed =>
        {
            var order = new CityOrder { theme = CityRecipes.ThemeOf(recipe), name = recipe.name, key = 1, weatherFrom = WorldSites.WeatherFrom(WorldSites.GameSeed) };
            var shape = new IslandShape(FreshIsland.Shape(recipe.land, seed).recipe);
            var city = new FreshCity(shape, order.weatherFrom, order.key, recipe);
            var said = new CityPromises(city);
            if (said.all.Any(p => !p.Kept && LandFirstCities.CannotDoWithout.Contains(p.name)))
            {
                rows[seed] = $"{kind} {seed}: REFUSED, homes {city.plots.Houses}";
                return;
            }
            var on = new IslandShape(shape.recipe);
            city.life.Give(on);
            FittedOut.Finish(on, city.Plan, order.key);
            var slip = city.Plan.slip;
            rows[seed] = $"{kind} {seed}: taken, {(slip == null ? "no slip" : slip.Holds ? "slip" : "slip with no way out")}, {city.Plan.waterfront.Count} quays, wrong {said.Wrong}, homes {city.plots.Houses}, full {said.full:0.00}, seen {said.seen:0.00}, land {CityIslands.LandOf(shape.recipe, shape) / 1e6f:0.00} km2; {string.Join("; ", said.all.Where(p => !p.Kept).Select(p => $"{p.name} {p.wrong.Count}"))}";
        });
        foreach (var r in rows) Console.WriteLine(r);
    }

    static void Takes(string kind, int seeds, int winds)
    {
        var recipe = CityRecipes.Kept(kind);
        var rows = new string[seeds * winds];
        Parallel.For(0, rows.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, n =>
        {
            int seed = n / winds, w = n % winds;
            float a = w * Mathf.PI * 2f / winds;
            var shape = FreshIsland.Shape(recipe.land, seed);
            FreshCity city;
            try { city = new FreshCity(shape, new Vector2(Mathf.Cos(a), Mathf.Sin(a)), seed, recipe); }
            catch (Exception e)
            {
                rows[n] = $"{kind} {seed} wind {w}: BROKE, {e.Message}";
                return;
            }
            var said = new CityPromises(city);
            rows[n] = $"{kind} {seed} wind {w}: wrong {said.Wrong}, homes {city.plots.Houses}, full {said.full:0.00}, seen {said.seen:0.00}, land {CityIslands.LandOf(shape.recipe, shape) / 1e6f:0.00} km2, reach {shape.recipe.Reach:0}; {string.Join("; ", said.all.Where(p => !p.Kept).Select(p => $"{p.name} {p.wrong.Count}"))}";
        });
        foreach (var r in rows) Console.WriteLine(r);
    }
}
