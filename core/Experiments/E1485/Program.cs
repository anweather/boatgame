// Experiment #1485 (T162): would a made island's river read as real if its cross-section changed down its length, a narrow steep notch near its head and a broad flat floor with low curved banks toward the sea? dotnet run --project core/Experiments/E1485 -c Release -- <folder> [<real heights folder>]
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    static readonly float[] At = { 0.15f, 0.5f, 0.85f };

    sealed class Island
    {
        public IslandShape shape, settled;
        public IslandSites sites;
        public GorgePlan plan;
        public RiverWorkTrial today, byFall, trial;
        public Func<Vector2, float> byFallH;
        public Func<Vector2, float> before, after, bare;
    }

    static Island Make(IslandShape fitted)
    {
        var settled = new IslandShape(fitted.recipe);
        var sites = IslandMaker.Settle(settled, SiteGrant.Own);
        if (settled.rivers.Count == 0) return null;
        var plan = settled.rivers[0].plan;
        if (plan.HasGorge) return null;
        var work = settled.rivers[0];
        settled.rivers.Clear();
        var isl = new Island { shape = fitted, settled = settled, sites = sites, plan = plan, today = new RiverWorkTrial(plan, RiverWorkTrial.Rule.Today), byFall = new RiverWorkTrial(plan, RiverWorkTrial.Rule.ByFall), trial = new RiverWorkTrial(plan, RiverWorkTrial.Rule.ByLength) };
        isl.byFallH = p => isl.byFall.Apply(p, settled.Height(p));
        isl.bare = settled.Height;
        isl.before = p => isl.today.Apply(p, settled.Height(p));
        isl.after = p => isl.trial.Apply(p, settled.Height(p));
        float worst = 0f;
        for (int k = 0; k < 4000; k++)
        {
            var p = new Vector2((k % 64 - 32) * 9.1f, (k / 64 - 32) * 9.1f);
            worst = Mathf.Max(worst, Mathf.Abs(isl.before(p) - work.Apply(p, settled.Height(p))));
        }
        if (worst > 1e-4f) Console.WriteLine($"the copied river differs from the game's by {worst} m");
        return isl;
    }

    static (float[] across, float[] h) Section(Func<Vector2, float> height, Vector2 at, Vector2 across, float half, float step)
    {
        int n = Mathf.RoundToInt(2f * half / step) + 1;
        var xs = new float[n];
        var hs = new float[n];
        for (int k = 0; k < n; k++)
        {
            xs[k] = -half + k * step;
            hs[k] = height(at + across * xs[k]);
        }
        return (xs, hs);
    }

    static Vector2 AcrossAt(List<RiverWorkTrial.Point> r, int k)
    {
        var along = (r[Mathf.Min(k + 2, r.Count - 1)].at - r[Mathf.Max(k - 2, 0)].at).normalized;
        return new Vector2(-along.y, along.x);
    }

    static float FloorWidth(float[] xs, float[] hs, float within)
    {
        int lowest = 0;
        for (int k = 0; k < hs.Length; k++)
            if (hs[k] < hs[lowest]) lowest = k;
        int a = lowest, b = lowest;
        while (a > 0 && hs[a - 1] <= hs[lowest] + within) a--;
        while (b < hs.Length - 1 && hs[b + 1] <= hs[lowest] + within) b++;
        return xs[b] - xs[a];
    }

    static float Grade(float[] xs, float[] hs, float off)
    {
        int lowest = 0;
        for (int k = 0; k < hs.Length; k++)
            if (hs[k] < hs[lowest]) lowest = k;
        float step = xs[1] - xs[0];
        int o = Mathf.RoundToInt(off / step);
        float l = lowest - o >= 0 ? hs[lowest - o] : hs[0], r = lowest + o < hs.Length ? hs[lowest + o] : hs[hs.Length - 1];
        return ((l + r) * 0.5f - hs[lowest]) / off;
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1485";
        string real = args.Length > 1 ? args[1] : null;
        Directory.CreateDirectory(folder);
        var islands = new List<Island>();
        foreach (var s in Land2.High(r => r.wetness >= IslandMaker.RiverWetness && r.peak >= IslandMaker.RiverPeak && r.biome.wetness >= IslandMaker.RiverWetness, 40))
        {
            var isl = Make(s);
            if (isl != null) islands.Add(isl);
            if (islands.Count == 8) break;
        }
        Console.WriteLine("| island | river m, fall: mean, share under 3% / 6% | cut at head / middle / mouth, width m x depth m: today; by fall; by length | landings today / by fall / by length | new flat land m2, by fall / by length | sites, ways touched by length | river's carving ms, today -> by length |");
        Console.WriteLine("|---|---|---|---|---|---|---|");
        var sections = new List<Picture>();
        var plans = new List<Picture>();
        var views = new List<Picture>();
        foreach (var isl in islands)
        {
            var rec = isl.shape.recipe;
            var r = isl.trial.points;
            float length = 0f, flat3 = 0f, flat6 = 0f, fallSum = 0f;
            for (int k = 1; k < r.Count; k++)
            {
                float seg = (r[k].at - r[k - 1].at).magnitude;
                length += seg;
                fallSum += r[k].fall * seg;
                if (r[k].fall < 0.03f) flat3 += seg;
                if (r[k].fall < 0.06f) flat6 += seg;
            }
            var cuts = new List<string>();
            var curves = new List<Picture>();
            foreach (float share in At)
            {
                int k = Mathf.Clamp(Mathf.RoundToInt(share * (r.Count - 1)), 0, r.Count - 1);
                var across = AcrossAt(r, k);
                var o = Section(isl.bare, r[k].at, across, 60f, 0.5f);
                var said = new List<string>();
                var drawn = new List<(float[], float[], Color)> { (o.across, o.h, new Color(0.8f, 0.8f, 0.8f)) };
                foreach (var (h, ink) in new[] { (isl.before, new Color(0.35f, 0.35f, 0.35f)), (isl.byFallH, new Color(0.2f, 0.6f, 0.3f)), (isl.after, new Color(0.15f, 0.35f, 0.8f)) })
                {
                    var c = Section(h, r[k].at, across, 60f, 0.5f);
                    float width = 0f, depth = 0f;
                    for (int j = 0; j < c.h.Length; j++)
                    {
                        float cut = o.h[j] - c.h[j];
                        if (cut > 0.3f) width += 0.5f;
                        depth = Mathf.Max(depth, cut);
                    }
                    said.Add($"{width:0}x{depth:0.0}");
                    drawn.Add((c.across, c.h, ink));
                }
                cuts.Add(string.Join("; ", said));
                float low = o.h.Min() - 5f;
                curves.Add(Land2.Sections(drawn, 60f, low, low + 25f, 240, 120));
            }
            sections.Add(Relief.Row(curves, 4));
            int lb = IslandCheck.Landings(isl.before, Land2.Grounds(isl.settled, isl.before, isl.settled.BeachAt), rec.Reach).Count;
            int lf = IslandCheck.Landings(isl.byFallH, Land2.Grounds(isl.settled, isl.byFallH, isl.settled.BeachAt), rec.Reach).Count;
            int la = IslandCheck.Landings(isl.after, Land2.Grounds(isl.settled, isl.after, isl.settled.BeachAt), rec.Reach).Count;
            float reach = rec.OwnLandReach + 20f;
            var rbare = Relief.Of(isl.bare, reach, 2f);
            var rb = Relief.Of(isl.before, reach, 2f);
            var rf = Relief.Of(isl.byFallH, reach, 2f);
            var ra = Relief.Of(isl.after, reach, 2f);
            int flatFall = 0, flatLength = 0;
            var changed = new HashSet<int>();
            for (int y = 1; y < ra.height - 1; y++)
                for (int x = 1; x < ra.width - 1; x++)
                {
                    if (ra[x, y] <= 0.3f) continue;
                    if (Mathf.Abs(ra[x, y] - rb[x, y]) > 0.3f) changed.Add(y * ra.width + x);
                    bool was = rb.Gradient(x, y).magnitude < 0.05f;
                    if (!was && ra.Gradient(x, y).magnitude < 0.05f) flatLength++;
                    if (!was && rf.Gradient(x, y).magnitude < 0.05f) flatFall++;
                }
            bool Touched(Vector2 p, float within)
            {
                int x = Mathf.RoundToInt((p.x - ra.origin.x) / ra.metres), y = Mathf.RoundToInt((p.y - ra.origin.y) / ra.metres);
                int w = Mathf.CeilToInt(within / ra.metres);
                for (int dy = -w; dy <= w; dy++)
                    for (int dx = -w; dx <= w; dx++)
                        if (dx * dx + dy * dy <= w * w && changed.Contains((y + dy) * ra.width + x + dx)) return true;
                return false;
            }
            int sitesTouched = isl.sites.sites.Count(s => Touched(s.at, s.type.radius));
            int waysTouched = isl.settled.ways.Count(w => w.points.Any(q => Touched(new Vector2(q.x, q.z), 1f)));
            double tb = Relief.Millis(() => Carve(isl.today, rbare), 1), ta = Relief.Millis(() => Carve(isl.trial, rbare), 1);
            Console.WriteLine($"| {rec.biome.id} {rec.form} r {rec.radius:0} m peak {rec.peak:0} m (seed {rec.seed}) | {length:0}, {fallSum / Mathf.Max(length, 1f) * 100f:0}%, {flat3 / Mathf.Max(length, 1f) * 100f:0}% / {flat6 / Mathf.Max(length, 1f) * 100f:0}% | {string.Join(" / ", cuts)} | {lb} / {lf} / {la} | {flatFall * 4} / {flatLength * 4} | {sitesTouched} of {isl.sites.sites.Count}, {waysTouched} of {isl.settled.ways.Count} | {tb:0.0} -> {ta:0.0} |");
            if (plans.Count < 8)
            {
                plans.Add(Plan(rb, r, 300, false));
                plans.Add(Plan(ra, r, 300, true));
            }
            if (views.Count < 8)
            {
                var low = r[Mathf.RoundToInt((r.Count - 1) * 0.8f)].at;
                var inland = (r[Mathf.RoundToInt((r.Count - 1) * 0.6f)].at - low).normalized;
                var cb = Relief.Of(p => isl.before(p + low), 110f, 1f);
                var ca = Relief.Of(p => isl.after(p + low), 110f, 1f);
                cb.peak = ca.peak = rec.peak;
                float from = IslandShape.Bearing(-inland);
                views.Add(Relief.Row(new[] { cb.Hillshade(260, 1.5f), ca.Hillshade(260, 1.5f), cb.Slant(360, 260, from, 35f), ca.Slant(360, 260, from, 35f) }));
            }
        }
        Relief.Column(sections.Take(4).ToList()).Save(Path.Combine(folder, "sections.png"));
        Relief.Column(new[] { Relief.Row(plans.Take(4).ToList()), Relief.Row(plans.Skip(4).Take(4).ToList()) }).Save(Path.Combine(folder, "plan.png"));
        Relief.Column(views.Take(4).ToList()).Save(Path.Combine(folder, "lower-1.png"));
        Relief.Column(views.Skip(4).Take(4).ToList()).Save(Path.Combine(folder, "lower-2.png"));
        if (real != null) Real(folder, real);
    }

    static float Carve(RiverWorkTrial work, Relief bare)
    {
        float sum = 0f;
        for (int y = 0; y < bare.height; y++)
            for (int x = 0; x < bare.width; x++) sum += work.Apply(bare.At(x, y), bare[x, y]);
        return sum;
    }

    static Picture Plan(Relief r, List<RiverWorkTrial.Point> pts, int size, bool trial)
    {
        var pic = r.Hillshade(size, 1.5f);
        foreach (var p in pts)
        {
            var (x, y) = Land2.OnPlan(r, p.at, size);
            pic.Dot(x, y, 1, 0.2f, 0.4f, 0.85f);
            if (trial && p.floor > 0.01f) pic.Dot(x, y, 2, 0.9f, 0.5f, 0.1f);
        }
        return pic;
    }

    static void Real(string folder, string real)
    {
        var curves = new List<Picture>();
        foreach (var name in new[] { "tahiti", "kauai" })
        {
            var r = Relief.Real(real, name);
            var f = new Flood(r.h, r.width, r.height, r.metres);
            int mouth = -1;
            for (int c = 0; c < f.w * f.h; c++)
                if (f.ground[c] > 0f && f.flow[c] >= 0 && f.ground[f.flow[c]] <= 0f && (mouth < 0 || f.area[c] > f.area[mouth])) mouth = c;
            var up = new Dictionary<int, int>();
            for (int c = 0; c < f.w * f.h; c++)
            {
                int to = f.flow[c];
                if (to < 0 || f.ground[c] <= 0f) continue;
                if (!up.TryGetValue(to, out int best) || f.area[c] > f.area[best]) up[to] = c;
            }
            var line = new List<int> { mouth };
            while (up.TryGetValue(line[^1], out int next) && f.area[next] > 0.3e6f) line.Add(next);
            line.Reverse();
            var row = new List<Picture>();
            var said = new List<string>();
            foreach (float share in At)
            {
                int k = Mathf.Clamp(Mathf.RoundToInt(share * (line.Count - 1)), 0, line.Count - 1);
                var a = f.At(line[Mathf.Max(k - 3, 0)], Vector2.zero);
                var b = f.At(line[Mathf.Min(k + 3, line.Count - 1)], Vector2.zero);
                var along = (b - a).normalized;
                var across = new Vector2(-along.y, along.x);
                var at = f.At(line[k], Vector2.zero);
                var s = Section(Land2.Sampler(r), at, across, 1500f, r.metres * 0.5f);
                float low = s.h.Min() - 5f;
                said.Add($"{share:0.00}: floor within 10 m of the bed {FloorWidth(s.across, s.h, 10f):0} m, rise 300 m out {Grade(s.across, s.h, 300f):0.00}");
                row.Add(Land2.Sections(new[] { (s.across, s.h, new Color(0.45f, 0.3f, 0.2f)) }, 1500f, low, low + 400f, 240, 120));
            }
            Console.WriteLine($"{name}: the largest stream to the sea, {line.Count} cells long, catchment {f.area[mouth] / 1e6f:0.0} km2; {string.Join("; ", said)}");
            curves.Add(Relief.Row(row, 4));
        }
        Relief.Column(curves).Save(Path.Combine(folder, "real-sections.png"));
    }
}
