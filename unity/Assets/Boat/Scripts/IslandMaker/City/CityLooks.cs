using System.Collections.Generic;
using UnityEngine;

// The great cities' looks (C31, D18, D37): each a building kit look named for one entry of its own biome (a stone or a plant in Natures, a ground in Biomes, a good the biome trades, or a thing its people make from them: the bone city's split drying fish and soot, the user's 2026-11-27), painted as one of the kit's looks (Paint, a KitLook's name) and coloured with that entry's own colour, never one of its own; and the kit's few looks every city shares (a doorway's dark, rope, cloth, sail). A city builds only from its own looks and the shared ones.
public enum LookSource { Stone, Ground, Plant, Good, Made }

public sealed class CityLook
{
    public readonly string id, city, biome, entry, paint;
    public readonly LookSource source;

    public CityLook(string city, string name, string biome, LookSource source, string entry, string paint)
    {
        id = city + "." + name;
        this.city = city;
        this.biome = biome;
        this.source = source;
        this.entry = entry;
        this.paint = paint;
    }

    public string Name => id.Substring(city.Length + 1);

    public Color Colour => CityLooks.ColourOf(biome, source, entry);
}

public static class CityLooks
{
    public const string Opening = "kit.opening", Window = "kit.window", Glow = "kit.glow", SmokeHole = "kit.smokehole", Rope = "kit.rope", Cloth = "kit.cloth", SailLook = "kit.sail";
    public const string WornPlank = "kit.wornplank", Tarred = "kit.tarred", FreshPlank = "kit.freshplank", Stone = "kit.stone";
    public static readonly string[] Shared = { Opening, Rope, Cloth, SailLook, WornPlank, Tarred, FreshPlank, Stone };

    const LookSource St = LookSource.Stone, Gr = LookSource.Ground, Pl = LookSource.Plant, Gd = LookSource.Good, Md = LookSource.Made;

    static CityLook L(string city, string name, string biome, LookSource source, string entry, string paint) => new CityLook(city, name, biome, source, entry, paint);

    public static readonly CityLook[] All =
    {
        L("chalk", "flint", "downs", St, "flint nodules", "Stone"),
        L("chalk", "chalk", "downs", St, "chalk", "Stone"),
        L("chalk", "sarsen", "downs", St, "sarsen stones", "Stone"),
        L("chalk", "oak", "downs", Pl, "oak", "FreshPlank"),
        L("chalk", "ash", "downs", Pl, "ash", "Pole"),
        L("chalk", "straw", "downs", Gr, "wheat", "Thatch"),
        L("chalk", "wool", "downs", Gd, "wool", "Cloth"),

        L("cone", "lava", "cone", St, "ropy lava", "Stone"),
        L("cone", "clinker", "cone", St, "clinker lava", "Stone"),
        L("cone", "pumice", "cone", St, "pumice", "Stone"),
        L("cone", "ohia", "cone", Pl, "ohia", "FreshPlank"),
        L("cone", "treefern", "cone", Pl, "tree fern", "Log"),
        L("cone", "fern", "cone", Pl, "pioneer fern", "Thatch"),
        L("cone", "sulphur", "cone", St, "sulphur crust", "Resin"),
        L("cone", "obsidian", "cone", Gd, "obsidian", "Shell"),

        L("salt", "saltblock", "salt", St, "salt crust", "Stone"),
        L("salt", "pillar", "salt", St, "salt pillars", "Stone"),
        L("salt", "gypsum", "salt", St, "gypsum crystals", "Shell"),
        L("salt", "saltsand", "salt", St, "white salt sand", "Earth"),
        L("salt", "datepalm", "salt", Pl, "date palm", "Log"),
        L("salt", "saltbush", "salt", Pl, "saltbush", "Mat"),
        L("salt", "pink", "salt", Gd, "pink pigment", "Cloth"),

        L("bone", "rib", "whalefall", St, "rib arches", "Shell"),
        L("bone", "vertebra", "whalefall", St, "vertebra boulders", "Stone"),
        L("bone", "bonesand", "whalefall", St, "bone sand", "Earth"),
        L("bone", "shingle", "whalefall", St, "grey shingle", "Stone"),
        L("bone", "baleen", "whalefall", Gd, "baleen", "Mat"),
        L("bone", "kelp", "whalefall", Pl, "kelp forest", "Thatch"),
        L("bone", "rye", "whalefall", Pl, "beach rye", "Mat"),
        L("bone", "fish", "whalefall", Md, "split drying fish", "Shell"),
        L("bone", "soot", "whalefall", Md, "soot", "Earth"),

        L("giant", "scale", "giant", Gd, "giant's scale", "Shell"),
        L("giant", "pearl", "giant", Gd, "barnacle pearl", "Shell"),
        L("giant", "weed", "giant", Pl, "weed meadow", "Mat"),
        L("giant", "thicket", "giant", Pl, "back thicket", "Pole"),
        L("giant", "barnacle", "giant", St, "barnacle shore", "Stone"),

        L("stilt", "mangrove", "mangrove", Pl, "red mangrove", "Log"),
        L("stilt", "blackwood", "mangrove", Pl, "black mangrove", "WornPlank"),
        L("stilt", "nipa", "mangrove", Pl, "nipa palm", "Thatch"),
        L("stilt", "mud", "mangrove", St, "grey mud", "Earth"),
        L("stilt", "shell", "mangrove", St, "shell banks", "Shell"),
        L("stilt", "tannin", "mangrove", Gd, "tannin bark", "Cloth"),
        L("stilt", "wax", "mangrove", Gd, "honey", "Resin"),

        L("cap", "capflesh", "fungus", Pl, "giant cap", "Earth"),
        L("cap", "shelf", "fungus", Pl, "shelf fungus", "FreshPlank"),
        L("cap", "puffball", "fungus", Pl, "puffball", "Cloth"),
        L("cap", "glowmoss", "fungus", Pl, "glow moss", "Mat"),
        L("cap", "tuff", "fungus", St, "soft tuff", "Stone"),
        L("cap", "lilac", "fungus", St, "lilac sand", "Earth"),
        L("cap", "dye", "fungus", Gd, "dye", "Cloth"),
        L("cap", "lantern", "fungus", Gd, "lantern cap", "Shell"),

        L("rookery", "guano", "birdmount", St, "guano-white rock", "Stone"),
        L("rookery", "basalt", "birdmount", St, "basalt boulders", "Stone"),
        L("rookery", "burrow", "birdmount", St, "burrow earth", "Earth"),
        L("rookery", "tussock", "birdmount", Pl, "tussock grass", "Thatch"),
        L("rookery", "scrub", "birdmount", Pl, "low scrub", "Pole"),
        L("rookery", "feather", "birdmount", Gd, "feathers", "Cloth"),
        L("rookery", "egg", "birdmount", Gd, "seabird egg", "Shell"),
    };

    static readonly Dictionary<string, CityLook> byId = Index();

    static Dictionary<string, CityLook> Index()
    {
        var d = new Dictionary<string, CityLook>();
        foreach (var l in All) d[l.id] = l;
        return d;
    }

    public static CityLook Of(string id) => byId.TryGetValue(id, out var l) ? l : null;

    public static bool IsShared(string id) => System.Array.IndexOf(Shared, id) >= 0;

    public static bool Known(string id) => IsShared(id) || byId.ContainsKey(id);

    public static List<CityLook> For(string city) => new List<CityLook>(System.Array.FindAll(All, l => l.city == city));

    public static Biome BiomeOf(string id) => System.Array.Find(Biomes.All, b => b.id == id);

    public static bool Has(string biome, LookSource source, string entry)
    {
        var n = Natures.All;
        foreach (var nature in n)
        {
            if (nature.biome != biome) continue;
            switch (source)
            {
                case LookSource.Stone: return nature.stones.Exists(s => s.name == entry);
                case LookSource.Plant: return nature.Plant(entry) != null && nature.Plant(entry).colour.a > 0f;
                case LookSource.Good: return nature.goods.ContainsKey(entry) && System.Array.IndexOf(BiomeOf(biome).goods, entry) >= 0;
                case LookSource.Made: return nature.made.ContainsKey(entry);
                default: return Ground(BiomeOf(biome), entry) != null;
            }
        }
        return false;
    }

    static GroundLook Ground(Biome b, string entry)
    {
        if (b == null) return null;
        foreach (var g in new[] { b.beach, b.low, b.mid, b.high, b.cliff, b.lake, b.road, b.hedge })
            if (g != null && g.name == entry) return g;
        foreach (var g in b.Crops)
            if (g.name == entry) return g;
        return null;
    }

    public static Color ColourOf(string biome, LookSource source, string entry)
    {
        var n = Natures.Of(biome);
        switch (source)
        {
            case LookSource.Stone: return n.stones.Find(s => s.name == entry).colour;
            case LookSource.Plant: return n.Plant(entry).colour;
            case LookSource.Good: return n.goods[entry];
            case LookSource.Made: return n.made[entry];
            default: return Ground(BiomeOf(biome), entry).colour;
        }
    }
}
