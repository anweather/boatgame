using System.Collections.Generic;
using UnityEngine;

// The home lane (K17, the user's ruling of 2026-11-25): the line of sea from the home island's middle to the nearest great city's island, along which the weather keeps a calmer lane (Storms.Lane) from the home waters' edge out. Where the city is comes from the world's plan, found once a seed by the module that places the islands (an INearestCity, found by itself in the game's code as the weather's kinds are), so it is the same for every player and fixed by the seed; with none in the game there is no lane.
public interface INearestCity
{
    bool Find(int worldSeed, Vector2 home, out Vector2 city);
}

public readonly struct HomeLaneEnds
{
    public readonly Vector2 home, city;
    public readonly bool any;

    public HomeLaneEnds(Vector2 home, Vector2 city, bool any)
    {
        this.home = home;
        this.city = any ? World.Near(city, home) : home;
        this.any = any;
    }

    public float Km => any ? (city - home).magnitude / 1000f : 0f;

    public Vector2 Middle => 0.5f * (home + city);

    public Vector2 Way => any && (city - home).sqrMagnitude > 1f ? (city - home).normalized : Vector2.up;

    public Vector2 Across => new Vector2(-Way.y, Way.x);

    public HomeLaneEnds Beyond(float metres) => any ? new HomeLaneEnds(home + Way * Mathf.Min(metres, (city - home).magnitude), city, true) : this;

    public Vector2 Nearest(Vector2 at)
    {
        at = World.Near(at, home);
        var line = city - home;
        float t = line.sqrMagnitude > 1f ? Mathf.Clamp01(Vector2.Dot(at - home, line) / line.sqrMagnitude) : 0f;
        return home + line * t;
    }

    public float Off(Vector2 at) => any ? (World.Near(at, home) - Nearest(at)).magnitude : float.PositiveInfinity;
}

public static class HomeLane
{
    static readonly Dictionary<int, HomeLaneEnds> found = new();
    static INearestCity finder;
    static bool looked;

    public static HomeLaneEnds Of(int worldSeed)
    {
        lock (found)
        {
            if (found.TryGetValue(worldSeed, out var ends)) return ends;
            var home = IslandPlan.Home(worldSeed).centre;
            var by = Finder();
            ends = by != null && by.Find(worldSeed, home, out var city) ? new HomeLaneEnds(home, city, true) : new HomeLaneEnds(home, home, false);
            found[worldSeed] = ends;
            return ends;
        }
    }

    static INearestCity Finder()
    {
        if (looked) return finder;
        looked = true;
        System.Type[] types;
        try { types = typeof(INearestCity).Assembly.GetTypes(); }
        catch (System.Reflection.ReflectionTypeLoadException e) { types = System.Array.FindAll(e.Types, t => t != null); }
        foreach (var t in types)
            if (typeof(INearestCity).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract && t.GetConstructor(System.Type.EmptyTypes) != null)
                return finder = (INearestCity)System.Activator.CreateInstance(t);
        return null;
    }
}
