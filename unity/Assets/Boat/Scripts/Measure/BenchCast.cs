using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

// A charm's spell cast in a bench view (B378, tools/measure/bench.mjs -bench-views cast-meteor,...): from the view's eye at a point Ahead metres before it on the sea, as the charm casts it (Meteors.Cast, Meteors.CastWave, Lightnings.Cast, Icebergs.Cast); every frame timed Before seconds before the cast, through its own During and After seconds after, and each stretch's mean, p95 and worst frame, its frames over 16.6 ms and our dearest costs (Cost) go in <bench>.casts.txt, each frame in <bench>.cast-frames.csv.
public sealed class BenchCast
{
    const float Ahead = 80f, Before = 5f, After = 30f;

    static float During(string kind) => kind switch
    {
        "wave" => 45f,
        "iceberg" => 12f,
        _ => 8f,
    };

    readonly string benchFile;
    readonly StringBuilder summary = new();
    readonly StringBuilder frames = new StringBuilder().AppendLine("view,stretch,t_s,ms,main_ms,gpu_ms,cast_ms,dearest");

    static readonly string[] Own = { "Meteors.Update", "Icebergs.Update", "IcebergBody.FixedUpdate", "IcebergBody.LateUpdate", "Lightnings.Update", "SeaHeightSources.Sampled", "SeaHeightSources.Breaking" };

    static bool IsOwn(string name) => System.Array.IndexOf(Own, name) >= 0;

    float worstOwn, worstOwnAt;

    const float OwnSaidFrom = 2f;

    static readonly WaitForEndOfFrame EndOfFrame = new();
    string worstOwnIn;

    public BenchCast(string benchFile) => this.benchFile = benchFile;

    public IEnumerator Run(BenchView v)
    {
        var cam = Camera.main.transform;
        var from = cam.position;
        var flat = new Vector3(cam.forward.x, 0f, cam.forward.z).normalized;
        var aim = from + flat * Ahead;
        aim.y = SeaInScene.Handed.Here ? SeaInScene.Handed.Level : 0f;
        float madeFrom = GameClock.RealSeconds;
        bool made = Meteors.Instance == null;
        _ = Meteors.Here;
        float madeMs = (GameClock.RealSeconds - madeFrom) * 1000f;
        yield return null;
        float takenFrom = GameClock.RealSeconds;
        if (v.cast == "iceberg") Icebergs.Ready();
        if (v.cast == "lightning") Lightnings.Ready();
        float takenMs = (GameClock.RealSeconds - takenFrom) * 1000f;
        if (v.cast == "iceberg") Icebergs.Refusal(Icebergs.Planned(from, aim));
        var stretches = new List<(string name, List<float> ms, List<float> main, string costs)>();
        yield return Stretch(v.name, "before", Before, stretches);
        Cost.DearestSince(ref atCast, 0, double.MaxValue, false);
        float castFrom = GameClock.RealSeconds;
        string said;
        using (Cost.Of("BenchCast.Cast"))
            said = Cast(v.cast, from, aim);
        float castMs = (GameClock.RealSeconds - castFrom) * 1000f;
        string castCosts = Cost.DearestSince(ref atCast, 6, 0.05, true);
        worstOwn = 0f;
        worstOwnIn = null;
        yield return Stretch(v.name, "during", During(v.cast), stretches);
        yield return Stretch(v.name, "after", After, stretches);
        var inv = CultureInfo.InvariantCulture;
        summary.AppendLine($"== {v.name}: {said}, from ({from.x:0.0}, {from.y:0.0}, {from.z:0.0}) at ({aim.x:0.0}, {aim.z:0.0}), {Ahead:0} m ahead; the cast's own call {castMs:0.00} ms {castCosts}{(made ? $"; the meteors made first, as a charm's aim makes them, {madeMs:0.00} ms" : "")}");
        summary.AppendLine(string.Format(inv, "        the cast's own main-thread time on its worst frame: {0:0.00} ms (the cast's call {1:0.00} ms; after it, {2:0.00} ms in one frame, {3} {4:0.0} s in){5}", Mathf.Max(castMs, worstOwn), castMs, worstOwn, worstOwnIn ?? "none", worstOwnAt, (made ? string.Format(inv, "; the first aim's frame {0:0.00} ms", madeMs) : "") + string.Format(inv, "; the charm taken {0:0.00} ms", takenMs)));
        foreach (var (name, ms, main, costs) in stretches)
        {
            var (mean, p95, worst, over) = Spread(ms);
            var (mainMean, mainP95, mainWorst, mainOver) = Spread(main);
            summary.AppendLine(string.Format(inv, "{0,-7} frames {1,5}  frame mean {2,6:0.00}  p95 {3,6:0.00}  worst {4,7:0.00} ms  over 16.6: {5,5}   main thread mean {6,6:0.00}  p95 {7,6:0.00}  worst {8,7:0.00} ms  over 16.6: {9}", name, ms.Count, mean, p95, worst, over, mainMean, mainP95, mainWorst, mainOver));
            summary.Append(costs);
        }
        File.WriteAllText(Path.ChangeExtension(benchFile, ".casts.txt"), summary.ToString());
        File.WriteAllText(Path.ChangeExtension(benchFile, ".cast-frames.csv"), frames.ToString());
    }

    static (double mean, float p95, float worst, int over) Spread(List<float> ms)
    {
        var sorted = new List<float>(ms);
        sorted.Sort();
        double sum = 0.0;
        int over = 0;
        foreach (float f in sorted)
        {
            sum += f;
            if (f > FrameMeter.LongFrameMs) over++;
        }
        if (sorted.Count == 0) return (0.0, 0f, 0f, 0);
        return (sum / sorted.Count, sorted[Mathf.Min(sorted.Count - 1, (int)(sorted.Count * 0.95f))], sorted[^1], over);
    }

    static string Cast(string kind, Vector3 from, Vector3 aim)
    {
        switch (kind)
        {
            case "meteor":
                var flight = Meteors.Here.Cast(from, aim);
                return flight != null ? "a meteor cast" : "no meteor";
            case "wave":
                return Meteors.Here.CastWave(from, aim) ? "a rogue wave cast" : "no wave";
            case "lightning":
                return Lightnings.Here.Cast(from, aim) ? "a lightning bolt cast" : "no bolt";
            case "iceberg":
                return Icebergs.Here.Cast(from, aim) ? "an iceberg cast" : "no iceberg (" + Icebergs.Refusal(Icebergs.Planned(from, aim)) + ")";
            default:
                return "no such charm: " + kind;
        }
    }

    IEnumerator Stretch(string view, string name, float seconds, List<(string, List<float>, List<float>, string)> into)
    {
        var ms = new List<float>(4096);
        var main = new List<float>(4096);
        var timing = new FrameTiming[1];
        var inv = CultureInfo.InvariantCulture;
        Cost.Report();
        float start = GameClock.RealSeconds;
        yield return EndOfFrame;
        while (GameClock.RealSeconds - start < seconds)
        {
            float took = GameClock.FrameTookSeconds * 1000f;
            ms.Add(took);
            bool got = FrameTimingManager.GetLatestTimings(1, timing) > 0;
            if (got) main.Add((float)timing[0].cpuMainThreadFrameTime);
            float own = name == "before" ? 0f : (float)Cost.SpentSince(since, IsOwn);
            if (own > worstOwn)
            {
                worstOwn = own;
                worstOwnIn = name;
                worstOwnAt = GameClock.RealSeconds - start;
            }
            string dearest = own >= OwnSaidFrom ? Cost.DearestSince(ref since, 10, 0.1, true) : took > FrameMeter.LongFrameMs ? Cost.DearestSince(ref since, 4, 0.5, true) : Cost.DearestSince(ref since, 0, double.MaxValue, false);
            frames.AppendLine(string.Format(inv, "{0},{1},{2:0.000},{3:0.00},{4:0.00},{5:0.00},{6:0.00},{7}", view, name, GameClock.RealSeconds - start, took, got ? timing[0].cpuMainThreadFrameTime : -1.0, got ? timing[0].gpuFrameTime : -1.0, own, dearest));
            yield return EndOfFrame;
        }
        into.Add((name, ms, main, Indented(Cost.Report(), 6)));
    }

    long[] since = new long[64], atCast = new long[64];

    static string Indented(string report, int most)
    {
        var sb = new StringBuilder();
        var lines = report.Split('\n');
        for (int i = 1; i < lines.Length && i <= most; i++)
            if (lines[i].Length > 0) sb.Append("          ").AppendLine(lines[i].Trim());
        return sb.ToString();
    }
}
