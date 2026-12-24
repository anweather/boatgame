using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1693: can one friend, or two, lay the ship to beside a mate in the water? Run with a folder: every rescue sailed is kept in rescues.txt, a row each, and sailed again only when its row is gone; measure.txt weighs them by the thousand places' courses; "tell <who> <wind> <after> <off>" after the folder tells one second by second; "look <who> <wind>" sails its 24 falls and keeps nothing (who 4, the sails kept aback till she stops, only so); "ship" writes how she loses her way (HerWay) to ship.txt; "coarse" sails at half the steps for a quick look, kept nowhere.
public static class Program
{
    static readonly (string name, RescueHands how, bool new_)[] Crews =
    {
        ("today, rowed straight back", RescueHands.RowedStraightBack, false),
        ("today, sail down and wheel over, then the oars", RescueHands.HardOverThenOars, false),
        ("one friend", RescueHands.HardOverThenOars, true),
        ("two friends", RescueHands.TwoFriends, true),
        ("one friend, the sails kept till she stops", RescueHands.SailsAbackThenOars, true),
    };

    const int Weighed = 4;
    static readonly float[] Afters = { 2f, 5f, 10f, 20f }, Courses = { 70f, 90f, 110f, 130f, 150f, 170f };
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static MateFallen Of(int crew, float wind, float after, float off) => new() { how = Crews[crew].how, calls = Crews[crew].new_, course = Crews[crew].new_, wind = wind, after = after, off = off };

    static string Key(int crew, float wind, float after, float off) => string.Format(Inv, "{0} {1} {2} {3}", crew, wind, after, off);

    public static void Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = Inv;
        string folder = args[0], file = Path.Combine(folder, "rescues.txt");
        MateRescue.Coarse = MateRescue.NoBreakers = args.Contains("coarse");
        int at = Array.IndexOf(args, "tell");
        if (at >= 0)
        {
            float N(int k) => float.Parse(args[at + k], Inv);
            var one = new MateRescue(Of((int)N(1), N(2), N(3), N(4))).Play(true);
            foreach (var line in one.told) Console.WriteLine(line);
            Console.WriteLine(string.Format(Inv, "{0} at {1:0} s {2}", one.aboard ? "aboard" : one.lost ? "lost" : "still in the water", one.seconds, one.hit));
            return;
        }
        int look = Array.IndexOf(args, "look");
        if (look >= 0)
        {
            float wind = float.Parse(args[look + 2], Inv);
            var set = (from a in Afters from o in Courses select (a, o)).ToArray();
            var ends = new MateEnded[set.Length];
            Parallel.ForEach(System.Collections.Concurrent.Partitioner.Create(0, set.Length, 1), new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, r => ends[r.Item1] = new MateRescue(Of(int.Parse(args[look + 1]), wind, set[r.Item1].a, set[r.Item1].o)).Play());
            Console.WriteLine(string.Join(" ", args[look..]) + ": " + string.Join(" | ", set.Zip(ends).GroupBy(x => x.First.a).Select(g => string.Join(" ", g.Select(x => (x.Second.aboard ? "" : x.Second.lost ? "L" : "w") + (x.Second.aboard ? x.Second.seconds : x.Second.nearest).ToString("0", Inv) + (x.Second.struck ? "!" : ""))))) + $"  = {ends.Count(e => e.aboard)}/{ends.Length}");
            return;
        }
        Directory.CreateDirectory(folder);
        if (args.Contains("ship"))
        {
            var rows = HerWay.Rows().ToArray();
            foreach (var row in rows) Console.WriteLine(row);
            File.WriteAllText(Path.Combine(folder, "ship.txt"), string.Join("\n", rows) + "\n");
            return;
        }
        var kept = new Dictionary<string, string>();
        if (File.Exists(file) && !MateRescue.Coarse) foreach (var line in File.ReadAllLines(file)) kept[line[..line.IndexOf(':')]] = line[(line.IndexOf(':') + 2)..];
        var all = (from wind in new[] { 3f, 2f, 4f } from crew in new[] { 2, 3, 1, 0 } from after in Afters from off in Courses where wind < 3.5f || after == 5f && crew != 1 select (crew, wind, after, off)).ToArray();
        var left = all.Where(r => !kept.ContainsKey(Key(r.crew, r.wind, r.after, r.off))).ToArray();
        if (left.Length > 0) Parallel.ForEach(System.Collections.Concurrent.Partitioner.Create(0, left.Length, 1), new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 1) }, k =>
        {
            var r = left[k.Item1];
            var e = new MateRescue(Of(r.crew, r.wind, r.after, r.off)).Play();
            string key = Key(r.crew, r.wind, r.after, r.off), row = string.Format(Inv, "{0} {1:0} s, nearest {2:0} m, furthest {3:0} m{4}", e.aboard ? "aboard" : e.lost ? "lost" : "waits", e.seconds, e.nearest, e.furthest, e.struck ? ", struck " + e.hit : "");
            lock (kept)
            {
                kept[key] = row;
                if (!MateRescue.Coarse) File.AppendAllText(file, key + ": " + row + "\n");
            }
        });
        if (!MateRescue.Coarse) File.WriteAllLines(file, File.ReadAllLines(file).OrderBy(l => l, StringComparer.Ordinal));

        IslandWorld.Current.GrowHome(true);
        var places = Places.All(100);
        var courses = places.Select(p => Courses.OrderBy(o => Mathf.Abs(o - Places.Course(p))).First()).ToArray();
        using var measure = new StreamWriter(Path.Combine(folder, MateRescue.Coarse ? "coarse.txt" : "measure.txt")) { NewLine = "\n" };
        void Say(string s) { Console.WriteLine(s); measure.WriteLine(s); }
        Say($"{places.Count} places; in a hundred falls: aboard within 5 min / lost / struck by her hull at over {MateRescue.StruckOver} m/s, middle seconds till aboard; the friend acting after 2, 5, 10, 20 s, then the four together");
        foreach (float wind in new[] { 2f, 3f, 4f })
            for (int crew = 0; crew < Weighed; crew++)
            {
                if (wind > 3.5f && crew == 1) continue;
                string Said(IEnumerable<float> afters)
                {
                    var rows = afters.SelectMany(a => courses.Select(o => kept[Key(crew, wind, a, o)])).ToArray();
                    var till = rows.Where(r => r.StartsWith("aboard")).Select(r => float.Parse(r.Split(' ')[1], Inv)).OrderBy(x => x).ToArray();
                    float Share(string of) => 100f * rows.Count(r => r.Contains(of)) / rows.Length;
                    return $"{Share("aboard"),3:0}/{Share("lost"),3:0}/{Share("struck"),1:0} {(till.Length > 0 ? till[till.Length / 2].ToString("0", Inv) : "-"),3}";
                }
                var each = wind > 3.5f ? new[] { 5f } : Afters;
                Say($"  {(wind < 2.5f ? "fresh" : wind < 3.5f ? "strong" : "gale"),-6} {Crews[crew].name,-46} {string.Join("   ", each.Select(a => Said(new[] { a })))}{(each.Length > 1 ? "   all " + Said(each) : " (5 s only)")}");
            }
    }
}
