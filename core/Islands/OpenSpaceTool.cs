// The island tool's `open [seed:which ...] [--png <folder> <tag>]` (C50): for each city (by default four seeds of each of the nine themes, FurnishingTool.Chosen) its house plots laid, built and left open (and how many of the open were laid for a shallow form only because no deeper one fitted), the open plots' uses, its play greens with their sizes and the play things in them, and for a theme with house forms its rib houses by form; with --png it draws each city as `shore` does, its houses grey, its open plots orange, its play greens magenta with their play things white; `open --things` prints the bone city's play things, their sizes and parts.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class OpenSpaceTool
{
    public static IEnumerable<CityArea> Greens(CityPlan plan) => plan.areas.Where(a => a.kind == CityOpen.Green);

    public static IEnumerable<Vector2> Points(CityArea a, float step)
    {
        var side = new Vector2(a.front.y, -a.front.x);
        for (float y = -a.depth * 0.5f; y <= a.depth * 0.5f; y += step)
            for (float x = -a.width * 0.5f; x <= a.width * 0.5f; x += step) yield return a.at + side * x + a.front * y;
    }

    public static string Sizes(CityPlan plan) => string.Join(", ", Greens(plan).Select(a => $"{a.width:0.#} x {a.depth:0.#} ({a.plots}){(a.things.Count > 0 ? $" {a.things.Count} things" : "")}"));

    public static string Uses(CityPlan plan) => string.Join(", ", plan.open.GroupBy(p => p.use).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).Select(g => $"{g.Count()} {g.Key}"));

    public static string Forms(CityPlan plan)
    {
        var house = plan.theme.Of(BuildingRole.House);
        if (house?.forms == null) return "";
        var ribs = plan.plots.Where(p => p.type == house && p.form >= 0).ToList();
        if (ribs.Count == 0) return "";
        int sideOn = ribs.Count(p => p.form == SideOn(house));
        return string.Join(", ", Enumerable.Range(0, house.forms.Length).Select(f => $"{house.forms[f].name} {ribs.Count(p => p.form == f)}")) + $"; side-on {100f * sideOn / ribs.Count:0}% of {ribs.Count}";
    }

    public static string Walk(CityPlan plan)
    {
        var net = new CityNetwork(plan);
        var few = net.DoorRatios();
        var many = net.DoorRatios(CityNetwork.Pairs * 10);
        return $"{CityNetwork.Middle(few):0.00}, {CityNetwork.Share(few, 1.5f):P0} within 1.5; {CityNetwork.Middle(many):0.00}, {CityNetwork.Share(many, 1.5f):P0}";
    }

    public static int Things()
    {
        Console.WriteLine("| play thing | plot (m) | stands (m, w x d, high) | parts | solids by look | rests | what it is |");
        Console.WriteLine("|---|---|---|---|---|---|---|");
        foreach (var t in BonePlay.Things)
        {
            var r = BonePlay.Make(t.name);
            r.Footprint(out var lo, out var hi);
            string looks = string.Join(", ", r.near.GroupBy(x => x.look).OrderBy(g => g.Key).Select(g => $"{g.Count()} {g.Key}"));
            string parts = string.Join(", ", r.parts.GroupBy(x => x).OrderBy(g => g.Key.ToString()).Select(g => $"{g.Count()} {g.Key}"));
            Console.WriteLine($"| {t.name} | {t.frontage:0.0} x {t.depth:0.0} | {hi.x - lo.x:0.00} x {hi.z - lo.z:0.00}, {hi.y:0.00} | {parts} | {looks} | {r.rests.Count} | {t.tells} |");
        }
        return 0;
    }

    public static int SideOn(BuildingType house) => Array.FindIndex(house.forms, f => f.width > f.depth);

    public static int Run(string[] args)
    {
        var chosen = new List<(int, string)>();
        string folder = null, tag = null;
        for (int k = 1; k < args.Length; k++)
        {
            if (args[k] == "--png") { folder = args[++k]; tag = args[++k]; continue; }
            if (args[k] == "--things") continue;
            chosen.Add((int.Parse(args[k].Split(':')[0]), args[k].Split(':')[1]));
        }
        if (args.Contains("--things")) return Things();
        if (chosen.Count == 0) chosen.AddRange(FurnishingTool.Chosen);
        Console.WriteLine("| city | wanted | house plots laid | built | open | of them shallow-form | play greens | sizes (m, plots) | open plots' uses | rib houses by form | walk between doors (600 pairs; 6,000) |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (var (seed, which) in chosen)
        {
            var (_, shape, sites, _) = CityTool.Settled(seed, which);
            var plan = sites.city;
            int built = plan.Houses, open = plan.open.Count, greens = Greens(plan).Sum(a => a.plots);
            int wanted = plan.housesWanted;
            Console.WriteLine($"| {seed} {plan.theme.id} {plan.name} | {wanted} | {built + open + greens} | {built} | {open} | {plan.open.Count(p => p.fallback)} | {Greens(plan).Count()} | {Sizes(plan)} | {Uses(plan)} | {Forms(plan)} | {Walk(plan)} |");
            if (folder != null) Draw(shape, plan, Path.Combine(folder, $"{plan.theme.id}-seed{seed}-{tag}.png"));
        }
        return 0;
    }

    public static void Draw(IslandShape shape, CityPlan plan, string path)
    {
        ShoreTool.Draw(shape, plan, path, pic =>
        {
            foreach (var p in plan.plots.Where(PlotsTool.Housing))
                foreach (var q in p.Points(ShoreTool.PictureMetre * 0.5f)) pic.Spot(q, 0, 0.55f, 0.55f, 0.55f);
            foreach (var p in plan.open)
                foreach (var q in p.Points(ShoreTool.PictureMetre * 0.5f)) pic.Spot(q, 0, 0.95f, 0.55f, 0.1f);
            foreach (var a in Greens(plan))
            {
                foreach (var q in Points(a, ShoreTool.PictureMetre * 0.5f)) pic.Spot(q, 0, 0.85f, 0.2f, 0.75f);
                foreach (var t in a.things) pic.Spot(t.at, 1, 1f, 1f, 1f);
            }
            pic.Ring(plan.market, plan.marketRadius, 1f, 1f, 1f);
        }, plan.plots.Select(p => p.at).Concat(new[] { plan.market, plan.quay }));
    }
}
