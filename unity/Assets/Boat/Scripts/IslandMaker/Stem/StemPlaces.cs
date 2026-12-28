using System.Collections.Generic;
using UnityEngine;

// Where a world's islands on a stem stand (brief 420): each is asked for as a bearing and a distance from home (Asked: the lines to change when they are to move) and stands on the free square nearest to that, sooner a little to one side than nearer home, by the spires' own rule for what is free: no island's land near, clear of the Evening Door's quiet water, of home, and of any island of spires.
public readonly struct StemPlace
{
    public readonly int seed;
    public readonly Vector2 centre;

    public StemPlace(int seed, Vector2 centre) => (this.seed, this.centre) = (seed, centre);
}

public static class StemPlaces
{
    public const int Many = 2, Salt = 420;
    public const float NearestKm = 32f, FarthestKm = 78f;

    public static List<SpireAsked> Asked(int world)
    {
        float turn = 360f * Seeded.Unit(world, Salt);
        var all = new List<SpireAsked>();
        for (int k = 0; k < Many; k++) all.Add(new SpireAsked(SpireSize.Small, turn + 360f / Many * k + 40f * Seeded.Unit(world, Salt + 1 + k), Mathf.Lerp(NearestKm, FarthestKm, (k + Seeded.Unit(world, Salt + 10 + k)) / Many)));
        return all;
    }

    public static int SeedOf(int world, int k) => (int)(Seeded.Unit(world, Salt + 40 + k) * 1e6f);

    public static List<StemPlace> Of(int world, List<PlacedIsland> placed, WorldSites sites, List<Vector3> kept, List<SpirePlace> spires, List<SpireAsked> asked = null)
    {
        var stood = new List<SpirePlace>(spires);
        var all = new List<StemPlace>();
        int k = 0;
        foreach (var one in asked ?? Asked(world))
        {
            int seed = SeedOf(world, k++);
            if (SpirePlaces.Free(one, placed, sites, kept, stood) is not { } at) continue;
            stood.Add(new SpirePlace(SpireSize.Small, seed, at));
            all.Add(new StemPlace(seed, at));
        }
        return all;
    }
}
