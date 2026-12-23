// The evenings from the ship to the Evening Door, played in plain code (the brief of 2026-12-23), on the crews of the two studies before (../FirstEvenings, ../EveningsToTheShip): `worlds <from> <to> <every>` lays those seeds' whole seas into the cache; `ship` measures the ship's speeds; `way <seed> <careful|greedy|wandering> <1|2> <rule>` prints one crew's second half; `keep <folder> <from> <to> <every> <rules>` plays the numbered rules (AfterRules.Tried) and keeps a file a seed and rule; `kept <folder> <from> <to> <rules>` puts them side by side on the seeds all of them have played; `line <folder> <from> <to> <rule>` prints the evenings one by one; `cities <from> <to>` says how far the cities lie; `raft <from> <to> <every>` prints the evenings before the ship the same way; `skies` checks the shared reading of the storms against the game's own.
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

    const float FarSkiesCoarser = 2.5f;

    static readonly WayRules TheGames = WayRules.Tried[23];

    static PaceSettings FogLeftOut()
    {
        var pace = PaceSettings.Default;
        pace[Fog.FogDays] = 0f;
        return pace;
    }

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Goods.Of(ShipPrice.Timber);
        int Arg(int k, int otherwise) => args.Length > k ? int.Parse(args[k], CultureInfo.InvariantCulture) : otherwise;
        AfterRules[] RulesFrom(int k) => args.Length > k ? args[k].Split(',').Select(n => AfterRules.Tried[int.Parse(n, CultureInfo.InvariantCulture)]).ToArray() : AfterRules.Tried;
        switch (args[0])
        {
            case "worlds":
                for (int seed = Arg(1, 1); seed <= Arg(2, 200); seed += Arg(3, 1)) WholeWorld.Of(seed);
                break;
            case "ship":
                ShipTrial.Measure();
                break;
            case "raft":
                var rafts = new List<AfterTold>();
                for (int seed = Arg(1, 1); seed <= Arg(2, 200); seed += Arg(3, 1))
                {
                    var w = WholeWorld.Of(seed);
                    if (w.RaftsSea().city < 0) continue;
                    var (sky, _) = Skies(seed);
                    foreach (var t in Temper.All)
                        foreach (int n in new[] { 2, 1 })
                            rafts.Add(new AfterTold { seed = seed, crew = t.name, players = n, launched = 0.0, evenings = new EveningCrew(w.RaftsSea(), sky, t, n, TheGames.rules).RaftsEvenings(TheGames) });
                }
                Console.WriteLine(AfterCounts.Line(rafts));
                break;
            case "skies":
                foreach (int seed in new[] { 1, 2, 3 }) Console.WriteLine($"seed {seed}: {Skies(seed).far.Unlike(4000)} of 4000 storms unlike when the systems are shared");
                break;
            case "cities":
                Console.WriteLine(AfterCounts.Cities(Enumerable.Range(Arg(1, 1), Arg(2, 200) - Arg(1, 1) + 1).Where(WholeWorld.Kept).Select(WholeWorld.Of).ToList()));
                break;
            case "way":
                var (near, far) = Skies(Arg(1, 1));
                var told = Played(WholeWorld.Of(Arg(1, 1)), near, far, Temper.Named(args[2]), Arg(3, 2), RulesFrom(4)[0]);
                Console.WriteLine(AfterCounts.OfOne(told));
                break;
            case "keep":
                Keep(args[1], Arg(2, 1), Arg(3, 200), Arg(4, 1), RulesFrom(5));
                break;
            case "kept":
                var side = RulesFrom(4);
                var played = Enumerable.Range(Arg(2, 1), Arg(3, 200) - Arg(2, 1) + 1).Where(seed => side.All(r => File.Exists(FileOf(args[1], seed, r)))).ToList();
                Console.WriteLine($"{played.Count} seeds\n{AfterCounts.Beside(side.Select(r => (r.name, Kept(args[1], played, r))).ToList())}");
                break;
            case "line":
                var rule = RulesFrom(4)[0];
                Console.WriteLine(AfterCounts.Line(Kept(args[1], Enumerable.Range(Arg(2, 1), Arg(3, 200) - Arg(2, 1) + 1), rule)));
                break;
        }
        return 0;
    }

    static (EveningWeather near, EveningWeather far) Skies(int seed)
    {
        EveningWeather.Every = 240.0;
        EveningWeather.Cell = 1000f;
        return (new EveningWeather(seed, Weather), new EveningWeather(seed, Weather, FarSkiesCoarser));
    }

    static AfterTold Played(WholeWorld whole, EveningWeather near, EveningWeather far, Temper temper, int players, AfterRules rule) => new EveningCrew(whole.RaftsSea(), near, temper, players, TheGames.rules).PlayToTheDoor(whole, TheGames, rule, far);

    static string FileOf(string folder, int seed, AfterRules rule) => Path.Combine(folder, $"{seed}-{Array.IndexOf(AfterRules.Tried, rule)}.json");

    static void Keep(string folder, int from, int to, int every, AfterRules[] rules)
    {
        Directory.CreateDirectory(folder);
        for (int seed = from; seed <= to; seed += every)
        {
            if (!WholeWorld.Kept(seed) || rules.All(r => File.Exists(FileOf(folder, seed, r)))) continue;
            var whole = WholeWorld.Of(seed);
            if (whole.RaftsSea().city < 0) continue;
            var (near, far) = Skies(seed);
            foreach (var rule in rules)
            {
                var file = FileOf(folder, seed, rule);
                if (File.Exists(file)) continue;
                var told = Temper.All.SelectMany(t => new[] { 2, 1 }.Select(n => Played(whole, near, far, t, n, rule))).ToArray();
                foreach (var t in told) t.log.Clear();
                File.WriteAllText(file + ".part", JsonSerializer.Serialize(told, Written));
                File.Move(file + ".part", file, true);
            }
        }
    }

    static List<AfterTold> Kept(string folder, IEnumerable<int> seeds, AfterRules rule) => seeds.Select(seed => FileOf(folder, seed, rule)).Where(File.Exists).SelectMany(f => JsonSerializer.Deserialize<AfterTold[]>(File.ReadAllText(f), Written)).ToList();
}
