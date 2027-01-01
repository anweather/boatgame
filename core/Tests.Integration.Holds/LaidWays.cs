// Whether the ledges laid out of an island's craters (brief 708, BrokenCliffs.WaysOut) can be walked from foot to rim by themselves (LedgeWalk), asked of everything solid on the island as the game stands one on it, and how far one comes on each.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class LaidWays
{
    const int Every = 4;

    public static bool Walked(HeldPlaces.Asked island, List<Vector3> way) => LedgeWalk.Walked(island, way);

    public static string Reached(HeldPlaces.Asked island, List<Vector3> way)
    {
        var along = new HeldPlaces(LedgeWalk.Tube(island, way));
        return string.Join(" ", way.Where((_, k) => k % Every == 0).Reverse().Select(p => $"({p.x:0},{p.y:0.0},{p.z:0}){(along.LeftNear(p, LedgeWalk.Foot) ? "+" : "-")}{(along.ComeTo(p) ? "" : "?")}"));
    }
}
