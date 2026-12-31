// The three cities nobody has seen (D67, proposed) as a world of the game has them: the switch (-three-cities near or far, off), the world's islands, great cities and lanes handed to the rule that finds them a place (ThreeSites), and the weather handed to what is seen of them (ThreeSeen). With the switch off Of gives none and nothing is worked out. Nothing is raised at any of them yet and no island is taken away for the peak: whoever raises the place does that, with ThreeSite.insteadOf.
using System.Collections.Generic;
using UnityEngine;

public static class ThreeCitiesPlaced
{
    public const string Flag = "-three-cities";
    const float LaneStep = 500f;

    static readonly object gate = new();
    static readonly Dictionary<(int, bool), ThreeSites> kept = new();
    const int WorldsKept = 4;

    public static bool On => CommandLine.Has(Flag);

    public static bool Far => CommandLine.After(Flag) == ThreeSites.Far;

    public static ThreeSites Of(int worldSeed) => On ? Of(worldSeed, Far) : null;

    public static ThreeSites Of(int worldSeed, bool far)
    {
        lock (gate)
        {
            if (kept.TryGetValue((worldSeed, far), out var known)) return known;
            if (kept.Count >= WorldsKept) kept.Clear();
            return kept[(worldSeed, far)] = new ThreeSites(WorldOf(worldSeed, PaceSettings.Default), far);
        }
    }

    public static ThreeCurve Curve => new() { horizon = WorldShapes.Now.Horizon, drop = away => WorldShapes.Now.Drop(away, 0f) };

    public static ThreeWorld WorldOf(int worldSeed, PaceSettings pace)
    {
        var handMade = IslandWorld.Current.HandMade(worldSeed);
        var placed = IslandLayout.All(worldSeed, handMade);
        var sites = WorldSites.Make(worldSeed, placed);
        sites.LayWays(IslandWorld.Current.KeptAtSea(worldSeed));
        return WorldOf(worldSeed, pace, placed, sites, handMade);
    }

    public static ThreeWorld WorldOf(int worldSeed, PaceSettings pace, List<PlacedIsland> placed, WorldSites sites, List<Vector3> handMade)
    {
        var world = new ThreeWorld { seed = worldSeed, kept = handMade };
        foreach (var p in placed) world.isles.Add(new ThreeIsle { key = p.key, at = p.centre, reach = p.recipe.LandReach, big = p.recipe.scale >= IslandScale.Huge, ordinary = Ordinary(p, sites) });
        var cities = SongCities.Of(sites);
        List<int> toldAtHome = Called(cities, true), toldOnTheQuay = Called(cities, false);
        foreach (int c in toldOnTheQuay)
            if (toldAtHome.Contains(c)) world.called.Add(c);
        foreach (var c in cities)
        {
            world.cities.Add(c.centre);
            if (world.cities.Count == 1 || !world.buildsShips && BuildsShips(c.kind)) world.yard = c.centre;
            world.buildsShips |= BuildsShips(c.kind);
        }
        foreach (var lane in sites.lanes)
            if (lane.way != null)
                for (float along = 0f; along <= lane.way.length; along += LaneStep) world.lanes.Add(World.Wrap(lane.way.At(along, out _)));
        var stormy = Storms.SeasMiddle(worldSeed, pace);
        world.stormy = at => Storms.Seas(at, stormy, pace) > 0f;
        return world;
    }

    static List<int> Called(List<SongCity> cities, bool toldAtHome)
    {
        var heard = new SongHeard(SongPieces.Of(cities.ConvertAll(c => (c.place, c.FromHome))));
        var called = new List<int>();
        for (int place = cities[0].place; place >= 0 && !heard.SaysWhereToSail;)
        {
            called.Add(cities.FindIndex(c => c.place == place));
            heard.Heard(place);
            heard.CameHome();
            place = heard.Next(toldAtHome ? SongKeeping.AtHome : place, (a, b) => SongCities.Between(cities, a, b));
        }
        return called;
    }

    public static bool Ordinary(PlacedIsland p, WorldSites sites) => sites.GrantOf(p) == SiteGrant.None && p.key != sites.giantKey && p.sea != Seascape.Archipelago && !WorldSites.Quiet(p);

    static bool BuildsShips(string kind) => CityKinds.Find(kind) is { } known && CityKinds.Yard(known).Offers(YardWork.Order);

    public static ThreeSky SkyAt(int worldSeed, Vector2 eye, Vector2 toward, double world, PaceSettings pace, WeatherCells.Systems systems)
    {
        var here = WeatherAhead.At(worldSeed, eye, world, pace, 0f, Sky.DefaultLatitude, systems);
        var half = WeatherAhead.At(worldSeed, World.Wrap(eye + World.Offset(eye, toward) * 0.5f), world, pace, 0f, Sky.DefaultLatitude, systems);
        var there = WeatherAhead.At(worldSeed, toward, world, pace, 0f, Sky.DefaultLatitude, systems);
        float air = Mathf.Min(Air.ReachIn(here.local.humidity), Air.ReachIn(half.local.humidity));
        return new ThreeSky
        {
            hour = here.hour,
            sunHigh = Mathf.Asin(Mathf.Clamp(here.sunHeight, -1f, 1f)) * Mathf.Rad2Deg,
            air = here.fog > WeatherAhead.FogHere ? Mathf.Min(air, here.see) : air,
            cloudsHere = here.local.overcast,
            cloudsHalfWay = half.local.overcast,
            storm = Mathf.Max(here.storm, there.storm),
            wind = there.strength,
            sea = here.seaStrength,
        };
    }

    public static PeakAs PeakNow(int worldSeed, ThreeSites sites, Vector2 eye, float height, double world, PaceSettings pace, WeatherCells.Systems systems) => ThreeSeen.Peak(sites.peak, eye, height, Curve, SkyAt(worldSeed, eye, sites.peak.at, world, pace, systems));

    public static bool SmokeNow(int worldSeed, ThreeSites sites, Vector2 eye, float height, double world, PaceSettings pace, WeatherCells.Systems systems) => ThreeSeen.Smoke(sites.hollow, eye, height, Curve, SkyAt(worldSeed, eye, sites.hollow.at, world, pace, systems));

    public static LampsAs LampsNow(int worldSeed, ThreeSites sites, Vector2 boat, float boatPace, double world, PaceSettings pace, WeatherCells.Systems systems) => ThreeSeen.Lamps(sites.deep, boat, boatPace, SkyAt(worldSeed, boat, sites.deep.at, world, pace, systems));
}
