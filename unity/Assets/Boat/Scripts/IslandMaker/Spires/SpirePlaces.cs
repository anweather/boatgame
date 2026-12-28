using System.Collections.Generic;
using UnityEngine;

// Where a world's islands of spires stand (brief 406): each is asked for as a bearing and a distance from home (Great, Others: the lines to change when they are to move), and stands on the free square nearest to that, sooner a little to one side than nearer home: no island's land near it, the great one far from cities and great sites, clear of the Evening Door's quiet water, home, the ice and the sand's heat. Any place may be asked for, near or far. A pure function of the world's seed and what already stands there.
public readonly struct SpirePlace
{
    public readonly SpireSize size;
    public readonly int seed;
    public readonly Vector2 centre;

    public SpirePlace(SpireSize size, int seed, Vector2 centre)
    {
        this.size = size;
        this.seed = seed;
        this.centre = centre;
    }
}

public readonly struct SpireAsked
{
    public readonly SpireSize size;
    public readonly float bearing, km;

    public SpireAsked(SpireSize size, float bearing, float km)
    {
        this.size = size;
        this.bearing = Mathf.Repeat(bearing, 360f);
        this.km = km;
    }

    public Vector2 At => World.HomeCentre + IslandShape.Compass(bearing) * (km * 1000f);
}

public static class SpirePlaces
{
    static SpireAsked Great(int world) => new(SpireSize.Great, world == 1 ? 254f : 360f * Seeded.Unit(world, Salt), 112f);

    static IEnumerable<SpireAsked> Others(int world)
    {
        float turn = 360f * Seeded.Unit(world, Salt + 1);
        for (int k = 0; k < Middles; k++) yield return new(SpireSize.Middle, turn + 120f * k, Mathf.Lerp(48f, 84f, Seeded.Unit(world, Salt + 10 + k)));
        for (int k = 0; k < Smalls; k++) yield return new(SpireSize.Small, turn + 30f + 60f * k, Mathf.Lerp(26f, 70f, Seeded.Unit(world, Salt + 20 + k)));
    }

    public const int Middles = 3, Smalls = 6, Salt = 406;
    public const float FromACity = 15000f, FromGreat = 9000f, FromTheIce = 24000f, FromTheSand = 15000f, FromHome = 6000f, Apart = 12000f, ShortCosts = 3f;

    public static float Clear(SpireSize size) => size == SpireSize.Great ? 3200f : size == SpireSize.Middle ? 2200f : 1100f;

    static bool Fits(Vector2 at, SpireSize size, List<PlacedIsland> placed, WorldSites sites, List<Vector3> kept, System.Func<Vector2, bool> clear)
    {
        bool great = size == SpireSize.Great;
        float most = SpireNumbers.Of(size).Reach(SpireNumbers.Of(size).highest) * 1.08f;
        if (World.North - at.y < (great ? FromTheIce : FromTheIce * 0.5f) || at.y - World.South < (great ? FromTheSand : FromTheSand * 0.5f)) return false;
        if (World.Distance(at, World.HomeCentre) < FromHome + most || EveningDoorPlace.Off(at) < EveningDoorPlace.Quiet + most) return false;
        foreach (var k in kept)
            if (World.Distance(at, new Vector2(k.x, k.y)) < k.z + most + 500f) return false;
        if (!clear(at)) return false;
        foreach (var p in placed)
        {
            var grant = sites.GrantOf(p);
            float least = p.recipe.LandReach + most + (great ? 500f : 350f);
            if (great) least = Mathf.Max(least, Mathf.Max(Clear(size) + p.recipe.LandReach, grant == SiteGrant.City ? FromACity : grant == SiteGrant.Great ? FromGreat : 0f));
            if (World.Distance(at, p.centre) < least) return false;
        }
        return true;
    }

    public static Vector2? Free(SpireAsked asked, List<PlacedIsland> placed, WorldSites sites, List<Vector3> kept, List<SpirePlace> stood) => Free(asked, placed, sites, kept, at => stood.TrueForAll(s => World.Distance(at, s.centre) >= Apart));

    public static Vector2? Free(SpireAsked asked, List<PlacedIsland> placed, WorldSites sites, List<Vector3> kept, System.Func<Vector2, bool> clear)
    {
        Vector2? best = null;
        float nearest = float.MaxValue;
        int west = -World.SquaresAround / 2, south = -World.SquaresNorthSouth / 2;
        for (int j = south; j < south + World.SquaresNorthSouth; j++)
            for (int i = west; i < west + World.SquaresAround; i++)
            {
                var at = new Vector2(World.Wrap(i * IslandRecipe.Square), j * IslandRecipe.Square);
                float off = World.Distance(at, asked.At) + ShortCosts * Mathf.Max(0f, asked.km * 1000f - World.Distance(at, World.HomeCentre));
                if (off >= nearest || !Fits(at, asked.size, placed, sites, kept, clear)) continue;
                nearest = off;
                best = at;
            }
        return best;
    }

    public static int SeedOf(int world, int k) => (int)(Seeded.Unit(world, Salt + 40 + k) * 1e6f);

    public static List<SpireAsked> Asked(int world)
    {
        var all = new List<SpireAsked> { Great(world) };
        all.AddRange(Others(world));
        return all;
    }

    public static List<SpirePlace> Of(int world, List<PlacedIsland> placed, WorldSites sites, List<Vector3> kept, SpireAsked? great = null)
    {
        var stood = new List<SpirePlace>();
        void Stand(SpireAsked asked, int k)
        {
            if (Free(asked, placed, sites, kept, stood) is { } at) stood.Add(new SpirePlace(asked.size, SeedOf(world, k), at));
        }
        Stand(great ?? Great(world), 0);
        int n = 1;
        foreach (var asked in Others(world)) Stand(asked, n++);
        return stood;
    }
}
