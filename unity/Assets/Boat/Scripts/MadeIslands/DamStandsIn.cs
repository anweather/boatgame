using System.Collections.Generic;
using UnityEngine;

// Where the one island with the dam stands in a world (702): with other new kinds asked for beside it by their one order (KindsApart), alone by its own rule (DamPlaces) on what that world already holds; and where a ship lies off its beach, looking up the gap to the wall. A pure function of the world's seed and the kinds asked for.
public static class DamStandsIn
{
    public static readonly Vector3 OffTheBeach = new(10f, 0f, -345f);
    public const float ToTheWall = -3f;

    public static Vector2? Of(IslandWorld world, int worldSeed)
    {
        if (KindsApart.Shared(worldSeed) is { } shared) return shared.dam;
        var kept = world.HandMade(worldSeed);
        var placed = IslandLayout.All(worldSeed, kept);
        return DamPlaces.Of(worldSeed, placed, WorldSites.Make(worldSeed, placed), kept, new List<Vector2>());
    }

    public static Vector3 BeachInWorld(Vector2 centre) => new Vector3(centre.x, 0f, centre.y) + OffTheBeach;
}
