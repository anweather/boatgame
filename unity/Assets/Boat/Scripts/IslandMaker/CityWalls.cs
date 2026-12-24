using System.Collections.Generic;
using UnityEngine;

// The making of a city's wall, in order (C52): whether the city has one, its line laid round the town, the outlying homes left outside it, the roads that loop out and back taken in, its ends carried to the sea, its gates and its towers.
public static class CityWalls
{
    public const int HousesLeast = 60, RootPasses = 3, LoopPasses = 3;
    public const float Step = 2f, StreetPad = 1.5f, LengthLeast = 200f, TownShare = 0.75f;

    public const string Coastal = CityWallStyles.Coastal, Turret = CityWallStyles.Turret;
    public const float TurretShare = CityWallTowers.TurretShare;

    public static bool AtATurret(CityWall wall, Vector2 end) => CityWallTowers.AtATurret(wall, end);

    public static bool GatesAtTheWall(CityPlan plan) => CityWallGates.GatesAtTheWall(plan);

    public static CityWall Lay(IslandShape shape, CityPlan plan, System.Func<List<Vector2>, CityStreet> lane = null)
    {
        var wall = new CityWall { style = CityWallStyles.Of(plan.theme) };
        wall.none = WhyNone(plan, wall.style);
        if (wall.none != null) return wall;
        var site = new CityWallSite(shape, plan, wall, null);
        LineLaid(site);
        if (wall.Length < LengthLeast)
        {
            wall.none = wall.runs.Count == 0 ? "no landward side: its built ground meets the water all round" : $"too little landward side: {wall.Length:0} m";
            wall.runs.Clear();
            wall.bounds.Clear();
            wall.outside.Clear();
            wall.outsideAreas.Clear();
            return wall;
        }
        foreach (var run in wall.runs)
            if (!run.closed)
            {
                CityWallEnd.ToTheShore(site, run, true);
                CityWallEnd.ToTheShore(site, run, false);
            }
        CityWallTowers.Flanks(site);
        Gated(site, lane);
        Piers(wall);
        CityWatchtowers.Lay(site);
        return wall;
    }

    static string WhyNone(CityPlan plan, WallStyle style)
    {
        if (style.kind == WallKind.Open) return "its kind is open";
        if (plan.theme.afloat) return "it floats";
        if (plan.radius < CityPlans.Radius * TownShare) return "a town";
        return plan.Houses < HousesLeast ? $"too small: {plan.Houses} homes, under {HousesLeast}" : null;
    }

    static void LineLaid(CityWallSite site)
    {
        var (plan, wall) = (site.plan, site.wall);
        var first = CityWallLine.Line(site, null);
        var beyond = CityWallBeyond.Of(plan, wall, first);
        bool Far(Vector2 p) => first.FromMain(p) > CityWallBeyond.BeyondReach;
        bool Leaves(CityStreet s)
        {
            foreach (var p in Along(s.way, Step))
                if (Far(p)) return true;
            return false;
        }
        System.Func<Vector2, bool> outer = null;
        bool roadsOut = wall.runs.Count > 0 && plan.streets.Exists(s => !s.island && s.kind != CityStreetKind.Bridge && Leaves(s));
        if (roadsOut || beyond.Count > 0) outer = Far;
        LaidAgain(site, beyond, outer, null, roadsOut);
        TakeInLoops(site, beyond, outer);
        wall.outside.AddRange(plan.plots.FindAll(beyond.Contains));
        wall.outside.AddRange(plan.open.FindAll(beyond.Contains));
        wall.outsideAreas.AddRange(plan.areas.FindAll(beyond.Contains));
    }

    static void LaidAgain(CityWallSite site, HashSet<object> beyond, System.Func<Vector2, bool> outer, List<WallPoint> taken, bool evenIfNone)
    {
        var wall = site.wall;
        for (int pass = 0; pass < RootPasses && (evenIfNone || beyond.Count > 0); pass++)
        {
            wall.runs.Clear();
            wall.bounds.Clear();
            wall.stubs = wall.ridges = wall.cliffs = wall.cut = 0;
            CityWallLine.Line(site, beyond, outer, taken);
            if (beyond.RemoveWhere(t => CityWallOutside.Crossed(wall, t)) == 0) break;
        }
    }

    static void TakeInLoops(CityWallSite site, HashSet<object> beyond, System.Func<Vector2, bool> outer)
    {
        var (plan, wall) = (site.plan, site.wall);
        var taken = new List<WallPoint>();
        for (int pass = 0; pass < LoopPasses && wall.runs.Count > 0; pass++)
        {
            bool took = false;
            foreach (var loop in CityWallLoops.OutAndBackIn(plan, wall, false))
            {
                if (loop.length <= CityCornersInside.OutsideMost) continue;
                var trial = new List<WallPoint>(taken);
                trial.AddRange(loop.points);
                if (!TookIn(site, beyond, outer, trial)) continue;
                taken = trial;
                wall.loopsIn++;
                took = true;
            }
            if (!took) break;
        }
        if (wall.loopsIn > 0) plan.gave.Add($"{wall.loopsIn} roads that went out of one gate and back in by another taken inside the wall");
    }

    static bool TookIn(CityWallSite site, HashSet<object> beyond, System.Func<Vector2, bool> outer, List<WallPoint> trial)
    {
        var (plan, wall, built) = (site.plan, site.wall, site.built);
        int crossed = CityWallLoops.Crossings(plan, wall);
        var runs = new List<CityWallRun>(wall.runs);
        var bounds = new List<List<Vector2>>(wall.bounds);
        var counts = (wall.stubs, wall.ridges, wall.cliffs, wall.cut);
        var was = new HashSet<object>(beyond);
        CityWallOutside.TakeIn(plan, beyond, trial);
        LaidAgain(site, beyond, outer, trial, true);
        if (wall.runs.Count > 0 && CityWallLoops.Crossings(plan, wall) < crossed) return true;
        wall.runs.Clear();
        wall.runs.AddRange(runs);
        wall.bounds.Clear();
        wall.bounds.AddRange(bounds);
        (wall.stubs, wall.ridges, wall.cliffs, wall.cut) = counts;
        beyond.Clear();
        beyond.UnionWith(was);
        site.built = built;
        return false;
    }

    static void Gated(CityWallSite site, System.Func<List<Vector2>, CityStreet> lane)
    {
        var (shape, plan, wall) = (site.shape, site.plan, site.wall);
        CityWallGates.Gates(shape, plan, wall);
        if (CityWallRoads.ToTheMainRoads(plan, wall, lane) > 0)
        {
            wall.gates.Clear();
            CityWallGates.Gates(shape, plan, wall);
        }
        if (!wall.gates.Exists(g => CityWallGates.OnTheLandSide(wall, g.at) && CityWallGates.LeadsOut(wall, g)) && CityLandGate.Lay(site, lane))
        {
            wall.gates.Clear();
            CityWallGates.Gates(shape, plan, wall);
        }
    }

    static void Piers(CityWall wall)
    {
        foreach (var g in wall.gates) wall.piers.AddRange(CityWallGates.GatePiers(wall, g));
        foreach (var run in wall.runs)
            if (!run.closed)
                foreach (bool atStart in new[] { true, false })
                {
                    var end = atStart ? run.line[0] : run.line[run.line.Count - 1];
                    if (!wall.towers.Exists(t => t.run == run && t.atStart == atStart && !t.cliffTop) && !CityWallTowers.AtATurret(wall, end)) wall.piers.Add(end);
                }
    }

    public static void OnTheGroundAsLaid(IslandShape shape, CityWall wall)
    {
        if (wall?.style.watchtower == null) return;
        foreach (var t in wall.watchtowers)
        {
            t.foot = Mathf.Min(t.foot, CityWallTowers.LowestRound(shape, t.at, wall.style.watchWide * 0.5f));
            t.ground = shape.Height(t.at);
        }
    }

    public static IEnumerable<Vector2> Along(Way way, float step)
    {
        var pts = way.points;
        if (pts.Count == 0) yield break;
        yield return new Vector2(pts[0].x, pts[0].z);
        for (int k = 1; k < pts.Count; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var b = new Vector2(pts[k].x, pts[k].z);
            int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / step));
            for (int i = 1; i <= n; i++) yield return Vector2.Lerp(a, b, i / (float)n);
        }
    }
}
