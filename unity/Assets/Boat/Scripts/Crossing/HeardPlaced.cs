using System.Collections.Generic;
using UnityEngine;

// The three cities' signs in one world of the game (-hear-of-the-cities), worked out once on a low worker: the islands somebody may tell of (KnownIsles) as the sea the rule asks for (HeardSea), the places the three have while each stands alone (FarPlaces), and their nine signs (CitiesHeard); and where on a raised island's ground a thing of theirs stands: dry, nearly flat, the nearest such place to where it is wanted.
public sealed class HeardPlaced
{
    public const float CurrentsWithin = 24000f, Dry = 0.9f, Flattest = 0.16f, Reach = 34f, Step = 2f;

    public readonly int seed;
    public readonly CityHeard[] cities;
    public readonly float homeHill;

    public HeardPlaced(KnownIsles isles, PaceSettings pace)
    {
        seed = isles.seed;
        var home = IslandPlan.Home(seed);
        homeHill = home.peak;
        var sea = SeaOf(isles, pace, homeHill);
        var middle = Storms.SeasMiddle(seed, pace);
        var at = FarPlaces.Of(sea, p => Storms.Seas(p, middle, pace) > 0f);
        cities = new CityHeard[at?.Length ?? 0];
        for (int c = 0; c < cities.Length; c++) cities[c] = CitiesHeard.Of((HeardCity)c, at[c], sea);
    }

    public static HeardSea SeaOf(KnownIsles isles, PaceSettings pace, float homeHill)
    {
        var belts = new WindBelts(isles.seed, pace);
        var sea = new HeardSea { seed = isles.seed, home = World.HomeCentre, homeHill = homeHill, horizon = WorldShapes.Now.Horizon, wind = p => belts.Wind(p) };
        var near = new List<(Vector2, float)>();
        foreach (var i in isles.isles)
        {
            sea.isles.Add(new HeardIsle { key = i.key, at = World.Wrap(i.centre), reach = i.half, great = i.placed != null && isles.Great(i), stormy = i.stormy });
            if (World.Distance(i.centre, sea.home) < CurrentsWithin) near.Add((World.Near(i.centre, sea.home), i.half));
        }
        var currents = new SeaCurrents(belts, near);
        sea.current = p => currents.At(World.Near(p, sea.home));
        sea.lived = i => isles.Of(i.key) is { byHand: false } isle && isles.Lived(isle);
        return sea;
    }

    public static Vector2? Level(System.Func<Vector2, float> height, Vector2 wanted)
    {
        for (float r = 0f; r <= Reach; r += Step)
            for (int k = 0; k < (r > 0f ? 12 : 1); k++)
            {
                float a = 2f * Mathf.PI * k / 12f;
                var at = wanted + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r;
                float h = height(at);
                if (h < Dry) continue;
                float steepest = 0f;
                foreach (var way in new[] { Vector2.right, Vector2.left, Vector2.up, Vector2.down }) steepest = Mathf.Max(steepest, Mathf.Abs(height(at + way * 1.5f) - h) / 1.5f);
                if (steepest <= Flattest) return at;
            }
        return null;
    }
}
