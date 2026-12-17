using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1323: would open-sea shoals gathered along the streams' edges (the foam line) and in the eddies off islands' down-current points and channels' outflows, thin elsewhere, the same count in all, make the foam line a place to fish; seed 1, a 20 by 20 km sea round a stream near home, its shoals today and with the rule (Gathering), charted and counted along straight 20 km runs.
public static class Program
{
    const int Seed = 1;
    const float Side = 20000f, Mpp = 20f, Run = 20000f, Probe = 25f;
    static readonly string[] OpenFish = { "flying fish", "skipjack", "tuna" };
    static readonly float[] Reaches = { 100f, 250f, 500f };

    sealed class Found
    {
        public Vector2 at;
        public bool open;
        public string kind;
    }

    sealed class Line
    {
        public string name;
        public Vector2 a, b;
        public (float r, float g, float b) colour;
    }

    static WindBelts belts;
    static Gathering gathering;
    static Vector2 lo;
    static int bandK;

    static float Middle(float x) => belts.offset + belts.Edge(x) + (bandK + 0.5f) * belts.width;

    static List<Found> Shoals(Func<Vector2, float> gather)
    {
        int cells = (int)(Side / FishingGrounds.Cell);
        int i0 = Mathf.FloorToInt(lo.x / FishingGrounds.Cell), j0 = Mathf.FloorToInt(lo.y / FishingGrounds.Cell);
        var rows = new List<Found>[cells];
        Parallel.For(0, cells, () => new FishingGrounds(Seed, new PlanWater(Seed, Biomes.Find("palms").fish, OpenFish), gather), (j, _, g) =>
        {
            var row = new List<Found>();
            for (int i = 0; i < cells; i++)
            {
                var s = g.In(i0 + i, j0 + j);
                if (s == null) continue;
                var middle = new Vector2((i0 + i + 0.5f) * FishingGrounds.Cell, (j0 + j + 0.5f) * FishingGrounds.Cell);
                row.Add(new Found { at = s.at, open = gathering.Open(middle), kind = s.kind.name });
            }
            rows[j] = row;
            return g;
        }, _ => { });
        return rows.SelectMany(r => r).ToList();
    }

    static float[] Covered(Func<Vector2, float> gather)
    {
        int n = (int)(Side / Probe);
        var held = new long[4];
        var all = new long[4];
        Parallel.For(0, n, () => (new FishingGrounds(Seed, new PlanWater(Seed, Biomes.Find("palms").fish, OpenFish), gather), new List<LineShoal>()), (j, _, local) =>
        {
            var (g, near) = local;
            var h = new long[4];
            var a = new long[4];
            for (int i = 0; i < n; i++)
            {
                var p = lo + new Vector2((i + 0.5f) * Probe, (j + 0.5f) * Probe);
                if (!gathering.Open(p)) continue;
                float e = gathering.EdgeShare(p), l = gathering.LeeShare(p);
                int place = e >= 0.3f ? 0 : l >= 0.3f ? 1 : e < 0.05f && l < 0.05f ? 2 : -1;
                g.Near(p, 0f, near);
                bool inside = near.Any(s => s.Holds(p));
                if (place >= 0) { a[place]++; if (inside) h[place]++; }
                a[3]++;
                if (inside) h[3]++;
            }
            lock (held) for (int k = 0; k < 4; k++) { held[k] += h[k]; all[k] += a[k]; }
            return local;
        }, _ => { });
        return Enumerable.Range(0, 4).Select(k => all[k] > 0 ? (float)held[k] / all[k] : 0f).ToArray();
    }

    static float ToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        var d = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude);
        return (p - (a + d * t)).magnitude;
    }

    static Line Straight(string name, float y0, float y1, (float, float, float) colour)
    {
        var a = new Vector2(lo.x, y0);
        var b = new Vector2(lo.x + Side, y1);
        b = a + (b - a).normalized * Run;
        return new Line { name = name, a = a, b = b, colour = colour };
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(folder);
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var outText = new StringBuilder();
        void Say(string s)
        {
            Console.WriteLine(s);
            outText.AppendLine(s);
        }

        var home = IslandPlan.Home(Seed);
        belts = new WindBelts(Seed, PaceSettings.Default);
        bandK = Mathf.RoundToInt(belts.Across(home.centre) - 0.5f);
        float xc = home.centre.x;
        lo = new Vector2(xc - Side * 0.5f, Middle(xc) - 6000f);
        var middleOfSea = lo + new Vector2(Side, Side) * 0.5f;
        var islands = new List<IslandPlan>();
        IslandPlan.Near(Seed, middleOfSea, Side, islands);
        islands = islands.ToList();
        var currents = new SeaCurrents(belts, islands.Select(p => (p.centre, p.half)));
        gathering = new Gathering(currents, islands);

        int inSea = islands.Count(p => p.centre.x > lo.x && p.centre.x < lo.x + Side && p.centre.y > lo.y && p.centre.y < lo.y + Side);
        Say($"# Experiment #1323: the open sea's shoals, today and gathered");
        Say("");
        Say($"Seed {Seed}; the sea from ({lo.x:0}, {lo.y:0}) {Side / 1000f:0} km square, north up; home's middle at ({home.centre.x:0}, {home.centre.y:0}).");
        Say($"Belts {belts.width:0} m wide; the stream's middle {Middle(xc) - lo.y:0} m up the sea at its middle, {(belts.Trade(new Vector2(xc, Middle(xc))) ? "west (a trade belt)" : "east (a return belt)")}; its foam lines 2,000 m either side.");
        Say($"Islands in the sea: {inSea} ({islands.Count} within {Side / 1000f:0} km of its middle); channels: {currents.channels.Count}; eddies: {gathering.patches.Count(p => !p.channel)} off islands' down-current points, {gathering.patches.Count(p => p.channel)} off channels' outflows.");
        Say("");

        var today = Shoals(null);
        int openToday = today.Count(f => f.open);
        Say($"Today: {today.Count} shoals in the sea, {openToday} in open sea (past {PlanWater.IslandWaters:0} m from an island), {today.Count - openToday} in islands' waters.");

        float Lo = 0.01f, Hi = 20f;
        List<Found> gathered = null;
        int openGathered = -1;
        for (int it = 0; it < 30; it++)
        {
            gathering.scale = 0.5f * (Lo + Hi);
            gathered = Shoals(gathering.At);
            openGathered = gathered.Count(f => f.open);
            if (openGathered == openToday) break;
            if (openGathered < openToday) Lo = gathering.scale; else Hi = gathering.scale;
        }
        Say($"Gathered: the rule's multiplier on each open-sea kind's share is {gathering.scale:0.###} x (floor {gathering.floor} + edge band {gathering.edge} + eddy {gathering.lee}), so {gathering.scale * gathering.floor:0.##} in thin water, up to {gathering.scale * (gathering.floor + gathering.edge):0.##} on a foam line; {gathered.Count} shoals, {openGathered} in open sea (today {openToday}).");
        Say("");

        var kinds = OpenFish.Select(k => $"{k} {today.Count(f => f.open && f.kind == k)} -> {gathered.Count(f => f.open && f.kind == k)}");
        Say($"Open-sea shoals by kind, today -> gathered: {string.Join(", ", kinds)}.");
        Say("");

        int openCells = 0, thinCells = 0, edgeCells = 0, leeCells = 0;
        int cellsN = (int)(Side / FishingGrounds.Cell);
        for (int j = 0; j < cellsN; j++)
            for (int i = 0; i < cellsN; i++)
            {
                var p = lo + new Vector2((i + 0.5f) * FishingGrounds.Cell, (j + 0.5f) * FishingGrounds.Cell);
                if (!gathering.Open(p)) continue;
                openCells++;
                float e = gathering.EdgeShare(p), l = gathering.LeeShare(p);
                if (e >= 0.3f) edgeCells++;
                else if (l >= 0.3f) leeCells++;
                else if (e < 0.05f && l < 0.05f) thinCells++;
            }
        float km2 = FishingGrounds.Cell * FishingGrounds.Cell / 1e6f;
        string Density(List<Found> list, Func<Vector2, bool> where, int cells) => $"{list.Count(f => f.open && where(f.at)) / (cells * km2):0.0}";
        bool OnEdge(Vector2 p) => gathering.EdgeShare(p) >= 0.3f;
        bool InLee(Vector2 p) => !OnEdge(p) && gathering.LeeShare(p) >= 0.3f;
        bool Thin(Vector2 p) => gathering.EdgeShare(p) < 0.05f && gathering.LeeShare(p) < 0.05f;
        Say("| open sea | area km2 | shoals a km2 today | gathered |");
        Say("|---|---|---|---|");
        Say($"| within about 470 m of a foam line (edge share 0.3 or more) | {edgeCells * km2:0.0} | {Density(today, OnEdge, edgeCells)} | {Density(gathered, OnEdge, edgeCells)} |");
        Say($"| an eddy off a point or an outflow (0.3 or more) | {leeCells * km2:0.0} | {Density(today, InLee, leeCells)} | {Density(gathered, InLee, leeCells)} |");
        Say($"| thin water (both under 0.05) | {thinCells * km2:0.0} | {Density(today, Thin, thinCells)} | {Density(gathered, Thin, thinCells)} |");
        Say($"| all open sea | {openCells * km2:0.0} | {Density(today, _ => true, openCells)} | {Density(gathered, _ => true, openCells)} |");
        Say("");

        float up = Middle(lo.x) + 2000f, upEnd = Middle(lo.x + Side) + 2000f;
        float down = Middle(lo.x) - 2000f, downEnd = Middle(lo.x + Side) - 2000f;
        var lines = new List<Line>
        {
            Straight("1 along the north foam line", up, upEnd, (0.95f, 0.15f, 0.15f)),
            Straight("2 along the south foam line", down, downEnd, (0.95f, 0.45f, 0.1f)),
            Straight("3 open water, 7 km north of the stream", Middle(lo.x) + 7000f, Middle(lo.x + Side) + 7000f, (0.85f, 0.2f, 0.85f)),
            Straight("4 open water, 5 km north of the stream", Middle(lo.x) + 5000f, Middle(lo.x + Side) + 5000f, (0.6f, 0.3f, 0.9f)),
            Straight("5 open water, 9 km north of the stream", Middle(lo.x) + 9000f, Middle(lo.x + Side) + 9000f, (0.5f, 0.4f, 0.9f)),
            Straight("6 open water, 5 km south of the stream", Middle(lo.x) - 5000f, Middle(lo.x + Side) - 5000f, (0.4f, 0.5f, 0.9f)),
            new Line { name = "7 across the belts, south to north through the sea's middle", a = new Vector2(xc, lo.y), b = new Vector2(xc, lo.y + Run), colour = (0.95f, 0.95f, 0.3f) },
        };
        foreach (var l in lines)
        {
            float most = 0f, onLand = 0f;
            for (int k = 0; k <= 200; k++)
            {
                var p = Vector2.Lerp(l.a, l.b, k / 200f);
                if (l.name.Contains("foam")) most = Mathf.Max(most, gathering.FromFoam(p));
                if (!gathering.Open(p)) onLand += 1f;
            }
            Say($"Run {l.name}: from ({l.a.x:0}, {l.a.y:0}) to ({l.b.x:0}, {l.b.y:0}){(l.name.Contains("foam") ? $", at most {most:0} m off the foam line" : "")}; {onLand / 2.01f:0}% of it within an island's waters.");
        }
        Say("");
        Say("Shoals within reach of each run (all shoals / open-sea shoals), today and gathered:");
        Say("");
        Say("| run | " + string.Join(" | ", Reaches.Select(r => $"{r:0} m today | {r:0} m gathered")) + " |");
        Say("|---|" + string.Join("", Reaches.Select(_ => "---|---|")));
        var counts = new Dictionary<(string, float, bool), int>();
        foreach (var l in lines)
        {
            var cells = new List<string>();
            foreach (var r in Reaches)
            {
                foreach (var (set, name) in new[] { (today, false), (gathered, true) })
                {
                    int all = set.Count(f => ToSegment(f.at, l.a, l.b) <= r), open = set.Count(f => f.open && ToSegment(f.at, l.a, l.b) <= r);
                    counts[(l.name, r, name)] = open;
                    cells.Add($"{all} / {open}");
                }
            }
            Say($"| {l.name} | {string.Join(" | ", cells)} |");
        }
        Say("");
        foreach (var r in Reaches)
        {
            float foam = 0.5f * (counts[(lines[0].name, r, true)] + counts[(lines[1].name, r, true)]);
            float open = lines.Skip(2).Take(4).Average(l => (float)counts[(l.name, r, true)]);
            float foamToday = 0.5f * (counts[(lines[0].name, r, false)] + counts[(lines[1].name, r, false)]);
            float openToday2 = lines.Skip(2).Take(4).Average(l => (float)counts[(l.name, r, false)]);
            Say($"Within {r:0} m, open-sea shoals: along a foam line {foamToday:0.#} today, {foam:0.#} gathered; an open run {openToday2:0.#} today, {open:0.#} gathered; foam over open {(openToday2 > 0 ? foamToday / openToday2 : 0):0.0}x today, {(open > 0 ? foam / open : float.PositiveInfinity):0.0}x gathered.");
        }
        Say("");

        Say($"A line dropped at a spot of the open sea (every {Probe:0} m), the share of spots inside a shoal's reach (LineShoal.Holds):");
        Say("");
        Say("| open sea | today | gathered |");
        Say("|---|---|---|");
        var inToday = Covered(null);
        var inGathered = Covered(gathering.At);
        string[] places = { "within about 470 m of a foam line", "an eddy off a point or an outflow", "thin water", "all open sea" };
        for (int k = 0; k < 4; k++) Say($"| {places[k]} | {inToday[k]:0%} | {inGathered[k]:0%} |");
        Say("");

        float chosenFloor = gathering.floor, chosenScale = gathering.scale;
        Say("The floor tried (the rule's weight in thin water against 1 on a foam line), the same count of open-sea shoals each time:");
        Say("");
        Say("| floor | multiplier | thin water's shoals a km2 (today " + Density(today, Thin, thinCells) + ") | on a foam line's band | foam run over open run, open-sea shoals within 250 m |");
        Say("|---|---|---|---|---|");
        foreach (var f in new[] { 1f, 0.5f, 0.25f, 0.1f, 0.05f, 0f })
        {
            gathering.floor = f;
            float lo2 = 0.01f, hi2 = 60f;
            List<Found> set = null;
            for (int it = 0; it < 30; it++)
            {
                gathering.scale = 0.5f * (lo2 + hi2);
                set = Shoals(gathering.At);
                int n = set.Count(x => x.open);
                if (n == openToday) break;
                if (n < openToday) lo2 = gathering.scale; else hi2 = gathering.scale;
            }
            float foamRun = 0.5f * (lines.Take(2).Sum(l => set.Count(x => x.open && ToSegment(x.at, l.a, l.b) <= 250f)));
            float openRun = lines.Skip(2).Take(4).Average(l => (float)set.Count(x => x.open && ToSegment(x.at, l.a, l.b) <= 250f));
            Say($"| {f} | {gathering.scale:0.###} | {Density(set, Thin, thinCells)} | {Density(set, OnEdge, edgeCells)} | {foamRun:0} over {openRun:0}, {(openRun > 0 ? foamRun / openRun : float.PositiveInfinity):0.0}x |");
        }
        gathering.floor = chosenFloor;
        gathering.scale = chosenScale;
        Say("");

        Chart(Path.Combine(folder, "today.png"), today, lines);
        Chart(Path.Combine(folder, "gathered.png"), gathered, lines);
        File.WriteAllText(Path.Combine(folder, "numbers.md"), outText.ToString());
        Console.WriteLine($"wrote {Path.Combine(folder, "numbers.md")}");
    }

    static void Chart(string path, List<Found> shoals, List<Line> lines)
    {
        int w = (int)(Side / Mpp), h = w;
        var pic = new Picture(w, h);
        (int, int) Px(Vector2 p) => ((int)((p.x - lo.x) / Mpp), h - 1 - (int)((p.y - lo.y) / Mpp));
        var currents = gathering.currents;
        Parallel.For(0, h, () => new PlanWater(Seed, Biomes.Find("palms").fish, OpenFish), (y, _, water) =>
        {
            for (int x = 0; x < w; x++)
            {
                var p = lo + new Vector2((x + 0.5f) * Mpp, (h - 1 - y + 0.5f) * Mpp);
                float bed = water.Bed(p);
                if (bed > 0f) { pic.Set(x, y, 0.45f + 0.002f * Mathf.Min(bed, 100f), 0.55f, 0.3f); continue; }
                if (bed > -4f) { pic.Set(x, y, 0.85f, 0.8f, 0.6f); continue; }
                var c = currents.At(p);
                float v = Mathf.Clamp01(c.magnitude / 1.5f);
                float r = 0.1f, g = 0.2f + 0.45f * v, b = 0.45f + 0.35f * v;
                if (!gathering.Open(p)) { r += 0.06f; g += 0.06f; b += 0.04f; }
                if (Mathf.Abs(currents.StreamShare(p) - 0.5f) < 0.04f) (r, g, b) = (0.95f, 0.95f, 0.95f);
                pic.Set(x, y, r, g, b);
            }
            return water;
        }, _ => { });
        float lattice = 1000f;
        for (float ax = lo.x + lattice * 0.5f; ax < lo.x + Side; ax += lattice)
            for (float az = lo.y + lattice * 0.5f; az < lo.y + Side; az += lattice)
            {
                var p = new Vector2(ax, az);
                var v = currents.At(p);
                if (v.magnitude < 0.15f) continue;
                Segment(pic, Px(p), Px(p + v.normalized * Mathf.Clamp01(v.magnitude / 1.5f) * lattice * 0.8f), (0.7f, 1f, 1f), 1, 0);
                Segment(pic, Px(p), Px(p), (0.7f, 1f, 1f), 2, 0);
            }
        foreach (var s in shoals)
        {
            var (x, y) = Px(s.at);
            if (s.open) pic.Set(x, y, 1f, 0.85f, 0.15f);
            else pic.Set(x, y, 1f, 0.4f, 0.4f);
        }
        foreach (var l in lines) Segment(pic, Px(l.a), Px(l.b), l.colour, 1, 6);
        foreach (var l in lines)
        {
            var (nx, ny) = Px(l.a);
            pic.Number(Mathf.Clamp(nx + 8, 0, w - 16), Mathf.Clamp(ny - 18, 0, h - 16), l.name[0] - '0', 3);
        }
        pic.Save(path);
        Console.WriteLine($"wrote {path} ({w} by {h} px, {Mpp:0} m a pixel, north up)");
    }

    static void Segment(Picture pic, (int x, int y) a, (int x, int y) b, (float r, float g, float b) c, int width, int dash)
    {
        int n = Math.Max(Math.Abs(b.x - a.x), Math.Abs(b.y - a.y)) + 1;
        for (int k = 0; k <= n; k++)
        {
            if (dash > 0 && k / dash % 2 == 1) continue;
            int x = a.x + (b.x - a.x) * k / n, y = a.y + (b.y - a.y) * k / n;
            for (int dy = -width + 1; dy < width; dy++)
                for (int dx = -width + 1; dx < width; dx++) pic.Set(x + dx, y + dy, c.r, c.g, c.b);
        }
    }
}
