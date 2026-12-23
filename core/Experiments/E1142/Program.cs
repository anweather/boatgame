using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

// Experiment #1142: would a storm's wind running out ahead of its rain, as a dark line on the water with the wind turning to blow out from the storm, give a crew the moment to drop sail? Times every storm that rains on 16 places of the open sea today and with the trial front, sails the core's raft and ship into both winds, and draws the line from their decks. Run: dotnet run -c Release --project core/Experiments/E1142 -- <folder> [passes raft ship views].
public static class Program
{
    public const float Fov = 60f, Rows = 720f;
    public static readonly (string name, float up)[] Eyes = { ("raft's deck", 1.8f), ("ship's wheel", 6.7f) };

    public static float WorldRadius => PaceSettings.Default[global::WorldRadius.Km] * 1000f;
    public static float Pixel => Fov / Rows * Mathf.Deg2Rad;

    static float Below(float eye, float x) => eye / x + x / (2f * WorldRadius);

    public static float SeenFrom(float eye, float deep, float pixels)
    {
        float horizon = Mathf.Sqrt(2f * eye * WorldRadius);
        for (float d = horizon; d > 10f; d -= 10f)
            if (Below(eye, d) - Below(eye, Mathf.Min(d + deep, horizon)) >= pixels * Pixel) return d;
        return 10f;
    }

    static float At(IEnumerable<float> values, float share)
    {
        var v = values.OrderBy(x => x).ToArray();
        return v.Length == 0 ? float.NaN : v[Mathf.Clamp(Mathf.RoundToInt(share * (v.Length - 1)), 0, v.Length - 1)];
    }

    static string Three(IEnumerable<float> v) => $"{At(v, 0.5f):0} ({At(v, 0.1f):0} to {At(v, 0.9f):0})";

    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = args.Length > 0 ? args[0] : ".";
        var parts = args.Skip(1).ToArray();
        bool Do(string part) => parts.Length == 0 || parts.Contains(part);
        Directory.CreateDirectory(folder);
        if (Do("passes")) Write(folder, "passes.md", OfPasses());
        if (Do("raft")) Write(folder, "raft.md", BoatsTrial.Table(false));
        if (Do("ship")) Write(folder, "ship.md", BoatsTrial.Table(true));
        if (Do("views")) Write(folder, "views.md", SeaView.All(folder));
    }

    static void Write(string folder, string name, IEnumerable<string> lines)
    {
        using var file = new StreamWriter(Path.Combine(folder, name)) { NewLine = "\n", AutoFlush = true };
        foreach (var l in lines)
        {
            file.WriteLine(l);
            Console.WriteLine(l);
        }
        Console.WriteLine();
    }

    static IEnumerable<string> OfPasses()
    {
        yield return "How far off the dark band on the water is a pixel (two pixels) tall, at 1280x720 and 60 degrees:";
        yield return "";
        yield return "| eye | " + string.Join(" | ", Passes.Leads.Select(l => $"front {l:0} m ahead")) + " |";
        yield return "|---|" + string.Concat(Passes.Leads.Select(_ => "---|"));
        foreach (var e in Eyes) yield return $"| {e.name}, {e.up} m | " + string.Join(" | ", Passes.Leads.Select(l => $"{SeenFrom(e.up, l, 1f):0} ({SeenFrom(e.up, l, 2f):0}) m")) + " |";
        yield return "";
        var passes = new List<Passes.Pass>();
        var blown = new Passes.Blown();
        foreach (int seed in new[] { 1, 2 })
        {
            var (p, b) = Passes.Run(seed, 1200.0, 30.0 * 1200.0);
            passes.AddRange(p);
            blown.Add(b);
        }
        yield return $"{passes.Count} storms raining on 16 places over the open sea, seeds 1 and 2, 10 hours of play each. Seconds: the median (the tenth to the ninetieth of a hundred). \"Came across\": the storm was already at full strength when its rain reached the place; the others grew over it.";
        yield return "";
        yield return "| storms | how many | came across | today: the wind half risen before the rain | today: the wind's rise, a tenth to nine tenths |";
        yield return "|---|---|---|---|---|";
        var kinds = new[] { "light", "middling", "great" };
        foreach (string k in kinds.Append("all"))
        {
            var of = passes.Where(p => k == "all" || p.kind == k).ToList();
            yield return $"| {k} | {of.Count} | {100f * of.Count(p => p.cameAcross) / Mathf.Max(of.Count, 1):0}% | {Three(of.Select(p => p.today))} | {Three(of.Select(p => p.todayRise))} |";
        }
        yield return "";
        yield return "With the front, the storms that came across, then those that grew over the place:";
        yield return "";
        yield return "| storms | front ahead of the rain | the wind before the rain | the wind's turn, degrees | the line seen before the wind, raft | ship's wheel | line to rain, raft |";
        yield return "|---|---|---|---|---|---|---|";
        foreach (bool across in new[] { true, false })
            for (int l = 0; l < Passes.Leads.Length; l++)
                foreach (string k in kinds)
                {
                    int i = l;
                    var of = passes.Where(p => p.kind == k && p.cameAcross == across).ToList();
                    yield return $"| {k}{(across ? "" : ", grew overhead")} ({of.Count}) | {Passes.Leads[i]:0} m | {Three(of.Select(p => p.ahead[i]))} | {Three(of.Select(p => p.turn[i]))} | {Three(of.Select(p => p.seen[i, 0]))} | {Three(of.Select(p => p.seen[i, 1]))} | {Three(of.Select(p => p.seen[i, 0] + p.ahead[i]))} |";
                }
        yield return "";
        yield return $"What it costs the peace, the same places and hours: rain {100.0 * blown.wet / blown.samples:0.0}% of the time, today's storm wind (half risen or more) {100.0 * blown.todayBlown / blown.samples:0.0}%.";
        yield return "";
        yield return "| front ahead | storm wind, share of the time | fronts felt | of them with no rain after | storm wind at the home waters' edge |";
        yield return "|---|---|---|---|---|";
        for (int l = 0; l < Passes.Leads.Length; l++)
            yield return $"| {Passes.Leads[l]:0} m | {100.0 * blown.front[l] / blown.samples:0.0}% | {blown.onsets[l]} | {100.0 * blown.dry[l] / Math.Max(blown.onsets[l], 1):0}% | {100.0 * blown.home[l] / blown.homeSamples:0.00}% |";
    }
}
