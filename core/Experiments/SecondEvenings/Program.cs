// The evenings from the second to the tenth, played by the same crews as the way to the ship (../EveningsToTheShip), who play on when she is ordered: `worlds <from> <to> <every>` lays each seed's sea for 90 km round home into the cache; `keep <folder> <from> <to> <every> [rules]` plays the numbered rules (Rules, below) and keeps a file a seed and rule; `kept <folder> <from> <to> [rules]` sets them side by side; `evening <folder> <seed> <rule> <crew> <1|2> <evening>` prints one evening as it went; `dull <folder> <from> <to> <rule>` lists the dull ones, a line each.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

public static class Program
{
    static readonly JsonSerializerOptions Written = new() { IncludeFields = true, IgnoreReadOnlyProperties = true, NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals, PreferredObjectCreationHandling = JsonObjectCreationHandling.Populate };

    static readonly PaceSettings Weather = FogLeftOut();

    static PaceSettings FogLeftOut()
    {
        var pace = PaceSettings.Default;
        pace[Fog.FogDays] = 0f;
        return pace;
    }

    static WayRules Game(string name, Action<WayRules> change = null)
    {
        var r = new WayRules { name = name, game = true, inPieces = true, soldForTheRaft = true, notTheirOwn = true, rules = WayRules.Tried[23].rules, playsOn = true };
        change?.Invoke(r);
        return r;
    }

    static readonly WayRules[] Rules =
    {
        Game("as it is"),
        Game("told", r => r.tales = true),
        Game("half way", r => r.halfWay = true),
        Game("both", r => r.tales = r.halfWay = true),
        Game("both, and heeded every other time", r => r.tales = r.halfWay = r.everyOther = true),
        Game("not told, but goes to the nearest shore it sees", r => r.curious = true),
        Game("both, and every five jobs raise the village's next work", r => { r.tales = r.halfWay = true; r.jobsAWork = 5; }),
        Game("all three", r => r.tales = r.halfWay = r.leads = true),
        Game("the first ask alone", r => r.leads = true),
    };

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Goods.Of(ShipPrice.Timber);
        EveningWorld.roundTheCityKm = 9f;
        EveningWorld.seaKm = 90f;
        EveningWeather.Cell = 1000f;
        EveningWeather.Every = 240.0;
        int Arg(int k, int otherwise) => args.Length > k ? int.Parse(args[k], CultureInfo.InvariantCulture) : otherwise;
        int[] RulesFrom(int k) => args.Length > k ? args[k].Split(',').Select(n => int.Parse(n, CultureInfo.InvariantCulture)).ToArray() : Enumerable.Range(0, Rules.Length).ToArray();
        switch (args[0])
        {
            case "worlds":
                for (int seed = Arg(1, 1); seed <= Arg(2, 20); seed += Arg(3, 1)) EveningWorld.Of(seed);
                break;
            case "keep":
                Keep(args[1], Arg(2, 1), Arg(3, 20), Arg(4, 1), RulesFrom(5));
                break;
            case "made":
                Console.WriteLine(Made.Table(Enumerable.Range(Arg(1, 1), Arg(2, 20) - Arg(1, 1) + 1)));
                break;
            case "kept":
                Console.WriteLine(Table(RulesFrom(4).Select(r => (Rules[r].name, Kept(args[1], Arg(2, 1), Arg(3, 20), r))).ToList()));
                break;
            case "dull":
                foreach (var (w, n) in Judged.Later(Kept(args[1], Arg(2, 1), Arg(3, 20), Arg(4, 0))))
                    if (!Judged.Worth(w, n)) Console.WriteLine($"{w.seed} {w.crew} {w.players} evening {n + 1}{(Judged.BeforeTheShip(w, n) ? "" : " (ship)")}: {Judged.Why(w, n)}, {Judged.Moments(w, n).Count} moments, {Judged.LongestWithout(w, n):0} min without, idle {Judged.Idle(w, n):0}, unseen {w.cuts[n - 1].unseen}: {string.Join("; ", w.NewIn(n).Select(s => $"{s.kind} {s.what}"))}");
                break;
            case "evening":
                var one = Kept(args[1], Arg(2, 1), Arg(2, 1), Arg(3, 0)).First(w => w.crew == args[4] && w.players == Arg(5, 2));
                int from = (Arg(6, 2) - 1) * (int)Evening.Length;
                foreach (var (played, _, text) in one.log)
                    if (played >= from && played < from + Evening.Length) Console.WriteLine($"{(int)(played - from) / 3600}:{(int)(played - from) / 60 % 60:00} {text}");
                break;
        }
        return 0;
    }

    static string FileOf(string folder, int seed, int rule) => Path.Combine(folder, $"{seed}-{rule}.json");

    static void Keep(string folder, int from, int to, int every, int[] rules)
    {
        Directory.CreateDirectory(folder);
        for (int seed = from; seed <= to; seed += every)
        {
            if (EveningWorld.Of(seed).city < 0) continue;
            var weather = new EveningWeather(seed, Weather);
            foreach (int r in rules)
            {
                var file = FileOf(folder, seed, r);
                if (File.Exists(file)) continue;
                var told = Temper.All.SelectMany(t => new[] { 2, 1 }.Select(n => new EveningCrew(EveningWorld.Of(seed), weather, t, n, Rules[r].rules).PlayToTheShip(Rules[r]))).ToArray();
                File.WriteAllText(file + ".part", JsonSerializer.Serialize(told, Written));
                File.Move(file + ".part", file, true);
            }
        }
    }

    static List<WayTold> Kept(string folder, int from, int to, int rule) => Enumerable.Range(from, to - from + 1).Select(seed => FileOf(folder, seed, rule)).Where(File.Exists).SelectMany(f => JsonSerializer.Deserialize<WayTold[]>(File.ReadAllText(f), Written)).ToList();

    static string Share<T>(IEnumerable<T> all, Func<T, bool> of) => $"{100.0 * all.Count(of) / Math.Max(1, all.Count()):0}%";

    static double Middle(IEnumerable<double> v, double at = 0.5) => v.OrderBy(x => x).ElementAt((int)(v.Count() * at));

    static readonly (string name, Func<List<WayTold>, string> of)[] Rows =
    {
        ("crews", g => $"{g.Count}"),
        ("hours to the ship, the middle (a tenth to nine tenths)", g => { var h = g.Select(w => w.Ordered ? w.orderedAt / 3600.0 : 99.0).ToList(); return $"{Middle(h):0.0} ({Middle(h, 0.1):0.0} to {Middle(h, 0.9):0.0})"; }),
        ("ordered in 5 to 9 hours / after 9 or never", g => $"{Share(g, w => w.orderedAt is >= 5 * 3600.0 and <= 9 * 3600.0)} / {Share(g, w => !(w.orderedAt <= 9 * 3600.0))}"),
        ("ordered before 5 hours", g => Share(g, w => w.orderedAt < 5 * 3600.0)),
        ("the old test, before the ship, second evening on", g => { var e = Judged.Later(g).Where(x => Judged.BeforeTheShip(x.w, x.n)).ToList(); return $"{Share(e, x => Judged.WorthOld(x.w, x.n))} of {e.Count}"; }),
        ("the old test, all ten evenings", g => Share(Judged.Later(g), x => Judged.WorthOld(x.w, x.n))),
        ("the mended test, before the ship", g => Share(Judged.Later(g).Where(x => Judged.BeforeTheShip(x.w, x.n)), x => Judged.Worth(x.w, x.n))),
        ("the mended test, all ten evenings", g => Share(Judged.Later(g), x => Judged.Worth(x.w, x.n))),
        ("the mended test with 45 / 75 / 90 minutes for its hour", g => string.Join(" / ", new[] { 45.0, 75.0, 90.0 }.Select(m => Share(Judged.Later(g), x => Judged.Worth(x.w, x.n, m))))),
        ("evenings 2 / 3 / 4", g => string.Join(" / ", new[] { 1, 2, 3 }.Select(n => Share(Judged.Later(g).Where(x => x.n == n), x => Judged.Worth(x.w, x.n))))),
        ("evenings 5 to 10", g => Share(Judged.Later(g).Where(x => x.n > 3), x => Judged.Worth(x.w, x.n))),
        ("careful / greedy / wandering, before the ship", g => string.Join(" / ", Temper.All.Select(t => Share(Judged.Later(g).Where(x => x.w.crew == t.name && Judged.BeforeTheShip(x.w, x.n)), x => Judged.Worth(x.w, x.n))))),
        ("careful / greedy / wandering", g => string.Join(" / ", Temper.All.Select(t => Share(Judged.Later(g).Where(x => x.w.crew == t.name), x => Judged.Worth(x.w, x.n))))),
        ("moments an evening, the middle", g => $"{Middle(Judged.Later(g).Select(x => (double)Judged.Moments(x.w, x.n).Count)):0}"),
        ("longest without a moment, minutes, the middle", g => $"{Middle(Judged.Later(g).Select(x => Judged.LongestWithout(x.w, x.n))):0}"),
        ("evenings with more than ten minutes idle, the first too", g => { var e = g.SelectMany(w => Enumerable.Range(0, w.cuts.Count).Where(w.Whole).Select(n => (w, n))).ToList(); return $"{e.Count(x => Judged.Idle(x.w, x.n) > Judged.LongestIdle)} of {e.Count}, the longest {e.Max(x => Judged.Idle(x.w, x.n)):0} min"; }),
        ("why dull: nothing to do / too long a sail / nowhere new / the same again / too few", g => { var d = Judged.Later(g).Where(x => !Judged.Worth(x.w, x.n)).ToList(); return string.Join(" / ", Enum.GetValues<Dull>().Select(y => $"{d.Count(x => Judged.Why(x.w, x.n) == y)}")); }),
        ("new shores a crew in ten evenings", g => $"{g.Average(w => (double)w.cuts[^1].places):0.0}"),
    };

    static string Table(List<(string name, List<WayTold> ways)> sets) => $"| | {string.Join(" | ", sets.Select(s => s.name))} |\n|---|{string.Concat(sets.Select(_ => "---|"))}\n{string.Concat(Rows.Select(r => $"| {r.name} | {string.Join(" | ", sets.Select(s => r.of(s.ways)))} |\n"))}";
}
