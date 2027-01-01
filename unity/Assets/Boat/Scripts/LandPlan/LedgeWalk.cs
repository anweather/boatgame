// A ledge laid out of a crater (CraterWay, brief 716) walked by itself: only what lies within a few metres of it is there to stand on, and only easy steps are taken, so a wall one could scramble up by leap after leap does not count. BrokenCliffs keeps no ledge that cannot be walked so, and the check LaidWays asks the island as it stands the same.
using System.Collections.Generic;
using UnityEngine;

public static class LedgeWalk
{
    public const float Beside = 3.5f, EasyJumps = 1f, Cell = 0.25f, Foot = 1.6f;

    public static WalkedColumns.Asked Tube(WalkedColumns.Asked island, List<Vector3> way)
    {
        var near = new HashSet<(int, int)>();
        int round = Mathf.CeilToInt(Beside), across = 2 * round + 1;
        Vector2 lo = Vector2.one * float.MaxValue, hi = -lo;
        foreach (var p in way)
        {
            (lo, hi) = (Vector2.Min(lo, new Vector2(p.x, p.z)), Vector2.Max(hi, new Vector2(p.x, p.z)));
            for (int c = 0; c < across * across; c++)
                if (new Vector2(c % across - round, c / across - round) is var off && off.sqrMagnitude <= Beside * Beside) near.Add((Mathf.RoundToInt(p.x + off.x), Mathf.RoundToInt(p.z + off.y)));
        }
        bool Near(Vector3 p) => near.Contains((Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.z)));
        var tube = new WalkedColumns.Asked { name = "way", cell = Cell, jumps = EasyJumps, edgeIsFree = false, comesAnywhere = true, water = island.water, town = island.town, ground = (x, z) => Near(new Vector3(x, 0f, z)) ? island.ground(x, z) : float.NaN };
        (tube.lo, tube.hi) = (lo - Vector2.one * (Beside + 1f), hi + Vector2.one * (Beside + 1f));
        foreach (var s in island.solids)
        {
            var part = new WalkedColumns.Solid(s.name);
            for (int t = 0; t + 2 < s.triangles.Count; t += 3)
                if (Near(s.triangles[t]) || Near(s.triangles[t + 1]) || Near(s.triangles[t + 2])) part.Face(s.triangles[t], s.triangles[t + 1], s.triangles[t + 2]);
            if (part.triangles.Count > 0) tube.solids.Add(part);
        }
        tube.from.Add(way[0]);
        return tube;
    }

    public static bool Walked(WalkedColumns.Asked island, List<Vector3> way) => new WalkedColumns(Tube(island, way)).LeftNear(way[way.Count - 1], Foot);
}
