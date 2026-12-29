// A new city's recipe begun (#1794, brief 508): `ashorelaid.dll city-new <kind> <theme or kit> <the recipe to copy> <file>` copies the recipe of a city on the same sort of ground and puts the new kit's own names in it: its houses, its great building, its shops by the market, its stores and landings by the quay, its works where the smoke goes, and the things its kit can stand in a street, so the first laying meets no name that is not there. What only a person can say, why each part lies where it does, is left as it was copied, for them to write.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

public static class CityStarted
{
    static readonly string[] Outdoors = { "well-head", "bench", "lamp post", "trough", "bollard", "handcart", "woodpile", "water butt", "washing line", "fish rack", "net rack", "boat drawn up", "rain barrel", "mooring post" };

    public static int Said(string kind, string theme, string from, string file)
    {
        var of = CityThemes.All.FirstOrDefault(t => t.id == theme) ?? CityThemes.All.FirstOrDefault(t => CityThemes.KitOf(t)?.id == theme);
        if (of == null)
        {
            Console.WriteLine($"no city theme or kit is called {theme}; there are {string.Join(", ", CityThemes.All.Select(t => CityThemes.KitOf(t) is { } k && k.id != t.id ? $"{t.id} (its kit {k.id})" : CityThemes.KitOf(t) == null ? $"{t.id} (no kit yet)" : t.id))}");
            return 2;
        }
        if (CityThemes.KitOf(of) == null)
        {
            Console.WriteLine($"{of.name} has no kit yet: its houses must be drawn first");
            return 2;
        }
        var r = JsonNode.Parse(File.ReadAllText(from)).AsObject();
        var types = of.buildings;
        (r["kind"], r["theme"], r["name"], r["seed"]) = (kind, of.id, char.ToUpperInvariant(kind[0]) + kind.Substring(1), 1);
        Part(r, "land")["biome"] = of.home;
        var homes = new JsonArray();
        foreach (var t in types.Where(t => t.role == BuildingRole.House)) homes.Add(Sized(t, false));
        foreach (var t in types.Where(t => t.role == BuildingRole.PoorHouse)) homes.Add(Sized(t, true));
        Part(r, "houses")["kinds"] = homes;
        if (types.FirstOrDefault(t => t.role == BuildingRole.Great) is { } great)
        {
            Part(r, "great")["type"] = great.name;
            Part(r, "great")["wide"] = great.width;
            Part(r, "great")["deeps"] = new JsonArray(great.depth, MathF.Round(great.depth * 0.8f), MathF.Round(great.depth * 0.65f));
        }
        var trades = new JsonArray();
        foreach (var t in types)
        {
            string near = t.role switch { BuildingRole.Shop => "market", BuildingRole.Store => "quay", BuildingRole.Works => t.zone == CityZone.Waterfront ? "quay" : "works", BuildingRole.Sacred => "new town", _ => null };
            if (near != null) trades.Add(new JsonObject { ["type"] = t.name, ["near"] = near, ["wide"] = t.width, ["deep"] = t.depth });
        }
        r["trades"] = trades;
        r.Remove("high");
        var stands = Outdoors.Where(k => CityRecipes.HasThing(of, k)).Concat(CityThemes.KitOf(of).furniture.Select(f => f.name).Where(k => CityRecipes.HasThing(of, k))).Distinct().ToList();
        JsonArray Some(params int[] which) => new(which.Where(k => k < stands.Count).Select(k => (JsonNode)stands[k]).ToArray());
        var things = Part(r, "things");
        (things["poor"], things["doors"], things["shore"], things["shrine"]) = (Some(2, 3, 4), Some(1, 2, 3), Some(1, 3, 4), stands.FirstOrDefault());
        if (things.ContainsKey("afloat")) things["afloat"] = stands.FirstOrDefault();
        File.WriteAllText(file, r.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }) + "\n");
        Console.WriteLine($"{file}: begun from {Path.GetFileName(from)} with the kit of {of.name}; it can stand in a street: {string.Join(", ", stands)}");
        Console.WriteLine("Now say in it, in this order: the city's name, its land, and of each district and way why it lies there.");
        return 0;
    }

    static JsonObject Part(JsonObject r, string name)
    {
        if (r[name] is not JsonObject) r[name] = new JsonObject();
        return r[name].AsObject();
    }

    static JsonObject Sized(BuildingType t, bool poor)
    {
        var one = new JsonObject { ["type"] = t.name, ["wide"] = t.width, ["deep"] = t.depth };
        if (poor) one["poor"] = true;
        return one;
    }
}
