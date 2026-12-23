// The first evenings played in plain code (the brief of 2026-12-22): `worlds <from> <to>` reads those seeds' seas into the cache; `evening <seed> <careful|greedy|wandering> <1|2>` prints one evening's log; `count [from] [to]` plays every kind of crew, alone and as two, on those seeds and prints the counts.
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
            default:
                Console.Error.WriteLine("worlds, evening or count");
                return 2;
        }
        return 0;
    }

    static Evening Play(int seed, Temper temper, int players, EveningRules rules, EveningWeather weather = null) =>
        new EveningCrew(EveningWorld.Of(seed), weather ?? new EveningWeather(seed, rules.weather), temper, players, rules).Play();

    static List<Evening> All(int from, int to, EveningRules rules)
    {
        var all = new Evening[to - from + 1][];
        Parallel.For(from, to + 1, seed =>
        {
            var weather = new EveningWeather(seed, rules.weather);
            all[seed - from] = Temper.All.SelectMany(t => new[] { 2, 1 }.Select(n => Play(seed, t, n, rules, weather))).ToArray();
        });
        return all.SelectMany(x => x).ToList();
    }
}
