using UnityEngine;

// The coastal tower on a cliff's top (C60, C112): where a wall's end is left at the foot of a cliff whose top runs out to a sea cliff over RockMost, set back from the edge to where its drum stands safe; and set back again along its own line once the street beds are cut, where a cut face has made its foot unsafe.
internal static class CityWallCliffTops
{
    public const float CliffBack = 2f, CliffBackMost = 12f, DrumFallMost = 1f;

    public static bool OnTheCliffTop(CityWallSite site, CityWallRun run, bool atStart, Vector2 end, Vector2 on)
    {
        if (!Best(site, run, end, on, out var way, out float edge, out float back)) return false;
        var at = end + way * (edge - back);
        var tower = CityWallTowers.AddTower(site, run, atStart, at, way, 0f, false);
        tower.cliffTop = true;
        tower.overSea = tower.ground - site.sea;
        tower.fromEdge = back - tower.wide * 0.5f;
        tower.fromEnd = (at - end).magnitude;
        return true;
    }

    public static void OnTheGroundAsLaid(IslandShape shape, CityPlan plan)
    {
        if (plan.wall == null) return;
        var site = new CityWallSite(shape, plan, plan.wall, new CityWallPoints());
        foreach (var t in plan.wall.towers)
            if (t.cliffTop && !StandsSafe(site, t.at, t.wide * 0.5f)) SetBack(site, t);
    }

    static void SetBack(CityWallSite site, CityWallTower t)
    {
        var end = t.atStart ? t.run.line[0] : t.run.line[t.run.line.Count - 1];
        if (!Best(site, t.run, end, t.facing, out var way, out float edge, out float back)) return;
        float half = t.wide * 0.5f;
        t.facing = way;
        t.at = end + way * (edge - back);
        t.foot = CityWallTowers.LowestRound(site.shape, t.at, half);
        t.ground = site.shape.Height(t.at);
        t.fromWater = site.FromWater(t.at);
        t.stands = site.shape.GroundAt(t.at);
        t.overSea = t.ground - site.sea;
        t.fromEdge = back - half;
        t.fromEnd = (t.at - end).magnitude;
    }

    static bool Best(CityWallSite site, CityWallRun run, Vector2 end, Vector2 on, out Vector2 way, out float edge, out float back)
    {
        float best = float.MaxValue;
        way = default;
        edge = back = 0f;
        foreach (var (w, turned) in CityWallShore.Turned(on))
        {
            float e = SeaCliffEdge(site, run, end, w);
            if (e < 0f) continue;
            float b = SetBackFrom(site, end, w, e);
            if (b < 0f) continue;
            float cost = (e - b) * turned;
            if (cost >= best) continue;
            best = cost;
            way = w;
            edge = e;
            back = b;
        }
        return best < float.MaxValue;
    }

    static float SeaCliffEdge(CityWallSite site, CityWallRun run, Vector2 end, Vector2 way)
    {
        float rise = -1f;
        for (float t = CityWallWater.ShoreStep; t <= CityWallWater.ShoreReach; t += CityWallWater.ShoreStep)
        {
            var p = end + way * t;
            float h = site.shape.Height(p, out _, out bool lake);
            if (lake) return -1f;
            if (h < site.sea)
            {
                if (rise < 0f || t - rise > CityWallShore.CliffAcross) return -1f;
                float top = site.shape.Height(end + way * Mathf.Max(0f, rise - CityWallWater.ShoreStep));
                return top - site.sea > CityWallShore.RockMost ? rise : -1f;
            }
            var ground = site.shape.GroundAt(p);
            if (ground == IslandGround.River || site.built.TooNear(p) || site.NearTheWaterfront(p)) return -1f;
            if (site.Crosses(run, end + way * (t - CityWallWater.ShoreStep), p)) return -1f;
            if (ground == IslandGround.Cliff)
            {
                if (rise < 0f) rise = t;
            }
            else rise = -1f;
        }
        return -1f;
    }

    static float SetBackFrom(CityWallSite site, Vector2 end, Vector2 way, float edge)
    {
        float half = site.wall.style.towerWide * 0.5f;
        for (float back = half + CliffBack; back <= half + CliffBackMost && back < edge; back += CityWallWater.ShoreStep)
            if (StandsSafe(site, end + way * (edge - back), half)) return back;
        return -1f;
    }

    static bool StandsSafe(CityWallSite site, Vector2 at, float half) => !site.built.TooNear(at) && SafeFoot(site.shape, site.plan, at, half, site.sea) && site.shape.Height(at) - CityWallTowers.LowestRound(site.shape, at, half) < DrumFallMost;

    public static bool SafeFoot(IslandShape shape, CityPlan plan, Vector2 at, float half, float sea)
    {
        if (CityWallWater.Wet(shape, at, sea) || shape.OnACliff(at)) return false;
        for (int k = 0; k < 16; k++)
        {
            var p = at + IslandShape.Compass(k * 22.5f) * (half + CliffBack);
            var ground = shape.GroundAt(p);
            if (CityWallWater.Wet(shape, p, sea) || ground == IslandGround.Cliff || ground == IslandGround.River || ground == IslandGround.Road) return false;
        }
        foreach (var s in plan.streets)
        {
            float clear = s.way.halfWidth + CityWalls.StreetPad + half;
            foreach (var q in CityWalls.Along(s.way, CityWalls.Step))
                if ((q - at).sqrMagnitude < clear * clear) return false;
        }
        return !plan.plots.Exists(q => Crowds(q, at, half)) && !plan.open.Exists(q => Crowds(q, at, half));
    }

    static bool Crowds(CityPlot q, Vector2 at, float half) => (q.at - at).sqrMagnitude < 2500f && CityWallOutside.FromPlot(q, at) < half + CliffBack;
}
