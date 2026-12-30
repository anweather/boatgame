// The brooks of ordinary islands for the ashore bench (#1819): `brooks <seed> <key> ... -gravel-streams` says of each island what brooks its streams became, how long, how wide, how high they begin, how far cut, how many paths cross, and what laying them takes; `brooks <seed> near<how many> ...` of the islands nearest home; `brooks-wait <seed> <key> ...` what they add to an island's making, step by step.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class BrooksSeen
{
    public static int Say(int seed, string[] keys)
    {
        IslandPlantsSwitch.On = true;
        var source = MadeIslands.Use();
        source.brooked = false;
        var all = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).OrderBy(p => (p.centre - World.HomeCentre).magnitude).ToList();
        var asked = keys.Length > 0 && keys[0].StartsWith("near") ? all.Take(int.Parse(keys[0][4..])) : all.Where(p => keys.Contains(p.key.ToString()));
        foreach (var p in asked)
        {
            source.Only = p.key;
            var into = new List<IslandPlan>();
            source.In(seed, p.i, p.j, into);
            if (into.Count == 0 || HomesLand.Under(into[0].made) is not { } maker || maker.shape.rivers.Count == 0) continue;
            var plan = into[0];
            var clock = System.Diagnostics.Stopwatch.StartNew();
            int n = plan.GridPoints(out float step);
            var made = IslandBrooks.Of(maker.shape, plan.made, maker, n, step, plan.half, plan.planted, plan.bare);
            double laid = clock.Elapsed.TotalMilliseconds;
            var runs = StreamRuns.On(maker.shape.rivers);
            Console.WriteLine($"{seed}\t{p.key}\t{p.recipe.biome.id}\t{p.recipe.radius:0} m\tstreams {runs.first.Length}, {runs.Many * 2} m\tbrooks {made?.land.brooks.Count ?? 0}, {made?.land.brooks.Sum(b => b.Length) ?? 0:0} m\tlaid in {laid:0} ms (points {step:0.0} m)");
            if (Environment.GetEnvironmentVariable("BENCH_BROOKS_WHY") == "1") Why(plan, runs, n, step);
            if (made is not { land.brooks.Count: > 0 }) continue;
            clock.Restart();
            var drawn = new BrookMade(made.land, new Color(0.5f, 0.5f, 0.5f), new Color(0.3f, 0.4f, 0.2f), BrookGrowth.CladOf(p.recipe.biome.id));
            Console.WriteLine($"   made in {clock.Elapsed.TotalMilliseconds:0} ms: {drawn.things.stones.Count} stones, {drawn.things.planks.Count / 2} planks, {drawn.grown.Count} plants, {drawn.stretches.Sum(s => (long)s.near.tris.Count) / 3000}k triangles near, {drawn.stretches.Sum(s => (long)s.far.tris.Count) / 3000}k far, water {drawn.water.Sum(w => (long)w.tris.Count) / 3000}k");
            for (int b = 0; b < made.land.brooks.Count; b++)
            {
                var s = made.land.brooks[b].steps;
                Console.WriteLine($"   k{b}: {made.land.brooks[b].Length:0} m from {s[0].level:0.0} to {s[^1].level:0.0} m high, {2f * s.Min(o => o.half):0.0} to {2f * s.Max(o => o.half):0.0} m wide, {s.Count(o => o.drop > 0.05f)} falls to {s.Max(o => o.drop):0.00} m, cut {s.Average(o => made.land.before(o.at) - o.level):0.00} (most {s.Max(o => made.land.before(o.at) - o.level):0.00}), begins at {s[0].at.x:0},{s[0].at.y:0}, crossed at {string.Join(" ", Enumerable.Range(1, s.Length - 1).Where(k => s[k].crossed && !s[k - 1].crossed).Select(k => $"{k * Brook.Every:0}"))}");
            }
        }
        return 0;
    }

    public static int Wait(int seed, string[] keys)
    {
        UnderfootLook.On = CutLeaves.On = IslandPlantsSwitch.On = true;
        foreach (int key in keys.Select(int.Parse))
            foreach (bool brooks in new[] { false, true, false, true })
            {
                IslandWorld.Use(new IslandWorld());
                var source = MadeIslands.Use();
                (source.Only, source.brooked) = (key, brooks);
                var placed = source.PlacedIn(seed).First(p => p.key == key);
                source.SettledOf(seed, placed);
                GC.Collect();
                var clock = System.Diagnostics.Stopwatch.StartNew();
                var into = new List<IslandPlan>();
                source.In(seed, placed.i, placed.j, into);
                double planned = clock.Elapsed.TotalSeconds;
                var island = new RaisedIsland(into[0], seed);
                var steps = new List<(string name, double seconds)>();
                foreach (var step in RaisingStep.ByMake)
                {
                    double from = clock.Elapsed.TotalSeconds;
                    step.Make(island);
                    steps.Add((step.GetType().Name, clock.Elapsed.TotalSeconds - from));
                }
                Console.WriteLine(FormattableString.Invariant($"{seed} {key} {(brooks ? "with brooks" : "without")}: {clock.Elapsed.TotalSeconds:0.00} s, {planned:0.00} planned; {string.Join(", ", steps.OrderByDescending(s => s.seconds).Take(6).Select(s => $"{s.name} {s.seconds:0.00}"))}; ground {island.Of<GroundStep.Made>().skin?.tris.Length / 3 ?? 0} fine triangles"));
            }
        return 0;
    }

    static void Why(IslandPlan plan, StreamRuns runs, int n, float step)
    {
        float Height(Vector2 p) => plan.made.Shape(p, out _, out _, out _);
        var flow = new BrookFlow(Enumerable.Range(0, n * n).Select(k => Height(new Vector2(k % n, k / n) * step - Vector2.one * plan.half)).ToArray(), n, step, plan.half);
        for (int k = 0; k < runs.Many; k += 5)
        {
            var at = new Vector2(runs.x[k], runs.z[k]);
            var near = Enumerable.Range(0, n * n).Where(o => (flow.At(o) - at).magnitude < BrookLines.Aside).OrderByDescending(o => flow.area[o]).FirstOrDefault();
            Console.WriteLine($"      {(runs.first.Contains(k) ? "*" : " ")}{k * 2,5} m at {at.x:0},{at.y:0}: ground {Height(at):0.0}, bed {runs.bed[k]:0.0}, half {runs.half[k]:0.0}; most water near by {flow.area[near]:0} m2, {(flow.At(near) - at).magnitude:0} m off, {flow.high[near]:0.0} high, a hollow {flow.filled[near] - flow.high[near]:0.0} deep");
        }
        var hints = new List<List<Vector2>>();
        for (int s = 0; s < runs.first.Length; s++) hints.Add(Enumerable.Range(runs.first[s], (s + 1 < runs.first.Length ? runs.first[s + 1] : runs.Many) - runs.first[s]).Select(k => new Vector2(runs.x[k], runs.z[k])).ToList());
        foreach (var line in BrookLines.Along(hints, flow, Height))
            Console.WriteLine($"      a line of {line.Count} m from {line[0].at.x:0},{line[0].at.y:0} to {line[^1].at.x:0},{line[^1].at.y:0}, {line[0].area:0} to {line[^1].area:0} m2: ground {string.Join(" ", line.Where((_, k) => k % 6 == 0).Select(d => $"{Height(d.at):0.0}"))}");
    }
}
