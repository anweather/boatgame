// The starting village's site on each seed's home island for the wind-set village experiment (#1247), handed as HomeVillageTool and the tests hand it, with the steady wind of the belt it lies in.
using System.Linq;
using UnityEngine;

public sealed class HomeSite
{
    public readonly int seed;
    public readonly IslandPlan island;
    public readonly HomeVillageSite site;
    public readonly float windFrom;
    public readonly bool trade;

    public HomeSite(int seed)
    {
        this.seed = seed;
        var p = island = IslandPlan.Home(seed);
        site = HomeVillageSite.Of(seed, p.village, p.villageWay, p.villageLevel, p.villageRound, p.dockFrom, p.dockLength, (x, z) => p.Height(new Vector2(x, z)));
        if (p.path != null) site.keptWays.Add(p.path.points.Select(q => new Vector2(q.x, q.z)).ToArray());
        for (int k = 0; k < 360; k++)
        {
            float a = k * 2f * Mathf.PI / 360f;
            if (Strewn.Edge(p, new Vector2(Mathf.Sin(a), Mathf.Cos(a)), IslandPlan.WashedUpAbove, out var at) && (at - p.village).magnitude < 150f) site.washUp.Add(at);
        }
        var belts = new WindBelts(seed);
        var wind = belts.Wind(site.middle);
        trade = belts.Trade(site.middle);
        windFrom = Bearing(-wind);
    }

    public static float Bearing(Vector2 d) => Mathf.Repeat(Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, 360f);

    public Vector2 OffTheWater(float metres)
    {
        var p = site.dockFrom;
        while (site.Ground(p) > 0f) p += site.toSea * 0.5f;
        return p + site.toSea * metres;
    }
}
