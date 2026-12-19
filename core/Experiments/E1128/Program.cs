// E1128's console program: plans every island within reach of home on several world seeds, times its making (the island maker's whole island, then the raising steps the core can run), counts what it would draw, ranks them beside home and the forest island, times the heaviest again, sets the making against the sail in from where it begins, and draws the maps and bars.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class Swept
{
    public int seed, key = -1;
    public string name, biome, recipe;
    public Vector2 centre;
    public float away, half, shore;
    public double planSeconds;
    public MakingTrial made;
    public bool watched;
    public double Make => planSeconds + made.Total;
    public float SailMetres => Reach.BuildWithin + half - shore;
    public double SailSeconds => SailMetres / BoatPace.Ship;
}

public static class Program
{
    static readonly CultureInfo C = CultureInfo.InvariantCulture;
    static readonly List<string> said = new();

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "docs/research/experiments/1128-heaviest-island";
        int seeds = args.Length > 1 ? int.Parse(args[1], C) : 5;
        float km = args.Length > 2 ? float.Parse(args[2], C) : 30f;
        int repeats = args.Length > 3 ? int.Parse(args[3], C) : 3;
        Directory.CreateDirectory(folder);
        IslandWorld.Current.GrowHome(true);
        HomeVillageLaid.Fill();
        Say($"cores {Environment.ProcessorCount}, seeds 1 to {seeds}, within {km:0} km of home, build within {Reach.BuildWithin:0} m, ship {BoatPace.Ship:0.0} m/s");

        Warm();
        var all = new List<Swept>();
        for (int seed = 1; seed <= seeds; seed++) all.AddRange(Sweep(seed, km));

        Say("");
        Say("round 1: every island once, cold");
        Table(all, folder, "round1", 10);

        Say("");
        Say($"round 2: the top ten of each measure and the watched ones made again {repeats} times, a fresh island maker each time, the least kept");
        var again = all.OrderByDescending(s => s.Make).Take(10)
            .Concat(all.OrderByDescending(s => s.made.Tris).Take(5))
            .Concat(all.OrderByDescending(s => s.made.Plants + s.made.trees + s.made.palms).Take(5))
            .Concat(all.Where(s => s.watched))
            .Concat(all.Where(s => !s.watched).OrderByDescending(s => s.Make).Take(5)).Distinct().ToList();
        foreach (var s in again) Repeat(s, repeats);
        Table(again, folder, "round2", again.Count);

        Say("");
        Say("round 3: where the time goes, by step, the heaviest five against the watched");
        Steps(again);

        Say("");
        Say("round 4: the making against the sail in from where it begins");
        Sail(all, again);

        Say("");
        Say("by biome: islands, mean and most make seconds, most plants, most triangles");
        foreach (var g in all.GroupBy(s => s.biome).OrderByDescending(g => g.Max(s => s.Make)))
            Say($"  {g.Key,-16} {g.Count(),3}  mean {g.Average(s => s.Make):0.00} s  most {g.Max(s => s.Make):0.00} s  plants {g.Max(s => s.made.Plants + s.made.trees + s.made.palms),6}  tris {g.Max(s => s.made.Tris),8}");

        Pictures.Maps(all, folder, seeds, km);
        Pictures.Bars(again, folder);
        foreach (var s in all.OrderByDescending(s => s.Make).Take(3)) Pictures.Island(s, folder);
        foreach (var s in all.Where(s => !s.watched).OrderByDescending(s => s.Make).Take(2)) Pictures.Island(s, folder);
        Say("");
        Say("the heaviest the bench does not watch, against what it watches on the same seed:");
        foreach (var s in all.Where(s => !s.watched).OrderByDescending(s => s.Make).Take(5))
        {
            var light = all.Where(w => w.watched && w.seed == s.seed).OrderBy(w => w.Make).First();
            var heavy = all.Where(w => w.watched && w.seed == s.seed).OrderBy(w => w.Make).Last();
            Say($"  seed {s.seed} {s.name} ({s.biome}) at ({s.centre.x:0}, {s.centre.y:0}): {s.Make:0.00} s, {s.made.Tris} tris, {s.made.Plants} plants; the seed's watched {light.name} {light.Make:0.00} s to {heavy.name} {heavy.Make:0.00} s");
        }
        Pictures.Island(all.First(s => s.seed == 1 && s.name == "forest"), folder);
        Pictures.Island(all.First(s => s.seed == 1 && s.name == "home"), folder);
        File.WriteAllLines(Path.Combine(folder, "run.txt"), said);
    }

    static void Warm()
    {
        MadeIslands.Use();
        var placed = IslandLayout.All(7, IslandWorld.Current.HandMade(7));
        var near = placed.OrderBy(p => World.Distance(p.centre, IslandPlan.Home(7).centre)).Take(3).ToList();
        foreach (var p in near)
        {
            var plan = Plan(7, p, out _);
            if (plan != null) MakingTrial.Make(plan, 7);
        }
        MadeIslands.Stop();
    }

    public static IslandPlan Plan(int seed, PlacedIsland p, out double seconds)
    {
        var source = (MadeIslands)IslandWorld.Current.Source;
        source.Only = p.key;
        var found = new List<IslandPlan>();
        double from = Work.Seconds();
        IslandPlan.Near(seed, p.centre, 1f, found);
        seconds = Work.Seconds() - from;
        source.Only = -1;
        return found.FirstOrDefault(f => (f.centre - p.centre).magnitude < 1f);
    }

    static List<Swept> Sweep(int seed, float km)
    {
        var list = new List<Swept>();
        double began = Work.Seconds();
        MadeIslands.Stop();
        var home = IslandPlan.Home(seed);
        double homeSeconds = Work.Seconds() - began;
        double forestFrom = Work.Seconds();
        var forest = IslandPlan.Forest(seed);
        double forestSeconds = Work.Seconds() - forestFrom;
        list.Add(Hand(seed, "home", home, homeSeconds, home));
        list.Add(Hand(seed, "forest", forest, forestSeconds, home));
        MadeIslands.Use();
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
        var sites = WorldSites.Make(seed, placed);
        int city = sites.cityKeys.Count == 0 ? -1 : sites.cityKeys.OrderBy(k => World.Distance(sites.CentreOf(k), home.centre)).First();
        foreach (var p in placed)
        {
            float away = World.Distance(p.centre, home.centre);
            if (away > km * 1000f) continue;
            var plan = Plan(seed, p, out double planSeconds);
            if (plan == null) continue;
            var s = new Swept
            {
                seed = seed, key = p.key, centre = p.centre, away = away, half = plan.half, shore = Shore(plan),
                name = sites.cityKeys.Contains(p.key) ? (p.key == city ? "city*" : "city") : p.recipe.form.ToString().ToLowerInvariant(),
                biome = p.recipe.biome.id, recipe = $"{p.recipe.scale} {p.recipe.form}, {p.recipe.radius:0} m x{p.recipe.stretch:0.0}, peak {p.recipe.peak:0} m",
                planSeconds = planSeconds, watched = p.key == city,
            };
            s.made = MakingTrial.Make(plan, seed);
            list.Add(s);
        }
        Say($"seed {seed}: {list.Count} islands within {km:0} km ({Work.Seconds() - began:0} processor s)");
        return list;
    }

    static Swept Hand(int seed, string name, IslandPlan plan, double seconds, IslandPlan home) => new Swept
    {
        seed = seed, name = name, biome = name == "home" ? "home" : "forest", recipe = $"{plan.kind}, the plan's own",
        centre = plan.centre, away = World.Distance(plan.centre, home.centre), half = plan.half, shore = Shore(plan),
        planSeconds = seconds, watched = true, made = MakingTrial.Make(plan, seed),
    };

    static float Shore(IslandPlan plan)
    {
        float most = 0f;
        for (int k = 0; k < 72; k++)
        {
            var way = new Vector2(Mathf.Cos(k * 5f * Mathf.Deg2Rad), Mathf.Sin(k * 5f * Mathf.Deg2Rad));
            for (float r = plan.half; r > 0f; r -= 8f)
                if (plan.Height(plan.centre + way * r) > 0f)
                {
                    most = Mathf.Max(most, r);
                    break;
                }
        }
        return most;
    }

    static void Repeat(Swept s, int repeats)
    {
        double bestPlan = s.planSeconds;
        var best = s.made;
        for (int r = 0; r < repeats; r++)
        {
            IslandPlan plan;
            double planSeconds;
            if (s.key < 0)
            {
                MadeIslands.Stop();
                IslandWorld.Current.GrowHome(false);
                IslandWorld.Current.GrowHome(true);
                double from = Work.Seconds();
                plan = s.name == "home" ? IslandPlan.Home(s.seed) : IslandPlan.Forest(s.seed);
                planSeconds = Work.Seconds() - from;
            }
            else
            {
                MadeIslands.Use();
                var placed = IslandLayout.All(s.seed, IslandWorld.Current.HandMade(s.seed));
                plan = Plan(s.seed, placed.First(p => p.key == s.key), out planSeconds);
            }
            var made = MakingTrial.Make(plan, s.seed);
            bestPlan = Math.Min(bestPlan, planSeconds);
            if (made.Total < best.Total) best = made;
        }
        s.planSeconds = bestPlan;
        s.made = best;
    }

    static void Table(List<Swept> list, string folder, string name, int shown)
    {
        var rows = new List<string> { "| rank | seed | island | biome | recipe | km from home | island maker s | steps s | make s | ground n | tris | trees | palms | plants | rocks |", "|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|" };
        var ranked = list.OrderByDescending(s => s.Make).ToList();
        for (int k = 0; k < ranked.Count; k++)
        {
            var s = ranked[k];
            if (k >= shown && !s.watched) continue;
            rows.Add($"| {k + 1} | {s.seed} | {s.name} | {s.biome} | {s.recipe} | {s.away / 1000f:0.0} | {s.planSeconds:0.00} | {s.made.Total:0.00} | {s.Make:0.00} | {s.made.n} | {s.made.Tris} | {s.made.trees} | {s.made.palms} | {s.made.Plants} | {s.made.rocks} |");
        }
        foreach (var r in rows) Say(r);
        File.WriteAllLines(Path.Combine(folder, name + ".md"), rows);
        var csv = new List<string> { "seed,island,key,biome,x,z,km,plan_s,steps_s,make_s,n,ground_tris,cliff_tris,rock_tris,trees,palms,fallen,beach,flora,inland,rocks,stones," + string.Join(",", MakingTrial.Steps.Select(x => x + "_s")) };
        foreach (var s in ranked)
            csv.Add(string.Join(",", new object[] { s.seed, s.name, s.key, s.biome, s.centre.x.ToString("0", C), s.centre.y.ToString("0", C), (s.away / 1000f).ToString("0.0", C), s.planSeconds.ToString("0.000", C), s.made.Total.ToString("0.000", C), s.Make.ToString("0.000", C), s.made.n, s.made.groundTris, s.made.cliffTris, s.made.rockTris, s.made.trees, s.made.palms, s.made.fallen, s.made.beach, s.made.flora, s.made.inland, s.made.rocks, s.made.stones }
                .Concat(MakingTrial.Steps.Select(x => (object)(s.made.seconds.TryGetValue(x, out var t) ? t : 0).ToString("0.000", C)))));
        File.WriteAllLines(Path.Combine(folder, name + ".csv"), csv);
    }

    static void Steps(List<Swept> list)
    {
        var show = list.OrderByDescending(s => s.Make).Take(5).Concat(list.Where(s => s.watched && s.seed == 1)).Concat(list.Where(s => !s.watched).OrderByDescending(s => s.Make).Take(3)).Distinct();
        Say("| seed | island | island maker | " + string.Join(" | ", MakingTrial.Steps) + " |");
        Say("|---|---|---|" + string.Concat(MakingTrial.Steps.Select(_ => "---|")));
        foreach (var s in show)
            Say($"| {s.seed} | {s.name} ({s.biome}) | {s.planSeconds:0.00} | " + string.Join(" | ", MakingTrial.Steps.Select(x => (s.made.seconds.TryGetValue(x, out var t) ? t : 0).ToString("0.00", C))) + " |");
    }

    static void Sail(List<Swept> all, List<Swept> again)
    {
        var worst = again.OrderByDescending(s => s.Make / s.SailSeconds).First();
        Say($"  the sail in at the ship's {BoatPace.Ship:0.0} m/s from {Reach.BuildWithin:0} m off the island's square to its farthest shore: {all.Min(s => s.SailSeconds) / 60:0.0} to {all.Max(s => s.SailSeconds) / 60:0.0} min");
        Say($"  the making's most share of it: {worst.Make:0.00} s of {worst.SailSeconds:0} s ({100 * worst.Make / worst.SailSeconds:0.0}%), seed {worst.seed} {worst.name} ({worst.biome})");
        Say($"  islands whose making outlasts the sail: {all.Count(s => s.Make >= s.SailSeconds)} of {all.Count}");
        float sprint = 12f;
        Say($"  at {sprint:0} m/s (a jump's pace, faster than any boat): most share {all.Max(s => s.Make / (s.SailMetres / sprint)) * 100:0.0}%");
    }

    public static void Say(string line)
    {
        Console.WriteLine(line);
        said.Add(line);
    }
}
