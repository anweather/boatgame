// Would surf that runs out through a gap make a crew read a beach (#1686)? `e1686 count <world> ...` counts the beaches whose sea is high enough for a rip on an ordinary day; `reefs <world> ...` how many of all its beaches lie behind a reef; `rows` says how fast a raft is rowed into and before each wind; `flow <wind>` prints the stream through the gap and beside it; `tracks <wind> <row out m/s> <row in m/s> [<feeders, in widths of the surf> [<svg>]]` lets things go and says what became of them; `film ...` writes one moment of a beach for the sea bench (pictures.mjs calls it).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class E1686Program
{
    const float Gap = 15f;

    public static int Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        float Number(int k) => float.Parse(args[k]);
        switch (args.Length > 0 ? args[0] : "")
        {
            case "count" when args.Length > 1:
                foreach (string world in args.Skip(1))
                    foreach (var b in Beaches.Of(int.Parse(world)))
                        Console.WriteLine($"{b.world}\t{b.island}\t{b.Quantile(0.25f):0.00}\t{b.Usual:0.00}\t{b.Quantile(0.75f):0.00}\t{b.ShareOver(Beaches.LeastSea):0.00}\t{b.slope:0.000}");
                return 0;
            case "reefs" when args.Length > 1:
                foreach (string world in args.Skip(1)) Console.WriteLine($"world {world}: {Beaches.AllOf(int.Parse(world))}");
                return 0;
            case "rows":
                foreach (float wind in new[] { 1f, 2f, 3f })
                    Console.WriteLine($"{QuickRun.RowedStraightIntoTheWind(QuickRun.Oared.Raft, wind).line}\n{QuickRun.RowedOffTheWind(QuickRun.Oared.Raft, 180f, wind).line}");
                return 0;
            case "flow" when args.Length == 2:
                Flow(new RipFlow(new RipBeach(RipBed.Strip, Gap, 0f), new SeaThere(Number(1))));
                return 0;
            case "tracks" when args.Length >= 4:
                Let(Number(1), Number(2), Number(3), args.Length > 4 ? Number(4) : RipFlow.WideFeeders, args.Length > 5 ? args[5] : null);
                return 0;
            case "film" when args.Length == 9:
                Film.Write(args[1], new RipBeach(Number(2) > 0f ? RipBed.Strip : RipBed.Plain, Number(2), Number(3)), args[4], Number(5), args[6] == "1", 2400.0, double.Parse(args[7]), Number(8));
                return 0;
        }
        Console.Error.WriteLine("e1686 count|reefs <world> ... | rows | flow <wind> | tracks <wind> <out> <in> [<feeders> [<svg>]] | film <folder> <gap> <at> <sand|rise|raft|swimmer> <wind> <runs 0|1> <world seconds> <face>");
        return 2;
    }

    static void Flow(RipFlow flow)
    {
        Console.WriteLine($"sea {flow.sea:0.00} m: surf {flow.surfWide:0} m wide, {flow.speed:0.00} m/s through the gap at the breakers, {flow.through:0} m3/s");
        foreach (float share in new[] { 0.1f, 0.25f, 0.5f, 0.75f, 1f, 1.25f, 1.5f, 1.8f })
        {
            string At(float along)
            {
                var v = flow.Steady(new Vector2(along, flow.beach.Edge(along) - share * flow.surfWide), 100.0);
                return $"{along:0} m along: {-v.y:0.00} out, {v.x:0.00} along";
            }
            Console.WriteLine($"  {share * flow.surfWide:0} m off: {string.Join("; ", new[] { 0f, 5f, 12f, 20f, 40f, 80f }.Select(At))}");
        }
    }

    static readonly double[] Starts = Enumerable.Range(0, 12).Select(k => k * RipFlow.SetEvery / 12.0).ToArray();

    static string Said(IEnumerable<Track> tracks)
    {
        var all = tracks.OrderBy(t => t.there ? t.time : 9999f).ToArray();
        string T(Track t) => t.there ? $"{t.time:0} s" : "never";
        return $"{T(all[all.Length / 2])} ({T(all[0])} to {T(all[^1])}); there {all.Count(t => t.there)} of {all.Length}; furthest {all.Max(t => t.furthest):0} m off";
    }

    static void Let(float wind, float rowsOut, float rowsIn, float feeders, string svg)
    {
        var beach = new RipBeach(RipBed.Strip, Gap, 0f);
        var waves = new SeaThere(wind);
        RipFlow runs = new(beach, waves, true, feeders), still = new(beach, waves, false), plain = new(new RipBeach(RipBed.Plain, 0f, 0f), waves);
        Console.WriteLine($"sea {waves.high:0.00} m, a wave each {waves.periodA:0.0} s, surf {runs.surfWide:0} m wide, {runs.speed:0.00} m/s through the gap, the raft {rowsOut:0.00} out and {rowsIn:0.00} in");
        void Line(string what, Func<double, Track> let) => Console.WriteLine($"  {what}: {Said(Starts.AsParallel().Select(let))}");
        const float most = 900f;
        Line("raft out, today (no gap)", t => Tracks.Out(plain, t, rowsOut, 0f, most));
        Line("raft out, the gap but no stream", t => Tracks.Out(still, t, rowsOut, 0f, most));
        Line("raft out by the gap", t => Tracks.Out(runs, t, rowsOut, 0f, most));
        Line("raft out 40 m beside it", t => Tracks.Out(runs, t, rowsOut, Tracks.Beside, most));
        Line("raft out 100 m beside it", t => Tracks.Out(runs, t, rowsOut, 100f, most));
        Line("raft in, today (no gap)", t => Tracks.In(plain, t, rowsIn, 0f, most));
        Line("raft in by the gap", t => Tracks.In(runs, t, rowsIn, 0f, most));
        Line("raft in 40 m beside it", t => Tracks.In(runs, t, rowsIn, Tracks.Beside, most));
        Line("swimmer, today (no gap)", t => Tracks.StraightIn(plain, t, most));
        Line("swimmer straight in", t => Tracks.StraightIn(runs, t, most));
        Line("swimmer straight in, swimming hard", t => Tracks.StraightIn(runs, t, most, 0f, Tracks.SwimsHard));
        Line("swimmer aside first", t => Tracks.AsideFirst(runs, t, most));
        var floats = new[] { -6f, -3f, 0f, 3f, 6f };
        var six = floats.SelectMany(b => Starts.Select(t => (b, t))).AsParallel().Select(x => Tracks.Floating(runs, x.t, most, x.b)).ToArray();
        Console.WriteLine($"  floating from the gap's break: {Said(six)}; ashore within 6 min {six.Count(t => t.there && t.time <= 360f)} of {six.Length}; well inside the breakers again within 6 min {six.Count(t => t.backIn <= 360f)}, ever {six.Count(t => t.backIn < 9999f)}");
        Line("floating, today", t => Tracks.Floating(plain, t, most, 0f));
        Line("log from the gap, half way out", t => Tracks.Log(runs, t, most, 0f, 0.5f));
        Line("log 40 m beside, half way out", t => Tracks.Log(runs, t, most, Tracks.Beside, 0.5f));
        if (svg != null) File.WriteAllText(svg, TracksDrawn.Of(runs, rowsOut));
    }
}
