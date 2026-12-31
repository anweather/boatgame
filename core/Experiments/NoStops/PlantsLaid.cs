// What the thread that draws works out of an island's plants when all of them change at once, and of the loose things underfoot when a new round is in (brief 638): dotnet run -c Release --project core/Experiments/NoStops -- plants
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class PlantsLaid
{
    static double Least(Action work)
    {
        const string Name = "a part of the plants";
        double Spent() => Cost.SpentSince(Array.Empty<long>(), name => name == Name);
        double least = double.MaxValue, first = 0.0;
        for (int k = 0; k < 7; k++)
        {
            double before = Spent();
            using (Cost.Of(Name)) work();
            double took = Spent() - before;
            if (k == 0) first = took;
            least = Math.Min(least, took);
        }
        firstTook = first;
        return least;
    }

    static double firstTook;

    static void Say(string what, double ms, string more = "") => Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "  {0,-44} {1,6:0.00} ms, the first time {2,6:0.00}  {3}", what, ms, firstTook, more));

    static void Places(string what, List<List<Matrix4x4>> kinds)
    {
        int count = kinds.Sum(k => k.Count);
        if (count == 0) return;
        var into = kinds.ConvertAll(_ => new List<Matrix4x4>());
        Say(what + " gathered, all going over", Least(() =>
        {
            for (int k = 0; k < kinds.Count; k++)
            {
                into[k].Clear();
                TreeLevels.Add(into[k], kinds[k], TreeLevels.Form.Whole, 0.6f, 0.4f);
                TreeLevels.Add(into[k], kinds[k], TreeLevels.Form.Plain, 0.6f, 0.4f);
            }
        }), $"{count} plants");
        Say(what + " looked through and boxed", Least(() =>
        {
            foreach (var places in into)
            {
                TreeLevels.AnyFades(places);
                PlantBox.Round(places, Vector3.up, Vector3.one);
            }
        }), $"{into.Sum(p => p.Count) * 64 / 1024} KB sent, {HandedOver.Ms(into.Sum(p => p.Count) * 64L):0.00} ms");
    }

    public static int Say()
    {
        const int seed = 1;
        Each(seed);
        return 0;
    }

    static void Each(int seed)
    {
        foreach (var plan in new[] { IslandPlan.Wreck(seed), IslandPlan.Home(seed), IslandPlan.Forest(seed) })
        {
            var island = new RaisedIsland(plan, seed);
            foreach (var s in RaisingStep.ByMake) s.Make(island);
            Console.WriteLine($"{plan.kind}, half {plan.half:0} m");
            var g = island.Of<PlantsStep.Made>();
            if (g.flora != null) Places("the flora", g.flora.GroupBy(f => (f.kind, f.shape)).Select(k => k.Select(f => f.Stood(f.at)).ToList()).ToList());
            var beach = new List<List<Matrix4x4>>();
            if (g.beach != null) beach.AddRange(g.beach.GroupBy(p => p.kind).Select(k => k.Select(p => Matrix4x4.TRS(p.at, Quaternion.Euler(0f, p.turn, 0f), p.size)).ToList()));
            if (g.inland != null) beach.AddRange(g.inland.GroupBy(p => p.kind).Select(k => k.Select(p => Matrix4x4.TRS(p.at, Quaternion.Euler(0f, p.turn, 0f), p.size)).ToList()));
            Places("the beach's and the inland plants", beach);
            var bits = island.Of<UnderfootStep.Made>().bits;
            if (bits == null) continue;
            ForestShapes.Shape most = null;
            for (int k = 0; k < 60; k++)
            {
                var at = new Vector2(Mathf.Sin(k * 2.4f), Mathf.Cos(k * 2.4f)) * plan.half * Mathf.Sqrt((k + 0.5f) / 60f) * 0.8f;
                var round = bits.Round(at);
                if (most == null || round.verts.Count > most.verts.Count) most = round;
            }
            Say("what lies underfoot, its lists turned", Least(() =>
            {
                most.colors.ConvertAll(c => new Color(c.r, c.g, c.b, 0f));
                most.Second();
            }), $"{most.verts.Count} corners, {most.verts.Count * 72 / 1024} KB");
        }
    }
}
