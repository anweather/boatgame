using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// #1612's measure: #1285's crew at sixteen places of the open sea, asked only how long before each front's line it first feels or sees something, with and without the wind getting up ahead of a cold front; how strong the squall is; and how often a wind level's rise comes with no cold front behind it. Run: dotnet run -c Release --project core/Experiments/E1612 -- [days] [seeds] [levels the wind gets up by, one or more].
public static class Program
{
    const double Begin = 3600.0, Ahead = 900.0;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static double At(IEnumerable<double> values, double share)
    {
        var v = values.OrderBy(x => x).ToList();
        if (v.Count == 0) return double.NaN;
        double at = share * (v.Count - 1);
        int lo = (int)at, hi = Math.Min(lo + 1, v.Count - 1);
        return v[lo] + (v[hi] - v[lo]) * (at - lo);
    }

    static Vector2[] Places() => (from km in new[] { 25f, 50f }
        from k in Enumerable.Range(0, 8)
        let a = (k * 45f + (km > 30f ? 22.5f : 0f)) * Mathf.Deg2Rad
        select World.HomeCentre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * km * 1000f).ToArray();

    sealed class Rises
    {
        public int all, front, fog, storm;
        public double hours;
    }

    static Rises RisesAt(Watch w, PaceSettings pace, double since, double until)
    {
        var s = new WeatherCells.Systems();
        var r = new Rises { hours = (until - since) / 3600.0 };
        var level = new Queue<(double t, float level)>();
        bool was = false;
        for (double t = since; t <= until; t += 60.0)
        {
            WeatherCells.Now(FrontRead.Seed, pace.Weather(t), pace, w.place, s, WeatherAhead.Near);
            float now = WeatherCells.Strength(WeatherCells.Wind(FrontRead.Seed, w.place, s, out float still, out _).magnitude);
            while (level.Count > 0 && level.Peek().t < t - 301.0) level.Dequeue();
            bool rises = level.Count > 0 && now - level.Min(x => x.level) >= 1f;
            if (rises && !was)
            {
                r.all++;
                if (w.fronts.Any(f => f.cold && f.t > t - 60.0 && f.t < t + Ahead)) r.front++;
                else if (WeatherCells.StormAt(w.place, s) > 0.1f) r.storm++;
                else if (Fog.At(FrontRead.Seed, w.place, pace.Weather(t - 300.0), pace).ease > 0.1f || Calm.At(FrontRead.Seed, w.place, pace.Weather(t - 300.0), pace, 0f, s) > 0.1f) r.fog++;
            }
            was = rises;
            level.Enqueue((t, now));
        }
        return r;
    }

    static double Alone(Watch.Front f)
    {
        int end = f.at.Of(f.t) - 1, back = Glass.Set.Back;
        bool Shows(int k) => k - f.first >= back && k - f.first < f.seen.Length && FromDeck.Changed(f.seen[k - f.first].wind, f.seen[k - f.first - back].wind);
        for (int k = f.start; k <= end; k++)
            if (Shows(k) && Shows(k + 1) && Shows(k + 2)) return (f.t - f.at.At(k)) / 60.0;
        return 0.0;
    }

    static double StaysRound(List<Watch.Front> fronts, double after, PaceSettings pace)
    {
        var g = fronts.Where(f => f.cold && f.depth >= 0.5f).ToList();
        int held = 0;
        Parallel.ForEach(g, f =>
        {
            var s = new WeatherCells.Systems();
            WeatherCells.Now(f.at.seed, pace.Weather(f.t + after), pace, f.at.place, s, WeatherAhead.Near);
            if (Vector2.Angle(WeatherCells.Wind(f.at.seed, f.at.place, s), WeatherCells.Unbelted(f.at.seed, f.at.place, s)) <= 30f) System.Threading.Interlocked.Increment(ref held);
        });
        return (double)held / g.Count;
    }

    static float Squall(Watch.Front f, PaceSettings pace)
    {
        var s = new WeatherCells.Systems();
        float most = 0f;
        for (double t = f.t - 60.0; t <= f.t + 60.0; t += 10.0)
        {
            WeatherCells.Now(FrontRead.Seed, pace.Weather(t), pace, f.at.place, s);
            most = Mathf.Max(most, WeatherCells.Wind(FrontRead.Seed, f.at.place, s).magnitude);
        }
        return most;
    }

    public static void Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = Inv;
        double days = args.Length > 0 ? double.Parse(args[0], Inv) : 240.0;
        var seeds = (args.Length > 1 ? args[1] : "1,2,3").Split(',').Select(s => int.Parse(s, Inv)).ToArray();
        var ups = args.Length > 2 ? args.Skip(2).Select(a => float.Parse(a, Inv)).ToArray() : new[] { 0f, FrontSqualls.GetsUp.byDefault };
        var some = new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount };
        foreach (float up in ups)
        {
            var pace = PaceSettings.Default;
            pace[FrontSqualls.GetsUp] = up;
            var fronts = new List<Watch.Front>();
            var squalls = new List<double>();
            var rises = new Rises();
            foreach (int seed in seeds)
            {
                FrontRead.Seed = seed;
                double since = Begin + Watch.LookBack, until = since + days * pace.DaySeconds;
                var places = Places();
                var watches = new Watch[places.Length];
                Parallel.For(0, places.Length, some, i => watches[i] = Watch.Keep("", places[i], Begin, until + Watch.LookBack - Begin, pace));
                var these = watches.SelectMany(w => w.fronts).Where(f => f.t >= since && f.t <= until).ToList();
                Parallel.ForEach(these, some, f => f.at.Judge(f, pace));
                var strong = new double[these.Count];
                Parallel.For(0, these.Count, some, i => strong[i] = these[i].cold ? Squall(these[i], pace) : double.NaN);
                squalls.AddRange(strong.Where(v => !double.IsNaN(v)));
                var each = new Rises[watches.Length];
                Parallel.For(0, watches.Length, some, i => each[i] = RisesAt(watches[i], pace, since, until));
                foreach (var r in each)
                {
                    rises.all += r.all;
                    rises.front += r.front;
                    rises.storm += r.storm;
                    rises.fog += r.fog;
                    rises.hours += r.hours;
                }
                fronts.AddRange(these);
            }
            Console.WriteLine($"the wind gets up by {up} levels; {days} days, seeds {string.Join(",", seeds)}");
            foreach (bool cold in new[] { true, false })
            {
                var g = fronts.Where(f => f.cold == cold && (!cold || f.window >= 5.0)).ToList();
                foreach (var (name, of) in new (string, Func<Watch.Front, double>)[] { ("by day", f => f.day), ("dark", f => f.night), ("in fog", f => f.felt), ("as it was", f => f.real), ("the wind alone, whatever else changed it", Alone) })
                    Console.WriteLine($"  {(cold ? "cold" : "warm")} {g.Count}, {name}: under a minute {100.0 * g.Count(f => of(f) < 1.0) / g.Count:0.0}%, middle {At(g.Select(of), 0.5):0.0} min, tenth {At(g.Select(of), 0.1):0.0}");
                if (cold) Console.WriteLine($"  cold, all {fronts.Count(f => f.cold)} (those close behind the front before them too): middle, dark {At(fronts.Where(f => f.cold).Select(f => f.night), 0.5):0.0} min, in fog {At(fronts.Where(f => f.cold).Select(f => f.felt), 0.5):0.0}");
                if (!cold || !args.Contains("0") && up <= 0f) continue;
                foreach (var f in g.Where(f => f.felt < 1.0).Take(12))
                    Console.WriteLine($"    missed: depth {f.depth:0.00} along {f.along / 1000f:0} km window {f.window:0}; wind m/s by half minute from 12 min: " + string.Join(" ", f.seen.Skip(Math.Max(0, f.at.Of(f.t) - 25 - f.first)).Where((x, i) => i % 2 == 0).Select(x => $"{x.wind.magnitude:0.0}@{Mathf.Repeat(Mathf.Atan2(-x.wind.x, -x.wind.y) * Mathf.Rad2Deg, 360f):0}{(x.storm > 0.1f ? "s" : "")}{(x.still > 0.05f ? "f" : "")}")));
            }
            Console.WriteLine($"  after a cold front of a low half as deep as a full one or more, the wind within 30 degrees of the weather's own, 3, 10 and 20 minutes behind it: {string.Join(", ", new[] { 180.0, 600.0, 1200.0 }.Select(d => $"{100.0 * StaysRound(fronts, d, pace):0}%"))}");
            Console.WriteLine($"  the wind at its most within a minute of a cold front: middle {At(squalls, 0.5):0.0} m/s, nine tenths under {At(squalls, 0.9):0.0}, most {squalls.Max():0.0}");
            Console.WriteLine($"  a rise of a wind level in five minutes: once in {rises.hours / rises.all:0.0} hours; with a cold front within 15 minutes {100.0 * rises.front / rises.all:0}%, a storm there {100.0 * rises.storm / rises.all:0}%, after a calm or a fog {100.0 * rises.fog / rises.all:0}%, none of these {100.0 * (rises.all - rises.front - rises.storm - rises.fog) / rises.all:0}%");
        }
    }
}
