using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

// The city in the hollow kept in a file for play (HollowKept): `hollow-keep <file>` makes its shapes, writes them, reads them again and lays the light on them as they will be drawn (some minutes), writes the whole and says its size, its parts and how long it takes to read; `--dark` lays no light (seconds), `--rays 16` lays it coarser, `--light-from <file>` takes the light another such file has, when its rock and town are the same to the corner (after a change to the people or their clothes alone).
[PlaceTool("hollow-keep")]
public static class HollowKeepTool
{
    public static int Run(string[] args)
    {
        var numbers = System.Globalization.CultureInfo.InvariantCulture;
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = numbers;
        if (args.Length < 2)
        {
            Console.WriteLine("hollow-keep <file> [--dark] [--rays 40] [--light-from <file>]");
            return 1;
        }
        string file = args[1];
        int rays = Array.IndexOf(args, "--rays") is var r && r > 0 ? int.Parse(args[r + 1], numbers) : HollowLit.Rays;
        var clock = Stopwatch.StartNew();
        double Now() => clock.Elapsed.TotalSeconds;
        void Told(string what) => Console.WriteLine(FormattableString.Invariant($"{Now(),6:0.0} s  {what}"));
        if (Array.IndexOf(args, "--light-from") is var own && own > 0 && Path.GetFullPath(args[own + 1]) == Path.GetFullPath(file)) throw new ArgumentException("--light-from is the file to be written: name another");
        var made = new HollowMade(Now);
        Told("made: " + made.took);
        made.Kept().Write(file);
        var kept = HollowKept.Read(file, Now);
        if (Array.IndexOf(args, "--light-from") is var l && l > 0)
        {
            Taken(HollowKept.Read(args[l + 1], Now), kept);
            kept.Write(file);
        }
        else if (!args.Contains("--dark"))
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
        if (kept.box != null && HollowCounted.Walked(kept) is var (metres, dark, darkest)) Told($"the ground is seen by the lamps on {metres - dark} of {metres} metres of way; dark: {darkest}");
        return 0;
    }

    static void Taken(HollowKept from, HollowKept to)
    {
        static void Same(Vector3[] a, Vector3[] b, string what)
        {
            if (!a.SequenceEqual(b)) throw new InvalidOperationException($"{what} is not as it was when the light was laid: lay it again");
        }
        if (from.rock.Count != to.rock.Count || from.cells.Count != to.cells.Count) throw new InvalidOperationException("not the same rock and town: lay the light again");
        for (int i = 0; i < to.rock.Count; i++)
            foreach (var (a, b) in new[] { (from.rock[i].near, to.rock[i].near), (from.rock[i].far, to.rock[i].far) })
            {
                Same(a.at, b.at, "the rock");
                b.light = a.light;
            }
        for (int i = 0; i < to.cells.Count; i++)
        {
            HollowCell a = from.cells[i], b = to.cells[i];
            Vector3[] All(HollowCell c) => c.town.near.Concat(c.town.rooms).Append(c.town.plain).Where(t => t != null).SelectMany(t => t.shape.vertices).ToArray();
            Same(All(a), All(b), "the town");
            (b.near, b.rooms, b.plain) = (a.near, a.rooms, a.plain);
        }
        (to.box, to.lake) = (from.box, from.lake);
    }
}
