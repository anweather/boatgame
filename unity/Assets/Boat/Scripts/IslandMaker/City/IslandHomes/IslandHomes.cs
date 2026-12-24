using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The homes of the ordinary islands: the farmsteads, hamlets and small villages the plan puts on far islands (D28's sites), each found by its world and its island, said to be of the people of the nearest great city, and laid once by rules on its own island (HomesMaker) in that people's hand (HomesHand). The islands of a world are handed over by a module that sees them all (IslandHomesHanded). A few of them are places of the list (Places) for the kit bench and the tests.
public enum HomesKind { Farmstead, Hamlet, Village }

public sealed class IslandHome
{
    public int worldSeed;
    public PlacedIsland island;
    public IslandShape shape;
    public IslandSites sites;
    public IslandSite site;
    public string people, name;
    public HomesKind kind;
    public Vector2 city;
    public string cityName;

    public int Seed => 1 + (int)(Seeded.Unit(worldSeed, island.key, 9701 + (int)kind) * 99999f);
    public string Said => $"{name}, a {IslandHomes.Word(kind)} on world {worldSeed}";
}

public static class IslandHomes
{
    public const int HamletMost = 6;
    public const string Asked = "-island-homes";

    public static Func<int, List<PlacedIsland>> Islands;
    public static Func<int, List<PlacedIsland>, WorldSites> Sites = (seed, placed) => WorldSites.Make(seed, placed);
    public static Func<int, PlacedIsland, WorldSites, (IslandShape shape, IslandSites sites)> Settled = (seed, p, w) => IslandsKept.Settled(seed, p.key, p.recipe, w.GrantOf(p), w.OrderOf(p));

    static readonly Dictionary<int, (List<PlacedIsland> placed, WorldSites sites)> worlds = new();

    public static bool On(string[] args) => Array.IndexOf(args, Asked) >= 0;

    public static string Word(HomesKind kind) => kind switch { HomesKind.Farmstead => "farmstead", HomesKind.Hamlet => "hamlet", _ => "small village" };

    public static HomesKind? KindOf(IslandSite site) => site.type.id switch
    {
        "farmstead" => HomesKind.Farmstead,
        "village" => site.rooms <= HamletMost ? HomesKind.Hamlet : HomesKind.Village,
        _ => null,
    };

    public static (List<PlacedIsland> placed, WorldSites sites) World(int seed)
    {
        lock (worlds)
        {
            if (worlds.TryGetValue(seed, out var w)) return w;
            if (Islands == null) throw new InvalidOperationException("no world's islands are handed over: IslandHomesHanded.Fill first");
            var placed = Islands(seed);
            return worlds[seed] = (placed, Sites(seed, placed));
        }
    }

    public static void Handed(int seed, List<PlacedIsland> placed, WorldSites sites)
    {
        lock (worlds) worlds[seed] = (placed, sites);
    }

    public static int NearestCity(WorldSites w, Vector2 at) => w.cityKeys.OrderBy(k => global::World.Distance(w.CentreOf(k), at)).First();

    public static IEnumerable<IslandHome> On(int seed, PlacedIsland p)
    {
        var w = World(seed).sites;
        if (w.GrantOf(p) == SiteGrant.City || WorldSites.Quiet(p)) yield break;
        var (shape, sites) = Settled(seed, p, w);
        foreach (var h in On(seed, p, w, shape, sites)) yield return h;
    }

    public static IEnumerable<IslandHome> On(int seed, PlacedIsland p, WorldSites w, IslandShape shape, IslandSites sites)
    {
        int city = NearestCity(w, p.centre);
        foreach (var s in sites.sites)
            if (KindOf(s) is { } kind)
                yield return new IslandHome { worldSeed = seed, island = p, shape = shape, sites = sites, site = s, people = w.ThemeOf(city).id, name = w.NameOf(p.key), kind = kind, city = w.CentreOf(city), cityName = w.NameOf(city) };
    }

    public static IslandHome Find(int seed, int key, HomesKind kind) => On(seed, World(seed).placed.Find(p => p.key == key) ?? throw new KeyNotFoundException($"world {seed} has no island {key}")).FirstOrDefault(h => h.kind == kind)
        ?? throw new KeyNotFoundException($"island {key} of world {seed} has no {Word(kind)}");
}
