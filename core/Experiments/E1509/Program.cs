using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

// Experiment #1509: would a small tide on the world's clock (TideTrial: the moon's twice a moon's day, the sun's twice a day, springs and neaps every four days, its range set by the island) give the reefs a low water when they show and the crossings a time worth waiting for, where today the sea's level never moves.
public static class Program
{
    const int Seed = 1;
    const double Month = TideTrial.MonthDays * GameDay.Seconds, Dt = 5.0, Session = 7200.0;
    const float Awash = 0.1f, ShowsFrom = 20f, ShowsPlainly = 100f, Seen = 0.1f, RaftNeeds = 0.3f, ShipUnderKeel = 0.5f, NominalTop = 0.45f;
    static readonly float[] HomeRanges = { 0.6f, 0.8f, 1.0f };
    static readonly StringBuilder log = new();

    static void Say(string line)
    {
        Console.WriteLine(line);
        log.AppendLine(line);
    }

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = args.Length > 0 ? args[0] : "docs/research/experiments/1509-tide-on-the-clock";
        Directory.CreateDirectory(folder);
        float raftDraft = RaftDraft();
        Say($"The raft floats {raftDraft:0.00} m deep (HullWater.Afloat of BoatDesign.Raft); she is given {RaftNeeds:0.00} m of water to cross (her draft and the lagoon's chop). The ship draws {ShipPlan.Draft:0.00} m and wants {ShipUnderKeel:0.0} m under her keel.");
        Say($"The tide: the moon's part {1f / (1f + TideTrial.SunShare):0.00} and the sun's {TideTrial.SunShare / (1f + TideTrial.SunShare):0.00} of the spring half-range; a moon's day {GameDay.Minutes / (1f - 1f / TideTrial.MonthDays):0.0} min, so high water every {GameDay.Minutes / (1f - 1f / TideTrial.MonthDays) / 2f:0.0} min; springs every {TideTrial.MonthDays / 2f * GameDay.Minutes:0} min. The small moon is left out.");
        Say("");

        var grown = Island.Home(Seed, true);
        var today = Island.Home(Seed, false);
        var others = Island.Seeded(Seed, p => true, 5, "seed island");
        Shape(grown);
        Say("");
        foreach (float r in HomeRanges) Report(grown, r, raftDraft, r == HomeRanges[0]);
        Report(today, 0.6f, raftDraft, true);
        foreach (var i in others) Report(i, i.range, raftDraft, true);
        Chart(grown, 0.6f, Path.Combine(folder, "home-month.png"));
        Map.Draw(grown, -0.3f, Awash, 2f, Path.Combine(folder, "home-spring-low.png"), "THE GROWN HOME AT A SPRING LOW (-0.3 M): ORANGE AWASH, BROWN DRY; RED: THE OPENINGS");
        Map.Draw(grown, 0f, Awash, 2f, Path.Combine(folder, "home-today.png"), "THE GROWN HOME TODAY (NO TIDE): ORANGE AWASH, BROWN DRY; RED: THE OPENINGS");
        File.WriteAllText(Path.Combine(folder, "numbers.txt"), log.ToString());
        return 0;
    }

    static float RaftDraft()
    {
        var raft = BoatDesign.Raft;
        var (verts, tris) = HullPlan.Shell(raft);
        var water = new HullWater();
        water.Load(verts.ToArray(), tris.ToArray(), raft.length);
        float low = verts.Min(v => v.y);
        return -(low + water.Afloat(raft.mass));
    }

    static void Shape(Island i)
    {
        var ring = i.ring;
        float open = 0f, land = 0f;
        var depths = new List<(float depth, float width)>();
        for (int k = 0; k < ring.rays; k++)
        {
            if (ring.closed[k]) { land += ring.crestWidth[k]; continue; }
            open += ring.crestWidth[k];
            depths.Add((-ring.crestHeight[k], ring.crestWidth[k]));
        }
        depths.Sort((a, b) => a.depth.CompareTo(b.depth));
        Say($"{i.name}: its reef's crest {open:0} m under water and {land:0} m on land or joined to the shore; lagoon {ring.Area(0f) / 1e4f:0.0} ha.");
        Say($"  the crest's depth at mean sea level, by share of its length: {string.Join(", ", new[] { 0.01f, 0.05f, 0.1f, 0.25f, 0.5f, 0.75f, 0.9f }.Select(q => $"{q * 100:0}%: {Quantile(depths, q):0.00} m"))}");
        foreach (var o in ring.Openings(0.9f, 3f)) Say($"  an opening at {o.bearing:0} degrees from the middle: {o.width:0} m wide, {-o.deepest:0.00} m deep at most, {o.Section(0f, ring):0} m2 of water at mean sea level");
    }

    static float Quantile(List<(float depth, float width)> d, float q)
    {
        float total = d.Sum(p => p.width), run = 0f;
        foreach (var p in d)
        {
            run += p.width;
            if (run >= q * total) return p.depth;
        }
        return d[^1].depth;
    }

    sealed class Low
    {
        public double at;
        public float level, shows, dry;
        public bool spring;
    }

    static float Showing(RingScan ring, float level, float under)
    {
        float w = 0f;
        for (int k = 0; k < ring.rays; k++)
            if (!ring.closed[k] && ring.crestHeight[k] > level - under) w += ring.crestWidth[k];
        return w;
    }

    static float Crossable(RingScan ring, float level, float needs)
    {
        float w = 0f, all = 0f;
        for (int k = 0; k < ring.rays; k++)
        {
            if (ring.closed[k]) continue;
            all += ring.crestWidth[k];
            if (ring.Depth(k, level) >= needs) w += ring.crestWidth[k];
        }
        return w / all;
    }

    static bool Spring(double world)
    {
        float m = TideTrial.Month(world) * 2f % 1f;
        return m < 0.25f || m > 0.75f;
    }

    static void Report(Island i, float range, float raftDraft, bool header)
    {
        int n = (int)(Month / Dt);
        var level = new float[n + 1];
        for (int s = 0; s <= n; s++) level[s] = TideTrial.Level(s * Dt, i.dockX, range);
        var ring = i.ring;
        Say($"{i.name}, range {range:0.00} m at springs:");
        float most = level.Max(), least = level.Min();
        var lows = new List<Low>();
        for (int s = 1; s < n; s++)
            if (level[s] < level[s - 1] && level[s] <= level[s + 1])
                lows.Add(new Low { at = s * Dt, level = level[s], shows = Showing(ring, level[s], Awash), dry = Showing(ring, level[s], 0f), spring = Spring(s * Dt) });
        var springLows = lows.Where(l => l.spring).ToList();
        var neapLows = lows.Where(l => !l.spring).ToList();
        Say($"  the level runs {least:0.00} to {most:0.00} m; {lows.Count} low waters in the month ({lows.Count * Session / Month:0.0} in a two-hour session); spring lows {springLows.Min(l => l.level):0.00} m at their lowest, neap lows {neapLows.Max(l => l.level):0.00} m at their highest");
        Say($"  the reef's nominal top ({NominalTop:0.00} m under) is awash (under {Awash:0.0} m) below {-(NominalTop - Awash):0.00} m: {Minutes(level, l => l < -(NominalTop - Awash)):0.0} min a month, dry {Minutes(level, l => l < -NominalTop):0.0} min");
        int showsSpring = springLows.Count(l => l.shows >= ShowsFrom), showsNeap = neapLows.Count(l => l.shows >= ShowsFrom);
        Say($"  low waters when at least {ShowsFrom:0} m of the crest is awash: {showsSpring} of {springLows.Count} at springs, {showsNeap} of {neapLows.Count} at neaps ({(showsSpring + showsNeap) * Session / Month:0.0} in a two-hour session)");
        int plainSpring = springLows.Count(l => l.shows >= ShowsPlainly), plainNeap = neapLows.Count(l => l.shows >= ShowsPlainly);
        Say($"  low waters when at least {ShowsPlainly:0} m of the crest is awash: {plainSpring} of {springLows.Count} at springs, {plainNeap} of {neapLows.Count} at neaps ({(plainSpring + plainNeap) * Session / Month:0.0} in a two-hour session)");
        Say($"  the crest awash at a low water: springs {Mean(springLows, l => l.shows):0} m on average, {springLows.Max(l => l.shows):0} m at most; neaps {Mean(neapLows, l => l.shows):0} m, {neapLows.Max(l => l.shows):0} m at most; dry at most {lows.Max(l => l.dry):0} m; today (no tide) {Showing(ring, 0f, Awash):0} m");
        float awashMinutes = 0f, awashSpringMinutes = 0f;
        for (int s = 0; s <= n; s++)
            if (Showing(ring, level[s], Awash) >= ShowsFrom)
            {
                awashMinutes += (float)(Dt / 60.0);
                if (Spring(s * Dt)) awashSpringMinutes += (float)(Dt / 60.0);
            }
        Say($"  minutes with at least {ShowsFrom:0} m awash: {awashMinutes:0.0} a month ({awashMinutes * Session / Month:0.0} in a two-hour session), {awashSpringMinutes:0.0} of them at springs; the longest spell {Longest(level, l => Showing(ring, l, Awash) >= ShowsFrom):0.0} min");
        foreach (var o in ring.Openings(0.9f, 3f))
        {
            float sill = -o.deepest;
            Say($"  the opening at {o.bearing:0} degrees ({o.width:0} m, {sill:0.00} m deep): the raft (needs {RaftNeeds:0.0} m) blocked {Minutes(level, l => sill + l < RaftNeeds):0.0} min a month; the ship (draws {ShipPlan.Draft:0.0}) touches {Minutes(level, l => sill + l < ShipPlan.Draft):0.0} min of {Month / 60:0}, has {ShipUnderKeel:0.0} m under her keel {Minutes(level, l => sill + l >= ShipPlan.Draft + ShipUnderKeel):0.0} min, the longest such spell {Longest(level, l => sill + l >= ShipPlan.Draft + ShipUnderKeel):0.0} min");
        }
        Say($"  the raft over the reef's crest itself: {Crossable(ring, 0f, RaftNeeds) * 100:0}% of it today, {Crossable(ring, least, RaftNeeds) * 100:0}% at the lowest spring low, {Crossable(ring, neapLows.Max(l => l.level), RaftNeeds) * 100:0}% at a neap low, {Crossable(ring, most, RaftNeeds) * 100:0}% at the highest spring high");
        var springWait = new List<float>();
        var neapWait = new List<float>();
        for (int s = 0; s < n; s++)
        {
            int e = s + 1;
            while (e <= n && Mathf.Abs(level[e] - level[s]) < Seen) e++;
            if (e > n) continue;
            (Spring(s * Dt) ? springWait : neapWait).Add((float)((e - s) * Dt / 60.0));
        }
        float fastest = 0f;
        for (int s = 1; s <= n; s++) fastest = Mathf.Max(fastest, Mathf.Abs(level[s] - level[s - 1]) / (float)(Dt / 60.0));
        Say($"  a watcher on the beach waits for the water to move {Seen * 100:0} cm: springs median {Median(springWait):0.0} min, longest {springWait.DefaultIfEmpty(0f).Max():0.0}; neaps median {Median(neapWait):0.0} min, longest {neapWait.DefaultIfEmpty(0f).Max():0.0}{(neapWait.Count == 0 ? " (never)" : "")}; at its fastest {fastest * 100:0.0} cm a minute");
        Say("");
    }

    static float Mean(List<Low> l, Func<Low, float> f) => l.Count == 0 ? 0f : l.Average(f);

    static float Median(List<float> v)
    {
        if (v.Count == 0) return float.NaN;
        var s = v.OrderBy(x => x).ToList();
        return s[s.Count / 2];
    }

    static float Minutes(float[] level, Func<float, bool> when) => level.Count(when) * (float)(Dt / 60.0);

    static float Longest(float[] level, Func<float, bool> when)
    {
        int run = 0, most = 0;
        foreach (var l in level)
        {
            run = when(l) ? run + 1 : 0;
            most = Math.Max(most, run);
        }
        return most * (float)(Dt / 60.0);
    }

    static void Chart(Island i, float range, string path)
    {
        const int W = 1800, H = 520, left = 70, right = 20, top = 40, bottom = 60;
        var png = new Png(W, H);
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++) png.Set(x, y, 250, 250, 246);
        float lo = -0.5f, hi = 0.4f;
        int Y(float v) => top + (int)((hi - v) / (hi - lo) * (H - top - bottom));
        int X(double t) => left + (int)(t / Month * (W - left - right));
        for (double t = 0; t < Month; t += 10)
            if (Spring(t))
                for (int y = top; y < H - bottom; y++) png.Set(X(t), y, 226, 236, 246);
        foreach (float v in new[] { -0.4f, -0.2f, 0f, 0.2f })
        {
            for (int x = left; x < W - right; x++) png.Set(x, Y(v), 200, 200, 200);
            Font.Write(png, 8, Y(v) - 5, $"{v:0.0} M", 2, 90, 90, 90);
        }
        var depths = new List<float>();
        for (int k = 0; k < i.ring.rays; k++) if (!i.ring.closed[k]) depths.Add(i.ring.crestHeight[k]);
        depths.Sort();
        float shallow = depths[(int)(depths.Count * 0.95f)];
        for (int x = left; x < W - right; x += 2) png.Set(x, Y(shallow + Awash), 220, 120, 40);
        Font.Write(png, W - right - 330, Y(shallow + Awash) + 6, "THE SHALLOWEST 5% OF THE CREST AWASH", 2, 220, 120, 40);
        for (int x = left; x < W - right; x += 3) png.Set(x, Y(-(NominalTop - Awash)), 180, 60, 60);
        Font.Write(png, W - right - 330, Y(-(NominalTop - Awash)) + 6, "THE NOMINAL TOP (0.45 M) AWASH", 2, 180, 60, 60);
        int px = -1, py = -1;
        for (double t = 0; t <= Month; t += 2)
        {
            int x = X(t), y = Y(TideTrial.Level(t, i.dockX, range));
            if (px >= 0) Line(png, px, py, x, y, 30, 70, 140);
            px = x;
            py = y;
        }
        for (int d = 0; d <= (int)TideTrial.MonthDays; d++)
        {
            int x = X(d * GameDay.Seconds);
            for (int y = H - bottom; y < H - bottom + 8; y++) png.Set(x, y, 60, 60, 60);
            Font.Write(png, x - 30, H - bottom + 14, $"{d * GameDay.Minutes:0} MIN", 2, 60, 60, 60);
            string moon = d % 8 == 0 ? "FULL" : d % 8 == 4 ? "NEW" : d % 8 == 2 || d % 8 == 6 ? "HALF" : "";
            if (moon != "") Font.Write(png, x - 14, H - bottom + 34, moon, 2, 30, 70, 140);
        }
        Font.Write(png, left, 12, $"THE SEA AT THE HOME DOCK OVER A MONTH (8 DAYS, 160 MIN), SPRING RANGE {range:0.0} M; SHADED: SPRINGS", 2, 30, 30, 30);
        png.Save(path);
    }

    static void Line(Png png, int x0, int y0, int x1, int y1, byte r, byte g, byte b)
    {
        int steps = Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)) + 1;
        for (int s = 0; s <= steps; s++)
        {
            int x = x0 + (x1 - x0) * s / steps, y = y0 + (y1 - y0) * s / steps;
            png.Set(x, y, r, g, b);
            png.Set(x, y + 1, r, g, b);
        }
    }
}
