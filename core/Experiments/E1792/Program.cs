// Experiment #1792: a great city from scratch, land first. dotnet run --project core/Experiments/E1792 -c Release -- <what> <folder> <seed> ...
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    public static void Main(string[] args)
    {
        string what = args[0], folder = args[1];
        Directory.CreateDirectory(folder);
        if (what == "lands") Lands(folder, args.Skip(2).Select(int.Parse));
        if (what == "harbours")
            foreach (int s in args.Skip(2).Select(int.Parse))
            {
                var o = new LandRead(new FreshLand(Island(s), GroundLayers.WeatherFrom(s), Chalk)).harbour;
                Console.WriteLine($"{s}: score {o.score:0.00} deep {o.deepOff:0} shut {o.sheltered:0.00} ground {o.ground:0.00} water {o.water:0.00} at {o.shore.x:0},{o.shore.y:0}");
            }
        if (what == "near")
        {
            var city = new FreshCity(Island(int.Parse(args[2])), new Vector2(0.6f, 0.8f), int.Parse(args[2]), Chalk);
            var at = new Vector2(float.Parse(args[3]), float.Parse(args[4]));
            foreach (var p in city.plots.all.Where(p => (p.at - at).magnitude < 22f)) Console.WriteLine($"{p.type} {p.at} front {p.front} {p.wide} by {p.deep} at {p.y:0.00} on {p.on?.name}");
            for (float y = 9f; y >= -9f; y -= 1f) Console.WriteLine(string.Join(" ", Enumerable.Range(-9, 19).Select(x => $"{city.level.ground[at + new Vector2(x, y)]:0.0}/{city.level.owner[city.level.ground.CellOf(at + new Vector2(x, y))]}".PadLeft(9))));
        }
        if (what == "map") Map(folder, int.Parse(args[2]));
        if (what == "near-life") Near.Say(int.Parse(args[2]), new Vector2(float.Parse(args[3]), float.Parse(args[4])), args.Length > 5 ? new Vector2(float.Parse(args[5]), float.Parse(args[6])) : WorldSites.WeatherFrom(WorldSites.GameSeed));
        if (what == "dirt-life")
            foreach (int s in args.Skip(2).Select(int.Parse)) DirtLife.Write(Path.Combine(folder, s.ToString()), s);
        if (what == "life-kind") LifeKind.Said(folder, args[2], args.Skip(3).Select(int.Parse));
        if (what == "life-pair")
            foreach (int s in args.Skip(2).Select(int.Parse)) LifePair.Write(Path.Combine(folder, s.ToString()), s);
        if (what == "living")
            foreach (int s in args.Skip(2).Select(int.Parse)) Living.Write(Directory.CreateDirectory(Path.Combine(folder, s.ToString())).FullName, s);
    }

    public static double Spent() => System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;

    static double Seconds(double since) => Spent() - since;

    public static IslandShape Island(int seed) => FreshIsland.Shape(Chalk.land, seed);

    static CityRecipe Chalk => CityRecipes.Kept("chalk");

    static void Lands(string folder, IEnumerable<int> seeds)
    {
        var row = new List<Picture>();
        foreach (int s in seeds)
        {
            double began = Spent();
            var shape = Island(s);
            var land = new FreshLand(shape, GroundLayers.WeatherFrom(s), Chalk);
            Console.WriteLine($"{s}: {shape.recipe.Line()} {land.worn.wide} wide, peak {land.hills.v.Max():0} to {land.worn.v.Max():0}, {land.streams.all.Count} streams, the longest {land.streams.all.Select(b => b.many * 2).DefaultIfEmpty().Max()} m; {Seconds(began):0.0} s");
            row.Add(Shaded(land.worn).Hillshade(520, 1.5f));
        }
        Relief.Row(row).Save(Path.Combine(folder, "lands.png"));
    }

    static void Map(string folder, int seed)
    {
        double began = Spent();
        double last = 0.0;
        void Said(string step)
        {
            Console.WriteLine($"{step}: {Seconds(began) - last:0.00} s");
            last = Seconds(began);
        }
        var shape = Island(seed);
        Said("the island");
        var land = new FreshLand(shape, GroundLayers.WeatherFrom(seed), Chalk);
        Said("1 the land");
        var read = new LandRead(land);
        Said("2 the land read");
        var districts = new Districts(read);
        Said("3 the districts");
        var ways = new MainWays(districts);
        Said("4 the main ways");
        foreach (var d in districts.all) Console.WriteLine($"  {d.kind} {d.at.x:0},{d.at.y:0} {d.cells * 16} m2: {d.why}");
        foreach (var w in ways.all) Console.WriteLine($"  {w.name} {w.Length:0} m, steepest {Enumerable.Range(1, w.line.Count - 1).Max(k => Mathf.Abs(w.line[k].y - w.line[k - 1].y) / (w.Flat(k) - w.Flat(k - 1)).magnitude):0.00}: {w.why}");
        Console.WriteLine($"  {ways.bridges.Count} bridges");
        Maps.Write(folder, seed, ways);
        Spent();
        var level = new Levelled(ways);
        level.Again();
        Said("5 the ground levelled");
        Console.WriteLine($"  {level.ways.Count - ways.all.Count} terraces, {level.ways.Skip(ways.all.Count).Sum(w => w.Length):0} m; cut {level.cut:0} m3, filled {level.filled:0} m3; walls {level.WallMetres(false):0} m, cuts {level.WallMetres(true):0} m; " + string.Join(", ", level.courts.Select(c => $"{c.name} at {c.y:0.0}")));
        Maps.Level(folder, "5", level);
        Said("(written)");
        var side = new SideStreets(level);
        Said("6 the side streets");
        Console.WriteLine($"  {level.ways.Count} ways, {level.ways.Sum(w => w.Length):0} m; {side.corners.Count} corners: {string.Join(", ", side.corners.GroupBy(c => c.reason).Select(g => $"{g.Count()} {g.Key}"))}; ends: {string.Join(", ", side.ends.Select(e => e.reason))}; {side.Pieces().Distinct().Count()} pieces");
        Maps.Level(folder, "6", level, side);
        Said("(written)");
        var plots = new FreshPlots(side);
        Said("7 the plots");
        Console.WriteLine($"  {plots.Houses} homes, {plots.all.Count - plots.Houses} others ({string.Join(", ", plots.all.Where(p => !p.Home).Select(p => p.type))}); without {string.Join(", ", plots.without)}; {string.Join(", ", plots.all.Where(p => p.Home).GroupBy(p => p.district.kind).Select(g => $"{g.Key} {g.Count()}"))}");
        Maps.Level(folder, "7", level, side, plots);
        Said("(written)");
        var life = new FreshLife(plots, Chalk.name, seed);
        Said("8 the life");
        Console.WriteLine($"  {life.plan.people} people, {string.Join(", ", life.plan.FurnitureByKind().Select(f => f.Value + " " + f.Key))}");
    }

    public static Relief Shaded(LandField f)
    {
        var r = new Relief(f.wide, f.wide, f.cell) { origin = f.from };
        Array.Copy(f.v, r.h, f.v.Length);
        r.Peaked();
        return r;
    }
}
