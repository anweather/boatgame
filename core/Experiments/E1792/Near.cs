// What stands round a place of the chalk city laid after its island's life (#1807), under the game's own wind or the tests': e1792 near-life <folder> <seed> <x> <y> <wind x> <wind y>.
using System;
using System.Linq;
using UnityEngine;

public static class Near
{
    public static void Say(int seed, Vector2 at, Vector2 wind, float round = 14f)
    {
        var city = new FreshCity(Program.Island(seed), wind, seed, CityRecipes.Kept("chalk"), true);
        foreach (var c in city.level.courts.Concat(city.level.corners).Where(c => c.Off(at) < round)) Console.WriteLine($"court {c.kind} {c.name} at {c.at} radius {c.radius:0.0} off {c.Off(at):0.0} y {c.y:0.00} here {c.YAt(at):0.00}");
        foreach (var w in city.level.ways)
            if (w.Nearest(at, out float y, out int k, out _) < round) Console.WriteLine($"{w.name} ({w.why}) half {w.half} off {w.Nearest(at, out _):0.0} y {y:0.00}; {string.Join(" ", Enumerable.Range(Math.Max(0, k - 4), Math.Min(9, w.line.Count - Math.Max(0, k - 4))).Select(i => $"{w.line[i].x:0.0},{w.line[i].z:0.0}@{w.line[i].y:0.0}"))}");
        foreach (var p in city.plots.all.Where(p => new SquareOblong(p.at, p.front, p.wide, p.deep).Off(at) < round)) Console.WriteLine($"{p.type} {p.at} y {p.y:0.00}");
    }
}
