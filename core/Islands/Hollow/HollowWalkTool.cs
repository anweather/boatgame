using System;
using System.Linq;

// The kept hollow walked: `hollow-walk <file>` says what was tried of each kind, how many were wrong and where (HollowWalked), some seconds.
[PlaceTool("hollow-walk")]
public static class HollowWalkTool
{
    public static int Run(string[] args)
    {
        HollowTown.solid = new HollowSolid();
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var kept = HollowKept.Read(args[1], () => clock.Elapsed.TotalSeconds);
        var walked = new HollowWalked(kept);
        for (int i = 2; i + 2 < args.Length && args[i] != "each"; i += 3)
        {
            var p = new UnityEngine.Vector3(float.Parse(args[i]), float.Parse(args[i + 1]), float.Parse(args[i + 2]));
            foreach (var q in walked.feet.Near(p, 0.08f, 1.5f, 1.5f).Take(12)) Console.WriteLine(FormattableString.Invariant($"AT {q.at.x:0.00} {q.at.y:0.00} {q.at.z:0.00} of {q.source}, stands {q.stands}, reached {q.reached}, clear {q.clear:0.0}, {walked.feet.Stopped(q.at)}"));
        }
        foreach (var (kind, (tried, wrong)) in walked.counted) Console.WriteLine($"{kind}: {tried - wrong} of {tried}");
        foreach (var f in walked.faults.Where(f => f.StartsWith("something")).Where((_, i) => i % 40 == 0)) Console.WriteLine("HOLE " + f);
        foreach (var g in walked.faults.GroupBy(f => string.Join("|", f.Split('|').Take(2)) + (args.Contains("each") ? f : ""))) Console.WriteLine($"FAULT {g.First()} ({g.Count()})");
        Console.WriteLine(FormattableString.Invariant($"{walked.feet.Area:0} square metres walked, {walked.climbed} ladders, {clock.Elapsed.TotalSeconds:0.0} s"));
        return walked.faults.Count == 0 ? 0 : 1;
    }
}
