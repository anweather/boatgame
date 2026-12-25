// The first evenings played in plain code (the brief of 2026-12-22): `worlds <from> <to>` reads those seeds' seas into the cache; `evening <seed> <careful|greedy|wandering> <1|2>` prints one evening's log; `keep <folder> <from> <to> <every> [rules]` plays the first so many rules (all of them, or 1 for the game as it is) on every so many of those seeds and keeps a file a seed, so several can run side by side and one stopped goes on; `kept <folder> [from] [to]` prints the counts and the mends from those files; `skies <folder> <from> <to> <every> [later] [setting=value ...]` keeps the sky over each crew at each played minute, a table a seed (EveningSkies); `opening <from> <to> <minutes> [setting=value ...]` says a new world's first minutes one by one (OpeningSaid); `looks <picked minutes> <out>` writes what the sky bench needs to draw them; `storms [from] [to]` lists every storm and gale met with how long its signs showed; `mends [from] [to]` plays them on each changed rule beside the rules as built (or those at the numbers that follow); `count [from] [to]` plays every kind of crew, alone and as two, on those seeds and prints the counts.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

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
            case "keep":
                Keep(args[1], Arg(2, 1), Arg(3, 200), Arg(4, 1), Arg(5, EveningRules.Mends.Length));
                break;
            case "kept":
                var every = Kept(args[1], Arg(2, 1), Arg(3, 200));
                Console.WriteLine(Counts.Table(every[0]));
                Console.WriteLine(Counts.Mends(every.Select((set, k) => (EveningRules.Mends[k].name, set)).ToList()));
                break;
            case "mends":
                var tried = args.Length > 3 ? args.Skip(3).Select(k => EveningRules.Mends[int.Parse(k, CultureInfo.InvariantCulture)]).ToArray() : EveningRules.Mends;
                var sets = AllRules(Arg(1, 1), Arg(2, 200), tried);
                Console.WriteLine(Counts.Mends(tried.Select((r, k) => (r.name, sets[k])).ToList()));
                break;
            case "skies":
                EveningSkies.Keep(args[1], Arg(2, 1), Arg(3, 200), Arg(4, 1), args.Skip(5).ToArray());
                break;
            case "opening":
                Console.WriteLine(OpeningSaid.Of(Arg(1, 1), Arg(2, 10), Arg(3, 60), args.Skip(4).ToArray()));
                break;
            case "looks":
                EveningSkies.Looks(args[1], args[2]);
                break;
            case "storms":
                foreach (var e in All(Arg(1, 1), Arg(2, 200), EveningRules.AsBuilt))
                    foreach (var d in e.dangers)
                        Console.WriteLine($"seed {e.seed} {e.crew} {e.players} at {d.played / 60.0:0} min: {(d.storm ? $"storm {d.size:0.00}" : $"gale {d.size:0.0}")}, {(d.storm ? $"before it, in played minutes: due here {d.comesBefore / 60.0:0.0}, veils {d.veilBefore / 60.0:0.0}, towers {d.towerBefore / 60.0:0.0}; the hurry {(d.stopped ? "stopped" : "ran on")}" : $"strong wind {d.warnedPlayed / 60.0:0.0} min before")}");
                break;
            default:
                Console.Error.WriteLine("worlds, evening, count, mends, keep, kept, skies, opening, looks or storms");
                return 2;
        }
        return 0;
    }

    static Evening Play(int seed, Temper temper, int players, EveningRules rules, EveningWeather weather = null) =>
        new EveningCrew(EveningWorld.Of(seed), weather ?? new EveningWeather(seed, rules.weather), temper, players, rules).Play();

    static List<Evening> All(int from, int to, EveningRules rules) => AllRules(from, to, new[] { rules })[0];

    static List<Evening>[] AllRules(int from, int to, EveningRules[] rules)
    {
        var all = Enumerable.Range(from, to - from + 1).Select(seed => OfSeed(seed, rules)).ToList();
        return rules.Select((_, k) => all.SelectMany(x => x[k]).ToList()).ToArray();
    }

    static Evening[][] OfSeed(int seed, EveningRules[] rules)
    {
        var world = EveningWorld.Of(seed);
        var weather = new EveningWeather(seed, PaceSettings.Default);
        return rules.Select(r => Temper.All.SelectMany(t => new[] { 2, 1 }.Select(n => new EveningCrew(world, weather, t, n, r).Play())).ToArray()).ToArray();
    }

    static readonly JsonSerializerOptions Written = new() { IncludeFields = true, IgnoreReadOnlyProperties = true, NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals, PreferredObjectCreationHandling = JsonObjectCreationHandling.Populate };

    static string FileOf(string folder, int seed) => Path.Combine(folder, $"{seed}.json");

    static void Keep(string folder, int from, int to, int every, int rules)
    {
        Directory.CreateDirectory(folder);
        for (int seed = from; seed <= to; seed += every)
        {
            if (File.Exists(FileOf(folder, seed))) continue;
            var played = OfSeed(seed, EveningRules.Mends.Take(rules).ToArray());
            foreach (var e in played.SelectMany(x => x)) e.log.Clear();
            File.WriteAllText(FileOf(folder, seed) + ".part", JsonSerializer.Serialize(played, Written));
            File.Move(FileOf(folder, seed) + ".part", FileOf(folder, seed));
        }
    }

    static List<Evening>[] Kept(string folder, int from, int to)
    {
        var all = Enumerable.Range(from, to - from + 1).Select(seed => JsonSerializer.Deserialize<Evening[][]>(File.ReadAllText(FileOf(folder, seed)), Written)).ToList();
        return all[0].Select((_, k) => all.SelectMany(x => x[k]).ToList()).ToArray();
    }
}
