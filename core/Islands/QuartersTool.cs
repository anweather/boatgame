// The island tool's `quarters [seed:which ...] [--png <folder>]` (C125): lays each city and prints each of its quarters as a player reads it at eye height: its homes and cottages, their floors and footprints, how far apart a home stands from the next building along its street's side, its lanes' width, its open plots and the things dressing its streets; since C126 the edges between its quarters (each run: the two quarters, its piece, where and how long; the metres of divide on a terrace's bank) and each street crossing a divide with the nearest piece of edge, and with --png the plan from above, each building in its quarter's colour, the edges in their piece's (a flint yard wall red, a quickset hedge green, a chalk step white, each piece outlined in black) and each crossing ringed, yellow with an edge beside it and red without.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class QuartersTool
{
    public static int Run(string[] args)
    {
        string folder = null;
        int at = Array.IndexOf(args, "--png");
        if (at >= 0) folder = args[at + 1];
        var chosen = args.Skip(1).Where((a, k) => !a.StartsWith("--") && (at < 0 || k + 1 != at + 1)).Select(a => (int.Parse(a.Split(':')[0]), a.Split(':')[1])).ToList();
        if (chosen.Count == 0) chosen.Add((6, "chalk"));
        foreach (var (seed, which) in chosen)
        {
            var (_, shape, sites, _) = CityTool.Settled(seed, which);
            var plan = sites.city;
            if (plan == null)
            {
                Console.WriteLine($"seed {seed} has no {which} city");
                continue;
            }
            Console.WriteLine($"## {plan.name} ({plan.theme.id}, seed {seed}): {plan.plots.Count(CityPlans.Home)} homes, {plan.plots.Where(CityPlans.Home).Sum(p => p.households?.Length ?? 0)} households of {plan.housesWanted} wanted");
            foreach (var q in plan.quarters)
            {
                var r = CityQuarterLooks.Read(plan, q.kind);
                Console.WriteLine($"  {q.name} ({q.kind}): {r.houses} houses and {r.cottages} cottages; floors {r.floors:0.00} on average ({string.Join(", ", r.byFloors.Select(f => $"{f.Value} of {f.Key}"))}); footprint {r.footprint:0} m2; apart {r.apart:0.0} m at the middle ({r.touching * 100f:0}% within 1 m); lanes {r.laneWidth:0.0} m wide on average over {r.laneMetres:0} m; open plots {r.open} ({r.gardens} of its look's gap); dressed by {(r.dressing.Count == 0 ? "nothing" : string.Join(", ", r.dressing.Select(d => $"{d.Key} {d.Value}")))}");
            }
            Edges(plan);
            if (folder != null) Draw(shape, plan, Path.Combine(folder, $"{plan.theme.id}-seed{seed}-quarter-edges.png"));
        }
        return 0;
    }

    static void Edges(CityPlan plan)
    {
        if (plan.quarterEdges.Count == 0 && plan.edged == 0) return;
        Console.WriteLine($"  edges (places from the market at {plan.market.x:0},{plan.market.y:0}): {plan.edged} pieces in {plan.quarterEdges.Count} runs, {plan.quarterEdges.Sum(e => e.Length):0} m; {plan.edgeBank:0} m of divide on a terrace's bank (the bank the edge)");
        foreach (var g in plan.quarterEdges.GroupBy(e => (e.from, e.to)))
            Console.WriteLine($"    {g.Key.from} | {g.Key.to}: {string.Join("; ", g.Select(e => $"{e.piece}{(e.step ? " (the ground steps)" : "")}{(e.mouth ? " (at a street's mouth)" : "")} {e.Length:0} m from {Rel(plan, e.line[0])} to {Rel(plan, e.line[^1])}"))}");
        var crossings = CityQuarterEdges.Crossings(plan);
        Console.WriteLine($"  crossings: {crossings.Count(c => c.Edged)} of {crossings.Count} streets crossing a divide have an edge within {CityQuarterEdges.CrossReach:0} m of their side");
        foreach (var c in crossings)
        {
            Console.WriteLine($"    {c.street.name ?? "(a lane)"} ({c.street.rank}) {c.from.name} to {c.to.name} at {Rel(plan, c.at)}: {c.piece}, nearest piece {(c.nearest < 1e5f ? $"{c.nearest:0.0} m" : "none")} past its side");
            if (!c.Edged && Environment.GetEnvironmentVariable("DIAG") != null) Diag(plan, c);
        }
    }

    static void Diag(CityPlan plan, CityQuarterEdges.Crossing c)
    {
        var n = (c.to.at - c.from.at).normalized;
        var along = new Vector2(-n.y, n.x);
        var sb = new System.Text.StringBuilder("      ");
        for (float t = -20; t <= 20; t += 1f)
        {
            var p = c.at + along * t;
            string why = CityClear.InTheSquare(plan, p) ? "S" : CityClear.OnAWay(plan, p, CityQuarterEdges.StreetRoom) ? "=" : CityClear.AtADoor(plan, p) ? "D" : CityClear.InABuilding(plan, p) ? "B" : CityClear.AtTheWall(plan, p) ? "W" : !CityClear.ClearOfOthers(plan, p) ? "f" : ".";
            sb.Append(why);
        }
        Console.WriteLine(sb.ToString());
    }

    static string Rel(CityPlan plan, Vector2 p)
    {
        var d = p - plan.market;
        return $"({d.x:0},{d.y:0})";
    }

    static readonly (float r, float g, float b)[] Colours = { (0.95f, 0.75f, 0.35f), (0.35f, 0.65f, 0.95f), (0.75f, 0.45f, 0.35f), (0.65f, 0.85f, 0.45f), (0.65f, 0.55f, 0.85f), (0.85f, 0.85f, 0.55f), (0.5f, 0.8f, 0.8f) };

    static void Draw(IslandShape shape, CityPlan plan, string path)
    {
        ShoreTool.Draw(shape, plan, path, pic =>
        {
            foreach (var p in plan.plots.Where(CityClear.Drawn))
            {
                var q = CityPlans.QuarterAt(plan, p.at);
                var c = Colours[Math.Max(0, plan.quarters.IndexOf(q)) % Colours.Length];
                foreach (var x in p.Points(ShoreTool.PictureMetre * 0.5f)) pic.Spot(x, 0, c.r, c.g, c.b);
            }
            foreach (var q in plan.quarters) pic.Ring(q.at, 6f, 0f, 0f, 0f);
            foreach (var f in plan.furniture.Where(f => CityQuarterEdges.IsPiece(plan, f.kind)))
            {
                var along = new Vector2(-f.facing.y, f.facing.x) * (CityQuarterEdges.Piece * 0.5f);
                var c = f.kind == "quickset hedge" ? (0.05f, 0.55f, 0.1f) : f.kind == "chalk step" ? (1f, 1f, 1f) : (0.6f, 0.12f, 0.08f);
                pic.Line(new[] { f.at - along, f.at + along }, 2f, 0f, 0f, 0f);
                pic.Line(new[] { f.at - along, f.at + along }, 1.2f, c.Item1, c.Item2, c.Item3);
            }
            foreach (var c in CityQuarterEdges.Crossings(plan))
                if (c.Edged) pic.Ring(c.at, 5f, 1f, 0.9f, 0.1f);
                else pic.Ring(c.at, 5f, 1f, 0.1f, 0.1f);
        }, plan.plots.Select(p => p.at));
    }
}
