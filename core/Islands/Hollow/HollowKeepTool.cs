using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

// The city in the hollow kept in a file for play (HollowKept): `hollow-keep <file>` makes its shapes, writes them, reads them again and lays the light on them as they will be drawn (some minutes), writes the whole and says its size, its parts and how long it takes to read; `--dark` lays no light (seconds), `--rays 16` lays it coarser.
[PlaceTool("hollow-keep")]
public static class HollowKeepTool
{
    public static int Run(string[] args)
    {
        var numbers = System.Globalization.CultureInfo.InvariantCulture;
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = numbers;
        if (args.Length < 2)
        {
            Console.WriteLine("hollow-keep <file> [--dark] [--rays 40]");
            return 1;
        }
        string file = args[1];
        int rays = Array.IndexOf(args, "--rays") is var r && r > 0 ? int.Parse(args[r + 1], numbers) : HollowLit.Rays;
        var clock = Stopwatch.StartNew();
        double Now() => clock.Elapsed.TotalSeconds;
        void Told(string what) => Console.WriteLine(FormattableString.Invariant($"{Now(),6:0.0} s  {what}"));
        var made = new HollowMade(Now);
        Told("made: " + made.took);
        made.Kept().Write(file);
        var kept = HollowKept.Read(file, Now);
        if (!args.Contains("--dark"))
        {
            HollowLit.Lay(kept, made.lamps, Told, rays);
            kept.Write(file);
        }
        Told(FormattableString.Invariant($"written: {new FileInfo(file).Length / 1e6:0.0} MB"));
        double least = double.MaxValue;
        for (int i = 0; i < 3; i++)
        {
            double from = Now();
            kept = HollowKept.Read(file, Now);
            least = Math.Min(least, Now() - from);
        }
        Told(FormattableString.Invariant($"read in {least:0.00} s at best: {kept.took}"));
        Told(HollowCounted.Whole(kept));
        return 0;
    }
}
