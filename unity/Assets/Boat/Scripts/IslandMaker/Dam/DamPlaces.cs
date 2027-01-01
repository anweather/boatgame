using System.Collections.Generic;
using UnityEngine;

// Where a world's one island with the dam lies (701, 702): asked for as a bearing and a distance from home by the world's seed, and put on the free square of sea nearest to that by the spires' rule for what is free, never nearer home than NearestKm nor farther than FarthestKm. It keeps as far from the other new kinds as that ring of sea allows, at best the distance its hills are seen from. Its gap always looks south.
public static class DamPlaces
{
    public const int Salt = 701;
    public const float NearestKm = 45f, FarthestKm = 80f, AskedFrom = 52f, AskedTo = 72f;
    public static readonly float[] Apart = { 38000f, 30000f, 23000f, 17000f, 12000f };

    public static SpireAsked Asked(int world) => new(SpireSize.Small, 360f * Seeded.Unit(world, Salt), Mathf.Lerp(AskedFrom, AskedTo, Seeded.Unit(world, Salt + 1)));

    public static Vector2? Of(int world, List<PlacedIsland> placed, WorldSites sites, List<Vector3> kept, IReadOnlyCollection<Vector2> stood)
    {
        foreach (float apart in Apart)
            if (SpirePlaces.Free(Asked(world), placed, sites, kept, at => Fits(at, apart, stood)) is { } at) return at;
        return null;
    }

    static bool Fits(Vector2 at, float apart, IReadOnlyCollection<Vector2> stood)
    {
        float off = World.Distance(at, World.HomeCentre);
        if (off < NearestKm * 1000f || off > FarthestKm * 1000f) return false;
        foreach (var s in stood)
            if (World.Distance(at, s) < apart) return false;
        return true;
    }
}
