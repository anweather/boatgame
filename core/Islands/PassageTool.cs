// The island tool's `passage [seed] [kind] [--hours] [--speeds <file>] [--depart <world hours>]` (C67, C65.1): the passage from the start to off a great city's quay's end (by default seed 1's nearest city, the bone city Rik): its way by sea from the starting island and from the dock head, the straight line, the bearing, the islands passed; each boat's speed off the wind by the core's own sailing (QuickRun.SailsAt at wind levels 1, 2 and 3, every sail set and steered); then the raft, the village canoe and the ship sailed along the way in the world's own wind from 7:00 of the first day (a new world's hour): world time, real minutes plain and hurried by C70's rules and by C67's, the stops by their causes, what is told without a stop, the world's minutes at each top, the wind met; with --hours the wind and the speed made good each game hour; --depart sets off that many hours of the world's time after the new world's 7:00 (0 by default); --speeds keeps the boats' speeds in a file, read again if it is there (they cost about 40 minutes on 4 cores, the same for every seed).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class PassageTool
{
    public static readonly (string name, int boat)[] Boats = { ("the raft", 0), ("the village canoe", 2), ("the ship", 3) };
    public static readonly float[] Levels = { 1f, 2f, 3f };

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static Func<float, float, float> SpeedOf(float[,] knots)
    {
        var offs = QuickRun.ReachOffs;
        return (level, off) =>
        {
            float at(int l)
            {
                var row = new float[offs.Length];
                for (int k = 0; k < offs.Length; k++) row[k] = knots[l, k] * Passage.MetresAKnot;
                return Passage.Between(offs, row, off);
            }
            if (level <= 0f) return 0f;
            if (level < Levels[0]) return at(0) * level / Levels[0];
            for (int l = 1; l < Levels.Length; l++)
                if (level <= Levels[l]) return Mathf.Lerp(at(l - 1), at(l), Mathf.InverseLerp(Levels[l - 1], Levels[l], level));
            return at(Levels.Length - 1);
        };
    }

    public static float[][,] Speeds(string speedsFile)
    {
        var offs = QuickRun.ReachOffs;
        var knots = Boats.Select(_ => new float[Levels.Length, offs.Length]).ToArray();
        var jobs = new List<(int b, int l, int k)>();
        for (int b = 0; b < Boats.Length; b++)
            for (int l = 0; l < Levels.Length; l++)
                for (int k = 0; k < offs.Length; k++) jobs.Add((b, l, k));
        if (speedsFile != null && System.IO.File.Exists(speedsFile))
        {
            var lines = System.IO.File.ReadAllLines(speedsFile);
            for (int i = 0; i < jobs.Count; i++) knots[jobs[i].b][jobs[i].l, jobs[i].k] = float.Parse(lines[i], Inv);
        }
        else
        {
            Parallel.ForEach(jobs, j => knots[j.b][j.l, j.k] = QuickRun.SailsAt(Boats[j.b].boat, offs[j.k], Levels[j.l]).knots);
            if (speedsFile != null) System.IO.File.WriteAllLines(speedsFile, jobs.Select(j => knots[j.b][j.l, j.k].ToString("R", Inv)));
        }
        return knots;
    }

    public static void PrintSpeeds(float[][,] knots)
    {
        var offs = QuickRun.ReachOffs;
        Console.WriteLine("## Each boat's speed through the water off the wind (knots; QuickRun.SailsAt, every sail set, steered)");
        Console.WriteLine();
        Console.WriteLine("| boat | wind level | " + string.Join(" | ", offs.Select(o => $"{o:0} deg")) + " |");
        Console.WriteLine("|---|---|" + string.Concat(offs.Select(_ => "---|")));
        for (int b = 0; b < Boats.Length; b++)
            for (int l = 0; l < Levels.Length; l++)
                Console.WriteLine($"| {Boats[b].name} | {Levels[l]:0} | " + string.Join(" | ", Enumerable.Range(0, offs.Length).Select(k => knots[b][l, k].ToString("0.00", Inv))) + " |");
        Console.WriteLine();
    }

    public static Passage.Sailed[] SailAll(Passage p, int seed, float[][,] knots, double departHours)
    {
        var pace = PaceSettings.Default;
        var sailed = new Passage.Sailed[Boats.Length];
        Parallel.For(0, Boats.Length, b =>
        {
            var sea = new CrossingSea(seed, pace);
            sailed[b] = p.Sail(Boats[b].name, SpeedOf(knots[b]), (at, world) =>
            {
                var w = sea.At(new Vector3(at.x, 0f, at.y), world);
                return (w.windStrength, w.windToward.sqrMagnitude > 1e-6f ? w.windToward.normalized : Vector2.up);
            }, (at, world) => Passage.SignsAt(seed, at, world, pace), pace, departHours * 3600.0, 0f, 3600.0 * 48.0, p.TraderNear);
        });
        return sailed;
    }

    public static void PrintSailed(Passage p, Passage.Sailed[] sailed, double departHours)
    {
        var pace = PaceSettings.Default;
        Console.WriteLine($"## Sailed from off the starting island {departHours:0.##} world hours after 7:00 of a new world, in the world's own wind (CrossingSea), {Passage.Step:0} s of world time a step");
        Console.WriteLine();
        Console.WriteLine("| boat | km | arrived | world hours (game days) | plain, real min | hurried C70, real min | hurried C67, real min | C70 stops: land, storm, boat | C67 stops: land, weather | told: signs, wind, dawn and dusk | world min at 8x, easing, 4x, stopped | wind level met | made no way, min |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (var s in sailed)
            Console.WriteLine(string.Format(Inv, "| {0} | {1:0.00} | {2} | {3:0.00} ({4:0.0}) | {5:0} | {6:0} | {7:0} | {8}: {9}, {10}, {11} | {12}: {13}, {14} | {15}, {16}, {17} | {18:0}, {19:0}, {20:0}, {21:0} | {22:0.0} to {23:0.0} | {24:0} |",
                s.boat, p.Length / 1000f, s.arrived ? "yes" : "no", s.worldSeconds / 3600.0, s.worldSeconds / pace.DaySeconds, s.plainMinutes, s.hurriedMinutes, s.hurriedC67Minutes,
                s.Stops, s.landStops, s.stormStops, s.boatStops, s.StopsC67, s.landStopsC67, s.signStopsC67, s.signsTold, s.windTold, s.lightPassed,
                s.openSeaMinutes, s.easingMinutes, s.nearMinutes, s.stoppedMinutes, s.levelLeast, s.levelMost, s.stalledMinutes));
        Console.WriteLine();
        Console.WriteLine($"Plain is the world's time. Hurried by C70's rules: the world at Hurry.TopFor ({Hurry.OpenSea:0} times with no land within {Hurry.OpenLeast:0} m and {Hurry.OpenFor:0} s at the speed made good, nor a trader under way within {Hurry.BoatSlows:0} m; {Hurry.Top:0} times within {Hurry.NearLeast:0} m and {Hurry.NearFor:0} s at the speed; between them in a straight line), at once where a real danger stops it (land within Hurry.Ahead, {Hurry.AheadLeast:0} m and {Hurry.AheadFor:0} s at the speed; a storm's first signs within their lead; a trader under way within {Hurry.BoatStops:0} m); an ordinary weather's signs, a change of wind ({Hurry.WindLevelTold:0} level or {Hurry.WindTurnTold:0} degrees since the last told) and dawn and dusk are told, not stopped. Hurried by C67's: {Hurry.Top:0} times, stopped by land ahead and by every weather's first signs. Each stop costs {Passage.StopCosts:0} s of real time (the fall, the crew standing and sitting again, the rise). The start's gust and the hull touching, tipping and water aboard are not sailed here.");
    }

    public static void PrintHours(Passage.Sailed s)
    {
        Console.WriteLine();
        Console.WriteLine($"### {s.boat}, each game hour");
        Console.WriteLine();
        Console.WriteLine("| world h | hour | km | wind level | wind from | off the wind | knots made good | signs | land ahead | land nearest, m | top |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (var h in s.hours)
            Console.WriteLine(string.Format(Inv, "| {0:0.00} | {1:00}:{2:00} | {3:0.00} | {4:0.0} | {5:0} | {6:0} | {7:0.00} | {8} | {9} | {10} | {11:0.0} |", h.world / 3600.0, Mathf.Floor(h.hour), Mathf.Floor(h.hour % 1f * 60f), h.km, h.level, h.windFrom, h.off, h.knots, h.storm ? "storm" : h.signs ? "told" : "", h.land ? "yes" : "", float.IsInfinity(h.landNear) ? "far" : h.landNear.ToString("0", Inv), h.top));
    }

    public static int Run(string[] args)
    {
        int kept = Array.IndexOf(args, "--speeds");
        string speedsFile = kept >= 0 && kept + 1 < args.Length ? args[kept + 1] : null;
        int departAt = Array.IndexOf(args, "--depart");
        double departHours = departAt >= 0 && departAt + 1 < args.Length ? double.Parse(args[departAt + 1], Inv) : 0.0;
        var rest = args.Skip(1).Where((a, k) => !a.StartsWith("--") && (kept < 0 || k != kept) && (departAt < 0 || k != departAt)).ToArray();
        int seed = rest.Length > 0 ? int.Parse(rest[0], Inv) : WorldSites.GameSeed;
        string theme = rest.Length > 1 ? rest[1] : seed == WorldSites.GameSeed ? WorldSites.GameSeedsNearestCity : null;
        bool hours = args.Contains("--hours");
        if (theme == null)
        {
            Console.WriteLine("passage <seed> <kind>: name the city's kind on a seed other than the game's own");
            return 2;
        }
        var watch = System.Diagnostics.Stopwatch.StartNew();
        var p = Passage.To(seed, theme);
        if (p == null)
        {
            Console.WriteLine($"seed {seed} has no {theme} city");
            return 1;
        }
        Console.WriteLine($"# The passage to {p.city} ({theme}), seed {seed}");
        Console.WriteLine();
        Console.WriteLine(string.Format(Inv, "- off its quay's end ({0:0}, {1:0}), {2:0} m out along its seaward ({3:0.00}, {4:0.00}), at ({5:0}, {6:0})", p.quayEnd.x, p.quayEnd.y, Passage.OffQuay, p.seaward.x, p.seaward.y, p.goal.x, p.goal.y));
        Console.WriteLine(string.Format(Inv, "- from the starting island's middle ({0:0}, {1:0}): {2:0.00} km straight, bearing {3:0}; by sea from ({4:0}, {5:0}) off its shore: {6:0.00} km in {7} legs, keeping {8:0} m off any ground shoaler than {9:0} m", p.startingIsland.x, p.startingIsland.y, p.straightFromIsland / 1000f, Passage.BearingOf(p.goal - p.startingIsland), p.from.x, p.from.y, p.Length / 1000f, p.way.Count - 1, Passage.Clear, -Passage.Shoaler));
        Console.WriteLine(string.Format(Inv, "- from the village's dock head ({0:0}, {1:0}): {2:0.00} km straight, bearing {3:0}; by sea from ({4:0}, {5:0}): {6:0.00} km in {7} legs", p.dockHead.x, p.dockHead.y, p.straightFromDock / 1000f, Passage.BearingOf(p.goal - p.dockHead), p.fromDock.x, p.fromDock.y, p.LengthFromDock / 1000f, p.wayFromDock.Count - 1));
        Console.WriteLine($"- islands within {Passage.PassedWithin:0} m of their land's reach along the way from the starting island: {(p.passed.Count == 0 ? "none" : string.Join(", ", p.passed))}");
        Console.WriteLine("- the way's turns: " + string.Join(" ", p.way.Select(w => string.Format(Inv, "({0:0}, {1:0})", w.x, w.y))));
        Console.WriteLine();

        var knots = Speeds(speedsFile);
        PrintSpeeds(knots);
        var sailed = SailAll(p, seed, knots, departHours);
        PrintSailed(p, sailed, departHours);
        if (hours)
            foreach (var s in sailed) PrintHours(s);
        Console.WriteLine();
        Console.WriteLine($"({watch.Elapsed.TotalSeconds:0} s)");
        return 0;
    }
}
