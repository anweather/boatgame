using System.Collections.Generic;
using UnityEngine;

// Where a world's islands of pools stand (brief 419): each is asked for as a bearing and a distance from home (Asked: the line to change when they are to move) and stands on the free square nearest to that: no island's land near it, clear of the Evening Door's quiet water, home, the ice and the sand's heat, and of the other hand-placed islands it is told of (kept: a middle and a reach). A pure function of the world's seed and what already stands there.
public readonly struct PoolPlace
{
    public readonly int seed;
    public readonly Vector2 centre;

    public PoolPlace(int seed, Vector2 centre) => (this.seed, this.centre) = (seed, centre);
}

public static class PoolPlaces
{
    public const int Many = 3, Salt = 419;
    public const float Reach = 850f, FromTheIce = 40000f, FromTheSand = 9000f, FromHome = 14000f, Apart = 14000f, Beside = 400f;

    public static Vector2[] Asked(int world)
    {
        float turn = 360f * Seeded.Unit(world, Salt);
        var asked = new Vector2[Many];
        for (int k = 0; k < Many; k++) asked[k] = World.HomeCentre + IslandShape.Compass(turn + 120f * k) * Mathf.Lerp(22000f, 60000f, Seeded.Unit(world, Salt + 10 + k));
        return asked;
    }

    static bool Fits(Vector2 at, List<PlacedIsland> placed, List<Vector3> kept, System.Func<Vector2, bool> clear)
    {
        if (World.North - at.y < FromTheIce || at.y - World.South < FromTheSand || World.Distance(at, World.HomeCentre) < FromHome || EveningDoorPlace.Off(at) < EveningDoorPlace.Quiet + Reach) return false;
        foreach (var k in kept)
            if (World.Distance(at, new Vector2(k.x, k.y)) < k.z + Reach + Beside) return false;
        if (!clear(at)) return false;
        foreach (var p in placed)
            if (World.Distance(at, p.centre) < p.recipe.LandReach + Reach + Beside) return false;
        return true;
    }

    public static List<PoolPlace> Of(int world, List<PlacedIsland> placed, List<Vector3> kept)
    {
        var stood = new List<PoolPlace>();
        int n = 0;
        foreach (var asked in Asked(world))
            if (Nearest(asked, placed, kept, at => stood.TrueForAll(s => World.Distance(at, s.centre) >= Apart)) is { } free) stood.Add(new PoolPlace(SeedOf(world, n++), free));
        return stood;
    }

    public static int SeedOf(int world, int k) => (int)(Seeded.Unit(world, Salt + 40 + k) * 1e6f);

    public static Vector2? Nearest(Vector2 asked, List<PlacedIsland> placed, List<Vector3> kept, System.Func<Vector2, bool> clear)
    {
        Vector2? best = null;
        float nearest = float.MaxValue;
        for (int k = 0; k < World.SquaresAround * World.SquaresNorthSouth; k++)
        {
            int i = k % World.SquaresAround - World.SquaresAround / 2, j = k / World.SquaresAround - World.SquaresNorthSouth / 2;
            var at = new Vector2(World.Wrap(i * IslandRecipe.Square), j * IslandRecipe.Square);
            float off = World.Distance(at, asked);
            if (off >= nearest || !Fits(at, placed, kept, clear)) continue;
            (nearest, best) = (off, at);
        }
        return best;
    }
}
