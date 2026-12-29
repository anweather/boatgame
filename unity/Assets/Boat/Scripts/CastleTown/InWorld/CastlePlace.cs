using System.Collections.Generic;
using UnityEngine;

// Where a world's castle town stands (#1824): asked for as a bearing and a distance from home by the world's seed, and put on the free square of sea nearest to that, clear of every island, of what is laid by hand and of the other new kinds of island.
public static class CastlePlace
{
    public const int Salt = 1824;
    public const float Nearest = 18000f, Farthest = 40000f, Apart = 12000f;

    public static Vector2 Asked(int world) => World.HomeCentre + IslandShape.Compass(360f * Seeded.Unit(world, Salt)) * Mathf.Lerp(Nearest, Farthest, Seeded.Unit(world, Salt + 1));

    public static Vector2? Of(int world, List<PlacedIsland> placed, List<Vector3> kept, List<Vector2> others) => PoolPlaces.Nearest(Asked(world), placed, kept, at => others.TrueForAll(o => World.Distance(at, o) >= Apart));
}
