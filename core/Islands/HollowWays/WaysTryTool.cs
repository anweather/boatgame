using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

// The two ways' rock made and gone through at once, with nothing kept: `hollow-ways-try` says how many cubes and triangles it is, and how each leg went on the shapes a body meets; `hollow-ways-try <word>` tries the legs with that word alone; `hollow-ways-try --shut <file>` looks for holes in the kept rock and for rock that is not shown.
[PlaceTool("hollow-ways-try")]
public static class WaysTryTool
{
    public static List<HollowRockPiece> City()
    {
        var solid = new HollowSolid();
        HollowTown.solid = solid;
        HollowTown.Lay(new HollowShapes());
        return HollowRockMade.Of(solid);
    }

    public static int Run(string[] args)
    {
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        var clock = Stopwatch.StartNew();
        if (args.Length > 2 && args[1] == "--shut")
        {
            var kept = WaysKept.Read(args[2], () => clock.Elapsed.TotalSeconds);
            var shut = new WaysShut(new HollowWays(), kept, 600, 1500);
            Console.WriteLine($"{clock.Elapsed.TotalSeconds:0.0} s  {shut.looks} looks, {shut.holes} through a hole, {shut.unseen} at rock that is not shown");
            foreach (var (from, way) in shut.where.Where((_, i) => i % 12 == 0).Concat(shut.fell)) Console.WriteLine($"  from {from} toward {way}");
            return shut.holes == 0 ? 0 : 1;
        }
        var ways = new HollowWays();
        var made = new WaysMade(ways);
        int Tris(Func<WaysPiece, WaysPart> of) => made.pieces.Sum(p => of(p).tris.Length / 3);
        Console.WriteLine($"{clock.Elapsed.TotalSeconds:0.0} s  {made.pieces.Count} cubes ({string.Join(", ", made.pieces.GroupBy(p => p.size).OrderBy(g => g.Key).Select(g => $"{g.Count()} of {g.Key:0.0} m with {g.Sum(p => p.near.tris.Length / 3) / 1000} thousand"))}), {Tris(p => p.near) / 1000} thousand triangles near, {Tris(p => p.far) / 1000} far, {Tris(p => p.bed) / 1000} of bed, {made.pieces.Sum(p => p.near.at.Length) / 1000} thousand corners");
        var city = City();
        Console.WriteLine($"{clock.Elapsed.TotalSeconds:0.0} s  the city's rock, {CityOpened.Open(ways, city)} of its triangles taken away at the mouths");
        var walked = new WaysWalked(ways, made.pieces, city);
        Console.WriteLine($"{clock.Elapsed.TotalSeconds:0.0} s  the shapes sorted, {walked.shape.Triangles} triangles");
        Parallel.ForEach(walked.Legs().Where(l => args.Length < 2 || l.what.Contains(args[1])), l => walked.Goes(l.what, l.walker(), l.most));
        foreach (string s in walked.told) Console.WriteLine(s);
        Console.WriteLine($"{clock.Elapsed.TotalSeconds:0.0} s  {walked.faults.Count} faults");
        return walked.faults.Count == 0 ? 0 : 1;
    }
}
