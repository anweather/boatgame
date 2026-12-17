// Experiment #1234: would a reef's passes read as real, and be found by a crew, if each stream's mouth had a break in the reef opposite it? The home island's shallow breaks and a made island's reef gap against its streams' mouths, before and with -reef-passes. dotnet run --project core/Experiments/E1234 -c Release -- <folder> [made islands]
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    public static readonly int[] Worlds = { 1, 2, 3, 4, 5 };
    public const int Seeds = 20;
    public const float Shallow = -1.5f;

    sealed class Home
    {
        public int seed;
        public IslandPlan plan;
        public GrownHome grown;
        public double ms;
    }

    sealed class Made
    {
        public int world;
        public PlacedIsland placed;
        public IslandShape shape, after;
        public Vector2 mouth, reefAt;
        public bool faces;
        public float pass;
        public int landingsBefore, landingsAfter;
        public float arcBefore, arcAfter;
        public bool throughBefore, throughAfter;
        public double ms, msOn;
    }

    static StringWriter log;

    static void Say(string s)
    {
        Console.WriteLine(s);
        log.WriteLine(s);
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "docs/research/experiments/1234-reef-passes";
        int most = args.Length > 1 ? int.Parse(args[1]) : 40;
        Directory.CreateDirectory(folder);
        log = new StringWriter();
        var today = Homes(false);
        var passes = Homes(true);
        HomeNumbers(today, passes);
        var made = MadeIslands(most);
        File.WriteAllText(Path.Combine(folder, "run.txt"), log.ToString().Replace("\r\n", "\n"));
        HomePictures(folder, today[0], passes[0]);
        MadePictures(folder, made);
    }

    static double Spent() => Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;

    static List<Home> Homes(bool on)
    {
        ReefPasses.On = on;
        var homes = new List<Home>();
        for (int seed = 1; seed <= Seeds; seed++)
        {
            double from = Spent();
            var plan = IslandPlan.MakeGrownHome(seed);
            homes.Add(new Home { seed = seed, plan = plan, grown = plan.Grown, ms = Spent() - from });
        }
        ReefPasses.On = false;
        return homes;
    }

    static float AlongReef(GrownHome g, float a, float b, Vector2 at) => Mathf.Abs(Mathf.DeltaAngle(a, b)) * Mathf.Deg2Rad * (at - g.centre).magnitude;

    public const float Passable = 0.9f;

    static float Opening(GrownHome g, Vector2 at)
    {
        var way = (at - g.centre).normalized;
        var side = new Vector2(-way.y, way.x);
        float open = 0f;
        for (float s = -40f; s <= 40f; s += 1f)
            if (Crest(g, at + side * s) > Passable) open += 1f;
        return open;
    }

    static float Crest(GrownHome g, Vector2 at)
    {
        var way = (at - g.centre).normalized;
        float least = float.MaxValue;
        for (float d = -20f; d <= 20f; d += 1f) least = Mathf.Min(least, -g.Grown(at + way * d, out _, out _, out _, true, true));
        return least;
    }

    static void HomeNumbers(List<Home> today, List<Home> passes)
    {
        var g0 = today[0].grown;
        Say($"THE HOME ISLAND (grown, seeds 1 to {Seeds}; its ridge, valleys and streams are the same on every seed, only its two shallow breaks move with the seed)");
        Say($"  {g0.streams.Count} streams; the village's deep gap at {g0.BearingRound(g0.gap):0} degrees round the island's middle (measured from its long axis)");
        var facing = new List<(int k, Vector2 at)>();
        for (int k = 0; k < g0.streams.Count; k++)
        {
            var s = g0.streams[k];
            bool faces = g0.ReefOff(s, out var at);
            string where = faces ? $"faces the reef {(at - s.mouth).magnitude:0} m out across the lagoon, at {g0.BearingRound(at):0} degrees, {(at - g0.gap).magnitude:0} m from the village's gap" : at == s.mouth ? "faces no reef (open water, land again, or the old island's reef)" : $"meets the reef at {g0.BearingRound(at):0} degrees where the old island's reef has its say";
            Say($"  stream {k + 1}: {s.Length:0} m long, {(s.weatherSide ? "weather side" : "lee side")}{(s == g0.falls ? ", the falls" : "")}, mouth at {g0.BearingRound(s.mouth):0} degrees; {where}");
            if (faces) facing.Add((k, at));
        }
        Say($"  mouths that face the new reef clear of the village's gap: {facing.Count}; of them, past the reach of the stream's own delta ({GrownHome.DeltaReach:0} m): {facing.Count(f => (f.at - g0.streams[f.k].mouth).magnitude > GrownHome.DeltaReach)}");
        foreach (var (name, homes) in new[] { ("today", today), ("-reef-passes", passes) })
        {
            var offs = new List<float>();
            int nearOne = 0, breaks = 0;
            foreach (var h in homes)
                foreach (float b in h.grown.Breaks)
                {
                    breaks++;
                    float best = float.MaxValue;
                    foreach (var (_, at) in facing) best = Mathf.Min(best, Mathf.Abs(Mathf.DeltaAngle(b, h.grown.BearingRound(at))));
                    offs.Add(best);
                    if (best <= 3f) nearOne++;
                }
            offs.Sort();
            Say($"  {name}: {breaks} shallow breaks over {homes.Count} seeds; the angle from each to the nearest facing stream's reef point: median {Median(offs):0} degrees, {offs.Min():0} to {offs.Max():0}; within 3 degrees (about {3f * Mathf.Deg2Rad * (facing.Count > 0 ? (facing[0].at - g0.centre).magnitude : 0f):0} m of reef) on {nearOne} of {breaks}");
            foreach (var (k, at) in facing)
            {
                var crests = homes.Select(h => Crest(h.grown, at)).ToList();
                var widths = homes.Select(h => Opening(h.grown, at)).ToList();
                Say($"    off stream {k + 1}'s mouth: the reef's crest {Median(crests):0.00} m under the sea at the median of the seeds ({crests.Min():0.00} to {crests.Max():0.00}); deeper than {Passable:0.0} m for {Median(widths):0} m along the reef ({widths.Min():0} to {widths.Max():0})");
            }
            Say($"    making the grown home: {homes.Average(x => x.ms):0} ms a seed on average (seed 1, which lays the streams: {homes[0].ms:0} ms)");
        }
        var b0 = today.Select(h => string.Join(" and ", h.grown.Breaks.Select(b => $"{b:0}"))).ToList();
        Say($"  today's breaks by seed: {string.Join("; ", b0.Select((s, i) => $"{i + 1}: {s}"))}");
        Say($"  with -reef-passes, every seed: {string.Join(" and ", passes[0].grown.Breaks.Select(b => $"{b:0}"))}");
    }

    static float Median(List<float> xs)
    {
        if (xs.Count == 0) return float.NaN;
        var s = xs.OrderBy(x => x).ToList();
        return s.Count % 2 == 1 ? s[s.Count / 2] : 0.5f * (s[s.Count / 2 - 1] + s[s.Count / 2]);
    }

    static List<Made> MadeIslands(int most)
    {
        Say("");
        Say("MADE ISLANDS (worlds 1 to 5, each island with a reef whose recipe wants a river: wetness 0.7 or more and peak 45 m or more; settled with no great site)");
        var made = new List<Made>();
        int reefed = 0, wanting = 0;
        foreach (int world in Worlds)
        {
            var all = IslandLayout.All(world).Where(p => !p.recipe.Grown && p.recipe.reef != ReefKind.None).ToList();
            reefed += all.Count;
            foreach (var p in all.OrderBy(x => Seeded.Unit(world, x.key, 1234 + x.k)))
            {
                if (made.Count(m => m.world == world) >= most / Worlds.Length) break;
                if (p.recipe.wetness < IslandMaker.RiverWetness || p.recipe.peak < IslandMaker.RiverPeak) continue;
                wanting++;
                ReefPasses.On = false;
                double from = Spent();
                var shape = IslandMaker.Fitted(p.recipe, out _);
                if (shape.recipe.reef == ReefKind.None) continue;
                IslandMaker.Settle(shape, SiteGrant.None);
                double ms = Spent() - from;
                if (shape.rivers.Count == 0) continue;
                var river = shape.rivers[0];
                var m = new Made { world = world, placed = p, shape = shape, ms = ms };
                var line = RiverLine(shape);
                m.mouth = line[^1];
                m.faces = shape.ReefOffMouth(line, out m.reefAt);
                float from2 = shape.recipe.Reach;
                m.landingsBefore = IslandCheck.Landings(shape).Count;
                m.arcBefore = IslandCheck.Landings(shape).Sum(l => l.arc);
                m.throughBefore = m.faces && IslandCheck.Landable(shape.Height, q => shape.GroundAt(q), IslandShape.Compass(IslandShape.Bearing(m.reefAt)), from2, out _);
                ReefPasses.On = true;
                from = Spent();
                var after = IslandMaker.Fitted(p.recipe, out _);
                IslandMaker.Settle(after, SiteGrant.None);
                m.msOn = Spent() - from;
                m.after = after;
                m.pass = after.riverPass;
                m.landingsAfter = IslandCheck.Landings(after).Count;
                m.arcAfter = IslandCheck.Landings(after).Sum(l => l.arc);
                m.throughAfter = m.faces && IslandCheck.Landable(after.Height, q => after.GroundAt(q), IslandShape.Compass(IslandShape.Bearing(m.reefAt)), from2, out _);
                ReefPasses.On = false;
                made.Add(m);
            }
        }
        Say($"  {reefed} islands with a reef in the five worlds; {made.Count} of those taken (wanting a river and given one) are measured");
        int faces = made.Count(m => m.faces), passed = made.Count(m => !float.IsNaN(m.pass));
        var off = made.Select(m => Mathf.Abs(Mathf.DeltaAngle(m.shape.beachBearings[0], IslandShape.Bearing(m.mouth)))).ToList();
        var offM = made.Select(m => Mathf.Abs(Mathf.DeltaAngle(m.shape.beachBearings[0], IslandShape.Bearing(m.mouth))) * Mathf.Deg2Rad * m.mouth.magnitude).ToList();
        Say($"  today: the reef's one gap (at the first beach) against the river's mouth: median {Median(off):0} degrees apart ({Median(offM):0} m round the shore), within 20 degrees on {off.Count(x => x <= 20f)} of {made.Count}");
        Say($"  the river's mouth faces the reef across the lagoon (and not the gap already) on {faces} of {made.Count}; the ones that do not: {string.Join(", ", made.Where(m => !m.faces).GroupBy(m => Why(m)).Select(g => $"{g.Count()} {g.Key}"))}");
        Say($"  with -reef-passes: a second gap off the mouth on {passed} of {made.Count}; through it a boat comes in to a landing (IslandCheck's ray on the pass's bearing) on {made.Count(m => m.throughAfter)} of {faces} facing (today {made.Count(m => m.throughBefore)})");
        Say($"  landings: {made.Sum(m => m.landingsBefore)} today, {made.Sum(m => m.landingsAfter)} with the passes; islands with more: {made.Count(m => m.landingsAfter > m.landingsBefore)}, with fewer: {made.Count(m => m.landingsAfter < m.landingsBefore)}; the shore a boat can land on, the landings' arcs summed: {made.Sum(m => m.arcBefore):0} degrees today, {made.Sum(m => m.arcAfter):0} with the passes");
        foreach (var m in made.Where(m => m.faces && float.IsNaN(m.pass)))
        {
            m.after.riverPass = IslandShape.Bearing(m.reefAt);
            IslandCheck.Fit(m.after, out var faults);
            m.after.riverPass = float.NaN;
            Say($"    refused on world {m.world} ({m.placed.i}, {m.placed.j}): {(faults.Count == 0 ? "the island maker's own river differs from the one measured here" : string.Join("; ", faults))}");
        }
        Say($"  fitting and settling an island: {made.Average(m => m.ms):0} ms today, {made.Average(m => m.msOn):0} ms with -reef-passes");
        foreach (var m in made.Where(m => m.faces)) Say($"    world {m.world} ({m.placed.i}, {m.placed.j}) {m.shape.recipe.biome.id} {m.shape.recipe.reef}: the gap at {m.shape.beachBearings[0]:0}, the mouth at {IslandShape.Bearing(m.mouth):0}, the pass {(float.IsNaN(m.pass) ? "refused" : $"at {m.pass:0}")}, {(m.reefAt - m.mouth).magnitude:0} m out, the mouth {m.mouth.magnitude:0} m from the middle; landings {m.landingsBefore} to {m.landingsAfter}");
        return made;
    }

    static string Why(Made m)
    {
        var line = RiverLine(m.shape);
        var outward = (line[^1] - line[Mathf.Max(0, line.Count - 1 - IslandShape.PassBack)]).normalized;
        for (float d = 0f; d <= IslandShape.PassLook; d += IslandShape.PassStep)
        {
            var p = line[^1] + outward * d;
            m.shape.Natural(p, out float inland, out _);
            if (inland > 0f && d > IslandShape.PassStep * 4f) return "run onto land again";
            if (m.shape.ReefAt(p, inland) > 0f) return "lie by the gap already";
        }
        return "look out through no reef";
    }

    static List<Vector2> RiverLine(IslandShape shape) => shape.rivers[0].plan.river.ConvertAll(r => r.at);

    static void HomePictures(string folder, Home today, Home passes)
    {
        var g = today.grown;
        float half = 1100f, step = 4f;
        foreach (var (name, h) in new[] { ("home-today.png", today), ("home-passes.png", passes) })
        {
            var gg = h.grown;
            int n = (int)(2f * half / step);
            var pic = new Picture(n, n);
            for (int j = 0; j < n; j++)
                for (int i = 0; i < n; i++)
                {
                    var p = g.centre + new Vector2(-half + i * step, half - j * step);
                    float ht = gg.Grown(p, out float coral, out _, out _, true, true);
                    Paint(pic, i, j, ht, coral);
                }
            foreach (var s in gg.streams)
            {
                foreach (var q in s.at) Dot(pic, g.centre, half, step, q, 0, 0.2f, 0.4f, 1f);
                Dot(pic, g.centre, half, step, s.mouth, 4, 1f, 0.2f, 0.2f);
            }
            foreach (float b in gg.Breaks) Dot(pic, g.centre, half, step, OnTheReef(gg, b, 40f), 6, 1f, 0.9f, 0.1f);
            Dot(pic, g.centre, half, step, gg.gapOut, 6, 1f, 1f, 1f);
            pic.Save(Path.Combine(folder, name));
        }
        int k = 0;
        foreach (float b in passes.grown.Breaks)
        {
            k++;
            var at = OnTheReef(passes.grown, b, 0f);
            foreach (var (tag, h) in new[] { ("today", today), ("passes", passes) })
            {
                const float close = 160f, fine = 0.5f;
                int n = (int)(2f * close / fine);
                var pic = new Picture(n, n);
                for (int j = 0; j < n; j++)
                    for (int i = 0; i < n; i++)
                    {
                        var p = at + new Vector2(-close + i * fine, close - j * fine);
                        float ht = h.grown.Grown(p, out float coral, out _, out _, true, true);
                        Paint(pic, i, j, ht, coral);
                    }
                pic.Save(Path.Combine(folder, $"home-pass-{k}-{tag}.png"));
            }
        }
    }

    static Vector2 OnTheReef(GrownHome g, float bearing, float beyond)
    {
        float a = (bearing + Mathf.Atan2(g.along.y, g.along.x) * Mathf.Rad2Deg) * Mathf.Deg2Rad;
        var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
        for (float r = 200f; r < 2000f; r += 1f)
            if (g.Height(g.centre + way * r) < 0f && g.ReefLine(g.centre + way * r) >= 0f) return g.centre + way * (r + beyond);
        return g.centre;
    }

    static void Dot(Picture pic, Vector2 centre, float half, float step, Vector2 p, int r, float cr, float cg, float cb) => pic.Dot((int)((p.x - centre.x + half) / step), (int)((half - (p.y - centre.y)) / step), r, cr, cg, cb);

    static void Paint(Picture pic, int i, int j, float h, float coral)
    {
        if (h > 0f)
        {
            float t = Mathf.Clamp01(h / 300f);
            if (h < 2f) pic.Set(i, j, 0.93f, 0.87f, 0.65f);
            else pic.Set(i, j, 0.25f + 0.45f * t, 0.5f + 0.25f * t, 0.22f + 0.4f * t);
            return;
        }
        float d = Mathf.Clamp01(-h / 30f);
        float r = Mathf.Lerp(0.45f, 0.02f, d), gr = Mathf.Lerp(0.85f, 0.18f, d), b = Mathf.Lerp(0.85f, 0.45f, d);
        if (coral > 0.3f && h > Shallow) { r = 0.95f; gr = 0.72f; b = 0.62f; }
        pic.Set(i, j, r, gr, b);
    }

    static void MadePictures(string folder, List<Made> made)
    {
        var shown = made.Where(m => !float.IsNaN(m.pass)).Take(3).ToList();
        int k = 0;
        foreach (var m in shown)
        {
            k++;
            float half = m.shape.recipe.Reach, step = Mathf.Max(1f, 2f * half / 500f);
            foreach (var (tag, shape) in new[] { ("today", m.shape), ("passes", m.after) })
            {
                int n = (int)(2f * half / step);
                var pic = new Picture(n, n);
                for (int j = 0; j < n; j++)
                    for (int i = 0; i < n; i++)
                    {
                        var p = new Vector2(-half + i * step, half - j * step);
                        float h = shape.Height(p, out float inland, out _);
                        float reef = shape.ReefAt(p, inland);
                        if (shape.GroundAt(p) == IslandGround.River) { pic.Set(i, j, 0.2f, 0.4f, 1f); continue; }
                        Paint(pic, i, j, h, reef);
                    }
                Dot(pic, Vector2.zero, half, step, m.mouth, 3, 1f, 0.2f, 0.2f);
                pic.Save(Path.Combine(folder, $"made-{k}-{tag}.png"));
            }
        }
    }
}
