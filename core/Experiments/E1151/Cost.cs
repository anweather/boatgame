// What the stepped streams cost an island's making (experiment #1151): the processor seconds the steps, the fine ground and the ribbon take, and the corners and triangles they add to what is drawn and stood on.
using System;
using System.Diagnostics;
using UnityEngine;

public static class CostOf
{
    static double Took(Action what)
    {
        double from = Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;
        what();
        return Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds - from;
    }

    static RaisedIsland Grounded(IslandPlan plan, int seed, out double took)
    {
        var island = new RaisedIsland(plan, seed);
        new CliffsStep().Make(island);
        took = Took(() => new GroundStep().Make(island));
        return island;
    }

    public static void Tell(string which, int seed)
    {
        var plan = Program.Island(which, seed);
        Grounded(plan, seed, out _);
        var was = Grounded(plan, seed, out double groundWas);
        new WaterfallStep().Make(was);
        SteppedStreams.On = true;
        double steps = Took(() => SteppedStreams.Of(plan));
        var now = Grounded(plan, seed, out double groundNow);
        double ribbon = Took(() => new WaterfallStep().Make(now));
        int areas = SteppedStreams.Areas(plan, null).Count;
        SteppedStreams.On = false;
        var skin = now.fine;
        Console.WriteLine($"{which} {seed}: processor time: the steps {steps * 1000:0} ms, the ground {groundWas:0.00} -> {groundNow:0.00} s, the ribbon {ribbon * 1000:0} ms; {areas} areas, the skin {skin.verts.Length} corners {skin.tris.Length / 3} triangles over {skin.cells.Count} cells; the ribbon {was.Of<WaterfallStep.Made>().shape.stream.at.Count} -> {now.Of<WaterfallStep.Made>().shape.stream.at.Count} corners");
    }
}
