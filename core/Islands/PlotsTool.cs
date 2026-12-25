// The island tool's `plots [seed:which ...] [--png <folder> <tag>]` (C47): for each city (by default four seeds of each of the nine themes, FurnishingTool.Chosen) its house plots by width, its plots by house form and hand where its theme gives its house forms, its buildings by role, and the metres of its major roads that lie inside another major road's width but where they meet (CityMajors), each pair by name; with --png it draws each city as `shore` does, its house plots coloured by form (grey where the theme gives none, lighter for the mirrored hand) and its major roads yellow, red where one lies inside another.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class PlotsTool
{
    static readonly (float r, float g, float b)[] FormColours = { (0.9f, 0.45f, 0.2f), (0.55f, 0.25f, 0.75f), (0.2f, 0.6f, 0.9f), (0.2f, 0.75f, 0.35f) };

    public static bool Housing(CityPlot p) => p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse;

    public static string Widths(CityPlan plan) => string.Join(", ", plan.plots.Where(Housing).GroupBy(p => Mathf.Round(p.width * 10f) / 10f).OrderBy(g => g.Key).Select(g => $"{g.Count()} at {g.Key:0.0}"));

    public static string Forms(CityPlan plan)
    {
        var house = plan.theme.Of(BuildingRole.House);
        if (house?.forms == null) return "";
        var laid = plan.plots.Where(p => p.form >= 0).ToList();
        return string.Join(", ", Enumerable.Range(0, house.forms.Length).Select(f => $"{house.forms[f].name} {laid.Count(p => p.form == f && !p.mirrored)}+{laid.Count(p => p.form == f && p.mirrored)}"));
    }

    public static string Roles(CityPlan plan) => string.Join(", ", plan.plots.GroupBy(p => p.type.role).OrderBy(g => g.Key).Select(g => $"{g.Count()} {g.Key}"));

    public static string Name(CityStreet s) => s.name ?? $"({s.kind})";

    public static int Run(string[] args)
    {
        var chosen = new List<(int, string)>();
        string folder = null, tag = null;
        for (int k = 1; k < args.Length; k++)
        {
            if (args[k] == "--png") { folder = args[++k]; tag = args[++k]; continue; }
            chosen.Add((int.Parse(args[k].Split(':')[0]), args[k].Split(':')[1]));
        }
        if (chosen.Count == 0) chosen.AddRange(FurnishingTool.Chosen);
        Console.WriteLine("| city | houses | house plots by width (m) | by form, either hand | buildings | major road inside another (m) | where |");
        Console.WriteLine("|---|---|---|---|---|---|---|");
        foreach (var (seed, which) in chosen)
        {
            var (_, shape, sites, _) = CityTool.Settled(seed, which);
            var plan = sites.city;
            var inside = CityMajors.All(plan);
            float metres = CityMajors.Metres(plan);
            string where = string.Join("; ", inside.OrderByDescending(x => x.metres).Select(x => $"{Name(x.road)} in {Name(x.within)} {x.metres:0}"));
            Console.WriteLine($"| {seed} {plan.theme.id} {plan.name} | {plan.plots.Count(Housing)} | {Widths(plan)} | {Forms(plan)} | {Roles(plan)} | {metres:0} | {where} |");
            if (folder != null) Draw(shape, plan, inside, Path.Combine(folder, $"{plan.theme.id}-seed{seed}-{tag}.png"));
        }
        return 0;
    }

    public static void Draw(IslandShape shape, CityPlan plan, List<CityMajors.Inside> inside, string path)
    {
        ShoreTool.Draw(shape, plan, path, pic =>
        {
            foreach (var p in plan.plots.Where(Housing))
            {
                var (r, g, b) = p.form >= 0 ? FormColours[p.form % FormColours.Length] : (0.6f, 0.6f, 0.6f);
                float lift = p.mirrored ? 0.35f : 0f;
                foreach (var q in p.Points(ShoreTool.PictureMetre * 0.5f)) pic.Spot(q, 0, r + (1f - r) * lift, g + (1f - g) * lift, b + (1f - b) * lift);
            }
            foreach (var s in CityMajors.Of(plan)) pic.Line(CityMajors.Middle(s), 1f, 0.95f, 0.85f, 0.2f);
            foreach (var x in inside)
                foreach (var p in x.points) pic.Spot(p, 2, 0.95f, 0.1f, 0.1f);
            pic.Ring(plan.market, plan.marketRadius, 1f, 1f, 1f);
        }, plan.plots.Select(p => p.at).Concat(CityMajors.Of(plan).SelectMany(CityMajors.Middle)).Concat(new[] { plan.market, plan.quay }));
    }
}
