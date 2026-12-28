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
                var o = new LandRead(new FreshLand(Island(s), GroundLayers.WeatherFrom(s))).harbour;
                Console.WriteLine($"{s}: score {o.score:0.00} deep {o.deepOff:0} shut {o.sheltered:0.00} ground {o.ground:0.00} water {o.water:0.00} at {o.shore.x:0},{o.shore.y:0}");
            }
        if (what == "map") Map(folder, int.Parse(args[2]));
    }

    public static double Spent() => System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;

    static double Seconds(double since) => Spent() - since;

    public static IslandShape Island(int seed) => FreshIsland.Shape(seed);

    static void Lands(string folder, IEnumerable<int> seeds)
    {
        var row = new List<Picture>();
        foreach (int s in seeds)
        {
            double began = Spent();
            var shape = Island(s);
            var land = new FreshLand(shape, GroundLayers.WeatherFrom(s));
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
        var land = new FreshLand(shape, GroundLayers.WeatherFrom(seed));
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
    }

    public static Relief Shaded(Field f)
    {
        var r = new Relief(f.wide, f.wide, f.cell) { origin = f.from };
        Array.Copy(f.v, r.h, f.v.Length);
        r.Peaked();
        return r;
    }
}
