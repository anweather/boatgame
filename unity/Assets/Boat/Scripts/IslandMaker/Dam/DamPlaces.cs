using System.Collections.Generic;
using UnityEngine;

// Where a world's one island with the dam lies (701): asked for as a bearing and a distance from home by the world's seed, far enough out to be a find, and put on the free square of sea nearest to that by the spires' rule for what is free, clear of every island, of home and, by the distance its hills are seen from, of the other new kinds. Its gap always looks south. Nothing raises it yet.
public static class DamPlaces
{
    public const int Salt = 701;
    public const float NearestKm = 52f, FarthestKm = 78f, Apart = 38000f;

    public static SpireAsked Asked(int world) => new(SpireSize.Small, 360f * Seeded.Unit(world, Salt), Mathf.Lerp(NearestKm, FarthestKm, Seeded.Unit(world, Salt + 1)));
}
