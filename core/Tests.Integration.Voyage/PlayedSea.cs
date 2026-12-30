// The seas a played voyage sails (PlayedVoyage): the way from home's dock to each of the song's five cities as Passage finds it round the islands, straight ways to the islands near home and to the Evening Door, and each sailed in the world's own wind at the speeds measured in the game's own water (raft-speeds.txt, ship-speeds.txt), hurried by the game's rules when everybody sits. What a passage takes comes from Passage.Sail; nothing here says how fast a boat goes.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class PlayedSea
{
    static readonly ConcurrentDictionary<(IslandWorld, int), Lazy<PlayedSea>> all = new();

    public static PlayedSea Of(int seed) => all.GetOrAdd((IslandWorld.Current, seed), k => new Lazy<PlayedSea>(() => new PlayedSea(k.Item2))).Value;

    static readonly ConcurrentDictionary<(IslandWorld, int), Lazy<List<AskPlace>>> places = new();

    public static List<AskPlace> PlacesOf(int seed) => places.GetOrAdd((IslandWorld.Current, seed), k => new Lazy<List<AskPlace>>(() => AskPlaces.Of(k.Item2, FlaxGrows(k.Item2)))).Value;

    public static Func<int, Func<IslandPlan, bool>> FlaxGrows = _ => p => Flax.Stands(p).Count > 0;

    public readonly int seed;
    public readonly List<PlacedIsland> placed;
    public readonly WorldSites sites;
    public readonly List<SongCity> cities;
    public readonly IslandPlan home;
    readonly ConcurrentDictionary<int, Lazy<Passage>> toCity = new();
    readonly WeatherCells.Systems systems = new();
    readonly ConcurrentDictionary<(int, int, long, double), (float level, Vector2 toward)> winds = new();
    readonly ConcurrentDictionary<(int, int, long, double), Hurry.Why> signs = new();

    PlayedSea(int seed)
    {
        this.seed = seed;
        (placed, sites) = Passage.WorldOf(seed);
        cities = SongCities.Of(sites);
        home = IslandPlan.Home(seed);
    }

    public string Name(int place) => cities.Find(c => c.place == place).name;

    public Passage ToCity(int place) => toCity.GetOrAdd(place, p => new Lazy<Passage>(() =>
    {
        var island = placed.First(x => x.key == p);
        var found = Passage.To(seed, placed, sites, island, sites.OrderOf(island));
        if (found.wayFromDock.Count < 2) found.wayFromDock.AddRange(found.way);
        return found;
    })).Value;

    public (ShipCity city, string theme) Yard()
    {
        foreach (var c in cities)
        {
            var kind = CityKinds.Find(c.kind);
            var offer = kind != null ? CityKinds.Yard(kind) : null;
            if (offer == null || !offer.Offers(YardWork.Order)) continue;
            var biome = placed.First(x => x.key == c.place).recipe.biome;
            return (new ShipCity(c.place, biome.goods, biome.fish, offer), c.kind);
        }
        return (null, "");
    }

    static string[] Lines(params string[] path) => File.ReadAllLines(Path.Combine(new[] { IslandsKeptInTheCore.Root(), "docs", "research" }.Concat(path).ToArray()));

    static float[] Knots(string row) => row.Split(' ').Select(k => float.Parse(k, CultureInfo.InvariantCulture) * Passage.MetresAKnot).ToArray();

    static Func<float, float, float> Speeds(string[] file, string rig, string oars)
    {
        var offs = file[0].Split(':')[1].Trim().Split(' ').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
        var sails = file.Skip(1).Select(l => l.Split('|')).Where(f => f[0] == rig).Select(f => Knots(f[2])).ToArray();
        var rowed = Knots(file.Select(l => l.Split('|')).First(f => f[0] == oars)[2]);
        return (level, off) =>
        {
            float l = Mathf.Clamp(level, 0f, rowed.Length - 1.001f);
            float At(int k) => k < 0 ? 0f : Passage.Between(offs, sails[Mathf.Min(k, sails.Length - 1)], off);
            float sailed = l >= sails.Length ? At(sails.Length - 1) : Mathf.Lerp(At((int)l - 1), At((int)l), l % 1f);
            return Mathf.Max(level >= 4f ? 0f : sailed, Mathf.Lerp(rowed[(int)l], rowed[(int)l + 1], l % 1f));
        };
    }

    public static readonly Func<float, float, float> Raft = Speeds(Lines("evenings-to-the-ship", "raft-speeds.txt"), "as built", "rowed straight into the wind");
    public static readonly Func<float, float, float> Ship = Speeds(Lines("ship-to-the-door", "ship-speeds.txt"), "the ship", "rowed straight into the wind");

    (float, Vector2) Wind(Vector2 at, double world, PaceSettings pace)
    {
        var key = (Mathf.RoundToInt(at.x / 1000f), Mathf.RoundToInt(at.y / 1000f), (long)(world / 240.0), RuiningStorm.BegunAt(pace));
        if (winds.TryGetValue(key, out var kept)) return kept;
        WeatherAhead.Moment m;
        lock (systems) m = WeatherAhead.At(seed, new Vector2(key.Item1, key.Item2) * 1000f, key.Item3 * 240.0, pace, 0f, Sky.DefaultLatitude, systems);
        return winds[key] = (m.strength, m.wind.sqrMagnitude > 1e-6f ? m.wind.normalized : Vector2.up);
    }

    Hurry.Why Signs(Vector2 at, double world, PaceSettings pace)
    {
        var key = (Mathf.RoundToInt(at.x / 1000f), Mathf.RoundToInt(at.y / 1000f), (long)(world / 60.0), RuiningStorm.BegunAt(pace));
        if (signs.TryGetValue(key, out var kept)) return kept;
        return signs[key] = HurryWatch.Signs(seed, new Vector2(key.Item1, key.Item2) * 1000f, key.Item3 * 60.0, pace, 0f);
    }

    public Passage.Sailed Sail(IEnumerable<Vector2> way, AskBoat boat, double from, PaceSettings pace, Action<Passage.Moment> each = null)
    {
        var p = new Passage { seed = seed, ground = Ground, each = each };
        p.way.AddRange(way);
        return p.Sail(boat.ToString(), boat == AskBoat.Ship ? Ship : Raft, (at, t) => Wind(at, t, pace), (at, t) => Signs(at, t, pace), pace, from);
    }

    readonly ConcurrentDictionary<int, Lazy<IslandShape>> shapes = new();

    const float Cell = 1000f;
    readonly ConcurrentDictionary<(int, int), PlacedIsland[]> about = new();

    PlacedIsland[] About(Vector2 q) => about.GetOrAdd((Mathf.FloorToInt(q.x / Cell), Mathf.FloorToInt(q.y / Cell)), c =>
    {
        var middle = new Vector2(c.Item1 + 0.5f, c.Item2 + 0.5f) * Cell;
        return placed.Where(p => World.Distance(middle, p.centre) < p.recipe.Reach + Cell).ToArray();
    });

    public float Ground(Vector2 q)
    {
        float most = (q - home.centre).magnitude < home.half ? home.Height(q) : -1000f;
        foreach (var p in About(q))
            if (World.Distance(q, p.centre) < p.recipe.Reach)
                most = Mathf.Max(most, shapes.GetOrAdd(p.key, _ => new Lazy<IslandShape>(() => IslandMaker.Fitted(p.recipe, out var _))).Value.Height(q - p.centre));
        if (EveningDoorPlace.Off(q) < EveningDoorPlace.Half) most = Mathf.Max(most, PlayedVoyage.Laid.Ground(q - EveningDoorPlace.Centre));
        return most;
    }
}
