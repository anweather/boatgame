// The prints of an island as it stands for one player, a line a part (#1832): all its raising steps made, the rock looked at again, and every kind of solid thing one may stand on or walk into. Made with as many threads as are asked for (`noplaceholds print <threads> <world>/<key> ...`), so two runs with other numbers of threads are two players' machines, and the first line they differ in names what is not placed alike.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public static class IslandPrints
{
    static string Of(object made)
    {
        var sum = new PrintSum();
        sum.Part("", made);
        return sum.Said;
    }

    static IEnumerable<(string name, object made)> Made(RaisedIsland island)
    {
        yield return ("the plan", island.plan);
        yield return ("planted", island.plan.planted);
        yield return ("heights", island.heights);
        yield return ("corners", (island.verts, island.normals, island.colors));
        yield return ("looks", (island.looks, island.overs));
        yield return ("standing", island.standing);
        yield return ("shade", island.shade);
        var state = (Dictionary<Type, object>)typeof(RaisedIsland).GetField("state", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(island);
        foreach (var (type, made) in state.OrderBy(s => s.Key.FullName, StringComparer.Ordinal)) yield return (type.FullName, made);
    }

    public static List<string> Of(string place, int threads)
    {
        int were = LowWork.Threads.AtWork;
        var before = IslandWorld.Use(PlayedStart.Tell(new IslandWorld()));
        LowWork.Threads.AtWork = Math.Min(threads - 1, LowWork.Threads.Count);
        try { return Lines(place).ToList(); }
        finally
        {
            LowWork.Threads.AtWork = were;
            IslandWorld.Use(before);
        }
    }

    static IEnumerable<string> Lines(string place)
    {
        var w = place.Split('/');
        int world = int.Parse(w[0]);
        var island = HeldIsland.Raised(HeldAsked.Plan(world, w[1]), world, false);
        foreach (var (name, made) in Made(island)) yield return $"{place} {name}: {Of(made)}";
        (island.Of<BrokenCliffsStep.Made>().rock as ILooksAgain)?.LookAgain();
        MadeWhole.Fill(island);
        foreach (var kind in HeldIsland.Asked(island, place, HeldAsked.Fine).solids.GroupBy(s => s.name).OrderBy(g => g.Key, StringComparer.Ordinal))
            yield return $"{place} stood on, {kind.Key}: {kind.Count()} pieces {Of(kind.SelectMany(s => s.triangles).ToList())}";
    }
}
