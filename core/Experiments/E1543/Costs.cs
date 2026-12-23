// What the grown ridges cost an island on one thread (#1543): the largest wearing islands of the first seeds and the middling ones, the ridges' growing alone and the fitting with and without them.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Costs
{
    public static void Run(int seeds)
    {
        WornIslands.On = true;
        var all = new List<IslandRecipe>();
        for (int seed = 1; seed <= seeds; seed++) all.AddRange(IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).Select(p => p.recipe).Where(WornIslands.Wears));
        all = all.OrderByDescending(r => r.OwnLandReach).ToList();
        var picked = all.Take(6).Concat(all.Skip(all.Count / 4).Take(2)).Concat(all.Skip(all.Count / 2).Take(3)).Concat(all.Skip(all.Count * 3 / 4).Take(2)).ToList();
        new WornIslands(new IslandShape(picked[^1], false));
        double Ms(Action a) => Relief.Millis(a, 1);
        foreach (var r in picked)
        {
            WornIslands w = null;
            double grow = Ms(() => w = new WornIslands(new IslandShape(r, false)));
            double off = Ms(() => IslandCheck.Fit(new IslandShape(r, false))), on = Ms(() => IslandCheck.Fit(new IslandShape(r)));
            bool small = r.OwnLandReach < 700f;
            double Settling(bool wears) => Ms(() => IslandMaker.Settle(new IslandShape(r, wears), SiteGrant.None));
            if (small) Console.WriteLine($"  settled in {Settling(false):0} ms off, {Settling(true):0} ms on");
            Console.WriteLine($"{r.Line()}: {w.across} across of {w.cell:0.0} m, grown in {grow:0} ms, rained on in {Ms(() => { var plain = new IslandShape(r, false); new RainTrial(plain, plain.Natural); }):0} ms; checked in {off:0} ms off, {on:0} ms on");
        }
    }
}
