using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// The recipe of a city of lashed hulks (#1794): what makes one such city itself, every value with its default, what it is and its bounds (Held); read by HulkRecipeRead. Kept apart from the land cities' recipes in Resources/HulkRecipes, for its planner asks for water and not for ground.
public enum HulkRank { Fine, Lived, Halves, Gutted }

public sealed class HulkRecipe
{
    [Held("the recipe's own short name")] public string kind = "hulks";
    [Held("the city's name")] public string name = "Magoth";
    [Held("which island of its land", 0, 1000000)] public int seed = 1;
    [Held("the island it lies off")] public LandRecipe land = new();
    [Held("the water it wants")] public HulkWaterRecipe water = new();
    [Held("how the ships lie together")] public HulkPackRecipe pack = new();
    [Held("the rows of ships, from the weather to the lee")] public HulkTierRecipe[] tiers = Array.Empty<HulkTierRecipe>();
    [Held("the quiet water inside, a square for small boats")] public HulkBasinRecipe basin = new();
    [Held("works on ships of their own, downwind")] public string[] works = { "the tar boiler", "the smokehouse", "the net loft" };
    [Held("what has a ship of its own by the landing")] public string[] trades = { "the inn", "the chandler's hull", "the salvage seller's hull", "the rope seller's hull", "the cook's hull" };
    [Held("the parts of the city, each with its reason")] public HulkPartRecipe[] parts = Array.Empty<HulkPartRecipe>();
    [Held("the hour of the evening pictures", 16, 22)] public float evening = 18.2f;

    public const string Folder = "HulkRecipes";

    public HulkTierRecipe[] Toward(bool lee) => tiers.Where(t => t.lee == lee).ToArray();

    public static HulkRecipe Of(string text, string file = "the recipe")
    {
        var r = HulkRecipeRead.Of(text, file, Checked);
        return r;
    }

    static void Checked(HulkRecipe r, List<string> wrong)
    {
        if (r.tiers.Count(t => !t.lee) < 2) wrong.Add("\"tiers\": a city of hulks needs two rows or more to the weather side of its flagship");
        if (!r.tiers.Any(t => t.lee)) wrong.Add("\"tiers\": none lies in the lee (\"lee\": true), and the landing is behind the last of those");
        foreach (var t in r.tiers)
        {
            if (string.IsNullOrWhiteSpace(t.name) || string.IsNullOrWhiteSpace(t.row)) wrong.Add("\"tiers\": every row of ships has its \"name\" and the \"row\" its sterns open on");
            if (string.IsNullOrWhiteSpace(t.why)) wrong.Add($"\"tiers\": {t.name} does not say why it lies there");
        }
        if (Biomes.All.All(b => b.id != r.land.biome)) wrong.Add($"\"land.biome\": no kind of island is called \"{r.land.biome}\"");
        foreach (string w in r.works.Concat(r.trades))
            if (HulkLanding.Plan.buildings.All(b => b.household.name != w)) wrong.Add($"no ship is known as \"{w}\"; the works and trades are named as the hulk landing's are");
        foreach (var p in r.parts)
            if (p.paint.Length != 3 || string.IsNullOrWhiteSpace(p.why)) wrong.Add($"\"parts\": {p.name} wants its reason and a paint of three numbers");
    }

    public static HulkRecipe Kept(string kind)
    {
        foreach (string start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
            for (var up = new DirectoryInfo(start); up != null; up = up.Parent)
            {
                string file = Path.Combine(up.FullName, "unity/Assets/Resources", Folder, kind + ".json");
                if (File.Exists(file)) return Of(File.ReadAllText(file), kind + ".json");
            }
        throw new FileNotFoundException($"no recipe {kind}.json in Resources/{Folder}");
    }
}

public sealed class HulkWaterRecipe
{
    [Held("metres of water under the greatest ship", 5, 14)] public float deepest = 6.5f;
    [Held("metres of water under every other", 2, 10)] public float deep = 4.5f;
    [Held("metres of water at the landing, for a ship to come alongside", 3, 10)] public float ships = 5f;
    [Held("the open sea's swell there on a day of strong wind, metres from trough to crest", 0.5f, 6)] public float swell = 2.4f;
    [Held("how long that swell is, metres", 30, 250)] public float length = 70f;
    [Held("the most of it the place may still feel, metres", 0.2f, 3)] public float most = 1.24f;
}

public sealed class HulkPackRecipe
{
    [Held("how round the rows are: the metres to the point their crests come from", 200, 2000)] public float crest = 460f;
    [Held("half the length of a common row, metres", 40, 140)] public float half = 78f;
    [Held("how unlike the rows' ends are, metres", 0, 25)] public float ragged = 9f;
    [Held("half the main street's width", 1.5f, 4)] public float street = 2.35f;
    [Held("half a row's width", 1.2f, 3)] public float row = 1.9f;
    [Held("half the narrowest lane's width", 0.7f, 1.6f)] public float lane = 0.88f;
    [Held("half the width of the walk round the outside", 0.9f, 2)] public float walk = 1.25f;
    [Held("half the landing's width", 2, 6)] public float quay = 3.4f;
    [Held("metres from one lane to the next along a row", 20, 80)] public float lanes = 32f;
    [Held("metres from the main street to the middle of the breaking yard, on the side the smoke goes; 0 for none", 0, 60)] public float yard;
    [Held("metres between two ships lashed side by side", 0.3f, 1.2f)] public float gap = 0.5f;
}

public sealed class HulkTierRecipe
{
    [Held("the row of ships' name")] public string name;
    [Held("the way its sterns open on")] public string row;
    [Held("whose ships: fine, lived, halves or gutted")] public HulkRank ships = HulkRank.Lived;
    [Held("on the lee side of the flagship")] public bool lee;
    [Held("half its length; 0 the pack's own", 0, 160)] public float half;
    [Held("where the main street runs through it, metres to the side; far out for none", -60, 200)] public float street = 200f;
    [Held("the main street runs through a ship there, in at her stern and out at her bow")] public bool through;
    [Held("the share of its ships that still carry a mast", 0, 1)] public float masts = 0.45f;
    [Held("homes in each ship", 1, 6)] public int homes = 2;
    [Held("berths kept for everybody")] public HulkYardRecipe[] yards = Array.Empty<HulkYardRecipe>();
    [Held("why it lies there")] public string why;
}

public sealed class HulkYardRecipe
{
    [Held("its name")] public string name;
    [Held("a green, a deck for play, or gardens")] public HulkYardKind kind;
    [Held("how far along the row, from its one end at -1 to the other at 1", -1, 1)] public float at;
}

public sealed class HulkBasinRecipe
{
    [Held("metres along the row; 0 for none", 0, 70)] public float wide = 42f;
    [Held("metres from the main street to its near side", 8, 60)] public float off = 17f;
    [Held("half the width of the boats' way in", 2, 6)] public float mouth = 3.6f;
}

public sealed class HulkPartRecipe
{
    [Held("the part's name")] public string name;
    [Held("why it lies there")] public string why;
    [Held("its colour on the plan, red, green and blue from 0 to 1", 0, 1)] public float[] paint = { 0.5f, 0.5f, 0.5f };
}
