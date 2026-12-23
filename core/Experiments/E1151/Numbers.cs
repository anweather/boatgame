// The numbers of experiment #1151 on seeds 1 to 20: each stream's calm water today and stepped by the bar's three clauses, its drops and runs, and the checks that must hold (the bed never rises, the water no higher than today's nor over its banks, the falls and the sea met where they are, no ground through the water), with every place its edge still stands over the bank listed beside today's.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Numbers
{
    public const float LongRun = 5f, OverBy = 0.05f, Beside = 0.8f;

    sealed class Told
    {
        public string stream;
        public int seed;
        public float metres, calmWas, calmNow, longWas, longNow, eyesWas, eyesNow, longestWas, longestNow;
        public int runsNow;
        public float rise, higher, overWas, overNow, overMostWas, overMostNow, endUp, endDown, pokes, pokesMost;
    }

    public static void Run(string folder, int seeds)
    {
        Directory.CreateDirectory(folder);
        var all = new List<Told>();
        var drops = new List<(string stream, float height, float spacing, float valley, float run, float slope)>();
        var unheld = new List<string>();
        foreach (string which in new[] { "forest", "home" })
            for (int seed = 1; seed <= seeds; seed++)
            {
                var plan = Program.Island(which, seed);
                var was = new Water(Program.Raised(plan, seed, false));
                var now = new Water(Program.Raised(plan, seed, true));
                var stretches = SteppedStreams.Of(plan);
                foreach (var (name, lines) in Named(which, plan, now))
                {
                    all.Add(Tell(name, seed, lines, was, now, stretches));
                    if (name != "the forest's, below its falls") Unheld(unheld, name, seed, lines, was, now, stretches);
                }
                for (int l = 0; l < stretches.Count; l++)
                {
                    var s = stretches[l];
                    string name = Named(which, plan, now).First(x => x.lines.Contains(l)).name;
                    for (int i = 0; i < s.drops.Count; i++)
                        drops.Add((name, s.drops[i].height, s.runs[i].to - s.drops[i].lip, (s.Today(s.drops[i].lip) - s.Today(s.runs[i].to)) / (s.runs[i].to - s.drops[i].lip), s.runs[i].Long, s.runs[i].slope));
                }
                Console.WriteLine($"{which} {seed} done");
            }
        var said = new List<string>();
        void Say(string line)
        {
            said.Add(line);
            Console.WriteLine(line);
        }
        Say($"seeds 1 to {seeds}; every range is the least and the most over them");
        Say("");
        Say("| stream | metres of water | calm, today -> stepped | in runs of 5 m or more, share of the calm | in runs of 5 m or more, share of the stream | the longest run m | eyes that see calm water 5 degrees tall |");
        Say("|---|---|---|---|---|---|---|");
        foreach (var g in all.GroupBy(t => t.stream))
            Say($"| {g.Key} | {Range(g, t => t.metres, "0")} | {Range(g, t => t.calmWas / t.metres * 100f, "0")}% -> {Range(g, t => t.calmNow / t.metres * 100f, "0")}% | {Range(g, t => t.longWas / Mathf.Max(t.calmWas, 1e-3f) * 100f, "0")}% -> {Range(g, t => t.longNow / Mathf.Max(t.calmNow, 1e-3f) * 100f, "0")}% | {Range(g, t => t.longWas / t.metres * 100f, "0")}% -> {Range(g, t => t.longNow / t.metres * 100f, "0")}% | {Range(g, t => t.longestWas, "0")} -> {Range(g, t => t.longestNow, "0")} | {Range(g, t => t.eyesWas * 100f, "0")}% -> {Range(g, t => t.eyesNow * 100f, "0")}% |");
        Say("");
        Say("| stream | the level's most rise m | most over today's level m | where it steps, the water's edge over its bank by 5 cm or more, share of the length, today -> stepped | the most over it m | off today's level at its ends m, up, down | where it steps, ground through the water, share of its middle, the most m |");
        Say("|---|---|---|---|---|---|---|");
        foreach (var g in all.GroupBy(t => t.stream))
            Say($"| {g.Key} | {g.Max(t => t.rise):0.000} | {g.Max(t => t.higher):0.000} | {Range(g, t => t.overWas * 100f, "0")}% -> {Range(g, t => t.overNow * 100f, "0")}% | {g.Max(t => t.overMostWas):0.00} -> {g.Max(t => t.overMostNow):0.00} | {g.Max(t => t.endUp):0.000}, {g.Max(t => t.endDown):0.000} | {Range(g, t => t.pokes * 100f, "0.0")}%, {g.Max(t => t.pokesMost):0.00} |");
        Say("");
        Say($"where the stepped water's edge still stands 5 cm or more over its bank, {unheld.Count} places in all:");
        Say("");
        Say("| stream | seed | m along its stretch, from, to | the most over m | today's water there, the most over m |");
        Say("|---|---|---|---|---|");
        foreach (string place in unheld) Say(place);
        Say("");
        Say("| stream | valley's fall | drops | their height m, mean, least, most | lip to lip m, mean | in stream widths | the runs' fall in 100, mean, most | (height / spacing) / valley |");
        Say("|---|---|---|---|---|---|---|---|");
        foreach (var g in drops.GroupBy(d => d.stream))
            foreach (var (name, from, to) in new[] { ("under 5%", 0f, 0.05f), ("5 to 10%", 0.05f, 0.1f), ("10 to 20%", 0.1f, 0.2f), ("over 20%", 0.2f, 9f) })
            {
                var d = g.Where(x => x.valley >= from && x.valley < to).ToList();
                if (d.Count == 0) continue;
                Say($"| {g.Key} | {name} | {d.Count / (float)seeds:0.0} a seed | {d.Average(x => x.height):0.00}, {d.Min(x => x.height):0.00}, {d.Max(x => x.height):0.00} | {d.Average(x => x.spacing):0.0} | {d.Average(x => x.spacing) / (2f * FallsShape.StreamWide):0.0} | {d.Average(x => x.slope) * 100f:0.00}, {d.Max(x => x.slope) * 100f:0.00} | {d.Average(x => x.height / x.spacing / Mathf.Max(x.valley, 1e-3f)):0.00} |");
            }
        Say("");
        Say("| island | stones in its stream | standing out of the water, today -> stepped | drowned by the steps | hanging over the water, today -> stepped | standing out of calm water, today -> stepped | palms in the water today | things left hanging by over 0.1 m |");
        Say("|---|---|---|---|---|---|---|---|");
        foreach (string which in new[] { "forest", "home" })
        {
            var counts = Enumerable.Range(1, seeds).Select(seed => Standing.Count(which, seed)).ToList();
            string Of(Func<Standing.Counted, int> of) => counts.Min(of) == counts.Max(of) ? $"{counts.Min(of)}" : $"{counts.Min(of)} to {counts.Max(of)}";
            Say($"| {which} | {Of(c => c.stones)} | {Of(c => c.outWas)} -> {Of(c => c.outNow)} | {Of(c => c.drowned)} | {Of(c => c.hangingWas)} -> {Of(c => c.hanging)} | {Of(c => c.calmWas)} -> {Of(c => c.calmNow)} | {Of(c => c.palmsInWater)} | {Of(c => c.hung)} |");
        }
        File.WriteAllLines(Path.Combine(folder, "run.txt"), said);
    }

    static List<(string name, List<int> lines)> Named(string which, IslandPlan plan, Water w)
    {
        var named = new List<(string, List<int>)>();
        if (which == "forest")
        {
            named.Add(("the forest's, spring to sea", Enumerable.Range(0, w.lines.Count).ToList()));
            named.Add(("the forest's, below its falls", new List<int> { w.lines.Count - 1 }));
            return named;
        }
        var g = plan.Grown;
        for (int k = 0; k < g.streams.Count; k++)
        {
            var on = Enumerable.Range(0, w.lines.Count).Where(l => g.streams.Select((s, i) => (i, d: Nearest(s, w.lines[l][w.lines[l].Length / 2].at))).OrderBy(x => x.d).First().i == k).ToList();
            named.Add(($"home's {(g.streams[k] == g.falls ? "first, with the falls" : k == 1 ? "second" : "third")}", on));
        }
        return named;
    }

    static float Nearest(GrownStream s, Vector2 at) => s.at.Min(p => (p - at).magnitude);

    static Told Tell(string name, int seed, List<int> lines, Water was, Water now, IReadOnlyList<SteppedStream> stretches)
    {
        var t = new Told { stream = name, seed = seed };
        float Metres(Water w) => lines.Sum(l => w.lines[l].Count(h => h.y > 0f) * Water.Every);
        t.metres = Metres(was);
        t.calmWas = was.calm.Where(c => lines.Contains(c.line)).Sum(c => c.Long);
        t.calmNow = now.calm.Where(c => lines.Contains(c.line)).Sum(c => c.Long);
        t.longWas = was.calm.Where(c => lines.Contains(c.line) && c.Long >= LongRun).Sum(c => c.Long);
        t.longNow = now.calm.Where(c => lines.Contains(c.line) && c.Long >= LongRun).Sum(c => c.Long);
        t.longestWas = was.calm.Where(c => lines.Contains(c.line)).Select(c => c.Long).DefaultIfEmpty(0f).Max();
        t.longestNow = now.calm.Where(c => lines.Contains(c.line)).Select(c => c.Long).DefaultIfEmpty(0f).Max();
        t.eyesWas = Seeing(was, lines);
        t.eyesNow = Seeing(now, lines);
        foreach (int l in lines)
        {
            var a = was.lines[l];
            var b = now.lines[l];
            var s = stretches[l];
            for (int i = 1; i < s.points.Count; i++) t.rise = Mathf.Max(t.rise, s.points[i].level - s.points[i - 1].level);
            foreach (var p in s.points) t.higher = Mathf.Max(t.higher, p.level - s.Today(p.along));
            t.endUp = Mathf.Max(t.endUp, Mathf.Abs(s.points[0].level - s.Today(s.From)));
            t.endDown = Mathf.Max(t.endDown, Mathf.Abs(s.points[^1].level - s.Today(s.To)));
        }
        Over(was, lines, stretches, out t.overWas, out t.overMostWas, out _, out _);
        Over(now, lines, stretches, out t.overNow, out t.overMostNow, out t.pokes, out t.pokesMost);
        return t;
    }

    static float Seeing(Water w, List<int> lines)
    {
        int seen = 0, all = 0;
        foreach (int l in lines)
        {
            float to = w.lines[l].Last(h => h.y > 0f).along;
            foreach (var look in Eyes.Along(w, l, 0f, to))
            {
                all++;
                if (look.tallest >= Eyes.Seen) seen++;
            }
        }
        return seen / (float)Mathf.Max(all, 1);
    }

    static void Over(Water w, List<int> lines, IReadOnlyList<SteppedStream> stretches, out float share, out float most, out float pokes, out float pokesMost)
    {
        int over = 0, all = 0, poked = 0, middles = 0;
        most = pokesMost = 0f;
        foreach (int l in lines)
            for (int i = 0; i < w.lines[l].Length; i++)
            {
                var h = w.lines[l][i];
                if (!Steps(h, stretches[l])) continue;
                all++;
                float worst = Mathf.Max(0f, OverItsBank(w, h));
                if (worst > OverBy) over++;
                most = Mathf.Max(most, worst);
                for (int c = -2; c <= 2; c++)
                {
                    middles++;
                    float up = w.Drawn(h.at + h.side * (c * 0.35f * h.half)) - h.y;
                    if (up > 0f) poked++;
                    pokesMost = Mathf.Max(pokesMost, up);
                }
            }
        share = over / (float)Mathf.Max(all, 1);
        pokes = poked / (float)Mathf.Max(middles, 1);
    }

    static bool Steps(Water.Here h, SteppedStream s) => h.y > 0f && s.Any && s.Here(Mathf.Min(s.From + h.along, s.To)).stepped;

    static float OverItsBank(Water w, Water.Here h)
    {
        float worst = float.MinValue;
        for (int c = -1; c <= 1; c += 2)
        {
            float bank = float.MinValue;
            for (float q = h.half; q < h.half + Beside; q += 0.2f) bank = Mathf.Max(bank, w.Drawn(h.at + h.side * (c * q)));
            worst = Mathf.Max(worst, h.y - bank);
        }
        return worst;
    }

    static void Unheld(List<string> into, string name, int seed, List<int> lines, Water was, Water now, IReadOnlyList<SteppedStream> stretches)
    {
        foreach (int l in lines)
        {
            int from = -1;
            for (int i = 0; i <= now.lines[l].Length; i++)
            {
                bool loose = i < now.lines[l].Length && Steps(now.lines[l][i], stretches[l]) && OverItsBank(now, now.lines[l][i]) > OverBy;
                if (loose && from < 0) from = i;
                if (loose || from < 0) continue;
                var place = now.lines[l].Skip(from).Take(i - from).ToList();
                float most = place.Max(h => OverItsBank(now, h)), today = place.Max(h => OverItsBank(was, was.lines[l].OrderBy(p => (p.at - h.at).sqrMagnitude).First()));
                into.Add($"| {name} | {seed} | {place[0].along:0.0}, {place[^1].along:0.0} | {most:0.00} | {today:0.00} |");
                from = -1;
            }
        }
    }

    static string Range(IEnumerable<Told> all, Func<Told, float> of, string how)
    {
        float least = all.Min(of), most = all.Max(of);
        return least.ToString(how) == most.ToString(how) ? least.ToString(how) : $"{least.ToString(how)} to {most.ToString(how)}";
    }
}
