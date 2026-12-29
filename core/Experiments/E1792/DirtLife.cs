// The chalk city planned four ways on one island (#1819 with #1807): as today, with its life first, where the water's dirt stays, and with both; counted alike, as the game lays them, and the plans with life alone and with both written for dirtlife.py to paint: e1792 dirt-life <folder> <seed> ...
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

public static class DirtLife
{
    const int Key = 536674352;

    static readonly (string name, bool dirt, bool life)[] Ways = { ("today", false, false), ("life", false, true), ("dirt", true, false), ("both", true, true) };

    static Vector2 Wind(int seed) => Environment.GetEnvironmentVariable("LIFE_WIND") == "own" ? GroundLayers.WeatherFrom(seed) : WorldSites.WeatherFrom(WorldSites.GameSeed);

    static CityRecipe Chalk(bool dirt)
    {
        var recipe = CityRecipes.Kept("chalk");
        recipe.land.DirtStays = dirt;
        return recipe;
    }

    public static void Write(string folder, int seed)
    {
        var rows = new List<List<(string what, string said)>>();
        foreach (var (name, dirt, life) in Ways)
        {
            var recipe = Chalk(dirt);
            var city = new FreshCity(FreshIsland.Shape(recipe.land, seed), Wind(seed), Key, recipe, life);
            rows.Add(Counted(city, dirt, life, seed));
            if (!life) continue;
            Trees(name, city);
            Paint(Directory.CreateDirectory(Path.Combine(folder, name)).FullName, seed, city);
        }
        Console.WriteLine($"\n| chalk, seed {seed} | {string.Join(" | ", Ways.Select(w => w.name))} |\n|---|---|---|---|---|");
        for (int k = 0; k < rows[3].Count; k++) Console.WriteLine($"| {rows[3][k].what} | {string.Join(" | ", rows.Select(r => k < r.Count ? r[k].said : "none"))} |");
    }

    static void Trees(string name, FreshCity city)
    {
        var d = city.districts;
        foreach (var t in d.read.living.trees.Where(t => (t.at - d.market).magnitude < 480f))
            Console.WriteLine($"  {name}: the tree at {t.at.x:0}:{t.at.y:0}, {t.why.Split(',')[0]}: {(d.fromMarket[t.at] < 9999f ? $"{d.fromMarket[t.at]:0} m" : "no way")} from the market, slope {d.read.slope[t.at]:0.00}, {(d.read.Dry(t.at) ? "dry" : "flooded")}, stream {d.read.toStream[t.at]:0} m, from the great house {(t.at - d.great).magnitude:0}, the quay {(t.at - d.quay).magnitude:0}, the works {(t.at - d.works).magnitude:0} m");
    }

    static List<(string, string)> Counted(FreshCity city, bool dirt, bool life, int seed)
    {
        var rows = new List<(string, string)>();
        var land = city.land;
        var bare = FreshIsland.Shape(city.land.recipe.land, seed);
        bare.given = p => land.worn[p];
        var landings = IslandCheck.Landings(bare);
        rows.Add(("landings", landings.Count.ToString()));
        rows.Add(("places a ship can lie", ShipAccess.All(bare, landings).Count.ToString()));
        rows.Add(("ships' water from the harbour", $"{city.read.harbour.deepOff:0} m"));
        rows.Add(("homes", city.Plan.Houses.ToString()));
        rows.Add(("streets", $"{city.Plan.streets.Count}, {city.Plan.streets.Sum(s => s.Length):0} m"));
        rows.Add(("square under a tree", city.level.courts.Exists(c => c.kind == Levelled.UnderATree) ? "yes" : "no"));
        var said = new CityPromises(city);
        rows.Add(("promises broken", string.Join("; ", said.all.Where(p => !p.Kept).Select(p => p.name + $" ({string.Join(", ", p.wrong.Take(2))})" + (LandFirstCities.CannotDoWithout.Contains(p.name) ? " (CANNOT DO WITHOUT)" : ""))) is { Length: > 0 } s ? s : "none"));
        rows.Add(("the pier's dry part", $"{LandFirstCities.DryPier(p => land.bed[p], city.Plan):0} m"));
        rows.Add(("a ship gets out of the yard", Settled(city, dirt, life, seed)));
        rows.Add(("landing at", $"{city.Plan.quay.x:0}:{city.Plan.quay.y:0}"));
        rows.Add(("market at", $"{city.Plan.market.x:0}:{city.Plan.market.y:0}"));
        if (city.read.living.living is not { } living) return rows;
        var dry = living.grows.Count(g => g != Grows.Nothing);
        rows.Add(("grows", string.Join(", ", living.grows.Where(g => g != Grows.Nothing).GroupBy(g => g).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {100f * g.Count() / dry:0.0}"))));
        rows.Add(("great trees", living.trees.Count.ToString()));
        rows.Add(("beasts", string.Join(", ", living.beasts.places.GroupBy(p => p.haunt).Select(g => $"{g.Key} {g.Count()}"))));
        rows.Add(("tracks", $"{living.beasts.tracks.Sum(t => Living.Length(t.line)):0} m"));
        return rows;
    }

    static string Settled(FreshCity city, bool dirt, bool life, int seed)
    {
        var given = typeof(CommandLine).GetField("given", BindingFlags.NonPublic | BindingFlags.Static);
        object was = given.GetValue(null);
        given.SetValue(null, life ? new[] { LifeFirst.Flag } : Array.Empty<string>());
        LandFirst.By = new LandFirstCities(new[] { ("chalk.json", CityRecipes.TextOfCity("chalk")) }, dirtStays: dirt);
        var order = new CityOrder { theme = CityRecipes.ThemeOf(city.land.recipe), name = "Tonos", key = Key, weatherFrom = Wind(seed) };
        var sites = IslandMaker.Settle(new IslandShape(FreshIsland.Shape(city.land.recipe.land, seed).recipe), SiteGrant.City, order);
        LandFirst.By = null;
        given.SetValue(null, was);
        return sites.city == null ? "REFUSED" : sites.city.Houses != city.Plan.Houses ? $"ANOTHER CITY, {sites.city.Houses} homes" : sites.city.slip == null ? "no slip" : sites.city.slip.Holds ? "yes" : "NO";
    }

    static void Paint(string to, int seed, FreshCity city)
    {
        Maps.Write(to, seed, city.ways);
        Maps.Level(to, "7", city.level, city.streets, city.plots);
        Living.Write(to, seed, city.read.living.living);
        var land = city.land.worn;
        byte[] Of(Func<Vector2, float> of) => Enumerable.Range(0, land.v.Length).Select(c => (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(of(land.At(c))))).ToArray();
        var left = city.land.left;
        File.WriteAllBytes(to + "/stony.u8", Of(p => left?.At(p).Stony ?? 0f));
        File.WriteAllBytes(to + "/muddy.u8", Of(p => left?.At(p).Muddy ?? 0f));
        if (left != null)
        {
            double began = Program.Spent();
            float half = land.wide * land.cell * 0.5f;
            var runnels = MudRunnels.Of(-Vector2.one * half, half * 2f, left.Mud, p => land[p], left.Bare, seed);
            Console.WriteLine($"  runnels: {runnels.lines.Count} stretches, {(runnels.dots.Length + runnels.at.Length) / 1024} KB, {Program.Spent() - began:0.00} s");
        }
        var lived = LivingChanged.Of(city);
        File.WriteAllText(to + "/stones.json", "[" + string.Join(",", (left?.stones ?? new()).Where(s => s.z >= WaterLeft.Boulder).Select(s => Maps.P(new Vector2(s.x, s.y)))) + "]");
        File.WriteAllText(to + "/lived.json", $"{{\"stood\":[{string.Join(",", lived.stood.Select(s => $"[\"{s.kind}\",{Maps.N(s.at.x)},{Maps.N(s.at.y)}]"))}]}}");
    }
}
