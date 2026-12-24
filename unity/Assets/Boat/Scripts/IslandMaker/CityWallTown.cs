using System.Collections.Generic;
using UnityEngine;

// What a city's wall goes round (C52): every plot, square and green inside it and the streets among them, each with the room the wall keeps from it; what lies beyond, kept outside; and the loose ends of streets, of which a short one that ends outside (a stub) is taken in and one that leads away is left to a gate.
internal sealed class CityWallTown
{
    public const float AmongHouses = 14f, LeaveReach = 30f;
    const float Step = CityWalls.Step, LooseCell = Step * 2f;

    public readonly List<WallPoint> built = new(), away = new();
    readonly WallStyle style;
    readonly List<(CityStreet street, Vector2 at, bool end)> loose = new();
    readonly Dictionary<long, List<Vector2>> houses = new(), far = new();

    public CityWallTown(CityPlan plan, WallStyle style, HashSet<object> beyond, System.Func<Vector2, bool> outer)
    {
        this.style = style;
        foreach (var (thing, points) in CityWallOutside.Things(plan))
        {
            bool outside = beyond != null && beyond.Contains(thing);
            foreach (var p in points)
            {
                (outside ? away : built).Add(new WallPoint(p, outside ? CityWallOutside.OutsideRoom(style) : style.Inner + style.clear));
                Mark(outside ? far : houses, p);
            }
        }
        foreach (var s in plan.streets)
        {
            var along = new List<Vector2>(CityWalls.Along(s.way, Step));
            for (int k = 0; k < along.Count; k++)
            {
                var p = along[k];
                bool town = !s.island && (outer == null || !outer(p)) && (s.rank != RoadRank.Major || (p - plan.market).magnitude <= plan.radius);
                if (!Among(far, p) && (town || Among(houses, p))) built.Add(new WallPoint(p, s.way.halfWidth + style.Inner + CityWalls.StreetPad));
                else loose.Add((s, p, k == 0 || k == along.Count - 1));
            }
        }
    }

    public CityWallGrid Grid(out int stubs)
    {
        var grid = new CityWallGrid(built, loose, CityWallGrid.Close + 40f);
        float room = style.Inner + style.clear, awayRoom = CityWallOutside.OutsideRoom(style) + Step;
        grid.Fill(built, away, room, awayRoom);
        built.AddRange(Stubs(grid, out stubs));
        grid.Fill(built, away, room, awayRoom);
        return grid;
    }

    List<WallPoint> Stubs(CityWallGrid grid, out int enclosed)
    {
        var outside = new List<(CityStreet street, Vector2 at, bool end)>();
        var kept = new List<WallPoint>();
        foreach (var l in loose)
            if (grid.Inside(l.at)) kept.Add(new WallPoint(l.at, l.street.way.halfWidth + CityWalls.StreetPad));
            else outside.Add(l);
        var part = Parts(outside);
        var leaves = new Dictionary<int, bool>();
        for (int i = 0; i < outside.Count; i++)
        {
            bool leads = outside[i].end && grid.FromBuilt(outside[i].at) > LeaveReach || Among(far, outside[i].at);
            leaves[part[i]] = leaves.TryGetValue(part[i], out bool l) && l || leads;
        }
        enclosed = 0;
        foreach (var kv in leaves)
            if (!kv.Value) enclosed++;
        for (int i = 0; i < outside.Count; i++)
            if (!leaves[part[i]]) kept.Add(new WallPoint(outside[i].at, outside[i].street.way.halfWidth + CityWalls.StreetPad));
        return kept;
    }

    static int[] Parts(List<(CityStreet street, Vector2 at, bool end)> points)
    {
        var groups = new JoinedGroups(points.Count);
        var cells = new Dictionary<long, List<int>>();
        for (int i = 0; i < points.Count; i++)
        {
            long key = CityWallPoints.Key(points[i].at, LooseCell);
            if (!cells.TryGetValue(key, out var l)) cells[key] = l = new List<int>();
            l.Add(i);
        }
        for (int i = 0; i < points.Count; i++)
            foreach (var l in CityWallPoints.Round(cells, points[i].at, LooseCell, 1))
                foreach (int j in l)
                    if ((points[j].at - points[i].at).sqrMagnitude <= Step * Step * 1.6f) groups.Join(i, j);
        var part = new int[points.Count];
        for (int i = 0; i < part.Length; i++) part[i] = groups.Of(i);
        return part;
    }

    static void Mark(Dictionary<long, List<Vector2>> into, Vector2 p)
    {
        long key = CityWallPoints.Key(p, CityWallPoints.Cell);
        if (!into.TryGetValue(key, out var l)) into[key] = l = new List<Vector2>();
        l.Add(p);
    }

    static bool Among(Dictionary<long, List<Vector2>> houses, Vector2 p)
    {
        foreach (var l in CityWallPoints.Round(houses, p, CityWallPoints.Cell, Mathf.CeilToInt(AmongHouses / CityWallPoints.Cell)))
            foreach (var q in l)
                if ((q - p).sqrMagnitude < AmongHouses * AmongHouses) return true;
        return false;
    }
}
