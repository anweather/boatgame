// The evenings from the raft to the ship, played in plain code (the brief of 2026-12-23), on the first study's crews (../FirstEvenings): `worlds <from> <to> <every>` lays those seeds' seas into the cache; `raft` measures the raft's speeds with what a village could sell for her; `way <seed> <careful|greedy|wandering> <1|2> [rule]` prints one crew's whole way; `keep <folder> <from> <to> <every> [rules]` plays the numbered rules (all without them) and keeps a file a seed and rule; `kept <folder> <from> <to> [rules]` prints the counts of the first and the mends beside it; `beside <folder> <from> <to> <rules>` puts rules side by side on the seeds all of them have played, all crews and each kind; `towns <from> <to>` counts the towns of each world, how far, in what hops and on what ground; `reach <from> <to>` says how far off each seed's city lies in a raft's hops.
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

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Goods.Of(ShipPrice.Timber);
        EveningWorld.roundTheCityKm = 9f;
        EveningWeather.Cell = 1000f;
        EveningWeather.Every = 240.0;
        int Arg(int k, int otherwise) => args.Length > k ? int.Parse(args[k], CultureInfo.InvariantCulture) : otherwise;
        WayRules[] RulesFrom(int k) => args.Length > k ? args[k].Split(',').Select(n => WayRules.Tried[int.Parse(n, CultureInfo.InvariantCulture)]).ToArray() : WayRules.Tried;
        switch (args[0])
        {
            case "worlds":
                for (int seed = Arg(1, 1); seed <= Arg(2, 200); seed += Arg(3, 1)) EveningWorld.Of(seed);
                break;
            case "raft":
                RaftTrial.Measure();
                break;
            case "way":
                var rule = RulesFrom(4)[0];
                var crew = Crew(Arg(1, 1), new EveningWeather(Arg(1, 1), Weather), Temper.Named(args[2]), Arg(3, 2), rule);
                var told = crew.PlayToTheShip(rule);
                Console.WriteLine(EveningLog.Of(crew.e));
                Console.WriteLine(WayCounts.OfOne(told));
                break;
            case "keep":
                Keep(args[1], Arg(2, 1), Arg(3, 200), Arg(4, 1), RulesFrom(5));
                break;
            case "kept":
                var rules = RulesFrom(4);
                var sets = rules.Select(r => (r.name, Kept(args[1], Arg(2, 1), Arg(3, 200), r))).ToList();
                Console.WriteLine(WayCounts.Table(sets[0].Item2));
                if (sets.Count > 1) Console.WriteLine(WayCounts.Mends(sets));
                break;
            case "beside":
                var side = RulesFrom(4);
                var played = Enumerable.Range(Arg(2, 1), Arg(3, 200) - Arg(2, 1) + 1).Where(seed => side.All(r => File.Exists(FileOf(args[1], seed, r)))).ToList();
                Console.WriteLine($"{played.Count} seeds\n{WayCounts.Beside(side.Select(r => (r.name, played.SelectMany(seed => Kept(args[1], seed, seed, r)).ToList())).ToList())}");
                break;
            case "towns":
                Console.WriteLine(TownCensus.Of(Arg(1, 1), Arg(2, 200)));
                break;
            case "reach":
                Console.WriteLine(WayCounts.Reach(Enumerable.Range(Arg(1, 1), Arg(2, 200) - Arg(1, 1) + 1).Select(EveningWorld.Of).ToList()));
                break;
        }
        return 0;
    }

    static EveningCrew Crew(int seed, EveningWeather weather, Temper temper, int players, WayRules rule) => new(rule.nearVillage ? EveningWorld.WithTheNearVillage(seed) : EveningWorld.Of(seed), weather, temper, players, rule.rules);

    static string FileOf(string folder, int seed, WayRules rule) => Path.Combine(folder, $"{seed}-{Array.IndexOf(WayRules.Tried, rule)}.json");

    static void Keep(string folder, int from, int to, int every, WayRules[] rules)
    {
        Directory.CreateDirectory(folder);
        for (int seed = from; seed <= to; seed += every)
        {
            var weather = new EveningWeather(seed, Weather);
            foreach (var rule in rules)
            {
                var file = FileOf(folder, seed, rule);
                if (File.Exists(file) || EveningWorld.Of(seed).city < 0) continue;
                var told = Temper.All.SelectMany(t => new[] { 2, 1 }.Select(n => Crew(seed, weather, t, n, rule).PlayToTheShip(rule))).ToArray();
                File.WriteAllText(file + ".part", JsonSerializer.Serialize(told, Written));
                File.Move(file + ".part", file, true);
            }
        }
    }

    static List<WayTold> Kept(string folder, int from, int to, WayRules rule) => Enumerable.Range(from, to - from + 1).Select(seed => FileOf(folder, seed, rule)).Where(File.Exists).SelectMany(f => JsonSerializer.Deserialize<WayTold[]>(File.ReadAllText(f), Written)).ToList();
}
