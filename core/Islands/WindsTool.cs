// The island tool's `winds [seed] [folder]` and `currents [seed] [folder]` (W14, W15, W16): the passages from the start to the nearest four cities, the headwind share by the game hour and the world's day, and each passage's time by raft and ship leaving at many hours, in the wind before W16 (no belts, the breezes 3 km out) and in the wind in play (the belts and the 6 km breezes, W16), or with W15's currents (a study, not in play), and a chart of seed 1's belts and breezes or currents with the ways.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class WindsTool
{
    public static readonly (string name, int row)[] Boats = { ("the raft", 0), ("the ship", 2) };
    public static readonly float[] Levels = { 1f, 2f, 3f };
    public static readonly float[] Offs = { 40f, 45f, 50f, 60f, 75f, 90f, 135f, 180f };
    public static readonly double[] DepartWorldHours = { 0, 6, 12, 18 };
    public const int GameHoursApart = 3, Cities = 4;
    public const double SampleEvery = 617.0, SampleDays = 14.0;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public sealed class Model
    {
        public string name;
        public bool belts, currents, planned;
    }

    public static readonly Model Today = new() { name = "before W16" };
    public static readonly Model Belts = new() { name = "in play (W16's belts and breezes)", belts = true, planned = true };
    public static readonly Model Currents = new() { name = "W15 currents, the wind before W16", currents = true, planned = true };
    public static readonly Model Both = new() { name = "W15 currents, the wind in play", belts = true, currents = true, planned = true };

    public static PaceSettings Before(PaceSettings pace)
    {
        var before = pace;
        before[WindBelts.Share] = 0f;
        before[LandAndSeaBreeze.BreezeKm] = 3f;
        return before;
    }

    public static Func<float, float, float>[] MadeGoods(string speedsFile)
    {
        var lines = System.IO.File.ReadAllLines(speedsFile);
        return Boats.Select(b =>
        {
            var knots = new float[Levels.Length, Offs.Length];
            for (int l = 0; l < Levels.Length; l++)
                for (int k = 0; k < Offs.Length; k++) knots[l, k] = float.Parse(lines[(b.row * Levels.Length + l) * Offs.Length + k], Inv);
            return PassageStudy.MadeGoodTabled(PassageStudy.SpeedOf(Levels, Offs, knots));
        }).ToArray();
    }

    public sealed class Leg
    {
        public PlacedIsland city;
        public Vector2 from, to;
        public List<Vector2> shortest;
        public readonly Dictionary<(Model, int), List<Vector2>> planned = new();
    }

    public sealed class Study
    {
        public int seed;
        public PassageStudy sea;
        public WindBelts belts;
        public SeaCurrents currents;
        public PaceSettings pace, before;
        public List<Leg> legs = new();
        public Func<float, float, float>[] madeGood;

        public Func<Vector2, double, Vector2> WindOf(Model m)
        {
            var s = new WeatherCells.Systems();
            var p = m.belts ? pace : before;
            return (at, world) => WeatherAhead.At(seed, at, world, p, 0f, Sky.DefaultLatitude, s).wind;
        }

        public Func<Vector2, double, Vector2> CurrentOf(Model m) => m.currents ? (at, world) => currents.At(at) : null;
    }

    public static Study Make(int seed, string speedsFile)
    {
        MadeIslands.Use();
        var avoid = new List<Vector3>();
        foreach (var p in new[] { IslandPlan.Home(seed), IslandPlan.Wreck(seed), IslandPlan.Forest(seed) }) avoid.Add(new Vector3(p.centre.x, p.centre.y, p.half));
        var placed = IslandLayout.All(seed, avoid);
        var ws = WorldSites.Make(seed, placed);
        var start = PassageStudy.Start(seed);
        var cities = placed.Where(p => ws.cityKeys.Contains(p.key)).OrderBy(p => World.Distance(p.centre, start)).Take(Cities).ToList();
        var shifted = cities.Select(c => new Vector2(World.Near(c.centre.x, start.x), c.centre.y)).ToList();
        var st = new Study { seed = seed, pace = PaceSettings.Default, belts = new WindBelts(seed, PaceSettings.Default), madeGood = MadeGoods(speedsFile) };
        st.before = Before(st.pace);
        var pts = shifted.Append(start).ToList();
        Vector2 lo = pts.Aggregate(Vector2.Min) - new Vector2(PassageStudy.Margin, PassageStudy.Margin), hi = pts.Aggregate(Vector2.Max) + new Vector2(PassageStudy.Margin, PassageStudy.Margin);
        var near = placed.Where(p => p.centre.x >= lo.x - p.recipe.Reach && p.centre.x <= hi.x + p.recipe.Reach && p.centre.y >= lo.y - p.recipe.Reach && p.centre.y <= hi.y + p.recipe.Reach).ToList();
        var isles = new PassageStudy.Isle[near.Count];
        Parallel.For(0, near.Count, k =>
        {
            var shape = IslandMaker.Fitted(near[k].recipe, out _);
            var c = near[k].centre;
            isles[k] = new PassageStudy.Isle { centre = c, reach = near[k].recipe.Reach, height = q => shape.Height(q - c) };
        });
        st.sea = PassageStudy.Around(seed, isles, pts);
        st.currents = new SeaCurrents(st.belts, near.Select(p => (p.centre, p.recipe.radius * Mathf.Sqrt(p.recipe.stretch))));
        foreach (var c in cities)
        {
            var leg = new Leg { city = c };
            leg.to = st.sea.OffCity(c.centre, c.recipe.Reach, start);
            leg.from = st.sea.OffShore(start, leg.to);
            leg.shortest = st.sea.Way(leg.from, leg.to);
            st.legs.Add(leg);
        }
        return st;
    }

    public static float Bearing(Vector2 d)
    {
        float b = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
        return b < 0f ? b + 360f : b;
    }

    public static void PrintWorld(Study st)
    {
        var start = PassageStudy.Start(st.seed);
        Console.WriteLine($"# The passages from the start, seed {st.seed}");
        Console.WriteLine();
        Console.WriteLine(string.Format(Inv, "The starting island's middle ({0:0}, {1:0}). The belts: {2:0} m wide, the first edge {3:0} m north of the line z = 0, its wave {4} times round the world, {5:0} m each way; trade belts from {6:0} at wind level {7:0.0}, return belts from {8:0} at {9:0.0}, the slack {10:0} m each side of an edge at {11:0.0}; the belt takes {12:0}% of the weather's own wind's place; breezes {13:0} km out (before W16 {14:0}). Currents: a stream {15:0.0} m/s, {16:0} m each side of each belt's middle; {17} channels, gaps under {18:0} m, {19:0.0} m/s at {20:0} m.",
            start.x, start.y, st.belts.width, st.belts.offset, st.belts.waves, WindBelts.Wave, WindBelts.TradeFrom, st.belts.tradeLevel, WindBelts.ReturnFrom, st.belts.returnLevel, WindBelts.Slack, WindBelts.SlackLevel, st.belts.share * 100f, st.pace[LandAndSeaBreeze.BreezeKm], st.before[LandAndSeaBreeze.BreezeKm],
            SeaCurrents.StreamSpeed, SeaCurrents.StreamHalf, st.currents.channels.Count, SeaCurrents.ChannelGap, SeaCurrents.ChannelSpeed, SeaCurrents.ChannelNarrow));
        Console.WriteLine();
        Console.WriteLine("| # | city's island | middle | straight km, bearing | off its shore at | shortest way km, legs | belt there |");
        Console.WriteLine("|---|---|---|---|---|---|---|");
        int n = 1;
        foreach (var l in st.legs)
        {
            var c = l.city;
            var d = new Vector2(World.Near(c.centre.x, start.x), c.centre.y) - start;
            Console.WriteLine(string.Format(Inv, "| {0} | {1}, {2} | ({3:0}, {4:0}) | {5:0.00}, {6:0} | ({7:0}, {8:0}) | {9:0.00}, {10} | {11} |", n++, c.recipe.biome.name, c.recipe.scale, c.centre.x, c.centre.y, d.magnitude / 1000f, Bearing(d), l.to.x, l.to.y, PassageStudy.LengthOf(l.shortest) / 1000f, l.shortest.Count - 1, st.belts.Trade(c.centre) ? "trade" : "return"));
        }
        Console.WriteLine();
    }

    public static void PrintHeadwinds(Study st, Model m)
    {
        int hourBins = 8, days = (int)SampleDays;
        Console.WriteLine($"## How often the wind is a headwind on the shortest way ({m.name})");
        Console.WriteLine();
        Console.WriteLine($"The wind from within {PassageStudy.Headwind:0} degrees of the way's heading, at a point every 1 km along each shortest way, at a moment every {SampleEvery:0} s of world time over {SampleDays:0} world days ({SampleDays * 24.0 * 3600.0 / SampleEvery:0} moments; a game day is {st.pace.dayMinutes:0} world minutes, so the moments fall at every game hour). The game has no seasons: the world's day (24 world hours) stands in for them.");
        Console.WriteLine();
        Console.WriteLine("| # | all | " + string.Join(" | ", Enumerable.Range(0, hourBins).Select(b => $"{(b * 3 + 7) % 24:00}-{(b * 3 + 10) % 24:00} h")) + " | least world day | most world day | wind level, mean |");
        Console.WriteLine("|---|---|" + string.Concat(Enumerable.Range(0, hourBins).Select(_ => "---|")) + "---|---|---|");
        int n = 1;
        foreach (var l in st.legs)
        {
            var pts = PassageStudy.Along(l.shortest, 1000f).ToList();
            var dirs = new List<Vector2>();
            for (int k = 0; k < pts.Count; k++)
            {
                var d = (k + 1 < pts.Count ? pts[k + 1] : pts[k]) - (k > 0 ? pts[k - 1] : pts[k]);
                dirs.Add(d.sqrMagnitude > 1e-6f ? d.normalized : Vector2.up);
            }
            int moments = (int)(SampleDays * 24.0 * 3600.0 / SampleEvery);
            var head = new int[moments];
            var level = new float[moments];
            var hour = new int[moments];
            Parallel.For(0, moments, () => st.WindOf(m), (k, _, wind) =>
            {
                double world = k * SampleEvery;
                hour[k] = (int)(st.pace.HourAt(world, 0f) - PaceSettings.NewWorldHour + 24f) % 24 / 3;
                for (int p = 0; p < pts.Count; p++)
                {
                    var w = wind(pts[p], world);
                    if (PassageStudy.OffTheWind(dirs[p], w) < PassageStudy.Headwind) head[k]++;
                    level[k] += WeatherCells.Strength(w.magnitude);
                }
                return wind;
            }, _ => { });
            float Share(IEnumerable<int> ks) => ks.Any() ? ks.Sum(k => head[k]) / (float)(ks.Count() * pts.Count) : 0f;
            var all = Enumerable.Range(0, moments).ToList();
            var byDay = Enumerable.Range(0, days).Select(d => Share(all.Where(k => (int)(k * SampleEvery / 86400.0) == d))).ToList();
            Console.WriteLine(string.Format(Inv, "| {0} | {1:0}% | {2} | {3:0}% | {4:0}% | {5:0.0} |", n++, Share(all) * 100f,
                string.Join(" | ", Enumerable.Range(0, hourBins).Select(b => (Share(all.Where(k => hour[k] == b)) * 100f).ToString("0", Inv) + "%")),
                byDay.Min() * 100f, byDay.Max() * 100f, level.Sum() / (moments * pts.Count)));
        }
        Console.WriteLine();
    }

    public static Func<Vector2, Vector2, float> PlanCost(Study st, Model m, int boat, float typical)
    {
        var mg = st.madeGood[boat];
        return (at, dir) =>
        {
            float through = typical;
            if (m.belts)
            {
                var w = st.belts.Wind(at);
                through = mg(WeatherCells.Strength(w.magnitude), PassageStudy.OffTheWind(dir, w));
            }
            if (m.currents) through += Vector2.Dot(st.currents.At(at), dir);
            return 1f / Mathf.Max(0.05f, through);
        };
    }

    public static List<Vector2> WayFor(Study st, Leg l, Model m, int boat, float typical)
    {
        if (!m.planned) return l.shortest;
        lock (l.planned)
            if (l.planned.TryGetValue((m, boat), out var w)) return w;
        var way = st.sea.Way(l.from, l.to, PlanCost(st, m, boat, typical));
        if (way.Count < 2) way = l.shortest;
        lock (l.planned) l.planned[(m, boat)] = way;
        return way;
    }

    public sealed class Row
    {
        public int leg, boat;
        public Model model;
        public double departHours;
        public int gameHour;
        public PassageStudy.Sailed sailed;
    }

    public static List<Row> SailAll(Study st, Model[] models, Dictionary<(int leg, int boat), float> typical)
    {
        var jobs = new List<Row>();
        for (int li = 0; li < st.legs.Count; li++)
            for (int b = 0; b < Boats.Length; b++)
                foreach (var m in models)
                    foreach (var d in DepartWorldHours)
                        for (int h = 0; h < 24; h += GameHoursApart) jobs.Add(new Row { leg = li, boat = b, model = m, departHours = d, gameHour = h });
        foreach (var g in jobs.GroupBy(j => (j.leg, j.boat, j.model)).ToList())
            WayFor(st, st.legs[g.Key.leg], g.Key.model, g.Key.boat, typical[(g.Key.leg, g.Key.boat)]);
        Parallel.ForEach(jobs, j =>
        {
            var l = st.legs[j.leg];
            var way = WayFor(st, l, j.model, j.boat, typical[(j.leg, j.boat)]);
            double depart = j.departHours * 3600.0 + j.gameHour / 24.0 * st.pace.DaySeconds;
            j.sailed = st.sea.Sail(way, st.madeGood[j.boat], st.WindOf(j.model), st.CurrentOf(j.model), depart);
        });
        return jobs;
    }

    public static Dictionary<(int, int), float> Typical(Study st)
    {
        var t = new Dictionary<(int, int), float>();
        var rows = new List<(int l, int b, PassageStudy.Sailed s)>();
        Parallel.For(0, st.legs.Count * Boats.Length, k =>
        {
            int l = k / Boats.Length, b = k % Boats.Length;
            var s = st.sea.Sail(st.legs[l].shortest, st.madeGood[b], st.WindOf(Today), null, 0.0);
            lock (rows) rows.Add((l, b, s));
        });
        foreach (var r in rows) t[(r.l, r.b)] = (float)(PassageStudy.LengthOf(st.legs[r.l].shortest) / r.s.worldSeconds);
        return t;
    }

    static string HourOf(int gameHour) => $"{(gameHour + (int)PaceSettings.NewWorldHour) % 24:00}:00";

    public static void PrintPassages(Study st, List<Row> rows, Model[] models)
    {
        Console.WriteLine("## The passages, hurried real minutes, best and worst of the departures");
        Console.WriteLine();
        Console.WriteLine($"Each leaves at {DepartWorldHours.Length} world hours ({string.Join(", ", DepartWorldHours.Select(d => d.ToString("0", Inv)))} after a new world's 7:00) and at every {GameHoursApart}rd game hour of that game day: {DepartWorldHours.Length * 24 / GameHoursApart} departures. Hurried: C70's rules (8 times on open sea, 4 near land, stopped by land ahead, {PassageStudy.StopCosts:0} s a stop); plain: the world's time. Headwind: the share of the world's time with the wind within {PassageStudy.Headwind:0} degrees of the heading. The game hour's column: the mean over the world hours, of the best and the worst game hour to leave at.");
        Console.WriteLine();
        Console.WriteLine("| # | boat | wind and sea | way km | hurried min, best | worst | median | plain world h, median | headwind, median | best game hour (mean min) | worst game hour (mean min) | carried km, median | from 7:00 of a new world, min | arrived |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (var g in rows.GroupBy(r => (r.leg, r.boat)).OrderBy(g => g.Key.leg).ThenBy(g => g.Key.boat))
            foreach (var m in models)
            {
                var rs = g.Where(r => r.model == m).ToList();
                var hurried = rs.Select(r => r.sailed.hurriedMinutes).OrderBy(x => x).ToList();
                float Median(IEnumerable<float> xs)
                {
                    var o = xs.OrderBy(x => x).ToList();
                    return o.Count == 0 ? 0f : o[o.Count / 2];
                }
                var byHour = rs.GroupBy(r => r.gameHour).Select(h => (hour: h.Key, mean: h.Average(r => r.sailed.hurriedMinutes))).OrderBy(h => h.mean).ToList();
                var way = WayFor(st, st.legs[g.Key.leg], m, g.Key.boat, 0f);
                Console.WriteLine(string.Format(Inv, "| {0} | {1} | {2} | {3:0.0} | {4:0} | {5:0} | {6:0} | {7:0.0} | {8:0}% | {9} ({10:0}) | {11} ({12:0}) | {13:0.0} | {16:0} | {14} of {15} |",
                    g.Key.leg + 1, Boats[g.Key.boat].name, m.name, PassageStudy.LengthOf(way) / 1000f, hurried.First(), hurried.Last(), Median(hurried),
                    Median(rs.Select(r => (float)(r.sailed.worldSeconds / 3600.0))), Median(rs.Select(r => r.sailed.HeadwindShare)) * 100f,
                    HourOf(byHour.First().hour), byHour.First().mean, HourOf(byHour.Last().hour), byHour.Last().mean,
                    Median(rs.Select(r => r.sailed.carriedKm)), rs.Count(r => r.sailed.arrived), rs.Count, rs.First(r => r.departHours == 0 && r.gameHour == 0).sailed.hurriedMinutes));
            }
        Console.WriteLine();
    }

    public static void Chart(Study st, string path, bool currents) => Chart(st, path, currents, st.sea.lo, st.sea.lo + new Vector2(st.sea.nx, st.sea.nz) * PassageStudy.Cell, PassageStudy.Cell * 2f);

    public static void Chart(Study st, string path, bool currents, Vector2 lo, Vector2 hi, float mpp)
    {
        var sea = st.sea;
        int w = (int)((hi.x - lo.x) / mpp), h = (int)((hi.y - lo.y) / mpp);
        var pic = new Picture(w, h);
        (int, int) Px(Vector2 p) => ((int)((p.x - lo.x) / mpp), h - 1 - (int)((p.y - lo.y) / mpp));
        Parallel.For(0, h, y =>
        {
            for (int x = 0; x < w; x++)
            {
                var p = lo + new Vector2((x + 0.5f) * mpp, (h - 1 - y + 0.5f) * mpp);
                float g = sea.GroundAt(p);
                if (g > 0f)
                {
                    pic.Set(x, y, 0.45f + 0.002f * Mathf.Min(g, 100f), 0.55f, 0.3f);
                    continue;
                }
                if (g > PassageStudy.Shoaler)
                {
                    pic.Set(x, y, 0.85f, 0.8f, 0.6f);
                    continue;
                }
                float r, gr, b;
                if (!currents)
                {
                    bool trade = st.belts.Trade(p);
                    float slack = st.belts.SlackShare(p);
                    (r, gr, b) = trade ? (0.2f, 0.35f, 0.6f) : (0.15f, 0.45f, 0.45f);
                    r = Mathf.Lerp(r, 0.55f, slack);
                    gr = Mathf.Lerp(gr, 0.55f, slack);
                    b = Mathf.Lerp(b, 0.6f, slack);
                    float land = sea.LandNear(p);
                    float reach = st.pace[LandAndSeaBreeze.BreezeKm] * 1000f;
                    if (land < reach)
                    {
                        float k = 0.25f * (1f - land / reach);
                        r += k;
                        gr += k * 0.6f;
                    }
                    float today = st.before[LandAndSeaBreeze.BreezeKm] * 1000f;
                    if (Mathf.Abs(land - today) < mpp * 0.6f || Mathf.Abs(land - reach) < mpp * 0.6f) (r, gr, b) = (0.95f, 0.75f, 0.3f);
                }
                else
                {
                    var c = st.currents.At(p);
                    float v = Mathf.Clamp01(c.magnitude / 1.5f);
                    (r, gr, b) = (0.1f, 0.2f + 0.45f * v, 0.45f + 0.35f * v);
                    float edge = Mathf.Abs(st.currents.StreamShare(p) - 0.5f);
                    if (edge < 0.08f) (r, gr, b) = (0.95f, 0.95f, 0.95f);
                }
                pic.Set(x, y, r, gr, b);
            }
        });
        float lattice = mpp * 15f;
        for (float ax = lo.x + lattice * 0.5f; ax < hi.x; ax += lattice)
            for (float az = lo.y + lattice * 0.5f; az < hi.y; az += lattice)
            {
                var p = new Vector2(ax, az);
                if (sea.GroundAt(p) > PassageStudy.Shoaler) continue;
                var v = currents ? st.currents.At(p) : st.belts.Wind(p);
                float len = currents ? Mathf.Clamp01(v.magnitude / 1.5f) * lattice * 0.8f : lattice * 0.6f;
                if (currents && v.magnitude < 0.15f) continue;
                Arrow(pic, Px(p), Px(p + v.normalized * len), currents ? (0.7f, 1f, 1f) : (1f, 1f, 1f));
            }
        foreach (var l in st.legs)
        {
            Path(pic, l.shortest, Px, (0.9f, 0.15f, 0.15f));
            var plannedWay = l.planned.Where(kv => kv.Key.Item2 == 0 && (currents ? kv.Key.Item1 == Currents : kv.Key.Item1 == Belts)).Select(kv => kv.Value).FirstOrDefault();
            if (plannedWay != null) Path(pic, plannedWay, Px, (1f, 0.9f, 0.1f));
        }
        var (sx, sy) = Px(PassageStudy.Start(st.seed));
        pic.Dot(sx, sy, 6, 0.1f, 0.9f, 0.2f);
        int n = 1;
        foreach (var l in st.legs)
        {
            var (cx, cy) = Px(l.to);
            pic.Dot(cx, cy, 6, 0.9f, 0.1f, 0.6f);
            pic.Number(cx + 9, cy - 8, n++, 4);
        }
        pic.Save(path);
        Console.WriteLine($"wrote {path} ({w} by {h} px, {mpp:0} m a pixel, north up)");
    }

    static void Path(Picture pic, List<Vector2> way, Func<Vector2, (int, int)> px, (float r, float g, float b) c)
    {
        for (int i = 1; i < way.Count; i++) Line(pic, px(way[i - 1]), px(way[i]), c, 1);
    }

    static void Arrow(Picture pic, (int x, int y) a, (int x, int y) b, (float r, float g, float b) c)
    {
        Line(pic, a, b, c, 0);
        var d = new Vector2(b.x - a.x, b.y - a.y);
        if (d.magnitude < 2f) return;
        d = d.normalized * 5f;
        var side = new Vector2(-d.y, d.x) * 0.6f;
        Line(pic, b, ((int)(b.x - d.x + side.x), (int)(b.y - d.y + side.y)), c, 0);
        Line(pic, b, ((int)(b.x - d.x - side.x), (int)(b.y - d.y - side.y)), c, 0);
    }

    static void Line(Picture pic, (int x, int y) a, (int x, int y) b, (float r, float g, float b) c, int width)
    {
        int n = Math.Max(1, Math.Max(Math.Abs(b.x - a.x), Math.Abs(b.y - a.y)));
        for (int k = 0; k <= n; k++)
        {
            int x = a.x + (b.x - a.x) * k / n, y = a.y + (b.y - a.y) * k / n;
            for (int dx = -width; dx <= width; dx++)
                for (int dy = -width; dy <= width; dy++) pic.Set(x + dx, y + dy, c.r, c.g, c.b);
        }
    }

    public static int Run(string[] args)
    {
        bool currents = args[0] == "currents";
        int seed = args.Length > 1 ? int.Parse(args[1], Inv) : 1;
        string folder = args.Length > 2 && args[2] != "--speeds" ? args[2] : currents ? "docs/design/studies/W15" : "docs/design/studies/W14";
        int given = Array.IndexOf(args, "--speeds");
        string speeds = given >= 0 && given + 1 < args.Length ? args[given + 1] : "docs/design/studies/W14/speeds-seed1.txt";
        var st = Make(seed, speeds);
        PrintWorld(st);
        var models = currents ? new[] { Today, Currents, Both } : new[] { Today, Belts };
        PrintHeadwinds(st, Today);
        if (!currents) PrintHeadwinds(st, Belts);
        var typical = Typical(st);
        var rows = SailAll(st, models, typical);
        PrintPassages(st, rows, models);
        string kind = currents ? "currents" : "belts";
        Chart(st, System.IO.Path.Combine(folder, $"{kind}-seed{seed}.png"), currents);
        var first = st.legs[0];
        var start = PassageStudy.Start(seed);
        var m = new Vector2(4000f, 4000f);
        Chart(st, System.IO.Path.Combine(folder, $"{kind}-seed{seed}-rik.png"), currents, Vector2.Min(start, first.to) - m, Vector2.Max(start, first.to) + m, 50f);
        return 0;
    }
}
