using UnityEngine;

// The towers where a wall's runs meet the sea (C55, C58): the coastal tower at the outermost end of each flank, and a turret at every end between them, one for two that lie close by.
public static class CityWallTowers
{
    public const float TurretShare = 1.5f;

    internal static float LowestRound(IslandShape shape, Vector2 p, float half)
    {
        float foot = shape.Height(p);
        for (int q = 0; q < 16; q++) foot = Mathf.Min(foot, shape.Height(p + IslandShape.Compass(q * 22.5f) * half));
        return foot;
    }

    public static bool AtATurret(CityWall wall, Vector2 end) => wall.turrets.Exists(t => (t.at - end).magnitude < t.wide * TurretShare);

    internal static CityWallTower AddTower(CityWallSite site, CityWallRun run, bool atStart, Vector2 at, Vector2 facing, float carried, bool past)
    {
        var style = site.wall.style;
        var tower = new CityWallTower
        {
            at = at,
            facing = facing,
            high = style.towerHigh,
            wide = style.towerWide,
            foot = LowestRound(site.shape, at, style.towerWide * 0.5f),
            ground = site.shape.Height(at),
            fromWater = site.FromWater(at),
            carried = carried,
            stands = site.shape.GroundAt(at),
            run = run,
            atStart = atStart,
            past = past,
        };
        site.wall.towers.Add(tower);
        return tower;
    }

    internal static void Flanks(CityWallSite site)
    {
        var wall = site.wall;
        if (wall.towers.Count <= 2) return;
        var (lo, hi) = Outermost(site);
        foreach (var t in wall.towers)
            if (t != lo && t != hi) Turret(site, t);
        wall.towers.RemoveAll(t => t != lo && t != hi);
    }

    static (CityWallTower lo, CityWallTower hi) Outermost(CityWallSite site)
    {
        var plan = site.plan;
        var inland = plan.seaward.sqrMagnitude > 1e-6f ? -plan.seaward.normalized : (plan.market - plan.quay).normalized;
        CityWallTower lo = null, hi = null;
        float least = float.MaxValue, most = float.MinValue;
        foreach (var t in site.wall.towers)
        {
            float a = Vector2.SignedAngle(inland, t.at - plan.market);
            if (a < least)
            {
                least = a;
                lo = t;
            }
            if (a > most)
            {
                most = a;
                hi = t;
            }
        }
        return (lo, hi);
    }

    static void Turret(CityWallSite site, CityWallTower t)
    {
        var wall = site.wall;
        wall.seaEnds.Add(t.at);
        var shared = wall.turrets.Find(u => (u.at - t.at).magnitude < wall.style.turretWide * TurretShare);
        if (shared != null)
        {
            shared.at = (shared.at + t.at) * 0.5f;
            shared.facing = (shared.facing + t.facing).normalized;
            shared.foot = LowestRound(site.shape, shared.at, wall.style.turretWide * 0.5f);
            shared.ground = site.shape.Height(shared.at);
            shared.fromWater = site.FromWater(shared.at);
            shared.carried = Mathf.Max(shared.carried, t.carried);
            shared.stands = site.shape.GroundAt(shared.at);
            return;
        }
        wall.turrets.Add(new CityWallTower
        {
            at = t.at,
            facing = t.facing,
            high = wall.style.turretHigh,
            wide = wall.style.turretWide,
            foot = LowestRound(site.shape, t.at, wall.style.turretWide * 0.5f),
            ground = t.ground,
            fromWater = t.fromWater,
            carried = t.carried,
            stands = t.stands,
            run = t.run,
            atStart = t.atStart,
            past = t.past,
        });
    }
}
