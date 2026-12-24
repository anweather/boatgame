using System.Collections.Generic;
using UnityEngine;

// Where a world's tilted islands stand (brief 441): each on the free square nearest to a bearing and a distance from home, by the rule the islands of spires and those cut in two stand by and clear of them; both west of home, for their cliffs look west: from home's side one sees a green hill with a beach, and only whoever sails round or walks up finds that it ends in the air. A pure function of the world's seed and what already stands there.
public readonly struct TiltPlace
{
    public readonly int seed;
    public readonly Vector2 centre;

    public TiltPlace(int seed, Vector2 centre) => (this.seed, this.centre) = (seed, centre);
}

public static class TiltPlaces
{
    public const int Many = 2, Salt = 441;
    public const float Nearest = 24f, Farthest = 52f, Between = 64f, Leans = 14f;

    public static List<TiltPlace> Of(int world, List<PlacedIsland> placed, WorldSites sites, List<Vector3> kept, List<SpirePlace> others)
    {
        var stood = new List<SpirePlace>(others);
        var tilts = new List<TiltPlace>();
        float turn = 270f + Leans * (2f * Seeded.Unit(world, Salt) - 1f);
        for (int k = 0; k < Many; k++)
        {
            var asked = new SpireAsked(SpireSize.Middle, turn + Between * (k - 0.5f), Mathf.Lerp(Nearest, Farthest, Seeded.Unit(world, Salt + 10 + k)));
            if (SpirePlaces.Free(asked, placed, sites, kept, stood) is not { } at) continue;
            int seed = (int)(Seeded.Unit(world, Salt + 20 + k) * 1e6f);
            stood.Add(new SpirePlace(SpireSize.Middle, seed, at));
            tilts.Add(new TiltPlace(seed, at));
        }
        return tilts;
    }
}
