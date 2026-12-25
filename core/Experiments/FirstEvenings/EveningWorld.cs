// One seed's sea round home as the evenings need it: home, the wreck cay, the forest island and every made island within WithinKm, each with its biome's goods, its peak, the people its own sites hold (a city, a small village, a farmstead, a hermit, by the island maker's plan) and its name; read from the game's own island maker once and kept in the ignored .cache folder under the island maker's fingerprint, as laying a seed's sites takes seconds.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class Isle
{
    public int key;
    public Vector2 centre;
    public float land, peak;
    public string biome, name, draw = "", theme = "", folk = "", legend = "";
    public SettlementKind? people;

    public Biome Biome => Array.Find(Biomes.All, b => b.id == biome);

    public bool HandMade => key == EveningWorld.HomeKey || key == EveningWorld.WreckKey || key == EveningWorld.ForestKey;

    public string[] Goods => key == EveningWorld.HomeKey ? new[] { "flax", "coconut", "salted fish" } : key == EveningWorld.ForestKey ? new[] { "timber", "resin" } : key == EveningWorld.WreckKey ? new[] { "coconut" } : Biome.goods;
    public string[] Fish => key == EveningWorld.HomeKey ? new[] { "parrotfish", "reef snapper" } : key == EveningWorld.ForestKey ? new[] { "reef snapper" } : key == EveningWorld.WreckKey ? new[] { "parrotfish" } : Biome.fish;
    public string[] Hunts => HandMade ? Array.Empty<string>() : Biome.hunts;
    public string[] Wrecks => HandMade ? Array.Empty<string>() : Biome.wrecks;
}

public sealed class EveningWorld
{
    public const float WithinKm = 26f;
    public const int WreckKey = 1, ForestKey = 2;
    public static readonly int HomeKey = IslandRecipe.Key(0, 0);

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static string folder;

    public static float roundTheCityKm, seaKm;

    public int seed, city;
    public readonly List<Isle> isles = new();

    public Isle At(int key) => isles.Find(i => i.key == key);

    static string Folder()
    {
        if (folder != null) return folder;
        var root = IslandsKeptInTheCore.Root();
        folder = Path.Combine(root, ".cache", seaKm > 0f ? $"second-evenings-{seaKm:0}" : roundTheCityKm > 0f ? "evenings-to-the-ship" : "first-evenings", IslandsKeptInTheCore.FingerprintOf(root));
        Directory.CreateDirectory(folder);
        return folder;
    }

    public static EveningWorld Of(int seed)
    {
        var file = Path.Combine(Folder(), $"{seed}.txt");
        if (File.Exists(file)) return Read(seed, File.ReadAllLines(file));
        var w = Make(seed);
        var part = file + "." + Environment.ProcessId;
        File.WriteAllLines(part, w.Lines());
        File.Move(part, file, true);
        return w;
    }

    static EveningWorld Make(int seed)
    {
        var w = new EveningWorld { seed = seed };
        IslandPlan home = IslandPlan.Home(seed), wreck = IslandPlan.Wreck(seed), forest = IslandPlan.Forest(seed);
        w.isles.Add(new Isle { key = HomeKey, centre = home.centre, land = home.radius, peak = home.peak, biome = "palms", name = "home", people = SettlementKind.Village });
        w.isles.Add(new Isle { key = WreckKey, centre = wreck.centre, land = wreck.radius, peak = wreck.peak, biome = "palms", name = "the wreck cay" });
        w.isles.Add(new Isle { key = ForestKey, centre = forest.centre, land = forest.radius, peak = forest.peak, biome = "pines", name = "the forest island" });
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
        var sites = WorldSites.Make(seed, placed);
        bool Within(PlacedIsland p, Vector2 of, float km) => World.Distance(p.centre, of) < km * 1000f;
        var cities = placed.Where(p => sites.GrantOf(p) == SiteGrant.City && Within(p, World.HomeCentre, WithinKm)).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).Take(1).ToList();
        var near = placed.Where(p => Within(p, World.HomeCentre, Math.Max(WithinKm, seaKm)) || cities.Exists(c => Within(p, c.centre, roundTheCityKm))).OrderBy(p => p.key).ToList();
        var made = new Isle[near.Count];
        Parallel.For(0, near.Count, k => made[k] = Made(seed, near[k], sites));
        w.isles.AddRange(made);
        if (seaKm > 0f) Storied(w, placed, sites);
        w.city = made.Where(i => i.people == SettlementKind.City && World.Distance(i.centre, World.HomeCentre) < WithinKm * 1000f).OrderBy(i => World.Distance(i.centre, World.HomeCentre)).Select(i => i.key).FirstOrDefault(-1);
        return w;
    }

    static void Storied(EveningWorld w, List<PlacedIsland> placed, WorldSites sites)
    {
        var towns = placed.Where(p => sites.GrantOf(p) == SiteGrant.City).ToList();
        foreach (var p in placed)
        {
            var i = w.At(p.key);
            if (i == null || i.HandMade) continue;
            i.folk = sites.ThemeOf(towns.OrderBy(t => World.Distance(t.centre, p.centre)).First().key)?.id ?? "";
            i.legend = p.key == sites.dinosaurKey ? "dinosaurs" : RocIsland.Has(p, sites.GrantOf(p), LegendSettings.Default) ? "the great shadow" : UnicornIsland.Has(p, sites.GrantOf(p), LegendSettings.Default) ? "the glowing tracks" : "";
        }
    }

    static Isle Made(int seed, PlacedIsland p, WorldSites sites)
    {
        var isle = new Isle { key = p.key, centre = World.Near(p.centre, World.HomeCentre), land = p.recipe.LandReach, peak = p.recipe.peak, biome = p.recipe.biome.id, name = sites.NameOf(p.key) };
        if (sites.GrantOf(p) == SiteGrant.City)
        {
            isle.people = SettlementKind.City;
            isle.theme = sites.ThemeOf(p.key)?.id ?? "";
            isle.draw = "a city with a port";
            return isle;
        }
        var (_, plan) = IslandsKeptInTheCore.Settled(seed, p, sites.GrantOf(p), sites.OrderOf(p));
        isle.draw = plan.draw?.type.name ?? "";
        foreach (var s in plan.sites)
        {
            var kind = KindOf(s.type);
            if (kind != null && (isle.people == null || kind > isle.people)) isle.people = kind;
        }
        return isle;
    }

    static SettlementKind? KindOf(SiteType t)
    {
        if (t.kind != SiteKind.Settlement) return null;
        if (t.tier == SiteTier.Great) return SettlementKind.GreatSite;
        return t.id switch { "village" => SettlementKind.SmallVillage, "farmstead" => SettlementKind.Farmstead, "hermit" => SettlementKind.Hermit, _ => null };
    }

    IEnumerable<string> Lines()
    {
        yield return city.ToString(Inv);
        foreach (var i in isles)
            yield return string.Join("|", i.key.ToString(Inv), i.centre.x.ToString("R", Inv), i.centre.y.ToString("R", Inv), i.land.ToString("R", Inv), i.peak.ToString("R", Inv), i.biome, i.name, i.draw, i.theme, i.people?.ToString() ?? "", i.folk, i.legend);
    }

    static EveningWorld Read(int seed, string[] lines)
    {
        var w = new EveningWorld { seed = seed, city = int.Parse(lines[0], Inv) };
        foreach (var line in lines.Skip(1))
        {
            var f = line.Split('|');
            w.isles.Add(new Isle
            {
                key = int.Parse(f[0], Inv),
                centre = new Vector2(float.Parse(f[1], Inv), float.Parse(f[2], Inv)),
                land = float.Parse(f[3], Inv),
                peak = float.Parse(f[4], Inv),
                biome = f[5],
                name = f[6],
                draw = f[7],
                theme = f[8],
                people = f[9].Length == 0 ? null : Enum.Parse<SettlementKind>(f[9]),
                folk = f.Length > 10 ? f[10] : "",
                legend = f.Length > 11 ? f[11] : "",
            });
        }
        return w;
    }
}
