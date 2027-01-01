// Whether the ledges laid out of an island's craters (brief 708, BrokenCliffs.WaysOut) can be walked from foot to rim by themselves: only what lies within a few metres of the ledge is there to stand on, and only easy steps are taken, so a wall one could scramble up by leap after leap does not count.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class LaidWays
{
    const float Beside = 3.5f, EasyJumps = 1f, Cell = 0.25f, Foot = 1.6f;

    public static bool Walked(HeldPlaces.Asked island, List<Vector3> way)
    {
        var near = new HashSet<(int, int)>();
        int round = Mathf.CeilToInt(Beside);
        foreach (var p in way)
            for (int j = -round; j <= round; j++)
                for (int i = -round; i <= round; i++)
                    if (i * i + j * j <= Beside * Beside) near.Add((Mathf.RoundToInt(p.x) + i, Mathf.RoundToInt(p.z) + j));
        bool Near(float x, float z) => near.Contains((Mathf.RoundToInt(x), Mathf.RoundToInt(z)));
        var tube = new HeldPlaces.Asked { name = "way", cell = Cell, jumps = EasyJumps, edgeIsFree = false, water = island.water, town = island.town, ground = (x, z) => Near(x, z) ? island.ground(x, z) : float.NaN };
        tube.lo = new Vector2(way.Min(p => p.x), way.Min(p => p.z)) - Vector2.one * (Beside + 1f);
        tube.hi = new Vector2(way.Max(p => p.x), way.Max(p => p.z)) + Vector2.one * (Beside + 1f);
        foreach (var s in island.solids)
        {
            var part = new HeldPlaces.Solid(s.name);
            for (int t = 0; t + 2 < s.triangles.Count; t += 3)
                if (Near(s.triangles[t].x, s.triangles[t].z) || Near(s.triangles[t + 1].x, s.triangles[t + 1].z) || Near(s.triangles[t + 2].x, s.triangles[t + 2].z)) part.Face(s.triangles[t], s.triangles[t + 1], s.triangles[t + 2]);
            if (part.triangles.Count > 0) tube.solids.Add(part);
        }
        tube.from.Add(way[0]);
        tube.comesAnywhere = true;
        return new HeldPlaces(tube).LeftNear(way[way.Count - 1], Foot);
    }
}
