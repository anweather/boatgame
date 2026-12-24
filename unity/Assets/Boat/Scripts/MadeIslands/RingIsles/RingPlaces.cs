using System.Collections.Generic;
using UnityEngine;

// Where a world's one ring of rock stands and which side of it is high (brief 440): on the free square nearest to a bearing and a distance from home, by the rule the islands of spires stand by, clear of them and of the islands cut in two; its rim highest toward where that world's storms come from. One a world, for it is a place one crew tells another of. A pure function of the world's seed and what already stands there.
public readonly struct RingPlace
{
    public readonly int seed;
    public readonly Vector2 centre;
    public readonly float stormFrom;

    public RingPlace(int seed, Vector2 centre, float stormFrom) => (this.seed, this.centre, this.stormFrom) = (seed, centre, stormFrom);
}

public static class RingPlaces
{
    public const int Salt = 440;
    public const float Nearest = 34f, Farthest = 62f;

    public static float StormsFrom(int world) => IslandShape.Bearing(GroundLayers.WeatherFrom(world));

    public static List<RingPlace> Of(int world, List<PlacedIsland> placed, WorldSites sites, List<Vector3> kept, List<SpirePlace> stood)
    {
        var asked = new SpireAsked(SpireSize.Middle, 360f * Seeded.Unit(world, Salt), Mathf.Lerp(Nearest, Farthest, Seeded.Unit(world, Salt + 1)));
        var rings = new List<RingPlace>();
        if (SpirePlaces.Free(asked, placed, sites, kept, stood) is { } at) rings.Add(new RingPlace((int)(Seeded.Unit(world, Salt + 2) * 1e6f), at, StormsFrom(world)));
        return rings;
    }
}
