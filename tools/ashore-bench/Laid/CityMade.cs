// A city made from its recipe and asked what it promises (#1794): `ashorelaid.dll city-made <recipe.json> <folder> [--seed n] [--seeds k]` lays it, writes its plan and its districts with their reasons for tools/cities/sheet.py, and table.json, each promise kept or what is wrong and where. With several seeds it lays each, says how they compare and keeps the best: the fewest things wrong, then the fullest core and the most of it seen from the sea.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class CityMade
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static int Said(string file, string folder, int seed, int seeds, string town = null)
    {
        CityRecipe recipe;
        try
        {
            recipe = FreshScene.RecipeOf(file);
        }
        catch (RecipeMistake wrong)
        {
            Console.WriteLine(wrong.Message);
            return 2;
        }
        Directory.CreateDirectory(folder);
        if (seed == 0) seed = recipe.seed;
        var made = new (int seed, CityPromises said, string broke, double took)[seeds];
        Parallel.For(0, seeds, new ParallelOptions { MaxDegreeOfParallelism = 3 }, k =>
        {
            var clock = Stopwatch.StartNew();
            try
            {
                made[k] = (seed + k, new CityPromises(FreshScene.Laid(seed + k, "fresh", recipe).fresh), null, clock.Elapsed.TotalSeconds);
            }
            catch (Exception e) when (seeds > 1)
            {
                made[k] = (seed + k, null, e.Message, clock.Elapsed.TotalSeconds);
            }
        });
        if (made.All(m => m.said == null))
        {
            foreach (var m in made) Console.WriteLine($"seed {m.seed}: no city can be laid: {m.broke}");
            return 2;
        }
        var best = made.Where(m => m.said != null).OrderBy(m => Badness(m.said)).First();
        foreach (var m in made)
            Console.WriteLine(m.said == null ? $"seed {m.seed}: no city can be laid: {m.broke}" : string.Format(Inv, "seed {0}: {1} homes, {2} wrong, the core {3:0} in 100 full, {6:0} in 100 seen from the sea over {7:0} m; laid in {4:0.0} s{5}", m.seed, m.said.city.plots.Houses, m.said.Wrong, m.said.full * 100f, m.took, seeds > 1 && m.seed == best.seed ? "   <- the best" : "", m.said.seen * 100f, m.said.climbs));
        var city = best.said.city;
        if (town != null)
        {
            var asked = CityRecipes.KeptTown(recipe.kind, town);
            var clock = Stopwatch.StartNew();
            var one = CityTowns.Lay(city, new[] { asked }, best.seed).FirstOrDefault();
            if (one == null)
            {
                Console.WriteLine(string.Join("; ", city.Plan.absent));
                return 2;
            }
            var its = new CityPromises(one.laid);
            Console.WriteLine(string.Format(Inv, "{0}, {1}, {2:0} m from the city's market; laid in {3:0.0} s", asked.name, one.site.found, one.site.fromTheCity, clock.Elapsed.TotalSeconds));
            (best, city, recipe) = ((best.seed, its, null, 0.0), one.laid, asked);
        }
        Maps.Write(folder, best.seed, city.ways);
        Maps.Level(folder, "7", city.level, city.streets, city.plots);
        if (city.Plan.above is { } above) File.WriteAllText(Path.Combine(folder, "above.json"), Above(above));
        string S(string s) => "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
        var o = new StringBuilder($"{{\"seed\":{best.seed},\"kind\":{S(recipe.kind)},\"name\":{S(recipe.name)},\"theme\":{S(recipe.theme)},\"hour\":{recipe.evening.hour.ToString(Inv)},\"pans\":{city.plots.pans.Count},\"town\":{(town != null ? 1 : 0)},\"rock\":{(recipe.ground.rock ? 1 : 0)},\"above\":{(city.Plan.above != null ? 1 : 0)},\"wrong\":{best.said.Wrong},\"full\":{best.said.full.ToString("0.000", Inv)},\"promises\":[");
        o.Append(string.Join(",", best.said.all.Select(p => $"{{\"name\":{S(p.name)},\"found\":{S(p.found ?? "")},\"wrong\":[{string.Join(",", p.wrong.Select(S))}]}}")));
        File.WriteAllText(Path.Combine(folder, "table.json"), o.Append("]}").ToString());
        return 0;
    }

    static string Above(CityAbove c)
    {
        string P(Vector3 p) => string.Format(Inv, "[{0:0.0},{1:0.0}]", p.x, p.z);
        return "{\"decks\":[" + string.Join(",", c.Decks().Select(k => string.Format(Inv, "[{0},{1:0.0},{2},{3:0.0}]", P(c.Deck(k).at).Trim('[', ']'), c.Deck(k).round + c.wide, c.Stair(k) ? 1 : 0, c.DeckUp(k)))) + "],\"spans\":[" + string.Join(",", c.spans.Select(s => $"[{P(s.a)},{P(s.b)}]")) + "],\"rooms\":[" + string.Join(",", c.rooms.Select(r => P(r.at))) + $"],\"queen\":{P(new Vector3(c.queenAt.x, 0f, c.queenAt.y))},\"reach\":{CityAbove.HerReach.ToString(Inv)}}}";
    }

    static float Badness(CityPromises said) => said.Wrong - said.full - said.seen * 0.7f - (said.city.level.Recipe.terraces.climbs > 0f ? said.climbs * said.seen * 0.008f : 0f);
}
