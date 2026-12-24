using System.Collections.Generic;
using UnityEngine;

// What of a city lies outside its wall (C56): the outlying plots and greens the wall does not go round, the homes that make a suburb there, and a plot that crowds the wall's line.
public static class CityWallOutside
{
    public const float CrowdStep = 0.5f, CrowdSlack = 0.5f;
    public const float LoopTakeClose = 30f;
    public const int SuburbHomes = 4;
    public const float OutsideClear = 1f, CutSlack = 1.5f, MainReach = 30f, BeyondReach = 20f, HugSlack = 2f, HugShare = 0.5f;

    internal static void TakeIn(CityPlan plan, HashSet<object> beyond, List<WallPoint> taken)
    {
        if (beyond.Count == 0) return;
        var near = new List<Vector2>();
        foreach (var t in taken) near.Add(t.at);
        var things = Things(plan).FindAll(x => beyond.Contains(x.thing));
        for (bool grew = true; grew;)
        {
            grew = false;
            foreach (var (thing, points) in things)
            {
                if (!beyond.Contains(thing)) continue;
                bool close = false;
                foreach (var p in points)
                {
                    foreach (var q in near)
                        if ((p - q).sqrMagnitude < LoopTakeClose * LoopTakeClose)
                        {
                            close = true;
                            break;
                        }
                    if (close) break;
                }
                if (!close) continue;
                beyond.Remove(thing);
                near.AddRange(points);
                grew = true;
            }
        }
    }

    public static float OutsideRoom(WallStyle style) => style.Outer + OutsideClear;

    internal static bool Crossed(CityWall wall, object thing)
    {
        float edge = wall.style.Outer + OutsideClear * 0.5f;
        if (thing is CityPlot q)
        {
            foreach (var run in wall.runs)
                foreach (var (a, b) in run.Segments())
                    for (float t = 0f; t < 1f; t += 0.25f)
                    {
                        var p = Vector2.Lerp(a, b, t);
                        if ((p - q.at).sqrMagnitude < 2500f && FromPlot(q, p) < edge) return true;
                    }
            return false;
        }
        foreach (var p in AreaPoints((CityArea)thing))
            if (wall.Nearest(p) < edge) return true;
        return false;
    }

    internal static List<(object thing, List<Vector2> points)> Things(CityPlan plan)
    {
        var things = new List<(object, List<Vector2>)>();
        foreach (var q in plan.plots) things.Add((q, new List<Vector2>(q.Points(CityWalls.Step))));
        foreach (var q in plan.open) things.Add((q, new List<Vector2>(q.Points(CityWalls.Step))));
        foreach (var a in plan.areas) things.Add((a, new List<Vector2>(AreaPoints(a))));
        return things;
    }

    static float Apart(List<Vector2> a, List<Vector2> b)
    {
        float best = float.MaxValue;
        foreach (var p in a)
            foreach (var q in b) best = Mathf.Min(best, (p - q).sqrMagnitude);
        return Mathf.Sqrt(best);
    }

    internal static HashSet<object> Beyond(CityPlan plan, CityWall wall, CityWallGrid grid)
    {
        var beyond = new HashSet<object>();
        if (wall.runs.Count == 0) return beyond;
        grid.Main(MainReach);
        var things = Things(plan);
        var from = new float[things.Count];
        var candidates = new List<int>();
        for (int i = 0; i < things.Count; i++)
        {
            from[i] = float.MaxValue;
            foreach (var p in things[i].points) from[i] = Mathf.Min(from[i], grid.FromMain(p));
            if (from[i] > BeyondReach) candidates.Add(i);
        }
        if (candidates.Count == 0) return beyond;
        float gap = (wall.style.Inner + wall.style.clear) * 2f + CityWalls.StreetPad;
        var parent = new int[candidates.Count];
        for (int i = 0; i < parent.Length; i++) parent[i] = i;
        int Find(int i)
        {
            while (parent[i] != i) i = parent[i] = parent[parent[i]];
            return i;
        }
        for (int i = 0; i < candidates.Count; i++)
            for (int j = i + 1; j < candidates.Count; j++)
                if (Apart(things[candidates[i]].points, things[candidates[j]].points) < CityWallGrid.Close) parent[Find(i)] = Find(j);
        float hug = wall.style.Inner + wall.style.clear + CityWallLine.PushMost + HugSlack;
        var groups = new Dictionary<int, (int all, int hugged)>();
        for (int i = 0; i < candidates.Count; i++)
        {
            float nearest = float.MaxValue;
            foreach (var p in things[candidates[i]].points) nearest = Mathf.Min(nearest, wall.Nearest(p));
            int root = Find(i);
            groups.TryGetValue(root, out var g);
            groups[root] = (g.all + 1, g.hugged + (nearest <= hug ? 1 : 0));
        }
        var taken = new List<int>();
        for (int i = 0; i < candidates.Count; i++)
        {
            var g = groups[Find(i)];
            if (g.hugged >= g.all * HugShare) taken.Add(candidates[i]);
        }
        var isTaken = new bool[things.Count];
        foreach (int i in taken) isTaken[i] = true;
        for (bool grew = true; grew;)
        {
            grew = false;
            for (int i = 0; i < things.Count; i++)
            {
                if (isTaken[i] || from[i] <= 0f) continue;
                foreach (int j in taken)
                    if (Apart(things[i].points, things[j].points) < gap)
                    {
                        isTaken[i] = true;
                        taken.Add(i);
                        grew = true;
                        break;
                    }
            }
        }
        float apart = wall.style.Inner + wall.style.clear + OutsideRoom(wall.style) + CutSlack;
        var roads = new List<(Vector2 at, float reach)>();
        foreach (var s in plan.streets)
            if (!s.island && s.kind != CityStreetKind.Bridge)
                foreach (var p in CityWalls.Along(s.way, CityWalls.Step))
                    if (grid.FromMain(p) <= BeyondReach) roads.Add((p, s.way.halfWidth + CityWalls.StreetPad + apart));
        for (bool back = true; back;)
        {
            back = false;
            for (int i = 0; i < things.Count; i++)
            {
                if (!isTaken[i]) continue;
                foreach (var (at, reach) in roads)
                {
                    if ((things[i].points[0] - at).sqrMagnitude > 10000f) continue;
                    foreach (var p in things[i].points)
                        if ((p - at).sqrMagnitude < reach * reach)
                        {
                            isTaken[i] = false;
                            break;
                        }
                    if (!isTaken[i]) break;
                }
                if (!isTaken[i])
                {
                    back = true;
                    continue;
                }
                for (int j = 0; j < things.Count; j++)
                    if (!isTaken[j] && (things[i].points[0] - things[j].points[0]).sqrMagnitude < 10000f && Apart(things[i].points, things[j].points) < apart)
                    {
                        isTaken[i] = false;
                        back = true;
                        break;
                    }
            }
        }
        for (int i = 0; i < things.Count; i++)
            if (isTaken[i]) beyond.Add(things[i].thing);
        return beyond;
    }

    public static int Suburbs(CityWall wall, CityPlan plan)
    {
        if (!wall.Stands) return 0;
        var lying = new List<CityPlot>();
        foreach (var q in plan.plots)
            if (!wall.outside.Contains(q) && !wall.Inside(q.at) && !NearTheLine(wall, q)) lying.Add(q);
        var group = new int[lying.Count];
        for (int i = 0; i < group.Length; i++) group[i] = i;
        int Root(int i) => group[i] == i ? i : group[i] = Root(group[i]);
        for (int i = 0; i < lying.Count; i++)
            for (int j = i + 1; j < lying.Count; j++)
                if ((lying[i].at - lying[j].at).magnitude <= CityWallGrid.Close) group[Root(i)] = Root(j);
        var homes = new Dictionary<int, int>();
        for (int i = 0; i < lying.Count; i++)
            if (lying[i].type.role == BuildingRole.House || lying[i].type.role == BuildingRole.PoorHouse)
                homes[Root(i)] = (homes.TryGetValue(Root(i), out int n) ? n : 0) + 1;
        var kept = new List<CityPlot>();
        for (int i = 0; i < lying.Count; i++)
            if (homes.TryGetValue(Root(i), out int n) && n >= SuburbHomes) kept.Add(lying[i]);
        foreach (var q in kept) wall.outside.Add(q);
        foreach (var a in plan.areas)
            if (!wall.outsideAreas.Contains(a) && !wall.Inside(a.at) && kept.Exists(q => (q.at - a.at).magnitude <= CityWallGrid.Close + Mathf.Max(a.width, a.depth))) wall.outsideAreas.Add(a);
        return kept.Count;
    }

    static bool NearTheLine(CityWall wall, CityPlot plot) => wall.Nearest(plot.at) <= Mathf.Max(plot.width, plot.depth) + wall.style.Inner + wall.style.clear + BeyondReach;

    public static bool Crowds(CityWall wall, CityPlot plot)
    {
        if (!wall.Stands || wall.outside.Contains(plot)) return false;
        if (!wall.Inside(plot.at)) return true;
        float room = wall.style.Inner + wall.style.clear - CrowdSlack, reach = Mathf.Max(plot.width, plot.depth) + room + 2f;
        foreach (var run in wall.runs)
            foreach (var (a, b) in run.Segments())
            {
                float length = (b - a).magnitude;
                int steps = Mathf.Max(1, Mathf.CeilToInt(length / CrowdStep));
                for (int k = 0; k <= steps; k++)
                {
                    var p = Vector2.Lerp(a, b, k / (float)steps);
                    if ((p - plot.at).magnitude <= reach && FromPlot(plot, p) < room) return true;
                }
            }
        return false;
    }

    public static float FromPlot(CityPlot plot, Vector2 p)
    {
        var f = plot.front.sqrMagnitude > 1e-6f ? plot.front.normalized : Vector2.up;
        var side = new Vector2(f.y, -f.x);
        var d = p - plot.at;
        float x = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, side)) - plot.width * 0.5f), y = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, f)) - plot.depth * 0.5f);
        return Mathf.Sqrt(x * x + y * y);
    }

    internal static IEnumerable<Vector2> AreaPoints(CityArea a)
    {
        if (a.radius > 0f)
        {
            for (int k = 0; k < 36; k++) yield return a.at + IslandShape.Compass(k * 10f) * a.radius;
            yield break;
        }
        var front = a.front.sqrMagnitude > 1e-6f ? a.front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        int nx = Mathf.Max(1, Mathf.CeilToInt(a.width / CityWalls.Step)), ny = Mathf.Max(1, Mathf.CeilToInt(a.depth / CityWalls.Step));
        for (int j = 0; j <= ny; j++)
            for (int i = 0; i <= nx; i++) yield return a.at + side * (a.width * (i / (float)nx - 0.5f)) + front * (a.depth * (j / (float)ny - 0.5f));
    }
}
