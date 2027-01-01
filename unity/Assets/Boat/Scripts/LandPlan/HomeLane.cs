using System.Collections.Generic;
using UnityEngine;

// The home lane (K17, the user's ruling of 2026-11-25): the line of sea from the home island's middle to the nearest great city's island, along which the weather keeps a calmer lane (Storms.Lane) from the home waters' edge out. Where the city is comes from the world's plan, found once a seed by an INearestCity (the world's face, LaneFaces) which the game hands to HomeLane.FoundBy as it loads (MadeIslands' HomeLaneFilled), so it is the same for every player and fixed by the seed; with none handed there is no lane.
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

    public static HomeLaneEnds Of(int worldSeed)
    {
        lock (found)
        {
            if (found.TryGetValue(worldSeed, out var ends)) return ends;
            var home = World.HomeCentre;
            var by = finder;
            ends = by != null && by.Find(worldSeed, home, out var city) ? new HomeLaneEnds(home, city, true) : new HomeLaneEnds(home, home, false);
            found[worldSeed] = ends;
            return ends;
        }
    }

    public static void LayTheRest(int worldSeed)
    {
        INearestCity by;
        lock (found) by = finder;
        by?.LayTheRest(worldSeed);
    }

    public static void FoundBy(INearestCity by)
    {
        lock (found)
        {
            finder = by;
            found.Clear();
        }
    }
}
