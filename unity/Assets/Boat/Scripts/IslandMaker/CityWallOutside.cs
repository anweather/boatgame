using System.Collections.Generic;
using UnityEngine;

// What stands outside a city's wall and close to it (C52, C56): the points and the room of a plot, a square or a green; one the line crosses or crowds; what a road taken in brings back with it; and the homes that make a suburb outside.
public static class CityWallOutside
{
    public const float CrowdStep = 0.5f, CrowdSlack = 0.5f;
    public const float LoopTakeClose = 30f;
    public const int SuburbHomes = 4;
    public const float OutsideClear = 1f;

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
                if (!beyond.Contains(thing) || !points.Exists(p => near.Exists(q => (p - q).sqrMagnitude < LoopTakeClose * LoopTakeClose))) continue;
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

    public static int Suburbs(CityWall wall, CityPlan plan)
    {
        if (!wall.Stands) return 0;
        var lying = new List<CityPlot>();
        foreach (var q in plan.plots)
            if (!wall.outside.Contains(q) && !wall.Inside(q.at) && !NearTheLine(wall, q)) lying.Add(q);
        var groups = new JoinedGroups(lying.Count);
        for (int i = 0; i < lying.Count; i++)
            for (int j = i + 1; j < lying.Count; j++)
                if ((lying[i].at - lying[j].at).magnitude <= CityWallGrid.Close) groups.Join(i, j);
        var homes = new Dictionary<int, int>();
        for (int i = 0; i < lying.Count; i++)
            if (lying[i].type.role == BuildingRole.House || lying[i].type.role == BuildingRole.PoorHouse)
                homes[groups.Of(i)] = (homes.TryGetValue(groups.Of(i), out int n) ? n : 0) + 1;
        var kept = new List<CityPlot>();
        for (int i = 0; i < lying.Count; i++)
            if (homes.TryGetValue(groups.Of(i), out int n) && n >= SuburbHomes) kept.Add(lying[i]);
        foreach (var q in kept) wall.outside.Add(q);
        foreach (var a in plan.areas)
            if (!wall.outsideAreas.Contains(a) && !wall.Inside(a.at) && kept.Exists(q => (q.at - a.at).magnitude <= CityWallGrid.Close + Mathf.Max(a.width, a.depth))) wall.outsideAreas.Add(a);
        return kept.Count;
    }

    static bool NearTheLine(CityWall wall, CityPlot plot) => wall.Nearest(plot.at) <= Mathf.Max(plot.width, plot.depth) + wall.style.Inner + wall.style.clear + CityWallBeyond.BeyondReach;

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
