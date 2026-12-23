using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

// #1183's measure: the wind behind the islands (WindShadow). Run: dotnet run -c Release --project core/Experiments/E1183 -- <what> [seeds], what being isles, line, past, sides, crew, starts, out, storms (then the hours), smoke (1, then the way the wind blows, its level, lee or open).
public static class Program
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = Inv;
        PlanFacesFilled.Fill();
        IslandWorld.Current.GrowHome(true);
        var seeds = (args.Length > 1 ? args[1] : "1").Split(',').Select(int.Parse).ToArray();
        switch (args[0])
        {
            case "isles": foreach (int s in seeds) Isles(s); break;
            case "line": Line(seeds[0]); break;
            case "sides": Sides(seeds[0]); break;
            case "crew": Crew(seeds[0]); break;
            case "starts": Places.Starts(seeds); break;
            case "out": Places.Out(seeds); break;
            case "storms": Places.ThroughStorms(seeds, args.Length > 2 ? float.Parse(args[2]) : 10f); break;
            case "smoke": Smoke.Say(new SeaRound(1), float.Parse(args[2]), float.Parse(args[3]), 2400.0, args[4] == "lee"); break;
            case "past": Past(seeds[0]); break;
        }
        return 0;
    }

    static float Bearing(Vector2 v) => Mathf.Repeat(Mathf.Atan2(v.x, v.y) * Mathf.Rad2Deg, 360f);

    static void Isles(int seed)
    {
        var sea = new SeaRound(seed);
        var hills = sea.All.Where(p => WindShadow.Of(new IslandSeen(p), out _)).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).ToList();
        Console.WriteLine($"seed {seed}: {sea.made.Count} made, {hills.Count} with a hill, {sea.cities.Count} cities; steering toward {Bearing(WeatherSteering.Of(seed)):0}, wreck to village toward {Bearing(sea.wreck.villageWay):0}, dock {sea.home.DockHead}");
        foreach (var p in hills.Take(10).Concat(sea.cities.Select(c => c.plan)))
        {
            WindShadow.Of(new IslandSeen(p), out var h);
            Console.WriteLine($"  {World.Distance(p.centre, World.HomeCentre) / 1000f:0.0} km {p.kind} high {h.high:0} top {h.top} centre {h.centre} half {h.half:0} stretch {h.stretch:0.00} {(sea.cities.Any(c => c.plan == p) ? "city" : "")}");
        }
        int most = 0;
        foreach (var p in hills) most = Math.Max(most, hills.Count(q => World.Distance(p.centre, q.centre) < WindShadow.Furthest));
        Console.WriteLine($"  hills within {WindShadow.Furthest / 1000f} km of a hill: at most {most}; highest {hills.Max(p => WindShadow.Height(new IslandSeen(p))):0}");
    }

    static string Clock(float s) => $"{(int)(s / 60f)}:{(int)(s % 60f):00}";

    static readonly Vector2 South = IslandPlan.Compass(180f);

    static void Past(int seed)
    {
        var sea = new SeaRound(seed);
        foreach (float level in new[] { 2f, 3f })
            foreach (float z in new[] { -900f, -1400f, -2200f, -4500f })
                foreach (bool lee in new[] { false, true })
                {
                    var w = RaftTrial.Blowing(level, South);
                    var line = new[] { new Vector2(700f, z), new Vector2(-2300f, z) };
                    var (seconds, log) = RaftWay.Go(line, w, lee ? sea.Near(sea.home.centre) : null, false);
                    var oars = RaftWay.Go(line, w, lee ? sea.Near(sea.home.centre) : null, true);
                    Console.WriteLine($"wind {level}, along z {z:0} ({(302f - z) / 314f:0.0} heights from the top), {(lee ? "lee" : "open")}: {Clock(seconds)} under sail, {Clock(oars.seconds)} with oars too; wind {log.Average(m => m.wind):0.0} ({log.Min(m => m.wind):0.0} to {log.Max(m => m.wind):0.0}), under half the wind for {Clock(log.Count(m => m.share < 0.5f) * RaftWay.Step)}");
                    if (lee && level == 2f && z == -1400f)
                        foreach (var m in log.Where((_, i) => i % 24 == 0)) Console.WriteLine($"   {Clock(m.t)} x {m.at.x:0} wind {m.wind:0.0} turned {m.turn:0} speed {m.speed:0.00} waves x{m.waves:0.00}");
                }
    }

    static void Sides(int seed)
    {
        var sea = new SeaRound(seed);
        var h = sea.home;
        Vector2 a = new(700f, 200f), b = new(-2300f, 200f);
        foreach (float level in new[] { 1.6f, 2f, 3f })
        {
            var w = RaftTrial.Blowing(level, South);
            foreach (var (name, points) in new[]
            {
                ("the windward side, close in", new[] { a, new Vector2(100f, 1000f), new Vector2(-1500f, 1000f), b }),
                ("the lee side, close in", new[] { a, new Vector2(100f, -900f), new Vector2(-1500f, -900f), b }),
                ("the lee side, two kilometres off", new[] { a, new Vector2(100f, -2300f), new Vector2(-1500f, -2300f), b }),
            })
                Console.WriteLine($"wind {level}: {name}: {Clock(RaftWay.Go(points, w, null, false).seconds)} open, {Clock(RaftWay.Go(points, w, sea.Near(h.centre), false).seconds)} with the lee; with oars too {Clock(RaftWay.Go(points, w, sea.Near(h.centre), true).seconds)}");
        }
    }

    static void Crew(int seed)
    {
        var sea = new SeaRound(seed);
        var hill = sea.Near(sea.home.centre);
        hill.Blow(South, 3f, 1f, 1000.0);
        var top = hill.hills[0].top;
        Vector2 At(float heights, float aside = 0f) => top + South * heights * hill.hills[0].reach + new Vector2(aside * hill.hills[0].wide, 0f);
        var spots = new (string name, Vector2? at)[] { ("the open sea", null), ("in the lee, 5 heights", At(5f)), ("in the lee, 8 heights", At(8f)), ("in the lee, 16 heights", At(16f)), ("the lee's edge, 7 heights", At(7f, 0.95f)) };
        var jobs = new List<(string what, string where, Func<RaftTrial.Run> go)>();
        foreach (var (name, at) in spots)
        {
            RaftTrial T(float level, float gusts, float sail, float seconds, int start) => new()
            {
                weather = _ => RaftTrial.Blowing(level, South, gusts), shadow = at == null ? null : sea.Near(sea.home.centre), from = at ?? At(8f), sail = sail, seconds = seconds, start = start,
            };
            jobs.Add(("resting, sail down, wind 2", name, () => T(2f, 0.15f, 0f, 90f, 0).Go()));
            jobs.Add(("resting, sail down, wind 3", name, () => T(3f, 0.15f, 0f, 90f, 0).Go()));
            foreach (float level in new[] { 3f, 4f, 5.9f })
                jobs.Add(($"anchored in {RaftTrial.AnchorDepth} m, wind {level}", name, () => { var t = T(level, 0.3f, 0f, 90f, 0); t.anchored = true; return t.Go(); }));
            for (int k = 0; k < 3; k++)
            {
                int start = k;
                jobs.Add(($"a squall of 4.5, sail up, start {k}", name, () => T(4.5f, 0.5f, 1f, 60f, start).Go()));
                jobs.Add(($"the great storm of 5.9, sail up, start {k}", name, () => T(5.9f, 0.7f, 1f, 60f, start).Go()));
            }
            jobs.Add(("the great storm of 5.9, sail down", name, () => T(5.9f, 0.7f, 0f, 90f, 0).Go()));
        }
        var done = jobs.AsParallel().AsOrdered().WithDegreeOfParallelism(4).Select(j => (j.what, j.where, r: j.go())).ToList();
        foreach (var g in done.GroupBy(d => d.what))
        {
            Console.WriteLine(g.Key);
            foreach (var (_, where, r) in g)
                Console.WriteLine($"   {where}: wind {r.windMean:0.0} ({r.windLeast:0.0} to {r.windMost:0.0}); rocked {r.tiltRms:0.0} rms, {r.heelMost:0} most; went {r.metres:0} m in {r.seconds:0} s; mast {(r.brokeAt < 0f ? "stood" : $"broke at {r.brokeAt:0} s")}; under water {r.washed:0} s; anchor pull {r.pullMost:0} N, dragged {r.dragged:0.0} m");
        }
    }

    static void Line(int seed)
    {
        var sea = new SeaRound(seed);
        foreach (var (name, p) in new[] { ("home", sea.home), ("the forest island", sea.forest) })
            foreach (float to in new[] { 90f, 180f, 225f, 290f })
            {
                var way = IslandPlan.Compass(to);
                var shadow = sea.Near(p.centre);
                shadow.Blow(way, 3f, 1f, 1000.0);
                var h = shadow.hills[0];
                var aside = new Vector2(-way.y, way.x);
                Console.WriteLine($"{name}, wind toward {to:0}: {h.high:0} m high, reckoned {h.reach:0}, half as wide {h.wide:0}, foot {h.foot:0}, cliff {h.cliff:0.00}, squeeze {h.squeeze:0.00}");
                foreach (float beside in new[] { 0f, 0.5f, 1f, 1.5f, 2.5f })
                    Console.WriteLine($"  {beside:0.0} half-widths aside: " + string.Join(" ", new[] { -2f, 0f, 2f, 4f, 5f, 7f, 10f, 14f, 18f, 22f, 26f }.Select(x => { var a = shadow.At(h.top + way * x * h.reach + aside * beside * h.wide); return $"{x:0}:{a.share:0.00}/{a.turn:0}"; })));
            }
    }
}
