using System.Collections.Generic;
using UnityEngine;

// The five cities of the old song in a world, nearest home first: each one's number, its kind, its name and where it stands, worked out from the seed alone as the islands are laid, so it is the same on every machine and in every save.
public readonly struct SongCity
{
    public readonly int place;
    public readonly string kind, name;
    public readonly Vector2 centre;

    public SongCity(int place, string kind, string name, Vector2 centre)
    {
        this.place = place;
        this.kind = kind;
        this.name = name;
        this.centre = centre;
    }

    public float FromHome => World.Distance(centre, World.HomeCentre);
}

public static class SongCities
{
    public static List<SongCity> Of(int worldSeed) => Of(WorldSites.Make(worldSeed, IslandLayout.All(worldSeed, IslandWorld.Current.HandMade(worldSeed)), eveningDoor: IslandWorld.Current.Options.eveningDoor));

    public static List<SongCity> Of(WorldSites sites)
    {
        var all = new List<SongCity>();
        foreach (int key in sites.cityKeys) all.Add(new SongCity(key, sites.ThemeOf(key)?.id ?? "", sites.NameOf(key), sites.CentreOf(key)));
        all.Sort((a, b) => a.FromHome != b.FromHome ? a.FromHome.CompareTo(b.FromHome) : a.place.CompareTo(b.place));
        return all;
    }

    public static Vector2 CentreOf(List<SongCity> cities, int place)
    {
        foreach (var c in cities)
            if (c.place == place) return c.centre;
        return World.HomeCentre;
    }

    public static float Between(List<SongCity> cities, int a, int b) => World.Distance(CentreOf(cities, a), CentreOf(cities, b));
}
