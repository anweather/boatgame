// The island tool's `furnishing [seed:which ...]` (C46): for each city (by default four seeds of each of the nine themes) its plan's street furniture by kind; how many pieces stand within a street's own width, in a doorway, at a quay's mooring or in a walled building (CityClear); and the farthest a major road's middle comes from a lamp post and from a bench (its rhythm), as markdown tables with a row of each theme's sums.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class FurnishingTool
{
    public const float SampleEvery = 2f;

    public static readonly (int seed, string which)[] Chosen =
    {
        (1, "giant"), (2, "giant"), (3, "giant"), (4, "giant"),
        (1, "cone"), (2, "cone"), (3, "cone"), (4, "cone"),
        (15, "chalk"), (2, "chalk"), (4, "chalk"), (5, "chalk"),
        (1, "hulks"), (2, "hulks"), (5, "hulks"), (6, "hulks"),
        (1, "cliff"), (2, "cliff"), (4, "cliff"), (8, "cliff"),
        (3, "grid"), (8, "grid"), (9, "grid"), (10, "grid"),
        (3, "bone"), (9, "bone"), (13, "bone"), (15, "bone"),
        (3, "caps"), (4, "caps"), (6, "caps"), (7, "caps"),
        (5, "stilt"), (7, "stilt"), (26, "stilt"), (46, "stilt"),
    };

    public sealed class Count
    {
        public int laid, onWay, atDoor, atMooring, inBuilding;
        public float lampFarthest, benchFarthest;
        public readonly SortedDictionary<string, int> kinds = new();
    }

    public static Count Of(CityPlan plan)
    {
        var c = new Count();
        foreach (var f in plan.furniture)
        {
            c.laid++;
            c.kinds[f.kind] = c.kinds.TryGetValue(f.kind, out int n) ? n + 1 : 1;
            if (CityClear.OnAWay(plan, f.at)) c.onWay++;
            if (CityClear.AtADoor(plan, f.at)) c.atDoor++;
            if (CityClear.AtAMooring(plan, f.at)) c.atMooring++;
            if (CityClear.InABuilding(plan, f.at)) c.inBuilding++;
        }
        c.lampFarthest = Farthest(plan, "lamp post");
        c.benchFarthest = Farthest(plan, "bench");
        return c;
    }

    public static float Farthest(CityPlan plan, string kind)
    {
        var pieces = plan.furniture.Where(f => f.kind == kind).Select(f => f.at).ToList();
        float most = 0f;
        foreach (var s in plan.streets)
        {
            if (s.rank != RoadRank.Major || s.kind == CityStreetKind.Bridge) continue;
            var pts = s.way.points;
            for (int k = 1; k < pts.Count; k++)
            {
                var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
                var b = new Vector2(pts[k].x, pts[k].z);
                int steps = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / SampleEvery));
                for (int i = 0; i < steps; i++)
                {
                    var p = Vector2.Lerp(a, b, i / (float)steps);
                    if (CityClear.InTheSquare(plan, p)) continue;
                    float near = float.MaxValue;
                    foreach (var q in pieces) near = Mathf.Min(near, (q - p).sqrMagnitude);
                    most = Mathf.Max(most, Mathf.Sqrt(near));
                }
            }
        }
        return most;
    }

    public static int Run(string[] args)
    {
        var chosen = args.Length > 1 ? args.Skip(1).Select(x => (int.Parse(x.Split(':')[0]), x.Split(':')[1])).ToArray() : Chosen;
        Console.WriteLine("| city | laid | on a way | at a door | at a mooring | in a building | farthest from a lamp (m) | from a bench (m) | by kind |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|");
        var sums = new Dictionary<string, Count>();
        var order = new List<string>();
        foreach (var (seed, which) in chosen)
        {
            var (_, _, sites, _) = CityTool.Settled(seed, which);
            var plan = sites.city;
            var c = Of(plan);
            string theme = plan.theme.id;
            Console.WriteLine($"| {seed} {theme} {plan.name} | {c.laid} | {c.onWay} | {c.atDoor} | {c.atMooring} | {c.inBuilding} | {c.lampFarthest:0.0} | {c.benchFarthest:0.0} | {string.Join(", ", c.kinds.Select(k => $"{k.Value} {k.Key}"))} |");
            if (!sums.TryGetValue(theme, out var s))
            {
                sums[theme] = s = new Count();
                order.Add(theme);
            }
            s.laid += c.laid;
            s.onWay += c.onWay;
            s.atDoor += c.atDoor;
            s.atMooring += c.atMooring;
            s.inBuilding += c.inBuilding;
            s.lampFarthest = Mathf.Max(s.lampFarthest, c.lampFarthest);
            s.benchFarthest = Mathf.Max(s.benchFarthest, c.benchFarthest);
        }
        Console.WriteLine();
        Console.WriteLine("| theme | laid | on a way | at a door | at a mooring | in a building | farthest from a lamp (m) | from a bench (m) |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|");
        foreach (var t in order) Console.WriteLine($"| {t} | {sums[t].laid} | {sums[t].onWay} | {sums[t].atDoor} | {sums[t].atMooring} | {sums[t].inBuilding} | {sums[t].lampFarthest:0.0} | {sums[t].benchFarthest:0.0} |");
        return 0;
    }
}
