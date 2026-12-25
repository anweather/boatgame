using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

// Experiment #1323: would open-sea fishing grounds gathered along a stream's edge (its line of foam), off an island's down-current end and past a channel current's outflow, thin elsewhere and the same count in all, make a current's foam line a place to fish; seed 1, one 20 by 20 km sea, charted now and with the rule, and counted along 20 km runs.
public static class Program
{
    const int Seed = 1;
    const float Thin = 0.2f, EdgeBand = 250f, Reach = 100f, RunLength = 20000f, Step = 25f, Mpp = 20f, OpenAway = 5500f;
    static readonly string[] OpenFish = { "flying fish", "skipjack", "tuna" };
    static readonly Vector2 Lo = new(15000f, -9000f), Hi = new(35000f, 11000f);
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    sealed class Run
    {
        public string name, label;
        public Vector2 a, b;
    }

    static FishingGrounds now;
    static FishingGroundsTrial rule;
    static Gathering gathering;
    static PlanWater water;
    static int i0, i1, j0, j1;

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(folder);
        MadeIslands.Use();
        var belts = new WindBelts(Seed, PaceSettings.Default);
        var plans = new List<IslandPlan>();
        IslandPlan.Near(Seed, (Lo + Hi) * 0.5f, 20000f, plans);
        var isles = Islands = plans.Select(p => (p.centre, p.radius * Mathf.Sqrt(p.stretch), p.half)).ToList();
        var currents = new SeaCurrents(belts, isles.Select(p => (p.centre, p.Item2)));
        gathering = new Gathering(currents, isles, Thin, EdgeBand);
        water = new PlanWater(Seed, Biomes.Find("palms").fish, OpenFish);
        now = new FishingGrounds(Seed, new Built.Even(water));
        rule = new FishingGroundsTrial(Seed, new PlanWater(Seed, Biomes.Find("palms").fish, OpenFish), OpenFish, gathering.At);
        var same = new FishingGroundsTrial(Seed, new PlanWater(Seed, Biomes.Find("palms").fish, OpenFish), OpenFish, _ => 1f);
        i0 = Mathf.FloorToInt(Lo.x / FishingGrounds.Cell);
        i1 = Mathf.CeilToInt(Hi.x / FishingGrounds.Cell) - 1;
        j0 = Mathf.FloorToInt(Lo.y / FishingGrounds.Cell);
        j1 = Mathf.CeilToInt(Hi.y / FishingGrounds.Cell) - 1;

        Console.WriteLine($"# Experiment 1323, seed {Seed}");
        Console.WriteLine();
        Console.WriteLine(F("The sea from ({0:0}, {1:0}) to ({2:0}, {3:0}) m, {4} by {5} squares of {6:0} m. Belts {7:0} m wide; {8} islands of at least {9:0} m within 20 km; {10} channel currents; {11} islands in a stream shed a slack (down-current) patch.",
            Lo.x, Lo.y, Hi.x, Hi.y, i1 - i0 + 1, j1 - j0 + 1, FishingGrounds.Cell, belts.width, isles.Count(p => p.Item2 >= SeaCurrents.LeastRadius), SeaCurrents.LeastRadius, currents.channels.Count, gathering.Lees.Count));
        Console.WriteLine(F("Of the gathering places, {0} of {1} slack patches and {2} of {3} channel outflows lie in the open sea (past {4:0} m of an island's waters), where the rule acts.",
            gathering.Lees.Count(l => water.Fish(l.at).Count == OpenFish.Length), gathering.Lees.Count, gathering.Outflows.Count(o => water.Fish(o.at).Count == OpenFish.Length), gathering.Outflows.Count, PlanWater.IslandWaters));

        if (args.Length > 1 && args[1] == "built")
        {
            BuiltNow(folder, Runs(belts), belts, plans);
            return;
        }

        int mismatch = 0, sameCount = 0, nowOpen = 0, nowAll = 0, openSquares = 0;
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                var a = now.In(i, j);
                var b = same.In(i, j);
                if (a != null) nowAll++;
                if (b != null) sameCount++;
                if ((a == null) != (b == null) || (a != null && (a.kind != b.kind || a.at != b.at))) mismatch++;
                if (rule.IsOpen(i, j))
                {
                    openSquares++;
                    if (a != null) nowOpen++;
                }
            }
        Console.WriteLine(F("Check: the trial with no gathering against FishingGrounds: {0} and {1} fishing grounds, {2} squares differ.", nowAll, sameCount, mismatch));
        Console.WriteLine(F("Now: {0} fishing grounds in the sea, {1} of them in the open sea ({2} open-sea squares, {3:0.0}% held).", nowAll, nowOpen, openSquares, 100f * nowOpen / openSquares));

        int ruleOpen = Calibrate(rule, nowOpen);
        Console.WriteLine(F("With the rule: {0} open-sea fishing grounds (now {1}); the scale {2:0.000}, so a square far from every gathering place keeps {3:0.00} of its odds now, one on a foam line {4:0.00}.",
            ruleOpen, nowOpen, rule.scale, rule.scale * gathering.thin, rule.scale * (gathering.thin + 1f)));
        Console.WriteLine();
        Zones();
        var runs = Runs(belts);
        Count(runs);
        Tried(gathering, runs, nowOpen);
        Charts(folder, runs);
    }

    static void BuiltNow(string folder, List<Run> runs, WindBelts belts, List<IslandPlan> plans)
    {
        var built = new FishingGrounds(Seed, new PlanWater(Seed, Biomes.Find("palms").fish, OpenFish));
        int before = 0, after = 0, farBefore = 0, farAfter = 0, moved = 0;
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                var a = now.In(i, j);
                var b = built.In(i, j);
                if (!rule.IsOpen(i, j))
                {
                    if ((a == null) != (b == null) || (a != null && (a.kind != b.kind || a.at != b.at))) moved++;
                    continue;
                }
                bool far = gathering.Rich(Middle(i, j)) < 0.05f;
                if (a != null) { before++; if (far) farBefore++; }
                if (b != null) { after++; if (far) farAfter++; }
            }
        Console.WriteLine(F("## As built (#1619), the scale {0:0.000}", FishGathering.ScaleOf(belts.width)));
        Console.WriteLine(F("Fishing grounds in the open sea: {0} before, {1} now ({2:+0.00;-0.00}%); far from every gathering place {3} and {4} ({5:0.00}); squares changed in the islands' waters: {6}.", before, after, 100f * (after - before) / before, farBefore, farAfter, farAfter / (float)farBefore, moved));
        foreach (var r in runs)
            Console.WriteLine(F("run {0} {1}: fishing grounds {2} before, {3} now; schools {4} before, {5} now", r.label, r.name, Passed(r, now.In).all, Passed(r, built.In).all, Built.Along(Built.Before, Seed, r.a, r.b).Count, Built.Along(Shoal.Near, Seed, r.a, r.b).Count));
        Built.Look[] looks = { Built.Before, Shoal.Near };
        for (int k = 0; k < 2; k++)
        {
            var sea = Built.Sea(looks[k], Seed, Lo, Hi);
            int far = sea.Count(s => gathering.Rich(new Vector2(s.home.x, s.home.z)) < 0.05f), foam = sea.Count(s => gathering.FromFoam(new Vector2(s.home.x, s.home.z)) < 300f);
            Console.WriteLine(F("schools in the open sea {0}: {1}, {2} of them within 300 m of a foam line, {3} far from every gathering place; a look costs {4:0.0000} ms on run A, {5:0.0000} on run C", k == 0 ? "before" : "now", sea.Count, foam, far, Built.Cost(looks[k], Seed, runs[0].a, runs[0].b), Built.Cost(looks[k], Seed, runs[2].a, runs[2].b)));
            SchoolChart(Path.Combine(folder, k == 0 ? "schools-before.png" : "schools-now.png"), sea, k == 0 ? "SCHOOLS BEFORE: SEED 1  20 X 20 KM" : "SCHOOLS NOW: GATHERED ON THE FOAM LINES");
        }
    }

    static void SchoolChart(string path, List<Shoal> sea, string title)
    {
        int w = Mathf.RoundToInt((Hi.x - Lo.x) / Mpp), h = Mathf.RoundToInt((Hi.y - Lo.y) / Mpp);
        var png = new Png(w, h);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var p = new Vector2(Lo.x + (x + 0.5f) * Mpp, Hi.y - (y + 0.5f) * Mpp);
                bool land = false, waters = false;
                foreach (var isle in Islands)
                {
                    float d = (isle.centre - p).magnitude;
                    land |= d < isle.radius;
                    waters |= d < isle.half + PlanWater.IslandWaters;
                }
                float v = Mathf.Clamp01(gathering.currents.At(p).magnitude / 1.5f);
                if (land) png.Set(x, y, 90, 130, 70);
                else if (gathering.FromFoam(p) < Mpp * 0.5f) png.Set(x, y, 235, 240, 245);
                else png.Set(x, y, (byte)(waters ? 50 : 25), (byte)((waters ? 70 : 50) + 90 * v), (byte)((waters ? 110 : 100) + 70 * v));
            }
        foreach (var s in sea)
        {
            int px = Mathf.RoundToInt((s.home.x - Lo.x) / Mpp), py = Mathf.RoundToInt((Hi.y - s.home.z) / Mpp);
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++) png.Set(px + dx, py + dy, 255, 175, 30);
        }
        for (int y = 0; y < 24; y++)
            for (int x = 0; x < w; x++) png.Set(x, y, 15, 20, 30);
        Font.Write(png, 6, 5, title, 3, 255, 255, 255);
        png.Save(path);
    }

    static string F(string format, params object[] a) => string.Format(Inv, format, a);

    static int CountOpen(FishingGroundsTrial t)
    {
        int n = 0;
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
                if (t.IsOpen(i, j) && t.In(i, j) != null) n++;
        return n;
    }

    static int Calibrate(FishingGroundsTrial t, int target)
    {
        float lo = 0.5f, hi = 60f;
        for (int k = 0; k < 40; k++)
        {
            t.scale = (lo + hi) * 0.5f;
            if (CountOpen(t) < target) lo = t.scale; else hi = t.scale;
        }
        t.scale = lo;
        int below = CountOpen(t);
        t.scale = hi;
        int above = CountOpen(t);
        if (target - below < above - target)
        {
            t.scale = lo;
            return below;
        }
        return above;
    }

    static void Tried(Gathering main, List<Run> runs, int nowOpen)
    {
        Console.WriteLine("## The rule's two numbers tried");
        Console.WriteLine();
        Console.WriteLine("| floor (thin) | foam band, m | scale | far sea keeps | open-sea count | A foam line | C open water | A / C | E crossing |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|");
        foreach (var (thin, band) in new[] { (0.05f, 250f), (0.1f, 250f), (Thin, EdgeBand), (0.5f, 250f), (Thin, 150f), (Thin, 500f) })
        {
            var g = new Gathering(main.currents, Islands, thin, band);
            var t = new FishingGroundsTrial(Seed, new PlanWater(Seed, Biomes.Find("palms").fish, OpenFish), OpenFish, g.At);
            int n = Calibrate(t, nowOpen);
            var a = Passed(runs[0], t.In);
            var c = Passed(runs[2], t.In);
            var e = Passed(runs[4], t.In);
            Console.WriteLine(F("| {0:0.00}{1} | {2:0} | {3:0.00} | {4:0.00} | {5} | {6} | {7} | {8:0.0} | {9} |", thin, thin == Thin && band == EdgeBand ? " (the charts')" : "", band, t.scale, t.scale * thin, n, a.all, c.all, a.all / (float)c.all, e.all));
        }
        Console.WriteLine();
    }

    static List<(Vector2 centre, float radius, float half)> Islands;

    static Vector2 Middle(int i, int j) => new((i + 0.5f) * FishingGrounds.Cell, (j + 0.5f) * FishingGrounds.Cell);

    static void Zones()
    {
        var names = new[] { "within 300 m of a foam line", "a slack patch or an outflow (gathering over a half, off the foam)", "the rest of the open sea (gathering under 0.05)", "between" };
        var squares = new int[4];
        var nowN = new int[4];
        var ruleN = new int[4];
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                if (!rule.IsOpen(i, j)) continue;
                var p = Middle(i, j);
                float rich = gathering.Rich(p);
                int z = gathering.FromFoam(p) < 300f ? 0 : rich > 0.5f ? 1 : rich < 0.05f ? 2 : 3;
                squares[z]++;
                if (now.In(i, j) != null) nowN[z]++;
                if (rule.In(i, j) != null) ruleN[z]++;
            }
        Console.WriteLine("## Where the open sea's fishing grounds are");
        Console.WriteLine();
        Console.WriteLine("| open sea | km² | now | per km² | with the rule | per km² | times |");
        Console.WriteLine("|---|---|---|---|---|---|---|");
        for (int z = 0; z < 4; z++)
        {
            float km2 = squares[z] * FishingGrounds.Cell * FishingGrounds.Cell / 1e6f;
            Console.WriteLine(F("| {0} | {1:0.0} | {2} | {3:0.0} | {4} | {5:0.0} | {6:0.00} |", names[z], km2, nowN[z], nowN[z] / km2, ruleN[z], ruleN[z] / km2, nowN[z] > 0 ? ruleN[z] / (float)nowN[z] : 0f));
        }
        Console.WriteLine();
    }

    static float Middle(WindBelts belts, int band, float x) => belts.offset + belts.Edge(x) + (band + 0.5f) * belts.width;

    static Run Along(WindBelts belts, int band, float off, string name, string label)
    {
        float xa = Lo.x + 200f;
        var a = new Vector2(xa, Middle(belts, band, xa) + off);
        float xb = xa + RunLength;
        for (int k = 0; k < 30; k++)
        {
            var b = new Vector2(xb, Middle(belts, band, xb) + off);
            xb = xa + (xb - xa) * RunLength / (b - a).magnitude;
        }
        return new Run { name = name, label = label, a = a, b = new Vector2(xb, Middle(belts, band, xb) + off) };
    }

    static List<Run> Runs(WindBelts belts)
    {
        int band = belts.Band((Lo + Hi) * 0.5f);
        float foam = gathering.FoamLine;
        return new List<Run>
        {
            Along(belts, band, foam, "along the stream's north foam line", "A"),
            Along(belts, band, -foam, "along the stream's south foam line (among islands)", "B"),
            Along(belts, band, foam + OpenAway, F("across open water, {0:0.0} km north of the foam line, the same heading", OpenAway / 1000f), "C"),
            Along(belts, band, 0f, "down the stream's middle (among islands)", "D"),
            new Run { name = "north to south, crossing the stream and both foam lines", label = "E", a = new Vector2(Lo.x + 3000f, Hi.y - 10f), b = new Vector2(Lo.x + 3000f, Hi.y - 10f - RunLength) },
        };
    }

    static (int all, int open, float islandShare, float worstOff) Passed(Run r, Func<int, int, LineShoal> at)
    {
        var seen = new HashSet<int>();
        int open = 0, samples = 0, inIslands = 0;
        float worst = 0f;
        var d = (r.b - r.a).normalized;
        float length = (r.b - r.a).magnitude;
        float reach = Reach + 60f;
        for (float s = 0f; s <= length; s += Step)
        {
            var p = r.a + d * s;
            samples++;
            var names = water.Fish(p);
            if (names.Count != OpenFish.Length) inIslands++;
            worst = Mathf.Max(worst, gathering.FromFoam(p));
            int ia = Mathf.FloorToInt((p.x - reach) / FishingGrounds.Cell), ib = Mathf.FloorToInt((p.x + reach) / FishingGrounds.Cell);
            int ja = Mathf.FloorToInt((p.y - reach) / FishingGrounds.Cell), jb = Mathf.FloorToInt((p.y + reach) / FishingGrounds.Cell);
            for (int j = ja; j <= jb; j++)
                for (int i = ia; i <= ib; i++)
                {
                    var sh = at(i, j);
                    if (sh == null || (sh.at - p).magnitude - sh.radius > Reach) continue;
                    if (!seen.Add(sh.id)) continue;
                    if (rule.IsOpen(i, j)) open++;
                }
        }
        return (seen.Count, open, inIslands / (float)samples, worst);
    }

    static void Count(List<Run> runs)
    {
        Console.WriteLine(F("## The fishing grounds a boat passes within {0:0} m of, on a 20 km run", Reach));
        Console.WriteLine();
        Console.WriteLine("| run | from | to | in island waters | now: all (open sea) | with the rule: all (open sea) |");
        Console.WriteLine("|---|---|---|---|---|---|");
        foreach (var r in runs)
        {
            var n = Passed(r, now.In);
            var w = Passed(r, rule.In);
            Console.WriteLine(F("| {0} {1} | ({2:0}, {3:0}) | ({4:0}, {5:0}) | {6:0}% | {7} ({8}) | {9} ({10}) |", r.label, r.name, r.a.x, r.a.y, r.b.x, r.b.y, n.islandShare * 100f, n.all, n.open, w.all, w.open));
        }
        var foamRun = runs[0];
        float worst = 0f;
        var dd = (foamRun.b - foamRun.a).normalized;
        for (float s = 0f; s <= RunLength; s += Step) worst = Mathf.Max(worst, gathering.FromFoam(foamRun.a + dd * s));
        Console.WriteLine();
        Console.WriteLine(F("Run A is a straight line between two points on the foam line; it is never more than {0:0} m off the line between.", worst));
        Console.WriteLine();
    }

    static void Charts(string folder, List<Run> runs)
    {
        Sheet(Path.Combine(folder, "now.png"), runs, Lo, Hi, Mpp, false, "NOW: SEED 1  20 X 20 KM");
        Sheet(Path.Combine(folder, "rule.png"), runs, Lo, Hi, Mpp, true, "WITH THE RULE: SAME OPEN-SEA COUNT");
        var c = gathering.Lees.OrderBy(l => (l.at - new Vector2(31300f, 300f)).sqrMagnitude).First().at;
        var half = new Vector2(2000f, 2000f);
        Sheet(Path.Combine(folder, "close-now.png"), runs, c - half, c + half, 4f, false, "NOW: 4 X 4 KM");
        Sheet(Path.Combine(folder, "close-rule.png"), runs, c - half, c + half, 4f, true, "WITH THE RULE: 4 X 4 KM");
        Console.WriteLine(F("Close-up charts round ({0:0}, {1:0}).", c.x, c.y));
    }

    static void Sheet(string path, List<Run> runs, Vector2 lo, Vector2 hi, float mpp, bool withRule, string title)
    {
        int w = Mathf.RoundToInt((hi.x - lo.x) / mpp), h = Mathf.RoundToInt((hi.y - lo.y) / mpp);
        var png = new Png(w, h);
        var currents = gathering.currents;
        float foamPx = Mathf.Max(mpp, 10f);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var p = new Vector2(lo.x + (x + 0.5f) * mpp, hi.y - (y + 0.5f) * mpp);
                float bed = water.Bed(p);
                if (bed > 0f) { png.Set(x, y, 90, 130, 70); continue; }
                if (bed > -12f) { png.Set(x, y, 190, 200, 160); continue; }
                float v = Mathf.Clamp01(currents.At(p).magnitude / 1.5f);
                float r = 25f, g = 50f + 90f * v, b = 100f + 70f * v;
                if (water.Fish(p).Count != OpenFish.Length) { r += 25f; g += 20f; b += 10f; }
                if (gathering.FromFoam(p) < foamPx) (r, g, b) = (235f, 240f, 245f);
                png.Set(x, y, (byte)r, (byte)g, (byte)b);
            }
        int dot = mpp > 10f ? 1 : 3;
        int ia = Mathf.FloorToInt(lo.x / FishingGrounds.Cell), ib = Mathf.FloorToInt(hi.x / FishingGrounds.Cell);
        int ja = Mathf.FloorToInt(lo.y / FishingGrounds.Cell), jb = Mathf.FloorToInt(hi.y / FishingGrounds.Cell);
        for (int j = ja; j <= jb; j++)
            for (int i = ia; i <= ib; i++)
            {
                var s = withRule ? rule.In(i, j) : now.In(i, j);
                if (s == null) continue;
                bool open = rule.IsOpen(i, j);
                int px = Mathf.RoundToInt((s.at.x - lo.x) / mpp), py = Mathf.RoundToInt((hi.y - s.at.y) / mpp);
                for (int dy = -dot + 1; dy < dot; dy++)
                    for (int dx = -dot + 1; dx < dot; dx++)
                        if (open) png.Set(px + dx, py + dy, 255, 175, 30); else png.Set(px + dx, py + dy, 255, 120, 200);
            }
        foreach (var run in runs)
        {
            var a = new Vector2((run.a.x - lo.x) / mpp, (hi.y - run.a.y) / mpp);
            var bb = new Vector2((run.b.x - lo.x) / mpp, (hi.y - run.b.y) / mpp);
            float len = (bb - a).magnitude;
            for (float t = 0f; t <= len; t += 0.5f)
            {
                var q = Vector2.Lerp(a, bb, t / len);
                if (((int)(t / 10f) % 3) == 2) continue;
                png.Set(Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y), 230, 30, 30);
                png.Set(Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y) + 1, 230, 30, 30);
            }
            var at = a.x >= 0 && a.x < w && a.y >= 0 && a.y < h ? a : Vector2.Lerp(a, bb, 0.5f);
            if (at.x >= 0 && at.x < w - 20 && at.y >= 0 && at.y < h) Font.Write(png, Mathf.RoundToInt(at.x) + 4, Mathf.RoundToInt(at.y) - 20, run.label, 3, 255, 80, 80);
        }
        for (int y = 0; y < 24; y++)
            for (int x = 0; x < w; x++) png.Set(x, y, 15, 20, 30);
        Font.Write(png, 6, 5, title, 3, 255, 255, 255);
        png.Save(path);
        Console.WriteLine($"wrote {path} ({w} by {h} px, {mpp:0} m a pixel, north up)");
    }
}
