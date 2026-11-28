// The great cities' yards, squares and doors (C42): `yards [seed:which ... | all] [--png <folder> <tag>]` lays each city and prints, a city a row, its yard, the water's depth at the yard's foot, whether a way of the ship's draught runs from it to the open sea (and how long), whether the yard holds the ship, whether it was dredged, where the ship lies on the slip and her keel's heights, the squares its design promises and those its plan lays, its doors that open over water and the quays laid before doors, and any building standing in its square (all: four seeds of each theme); with --png it draws each city as `shore` does, the slip and the ship on it, the way out and the squares; with --by-yard <folder> <tag> (K39) the 260 m round the yard alone, its homes kept for the yard's shipwrights yellow and a ring of 60 m round the yard.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class YardTool
{
    public static int Run(string[] args)
    {
        var chosen = new List<string>();
        string folder = null, tag = "plan", byFolder = null, byTag = null;
        for (int k = 1; k < args.Length; k++)
        {
            if (args[k] == "--png") { folder = args[++k]; tag = args[++k]; continue; }
            if (args[k] == "--by-yard") { byFolder = args[++k]; byTag = args[++k]; continue; }
            chosen.Add(args[k]);
        }
        if (chosen.Count == 0) chosen.AddRange(CityTool.Studied.Select(x => $"{x.seed}:{x.which}"));
        if (chosen.Count == 1 && chosen[0] == "all") chosen = ShoreTool.Seeds.Select(x => $"{x.seed}:{x.which}").ToList();
        Console.WriteLine("| city | theme | yard | depth at its foot m | way out to the open sea m | holds the ship | dredged | the ship lies (keel m) | squares promised | squares laid | doors over water | quays laid before doors |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (var c in chosen)
        {
            int seed = int.Parse(c.Split(':')[0]);
            string which = c.Split(':')[1];
            var (_, shape, sites, _) = CityTool.Settled(seed, which);
            var plan = sites.city;
            Console.WriteLine(Row(seed, shape, plan));
            if (plan.slip != null) Console.WriteLine($"  the yard's head ({plan.slip.head.x:0}, {plan.slip.head.y:0}) at {plan.slip.headHeight:0.0} m, its foot ({plan.slip.foot.x:0}, {plan.slip.foot.y:0}); the city's middle ({plan.centre.x:0}, {plan.centre.y:0}), the market ({plan.market.x:0}, {plan.market.y:0}), the quay ({plan.quay.x:0}, {plan.quay.y:0})");
            foreach (var p in plan.plots.Where(p => !(plan.theme.afloat && p == plan.great)))
            {
                float d = p.Points(CityPlans.Cell, true).Min(q => (q - plan.market).magnitude);
                if (d < plan.marketRadius * 0.9f) Console.WriteLine($"  in the square: {p.type.name} {p.type.role} at ({p.at.x:0}, {p.at.y:0}) {d:0.0} m from the market's middle, radius {plan.marketRadius}");
            }
            foreach (var p in CityYard.DoorsOverWater(shape, plan)) Console.WriteLine($"  over water: {p.type.name} at ({p.at.x:0}, {p.at.y:0}), its door's step {shape.Height(CityYard.DoorStepAt(p)):0.00} m");
            if (byFolder != null && plan.shipyard != null) ByYard(shape, plan, Path.Combine(byFolder, $"{plan.theme.id}-seed{seed}-{byTag}.png"));
            if (folder != null) Draw(shape, plan, Path.Combine(folder, $"{plan.theme.id}-seed{seed}-{tag}.png"));
        }
        return 0;
    }

    public static int Promised(CityTheme theme)
    {
        var d = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (d != null && !Directory.Exists(Path.Combine(d.FullName, "docs", "design", "cities"))) d = d.Parent;
        if (d == null) return -1;
        return CityYard.PromisedSquares(File.ReadAllText(Path.Combine(d.FullName, "docs", "design", "cities", theme.kit, "plan.md")));
    }

    public static string Row(int seed, IslandShape shape, CityPlan plan)
    {
        var yard = plan.shipyard;
        string yardName = yard == null ? "none" : yard.type.name;
        string depth = "-", way = "-", holds = "-", dredged = "-", ship = "-";
        if (plan.slip != null)
        {
            depth = $"{plan.slip.depth:0.0}";
            way = plan.slip.wayOut.Count > 0 ? $"{Length(plan.slip.wayOut):0}" : "none";
            holds = plan.slip.Holds ? "yes" : "no";
            dredged = plan.slip.dredged ? "yes" : "no";
            ship = plan.slip.afloat ? "afloat" : $"{(plan.slip.shipFrom - plan.slip.head).magnitude:0} to {(plan.slip.shipTo - plan.slip.head).magnitude:0} m down the slip ({plan.slip.keelFrom:0.0} to {plan.slip.keelTo:0.0})";
        }
        else if (yard != null)
        {
            var foot = CityYard.Back(yard);
            var w = CityYard.WayOut(shape, plan, foot);
            depth = $"{CityYard.Depth(shape, foot):0.0}";
            way = w.Count > 0 ? $"{Length(w):0}" : "none";
            holds = CityYard.Depth(shape, foot) >= ShipAccess.Draft && w.Count > 0 ? "yes" : "no";
        }
        return $"| {plan.name} (seed {seed}) | {plan.theme.id} | {yardName} | {depth} | {way} | {holds} | {dredged} | {ship} | {Promised(plan.theme)} | {CityYard.SquaresLaid(plan)} | {CityYard.DoorsOverWater(shape, plan).Count} | {plan.doorQuays} |";
    }

    static bool HoldsAsLaid(IslandShape shape, CityPlan plan, CityPlot yard) => CityYard.Depth(shape, CityYard.Back(yard)) >= ShipAccess.Draft && CityYard.WayOut(shape, plan, CityYard.Back(yard)).Count > 0;

    static float Length(List<Vector2> way)
    {
        float t = 0f;
        for (int k = 1; k < way.Count; k++) t += (way[k] - way[k - 1]).magnitude;
        return t;
    }

    public static void ByYard(IslandShape shape, CityPlan plan, string path)
    {
        ShoreTool.Draw(shape, plan, path, pic =>
        {
            foreach (var p in plan.plots.Where(p => p.byYard))
                foreach (var q in p.Points(1f, true)) pic.Spot(q, 0, 0.98f, 0.85f, 0.1f);
            pic.Line(new[] { CityYard.Head(plan.shipyard), CityYard.Back(plan.shipyard) }, 1.5f, 0.75f, 0.55f, 0.95f);
            pic.Ring(plan.shipyard.at, ByYardRing, 0.95f, 0.95f, 0.95f);
        }, null, plan.shipyard.at, 130f);
    }

    public const float ByYardRing = 60f;

    public static void Draw(IslandShape shape, CityPlan plan, string path)
    {
        ShoreTool.Draw(shape, plan, path, pic =>
        {
            foreach (var a in plan.areas.Where(a => a.kind == CityYard.Square || a.kind == CityShore.MarketDeck))
                pic.Ring(a.at, a.radius, 0.95f, 0.95f, 0.2f);
            if (plan.slip != null)
            {
                pic.Line(new[] { plan.slip.head, plan.slip.foot }, CityThemes.YardWide * 0.5f, 0.75f, 0.55f, 0.95f);
                pic.Line(new[] { plan.slip.shipFrom, plan.slip.shipTo }, KitRecipe.ShipNeeds.x * 0.5f, 0.95f, 0.95f, 0.95f);
                pic.Line(plan.slip.wayOut, 1f, 0.95f, 0.2f, 0.85f);
            }
            if (plan.slip == null && plan.shipyard != null)
            {
                pic.Line(new[] { CityYard.Head(plan.shipyard), CityYard.Back(plan.shipyard) }, 1.5f, 0.75f, 0.55f, 0.95f);
                pic.Spot(CityYard.Back(plan.shipyard), 4, HoldsAsLaid(shape, plan, plan.shipyard) ? 0.2f : 1f, HoldsAsLaid(shape, plan, plan.shipyard) ? 0.9f : 0.1f, 0.1f);
            }
            foreach (var p in CityYard.DoorsOverWater(shape, plan)) pic.Spot(CityYard.DoorStepAt(p), 4, 1f, 0.1f, 0.1f);
        }, new[] { plan.quay, plan.market, plan.quayEnd }.Concat(plan.shipyard != null ? new[] { CityYard.Head(plan.shipyard), CityYard.Back(plan.shipyard) } : new Vector2[0]).Concat(plan.slip != null ? new[] { plan.slip.foot } : new Vector2[0]));
    }
}
