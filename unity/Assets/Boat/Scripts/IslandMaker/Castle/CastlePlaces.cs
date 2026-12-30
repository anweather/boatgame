using System.Collections.Generic;
using UnityEngine;

// Where a world's one island with the Japanese castle stands (#1823): asked for as a bearing and a distance from home (Asked: the line to change when it is to move) and standing on the free square nearest to that, by the spires' own rule for what is free: no island's land near, clear of home, of the Evening Door's quiet water and of any island of spires. It is always laid with its bay to the south.
public readonly struct CastleIslePlace
{
    public readonly Vector2 centre;

    public CastleIslePlace(Vector2 centre) => this.centre = centre;
}

public static class CastlePlaces
{
    public const int Salt = 1823;
    public const float NearestKm = 46f, FarthestKm = 70f;

    public static SpireAsked Asked(int world) => new(SpireSize.Small, 360f * Seeded.Unit(world, Salt), Mathf.Lerp(NearestKm, FarthestKm, Seeded.Unit(world, Salt + 1)));

    public static CastleIslePlace? Of(int world, List<PlacedIsland> placed, WorldSites sites, List<Vector3> kept, List<SpirePlace> spires) =>
        SpirePlaces.Free(Asked(world), placed, sites, kept, spires) is { } at ? new CastleIslePlace(at) : null;
}
