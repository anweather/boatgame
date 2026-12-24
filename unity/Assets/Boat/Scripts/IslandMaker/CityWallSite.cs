using UnityEngine;

// What every step of making a city's wall works on (C52): the island, the city's plan, its wall so far, the height the sea reaches there, and the built ground the wall stands clear of.
internal sealed class CityWallSite
{
    public readonly IslandShape shape;
    public readonly CityPlan plan;
    public readonly CityWall wall;
    public readonly float sea;
    public CityWallPoints built;

    public CityWallSite(IslandShape shape, CityPlan plan, CityWall wall, CityWallPoints built)
    {
        this.shape = shape;
        this.plan = plan;
        this.wall = wall;
        this.built = built;
        sea = CityShore.Line(shape, plan);
    }

    public bool Wet(Vector2 p) => CityWallWater.Wet(shape, p, sea);

    public float FromWater(Vector2 p, float most = CityWallWater.ShoreReach) => CityWallWater.FromWater(shape, p, sea, most);

    public float NearestWater(Vector2 p, out Vector2 way, float most) => CityWallWater.NearestWater(shape, p, sea, out way, most);

    public bool NearTheWaterfront(Vector2 p) => CityWallWater.NearTheWaterfront(plan, p);

    public bool Crosses(CityWallRun self, Vector2 a, Vector2 b)
    {
        foreach (var r in wall.runs)
        {
            if (r == self) continue;
            foreach (var (p, q) in r.Segments())
                if (CityLines.Cross(a, b, p, q, out _)) return true;
        }
        return false;
    }
}
