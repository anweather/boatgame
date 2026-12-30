// The island tool's reef-gaps [seeds] [km]: over the first worlds, every island within that far of home that has a reef, how wide the gap before its first beach is for a raft (the ground sampled in from the sea on bearings a metre apart), and how much of the rest of the ring a raft would touch on (#1782, leading marks).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[PlaceTool("reef-gaps")]
public static class ReefGapsTool
{
    public const float RaftNeeds = QuickRun.RaftDraws + 0.1f, RoundStep = 2f;

    static float Shallowest(IslandShape shape, float bearing, float from, float to)
    {
        var way = IslandShape.Compass(bearing);
        float least = float.MaxValue;
        for (float t = to; t > 0f; t -= 0.5f)
        {
            float inland = shape.Inland(way * t, out _);
            if (-inland > from + shape.recipe.reefWidth + 2f) continue;
            if (-inland < from) break;
            least = Mathf.Min(least, -shape.Height(way * t));
        }
        return least;
    }

    public static int Run(string[] args)
    {
        int seeds = args.Length > 1 ? int.Parse(args[1]) : 20;
        float km = args.Length > 2 ? float.Parse(args[2]) : 12f;
        var pace = AskPace.Default;
        float raft = 2f * (float)pace.DaySeconds * pace.raftMetresASecond, canoe = 2f * (float)pace.DaySeconds * pace.canoeMetresASecond, ship = 2f * (float)pace.DaySeconds * pace.shipMetresASecond;
        Console.WriteLine($"two days' sail: raft {raft:0} m, canoe {canoe:0} m, ship {ship:0} m");
        var all = Enumerable.Range(1, seeds).AsParallel().AsOrdered().WithDegreeOfParallelism(4).Select(s =>
        {
            var placed = IslandLayout.All(s, IslandWorld.Current.HandMade(s));
            var near = placed.Where(p => World.Distance(p.centre, World.HomeCentre) < km * 1000f).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).ToList();
            var rows = near.Select(p =>
            {
                float away = World.Distance(p.centre, World.HomeCentre);
                var r = p.recipe;
                if (r.reef == ReefKind.None) return (away, wide: -1f, round: 0f, line: "");
                var shape = new IslandShape(r);
                float b0 = shape.beachBearings[0], at = 0f;
                var way = IslandShape.Compass(b0);
                for (at = r.Reach; at > 0f && -shape.Inland(way * at, out _) > r.reefOut + r.reefWidth * 0.5f; at -= 0.5f) { }
                float step = Mathf.Rad2Deg / at;
                bool Passes(float b) => Shallowest(shape, b, r.reefOut, r.Reach) > RaftNeeds;
                float wide = 0f;
                if (Passes(b0))
                {
                    wide = 1f;
                    for (int k = 1; k < 200 && Passes(b0 + k * step); k++) wide++;
                    for (int k = 1; k < 200 && Passes(b0 - k * step); k++) wide++;
                }
                int touch = 0, n = 0;
                for (float b = 0f; b < 360f; b += RoundStep)
                {
                    if (Mathf.Abs(Mathf.DeltaAngle(b, b0)) * step < 30f * step * step) continue;
                    n++;
                    if (!Passes(b)) touch++;
                }
                return (away, wide, round: touch / (float)n, line: $"  world {s} {away / 1000f:0.0} km {r.biome.id} {r.scale} {r.reef} out {r.reefOut:0} wide {r.reefWidth:0} lagoon {r.lagoon:0.0} beach arc {r.beachArc:0}: gap {wide:0} m for a raft, a raft touches on {100f * touch / n:0}% of the ring");
            }).ToList();
            return (s, rows);
        }).ToList();
        foreach (var w in all)
            foreach (var r in w.rows.Where(r => r.wide >= 0f)) Console.WriteLine(r.line);
        Console.WriteLine("| world | islands within the raft's two days | of them reefed | within the canoe's | reefed | within the ship's | reefed |");
        Console.WriteLine("|---|---|---|---|---|---|---|");
        int[] sum = new int[6];
        foreach (var w in all)
        {
            var c = new[] { raft, canoe, ship }.SelectMany(d => new[] { w.rows.Count(r => r.away < d), w.rows.Count(r => r.away < d && r.wide >= 0f) }).ToArray();
            for (int k = 0; k < 6; k++) sum[k] += c[k];
            Console.WriteLine($"| {w.s} | {string.Join(" | ", c)} |");
        }
        Console.WriteLine($"| all | {string.Join(" | ", sum)} |");
        var gaps = all.SelectMany(w => w.rows).Where(r => r.wide >= 0f).Select(r => r.wide).OrderBy(x => x).ToList();
        if (gaps.Count > 0) Console.WriteLine($"{gaps.Count} gaps: narrowest {gaps[0]:0} m, middle {gaps[gaps.Count / 2]:0} m, widest {gaps[^1]:0} m");
        return 0;
    }
}
