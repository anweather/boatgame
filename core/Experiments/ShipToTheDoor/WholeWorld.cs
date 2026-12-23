// One seed's whole sea for a crew that has the ship: every one of its some 540 islands (ground, size, peak, name), its five great cities and their kinds, its great places, and the Evening Door; who lives on an island and what draws the eye there read from the island maker's own site plan for those within SettledRoundHome of home and SettledRoundACity of a city, as laying all of them takes minutes a seed (the rest stand with their ground and nobody told of). Kept in the ignored .cache folder under the island maker's fingerprint. The raft's sea of the study before (EveningWorld) is cut out of it by that study's own rule.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class WholeWorld
{
    public const float SettledRoundHome = 26000f, SettledRoundACity = 13000f, RaftsSeaRoundHome = 26000f, RaftsSeaRoundTheCity = 9000f;
    public const int DoorKey = 4;
    public const string Great = "a great place";

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static string folder;

    public int seed;
    public readonly List<Isle> isles = new();
    public readonly HashSet<int> settled = new();

    public IEnumerable<Isle> Cities => isles.Where(i => i.people == SettlementKind.City).OrderBy(i => Away(i));

    public Isle Door => isles.Find(i => i.key == DoorKey);

    public static float Away(Isle i) => World.Distance(i.centre, World.HomeCentre);

    static string Folder()
    {
        if (folder != null) return folder;
        var root = IslandsKeptInTheCore.Root();
        folder = Path.Combine(root, ".cache", "ship-to-the-door", IslandsKeptInTheCore.FingerprintOf(root));
        Directory.CreateDirectory(folder);
        return folder;
    }

    public static bool Kept(int seed) => File.Exists(Path.Combine(Folder(), $"{seed}.txt"));

    public static WholeWorld Of(int seed)
    {
        var file = Path.Combine(Folder(), $"{seed}.txt");
        if (File.Exists(file)) return Read(seed, File.ReadAllLines(file));
        var w = Make(seed);
        var part = file + "." + Environment.ProcessId;
        File.WriteAllLines(part, w.Lines());
        File.Move(part, file, true);
        return w;
    }

    public EveningWorld RaftsSea()
    {
        var nearest = Cities.FirstOrDefault(c => Away(c) < RaftsSeaRoundHome);
        var w = new EveningWorld { seed = seed, city = nearest?.key ?? -1 };
        w.isles.AddRange(isles.Where(i => i.key != DoorKey && (i.HandMade || Away(i) < RaftsSeaRoundHome || nearest != null && World.Distance(i.centre, nearest.centre) < RaftsSeaRoundTheCity)).Select(Copy));
        return w;
    }

    static Isle Copy(Isle i) => new() { key = i.key, centre = i.centre, land = i.land, peak = i.peak, biome = i.biome, name = i.name, draw = i.draw, theme = i.theme, people = i.people };

    static WholeWorld Make(int seed)
    {
        var w = new WholeWorld { seed = seed };
        IslandPlan home = IslandPlan.Home(seed), wreck = IslandPlan.Wreck(seed), forest = IslandPlan.Forest(seed);
        w.isles.Add(new Isle { key = EveningWorld.HomeKey, centre = home.centre, land = home.radius, peak = home.peak, biome = "palms", name = "home", people = SettlementKind.Village });
        w.isles.Add(new Isle { key = EveningWorld.WreckKey, centre = wreck.centre, land = wreck.radius, peak = wreck.peak, biome = "palms", name = "the wreck cay" });
        w.isles.Add(new Isle { key = EveningWorld.ForestKey, centre = forest.centre, land = forest.radius, peak = forest.peak, biome = "pines", name = "the forest island" });
        w.isles.Add(new Isle { key = DoorKey, centre = EveningDoorPlace.Centre, land = EveningDoorPlace.LandReach, peak = 299f, biome = "palms", name = "the Evening Door", draw = "an arch in a ring of cliffs" });
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
        var sites = WorldSites.Make(seed, placed);
        var cities = placed.Where(p => sites.GrantOf(p) == SiteGrant.City).ToList();
        var made = new Isle[placed.Count];
        bool Lays(PlacedIsland p) => World.Distance(p.centre, World.HomeCentre) < SettledRoundHome || cities.Exists(c => World.Distance(p.centre, c.centre) < SettledRoundACity);
        Parallel.For(0, placed.Count, k => made[k] = Made(seed, placed[k], sites, Lays(placed[k])));
        w.isles.AddRange(made.OrderBy(i => i.key));
        foreach (var p in placed)
            if (Lays(p)) w.settled.Add(p.key);
        return w;
    }

    static Isle Made(int seed, PlacedIsland p, WorldSites sites, bool laid)
    {
        var grant = sites.GrantOf(p);
        var isle = new Isle { key = p.key, centre = World.Near(p.centre, World.HomeCentre), land = p.recipe.LandReach, peak = p.recipe.peak, biome = p.recipe.biome.id, name = sites.NameOf(p.key) };
        if (grant == SiteGrant.City)
        {
            isle.people = SettlementKind.City;
            isle.theme = sites.ThemeOf(p.key)?.id ?? "";
            isle.draw = "a city with a port";
            return isle;
        }
        if (!laid)
        {
            isle.draw = grant == SiteGrant.Great ? Great : "";
            return isle;
        }
        var (_, plan) = IslandsKeptInTheCore.Settled(seed, p, grant, sites.OrderOf(p));
        isle.draw = plan.draw?.type.name ?? "";
        foreach (var s in plan.sites)
        {
            var kind = EveningWorld.KindOf(s.type);
            if (kind != null && (isle.people == null || kind > isle.people)) isle.people = kind;
        }
        return isle;
    }

    IEnumerable<string> Lines() => isles.Select(i => string.Join("|", i.key.ToString(Inv), i.centre.x.ToString("R", Inv), i.centre.y.ToString("R", Inv), i.land.ToString("R", Inv), i.peak.ToString("R", Inv), i.biome, i.name, i.draw, i.theme, i.people?.ToString() ?? "", settled.Contains(i.key) ? "laid" : ""));

    static WholeWorld Read(int seed, string[] lines)
    {
        var w = new WholeWorld { seed = seed };
        foreach (var f in lines.Select(l => l.Split('|')))
        {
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
            });
            if (f[10].Length > 0) w.settled.Add(int.Parse(f[0], Inv));
        }
        return w;
    }
}
