// The island tool's reef-runs [worlds]: the core's raft brought in from sea to the reefed beaches near home, once with two marks kept in line on the gap and once steered for the beach alone, in fair winds, from the middle and from both sides; how often it touches, how far aside of the gap's middle it crosses, and how that would be if the same gaps were narrower (#1782, leading marks).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

[PlaceTool("reef-runs")]
public static class ReefRunsTool
{
    public const float From = 620f, Behind = 70f;
    static readonly float[] Tried = { 28f, 20f, 16f, 12f, 9f };
    static readonly (float aside, float off, float wind)[] Runs = { (0f, 0f, 2f), (160f, 30f, 2f), (-160f, 30f, 2f), (160f, -30f, 3f), (-160f, -30f, 3f) };

    public static QuickRun.MarkedWay WayIn(IslandShape shape)
    {
        var r = shape.recipe;
        Vector2 way = IslandShape.Compass(shape.beachBearings[0]), across = new(way.y, -way.x);
        float shore = r.Reach, reef = 0f;
        for (; shore > 0f && shape.Inland(way * shore, out _) < 0f; shore -= 0.25f)
            if (reef == 0f && -shape.Inland(way * shore, out _) <= r.reefOut + r.reefWidth * 0.5f) reef = shore;
        Vector2 To(Vector2 p) => across * p.x + way * (shore + p.y);
        Vector2 Back(Vector2 p) => new(Vector2.Dot(p, across), Vector2.Dot(p, way) - shore);
        float reefAt = reef - shore;
        return new QuickRun.MarkedWay { toWorld = To, toWay = Back, ground = shape.Height, near = Vector2.zero, far = new Vector2(0f, -Behind), reefAt = reefAt, inside = Mathf.Max(12f, reefAt - r.reefWidth) };
    }

    public static int Run(string[] args)
    {
        int seeds = args.Length > 1 ? int.Parse(args[1]) : 6;
        var isles = new List<(int world, IslandShape shape)>();
        for (int s = 1; s <= seeds; s++)
            foreach (var p in IslandLayout.All(s, IslandWorld.Current.HandMade(s)))
                if (p.recipe.reef != ReefKind.None && World.Distance(p.centre, World.HomeCentre) < 12000f) isles.Add((s, new IslandShape(p.recipe)));
        var all = new List<(bool marks, QuickRun.Marks run, int world)>();
        var work = (from i in isles from m in new[] { true, false } from run in Runs select (i, m, run)).ToList();
        Parallel.ForEach(work, new ParallelOptions { MaxDegreeOfParallelism = 4 }, x =>
        {
            var got = QuickRun.InByTheMarks(WayIn(x.i.shape), x.run.aside, From, x.run.off, x.run.wind, x.m);
            lock (all) all.Add((x.m, got, x.i.world));
        });
        Console.WriteLine($"{isles.Count} islands, {work.Count} runs");
        Console.WriteLine("| helm | runs | came in | touched as it is | aside of the middle, half of them | nine in ten | the most | " + string.Join(" | ", Tried.Select(w => $"would clear {w:0} m")) + " |");
        Console.WriteLine("|---|---|---|---|---|---|---|" + string.Concat(Tried.Select(_ => "---|")));
        foreach (bool m in new[] { true, false })
        {
            var g = all.Where(a => a.marks == m).ToList();
            var off = g.Where(a => a.run.across).Select(a => Mathf.Abs(a.run.off)).OrderBy(v => v).ToList();
            string At(float share) => off.Count == 0 ? "-" : off[Mathf.Min(off.Count - 1, (int)(off.Count * share))].ToString("0.0");
            Console.WriteLine($"| {(m ? "the two in line" : "for the beach")} | {g.Count} | {off.Count} | {g.Count(a => a.run.across && a.run.touched)} | {At(0.5f)} | {At(0.9f)} | {At(1f)} | {string.Join(" | ", Tried.Select(w => off.Count(o => o + QuickRun.RaftHalf < w * 0.5f)))} |");
        }
        foreach (var a in all.Where(a => a.marks && a.run.touched).Take(12)) Console.WriteLine($"  world {a.world}: {a.run.line}");
        return 0;
    }
}
