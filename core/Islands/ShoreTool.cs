// The sea's reach on the great cities' shores (C41): `shore [seed:which ... | all] [--wet] [--before] [--again] [--png <folder> <tag>]` lays each city and prints, a city a row, the height the sea reaches on its shore, its line (the reach and a margin), its streets, the metres of them under the reach and under the line, the market's ground and the doors under the line, what was raised as quay, embankment or boardwalk, its moorings, the doors raised and what was moved (all: four seeds of each theme; --wet lists each stretch under the line; --before takes the raising off again, its doors as raised; --again lays the plan a second time on the same island and prints its ground's sum before and after); with --png it draws each city from above at PictureMetre a pixel, the streets under the line red, the raised ones by their kind (a quay cyan, an embankment green, a boardwalk orange, the sea's edge white, a mooring yellow) and the moved ones magenta.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class ShoreTool
{
    public const float PictureMetre = 1f, PictureMargin = 60f;

    public static readonly (int seed, string which)[] Seeds =
    {
        (1, "giant"), (2, "giant"), (3, "giant"), (4, "giant"),
        (1, "cone"), (2, "cone"), (3, "cone"), (4, "cone"),
        (6, "chalk"), (2, "chalk"), (4, "chalk"), (5, "chalk"),
        (1, "hulks"), (2, "hulks"), (5, "hulks"), (6, "hulks"),
        (1, "cliff"), (2, "cliff"), (4, "cliff"), (8, "cliff"),
        (3, "grid"), (8, "grid"), (9, "grid"), (10, "grid"),
        (3, "bone"), (9, "bone"), (13, "bone"), (15, "bone"),
        (3, "caps"), (4, "caps"), (6, "caps"), (7, "caps"),
        (5, "stilt"), (7, "stilt"), (26, "stilt"), (46, "stilt"),
    };

    public static int Run(string[] args)
    {
        var chosen = new List<string>();
        string folder = null, tag = "plan";
        bool wet = false, again = false, before = false;
        for (int k = 1; k < args.Length; k++)
        {
            if (args[k] == "--png") { folder = args[++k]; tag = args[++k]; continue; }
            if (args[k] == "--wet") { wet = true; continue; }
            if (args[k] == "--again") { again = true; continue; }
            if (args[k] == "--before") { before = true; continue; }
            chosen.Add(args[k]);
        }
        if (chosen.Count == 0) chosen.AddRange(CityTool.Studied.Select(x => $"{x.seed}:{x.which}"));
        if (chosen.Count == 1 && chosen[0] == "all") chosen = Seeds.Select(x => $"{x.seed}:{x.which}").ToList();
        Console.WriteLine("| city | theme | the sea's reach m | line m | streets km | under the reach m | under the line m | market cells under | doors under | quay m | embankment m | boardwalk m | moorings | doors raised | moved m |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (var c in chosen)
        {
            int seed = int.Parse(c.Split(':')[0]);
            string which = c.Split(':')[1];
            var (_, shape, sites, _) = CityTool.Settled(seed, which);
            var plan = sites.city;
            if (before)
            {
                CityShore.Undo(shape);
                plan.waterfront.Clear();
                plan.areas.RemoveAll(a => a.kind == CityShore.MarketDeck);
            }
            Console.WriteLine(Row(seed, shape, plan));
            if (again)
            {
                float Sum() { float t = 0f; for (float y = -400f; y <= 400f; y += 3f) for (float x = -400f; x <= 400f; x += 3f) t += shape.Height(plan.centre + new Vector2(x, y)); return t; }
                float first = Sum();
                var kept = shape.banks.All.ToList();
                var clock = new System.Diagnostics.Stopwatch();
                double raisedMs = double.MaxValue, bareMs = double.MaxValue;
                for (int round = 0; round < 3; round++)
                {
                    shape.banks.Clear();
                    clock.Restart();
                    Sum();
                    bareMs = Math.Min(bareMs, clock.Elapsed.TotalMilliseconds);
                    foreach (var e in kept) shape.banks.Add(e);
                    clock.Restart();
                    Sum();
                    raisedMs = Math.Min(raisedMs, clock.Elapsed.TotalMilliseconds);
                }
                var site = sites.sites.First(x => x.type.work == SiteWork.City);
                var second = CityLayouts.Lay(shape, sites, site, sites.order);
                Console.WriteLine($"  laid again: the ground's sum {first:0.0} then {Sum():0.0}; {kept.Count} embankments; 71,289 heights in {raisedMs:0} ms with them, {bareMs:0} ms without (the least of three); " + Row(seed, shape, second));
            }
            if (wet && !CityShore.Floats(plan))
                foreach (var w in CityShore.Wet(shape, plan, CityShore.Line(shape, plan)))
                    Console.WriteLine($"  under the line: {w.street.name} ({w.street.rank} {w.street.kind}) {w.from:0} to {w.to:0} m of {w.street.Length:0} m from {w.points[0]}");
            if (folder != null) Draw(shape, plan, System.IO.Path.Combine(folder, $"{plan.theme.id}-seed{seed}-{tag}.png"));
        }
        return 0;
    }

    public static string Row(int seed, IslandShape shape, CityPlan plan)
    {
        if (CityShore.Floats(plan)) return $"| {plan.name} (seed {seed}) | {plan.theme.id} | afloat | - | {CityShore.StreetMetres(plan) / 1000f:0.0} | - | - | - | - | - | - | - | - | - | - |";
        float reach = CityShore.Reach(shape, plan), line = reach + CityShore.Margin;
        float under = CityShore.Metres(CityShore.Wet(shape, plan, reach)), underLine = CityShore.Metres(CityShore.Wet(shape, plan, line));
        float quay = plan.waterfront.Where(x => x.kind == CityEdgeKind.Quay).Sum(x => x.Length), bank = plan.waterfront.Where(x => x.kind == CityEdgeKind.Embankment).Sum(x => x.Length);
        float boards = plan.waterfront.Where(x => x.kind == CityEdgeKind.Boardwalk).Sum(x => x.Length);
        int moorings = plan.waterfront.Sum(x => x.moorings.Count);
        return $"| {plan.name} (seed {seed}) | {plan.theme.id} | {reach:0.00} | {line:0.00} | {CityShore.StreetMetres(plan) / 1000f:0.0} | {under:0} | {underLine:0} | {CityShore.MarketUnder(shape, plan, line)} | {CityShore.DoorsUnder(plan, line).Count} | {quay:0} | {bank:0} | {boards:0} | {moorings} | {plan.raisedDoors} | {plan.moved:0} |";
    }

    public sealed class Overlay
    {
        public Action<Vector2, float, float, float, float> Ring;
        public Action<IEnumerable<Vector2>, float, float, float, float> Line;
        public Action<Vector2, int, float, float, float> Spot;
    }

    public static void Draw(IslandShape shape, CityPlan plan, string path, Action<Overlay> more = null, IEnumerable<Vector2> also = null, Vector2? around = null, float aroundMetres = 0f)
    {
        var lo = plan.centre - Vector2.one * plan.radius;
        var hi = plan.centre + Vector2.one * plan.radius;
        foreach (var q in also ?? Enumerable.Empty<Vector2>())
        {
            lo = Vector2.Min(lo, q);
            hi = Vector2.Max(hi, q);
        }
        if (around.HasValue)
        {
            lo = around.Value - Vector2.one * aroundMetres;
            hi = around.Value + Vector2.one * aroundMetres;
        }
        float r = Mathf.Max(hi.x - lo.x, hi.y - lo.y) * 0.5f + (around.HasValue ? 0f : PictureMargin);
        int n = Mathf.CeilToInt(2f * r / PictureMetre);
        var pic = new Picture(n, n);
        var origin = (lo + hi) * 0.5f - new Vector2(r, r);
        float line = CityShore.Floats(plan) ? float.NegativeInfinity : CityShore.Line(shape, plan);
        Vector2 World(int x, int y) => origin + new Vector2(x * PictureMetre, (n - 1 - y) * PictureMetre);
        (int x, int y) Pixel(Vector2 p) => (Mathf.RoundToInt((p.x - origin.x) / PictureMetre), n - 1 - Mathf.RoundToInt((p.y - origin.y) / PictureMetre));
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float h = shape.Height(World(x, y), out _, out bool lake);
                if (lake) pic.Set(x, y, 0.35f, 0.55f, 0.6f);
                else if (h < 0f) { float d = Mathf.Clamp01(-h / 8f); pic.Set(x, y, 0.2f - 0.12f * d, 0.4f - 0.2f * d, 0.65f - 0.2f * d); }
                else if (h < line) pic.Set(x, y, 0.85f, 0.75f, 0.45f);
                else { float t = Mathf.Clamp01(h / 25f); pic.Set(x, y, 0.45f + 0.35f * t, 0.6f + 0.2f * t, 0.35f + 0.4f * t); }
            }
        foreach (var p in plan.plots)
            foreach (var q in p.Points(PictureMetre, true))
            {
                var (x, y) = Pixel(q);
                pic.Set(x, y, 0.55f, 0.35f, 0.3f);
            }
        void Band(IEnumerable<Vector2> pts, float half, float cr, float cg, float cb)
        {
            Vector2? last = null;
            foreach (var p in pts)
            {
                if (last.HasValue)
                {
                    int steps = Mathf.Max(1, Mathf.CeilToInt((p - last.Value).magnitude / PictureMetre));
                    for (int k = 0; k <= steps; k++)
                    {
                        var (x, y) = Pixel(Vector2.Lerp(last.Value, p, k / (float)steps));
                        pic.Dot(x, y, Mathf.Max(1, Mathf.RoundToInt(half / PictureMetre)), cr, cg, cb);
                    }
                }
                last = p;
            }
        }
        foreach (var s in plan.streets)
            Band(s.way.points.Select(p => new Vector2(p.x, p.z)), s.way.halfWidth, s.kind == CityStreetKind.Bridge ? 0.6f : 0.25f, 0.25f, s.kind == CityStreetKind.Bridge ? 0.3f : 0.25f);
        foreach (var e in plan.waterfront)
        {
            var (cr, cg, cb) = e.kind == CityEdgeKind.Quay ? (0.1f, 0.85f, 0.95f) : e.kind == CityEdgeKind.Embankment ? (0.15f, 0.75f, 0.25f) : (0.95f, 0.6f, 0.15f);
            Band(e.line, e.half, cr, cg, cb);
            Band(e.edge, 0.6f, 1f, 1f, 1f);
            foreach (var b in e.moorings)
            {
                var (x, y) = Pixel(b);
                pic.Dot(x, y, 3, 1f, 0.9f, 0.1f);
            }
        }
        foreach (var m in plan.movedLines) Band(m, 2f, 0.9f, 0.2f, 0.9f);
        if (!CityShore.Floats(plan))
            foreach (var w in CityShore.Wet(shape, plan, line)) Band(w.points, Mathf.Max(1.5f, w.street.way.halfWidth), 0.95f, 0.1f, 0.1f);
        if (more != null)
            more(new Overlay
            {
                Line = Band,
                Spot = (p, r, cr, cg, cb) => { var (x, y) = Pixel(p); pic.Dot(x, y, r, cr, cg, cb); },
                Ring = (c, r, cr, cg, cb) => Band(Enumerable.Range(0, 73).Select(k => c + new Vector2(Mathf.Cos(k * Mathf.PI / 36f), Mathf.Sin(k * Mathf.PI / 36f)) * r), 0.8f, cr, cg, cb),
            });
        var (qx, qy) = Pixel(plan.quay);
        pic.Dot(qx, qy, 5, 1f, 1f, 1f);
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
        pic.Save(path);
    }
}
