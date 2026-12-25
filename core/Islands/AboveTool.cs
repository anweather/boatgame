// The island tool's `above [seed:which ...] [--png <folder> <tag>]` (C84): lays each city and prints its streets' surfaces seen from above as play lays them (CityStreetSurface): the street on street overlapping area outside the market, the slivers (meetings under SquareLeast degrees with no square over them) and the gaps (an end near another street with ground between), each by place and street, and the widths by rank as laid and as seen; with --png the whole plan at a cell a pixel and three close views 120 m across (the middle of the built ground, the market and the wall's first gate or else the quay) at four pixels a cell, the streets by rank, the overlap red, slivers yellow rings and gaps magenta rings, and each square's standing sarsen a magenta dot (C112).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class AboveTool
{
    public const float CloseMetres = 120f, GroundEvery = 2f, StoneShown = 1.5f;
    public const int CloseScale = 4;

    public static readonly (int seed, string which)[] BoneCities = { (13, "bone"), (3, "bone"), (9, "bone"), (15, "bone") };

    public static int Run(string[] args)
    {
        var chosen = new List<(int, string)>();
        string folder = null, tag = null;
        var spots = new List<Vector2>();
        for (int k = 1; k < args.Length; k++)
        {
            if (args[k] == "--png") { folder = args[++k]; tag = args[++k]; continue; }
            if (args[k] == "--at") { var xy = args[++k].Split(','); spots.Add(new Vector2(float.Parse(xy[0], System.Globalization.CultureInfo.InvariantCulture), float.Parse(xy[1], System.Globalization.CultureInfo.InvariantCulture))); continue; }
            chosen.Add((int.Parse(args[k].Split(':')[0]), args[k].Split(':')[1]));
        }
        if (chosen.Count == 0) chosen.AddRange(BoneCities);
        foreach (var (seed, which) in chosen)
        {
            var (_, shape, sites, _) = CityTool.Settled(seed, which);
            var plan = sites.city;
            if (plan == null) { Console.WriteLine($"seed {seed} has no {which} city"); continue; }
            var surface = new CityStreetSurface(plan);
            Say(seed, plan, surface);
            foreach (var spot in spots)
                foreach (var s in surface.streets)
                {
                    var l = CityStreetCrossings.Line(s);
                    foreach (var e in new[] { l[0], l[l.Count - 1] })
                        if ((e - plan.market - spot).magnitude < 15f) Console.WriteLine($"  near {spot.x:0},{spot.y:0}: {Name(s)} ({s.rank}, {s.kind}{(s.cut ? ", cut" : "")}{(s.island ? ", island" : "")}) ends at {e.x - plan.market.x:0},{e.y - plan.market.y:0}, {s.Length:0} m long");
                }
            if (folder != null) Draw(shape, plan, surface, folder, $"{plan.theme.id}-seed{seed}-{tag}", spots);
        }
        return 0;
    }

    static string Name(CityStreet s) => s.name ?? $"({s.kind})";

    static string Where(CityPlan plan, Vector2 p) => $"{p.x - plan.market.x:0},{p.y - plan.market.y:0}";

    public static void Say(int seed, CityPlan plan, CityStreetSurface surface)
    {
        var slivers = surface.Slivers().ToList();
        Console.WriteLine($"## {plan.name} ({plan.theme.id}, seed {seed}; places from its market at {plan.market.x:0}, {plan.market.y:0}): {surface.streets.Count} streets, {surface.streets.Sum(s => s.Length):0} m, the market's square and {plan.areas.Count(a => CityJoins.IsJoint(a))} small squares where streets meet; by rank (m): {string.Join(", ", surface.streets.Where(s => !s.island).GroupBy(s => s.rank).OrderBy(g => g.Key).Select(g => $"{g.Key} {g.Sum(s => s.Length):0} in {g.Count()}"))}");
        if (plan.joins != null)
        {
            Console.WriteLine($"where the streets meet: {plan.joins}");
            foreach (var l in plan.joins.left) Console.WriteLine($"  left: {l}");
            foreach (var l in plan.joins.squares) Console.WriteLine($"  square: {l}");
        }
        Console.WriteLine($"overlapping street area outside the market: {surface.OverlapMetres():0} m2 (with the market {surface.OverlapMetres(true):0} m2; the island's own paths on one another, kept as they are, {surface.OverlapMetres(false, true):0} m2)");
        Console.WriteLine($"meetings: {surface.meetings.Count} ({surface.meetings.Count(m => m.end)} an end on a street, {surface.meetings.Count(m => !m.end)} crossings); slivers under {CityStreetSurface.SquareLeast:0} degrees with no square: {slivers.Count}; gaps: {surface.gaps.Count}");
        foreach (var m in slivers.OrderBy(m => m.degrees)) Console.WriteLine($"  sliver {m.degrees:0} deg at {Where(plan, m.at)} from the market: {Name(m.street)} ({m.street.rank}) {(m.end ? "ends on" : "crosses")} {Name(m.other)} ({m.other.rank})");
        foreach (var g in surface.gaps.OrderByDescending(g => g.metres)) Console.WriteLine($"  gap {g.metres:0.0} m at {Where(plan, g.at)}: {Name(g.street)} ({g.street.rank})");
        var big = new Dictionary<(CityStreet, CityStreet), int>();
        foreach (var c in surface.OverlapCellPairs())
            big[c] = big.TryGetValue(c, out var n) ? n + 1 : 1;
        foreach (var kv in big.OrderByDescending(kv => kv.Value).Take(12)) Console.WriteLine($"  overlap {kv.Value * CityStreetSurface.Cell * CityStreetSurface.Cell:0} m2: {Name(kv.Key.Item1)} ({kv.Key.Item1.rank}{(kv.Key.Item1.cut ? ", cut" : "")}) on {Name(kv.Key.Item2)} ({kv.Key.Item2.rank}{(kv.Key.Item2.cut ? ", cut" : "")}) about {Where(plan, surface.OverlapCells().Where(c => surface.OverlapPair(c) == kv.Key).Aggregate(Vector2.zero, (a, b) => a + b) / kv.Value)}");
        foreach (var l in plan.quayLandings.Where(l => !plan.streets.Any(s => s.kind != CityStreetKind.Bridge && s.way.Nearest(l, out _) < 0.5f))) Console.WriteLine($"  a quay landing on no street: at {Where(plan, l)}, the nearest street {plan.streets.Where(s => s.kind != CityStreetKind.Bridge).Min(s => s.way.Nearest(l, out _)):0.0} m off, {(l - plan.quay).magnitude:0.0} m from the quay, {plan.quayLandings.Where(o => o != l).Select(o => (o - l).magnitude).DefaultIfEmpty(0f).Min():0.0} m from the next landing");
        foreach (var s in plan.streets.Where(s => s.kind != CityStreetKind.Bridge))
        {
            int over = 0;
            for (int k = 1; k < s.way.points.Count; k++)
            {
                var a = s.way.points[k - 1];
                var b = s.way.points[k];
                float run = new Vector2(b.x - a.x, b.z - a.z).magnitude;
                if (run > 1e-3f && Mathf.Abs(b.y - a.y) / run > s.way.grade + 1e-3f) over++;
            }
            if (over > 2 * s.way.steps + 2) Console.WriteLine($"  over its grade: {Name(s)} ({s.rank}) {s.Length:0} m, {over} pieces over {s.way.grade:0.00}, {s.way.steps} steps, from {Where(plan, new Vector2(s.way.points[0].x, s.way.points[0].z))}: {string.Join(" ", s.way.points.Select(q => $"({q.x - plan.market.x:0.0},{q.z - plan.market.y:0.0},{q.y:0.00})"))}");
        }
        foreach (var a in plan.areas.Where(CityJoins.IsJoint).Where(a => !surface.streets.Any(s => s.way.Nearest(a.at, out _) <= a.radius + s.way.halfWidth))) Console.WriteLine($"  a small square on no street: at {Where(plan, a.at)}, {a.radius:0.0} m");
        foreach (var s in surface.streets.Where(s => !s.island && Mathf.Abs(s.way.halfWidth - plan.Rules.HalfOf(s.rank)) > 0.01f)) Console.WriteLine($"  wider or narrower than its rank: {Name(s)} ({s.rank}, {s.kind}) {s.way.halfWidth * 2f:0.0} m, its rank {plan.Rules.HalfOf(s.rank) * 2f:0.0} m, {s.Length:0} m long");
        Console.WriteLine("| rank | laid (m) | seen across its middle, the middle (m) | the 95th in a hundred (m) | metres |");
        Console.WriteLine("|---|---|---|---|---|");
        foreach (var kv in surface.Widths()) Console.WriteLine($"| {kv.Key} | {kv.Value.laid:0.0} | {kv.Value.middle:0.0} | {kv.Value.wide:0.0} | {kv.Value.metres:0} |");
    }

    static (float r, float g, float b) Colour(CityStreet s) => s.rank == RoadRank.Major ? (0.93f, 0.91f, 0.84f) : s.rank == RoadRank.Minor ? (0.78f, 0.76f, 0.70f) : (0.62f, 0.55f, 0.45f);

    public static void Draw(IslandShape shape, CityPlan plan, CityStreetSurface surface, string folder, string name, List<Vector2> spots = null)
    {
        Directory.CreateDirectory(folder);
        var gate = plan.wall?.gates.Count > 0 ? plan.wall.gates[0].at : plan.quay;
        var places = new List<(string, Vector2)>();
        if (spots == null || spots.Count == 0)
        {
            Picture(shape, plan, surface, surface.origin, surface.width, surface.height, 1).Save(Path.Combine(folder, $"{name}.png"));
            places.AddRange(new[] { ("middle", Middle(plan)), ("market", plan.market), (plan.wall?.gates.Count > 0 ? "gate" : "quay", gate) });
        }
        else foreach (var s in spots) places.Add(($"at{s.x:0}_{s.y:0}", plan.market + s));
        foreach (var (place, at) in places)
        {
            int n = Mathf.RoundToInt(CloseMetres / CityStreetSurface.Cell);
            var corner = at - Vector2.one * (CloseMetres * 0.5f);
            Picture(shape, plan, surface, corner, n, n, CloseScale).Save(Path.Combine(folder, $"{name}-{place}.png"));
        }
    }

    public static Vector2 Middle(CityPlan plan)
    {
        var homes = plan.plots.Where(PlotsTool.Housing).Select(p => p.at).ToList();
        if (homes.Count == 0) return plan.centre;
        var mean = homes.Aggregate(Vector2.zero, (a, b) => a + b) / homes.Count;
        return homes.OrderBy(p => (p - mean).sqrMagnitude).First();
    }

    static Picture Picture(IslandShape shape, CityPlan plan, CityStreetSurface surface, Vector2 corner, int cellsX, int cellsY, int scale)
    {
        float cell = CityStreetSurface.Cell;
        var pic = new Picture(cellsX * scale, cellsY * scale);
        float line = CityShore.Floats(plan) ? float.NegativeInfinity : CityShore.Line(shape, plan);
        Vector2 World(int px, int py) => corner + new Vector2((px + 0.5f) / scale * cell, (cellsY - (py + 0.5f) / scale) * cell);
        (int, int) Pixel(Vector2 p) => (Mathf.FloorToInt((p.x - corner.x) / cell * scale), Mathf.FloorToInt((cellsY - (p.y - corner.y) / cell) * scale));
        var ground = new Dictionary<(int, int), (float, float, float)>();
        (float, float, float) Ground(Vector2 p)
        {
            var key = (Mathf.FloorToInt(p.x / GroundEvery), Mathf.FloorToInt(p.y / GroundEvery));
            if (ground.TryGetValue(key, out var c)) return c;
            float h = shape.Height(new Vector2((key.Item1 + 0.5f) * GroundEvery, (key.Item2 + 0.5f) * GroundEvery), out _, out bool lake);
            if (lake) c = (0.35f, 0.55f, 0.6f);
            else if (h < 0f) { float d = Mathf.Clamp01(-h / 8f); c = (0.2f - 0.12f * d, 0.4f - 0.2f * d, 0.65f - 0.2f * d); }
            else if (h < line) c = (0.85f, 0.75f, 0.45f);
            else { float t = Mathf.Clamp01(h / 25f); c = (0.4f + 0.2f * t, 0.55f + 0.15f * t, 0.32f + 0.2f * t); }
            ground[key] = c;
            return c;
        }
        var plotCells = new HashSet<int>();
        foreach (var p in plan.plots.Concat(plan.open))
            foreach (var q in p.Points(cell * 0.5f, true)) plotCells.Add(surface.Index(q));
        for (int py = 0; py < pic.height; py++)
            for (int px = 0; px < pic.width; px++)
            {
                var w = World(px, py);
                int k = surface.Index(w);
                (float r, float g, float b) c;
                if (k >= 0 && surface.deep[k] > 1 && !surface.square[k]) c = (0.95f, 0.1f, 0.1f);
                else if (k >= 0 && surface.count[k] >= 1) c = Colour(surface.streets[surface.first[k]]);
                else if (k >= 0 && surface.square[k]) c = (0.55f, 0.8f, 0.85f);
                else if (k >= 0 && plotCells.Contains(k)) c = (0.55f, 0.35f, 0.3f);
                else c = Ground(w);
                pic.Set(px, py, c.r, c.g, c.b);
            }
        void Ring(Vector2 at, float metres, float r, float g, float b)
        {
            int rad = Mathf.Max(3, Mathf.RoundToInt(metres / cell * scale));
            var (cx, cy) = Pixel(at);
            for (int a = 0; a < 360; a += 2)
                for (int t = 0; t < Mathf.Max(1, scale / 2 + 1); t++)
                    pic.Set(cx + Mathf.RoundToInt(Mathf.Cos(a * Mathf.Deg2Rad) * (rad + t)), cy + Mathf.RoundToInt(Mathf.Sin(a * Mathf.Deg2Rad) * (rad + t)), r, g, b);
        }
        foreach (var m in surface.Slivers()) Ring(m.at, 6f, 1f, 0.9f, 0.1f);
        foreach (var gap in surface.gaps) Ring(gap.at, 4f, 0.95f, 0.2f, 0.95f);
        foreach (var t in plan.furniture)
        {
            if (t.kind != CitySquares.Stone) continue;
            var (cx, cy) = Pixel(t.at);
            int rad = Mathf.Max(2, Mathf.RoundToInt(StoneShown / cell * scale));
            for (int dy = -rad; dy <= rad; dy++)
                for (int dx = -rad; dx <= rad; dx++)
                    if (dx * dx + dy * dy <= rad * rad) pic.Set(cx + dx, cy + dy, 0.9f, 0.1f, 0.85f);
        }
        return pic;
    }
}
