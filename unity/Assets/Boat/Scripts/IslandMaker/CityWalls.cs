using System.Collections.Generic;
using UnityEngine;

// The making of a city's wall, in order (C52): whether the city has one, its line, what is left outside it, the roads that loop out and back taken in, its ends carried to the sea, its gates and its towers.
public static class CityWalls
{
    public const int HousesLeast = 60, RootPasses = 3;
    public const float Step = 2f, StreetPad = 1.5f;
    public const float LengthLeast = 200f, TownShare = 0.75f;
    public const int LoopPasses = 3;

    public static CityWall Lay(IslandShape shape, CityPlan plan, System.Func<List<Vector2>, CityStreet> lane = null)
    {
        var style = CityWallStyles.Of(plan.theme);
        var wall = new CityWall { style = style };
        if (style.kind == WallKind.Open) wall.none = "its kind is open";
        else if (plan.theme.afloat) wall.none = "it floats";
        else if (plan.radius < CityPlans.Radius * TownShare) wall.none = "a town";
        else if (plan.Houses < HousesLeast) wall.none = $"too small: {plan.Houses} homes, under {HousesLeast}";
        if (wall.none != null) return wall;
        float sea = CityShore.Line(shape, plan);
        var hash = CityWallLine.Line(shape, plan, wall, null, sea, out var grid);
        var beyond = CityWallOutside.Beyond(plan, wall, grid);
        var first = grid;
        bool roadsOut = wall.runs.Count > 0 && plan.streets.Exists(s => !s.island && s.kind != CityStreetKind.Bridge && Out(s));
        bool Out(CityStreet s)
        {
            foreach (var p in Along(s.way, Step))
                if (first.FromMain(p) > CityWallOutside.BeyondReach) return true;
            return false;
        }
        System.Func<Vector2, bool> outer = null;
        for (int pass = 0; pass < RootPasses && (beyond.Count > 0 || roadsOut); pass++)
        {
            outer = p => first.FromMain(p) > CityWallOutside.BeyondReach;
            wall.runs.Clear();
            wall.bounds.Clear();
            wall.stubs = wall.ridges = wall.cliffs = wall.cut = 0;
            hash = CityWallLine.Line(shape, plan, wall, beyond, sea, out _, outer);
            if (beyond.RemoveWhere(t => CityWallOutside.Crossed(wall, t)) == 0) break;
        }
        var taken = new List<WallPoint>();
        for (int pass = 0; pass < LoopPasses && wall.runs.Count > 0; pass++)
        {
            bool took = false;
            foreach (var loop in CityWallLoops.OutAndBackIn(plan, wall, false))
            {
                if (loop.length <= CityJoins.OutsideMost) continue;
                int crossed = CityWallLoops.Crossings(plan, wall);
                var runs = new List<CityWallRun>(wall.runs);
                var bounds = new List<List<Vector2>>(wall.bounds);
                var counts = (wall.stubs, wall.ridges, wall.cliffs, wall.cut);
                var was = new HashSet<object>(beyond);
                var wasHash = hash;
                var trial = new List<WallPoint>(taken);
                trial.AddRange(loop.points);
                CityWallOutside.TakeIn(plan, beyond, trial);
                for (int root = 0; root < RootPasses; root++)
                {
                    wall.runs.Clear();
                    wall.bounds.Clear();
                    wall.stubs = wall.ridges = wall.cliffs = wall.cut = 0;
                    hash = CityWallLine.Line(shape, plan, wall, beyond, sea, out _, outer, trial);
                    if (beyond.RemoveWhere(t => CityWallOutside.Crossed(wall, t)) == 0) break;
                }
                if (wall.runs.Count > 0 && CityWallLoops.Crossings(plan, wall) < crossed)
                {
                    taken = trial;
                    wall.loopsIn++;
                    took = true;
                    continue;
                }
                wall.runs.Clear();
                wall.runs.AddRange(runs);
                wall.bounds.Clear();
                wall.bounds.AddRange(bounds);
                (wall.stubs, wall.ridges, wall.cliffs, wall.cut) = counts;
                beyond.Clear();
                beyond.UnionWith(was);
                hash = wasHash;
            }
            if (!took) break;
        }
        if (wall.loopsIn > 0) plan.gave.Add($"{wall.loopsIn} roads that went out of one gate and back in by another taken inside the wall");
        foreach (var q in plan.plots)
            if (beyond.Contains(q)) wall.outside.Add(q);
        foreach (var q in plan.open)
            if (beyond.Contains(q)) wall.outside.Add(q);
        foreach (var a in plan.areas)
            if (beyond.Contains(a)) wall.outsideAreas.Add(a);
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
                CityWallShore.ToTheShore(shape, plan, wall, run, true, hash, sea);
                CityWallShore.ToTheShore(shape, plan, wall, run, false, hash, sea);
            }
        CityWallTowers.Flanks(shape, plan, wall, sea);
        CityWallGates.Gates(shape, plan, wall);
        if (CityWallRoads.ToTheMainRoads(plan, wall, lane) > 0)
        {
            wall.gates.Clear();
            CityWallGates.Gates(shape, plan, wall);
        }
        if (!wall.gates.Exists(g => CityWallGates.OnTheLandSide(wall, g.at) && CityWallGates.LeadsOut(wall, g)) && CityWallRoads.LandGate(shape, plan, wall, sea, lane))
        {
            wall.gates.Clear();
            CityWallGates.Gates(shape, plan, wall);
        }
        foreach (var g in wall.gates) wall.piers.AddRange(CityWallGates.GatePiers(wall, g));
        foreach (var run in wall.runs)
            if (!run.closed)
            {
                if (!wall.towers.Exists(t => t.run == run && t.atStart && !t.cliffTop) && !CityWallTowers.AtATurret(wall, run.line[0])) wall.piers.Add(run.line[0]);
                if (!wall.towers.Exists(t => t.run == run && !t.atStart && !t.cliffTop) && !CityWallTowers.AtATurret(wall, run.line[run.line.Count - 1])) wall.piers.Add(run.line[run.line.Count - 1]);
            }
        CityWallTowers.Watchtowers(shape, plan, wall);
        return wall;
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
