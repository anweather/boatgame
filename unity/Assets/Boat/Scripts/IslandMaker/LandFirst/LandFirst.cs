using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

// The great cities made land first (#1794, -land-first): who plans one from its recipe, handed in by the module above this one that holds the recipes (Boat.FreshCity); nobody, and every city is laid by today's planner as before. A kind with no recipe keeps today's planner beside them.
public sealed class LaidFirst
{
    public CityPlan plan;
    public FirstGround ground;
    public StreetBeds beds;
    public List<Earthwork> works;
    public float townsBehind;
    public GrownLand lived;
}

public interface ILandFirst
{
    string Shipped { get; }
    string WordsOf(CityTheme theme);
    string PrintOf(CityTheme theme);
    IslandRecipe Island(CityTheme theme, int worldSeed, int key, int turn);
    LaidFirst Lay(IslandShape shape, CityOrder order);
    ShipsMade Ships(CityPlan plan);
}

public sealed class FirstMemory
{
    public readonly ILandFirst by;
    public readonly ConcurrentDictionary<string, Lazy<FirstTried>> tried = new();
    public readonly ConcurrentDictionary<string, FirstIsland> chosen = new();
    public readonly ConcurrentDictionary<string, string> lines = new();
    public readonly ConcurrentDictionary<string, LaidFirst> ready = new();
    public readonly Dictionary<string, string> handed = new();
    public string nearest, refused;

    public FirstMemory(ILandFirst by)
    {
        this.by = by;
        foreach (var line in (by?.Shipped ?? "").Split('\n'))
            if (line.IndexOf(' ') is var at && at > 0) handed[line.Substring(0, at)] = line.Substring(at + 1).Trim();
        nearest = handed.TryGetValue(LandFirst.NearestHome, out var said) ? said : null;
    }
}

public static class LandFirst
{
    public const string Flag = "-land-first", NearestHome = "nearest-home";

    public static FirstMemory Memory { get; private set; } = new(null);

    public static ILandFirst By
    {
        get => Memory.by;
        set => Memory = new FirstMemory(value);
    }

    public static bool Takes(CityTheme theme) => theme != null && By?.PrintOf(theme) != null;

    public static string Nearest(string otherwise) => Memory.nearest ?? otherwise;
}
