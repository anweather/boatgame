// What hands can do in the towns: `town-hands <folder> [place ...]` makes each place of the list, tries its hands (TownHandsTried) and writes <place>.json (TownHandsJson) and <place>.txt, its row of the count and what could not be climbed, opened, sat on or reached; `town-hands together <folder>` lays those into one things.json and prints the count by town; `town-hands map <folder> <place>` draws the place from above with every ladder, door, seat, bell and small good on it.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

[PlaceTool("town-hands")]
public static class TownHandsTool
{
    public const string Head = "| Town | Ladders climbed | Door leaves that open | Doorways with no leaf | Seats | Beds | What sounds | What can be taken | Of kinds |\n|---|---|---|---|---|---|---|---|---|";

    static string Part(int good, int all) => good == all ? $"{all}" : $"{good} of {all}";

    public static string Row(string key, TownHands h)
    {
        var taken = h.goods.Where(g => g.Taken).ToList();
        int hung = h.doors.Select(d => (d.who, d.doorway)).Distinct().Count();
        return $"| {key} | {Part(h.ladders.Count(l => l.Climbed), h.ladders.Count)} | {Part(h.doors.Count(d => d.Opens), h.doors.Count)} | {Mathf.Max(0, h.doorways - hung)} | {Part(h.seats.Count(s => !s.Lying && s.Free), h.seats.Count(s => !s.Lying))} | {Part(h.seats.Count(s => s.Lying && s.Free), h.seats.Count(s => s.Lying))} | {Part(h.sounds.Count(s => s.Reached), h.sounds.Count)} | {Part(taken.Count, h.goods.Count)} | {string.Join(", ", taken.GroupBy(g => g.good).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {g.Count()}"))} |";
    }

    public static int Run(string[] args)
    {
        HomeIslandGround.Fill();
        if (args.Length < 3)
        {
            Console.WriteLine("town-hands <folder> <place ...>, town-hands together <folder>, town-hands map <folder> <place>");
            return 1;
        }
        if (args[1] == "together") return Together(args[2]);
        if (args[1] == "map") return Map(args[2], args[3]);
        Directory.CreateDirectory(args[1]);
        foreach (string key in args.Skip(2))
        {
            var clock = Stopwatch.StartNew();
            var h = Hands(key, out _);
            File.WriteAllText(Path.Combine(args[1], key + ".json"), TownHandsJson.Of(h) + "\n");
            File.WriteAllLines(Path.Combine(args[1], key + ".txt"), h.Stopped.Prepend(Row(key, h)));
            Console.WriteLine($"{Row(key, h)} {clock.Elapsed.TotalSeconds:0} s");
        }
        return 0;
    }

    public static TownHands Hands(string key, out TownKept town)
    {
        town = TownKeepTool.Make(PlaceList.Find(key), () => 0.0, out _);
        return town.hands;
    }

    static int Together(string folder)
    {
        var keys = PlaceList.Keys.Where(k => File.Exists(Path.Combine(folder, k + ".json"))).ToList();
        File.WriteAllText(Path.Combine(folder, "things.json"), "{" + string.Join(",\n", keys.Select(k => $"\"{k}\":{File.ReadAllText(Path.Combine(folder, k + ".json")).Trim()}")) + "}\n");
        Console.WriteLine(Head);
        foreach (string k in keys) Console.WriteLine(File.ReadLines(Path.Combine(folder, k + ".txt")).First());
        foreach (string k in keys)
            foreach (var g in File.ReadLines(Path.Combine(folder, k + ".txt")).Skip(1).Select(l => l.Split(" | ")).GroupBy(l => (l[0], System.Text.RegularExpressions.Regex.Replace(l[2], "[0-9.-]+", "#"))).OrderByDescending(g => g.Count()))
                Console.WriteLine($"- {k}: {g.Count()} x {g.Key.Item1}, {g.Key.Item2}");
        return 0;
    }

    static int Map(string folder, string key)
    {
        var h = Hands(key, out var town);
        TownHandsMap.Draw(town, h).Save(Path.Combine(folder, key + ".png"));
        return 0;
    }
}
