// Which of the worn valleys have running water (#1770, #1756): `watered <from> <to> [rivers|none]` makes every worn island of those worlds as the game does with both switches, and says of each valley how much of it a river or a brook runs in, and of each lake whether water comes in and goes out over its lip.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Watered
{
    const float Beside = 26f, ByALake = 14f;

    public static List<List<Vector2>> Water(IMadeGround made, out RiverLand rivers, out BrookLand brooks)
    {
        var all = new List<List<Vector2>>();
        (rivers, brooks) = (null, null);
        if (made is BrookGround b)
        {
            brooks = b.land;
            foreach (var one in b.land.brooks) all.Add(one.steps.Select(s => s.at).ToList());
            made = b.before;
        }
        if (made is RiverGround r)
        {
            rivers = r.land;
            foreach (var one in r.land.courses) all.Add(one.steps.Select(s => s.at).ToList());
        }
        return all;
    }

    public static void Said(int from, int to, bool great, int[] only)
    {
        var whys = new System.Collections.Concurrent.ConcurrentDictionary<string, int>();
        IslandWorld.Current.OldLand = true;
        IslandWorld.Current.RiversToFollow = true;
        int valleys = 0, wet = 0, lakes = 0, fed = 0, spills = 0, islands = 0;
        float length = 0f, run = 0f;
        for (int w = from; w <= to; w++)
        {
            int world = w;
            Parallel.ForEach(MadeIslands.Use().PlacedIn(w).Where(p => p.recipe.aged && (p.recipe.form == Landform.Valleys) == great && (only.Length == 0 || only.Contains(p.key))).ToList(), new ParallelOptions { MaxDegreeOfParallelism = 4 }, p =>
            {
                var source = MadeIslands.Use(new IslandWorld { OldLand = true, RiversToFollow = true });
                (source.rivered, source.brooked, source.Only) = (true, true, p.key);
                var into = new List<IslandPlan>();
                source.In(world, p.i, p.j, into);
                if (into.Count == 0 || HomesLand.Under(into[0].made) is not { } ground || ground.shape.Old is not { } old) return;
                var water = Water(into[0].made, out var rivers, out var brooks);
                bool Near(Vector2 q, float r) => water.Exists(l => l.Exists(s => (s - q).sqrMagnitude < r * r));
                var said = new List<string>();
                int full = 0;
                float mine = 0f, runs = 0f;
                foreach (var line in old.streams)
                {
                    int on = line.Count(q => Near(new Vector2(q.x, q.y), Beside) || ground.shape.LakeOn(new Vector2(q.x, q.y)) != null);
                    float share = on / (float)line.Count, far = 0f;
                    for (int k = 1; k < line.Count; k++) far += ((Vector2)line[k] - (Vector2)line[k - 1]).magnitude;
                    if (share > 0.6f) full++;
                    mine += far;
                    runs += far * share;
                    said.Add($"{far:0}m:{share:0.00}");
                }
                var held = ground.shape.Water?.lakes ?? new List<HillLake>();
                int ins = 0, outs = 0;
                foreach (var l in held)
                {
                    bool comes = water.Exists(q => l.Within(q[^1], ByALake) || q.Exists(s => l.Within(s, 1f)) && !l.Within(q[0], ByALake)), goes = water.Exists(q => l.Within(q[0], ByALake) || q.Exists(s => l.Within(s, 1f)) && !l.Within(q[^1], ByALake));
                    if (!comes) whys.AddOrUpdate("unfed, " + (old.inlets.Exists(i => l.Within(new Vector2(i[^1].x, i[^1].y), ByALake)) ? ground.shape.rivers.Exists(r => l.Within(r.plan.river[^1].at, ByALake)) ? "asked and not laid" : "an inlet not asked" : old.lakes.Count > 0 ? "no inlet found" : "no lake of the wearing's"), 1, (_, n) => n + 1);
                    if (!comes && Environment.GetEnvironmentVariable("WHY") != null && ground.shape.rivers.Find(r => l.Within(r.plan.river[^1].at, ByALake)) is { } r0)
                    {
                        var rr = r0.plan.river;
                        float len = 0f;
                        for (int k = 1; k < rr.Count; k++) len += (rr[k].at - rr[k - 1].at).magnitude;
                        var flow = IslandBrooks.FlowOf(ground, into[0].GridPoints(out float st), st, into[0].half);
                        int Node(Vector2 q) => Mathf.RoundToInt((q.y + flow.half) / flow.step) * flow.n + Mathf.RoundToInt((q.x + flow.half) / flow.step);
                        float near = water.Count == 0 ? 999f : water.Min(q => rr.Min(o => q.Min(z => (z - o.at).magnitude)));
                        lock (whys) Console.WriteLine($"  UNFED {p.key} {p.recipe.biome.id} lake {l.surface:0} area {l.area:0}: line {len:0} m, bed {rr[0].bed:0.0} to {rr[^1].bed:0.0}, areas {string.Join(" ", rr.Select(o => flow.area[Node(o.at)].ToString("0")))}, ground {string.Join(" ", rr.Select(o => made0(o.at).ToString("0.0")))}, nearest water {near:0}, all running {water.Sum(q => q.Count):0}");
                        float made0(Vector2 q) => into[0].made.Shape(q, out _, out _, out _);
                    }
                    if (comes) ins++;
                    if (goes) outs++;
                    else if (Environment.GetEnvironmentVariable("WHY") != null) lock (whys)
                    {
                        var from = l.Outlet(2f);
                        var asked = ground.shape.rivers.Find(r => r.plan.river.Exists(o => l.Within(o.at, 6f)) && !l.Within(r.plan.river[^1].at, 6f));
                        Console.WriteLine($"  UNSPILT {p.key} {p.recipe.biome.id} {l.surface:0} m, asked {(asked == null ? "no" : string.Join(" ", asked.plan.river.Select(o => $"{o.bed:0.0}{(l.Within(o.at, 1f) ? "L" : "")}")))}, nearest {(water.Count == 0 ? 999f : water.Min(q => q.Min(z => (z - l.lip).magnitude))):0}");
                    }
                }
                lock (typeof(Watered))
                {
                    islands++;
                    valleys += old.streams.Count;
                    wet += full;
                    length += mine;
                    run += runs;
                    lakes += held.Count;
                    fed += ins;
                    spills += outs;
                    Console.WriteLine($"{world}:{p.key} {p.recipe.biome.id} {p.recipe.form} wet {p.recipe.wetness:0.00} valleys {full}/{old.streams.Count} [{string.Join(" ", said)}] asked {ground.shape.rivers.Count}, {rivers?.courses.Count ?? 0} rivers {brooks?.brooks.Count ?? 0} brooks; lakes {held.Count} in {ins} out {outs}");
                }
            });
        }
        Console.WriteLine($"TOTAL {islands} islands, valleys with water {wet} of {valleys}, {run / 1000f:0.0} of {length / 1000f:0.0} km; lakes {lakes}, fed {fed}, over the lip {spills}; " + string.Join(", ", whys.Select(w => $"{w.Key} {w.Value}")));
    }
}
