// The island tool's `hill-cost [world]`: what a sleeping hill costs to be made, by the game's own raising steps, all but Unity's half (brief 407): the seconds a step on this machine, what is asked of the memory, the triangles near and far, what is stood on, and its shape from afar.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[PlaceTool("hill-cost")]
public static class HillCostTool
{
    public static int Run(string[] args)
    {
        int worldSeed = args.Length > 1 && int.TryParse(args[1], out int asked) ? asked : 1;
        double Took(Action what)
        {
            var began = System.Diagnostics.Stopwatch.StartNew();
            what();
            return began.Elapsed.TotalSeconds;
        }
        var handed = new HillsHanded(SleepingHillPlace.All, true);
        IReadOnlyList<StandingIsle> stands = null;
        Console.WriteLine($"places for {SleepingHillPlace.All.Length} hills in world {worldSeed}: {Took(() => stands = handed.In(worldSeed)):0.00} s");
        Console.WriteLine($"the two ways' shape, asked for what is open: {Took(() => HillsHanded.Ways.Air(Vector3.zero)):0.00} s");
        IslandWorld.Use(new IslandWorld { Standing = handed });
        foreach (var s in stands)
        {
            var plan = IslandWorld.Current.StandingIn(worldSeed).First(p => p.isle == s).plan;
            Console.WriteLine($"{s.key}: at {s.centre.x:0} {s.centre.y:0}, {World.Distance(s.centre, World.HomeCentre) / 1000f:0.0} km from home, grid {plan.GridPoints(out float step)} by {step:0.00} m");
            long before = GC.GetTotalMemory(true);
            var island = new RaisedIsland(plan, worldSeed);
            double all = 0.0;
            var said = new List<string>();
            foreach (var part in RaisingStep.ByMake)
            {
                double took = Took(() => part.Make(island));
                all += took;
                if (took > 0.05) said.Add($"{part.GetType().Name} {took:0.0}");
            }
            var g = island.Of<GroundStep.Made>();
            var patches = island.Of<GroundOpeningsStep.Made>().patches;
            long held = GC.GetTotalMemory(true) - before;
            Console.WriteLine($"  made in {all:0.0} s ({string.Join(", ", said)}); {held / 1048576.0:0} MB held");
            Console.WriteLine($"  near ground {g.squares?.Sum(q => (long)q.Triangles(0)) / 1000} thousand triangles in {g.squares?.Count} squares, far {g.farTris.Length / 3 / 1000} thousand; solid tiles {g.tiles?.Length}; openings {string.Join(", ", (patches ?? new List<GroundPatch>()).Select(p => $"{p.name} {p.tris.Length / 3}"))}");
        }
        return 0;
    }
}
