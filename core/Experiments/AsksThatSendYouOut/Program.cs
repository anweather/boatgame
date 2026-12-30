// The asks that send a crew out (#1568), tried in plain code: `near <seed>` lists the islands round home in the sea as it is in play, how far each is, what a hand can bring from there and what the first crossing puts on the chart; `lands <worlds>` lists the kinds of land a raft reaches from home, and how far off; `evenings <folder> <hours> [plain]` plays two friends on worlds 1 to 10 by the game's own rules (PlayedVoyage.FirstEvenings), with the board sending them out or as it is without (plain), writes each world's hours a line a deed with what was new, and says how the evening's hour went (EveningHour); `questions <file>` writes every question with its answer; `sheets <folder>` draws the tokens and the marked chart (Sheets).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        PlayedSea.FlaxGrows = FlaxKept.Of;
        IslandsKeptInTheCore.Use();
        SeaInPlay.Begins();
        if (args[0] == "evenings")
        {
            Evenings(args[1], double.Parse(args[2]), args.Length > 3);
            return 0;
        }
        if (args[0] == "questions")
        {
            Questions(args[1]);
            return 0;
        }
        if (args[0] == "sheets")
        {
            Sheets.All(args[1]);
            return 0;
        }
        int seed = int.Parse(args[1]);
        switch (args[0])
        {
            case "lands":
                foreach (string said in Enumerable.Range(1, seed).AsParallel().AsOrdered().WithDegreeOfParallelism(4).Select(Lands)) Console.WriteLine(said);
                return 0;
            case "near":
                Near(seed);
                return 0;
        }
        return 2;
    }

    static string About(Wonder w) => w.land == null ? $"over it: {w.look.ToString().ToLowerInvariant()}" : w.again ? $"{w.land}, *again*" : w.land;

    static void Questions(string path)
    {
        var said = new List<string> { "# Every question home has", "", $"{WhyThere.All.Length} of them, out of the game's own table (`Goals/WhyThere`). *Again* is asked only of a kind of land the crew has stood on before. Four more frames serve any land by how it looks from afar.", "", "| About | The question | When the chart is held up |", "|---|---|---|" };
        said.AddRange(WhyThere.All.Select(w => $"| {About(w)} | {w.question} | {w.answer} |"));
        File.WriteAllText(path, string.Join("\n", said) + "\n");
    }

    static string Lands(int seed)
    {
        var home = IslandPlan.Home(seed).DockHead;
        var known = new KnownIsles(seed, PaceSettings.Default);
        var near = known.isles.Select(i => (i, km: World.Distance(i.centre, home) / 1000f)).Where(x => x.km is > 1f and <= SendsOut.RaftKm).OrderBy(x => x.km);
        return $"world {seed}: {string.Join(", ", near.Select(x => $"{x.i.biome} {x.km:0.0}{(x.i.stormy ? " stormy" : "")}"))}";
    }

    static void Near(int seed)
    {
        var chart = new Chart(seed);
        var home = IslandPlan.Home(seed);
        var wreck = IslandPlan.Wreck(seed);
        for (float t = 0f; t <= 1f; t += 0.01f) chart.Look(Vector2.Lerp(wreck.centre, home.DockHead, t), 2.5f, 100000f);
        foreach (var p in AskPlaces.Of(seed, FlaxKept.Of(seed), 20f).OrderBy(p => World.Distance(p.at, home.DockHead)))
        {
            chart.islands.TryGetValue(p.island, out var i);
            var way = World.Offset(home.DockHead, p.at);
            Console.WriteLine($"{seed} {Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg,4:0} deg place {p.key} {World.Distance(p.at, home.DockHead) / 1000f:0.0} km wide {p.wide:0} goods [{string.Join(",", p.goods.Concat(p.fish))}] {(p.peopled ? "people" : "")} chart {(i == null ? "no" : i.Best + " " + ChartDeeds.ShoreDrawn(i))}");
        }
    }

    static readonly int[] Worlds = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

    static PlayedVoyage Played(int seed, double hours, bool plain)
    {
        var v = new PlayedVoyage(seed, 2, PlayedPace.Ordinary);
        if (!plain) v.SendsOutToSee();
        v.FirstEvenings(hours, asks => asks.eachToAnotherShore = true);
        return v;
    }

    static void Evenings(string folder, double hours, bool plain)
    {
        Directory.CreateDirectory(folder);
        var all = Worlds.AsParallel().AsOrdered().WithDegreeOfParallelism(4).Select(seed => Played(seed, hours, plain)).ToList();
        foreach (var v in all)
        {
            var lines = v.log.Select(l => (at: double.Parse(l.Substring(0, 6)), text: l)).ToList();
            lines.AddRange(v.news.Firsts.Select(f => (f.at / 3600.0, $"{f.at / 3600.0,6:0.00} h    NEW {f.kind}: {f.what}")));
            File.WriteAllLines(Path.Combine(folder, $"world-{v.seed}.txt"), lines.OrderBy(l => l.at).Select(l => l.text).Concat(v.faults.Select(f => "FAULT " + f)));
            Console.WriteLine($"world {v.seed}: {EveningHour.Of(v)}{string.Concat(v.faults.Select(f => " FAULT " + f))}");
        }
        Console.WriteLine($"mean of 1 to 5: {EveningHour.Mean(all.Take(5).ToList())}");
        Console.WriteLine($"mean of 6 to 10: {EveningHour.Mean(all.Skip(5).ToList())}");
        Console.WriteLine($"mean of all: {EveningHour.Mean(all)}");
    }
}
