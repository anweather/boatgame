// Experiment #1705's sums of its landings: how many are held, taken, found, and the middle and the longest of each time and way.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class Sums
{
    public static void Say(string file)
    {
        var lines = File.ReadAllLines(file);
        var names = lines[0].Split(',').ToList();
        var rows = lines.Skip(1).Select(l => l.Split(',')).ToList();
        string S(string[] r, string n) => r[names.IndexOf(n)];
        double V(string[] r, string n) => double.Parse(S(r, n));
        foreach (var g in rows.GroupBy(r => (S(r, "way"), S(r, "people"))))
        {
            Console.WriteLine($"{g.Key.Item1} by {g.Key.Item2}: {g.Count()}; ends {string.Join(", ", g.GroupBy(r => S(r, "end")).Select(e => $"{e.Key} {e.Count()}"))}");
            foreach (string n in new[] { "up_s", "up_m", "tugs", "lies_high", "knock1_s", "knocks", "taken_s", "there_s", "walk_m", "seen_after_m", "end_away", "bare30" })
            {
                var v = g.Where(r => V(r, n) >= 0.0).Select(r => V(r, n)).OrderBy(x => x).ToList();
                if (v.Count == 0 || v[^1] == 0.0) continue;
                Console.WriteLine($"  {n}: {v.Count}, least {v[0]:0.#}, a quarter {Q(v, 0.25):0.#}, half {Q(v, 0.5):0.#}, nine in ten {Q(v, 0.9):0.#}, most {v[^1]:0.#}");
            }
            foreach (var r in g.Where(r => S(r, "end") is "taken" or "going round" || S(r, "way") == "heaved" && S(r, "end") != "up").Take(12)) Console.WriteLine("  look: " + string.Join(",", r));
        }
        var warned = rows.Where(r => S(r, "way") == "left" && V(r, "taken_s") >= 0.0).Select(r => V(r, "taken_s") - V(r, "knock1_s")).OrderBy(x => x).ToList();
        if (warned.Count > 0) Console.WriteLine($"from the first knock till the sea has her: least {warned[0]:0} s, half {Q(warned, 0.5):0}, most {warned[^1]:0}");
    }

    static double Q(List<double> v, double q) => v[(int)(q * (v.Count - 1))];
}
