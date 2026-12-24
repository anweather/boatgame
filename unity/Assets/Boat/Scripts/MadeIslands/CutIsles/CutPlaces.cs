using System.Collections.Generic;
using UnityEngine;

// Where a world's islands cut in two stand and which way each is cut (brief 421): each on the free square nearest to a bearing and a distance from home, by the rule the islands of spires stand by and clear of them; its cut turned some thirty degrees from square to the way out from home, so that from home's side it is one whole island, and a crew that sails by sees it open, daylight through it, and close again; and all of them north or south of home, for the layers of their rock dip to the east, and from there one sees them run down into the sea. A pure function of the world's seed and what already stands there.
public readonly struct CutPlace
{
    public readonly int seed;
    public readonly Vector2 centre;
    public readonly float cut;

    public CutPlace(int seed, Vector2 centre, float cut) => (this.seed, this.centre, this.cut) = (seed, centre, cut);
}

public static class CutPlaces
{
    public const int Many = 2, Salt = 421;
    public const float Nearest = 28f, Farthest = 58f, Turned = 58f, Leans = 35f;

    public static List<SpireAsked> Asked(int world)
    {
        float turn = Leans * (2f * Seeded.Unit(world, Salt) - 1f);
        var all = new List<SpireAsked>();
        for (int k = 0; k < Many; k++) all.Add(new SpireAsked(SpireSize.Middle, turn + 180f * k, Mathf.Lerp(Nearest, Farthest, Seeded.Unit(world, Salt + 10 + k))));
        return all;
    }

    public static CutPlace At(int world, int k, Vector2 at) => new((int)(Seeded.Unit(world, Salt + 20 + k) * 1e6f), at, CutFor(IslandShape.Bearing(World.Offset(at, World.HomeCentre)), Seeded.Unit(world, Salt + 30 + k) < 0.5f));

    public static List<CutPlace> Of(int world, List<PlacedIsland> placed, WorldSites sites, List<Vector3> kept, List<SpirePlace> spires)
    {
        var stood = new List<SpirePlace>(spires);
        var cuts = new List<CutPlace>();
        var asked = Asked(world);
        for (int k = 0; k < Many; k++)
        {
            if (SpirePlaces.Free(asked[k], placed, sites, kept, stood) is not { } at) continue;
            var cut = At(world, k, at);
            stood.Add(new SpirePlace(SpireSize.Middle, cut.seed, at));
            cuts.Add(cut);
        }
        return cuts;
    }

    public static float CutFor(float towardHome, bool eastward) => Mathf.Repeat(towardHome + (eastward ? Turned : -Turned), 180f);
}
