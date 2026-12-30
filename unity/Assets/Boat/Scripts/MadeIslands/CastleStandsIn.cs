using System.Collections.Generic;
using UnityEngine;

// Where the one island with the Japanese castle stands in a world (#1823): with other new kinds asked for beside it by their one order (KindsApart), alone by its own rule (CastlePlaces) on what that world already holds. A pure function of the world's seed and the kinds asked for.
public static class CastleStandsIn
{
    public static readonly Vector3 BeforeTheGate = new(-82f, 0f, -440f);
    public const float ToTheGate = -13.6f;

    public static CastleIslePlace? Of(IslandWorld world, int worldSeed)
    {
        if (KindsApart.Shared(worldSeed) is { } shared) return shared.castle;
        var kept = world.HandMade(worldSeed);
        var placed = IslandLayout.All(worldSeed, kept);
        var spires = world.SpiresFrom is SpireIslesHanded of ? of.Of(worldSeed).ConvertAll(s => s.place) : new List<SpirePlace>();
        return CastlePlaces.Of(worldSeed, placed, WorldSites.Make(worldSeed, placed), kept, spires);
    }

    public static Vector3 GateInWorld(CastleIslePlace place) => new Vector3(place.centre.x, 0f, place.centre.y) + BeforeTheGate;
}
