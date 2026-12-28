// A city of hulks made from its recipe and asked what it promises (#1794): `ashorelaid.dll hulks-made <recipe.json> <folder> [--seed n] [--seeds k]` lays it, writes its plan, its depths and its reasons for tools/cities/hulks.py, and table.json. With several seeds each is said in a line and the best is kept.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class HulkMade
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static string S(string s) => "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";

    static string N(float v) => v.ToString("0.00", Inv);

    static string P(Vector2 p) => $"[{N(p.x)},{N(p.y)}]";

    public static int Said(string file, string folder, int seed, int seeds)
    {
        HulkRecipe recipe;
        try
        {
            recipe = HulkScene.RecipeOf(file);
        }
        catch (RecipeMistake wrong)
        {
            Console.WriteLine(wrong.Message);
            return 2;
        }
        Directory.CreateDirectory(folder);
        if (seed == 0) seed = recipe.seed;
        var made = new (int seed, HulkPromises said, string broke)[seeds];
        Parallel.For(0, seeds, new ParallelOptions { MaxDegreeOfParallelism = 3 }, k =>
        {
            try
            {
                made[k] = (seed + k, new HulkPromises(HulkScene.Laid(seed + k, recipe).city), null);
            }
            catch (Exception e) when (seeds > 1)
            {
                made[k] = (seed + k, null, e.Message);
            }
        });
        foreach (var m in made)
            Console.WriteLine(m.said == null ? $"seed {m.seed}: no city can be laid: {m.broke}" : string.Format(Inv, "seed {0}: {1} homes, {2} wrong; {3:0.00} m of swell of {4:0.0}, {5:0} m to the shore", m.seed, m.said.city.pack.Homes, m.said.Wrong, m.said.city.place.swell, m.said.city.place.openly, m.said.city.place.shore));
        var best = made.Where(m => m.said != null).OrderBy(m => m.said.Wrong + m.said.city.place.swell).First();
        Written(folder, best.seed, best.said);
        return 0;
    }

    static void Written(string folder, int seed, HulkPromises said)
    {
        var city = said.city;
        var recipe = city.recipe;
        var plan = city.Plan;
        var tierOf = city.pack.moored.ToDictionary(m => m.ship, m => m.tier);
        var o = new StringBuilder($"{{\"seed\":{seed},\"kind\":{S(recipe.kind)},\"name\":{S(recipe.name)},\"hour\":{N(recipe.evening)},\"swell\":{N(city.place.swell)},\"wrong\":{said.Wrong},\"promises\":[");
        o.Append(string.Join(",", said.all.Select(p => $"{{\"name\":{S(p.name)},\"found\":{S(p.found ?? "")},\"wrong\":[{string.Join(",", p.wrong.Select(S))}]}}")));
        File.WriteAllText(Path.Combine(folder, "table.json"), o.Append("]}").ToString());
        o = new StringBuilder("{");
        o.Append($"\"wind\":{P(LocalWay(city, -city.land.weatherFrom))},\"basin\":{P(city.pack.basin)},\"berth\":{P(city.pack.berth)},\"crest\":{N(recipe.pack.crest)},\"half\":{N(recipe.pack.half)},");
        o.Append($"\"parts\":[{string.Join(",", recipe.parts.Select(p => $"{{\"name\":{S(p.name)},\"why\":{S(p.why)},\"paint\":[{string.Join(",", p.paint.Select(N))}]}}"))}],");
        o.Append($"\"tiers\":[{string.Join(",", recipe.tiers.Select(t => $"{{\"name\":{S(t.name)},\"row\":{S(t.row)},\"why\":{S(t.why)},\"ships\":{S(t.ships.ToString())}}}"))}],");
        o.Append($"\"ways\":[{string.Join(",", plan.ways.Select(w => $"{{\"name\":{S(w.name)},\"kind\":{S(w.kind.ToString())},\"half\":{N(w.half)},\"line\":[{string.Join(",", w.line.Select(P))}]}}"))}],");
        o.Append($"\"ships\":[{string.Join(",", plan.buildings.Select(b => $"{{\"name\":{S(b.household.name)},\"kit\":{S(b.kit)},\"tier\":{S(tierOf[b.household.name])},\"at\":{P(b.at)},\"front\":{P(b.front * 100f)},\"wide\":{N(b.wide)},\"deep\":{N(b.deep)},\"mast\":{N(b.rise)},\"side\":{(b.kit == HulkLandingKit.Broadside ? b.mirrored ? 1 : -1 : 0)},\"door\":{P(HulkLanding.DoorOf(b))}}}"))}],");
        o.Append($"\"yards\":[{string.Join(",", city.pack.yards.Select(y => $"{{\"name\":{S(y.name)},\"kind\":{S(y.kind.ToString())},\"half\":{N(y.kind == HulkYardKind.Green ? 3.6f : y.way.half)},\"line\":[{P(y.kind == HulkYardKind.Green ? y.way.line[1] + (y.way.line[0] - y.way.line[1]) * 1.12f : y.way.line[0])},{P(y.way.line[1])}]}}"))}],");
        o.Append($"\"boats\":[{string.Join(",", plan.boats.Select(b => $"[{N(b.at.x)},{N(b.at.y)},{N(b.turn)}]"))}],");
        o.Append("\"depth\":[");
        const int across = 90, along = 110;
        for (int j = 0; j < along; j++)
            for (int i = 0; i < across; i++) o.Append(i + j > 0 ? "," : "").Append(N(city.water.Under(city.place.World(new Vector2(120f + i * 4f, 100f + j * 4f)))));
        File.WriteAllText(Path.Combine(folder, "city.json"), o.Append($"],\"depthAt\":[120,100,4,{across},{along}]}}").ToString());
    }

    static Vector2 LocalWay(HulkCity city, Vector2 world) => city.place.Local(city.place.at + world) - HulkLanding.FlagAt;
}
