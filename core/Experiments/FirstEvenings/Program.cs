// The first evenings played in plain code (the brief of 2026-12-22): `worlds <from> <to>` reads those seeds' seas into the cache; `evening <seed> <careful|greedy|wandering> <1|2>` prints one evening's log; `both [from] [to]` prints the counts and the mends from one run; `storms [from] [to]` lists every storm and gale met with how long its signs showed; `mends [from] [to]` plays them on each changed rule beside the rules as built (or those at the numbers that follow); `count [from] [to]` plays every kind of crew, alone and as two, on those seeds and prints the counts.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

public static class Program
{
    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Goods.Of(ShipPrice.Timber);
        string what = args.Length > 0 ? args[0] : "count";
        int Arg(int k, int otherwise) => args.Length > k ? int.Parse(args[k], CultureInfo.InvariantCulture) : otherwise;
        switch (what)
        {
            case "worlds":
                for (int seed = Arg(1, 1); seed <= Arg(2, 200); seed++) EveningWorld.Of(seed);
                break;
            case "evening":
                Console.WriteLine(EveningLog.Of(Play(Arg(1, 1), Temper.Named(args[2]), Arg(3, 2), EveningRules.AsBuilt)));
                break;
            case "count":
                Console.WriteLine(Counts.Table(All(Arg(1, 1), Arg(2, 200), EveningRules.AsBuilt)));
                break;
            case "both":
                var every = AllRules(Arg(1, 1), Arg(2, 200), EveningRules.Mends);
                Console.WriteLine(Counts.Table(every[0]));
                Console.WriteLine(Counts.Mends(EveningRules.Mends.Select((r, k) => (r.name, every[k])).ToList()));
                break;
            case "mends":
                var tried = args.Length > 3 ? args.Skip(3).Select(k => EveningRules.Mends[int.Parse(k, CultureInfo.InvariantCulture)]).ToArray() : EveningRules.Mends;
                var sets = AllRules(Arg(1, 1), Arg(2, 200), tried);
                Console.WriteLine(Counts.Mends(tried.Select((r, k) => (r.name, sets[k])).ToList()));
                break;
            case "storms":
                foreach (var e in All(Arg(1, 1), Arg(2, 200), EveningRules.AsBuilt))
                    foreach (var d in e.dangers)
                        Console.WriteLine($"seed {e.seed} {e.crew} {e.players} at {d.played / 60.0:0} min: {(d.storm ? $"storm {d.size:0.00}" : $"gale {d.size:0.0}")}, {(d.storm ? $"before it, in played minutes: due here {d.comesBefore / 60.0:0.0}, veils {d.veilBefore / 60.0:0.0}, towers {d.towerBefore / 60.0:0.0}; the hurry {(d.stopped ? "stopped" : "ran on")}" : $"strong wind {d.warnedPlayed / 60.0:0.0} min before")}");
                break;
            default:
                Console.Error.WriteLine("worlds, evening, count, mends, both or storms");
                return 2;
        }
        return 0;
    }

    static Evening Play(int seed, Temper temper, int players, EveningRules rules, EveningWeather weather = null) =>
        new EveningCrew(EveningWorld.Of(seed), weather ?? new EveningWeather(seed, rules.weather), temper, players, rules).Play();

    static List<Evening> All(int from, int to, EveningRules rules) => AllRules(from, to, new[] { rules })[0];

    static List<Evening>[] AllRules(int from, int to, EveningRules[] rules)
    {
        var all = new Evening[to - from + 1][][];
        Parallel.For(from, to + 1, seed =>
        {
            var world = EveningWorld.Of(seed);
            var weather = new EveningWeather(seed, PaceSettings.Default);
            all[seed - from] = rules.Select(r => Temper.All.SelectMany(t => new[] { 2, 1 }.Select(n => new EveningCrew(world, weather, t, n, r).Play())).ToArray()).ToArray();
        });
        return rules.Select((_, k) => all.SelectMany(x => x[k]).ToList()).ToArray();
    }
}
