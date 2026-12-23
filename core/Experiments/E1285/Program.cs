using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1285: when would a weather glass a crew holds tell of a front, against the first sign the crew's own eyes and skin have of it by day, at night, in fog and as the hour and the cloud really were, and how often does the glass fall with no front behind it; at sixteen places of the open sea in three seeds' weather, and at the nine passages #1284 traced.
public static class Program
{
    const double Begin = 3600.0, OrdinaryEvery = 7200.0, Hour = 3600.0;
    const int Threads = 6, FirstDays = 60;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly StringBuilder Out = new();

    static readonly (string name, Func<Watch.Front, double> of)[] Others =
    {
        ("by day, the storms' cloud taken away", f => f.alone),
        ("by day, the cloud as it was", f => f.day),
        ("at night, no moon", f => f.night),
        ("in fog: only what is felt", f => f.felt),
        ("as it really was", f => f.real),
        ("as it really was, the storms' cloud taken away", f => f.realNoStorms),
        ("as it really was, a sign that must last 3 minutes", f => f.realLongLook),
    };

    sealed class Run
    {
        public string name;
        public Watch[] watches;
        public double since, until;
        public List<Watch.Front> fronts;
        public List<Watch.Fall> falls;
        public List<Watch.Came> ordinary = new();

        public double Hours => (until - since) / Hour * watches.Length;
    }

    static void Line(string s = "")
    {
        Out.AppendLine(s);
        Console.WriteLine(s);
    }

    static string N(double v, string form = "0") => v.ToString(form, Inv);

    static string Pct(int part, int of) => of == 0 ? "-" : $"{100.0 * part / of:0}%";

    static double At(IEnumerable<double> values, double share)
    {
        var v = values.OrderBy(x => x).ToList();
        if (v.Count == 0) return double.NaN;
        double at = share * (v.Count - 1);
        int lo = (int)at, hi = Math.Min(lo + 1, v.Count - 1);
        return v[lo] + (v[hi] - v[lo]) * (at - lo);
    }

    static string Middle(IEnumerable<double> values, string form = "0.0") => N(At(values, 0.5), form);

    static string Half(IEnumerable<double> values) => $"{N(At(values, 0.25), "0.0")} to {N(At(values, 0.75), "0.0")}";

    static List<(string name, Vector2 at)> Places()
    {
        var list = new List<(string, Vector2)>();
        foreach (float km in new[] { 25f, 50f })
            for (int k = 0; k < 8; k++)
            {
                float a = k * 45f + (km > 30f ? 22.5f : 0f);
                list.Add(($"{km:0} km at {a:0.#}", World.HomeCentre + new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad)) * km * 1000f));
            }
        return list;
    }

    static Run Keep(int seed, int days, PaceSettings pace, ParallelOptions some)
    {
        FrontRead.Seed = seed;
        double span = days * pace.DaySeconds, since = Begin + Watch.LookBack;
        var places = Places();
        var r = new Run { name = $"seed {seed}", watches = new Watch[places.Count], since = since, until = since + span };
        Parallel.For(0, places.Count, some, i => r.watches[i] = Watch.Keep(places[i].name, places[i].at, Begin, Watch.LookBack + span + Watch.LookBack, pace));
        r.fronts = r.watches.SelectMany(w => w.fronts).Where(f => f.t >= r.since && f.t <= r.until).ToList();
        Parallel.ForEach(r.fronts, some, f => f.at.Judge(f, pace));
        r.falls = r.watches.SelectMany(w => w.FallsOf(Glass.Set, r.since, r.until)).ToList();
        Parallel.ForEach(r.falls, some, f => f.came = f.at.CameAfter(f.from, pace));
        var moments = new List<(Watch w, double t)>();
        foreach (var w in r.watches)
            for (double t = r.since; t < r.until; t += OrdinaryEvery)
                if (w.FrontWithin(t, Watch.Behind) == null && !Glass.Fallen(w.hpa, w.Of(t), Glass.Set)) moments.Add((w, t));
        var came = new Watch.Came[moments.Count];
        Parallel.For(0, moments.Count, some, i => came[i] = moments[i].w.CameAfter(moments[i].t, pace));
        r.ordinary.AddRange(came);
        return r;
    }

    static Run Part(Run r, int days, PaceSettings pace)
    {
        double until = r.since + days * pace.DaySeconds;
        return new Run { name = $"{r.name}, its first {days} days (the first run)", watches = r.watches, since = r.since, until = until, fronts = r.fronts.Where(f => f.t <= until).ToList(), falls = r.falls.Where(f => f.from <= until).ToList() };
    }

    public static void Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = Inv;
        string folder = args.Length > 0 ? args[0] : "docs/research/experiments/1285-weather-glass";
        int days = args.Length > 1 ? int.Parse(args[1], Inv) : 240;
        var seeds = (args.Length > 2 ? args[2] : "1,2,3").Split(',').Select(s => int.Parse(s, Inv)).ToArray();
        Directory.CreateDirectory(folder);
        var pace = PaceSettings.Default;
        var some = new ParallelOptions { MaxDegreeOfParallelism = Threads };
        FrontRead.Seed = 1;
        var picked = FrontRead.PickedBefore(pace);
        string check = FrontRead.CheckTraces(picked, pace, "docs/research/experiments/1284-front-sequence");
        var nine = Nine(picked, pace, some);
        var runs = seeds.Select(s => Keep(s, days, pace, some)).ToList();

        Line("# #1285: the numbers");
        Line();
        Line($"Made by `dotnet run -c Release --project core/Experiments/E1285 -- {folder} {days} {string.Join(",", seeds)}`. The default pace; {Places().Count} places of the open sea 25 and 50 km round home, {days} days of the pace ({N(days * pace.DaySeconds / Hour, "0")} hours of play) at each, in each seed's weather; a reading every {Glass.Step} s. The glass turns {Glass.DegreesPerHpa:0} degrees to a hPa, and tells when the needle has fallen {Glass.Set}. Minutes are of play.");
        Line();
        Line(check);
        Line();
        Bar(runs, pace);
        var fronts = runs.SelectMany(r => r.fronts).ToList();
        Warnings(fronts);
        Falls(runs);
        AfterTheFront(runs);
        Storms(runs);
        Rules(runs, fronts);
        Traced(nine);
        Passages(Path.Combine(folder, "passages.csv"), runs);
        File.WriteAllText(Path.Combine(folder, "numbers.md"), Out.ToString().Replace("\r\n", "\n"));
        Charts.RoundAFront(Path.Combine(folder, "round-a-front.png"), fronts);
        Charts.Warnings(Path.Combine(folder, "warnings.png"), fronts);
        Charts.Dials(Path.Combine(folder, "dial.png"), fronts);
        if (args.Length <= 3) return;
        Directory.CreateDirectory(args[3]);
        foreach (var f in nine) Samples(Path.Combine(args[3], $"{f.at.name.Replace(", ", "-").Replace(" ", "")}-{(f.cold ? "cold" : "warm")}.csv"), f);
    }

    static string Sooner(List<Watch.Front> g, Func<Watch.Front, double> of) => Pct(g.Count(f => f.Told - of(f) >= 5.0), g.Count);

    static void Bar(List<Run> runs, PaceSettings pace)
    {
        Line("## Against the bar");
        Line();
        Line("The share of passages in which the glass told 5 minutes or more before the crew's first other sign, and the share of its falls with a front behind them within 30 minutes.");
        Line();
        Line("| weather | fronts (of lows) | warm, at night | warm, in fog | cold, at night | cold, in fog | both kinds, as it really was | falls | with a front behind |");
        Line("|---|---|---|---|---|---|---|---|---|");
        void Row(string name, List<Watch.Front> fronts, List<Watch.Fall> falls, int lows)
        {
            var warm = fronts.Where(f => !f.cold).ToList();
            var cold = fronts.Where(f => f.cold).ToList();
            Line($"| {name} | {fronts.Count} ({lows}) | {Sooner(warm, f => f.night)} | {Sooner(warm, f => f.felt)} | {Sooner(cold, f => f.night)} | {Sooner(cold, f => f.felt)} | {Sooner(fronts, f => f.real)} | {falls.Count} | {Pct(falls.Count(f => f.front != null), falls.Count)} |");
        }
        int Lows(Run r) => r.fronts.Select(f => f.low).Distinct().Count();
        var first = Part(runs[0], FirstDays, pace);
        Row(first.name, first.fronts, first.falls, Lows(first));
        foreach (var r in runs) Row(r.name, r.fronts, r.falls, Lows(r));
        Row("**all together**", runs.SelectMany(r => r.fronts).ToList(), runs.SelectMany(r => r.falls).ToList(), runs.Sum(Lows));
        Line();
        double hours = runs.Sum(r => r.Hours);
        int fronts = runs.Sum(r => r.fronts.Count), helped = runs.Sum(r => r.fronts.Count(f => f.Told - f.real >= 5.0)), falls = runs.Sum(r => r.falls.Count), bare = runs.Sum(r => r.falls.Count(f => f.front == null));
        Line($"At one place: a front in {N(hours / fronts, "0.0")} hours of play; the glass ahead of the crew's own signs by 5 minutes or more, as it really was, once in {N(hours / helped, "0.0")}; a fall in {N(hours / falls, "0.0")}, and a fall with no front behind it in {N(hours / bare, "0.0")}.");
        Line();
        Line($"Were the storms' cloud kept out of a front's sky (#1284's first finding), the share for both kinds as it really was would be {Sooner(runs.SelectMany(r => r.fronts).ToList(), f => f.realNoStorms)}, not {Sooner(runs.SelectMany(r => r.fronts).ToList(), f => f.real)}.");
        Line();
    }

    static void Warnings(List<Watch.Front> fronts)
    {
        Line("## The warning each gives");
        Line();
        Line("Minutes before the front's line crosses; a front nothing told of counts as 0. Each row but the glass's is the crew's first other sign: the sky's in that light or what is felt, whichever came first.");
        foreach (bool cold in new[] { false, true })
        {
            var g = fronts.Where(f => f.cold == cold).ToList();
            Line();
            Line($"### {(cold ? "Cold" : "Warm")} fronts ({g.Count})");
            Line();
            Line("| | told of | median warning | the middle half | the glass sooner by, median | sooner by 5 minutes or more | later by 5 or more |");
            Line("|---|---|---|---|---|---|---|");
            Line($"| **the glass** | {Pct(g.Count(f => f.Told > 0), g.Count)} | {Middle(g.Select(f => f.Told))} | {Half(g.Select(f => f.Told))} | | | |");
            foreach (var (name, of) in Others)
                Line($"| {name} | {Pct(g.Count(f => of(f) > 0), g.Count)} | {Middle(g.Select(of))} | {Half(g.Select(of))} | {Middle(g.Select(f => f.Told - of(f)), "+0.0;-0.0;0.0")} | {Sooner(g, of)} | {Pct(g.Count(f => f.Told - of(f) <= -5.0), g.Count)} |");
        }
        Line();
        Line("### Warm fronts, by how far out along the front the crew stands");
        Line();
        Line("| from the low's middle | fronts | the glass, median | by day | at night, no moon | the glass sooner by 5 minutes or more than in fog | than as it really was |");
        Line("|---|---|---|---|---|---|---|");
        for (float km = 0f; km < 60f; km += 15f)
        {
            var g = fronts.Where(f => !f.cold && f.along >= km * 1000f && f.along < (km + 15f) * 1000f).ToList();
            Line($"| {km:0} to {km + 15f:0} km | {g.Count} | {Middle(g.Select(f => f.Told))} | {Middle(g.Select(f => f.day))} | {Middle(g.Select(f => f.night))} | {Sooner(g, f => f.felt)} | {Sooner(g, f => f.real)} |");
        }
        Line();
        Line($"Of the {N(fronts.Average(f => f.window), "0")} minutes looked at before a front, {N(fronts.Average(f => f.darkMinutes), "0")} were dark with no moon, {N(fronts.Average(f => f.foggedMinutes), "0")} had fog that hid the sky, and in {N(fronts.Average(f => f.shutMinutes), "0")} a deck of low cloud lay overhead.");
        Line();
    }

    static void Falls(List<Run> runs)
    {
        var falls = runs.SelectMany(r => r.falls).ToList();
        var bare = falls.Where(f => f.front == null).ToList();
        var ordinary = runs.SelectMany(r => r.ordinary).ToList();
        Line("## The glass's falls, and what was behind them");
        Line();
        Line($"{falls.Count} falls; the needle fell {Middle(falls.Select(f => (double)f.hpa))} hPa in all at the median, over {Middle(falls.Select(f => (f.to - f.from) / 60.0 + Glass.Set.look), "0")} minutes.");
        Line();
        Line("| behind it, within 30 minutes | falls | share |");
        Line("|---|---|---|");
        void Row(string what, int n) => Line($"| {what} | {n} | {Pct(n, falls.Count)} |");
        Row("a warm front", falls.Count(f => f.front is { cold: false }));
        Row("a cold front", falls.Count(f => f.front is { cold: true }));
        Row("**no front**", bare.Count);
        Row("no front, but one within the hour", bare.Count(f => f.at.FrontWithin(f.from, Hour) != null));
        Row("no front, but a low passing within 60 km", bare.Count(f => f.nearestLow < 60000f));
        Row("no front and no low so near", bare.Count(f => f.nearestLow >= 60000f));
        Line();
        Line("What came in the half hour after a fall, and after an ordinary moment (one every 2 hours at each place, the glass not falling and no front within the half hour):");
        Line();
        Line("| | the wind up a level or more | a low's or a front's rain | a storm of its own | none of the three |");
        Line("|---|---|---|---|---|");
        void Came(string what, List<Watch.Came> g) => Line($"| {what} ({g.Count}) | {Pct(g.Count(c => c.wind), g.Count)} | {Pct(g.Count(c => c.rain), g.Count)} | {Pct(g.Count(c => c.storm), g.Count)} | {Pct(g.Count(c => c.Nothing), g.Count)} |");
        Came("a fall with a front behind it", falls.Where(f => f.front != null).Select(f => f.came).ToList());
        Came("a fall with no front", bare.Select(f => f.came).ToList());
        Came("an ordinary moment", ordinary);
        Line();
    }

    static void AfterTheFront(List<Run> runs)
    {
        var cold = runs.SelectMany(r => r.fronts).Where(f => f.cold).ToList();
        var warm = runs.SelectMany(r => r.fronts).Where(f => !f.cold).ToList();
        var jumps = cold.Where(f => !double.IsNaN(f.jump)).ToList();
        int rises = 0, right = 0;
        foreach (var r in runs)
            foreach (var w in r.watches)
                foreach (var (a, _) in Glass.Rises(w.hpa, Glass.Set))
                {
                    double t = w.At(a);
                    if (t < r.since || t > r.until) continue;
                    rises++;
                    if (w.fronts.Any(f => f.cold && f.t <= t && f.t > t - Watch.JumpWithin)) right++;
                }
        Line("## The jump behind the cold front, and the wait for it");
        Line();
        Line($"The needle rose 2 hPa in 5 minutes within a quarter of an hour behind {Pct(jumps.Count, cold.Count)} of the {cold.Count} cold fronts, {Middle(jumps.Select(f => f.jump))} minutes after the line at the median. It rose so {rises} times in all, and {Pct(right, rises)} of those had a cold front just gone by.");
        var waits = warm.Select(f => f.at.fronts.FirstOrDefault(c => c.cold && c.low.Equals(f.low) && c.t > f.t && c.t <= f.t + 1.5 * Hour)).Zip(warm, (c, f) => c == null ? double.NaN : (c.t - f.t) / 60.0).ToList();
        var came = waits.Where(v => !double.IsNaN(v)).ToList();
        Line($"After a warm front its own cold front followed at that place within an hour and a half {Pct(came.Count, warm.Count)} of the time, {Middle(came, "0")} minutes later at the median (the middle half {Half(came)}).");
        int led = cold.Count(f => f.at.fronts.Any(w => !w.cold && w.low.Equals(f.low) && w.t < f.t && w.t >= f.t - 1.5 * Hour));
        var apart = cold.Where(f => f.window >= 5.0).ToList();
        Line($"{Pct(led, cold.Count)} of the cold fronts had their own warm front go by first; {Pct(cold.Count - apart.Count, cold.Count)} of all cold fronts came so soon behind the front before them that no sign could be told apart. Of the other {apart.Count}, {Pct(apart.Count(f => f.night < 1.0), apart.Count)} gave under a minute's notice of their own on a night with no moon, {Pct(apart.Count(f => f.felt < 1.0), apart.Count)} in fog and {Pct(apart.Count(f => f.day < 1.0), apart.Count)} by day; with the glass in hand it was {Pct(apart.Count(f => Math.Max(f.night, f.Told) < 1.0), apart.Count)}, {Pct(apart.Count(f => Math.Max(f.felt, f.Told) < 1.0), apart.Count)} and {Pct(apart.Count(f => Math.Max(f.day, f.Told) < 1.0), apart.Count)}.");
        Line();
    }

    static void Storms(List<Run> runs)
    {
        int storms = 0, told = 0, moments = 0, toldAny = 0, back = (int)(Watch.Behind / Glass.Step);
        foreach (var r in runs)
            foreach (var w in r.watches)
            {
                int first = w.Of(r.since), last = w.Of(r.until), lastTold = -back - 1;
                for (int k = Glass.Set.Back + 2; k <= last; k++)
                {
                    if (Glass.Tells(w.hpa, k, Glass.Set)) lastTold = k;
                    if (k < first) continue;
                    bool lately = lastTold >= 0 && k - lastTold <= back;
                    moments++;
                    if (lately) toldAny++;
                    if (!w.storm[k] || w.storm[k - 1]) continue;
                    storms++;
                    if (lately) told++;
                }
            }
        Line("## Storms");
        Line();
        Line($"{storms} storms came overhead, one in {N(runs.Sum(r => r.Hours) / storms, "0.0")} hours of play at a place. The glass had been falling in the half hour before {Pct(told, storms)} of them; it had at {Pct(toldAny, moments)} of all moments, storm or none.");
        Line();
    }

    static void Rules(List<Run> runs, List<Watch.Front> fronts)
    {
        Line("## Had the fall a crew sees been another");
        Line();
        Line("| the needle must fall | warm fronts told of | median warning | sooner by 5 than at night | than in fog | cold fronts told of | sooner by 5 than at night | than in fog | both kinds, as it really was | falls | with a front behind |");
        Line("|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (var rule in Glass.Tried)
        {
            var falls = runs.SelectMany(r => r.watches.SelectMany(w => w.FallsOf(rule, r.since, r.until))).ToList();
            string By(List<Watch.Front> g, Func<Watch.Front, double> of) => Pct(g.Count(f => f.glass[rule] - of(f) >= 5.0), g.Count);
            string Kind(bool cold)
            {
                var g = fronts.Where(f => f.cold == cold).ToList();
                return $"{Pct(g.Count(f => f.glass[rule] > 0), g.Count)} | {(cold ? "" : Middle(g.Select(f => f.glass[rule])) + " | ")}{By(g, f => f.night)} | {By(g, f => f.felt)}";
            }
            Line($"| {rule}{(rule.Equals(Glass.Set) ? " **(the bar's)**" : "")} | {Kind(false)} | {Kind(true)} | {By(fronts, f => f.real)} | {falls.Count} | {Pct(falls.Count(f => f.front != null), falls.Count)} |");
        }
        Line();
    }

    static List<Watch.Front> Nine(List<FrontRead.Picked> picked, PaceSettings pace, ParallelOptions some)
    {
        var found = new List<Watch.Front>[picked.Count];
        Parallel.For(0, picked.Count, some, i =>
        {
            var p = picked[i];
            double from = Math.Max(0.0, p.peak - FrontRead.TraceBefore - Watch.LookBack);
            var w = Watch.Keep($"low {p.low}, {p.km:0} km", p.place, from, p.peak + FrontRead.TraceAfter - from, pace);
            found[i] = w.fronts.Where(f => f.low.Equals(p.id)).ToList();
            foreach (var f in found[i]) w.Judge(f, pace);
        });
        return found.SelectMany(x => x).ToList();
    }

    static void Traced(List<Watch.Front> nine)
    {
        Line("## The nine passages #1284 traced");
        Line();
        Line("Its three lone, deep lows, 15, 30 and 45 km to the right of their tracks; minutes of warning.");
        Line();
        Line("| passage | front | the glass | by day, the storms' cloud taken away | by day | at night, no moon | in fog | as it really was |");
        Line("|---|---|---|---|---|---|---|---|");
        foreach (var f in nine)
            Line($"| {f.at.name} | {(f.cold ? "cold" : "warm")} | {N(f.Told, "0.0")} | {N(f.alone, "0.0")} | {N(f.day, "0.0")} | {N(f.night, "0.0")} | {N(f.felt, "0.0")} | {N(f.real, "0.0")} |");
        Line();
    }

    static void Samples(string path, Watch.Front f)
    {
        var o = new StringBuilder("minutes_to_front,line_km,hPa,fell_in_5_min,told,by_day_no_storms,by_day,at_night,felt,as_it_was,dark,moonlit,fog_hides,low_cloud,storm,still,wind,wind_from,wind_without,wind_without_from\n");
        static float From(Vector2 w) => Mathf.Repeat(Mathf.Atan2(-w.x, -w.y) * Mathf.Rad2Deg, 360f);
        static string B(bool v) => v ? "1" : "0";
        for (int k = f.start; k < f.first + f.seen.Length; k++)
        {
            var s = f.seen[k - f.first];
            float fell = Glass.Needle(f.at.hpa, k - Glass.Set.Back) - Glass.Needle(f.at.hpa, k);
            o.Append(string.Join(",", N((f.t - f.at.At(k)) / 60.0, "0.0"), N(s.line / 1000f, "0.0"), N(f.at.hpa[k], "0.00"), N(fell, "0.00"), B(Glass.Fallen(f.at.hpa, k, Glass.Set)), B(s.alone), B(s.day), B(s.dark), B(FromDeck.Felt(s, f.seen[k - f.first - Glass.Set.Back])), B(s.real),
                B(s.night), B(s.moonlit), B(s.fogged), B(s.shut), N(s.storm, "0.00"), N(s.still, "0.00"), N(s.wind.magnitude, "0.0"), N(From(s.wind)), N(s.windWithout.magnitude, "0.0"), N(From(s.windWithout)))).Append('\n');
        }
        File.WriteAllText(path, o.ToString());
    }

    static void Passages(string path, List<Run> runs)
    {
        var o = new StringBuilder("seed,place,front,weather_s,low_depth,along_km,window_min,glass_min,day_no_storms_min,day_min,night_min,felt_min,as_it_was_min,dark_min,fogged_min,low_cloud_min\n");
        foreach (var r in runs)
            foreach (var f in r.fronts.OrderBy(f => f.t))
                o.Append(string.Join(",", f.at.seed, f.at.name, f.cold ? "cold" : "warm", N(f.t), N(f.depth, "0.00"), N(f.along / 1000f, "0.0"), N(f.window, "0.0"), N(f.Told, "0.0"), N(f.alone, "0.0"), N(f.day, "0.0"), N(f.night, "0.0"), N(f.felt, "0.0"), N(f.real, "0.0"),
                    N(f.darkMinutes, "0.0"), N(f.foggedMinutes, "0.0"), N(f.shutMinutes, "0.0"))).Append('\n');
        File.WriteAllText(path, o.ToString());
    }
}
