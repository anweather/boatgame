using System.Collections.Generic;
using UnityEngine;

// The ladders of whatever village stands drawn just now, in the world's place, as SeatsLaid keeps its seats: who draws a village lays its own as it is stood up and takes them away with it, and a sailor on foot asks which are near (LadderWalk climbs them). A great city's are asked of TownWalk.
public static class LaddersLaid
{
    public const float Within = 6f;

    static readonly List<(object by, ClimbLine line)> all = new();
    static readonly List<ClimbLine> near = new();

    public static void Lay(object by, IReadOnlyList<ClimbLine> ladders)
    {
        Take(by);
        foreach (var l in ladders) all.Add((by, l));
    }

    public static void Take(object by) => all.RemoveAll(l => l.by == by);

    public static IReadOnlyList<ClimbLine> Near(Vector3 at)
    {
        near.Clear();
        foreach (var (_, l) in all)
            if (Beside(l.foot, at) || Beside(l.head, at)) near.Add(l);
        return near;
    }

    static bool Beside(Vector3 end, Vector3 at) => (end - at).sqrMagnitude < Within * Within;
}
