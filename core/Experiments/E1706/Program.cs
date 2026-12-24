// Ordinary storms over home (#1706), counted: `fronts <from> <to> <evenings>` lists the fronts that cross the home village on each seed; `count <from> <to> <evenings>` the storms chosen of them (StormsAtHome), when the first, how far apart, how long; `sea <from> <to>` what a boat off home can do about one (AtSea).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class E1706Program
{
    public static int Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        int from = int.Parse(args[1]), to = int.Parse(args[2]);
        if (args[0] == "sea") return AtSea.Say(from, to);
        double hours = double.Parse(args[3]) * 3.0;
        if (args[0] == "count") return Count(from, to, double.Parse(args[3]));
        var said = new string[to - from + 1];
        Parallel.For(from, to + 1, seed =>
        {
            var pace = PaceSettings.Default;
            var home = IslandsSeen.Home(seed).Village;
            var s = new WeatherCells.Systems();
            var all = new List<string>();
            var was = new Dictionary<int, float>();
            for (double t = 0; t < hours * 3600.0; t += 30.0)
            {
                WeatherCells.Pressures(seed, pace.Weather(t), pace, home, s, 1000f);
                var now = new Dictionary<int, float>();
                for (int i = 0; i < s.lowCount; i++)
                {
                    var low = s.lows[i];
                    int id = (int)(low.wobbleWarm * 100000f);
                    WeatherCells.Lines(low, home - low.at, s.ahead, s.right, out float sw, out float dw, out float sc, out float dc);
                    foreach (var (k, along, off) in new[] { (0, sw, dw), (1, sc, dc) })
                    {
                        int key = id * 2 + k;
                        if (was.TryGetValue(key, out float b) && b > 0f && off <= 0f && low.depth > 0.4f && along > -5000f && along < 75000f && id != 0)
                            all.Add($"{(k == 0 ? "W" : "C")}{t / 60:0}@{pace.HourAt(t, 0f, home):0}h s{along / 1000f:0} d{low.depth:0.00}");
                        now[key] = off;
                    }
                }
                was = now;
            }
            said[seed - from] = $"{seed}: {all.Count}: {string.Join(", ", all)}";
        });
        foreach (var l in said) Console.WriteLine(l);
        return 0;
    }

    static int Count(int from, int to, double evenings)
    {
        double all = evenings * 3.0 * 3600.0;
        var firsts = new List<double>();
        var gaps = new List<double>();
        var many = new List<int>();
        var lasts = new List<double>();
        for (int seed = from; seed <= to; seed++)
        {
            var pace = PaceSettings.Default;
            pace[StormsAtHome.On] = 1f;
            var fronts = StormsAtHome.Until(seed, pace, all).Where(f => f.overheadAt < all).ToArray();
            var s = new WeatherCells.Systems();
            var home = StormsAtHome.Village(seed);
            float before = 0f, after = 0f;
            foreach (var f in fronts)
            {
                double w = StormsAtHome.WorldOf(f.overheadAt, pace);
                before = Mathf.Max(before, WeatherAhead.At(seed, home, w - 8.0, pace, 0f, 15f, s).storm);
                after = Mathf.Max(after, 1f - WeatherAhead.At(seed, home, w + 8.0, pace, 0f, 15f, s).storm);
            }
            Console.WriteLine($"{seed,2}: {fronts.Length}: {string.Join(", ", fronts.Select(f => $"{f.overheadAt / 60.0:0} min ({pace.HourAt(StormsAtHome.WorldOf(f.overheadAt, pace), 0f, home):0.0} h, {f.Over / 60f:0.0} min, {(f.cold ? "cold" : "warm")}, size {f.size:0.00}, {(f.overheadAt - f.crosses) / 60.0:0} min off its front)"))}; storm 8 s before {before:0.00}, 8 s after {1f - after:0.00}");
            many.Add(fronts.Length);
            firsts.Add(fronts.Length > 0 ? fronts[0].overheadAt / 60.0 : all / 60.0);
            for (int i = 1; i < fronts.Length; i++) gaps.Add((fronts[i].overheadAt - fronts[i - 1].overheadAt) / 60.0);
            lasts.AddRange(fronts.Select(f => (double)f.Over / 60.0));
        }
        void Said(string what, List<double> v)
        {
            v.Sort();
            Console.WriteLine($"{what}: least {v[0]:0.0}, middle {v[v.Count / 2]:0.0}, nine in ten under {v[(int)(v.Count * 0.9)]:0.0}, most {v[^1]:0.0}");
        }
        Console.WriteLine($"{to - from + 1} worlds, {evenings} evenings of three hours: {many.Min()} to {many.Max()} a world, {many.Average():0.0} on the mean, one in {evenings / many.Average():0.0} evenings");
        Said("the first, minutes in", firsts);
        Console.WriteLine($"worlds with one in the first evening {firsts.Count(f => f < 180)}, the second {firsts.Count(f => f < 360)}, the third {firsts.Count(f => f < 540)}");
        Said("between two, minutes", gaps);
        Said("over the village, minutes", lasts);
        return 0;
    }
}
