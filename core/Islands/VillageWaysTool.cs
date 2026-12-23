// The fishing quarter's worn ways on one sheet (#1616): village-ways <folder> lays the quarter with a walker who minds a slope of 1 in 8 and one who minds 1 in 4, the first on the left, from above and from three eyes, and prints for each the doors joined, the walk, the mouths on the road, the flights and the steepest stretch without one.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class VillageWaysTool
{
    static readonly Color Bare = new(0.52f, 0.4f, 0.27f);

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : "village-ways";
        Directory.CreateDirectory(folder);
        var laid = new[] { 1f / 8f, 1f / 4f }.AsParallel().AsOrdered().Select(Laid).ToArray();
        SettlementSheet.Rows(laid.Select(l => l.above).ToArray()).Save(Path.Combine(folder, "above.png"));
        SettlementSheet.Rows(Enumerable.Range(0, 3).Select(v => laid.Select(l => l.eyes[v]).ToArray()).ToArray()).Save(Path.Combine(folder, "eyes.png"));
        return 0;
    }

    static (Picture above, Picture[] eyes) Laid(float easy)
    {
        var g = SettlementGrounds.Valley;
        var plan = FishingQuarter.Lay(g, easy);
        var valley = TestGrounds.Of(TestGrounds.Valley);
        var worked = new WorkedGround("quarter", valley, _ => plan.pads, climbs: () => FishingQuarter.Climbs(plan));
        var net = FishingQuarter.HillWays(g, plan, easy);
        Say(easy, plan, net, worked);
        var worn = new Dictionary<(int, int), float>();
        const float cell = 0.25f;
        void Wear(Vector2[] line, float half, float wear)
        {
            for (int i = 1; i < line.Length; i++)
                for (float x = Mathf.Min(line[i - 1].x, line[i].x) - half - 0.5f; x <= Mathf.Max(line[i - 1].x, line[i].x) + half + 0.5f; x += cell)
                    for (float z = Mathf.Min(line[i - 1].y, line[i].y) - half - 0.5f; z <= Mathf.Max(line[i - 1].y, line[i].y) + half + 0.5f; z += cell)
                    {
                        float d = WornNet.Segment(new Vector2(x, z), line[i - 1], line[i]);
                        float w = wear * Mathf.Clamp01(1f - (d - half) / 0.4f);
                        var k = (Mathf.FloorToInt(x / cell), Mathf.FloorToInt(z / cell));
                        if (w > 0f && (!worn.TryGetValue(k, out float had) || had < w)) worn[k] = w;
                    }
        }
        Wear(plan.road.ToArray(), FishingQuarter.RoadWide * 0.5f, 1f);
        foreach (var l in plan.lanes) Wear(l, 0.5f, 0.9f);
        foreach (var s in plan.hill) Wear(s.line, s.Half, s.Wear);
        Color Tint(float x, float z) => Color.Lerp(SettlementSheet.Tint(worked.Look(x, z, worked.Height(x, z), 0.1f, 0f)), Bare, worn.TryGetValue((Mathf.FloorToInt(x / cell), Mathf.FloorToInt(z / cell)), out float w) ? w : 0f);
        float Water(float x, float z) => Mathf.Max(valley.Water, valley.WaterAt(x, z));
        var sheet = new SettlementSheet(new Vector2(128f, 170f), new Vector2(348f, 282f), 0.2f, worked.Height, Water, Tint);
        foreach (var f in plan.fences) sheet.Line(f, 0.25f, new Color(0.95f, 0.9f, 0.75f));
        foreach (var (line, _) in FishingQuarter.Floors(plan)) sheet.Fill(line, new Color(0.8f, 0.72f, 0.5f), 1f);
        foreach (var f in worked.Flights)
        {
            var wall = worked.Works.walls[f.wall];
            var dir = (wall.to - wall.from).normalized;
            sheet.Line(new[] { wall.from + dir * f.from + wall.outward * 0.6f, wall.from + dir * f.to + wall.outward * 0.6f }, 0.8f, new Color(0.95f, 0.95f, 0.95f));
        }
        foreach (var h in plan.houses) sheet.Dot(h.Door, 0.35f, Color.white);
        var built = QuarterPieces.Built(plan, worked.Height);
        var steps = WorkedGround.FlightStones(worked.Works, worked.Height, worked.Flights).Concat(WorkedGround.WallStones(worked.Works, worked.Height, worked.Flights)).ToList();
        var busiest = plan.hill.Where(s => s.toEnd).OrderByDescending(s => s.carried).First();
        var mouth = busiest.line[^1];
        var up = busiest.line[Mathf.Max(0, busiest.line.Length - 4)];
        Picture Eye(Vector2 from, Vector2 at, float lift)
        {
            var stones = steps.Where(s => Vector2.Distance(new Vector2(s.at.x, s.at.z), from) < 50f);
            return SettlementSheet.Eye(new Vector3(from.x, worked.Height(from.x, from.y) + 1.7f, from.y), new Vector3(at.x, worked.Height(at.x, at.y) + lift, at.y), 900, 500, worked.Height, Water, Tint, built, stones);
        }
        Console.WriteLine($"  the busiest mouth at {mouth}");
        return (sheet.pic, new[]
        {
            Eye(mouth + (mouth - up).normalized * 2.5f, up, 1f),
            Eye(new Vector2(212f, 204f), new Vector2(218f, 236f), 4f),
            Eye(new Vector2(220f, 247f), new Vector2(211f, 200f), 0f),
        });
    }

    static void Say(float easy, QuarterPlan plan, WornNet net, WorkedGround g)
    {
        var hill = plan.houses.Where(h => h.row > 0).ToList();
        float straight = hill.Average(h => Enumerable.Range(1, plan.road.Count - 1).Min(i => WornNet.Segment(h.Door, plan.road[i - 1], plan.road[i])));
        var grades = plan.hill.SelectMany(s => WornNet.Strides(s.line, g.Height)).Select(s => s.grade).ToList();
        Console.WriteLine($"a walker who minds 1 in {1f / easy:0}: {hill.Count - net.unreached.Count} of {hill.Count} hill doors joined to the road; the walk {net.walks.Average():0.0} m, {net.walks.Average() / straight:0.00} times the straight line; {plan.hill.Sum(s => s.Length):0} m of way");
        Console.WriteLine($"  mouths on the road, by the doors each takes: {string.Join(", ", plan.hill.Where(s => s.toEnd).Select(s => s.carried).OrderByDescending(n => n))}; {g.Flights.Count} flights of steps, {100f * grades.Count(x => x > 0.5f) / grades.Count:0.0}% of the way steeper than 1 in 2");
    }
}
