using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

// The two ways to the city in the cave kept in a file for play (WaysKept): `hollow-ways-keep <file>` makes their rock, water and things, lays the light, writes them, reads them again and says their size; `--rays 12` lays the light coarser.
[PlaceTool("hollow-ways-keep")]
public static class WaysKeepTool
{
    public static WaysKept Made(HollowWays ways)
    {
        var things = new HollowMade(WaysThings.Made(ways));
        var kept = new WaysKept { rock = new WaysMade(ways).pieces, water = WaysWaterMade.Of(ways), cells = things.cells.ConvertAll(c => new HollowCell { town = c }) };
        var looks = TownCell.Looks(things.cells.SelectMany(c => c.parts).SelectMany(p => p).Select(s => s.look)).OrderBy(l => l, StringComparer.Ordinal).ToList();
        foreach (var c in things.cells) c.Lot(looks);
        kept.looks = looks;
        return kept;
    }

    public static int Run(string[] args)
    {
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        if (args.Length < 2)
        {
            Console.WriteLine("hollow-ways-keep <file> [--rays 24]");
            return 1;
        }
        var clock = Stopwatch.StartNew();
        double Now() => clock.Elapsed.TotalSeconds;
        void Told(string what) => Console.WriteLine(FormattableString.Invariant($"{Now(),6:0.0} s  {what}"));
        int at = Array.IndexOf(args, "--rays");
        var ways = new HollowWays();
        var kept = Made(ways);
        Told($"{kept.rock.Count} cubes of rock, {kept.water.Count} sheets of water, {kept.cells.Count} heaps of things");
        WaysLit.Lay(ways, kept, Told, at > 0 ? int.Parse(args[at + 1]) : WaysLit.Rays);
        kept.Write(args[1]);
        kept = WaysKept.Read(args[1], Now);
        Told(FormattableString.Invariant($"written: {new FileInfo(args[1]).Length / 1e6:0.0} MB, read again in {kept.took}"));
        Told(WaysCounted.Whole(kept));
        return 0;
    }
}
