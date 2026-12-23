// The chart tool (H10, H12): `chart <seed> <voyage> [folder] [made|squares]` sails a scripted voyage on a world and draws the crew's chart as it stands: at the start on the wreck cay, after the first crossing to the village (landed at the dock, walked up to the village, where a person names the three islands nearest), after ten islands landed on and climbed, and with the whole chart unlocked; it prints each sheet's span, its step and redraws, the knotted cord's reading in days, the least island size, the names written, the saved chart's size, what keeping the chart costs while sailing and the deeds the chart tells home's asks (ChartDeeds). `chart <seed> fleet` instead sails three boats for an hour and four for an evening and draws each one's own line (#1665), the canoe's navigator holding the chart.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

public static class ChartTool
{
    public const float SailStep = 25f, LookEveryMetres = 100f, WalkStep = 20f, Standing = 1.7f, FarthestHop = 20000f;
    public const int Islands = 10, NamedAtTheVillage = 3;

    public sealed class Voyage
    {
        public int seed;
        public Chart chart;
        public List<ChartPlace> places = new();
        public readonly HashSet<long> landed = new();
        public Vector2 at;
        public float seeMetres = Air.ClearReach * Mathf.Log(1f / Horizon.Noticed);
        public long looks, marks;
        public double lookMs, markMs;
        public int hops;
        public ChartDeeds deeds;
        public readonly SortedDictionary<int, int> sighted = new(), shore = new(), reached = new();
    }

    public static int Main(int seed, string voyage, string folder, bool made)
    {
        if (made) MadeIslands.Use();
        else MadeIslands.Stop();
        Directory.CreateDirectory(folder);
        if (voyage == "fleet") return Fleet(seed, folder);
        var v = Begin(seed, made);
        var stages = voyage == "all" ? new[] { "start", "crossing", "ten", "whole" } : new[] { voyage };
        var wanted = new HashSet<string>(stages);
        Console.WriteLine($"# The chart on seed {seed} ({(made ? "the island maker's world" : "today's squares")}); the world is {World.Around / 1000f:0} x {World.NorthSouth / 1000f:0} km; the yardstick (the home island's length) is {v.chart.Yardstick:0} m");
        Console.WriteLine("| stage | span across | step | redraws | span / world's width | cord | islands charted (glimpsed, aloft, landed, walked); named | sea cells | saved | cost while sailing |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|");
        Start(v);
        if (wanted.Contains("start")) Picture(v, "start", folder);
        if (wanted.Contains("crossing") || wanted.Contains("ten")) Crossing(v);
        if (wanted.Contains("crossing")) Picture(v, "crossing", folder);
        if (wanted.Contains("ten")) Ten(v);
        if (wanted.Contains("ten")) Picture(v, "ten", folder);
        if (wanted.Contains("whole"))
        {
            var whole = Chart.Whole(seed, v.chart.settings, v.places);
            var keep = v.chart;
            v.chart = whole;
            Picture(v, "whole", folder);
            v.chart = keep;
        }
        return 0;
    }

    public static Voyage Begin(int seed, bool made)
    {
        var v = new Voyage { seed = seed, chart = new Chart(seed) };
        v.deeds = new ChartDeeds(v.chart);
        var home = IslandPlan.Home(seed);
        v.places.Add(new ChartPlace { key = 1, x = Mathf.RoundToInt(home.village.x), y = Mathf.RoundToInt(home.village.y) });
        if (made)
        {
            var ws = WorldSites.Make(seed, IslandLayout.All(seed, Horizon.Avoid(seed)));
            foreach (var key in ws.cityKeys)
            {
                var c = ws.CentreOf(key);
                v.places.Add(new ChartPlace { key = 1000 + key, x = Mathf.RoundToInt(c.x), y = Mathf.RoundToInt(c.y), city = true });
            }
        }
        return v;
    }

    static int Fleet(int seed, string folder)
    {
        var home = IslandPlan.Home(seed);
        var pace = AskPace.Default;
        (string name, AskBoat kind, float leaves, float turns)[] boats = { ("Raft", AskBoat.Raft, 215f, 20f), ("Village canoe", AskBoat.Canoe, 265f, -45f), ("Ship", AskBoat.Ship, 235f, 40f), ("Own raft 1", AskBoat.Raft, 285f, 25f) };
        Console.WriteLine("| sail | boats | points | saved, the lines alone | saved in all | drawn |");
        Console.WriteLine("|---|---|---|---|---|---|");
        foreach (var (stage, hours, count) in new[] { ("hour", 1f, 3), ("evening", 4f, 4) })
        {
            var chart = new Chart(seed);
            chart.Visited(new ChartPlace { key = 1, x = Mathf.RoundToInt(home.village.x), y = Mathf.RoundToInt(home.village.y) });
            var at = new Vector2[count];
            for (int b = 0; b < count; b++) at[b] = home.DockHead;
            for (int t = 0; t < hours * 3600f; t++)
                for (int b = 0; b < count; b++)
                {
                    float way = (boats[b].leaves + boats[b].turns * Mathf.Sin(t / 700f)) * Mathf.Deg2Rad;
                    at[b] += new Vector2(Mathf.Sin(way), Mathf.Cos(way)) * pace.MetresASecond(boats[b].kind);
                    chart.Sailed(at[b], boats[b].name, boats[b].kind);
                    if (t % 60 == 0) chart.Look(at[b], chart.settings.deckEye, 60000f);
                }
            chart.span.Settle();
            string saved = ChartSaved.Write(chart);
            int lines = saved.Split('\n').Where(l => l.StartsWith("boat ")).Sum(l => l.Length);
            var picture = ChartDrawing.Draw(chart, "Village canoe");
            var file = Path.Combine(folder, $"tracks-{seed}-{stage}.png");
            var png = new Picture(picture.width, picture.height);
            Array.Copy(picture.rgb, png.rgb, picture.rgb.Length);
            png.Save(file);
            Console.WriteLine($"| {hours:0} h | {count} | {string.Join(", ", chart.tracks.Select(k => k.Points))} | {lines / 1024f:0.0} KB | {saved.Length / 1024f:0.0} KB | {file} |");
        }
        return 0;
    }

    static float Ground(Voyage v, Vector2 p)
    {
        var found = new List<IslandPlan>();
        IslandPlan.Near(v.seed, p, 0f, found);
        float h = -50f;
        foreach (var plan in found) h = Mathf.Max(h, plan.Height(p));
        return h;
    }

    static void Timed(Voyage v, Action a, bool look)
    {
        var watch = Stopwatch.StartNew();
        a();
        if (look)
        {
            v.lookMs += watch.Elapsed.TotalMilliseconds;
            v.looks++;
        }
        else
        {
            v.markMs += watch.Elapsed.TotalMilliseconds;
            v.marks++;
        }
    }

    public static void Start(Voyage v)
    {
        var wreck = IslandPlan.Wreck(v.seed);
        var home = IslandPlan.Home(v.seed);
        var toward = (home.centre - wreck.centre).normalized;
        var beach = wreck.centre;
        for (float d = 0f; d < wreck.half; d += 2f)
        {
            var p = wreck.centre + toward * d;
            if (wreck.Height(p) < 0.3f) break;
            beach = p;
        }
        for (int k = 0; k < 12; k++)
        {
            var way = new Vector2(Mathf.Sin(k * Mathf.PI / 6f), Mathf.Cos(k * Mathf.PI / 6f));
            for (float d = 0f; d < wreck.half; d += WalkStep)
            {
                var p = wreck.centre + way * d;
                float z = wreck.Height(p);
                if (z < 0.3f) break;
                v.chart.Walked(p, z);
            }
        }
        v.chart.Look(beach, wreck.Height(beach) + Standing, v.seeMetres);
        v.at = beach;
        v.chart.span.Settle();
    }

    public static void Crossing(Voyage v)
    {
        var home = IslandPlan.Home(v.seed);
        Sail(v, home.DockHead, false);
        Land(v, home.DockHead);
        v.chart.Visited(v.places[0]);
        Stroll(v, home, home.DockHead, home.village);
        var found = new List<IslandPlan>();
        IslandPlan.Near(v.seed, World.HomeCentre, FarthestHop, found);
        foreach (var p in found.Where(p => Chart.KeyOf(p.centre) != Chart.KeyOf(home.centre) && p.radius > 0f).OrderBy(p => World.Distance(p.centre, World.HomeCentre)).Take(NamedAtTheVillage))
            v.chart.NameLearned(p.centre, ChartNames.Of(v.seed, Chart.KeyOf(p.centre)));
        v.landed.Add(Chart.KeyOf(home.centre));
        v.landed.Add(Chart.KeyOf(IslandPlan.Wreck(v.seed).centre));
        v.chart.span.Settle();
    }

    static void Tell(Voyage v)
    {
        foreach (var d in v.deeds.Look(0.0))
        {
            var into = d.kind == DeedKind.Sighted ? v.sighted : d.kind == DeedKind.Charted ? v.shore : v.reached;
            into[d.where] = into.GetValueOrDefault(d.where) + d.count;
        }
    }

    static void Land(Voyage v, Vector2 at)
    {
        v.chart.Landed(at);
        v.deeds.Landed(at);
        Tell(v);
    }

    static string Deeds(Voyage v)
    {
        Tell(v);
        bool right = v.sighted.Count == v.chart.islands.Count && v.sighted.Values.All(n => n == 1) && v.shore.Values.All(n => n <= ChartDeeds.WholeShore)
            && v.chart.islands.Values.All(i => v.shore.GetValueOrDefault(v.deeds.PlaceOf(i.key)) == ChartDeeds.ShoreDrawn(i));
        var part = v.shore.Where(s => s.Value < ChartDeeds.WholeShore).Select(s => $"{s.Key} {s.Value}");
        return $"{v.sighted.Count} sighted, each once; the whole shore of {v.shore.Values.Count(n => n == ChartDeeds.WholeShore)}, part of {string.Join(", ", part.DefaultIfEmpty("none"))}; {v.reached.Values.Sum()} landings at {string.Join(", ", v.reached.Keys)}{(right ? "" : "; WRONG beside the chart")}";
    }

    static void Stroll(Voyage v, IslandPlan plan, Vector2 from, Vector2 to)
    {
        var off = to - from;
        float length = off.magnitude;
        for (float d = 0f; d <= length; d += WalkStep)
        {
            var p = from + off * (d / Mathf.Max(length, 1f));
            v.chart.Walked(p, plan.Height(p));
        }
        v.chart.Look(to, plan.Height(to) + Standing, v.seeMetres);
        v.at = to;
    }

    static bool Sail(Voyage v, Vector2 to, bool stopAtLand)
    {
        var from = v.at;
        var off = World.Offset(from, to);
        float length = off.magnitude, sinceLook = LookEveryMetres;
        var way = off / Mathf.Max(length, 1f);
        bool leftLand = !stopAtLand;
        for (float d = SailStep; d <= length; d += SailStep)
        {
            var p = from + way * d;
            float z = Ground(v, p);
            if (stopAtLand)
            {
                if (z < -0.5f) leftLand = true;
                else if (leftLand && z > 0f)
                {
                    v.at = p;
                    return true;
                }
            }
            Timed(v, () => v.chart.Sailed(p), false);
            sinceLook += SailStep;
            if (sinceLook >= LookEveryMetres)
            {
                sinceLook = 0f;
                Timed(v, () => v.chart.Look(p, v.chart.settings.deckEye, v.seeMetres), true);
            }
            v.at = p;
            v.chart.Advance(SailStep / 2f);
            Tell(v);
        }
        v.at = to;
        return false;
    }

    static void Climb(Voyage v, IslandPlan plan)
    {
        var summit = plan.centre;
        float best = float.MinValue, grid = Mathf.Max(8f, plan.half / 40f);
        for (float y = -plan.half; y <= plan.half; y += grid)
            for (float x = -plan.half; x <= plan.half; x += grid)
            {
                var p = plan.centre + new Vector2(x, y);
                float z = plan.Height(p);
                if (z > best)
                {
                    best = z;
                    summit = p;
                }
            }
        var start = v.at;
        var off = summit - start;
        float length = off.magnitude;
        for (float d = 0f; d <= length; d += WalkStep)
        {
            var p = start + off * (d / Mathf.Max(length, 1f));
            v.chart.Walked(p, plan.Height(p));
        }
        v.chart.Walked(summit, best);
        v.chart.Look(summit, best + Standing, v.seeMetres);
        foreach (var place in v.places)
            if (World.Distance(new Vector2(place.x, place.y), plan.centre) < plan.half) v.chart.Visited(place);
        v.at = summit;
    }

    public static void Ten(Voyage v)
    {
        var found = new List<IslandPlan>();
        for (int hop = 0; hop < 40 && v.hops < Islands; hop++)
        {
            IslandPlan.Near(v.seed, v.at, FarthestHop, found);
            var next = found.Where(p => !v.landed.Contains(Chart.KeyOf(p.centre)) && (p.radius > 0f || p.reefAt > 0f))
                .OrderBy(p => World.Distance(p.centre, v.at)).FirstOrDefault();
            if (next == null) break;
            var target = next.centre;
            if (!Sail(v, target, true))
            {
                v.landed.Add(Chart.KeyOf(next.centre));
                continue;
            }
            IslandPlan.Near(v.seed, v.at, 1f, found);
            var under = found.OrderByDescending(p => p.Height(v.at)).First();
            Land(v, v.at);
            v.landed.Add(Chart.KeyOf(under.centre));
            v.landed.Add(Chart.KeyOf(next.centre));
            Climb(v, under);
            v.hops++;
        }
        v.chart.span.Settle();
    }

    static void Picture(Voyage v, string stage, string folder)
    {
        var c = v.chart;
        var watch = Stopwatch.StartNew();
        var picture = ChartDrawing.Draw(c);
        var file = Path.Combine(folder, $"chart-{v.seed}-{stage}.png");
        var png = new Picture(picture.width, picture.height);
        Array.Copy(picture.rgb, png.rgb, picture.rgb.Length);
        png.Save(file);
        int[] counts = new int[5];
        foreach (var i in c.islands.Values) counts[(int)i.Best]++;
        string saved = ChartSaved.Write(c);
        string cost = v.looks > 0 ? $"a look {v.lookMs / v.looks:0.000} ms, a mark {v.markMs / v.marks:0.000} ms: {(v.lookMs / v.looks + v.markMs / v.marks) / c.settings.lookEverySeconds:0.000} ms a second at one of each a second" : "";
        string cord = $"{picture.cordKnots} days' sail ({picture.cordMetres / 1000f:0.0} km), a knot each {picture.knotMetres / 1000f:0.00} km, {picture.knotMetres / picture.metresAPixel:0} px";
        int named = c.islands.Values.Count(i => i.named);
        Console.WriteLine($"| {stage} | {picture.spanWidth / 1000f:0.00} km | {(c.span.joined ? "joined" : c.span.step.ToString())} | {c.span.redraws} | {picture.spanWidth / World.Around:0.000} | {cord} | {counts[1]}, {counts[2]}, {counts[3]}, {counts[4]}; {named} named | {c.sea.Count} | {saved.Length / 1024f:0.0} KB | {cost} |");
        if (!c.whole) Console.WriteLine($"  the deeds so far: {Deeds(v)}");
        c.Known(out var box);
        Console.WriteLine($"  known: {(box.xMax - box.xMin) / 1000f:0.0} x {(box.yMax - box.yMin) / 1000f:0.0} km; the span {picture.spanWidth / 1000f:0.0} x {picture.spanWidth / c.settings.aspect / 1000f:0.0} km");
        Console.WriteLine($"  the sheet {picture.width} x {picture.height} px, {picture.metresAPixel:0.0} m a pixel; the least island {picture.leastIslandPixels:0.0} px ({picture.leastIslandPixels * picture.metresAPixel:0} m)");
        Console.WriteLine($"  wrote {file} in {watch.Elapsed.TotalSeconds:0.0} s");
    }
}
