// A crew's hours by the sky over them (#1612): `weather-days [days] [seeds] [name=value ...]` stands at the village, half way to the forest island's distance (12 km off) and out at sea (40 km off), looks each minute of the world's clock and gives every minute one name, the first that holds: stormy (a storm's rain or its wind here), in fog, wet (a front's or a shower's rain on you), showery (dry, but a shower raining within ShowersSeen), grey (a deck, a veil or low cloud over half the sky) or fair; then the hours of each, its longest spell in minutes, and the minutes of fog in the world's first 600. `weather-days evenings <seeds> [name=value ...]` says the first three evenings of a new world, 420 minutes of the clock each, as long as a played evening's hurried passages make it. Settings are the pace's, by name.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Program
{
    enum Sky { Stormy, Fog, Wet, Showery, Grey, Fair }

    const float ShowersSeen = 8000f;
    const int First = 600, Evening = 420;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly (string name, Vector2 off)[] Places = { ("the village", Vector2.zero), ("12 km off", new Vector2(-8000f, 9000f)), ("40 km off", new Vector2(26000f, -30000f)) };
    static readonly Sky[] Skies = (Sky[])Enum.GetValues(typeof(Sky));

    public static int Main(string[] args)
    {
        PlanFacesFilled.Fill();
        var set = args.Where(a => a.Contains('=')).Select(a => a.Split('=')).ToArray();
        var numbers = args.Where(a => !a.Contains('=') && a != "evenings").Select(a => int.Parse(a, Inv)).ToArray();
        var pace = PaceSettings.Default;
        foreach (var s in set)
            if (!pace.Set(s[0], double.Parse(s[1], Inv))) throw new FormatException("no such setting: " + s[0]);
        if (args.Contains("evenings")) Evenings(numbers.Length > 0 ? numbers[0] : 40, pace);
        else Days(numbers.Length > 0 ? numbers[0] : 100, numbers.Length > 1 ? numbers[1] : 5, pace);
        return 0;
    }

    static Sky[] Read(int seed, Vector2 off, int minutes, PaceSettings pace)
    {
        var at = World.Of(IslandPlan.Home(seed).village + off);
        var s = new WeatherCells.Systems();
        var read = new Sky[minutes];
        for (int k = 0; k < minutes; k++)
        {
            var m = WeatherAhead.At(seed, at, (k + 0.5) * 60.0, pace, 0f, Warmth.Latitude(at.y), s);
            var l = m.local;
            read[k] = l.storm >= 0.3f || l.blow >= 0.5f ? Sky.Stormy : m.fog >= 0.5f ? Sky.Fog : l.rainSheet >= 0.3f ? Sky.Wet : Showering(seed, at, m.weather, pace, s) ? Sky.Showery
                : l.overcast >= 0.5f || l.mid >= 0.5f || l.stratus >= 0.5f ? Sky.Grey : Sky.Fair;
        }
        return read;
    }

    static bool Showering(int seed, Vector2 at, double weather, PaceSettings pace, WeatherCells.Systems s)
    {
        WeatherCells.Now(seed, weather, pace, at, s, ShowersSeen);
        for (int k = 0; k < s.showerCount; k++)
        {
            var c = s.showers[k];
            if (c.rain < 0.3f || (c.at - at).magnitude > ShowersSeen + c.radius) continue;
            var by = WeatherCells.Steering(seed) * Showers.Drift;
            if (WeatherCells.At(seed, c.at, new Vector2((float)(by.x * weather), (float)(by.y * weather)), s).shower >= 0.3f) return true;
        }
        return false;
    }

    static int Longest(Sky[] read, Sky sky)
    {
        int most = 0, run = 0;
        foreach (var r in read) most = Math.Max(most, run = r == sky ? run + 1 : 0);
        return most;
    }

    static string Said(double v) => v.ToString("0.0", Inv);

    static void Days(int days, int seeds, PaceSettings pace)
    {
        int minutes = (int)(days * pace.dayMinutes);
        var reads = new Sky[seeds * Places.Length][];
        Parallel.For(0, reads.Length, k => reads[k] = Read(1 + k / Places.Length, Places[k % Places.Length].off, minutes, pace));
        Console.WriteLine($"{days} days of {pace.dayMinutes} minutes, {Said(minutes / 60.0)} hours of the world's clock, a place and seed. Hours, and in brackets the longest spell in minutes.\n");
        Console.WriteLine("| where | seed | " + string.Join(" | ", Skies.Select(x => x.ToString().ToLowerInvariant())) + " | fog in the first 600 min |\n|---|---|" + string.Concat(Skies.Select(_ => "---|")) + "---|");
        for (int p = 0; p < Places.Length; p++)
        {
            for (int seed = 1; seed <= seeds; seed++) Row(Places[p].name, seed.ToString(Inv), new[] { reads[(seed - 1) * Places.Length + p] });
            Row(Places[p].name, "all, a seed", Enumerable.Range(0, seeds).Select(i => reads[i * Places.Length + p]).ToArray());
        }
        Row("everywhere", "all, a seed and place", reads);
    }

    static void Row(string where, string seed, Sky[][] reads) => Console.WriteLine($"| {where} | {seed} | " + string.Join(" | ", Skies.Select(x =>
        $"{Said(reads.Average(r => r.Count(y => y == x)) / 60.0)} ({reads.Max(r => Longest(r, x))})")) + $" | {Said(reads.Average(r => r.Take(First).Count(y => y == Sky.Fog)))} |");

    static void Evenings(int seeds, PaceSettings pace)
    {
        var reads = new Sky[seeds][];
        Parallel.For(0, seeds, k => reads[k] = Read(k + 1, Places[1].off, 3 * Evening, pace));
        Console.WriteLine($"{seeds} new worlds, 12 km off home: the share of each evening, and of the first half hour.\n");
        Console.WriteLine("| | " + string.Join(" | ", Skies.Select(x => x.ToString().ToLowerInvariant())) + " | worlds with a storm | worlds with no rain |\n|---|" + string.Concat(Skies.Select(_ => "---|")) + "---|---|");
        foreach (var (name, from, to) in new[] { ("the first half hour", 0, 30), ("the first evening", 0, Evening), ("the second", Evening, 2 * Evening), ("the third", 2 * Evening, 3 * Evening) })
        {
            var parts = reads.Select(r => r[from..to]).ToArray();
            Console.WriteLine($"| {name} | " + string.Join(" | ", Skies.Select(x => Said(100.0 * parts.Average(r => r.Count(y => y == x)) / (to - from)) + "%"))
                + $" | {parts.Count(r => r.Contains(Sky.Stormy))} | {parts.Count(r => !r.Contains(Sky.Wet) && !r.Contains(Sky.Stormy))} |");
        }
    }
}
