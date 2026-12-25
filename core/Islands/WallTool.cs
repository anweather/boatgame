// The island tool's `walls [seed:which ...] [--before] [--png <folder> <tag>] [--parts] [--kinds]` (C52): for each city (by default the twelve bone and twelve chalk cities of Chosen) its landward edge: its kind, length in runs, gates with the roads through them, its coastal towers (C55: each one's distance from the water, the metres carried down to it and the ground it stands on) and the run ends left inland and why, the metres of wall along the waterfront, the quay or the yard (within WaterfrontClear of them, or within ShoreClear of the water on the landward part or running along the shore on the part carried down to it), the metres of the landward part within ShoreClear of the water (a finer ring than the plan's own), the plots and greens it crosses or comes within its kind's clear room of, the street crossings not in a gate, what it followed, and the plan's time; --before lays each with no edge (the theme's wall taken away), --png draws each from above, --parts prints the bone wall's and gate's recipes as a table; since C56 also the gates on the land side, the land gate's lane, the homes left outside (and the plots and greens) and the ends at the sea with no tower, an outside plot's room being the wall's outer face and a metre; since C58 the turrets (each an orange ring in the picture), the towers carried past outlying houses and the outlying plots taken back in at their root; since C60 the towers on a cliff top (each its height over the sea, its drum's side back from the cliff's edge and its way from the wall's end below); since K37 the terraces a wall steps down to its tower.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class WallTool
{
    public static readonly (int seed, string which)[] Chosen =
    {
        (1, "bone"), (3, "bone"), (9, "bone"), (13, "bone"), (15, "bone"), (18, "bone"), (22, "bone"), (26, "bone"), (30, "bone"), (38, "bone"), (39, "bone"), (40, "bone"), (42, "bone"),
        (2, "chalk"), (4, "chalk"), (5, "chalk"), (6, "chalk"), (8, "chalk"), (9, "chalk"), (10, "chalk"), (11, "chalk"), (14, "chalk"), (15, "chalk"), (17, "chalk"),
    };

    public static float ShoreMetres(IslandShape shape, CityWall wall, float sea)
    {
        float wet = 0f;
        foreach (var run in wall.runs)
            foreach (var (a, b) in run.Segments())
            {
                int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude));
                for (int k = 0; k < n; k++)
                {
                    var p = Vector2.Lerp(a, b, (k + 0.5f) / n);
                    if (NearWater(shape, p, sea)) wet += (b - a).magnitude / n;
                }
            }
        return wet;
    }

    public static float LandwardShoreMetres(IslandShape shape, CityWall wall, float sea)
    {
        float wet = 0f;
        foreach (var run in wall.runs)
            foreach (var (a, b) in run.Landward())
            {
                int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude));
                for (int k = 0; k < n; k++)
                    if (NearWater(shape, Vector2.Lerp(a, b, (k + 0.5f) / n), sea)) wet += (b - a).magnitude / n;
            }
        return wet;
    }

    public static float AlongTheWaterfront(IslandShape shape, CityPlan plan, float sea)
    {
        float along = 0f;
        foreach (var run in plan.wall.runs)
        {
            int seg = 0;
            foreach (var (a, b) in run.Segments())
            {
                bool shore = run.ToTheShore(seg++);
                float len = (b - a).magnitude;
                int n = Mathf.Max(1, Mathf.CeilToInt(len));
                for (int k = 0; k < n; k++)
                {
                    var p = Vector2.Lerp(a, b, (k + 0.5f) / n);
                    bool counts = CityWallWater.NearTheWaterfront(plan, p) && CityWallWater.FromWater(shape, p, sea, CityWallWater.WaterfrontClear) < CityWallWater.WaterfrontClear;
                    if (!counts && NearWater(shape, p, sea))
                    {
                        if (!shore) counts = true;
                        else
                        {
                            var d = (b - a) / Mathf.Max(len, 1e-3f);
                            float fall = CityWallWater.FromWater(shape, p - d * 0.5f, sea, CityWallWater.ShoreClear + 1f) - CityWallWater.FromWater(shape, p + d * 0.5f, sea, CityWallWater.ShoreClear + 1f);
                            counts = Mathf.Abs(fall) < AlongFall;
                        }
                    }
                    if (counts) along += len / n;
                }
            }
        }
        return along;
    }

    public const float AlongFall = 0.5f;

    static bool NearWater(IslandShape shape, Vector2 p, float sea)
    {
        if (CityWallWater.Wet(shape, p, sea)) return true;
        foreach (float r in new[] { 2.5f, 5f, 7.5f, CityWallWater.ShoreClear - 0.1f })
            for (int k = 0; k < 32; k++)
                if (CityWallWater.Wet(shape, p + IslandShape.Compass(k * 11.25f) * r, sea)) return true;
        return false;
    }

    public static IEnumerable<(Vector2 at, Vector2 front, float width, float depth, string what)> Rectangles(CityPlan plan)
    {
        foreach (var p in plan.plots) yield return (p.at, p.front, p.width, p.depth, p.type.name);
        foreach (var p in plan.open) yield return (p.at, p.front, p.width, p.depth, "open plot");
        foreach (var a in plan.areas.Where(a => a.radius <= 0f)) yield return (a.at, a.front, a.width, a.depth, a.kind);
    }

    public static float FromRectangle(Vector2 p, Vector2 at, Vector2 front, float width, float depth)
    {
        var f = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        var side = new Vector2(f.y, -f.x);
        var d = p - at;
        float x = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, side)) - width * 0.5f), y = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, f)) - depth * 0.5f);
        return Mathf.Sqrt(x * x + y * y);
    }

    public static (int crossed, int near, float nearest) Plots(CityPlan plan)
    {
        int crossed = 0, near = 0;
        float nearest = float.MaxValue;
        var pts = new List<Vector2>();
        foreach (var run in plan.wall.runs)
            foreach (var (a, b) in run.Segments())
            {
                int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / 0.5f));
                for (int k = 0; k < n; k++) pts.Add(Vector2.Lerp(a, b, k / (float)n));
            }
        var style = plan.wall.style;
        foreach (var (at, front, w, d, what) in Rectangles(plan))
        {
            bool outside = plan.wall.outside.Exists(p => p.at == at) || plan.wall.outsideAreas.Exists(a => a.at == at);
            float edge = outside ? style.Outer : style.Inner, room = outside ? CityWallOutside.OutsideRoom(style) : style.Inner + style.clear;
            float reach = Mathf.Max(w, d) * 0.75f + plan.wall.style.Inner + plan.wall.style.clear + 2f;
            float least = float.MaxValue;
            foreach (var p in pts)
                if ((p - at).sqrMagnitude < reach * reach) least = Mathf.Min(least, FromRectangle(p, at, front, w, d));
            if (least == float.MaxValue) continue;
            nearest = Mathf.Min(nearest, least);
            if (least <= edge) crossed++;
            else if (least < room - 0.5f) near++;
            if (least < room - 0.5f && Environment.GetEnvironmentVariable("WALL_DEBUG") != null) Console.WriteLine($"  near: {what} at {at} {least:0.00} m{(outside ? ", outside" : "")}");
        }
        return (crossed, near, nearest);
    }

    public static int StrayCrossings(CityPlan plan)
    {
        int stray = 0;
        foreach (var s in plan.streets)
        {
            var pts = s.way.points;
            for (int k = 1; k < pts.Count; k++)
            {
                var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
                var b = new Vector2(pts[k].x, pts[k].z);
                foreach (var run in plan.wall.runs)
                    foreach (var (p, q) in run.Segments())
                        if (CityLines.Cross(a, b, p, q, out var x) && !plan.wall.gates.Any(g => g.streets.Contains(s) && Mathf.Abs(Vector2.Dot(x - g.at, g.along)) <= g.width * 0.5f + 0.5f)) stray++;
            }
        }
        return stray;
    }

    public static int Outside(CityPlan plan)
    {
        var w = plan.wall;
        bool In(Vector2 p) => w.Inside(p);
        int n = plan.plots.Count(p => !In(p.at) && !w.outside.Contains(p)) + plan.open.Count(p => !In(p.at) && !w.outside.Contains(p)) + plan.areas.Count(a => a.kind == CityOpen.Green && !In(a.at) && !w.outsideAreas.Contains(a));
        if (Environment.GetEnvironmentVariable("WALL_DEBUG") != null)
            foreach (var p in plan.plots.Concat(plan.open).Where(p => !In(p.at))) Console.WriteLine($"  outside: {p.type.name} at {p.at}");
        return n;
    }

    static string Gates(CityPlan plan) => string.Join(", ", plan.wall.gates.Select(g => $"{g.width:0.#} m ({string.Join("+", g.streets.Select(s => s.rank.ToString().ToLowerInvariant()))})"));

    public static int Run(string[] args)
    {
        if (args.Contains("--parts")) return PartsTable();
        if (args.Contains("--kinds")) return Kinds();
        var chosen = new List<(int, string)>();
        string folder = null, tag = null;
        bool before = false;
        for (int k = 1; k < args.Length; k++)
        {
            if (args[k] == "--png") { folder = args[++k]; tag = args[++k]; continue; }
            if (args[k] == "--before") { before = true; continue; }
            chosen.Add((int.Parse(args[k].Split(':')[0]), args[k].Split(':')[1]));
        }
        if (chosen.Count == 0) chosen.AddRange(Chosen);
        if (before)
            foreach (var t in CityThemes.All) t.rules = new CityPlanRules(t.layout, t.Rules.terrace, t.Rules.wellShrine, t.Rules.gateYards, t.Rules.innFire);
        Console.WriteLine("| city | kind | homes | wall m | runs | gates | gates' widths (the roads through) | gates on the land side | the land gate's lane m | homes outside (plots, greens) | piers | towers | turrets (each: m from the water, carried m, where) | watchtowers (C87) | towers carried past outlying houses | outlying plots taken back in at their root | each tower: m from the water, carried m, its ground | towers on a cliff top (each: m over the sea, m back from the edge, m from the wall's end) | ends inland, why | m of wall along the waterfront, the quay or the yard | m of the landward part within 10 m of the water (the sea, its reach) | plots crossed | plots within its clear room | nearest plot m | crossings not at a gate | plots and greens outside | stubs enclosed | bearings on a ridge, a cliff | plan ms (settle), the wall's own (least of 3) | none because |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (var (seed, which) in chosen)
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var (_, shape, sites, _) = CityTool.Settled(seed, which);
            double ms = clock.Elapsed.TotalMilliseconds;
            var plan = sites.city;
            var w = plan.wall;
            double wallMs = double.MaxValue;
            for (int round = 0; round < 3; round++)
            {
                clock.Restart();
                CityWalls.Lay(shape, plan);
                wallMs = Math.Min(wallMs, clock.Elapsed.TotalMilliseconds);
            }
            if (w == null || !w.Stands)
                Console.WriteLine($"| {seed} {plan.theme.id} {plan.name} | {CityWallStyles.Of(plan.theme).name} | {plan.Houses} | 0 | 0 | 0 | | 0 | | 0 | 0 | 0 | 0 | 0 | | | 0 | | 0 | 0 | 0 | | 0 | 0 | 0 | | {ms:0}, the wall {wallMs:0} | {w?.none ?? "laid before C52"} |");
            else
            {
                var (crossed, near, nearest) = Plots(plan);
                float sea = CityShore.Line(shape, plan);
                string towers = string.Join("; ", w.towers.Select(t => $"{t.fromWater:0.0}, {t.carried:0}, {t.stands.ToString().ToLowerInvariant()}{(t.terraces > 0 ? $", down {t.terraces} terraces" : "")}"));
                string inland = string.Join("; ", w.inland.Select(i => i.why));
                Console.WriteLine($"| {seed} {plan.theme.id} {plan.name} | {w.style.name} | {plan.Houses} | {w.Length:0} | {w.runs.Count} | {w.gates.Count} | {Gates(plan)} | {w.gates.Count(g => CityWallGates.OnTheLandSide(w, g.at))} | {(w.landGate != null ? $"{w.landGate.Length:0}" : "-")} | {w.outside.Count(PlotsTool.Housing)} ({w.outside.Count}, {w.outsideAreas.Count}) | {w.piers.Count} | {w.towers.Count} | {w.turrets.Count}{string.Concat(w.turrets.Select(t => $"; {t.fromWater:0.0}, {t.carried:0}, ({t.at.x:0}, {t.at.y:0})"))} | {w.watchtowers.Count}{(w.watchtowers.Count > 0 ? $" (nearest a strong point's side or end {NearestStrong(w):0} m, apart {Apart(w)})" : "")} | {w.towers.Count(t => t.past) + w.turrets.Count(t => t.past)} | {w.backIn.Count} | {towers} | {(w.towers.Any(t => t.cliffTop) ? string.Join("; ", w.towers.Where(t => t.cliffTop).Select(t => $"{t.overSea:0}, {t.fromEdge:0.0}, {t.fromEnd:0}")) : "-")} | {(w.inland.Count == 0 ? "0" : $"{w.inland.Count}: {inland}")} | {AlongTheWaterfront(shape, plan, sea):0} | {LandwardShoreMetres(shape, w, 0f):0}, {LandwardShoreMetres(shape, w, sea):0} | {crossed} | {near} | {nearest:0.0} | {StrayCrossings(plan)} | {Outside(plan)} | {w.stubs} | {w.ridges}, {w.cliffs} | {ms:0}, the wall {wallMs:0} | |");
            }
            if (folder != null) Draw(shape, plan, Path.Combine(folder, $"{plan.theme.id}-seed{seed}-{tag}.png"));
        }
        foreach (var t in CityThemes.All) t.rules = null;
        return 0;
    }

    public static float NearestStrong(CityWall w)
    {
        float best = float.MaxValue;
        foreach (var t in w.watchtowers)
        {
            float half = t.wide * 0.5f;
            if (t.fromEnd >= 0f) best = Mathf.Min(best, t.fromEnd - half);
            foreach (var g in w.gates) best = Mathf.Min(best, (t.at - g.at).magnitude - g.width * 0.5f - w.style.pierWide - half);
            foreach (var u in w.towers.Concat(w.turrets)) best = Mathf.Min(best, (t.at - u.at).magnitude - u.wide * 0.5f - half);
        }
        return best;
    }

    public static string Apart(CityWall w)
    {
        if (w.watchtowers.Count < 2) return "-";
        var d = w.watchtowers.Select(t => w.watchtowers.Where(u => u != t).Min(u => (u.at - t.at).magnitude)).ToList();
        return $"{d.Min():0} to {d.Max():0} m";
    }

    static int Kinds()
    {
        Console.WriteLine("| theme | its edge | built |");
        Console.WriteLine("|---|---|---|");
        foreach (var t in CityThemes.All) Console.WriteLine($"| {t.id} | {CityWallStyles.Of(t).name} ({CityWallStyles.Of(t).kind}) | {(t.Rules.wall != null ? "yes" : "no")} |");
        return 0;
    }

    static int PartsTable()
    {
        Console.WriteLine("| part | laid at (m, along x deep) | stands (m, w x d, high) | parts | solids by look | what it is |");
        Console.WriteLine("|---|---|---|---|---|---|");
        var rows = new List<(string, KitRecipe)> { ("rib wall", BoneWall.Make("rib wall")) };
        for (int seed = 1; seed <= 4; seed++) rows.Add(($"coastal tower, seed {seed} ({BoneWall.DrumCourses(seed)} courses)", BoneWall.Make(BoneWall.TowerName, 0f, seed)));
        foreach (float road in new[] { 4f, 8f, 12f })
            rows.Add(($"great jaw gate, a {road:0} m road", BoneWall.Make("great jaw gate", BoneWall.GateFrontage(road))));
        foreach (var (name, r) in rows)
        {
            r.Footprint(out var lo, out var hi);
            string looks = string.Join(", ", r.near.GroupBy(x => x.look).OrderBy(g => g.Key).Select(g => $"{g.Count()} {g.Key}"));
            string parts = string.Join(", ", r.parts.GroupBy(x => x).OrderBy(g => g.Key.ToString()).Select(g => $"{g.Count()} {g.Key}"));
            var t = BoneWall.Part(r.type);
            Console.WriteLine($"| {name} | {r.frontage:0.0} x {r.depth:0.0} | {hi.x - lo.x:0.00} x {hi.z - lo.z:0.00}, {hi.y:0.00} | {parts} | {looks} | {t.tells} |");
        }
        return 0;
    }

    public static void Draw(IslandShape shape, CityPlan plan, string path)
    {
        var w = plan.wall;
        ShoreTool.Draw(shape, plan, path, pic =>
        {
            foreach (var p in plan.plots.Where(PlotsTool.Housing))
                foreach (var q in p.Points(ShoreTool.PictureMetre * 0.5f)) pic.Spot(q, 0, 0.55f, 0.55f, 0.55f);
            foreach (var p in plan.open)
                foreach (var q in p.Points(ShoreTool.PictureMetre * 0.5f)) pic.Spot(q, 0, 0.95f, 0.55f, 0.1f);
            foreach (var a in OpenSpaceTool.Greens(plan))
                foreach (var q in OpenSpaceTool.Points(a, ShoreTool.PictureMetre * 0.5f)) pic.Spot(q, 0, 0.85f, 0.2f, 0.75f);
            pic.Ring(plan.market, plan.marketRadius, 1f, 1f, 1f);
            if (w == null || !w.Stands) return;
            foreach (var run in w.runs)
            {
                var line = run.closed ? run.line.Concat(new[] { run.line[0] }).ToList() : run.line;
                if (w.style.outer > 0f)
                {
                    var outside = Offset(line, plan.market, w.style.Inner + w.style.outer * 0.5f);
                    pic.Line(outside, w.style.outer * 0.5f, 0.15f, 0.2f, 0.45f);
                }
                pic.Line(line, Mathf.Max(2.5f, w.style.thick * 0.5f + 1f), 0.1f, 0.08f, 0.08f);
                if (w.style.kind == WallKind.Bank) pic.Line(line, Mathf.Max(1.5f, w.style.thick * 0.5f), 0.55f, 0.7f, 0.25f);
                else pic.Line(line, 1.5f, 1f, 0.97f, 0.88f);
            }
            foreach (var g in w.gates)
                pic.Line(new[] { g.at - g.along * g.width * 0.5f, g.at + g.along * g.width * 0.5f }, 2.5f, 1f, 0.85f, 0.1f);
            foreach (var p in w.piers) pic.Spot(p, 3, 0.85f, 0.1f, 0.1f);
            foreach (var t in w.towers)
            {
                pic.Ring(t.at, t.wide * 0.5f + 5f, 1f, 0.1f, 0.9f);
                pic.Ring(t.at, t.wide * 0.5f + 6f, 1f, 0.1f, 0.9f);
                pic.Spot(t.at, Mathf.CeilToInt(t.wide * 0.5f), 0.1f, 0.1f, 0.1f);
            }
            foreach (var t in w.turrets)
            {
                pic.Ring(t.at, t.wide * 0.5f + 5f, 1f, 0.55f, 0.05f);
                pic.Spot(t.at, Mathf.CeilToInt(t.wide * 0.5f), 0.1f, 0.1f, 0.1f);
            }
            foreach (var t in w.watchtowers)
            {
                pic.Ring(t.at, t.wide * 0.5f + 4f, 0.1f, 0.75f, 1f);
                pic.Spot(t.at, Mathf.CeilToInt(t.wide * 0.5f), 0.1f, 0.1f, 0.1f);
            }
            foreach (var (at, _) in w.inland) pic.Ring(at, 6f, 0.1f, 0.9f, 0.95f);
        }, plan.plots.Select(p => p.at).Concat(new[] { plan.market, plan.quay }).Concat(w != null ? w.runs.SelectMany(r => r.line) : Enumerable.Empty<Vector2>()));
    }

    static List<Vector2> Offset(List<Vector2> line, Vector2 centre, float by)
    {
        var o = new List<Vector2>();
        for (int k = 0; k < line.Count; k++)
        {
            var a = line[Mathf.Max(0, k - 1)];
            var b = line[Mathf.Min(line.Count - 1, k + 1)];
            var d = (b - a).sqrMagnitude > 1e-6f ? (b - a).normalized : Vector2.up;
            var n = new Vector2(d.y, -d.x);
            if (Vector2.Dot(n, line[k] - centre) < 0f) n = -n;
            o.Add(line[k] + n * by);
        }
        return o;
    }
}
