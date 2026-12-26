// After the storm the island runs with water (#1748): `e1748 falls <seed> [how many]` counts the thin falls and the streams of a world's highest islands, with home, the forest island and the Evening Door, how much drains to them and how long each runs after a shower of ten minutes; `e1748 storms <seed> <key>` times the weather's past there, says when its own rain falls in the first six hours, and names a ford a stream; `e1748 laid <seed> <key, home, forest or door> <folder> <minutes of rain>` writes what the sea bench draws of it (--run-off <folder> --since 10).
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
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        int seed = int.Parse(args[1]);
        if (args[0] == "storms") return Storms(seed, args[2]);
        if (args[0] == "laid")
        {
            Directory.CreateDirectory(args[3]);
            var plan = PlanOf(seed, args[2]);
            Console.WriteLine($"its middle: {plan.centre.x:0.0} {plan.centre.y:0.0}");
            File.WriteAllText(Path.Combine(args[3], "runoff.json"), RunOffLaid.Write(args[3], plan, float.Parse(args[4]), -1f));
            return 0;
        }
        int most = args.Length > 2 ? int.Parse(args[2]) : 8;
        var source = MadeIslands.Use();
        Console.WriteLine("island\thigh\tacross\tfalls\tmedian drop\ttallest\tbroadest drains m2\tleft after 0, 5, 10, 30, 90 min\tstreams\tlargest drains\tmost m3/s\ttriangles\tseconds");
        Said("home", IslandWorld.Current.Home(seed));
        Said("forest", IslandPlan.Forest(seed));
        Said("the Evening Door", PlanOf(seed, "door"));
        foreach (var placed in IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).OrderByDescending(p => p.recipe.peak).Take(most))
        {
            source.Only = placed.key;
            var into = new List<IslandPlan>();
            source.In(seed, placed.i, placed.j, into);
            Said($"{placed.key} {placed.recipe.biome.id} {placed.recipe.form}", into[0]);
        }
        return 0;
    }

    static double Ms(string what, Action ask)
    {
        double Spent() => Cost.SpentSince(Array.Empty<long>(), name => name == what);
        double before = Spent();
        using (Cost.Of(what)) ask();
        return Spent() - before;
    }

    static void Said(string name, IslandPlan plan)
    {
        RunOffGround g = null;
        double took = Ms("gullies", () => g = RunOffAnswered.For(plan)) / 1000.0;
        const double begins = 12000.0, ends = begins + 600.0;
        float Rain(double t) => t >= begins && t < ends ? 1f : 0f;
        int Left(double after)
        {
            var past = RainPast.At(ends + after, Rain);
            return g.falls.Count(f => RunOff.Shown(RunOff.Flow(f.drains, past, ends + after)) > 0.05f);
        }
        var drops = g.falls.Select(f => f.Drop).OrderBy(d => d).ToList();
        float highest = g.streams.Count == 0 ? 0f : Enumerable.Range(0, 60).Max(m => RunOff.Flow(g.streams[0].drains, RainPast.At(begins + m * 60.0, Rain), begins + m * 60.0));
        Console.WriteLine($"{name}\t{g.highest:0}\t{2f * plan.half:0}\t{g.falls.Count}\t{(drops.Count > 0 ? drops[drops.Count / 2] : 0f):0}\t{(drops.Count > 0 ? drops[^1] : 0f):0}\t{(g.falls.Count > 0 ? g.falls.Max(f => f.drains.drains) : 0f):0}\t{Left(0)}, {Left(300)}, {Left(600)}, {Left(1800)}, {Left(5400)}\t{g.streams.Count}\t{(g.streams.Count > 0 ? g.streams[0].drains.drains : 0f):0}\t{highest:0.0}\t{g.falls.Sum(f => 2 * (f.at.Count - 1))}\t{took:0.00}");
    }

    static IslandPlan PlanOf(int seed, string key)
    {
        if (key == "home") return IslandWorld.Current.Home(seed);
        if (key == "forest") return IslandPlan.Forest(seed);
        if (key == "door")
        {
            var folder = Path.Combine("unity/Assets/StreamingAssets", EveningDoorHanded.FolderName);
            var rock = DoorRock.Read(folder);
            EveningDoorHanded.HandIn(IslandWorld.Current, EveningDoorHanded.Read(folder, rock), rock);
            return IslandWorld.Current.EveningDoor(seed);
        }
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).Find(p => p.key == int.Parse(key));
        var source = MadeIslands.Use();
        source.Only = placed.key;
        var into = new List<IslandPlan>();
        source.In(seed, placed.i, placed.j, into);
        return into[0];
    }

    static int Storms(int seed, string key)
    {
        var plan = PlanOf(seed, key);
        var g = RunOffAnswered.For(plan);
        Console.WriteLine($"its middle: {plan.centre.x:0.0} {plan.centre.y:0.0}");
        var rain = new WeatherThen(seed, Pace.Settings, 0f).RainRound(plan.centre);
        var now = new RunOffNow(g, plan.half);
        double first = Ms("first", () => now.At(20000.0, rain));
        Console.WriteLine($"the first look at three hours of rain at {RunOffNow.Places} places: {first:0} ms");
        double steps = Ms("steps", () => { for (int k = 1; k <= 60; k++) now.At(20000.0 + k * RainPast.Step, rain); });
        Console.WriteLine($"each {RainPast.Step:0} s after: {steps / 60.0:0.00} ms");
        double between = Ms("between", () => { for (int k = 1; k <= 60; k++) now.At(21200.0 + k * 0.01, rain); });
        Console.WriteLine($"each look between: {between / 60.0:0.00} ms");
        bool was = false;
        for (double t = 0.0; t < 6 * 3600.0; t += 60.0)
        {
            bool rains = rain(Vector2.zero, t) > 0.05f;
            if (rains != was) Console.WriteLine($"{t / 60.0:0} min: rain {(rains ? "begins" : "ends")}");
            was = rains;
        }
        foreach (var s in g.streams)
            for (int k = 3; k < s.at.Count - 3; k++)
            {
                float slope = (s.at[k - 2].y - s.at[k + 2].y) / (s.at[k - 2] - s.at[k + 2]).magnitude;
                if (s.at[k].y is < 4f or > 25f || slope > 0.05f) continue;
                Console.WriteLine($"a ford: {s.at[k].x:0.0} {s.at[k].y:0.0} {s.at[k].z:0.0}, slope {slope:0.000}, half {s.half[k]:0.0}, on toward {s.at[k + 2].x:0.0} {s.at[k + 2].z:0.0}, drains {s.drains.drains:0}, mouth {s.mouth.x:0} {s.mouth.y:0}, seaward {s.seaward.x:0.00} {s.seaward.y:0.00}");
                break;
            }
        return 0;
    }
}
