// Where the three cities nobody has seen would stand in a world (docs/design/studies/three-cities-in-the-voyage.md): the peak on a big island some 30 to 60 km from home, by the way back from one of the far cities; the hollow on an island of its own in clear water beside the way between home and the city that builds ships; the deep on a drowned bank of its own in open water, on the way to the Evening Door and just outside its quiet water. A rule on paper, tried on the game's own islands: nothing in the game reads it.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class ThreePlaces
{
    public const float PeakHigh = 2600f, PeakReach = 2850f, PeakFrom = 30000f, PeakTo = 60000f;
    public const float HollowReach = 600f, HollowClear = 600f, HollowOffWay = 1000f, HollowHill = 260f;
    public const float DeepReach = 700f, DeepClear = 1500f, DeepOffQuiet = 1500f;

    public readonly int seed;
    public readonly KnownIsles isles;
    public readonly List<SongCity> cities;
    public readonly KnownIsles.Isle peak, yardIsle;
    public readonly Vector2 hollow, deep;
    public readonly SongCity yard, peakBy;
    public readonly int givesWay;

    static Vector2 Home => World.HomeCentre;

    public static float Turn(Vector2 a, Vector2 by, Vector2 b) => (World.Distance(a, by) + World.Distance(by, b)) / World.Distance(a, b);

    public static float Bearing(Vector2 from, Vector2 to) => Mathf.Repeat(Mathf.Atan2(World.Offset(from, to).x, World.Offset(from, to).y) * Mathf.Rad2Deg, 360f);

    public ThreePlaces(int seed, KnownIsles isles, SongCity yard)
    {
        (this.seed, this.isles, this.yard) = (seed, isles, yard);
        cities = SongCities.Of(seed);
        yardIsle = isles.isles.Find(i => i.placed?.key == yard.place);
        var free = isles.isles.Where(i => i.placed != null && !cities.Exists(c => c.place == i.placed.key) && !WorldSites.Quiet(i.placed)).ToList();
        var far = cities.Where(c => c.place != cities[0].place).ToList();
        float Least(KnownIsles.Isle i) => far.Min(c => Turn(c.centre, i.centre, Home));
        peak = free.Where(MayBeThePeak).OrderBy(Least).FirstOrDefault();
        if (peak != null)
        {
            peakBy = far.OrderBy(c => Turn(c.centre, peak.centre, Home)).First();
            givesWay = isles.isles.Count(i => i != peak && World.Distance(i.centre, peak.centre) < PeakReach + i.half + IslandLayout.Apart);
        }
        hollow = Hollow();
        deep = Deep();
    }

    bool MayBeThePeak(KnownIsles.Isle i)
    {
        float away = World.Distance(i.centre, Home);
        return i.placed.recipe.scale >= IslandScale.Huge && i.placed.sea != Seascape.Archipelago && !i.stormy && away >= PeakFrom && away <= PeakTo && EveningDoorPlace.Off(i.centre) > Reach.TallSeenTo
            && cities.All(c => World.Distance(c.centre, i.centre) > 12000f);
    }

    float Shore(Vector2 at) => isles.isles.Min(i => KnownIsles.FromShore(i, at));

    Vector2 Hollow()
    {
        var way = World.Offset(Home, yard.centre);
        var across = new Vector2(-way.y, way.x).normalized;
        var best = Vector2.zero;
        float least = float.PositiveInfinity;
        for (float along = 0.3f; along <= 0.7f; along += 0.02f)
            for (float aside = HollowReach + HollowOffWay; aside <= 6000f; aside += 200f)
                foreach (float side in new[] { -1f, 1f })
                {
                    var at = World.Wrap(Home + way * along + across * (aside * side));
                    float worth = aside + Mathf.Abs(along - 0.5f) * way.magnitude * 0.5f;
                    if (worth >= least || Shore(at) < HollowReach + HollowClear) continue;
                    (least, best) = (worth, at);
                }
        return best;
    }

    Vector2 Deep()
    {
        var best = Vector2.zero;
        float least = float.PositiveInfinity;
        for (float back = 0f; back <= 8000f; back += 250f)
            for (float aside = -5000f; aside <= 5000f; aside += 250f)
            {
                var at = EveningDoorPlace.Centre + new Vector2(-(EveningDoorPlace.Quiet + DeepOffQuiet + back), aside);
                float worth = back + Mathf.Abs(aside);
                if (worth >= least || Shore(at) < DeepReach + DeepClear) continue;
                (least, best) = (worth, at);
            }
        return best;
    }

    public float TopSeenFrom(Vector2 eye, float height)
    {
        float away = World.Distance(eye, peak.centre), hidden = WorldShapes.Now.Drop(Mathf.Max(0f, away - WorldShapes.Now.Horizon(height)), 0f);
        return Mathf.Atan2(PeakHigh - hidden, away) * Mathf.Rad2Deg;
    }
}
