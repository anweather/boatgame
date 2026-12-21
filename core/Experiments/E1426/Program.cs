// Experiment #1426: would a valley fire that runs uphill faster than down make a hillside fire something a crew reads? A made hillside of the valley's own grass at 0, 5, 10, 15, 20 and 30 degrees, a fire lit in its middle in calm air, the cells reached upslope and downslope in a minute, with and without the upslope share (SlopeTrial), its gain found by bisection for 2 : 1 at 10 degrees; then the valley isle itself, a fire lit at a grass hill's foot and on its top, two minutes, pictured over its shaded relief, still and with a wind up the hill.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Chem;
using UnityEngine;
using CellWorld = Chem.World;

static class Program
{
    const int Minute = 360, Size = 384;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly (int x, int y)[] Corners = { (300, 300), (700, 1100), (1200, 500), (500, 900), (1000, 1300), (200, 1500) };

    static string root, outDir;
    static ValleyCells valley;

    static string Find(string rel)
    {
        var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, rel))) dir = dir.Parent;
        return dir?.FullName ?? throw new DirectoryNotFoundException(rel);
    }

    static Rules ReadRules() => ValleyChemistry.ReadRules(Path.Combine(root, "unity/Assets/StreamingAssets/Chemistry"));

    static (int up, int down, int burnt) HillFire(float degrees, double gain, (int x, int y) corner, bool turned, out bool[,] seen)
    {
        var src = new HillSource(valley, Size, degrees, corner.x, corner.y, turned);
        var world = new CellWorld(ReadRules(), Size, Size, ValleyChemistry.Seed);
        world.MakeFrom(src);
        world.SetAllActive(true);
        var slope = new SlopeTrial(world, src.HeightOf, src.cellMetres, gain);
        int m = Size / 2;
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++) world.Apply(m + dx, m + dy, "fire");
        for (int t = 0; t < Minute; t++)
        {
            slope.BeforeTick();
            world.Step();
        }
        if (world.RngState != ValleyChemistry.Seed) throw new InvalidOperationException("the dice' stream was drawn from");
        int up = 0, down = 0, burnt = 0;
        seen = new bool[Size, Size];
        var made = new Cell();
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
            {
                var c = world.At(x, y);
                src.Make(x, y, made);
                if (c.Fire <= 0 && c.T == made.T) continue;
                seen[x, y] = true;
                burnt++;
                up = Math.Max(up, turned ? y - m : m - y);
                down = Math.Max(down, turned ? m - y : y - m);
            }
        return (up, down, burnt);
    }

    static (double up, double down, double burnt) Mean(float degrees, double gain)
    {
        var r = new (int up, int down, int burnt)[2 * Corners.Length];
        Parallel.For(0, r.Length, i => r[i] = HillFire(degrees, gain, Corners[i / 2], i % 2 == 1, out _));
        return (r.Average(v => v.up), r.Average(v => v.down), r.Average(v => v.burnt));
    }

    static void Main(string[] args)
    {
        root = Find("unity/Assets/StreamingAssets/Chemistry");
        outDir = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(outDir);
        valley = ValleyCells.Read(Path.Combine(root, "unity/Assets/StreamingAssets/ValleyIsle"));
        var o = new StringBuilder();
        double lo = 0, hi = 3000;
        for (int i = 0; i < 11; i++)
        {
            double mid = 0.5 * (lo + hi);
            var r = Mean(10f, mid);
            if (r.up / r.down > 2.0) hi = mid; else lo = mid;
            Console.Error.WriteLine($"gain {mid:0} : {r.up:0.0} up / {r.down:0.0} down");
        }
        double gain = Math.Round(0.5 * (lo + hi));
        o.AppendLine(string.Format(Inv, "A made hillside of the valley's own grass ({0} x {0} cells of {1} m), a fire lit on its middle 3 x 3 in calm air, one minute ({2} ticks); the mean of {3} corners of the isle's grass noise, each with the hill rising north and south. The upslope share is Gain x (rise / run)^{4}, owed in thousandths: Gain {5} (bisected for 2 : 1 at 10 degrees), so {6} thousandths a tick at 10 degrees, {7} at 20, {8} at 30, on plain grass (times its catch over plain grass's: 1.43 on dry grass, 0.63 on lush).", Size, valley.ground.cell, Minute, Corners.Length, SlopeTrial.Bend, gain, SlopeTrial.Share(gain, SlopeTrial.RiseOf(10)), SlopeTrial.Share(gain, SlopeTrial.RiseOf(20)), SlopeTrial.Share(gain, SlopeTrial.RiseOf(30))));
        o.AppendLine();
        o.AppendLine("| slope | today: up / down cells | today: burnt | with the share: up / down cells | up : down | burnt |");
        o.AppendLine("|---|---|---|---|---|---|");
        var curve = new List<(float deg, double ratio, double upToday, double up, double down)>();
        foreach (float deg in new[] { 0f, 5f, 10f, 15f, 20f, 25f, 30f })
        {
            var t = Mean(deg, 0);
            var s = Mean(deg, gain);
            curve.Add((deg, s.up / s.down, t.up, s.up, s.down));
            o.AppendLine(string.Format(Inv, "| {0} degrees | {1:0} / {2:0} | {3:0} | {4:0} / {5:0} | {6:0.0} : 1 | {7:0} |", deg, t.up, t.down, t.burnt, s.up, s.down, s.up / s.down, s.burnt));
            Console.Error.WriteLine($"{deg} deg done");
        }
        HillFire(10f, 0, Corners[0], false, out var flat10);
        HillFire(10f, gain, Corners[0], false, out var slope10);
        HillFire(20f, gain, Corners[0], false, out var slope20);
        Pictures.Hills(Path.Combine(outDir, "made-hill.png"), new[] { ("10 DEG TODAY", flat10), ("10 DEG WITH SLOPE", slope10), ("20 DEG WITH SLOPE", slope20) });
        Pictures.Curve(Path.Combine(outDir, "up-to-down.png"), curve);
        o.AppendLine();
        o.Append(Isle.Run(valley, gain, outDir, Path.Combine(root, "unity/Assets/StreamingAssets/Chemistry")));
        File.WriteAllText(Path.Combine(outDir, "numbers.md"), o.ToString());
        Console.Write(o.ToString());
    }
}
