using System.Collections.Generic;
using System.Text;
using UnityEngine;

// The long frames of a stretch, each with when, how long, a collection or an island in the making, our dearest costs, and Unity's own timing of it, which comes some frames later and is matched by its length (FrameTally).
public sealed class FrameHitches
{
    const int LooksFrom = 3, GivesUpAfter = 30;
    const double AsLongWithin = 3.0;

    enum Kind { Long, Matched, Unmatched }

    struct Piece
    {
        public Kind kind;
        public int back;
        public float when, ms;
        public bool gc, working, got;
        public string dearest, said, marked;
        public FrameTiming timing;
        public double ticks;
    }

    readonly FrameTiming[] recent = new FrameTiming[24];
    readonly List<(double ms, float when, int age)> unmatched = new();
    readonly List<Piece> pieces = new(256);

    public void Begin()
    {
        unmatched.Clear();
        pieces.Clear();
    }

    public void Add(float when, float ms, bool gc, string dearest, bool got, in FrameTiming timing)
    {
        pieces.Add(new Piece { kind = Kind.Long, when = when, ms = ms, gc = gc, working = IslandPlan.Making > 0, dearest = dearest, said = FramePhases.Now.Said, marked = FramePhases.Now.Marked, got = got, timing = got ? timing : default });
        if (FramePhases.Now.Began > 0) unmatched.Add((FramePhases.Now.Ms, when, 0));
    }

    public void Match()
    {
        if (unmatched.Count == 0) return;
        int n = (int)FrameTimingManager.GetLatestTimings((uint)recent.Length, recent);
        for (int u = unmatched.Count - 1; u >= 0; u--)
        {
            var (ms, when, age) = unmatched[u];
            int best = age < LooksFrom ? -1 : AsLongAs(ms, n);
            if (best < 0 && age <= GivesUpAfter)
            {
                unmatched[u] = (ms, when, age + 1);
                continue;
            }
            pieces.Add(best >= 0
                ? new Piece { kind = Kind.Matched, when = when, timing = recent[best], ticks = 1000.0 / FrameTimingManager.GetCpuTimerFrequency(), back = best }
                : new Piece { kind = Kind.Unmatched, when = when });
            unmatched.RemoveAt(u);
        }
    }

    int AsLongAs(double ms, int n)
    {
        int best = -1;
        double nearest = AsLongWithin;
        for (int i = 0; i < n; i++)
        {
            double d = System.Math.Abs(recent[i].cpuFrameTime - ms);
            if (d < nearest) { nearest = d; best = i; }
        }
        return best;
    }

    public string Said()
    {
        var said = new StringBuilder();
        foreach (var p in pieces) said.Append(Said(p));
        return said.ToString();
    }

    static string Said(in Piece p)
    {
        var f = p.timing;
        switch (p.kind)
        {
            case Kind.Long:
                string took = p.got ? $"<main:{f.cpuMainThreadFrameTime:0.0},render:{f.cpuRenderThreadFrameTime:0.0},gpu:{f.gpuFrameTime:0.0}>" : "";
                return $" {p.when:0.0}s:{p.ms:0.0}{(p.gc ? "gc" : "")}{(p.working ? "w" : "")}{p.dearest}{p.said}{p.marked}{took}";
            case Kind.Unmatched:
                return $" @{p.when:0.0}s<unmatched>";
            default:
                double ticks = p.ticks;
                double Since(ulong stamp) => (long)(stamp - f.frameStartTimestamp) * ticks;
                return $" @{p.when:0.0}s<frame:{f.cpuFrameTime:0.0},main:{f.cpuMainThreadFrameTime:0.0},wait:{f.cpuMainThreadPresentWaitTime:0.0},render:{f.cpuRenderThreadFrameTime:0.0},gpu:{f.gpuFrameTime:0.0},submit:{Since(f.firstSubmitTimestamp):0.0},present:{Since(f.cpuTimePresentCalled):0.0},done:{Since(f.cpuTimeFrameComplete):0.0},back:{p.back}>";
        }
    }
}
