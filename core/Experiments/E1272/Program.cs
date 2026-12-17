// Experiment #1272: sailing straight lines over the made world's layout at a raft's and a ship's pace, how often a new island comes into sight, how long the blanks with nothing new run, and whether every island's landing and summit shows another island. dotnet run --project core/Experiments/E1272 -c Release -- <folder> [seeds]
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Program
{
    public const float DeckHeight = 2.5f, StandingEye = 1.7f, Arrived = 300f, RandomLineMetres = 30000f, EdgeOfTheWorld = 2000f;
    public const int RandomLines = 300, TargetsAnIsland = 6, LongBlank = 15, VeryLongBlank = 30;

    static readonly (string name, float perMinute)[] Paces =
    {
        ("raft, hurried", 22000f / 59f),
        ("ship, hurried", 21300f / 36f),
        ("raft, at the helm", 22000f / (6.7f * 60f)),
        ("ship, at the helm", 21300f / (4.0f * 60f)),
    };

    public const float StandsOut = 0.0087f, ShowsTall = 0.0035f;

    static readonly (string name, float reach, float widest)[] Airs = { ("clear", Air.ClearReach, Horizon.Widest), ("damp", Air.DampReach, Horizon.Widest), ("clear, standing out", Air.ClearReach, StandsOut) };

    static readonly Seascape[] Seas = { Seascape.Open, Seascape.Scattered, Seascape.Archipelago };

    sealed class Isle
    {
        public int n;
        public PlacedIsland placed;
        public Horizon.Spot spot;
        public Vector2 landing;
        public float summitEye;
        public readonly int[] fromSummit = new int[3], fromLanding = new int[3];
        public int nearest = -1;
        public float nearestEdge = float.MaxValue;
    }

    sealed class Line
    {
        public readonly List<(Seascape sea, int count)> inSight = new();
        public readonly List<(Seascape sea, int minutes)> gaps = new();
        public readonly List<(Seascape sea, int minutes)> blanks = new();
        public readonly List<(Seascape sea, int count)> news = new();
        public Seascape startSea;
        public int longest;
    }

    sealed class Tally
    {
        public readonly List<int> inSight = new(), gaps = new(), longest = new();
        public int news, minutes, lines, inLongBlanks, inVeryLongBlanks;

        public void Add(Line l, Seascape only)
        {
            foreach (var (sea, c) in l.inSight) if (sea == only) { inSight.Add(c); minutes++; }
            foreach (var (sea, g) in l.gaps) if (sea == only) gaps.Add(g);
            foreach (var (sea, c) in l.news) if (sea == only) news += c;
            foreach (var (sea, b) in l.blanks)
                if (sea == only)
                {
                    if (b >= LongBlank) inLongBlanks += b;
                    if (b >= VeryLongBlank) inVeryLongBlanks += b;
                }
            if (l.startSea == only) { longest.Add(l.longest); lines++; }
        }
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1272";
        var seeds = args.Length > 1 ? args[1].Split(',').Select(int.Parse).ToArray() : new[] { 1, 2, 3 };
        Directory.CreateDirectory(folder);
        var log = new StringWriter();
        void Say(string s)
        {
            Console.WriteLine(s);
            log.WriteLine(s);
        }

        var worlds = seeds.ToDictionary(s => s, Isles);
        var tallies = new Dictionary<(string kind, int pace, int air, int seed, Seascape sea), Tally>();
        foreach (int seed in seeds)
            for (int pace = 0; pace < Paces.Length; pace++)
                for (int air = 0; air < Airs.Length; air++)
                {
                    var isles = worlds[seed];
                    foreach (var (kind, lines) in new[] { ("island to island", IslandLines(seed, isles, Paces[pace].perMinute, Airs[air].reach, Airs[air].widest)), ("random headings", RandomHeadings(seed, isles, Paces[pace].perMinute, Airs[air].reach, Airs[air].widest)) })
                        foreach (var sea in Seas)
                        {
                            var t = new Tally();
                            foreach (var l in lines) t.Add(l, sea);
                            tallies[(kind, pace, air, seed, sea)] = t;
                        }
                }

        Say($"# #1272: islands coming into sight, seeds {string.Join(", ", seeds)}");
        Say("");
        Say($"The made world's layout (`IslandLayout.All`, the hand-made islands left out as the census leaves them), the census's rules (`Horizon`): over the curve of a {Horizon.WorldRadius / 1000f:0} km world, through clear air ({Air.ClearReach / 1000f:0} km reach, seen to {Air.ClearReach * Mathf.Log(5f) / 1000f:0} km) or damp ({Air.DampReach / 1000f:0} km, seen to {Air.DampReach * Mathf.Log(5f) / 1000f:0} km), over 0.1 degree wide. The deck's eye {DeckHeight} m; the summit's the island's peak (and its trees' 16 m where it grows them, as the census's top) plus {StandingEye} m, at its middle.");
        Say("");
        foreach (int seed in seeds)
        {
            var isles = worlds[seed];
            Say($"Seed {seed}: {isles.Count} islands, {string.Join(", ", Seas.Select(s => $"{isles.Count(i => i.placed.sea == s)} {Name(s)}"))}.");
        }
        Say("");
        Say("The paces, in metres a minute: hurried is a minute of play with the crew seated (W16's in-play passage to the first city: the raft 22 km in 59 minutes, the ship 21.3 km in 36), at the helm a minute of the world's own time (the raft 6.7 hours, the ship 4.0 for the same).");
        foreach (var (name, perMinute) in Paces) Say($"- {name}: {perMinute:0} m");
        Say("");
        Say($"Lines: from each island's landing toward the {TargetsAnIsland} nearest islands its summit shows in that air, until {Arrived:0} m off it or aground on another; and {RandomLines} random headings a seed from random points at sea, {RandomLineMetres / 1000f:0} km or till aground or the world's north or south edge. Sampled a minute at a time; an island new to the line is one not in sight at its first minute nor seen since on it.");
        Say("");
        Say($"\"Clear, standing out\" counts only an island in clear air over {StandsOut * Mathf.Rad2Deg:0.0} degree wide (about 15 pixels at 1440p, where the census's 0.1 degree is 3) whose part over the curve stands over {ShowsTall * Mathf.Rad2Deg:0.0} degree tall (about 6 pixels): one a player would pick out without looking for it.");
        Say("");

        foreach (var kind in new[] { "random headings", "island to island" })
        {
            Say($"## Sailing, {kind}, the three seeds together");
            Say("");
            Say($"| boat | air | seascape | lines | minutes sailed | new islands an hour | minutes between new islands, median | longest tenth from | in sight at once, median (tenth to ninth tenth) | none in sight | minutes in blanks of {LongBlank}+ min | in blanks of {VeryLongBlank}+ min | longest blank on a line, median |");
            Say("|---|---|---|---|---|---|---|---|---|---|---|---|---|");
            for (int pace = 0; pace < Paces.Length; pace++)
                for (int air = 0; air < Airs.Length; air++)
                    foreach (var sea in Seas)
                    {
                        var t = Join(seeds.Select(s => tallies[(kind, pace, air, s, sea)]));
                        Say(Row(Paces[pace].name, Airs[air].name, sea, t));
                    }
            Say("");
        }

        Say("## Seed by seed: the raft hurried, random headings, clear air");
        Say("");
        Say($"| seed | seascape | lines | minutes sailed | new islands an hour | minutes between, median | longest tenth from | in sight, median (tenth to ninth tenth) | none in sight | in blanks of {LongBlank}+ min | in blanks of {VeryLongBlank}+ min | longest blank on a line, median |");
        Say("|---|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (int seed in seeds)
            foreach (var sea in Seas)
            {
                var row = Row("", "", sea, tallies[("random headings", 0, 0, seed, sea)]);
                Say($"| {seed} " + row.Substring(row.IndexOf('|', row.IndexOf('|', 1) + 1)));
            }
        Say("");

        Say("## From each island: other islands in sight");
        Say("");
        Say("| seed | seascape | islands | " + string.Join(" | ", Airs.Select(a => $"from the summit, {a.name}: none | median")) + " | " + string.Join(" | ", Airs.Select(a => $"from the landing's deck, {a.name}: none | median")) + " |");
        Say("|---|---|---|" + string.Concat(Enumerable.Repeat("---|---|", Airs.Length * 2)));
        foreach (int seed in seeds.Append(0))
        {
            var isles = seed == 0 ? worlds.Values.SelectMany(w => w).ToList() : worlds[seed];
            foreach (var sea in Seas)
            {
                var some = isles.Where(i => i.placed.sea == sea).ToList();
                if (some.Count == 0) continue;
                string None(Func<Isle, int> f) => $"{some.Count(i => f(i) == 0)} ({100f * some.Count(i => f(i) == 0) / some.Count:0}%)";
                string Median(Func<Isle, int> f) => $"{Pct(some.Select(f).ToList(), 0.5f)}";
                var cells = Enumerable.Range(0, Airs.Length).Select(a => $"{None(i => i.fromSummit[a])} | {Median(i => i.fromSummit[a])}").Concat(Enumerable.Range(0, Airs.Length).Select(a => $"{None(i => i.fromLanding[a])} | {Median(i => i.fromLanding[a])}"));
                Say($"| {(seed == 0 ? "all three" : seed.ToString())} | {Name(sea)} | {some.Count} | {string.Join(" | ", cells)} |");
            }
        }
        Say("");

        Say("## The islands whose summit or landing shows no other island");
        Say("");
        Say("By scale, the three seeds together:");
        Say("");
        Say("| scale | islands | " + string.Join(" | ", Airs.Select(a => $"summit shows none, {a.name}")) + " | " + string.Join(" | ", Airs.Select(a => $"landing shows none, {a.name}")) + " |");
        Say("|---|---|" + string.Concat(Enumerable.Repeat("---|", Airs.Length * 2)));
        var every = worlds.Values.SelectMany(w => w).ToList();
        foreach (var scale in every.Select(i => i.placed.recipe.scale).Distinct().OrderBy(s => s))
        {
            var some = every.Where(i => i.placed.recipe.scale == scale).ToList();
            Say($"| {scale} | {some.Count} | {string.Join(" | ", Enumerable.Range(0, Airs.Length).Select(a => some.Count(i => i.fromSummit[a] == 0)))} | {string.Join(" | ", Enumerable.Range(0, Airs.Length).Select(a => some.Count(i => i.fromLanding[a] == 0)))} |");
        }
        Say("");
        Say("Each island whose summit shows none in some air, or whose landing shows none in clear air, and its nearest island (edge to edge), with the rule that hides that one:");
        Say("");
        Say("| seed | seascape | island | summit eye m | summit sees, clear / damp / standing out | landing sees, clear | nearest island | its edge km off | its top m | from the summit in damp air | from the landing in clear air |");
        Say("|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (int seed in seeds)
            foreach (var i in worlds[seed].Where(i => i.fromSummit.Any(c => c == 0) || i.fromLanding[0] == 0).OrderBy(i => i.placed.sea))
            {
                var o = worlds[seed][i.nearest];
                Say($"| {seed} | {Name(i.placed.sea)} | {i.placed.recipe.biome.name}, {i.placed.recipe.scale} {i.placed.recipe.form} | {i.summitEye:0} | {string.Join(" / ", i.fromSummit)} | {i.fromLanding[0]} | {o.placed.recipe.biome.name}, {o.placed.recipe.scale} | {i.nearestEdge / 1000f:0.0} | {o.spot.top:0} | {Hides(i.spot.at, i.summitEye, o.spot, Air.DampReach, Horizon.Widest) ?? "seen"} | {Hides(i.landing, DeckHeight, o.spot, Air.ClearReach, Horizon.Widest) ?? "seen"} |");
            }
        Say("");

        File.WriteAllText(Path.Combine(folder, "numbers.md"), log.ToString());
        Chart(worlds[seeds[0]], seeds[0], Path.Combine(folder, $"chart-seed{seeds[0]}.png"));
    }

    static string Name(Seascape s) => s == Seascape.Open ? "open ocean" : s == Seascape.Scattered ? "scattered seas" : "archipelago";

    static Tally Join(IEnumerable<Tally> parts)
    {
        var t = new Tally();
        foreach (var p in parts)
        {
            t.inSight.AddRange(p.inSight);
            t.gaps.AddRange(p.gaps);
            t.longest.AddRange(p.longest);
            t.news += p.news;
            t.minutes += p.minutes;
            t.lines += p.lines;
            t.inLongBlanks += p.inLongBlanks;
            t.inVeryLongBlanks += p.inVeryLongBlanks;
        }
        return t;
    }

    static string Row(string boat, string air, Seascape sea, Tally t)
    {
        if (t.minutes == 0) return $"| {boat} | {air} | {Name(sea)} | {t.lines} | 0 | | | | | | | | |";
        string Share(int m) => $"{100f * m / t.minutes:0}%";
        return $"| {boat} | {air} | {Name(sea)} | {t.lines} | {t.minutes} | {60f * t.news / t.minutes:0.0} | {Pct(t.gaps, 0.5f)} | {Pct(t.gaps, 0.9f)} | {Pct(t.inSight, 0.5f)} ({Pct(t.inSight, 0.1f)} to {Pct(t.inSight, 0.9f)}) | {Share(t.inSight.Count(c => c == 0))} | {Share(t.inLongBlanks)} | {Share(t.inVeryLongBlanks)} | {Pct(t.longest, 0.5f)} |";
    }

    static string Pct(List<int> values, float q)
    {
        if (values.Count == 0) return "-";
        var sorted = values.OrderBy(v => v).ToList();
        return sorted[(int)(q * (sorted.Count - 1))].ToString();
    }

    static List<Isle> Isles(int seed)
    {
        var placed = IslandLayout.All(seed, Horizon.Avoid(seed));
        var spots = Horizon.Spots(placed);
        var isles = new List<Isle>();
        for (int n = 0; n < placed.Count; n++)
        {
            var r = placed[n].recipe;
            float bearing = r.beachBearing * Mathf.Deg2Rad;
            isles.Add(new Isle
            {
                n = n,
                placed = placed[n],
                spot = spots[n],
                landing = World.Wrap(spots[n].at + new Vector2(Mathf.Sin(bearing), Mathf.Cos(bearing)) * spots[n].width * 0.5f),
                summitEye = spots[n].top + StandingEye,
            });
        }
        Parallel.ForEach(isles, i =>
        {
            for (int air = 0; air < Airs.Length; air++)
            {
                i.fromSummit[air] = SeenFrom(isles, i.spot.at, i.summitEye, Airs[air].reach, Airs[air].widest, i.n).Count;
                i.fromLanding[air] = SeenFrom(isles, i.landing, DeckHeight, Airs[air].reach, Airs[air].widest, i.n).Count;
            }
            foreach (var o in isles)
            {
                if (o.n == i.n) continue;
                float edge = World.Distance(i.spot.at, o.spot.at) - (i.spot.width + o.spot.width) * 0.5f;
                if (edge < i.nearestEdge) (i.nearestEdge, i.nearest) = (edge, o.n);
            }
        });
        return isles;
    }

    public static bool Sees(Vector2 eye, float eyeHeight, Horizon.Spot s, float reach, float widest) => Hides(eye, eyeHeight, s, reach, widest) == null;

    static string Hides(Vector2 eye, float eyeHeight, Horizon.Spot s, float reach, float widest)
    {
        float d = Mathf.Max(1f, World.Distance(eye, s.at) - s.width * 0.5f);
        if (d > Mathf.Sqrt(2f * Horizon.WorldRadius * eyeHeight) + Mathf.Sqrt(2f * Horizon.WorldRadius * s.top)) return "the curve";
        if (d > reach * Mathf.Log(1f / Horizon.Noticed)) return "the haze";
        if (s.width / d < widest) return "too narrow";
        if (widest >= StandsOut && Shown(eyeHeight, d, s.top) / d < ShowsTall) return "too low";
        return null;
    }

    static float Shown(float eyeHeight, float d, float top)
    {
        float beyond = Mathf.Max(0f, d - Mathf.Sqrt(2f * Horizon.WorldRadius * eyeHeight));
        return top - beyond * beyond / (2f * Horizon.WorldRadius);
    }

    static List<int> SeenFrom(List<Isle> isles, Vector2 eye, float eyeHeight, float reach, float widest, int except)
    {
        var seen = new List<int>();
        foreach (var o in isles)
            if (o.n != except && Sees(eye, eyeHeight, o.spot, reach, widest)) seen.Add(o.n);
        return seen;
    }

    static Seascape SeaAt(int seed, Vector2 at)
    {
        at = World.Wrap(at);
        int i = Mathf.FloorToInt(at.x / IslandRecipe.Square + 0.5f), j = Mathf.FloorToInt(at.y / IslandRecipe.Square + 0.5f);
        return IslandLayout.SeaOf(seed, i, j);
    }

    static bool Aground(List<Isle> isles, Vector2 at, int except, float margin = 0f)
    {
        foreach (var o in isles)
            if (o.n != except && World.Distance(at, o.spot.at) < o.spot.width * 0.5f + margin) return true;
        return false;
    }

    static List<Line> IslandLines(int seed, List<Isle> isles, float perMinute, float reach, float widest)
    {
        var jobs = new List<(Isle from, Isle to)>();
        foreach (var a in isles)
            foreach (int b in SeenFrom(isles, a.spot.at, a.summitEye, reach, widest, a.n).OrderBy(b => World.Distance(a.spot.at, isles[b].spot.at)).Take(TargetsAnIsland))
                jobs.Add((a, isles[b]));
        var lines = new Line[jobs.Count];
        Parallel.For(0, jobs.Count, k =>
        {
            var (a, b) = jobs[k];
            var way = World.Offset(a.landing, b.spot.at);
            lines[k] = Sail(seed, isles, a.landing, way.normalized, way.magnitude, perMinute, reach, widest, a.n, b.n);
        });
        return lines.ToList();
    }

    static List<Line> RandomHeadings(int seed, List<Isle> isles, float perMinute, float reach, float widest)
    {
        var starts = new List<(Vector2 at, Vector2 dir)>();
        for (int k = 0; starts.Count < RandomLines && k < RandomLines * 20; k++)
        {
            var at = new Vector2(World.West + Seeded.Unit(seed, k, 201) * World.Around, World.South + EdgeOfTheWorld + Seeded.Unit(seed, k, 202) * (World.NorthSouth - 2f * EdgeOfTheWorld));
            if (Aground(isles, at, -1, 200f)) continue;
            float a = Seeded.Unit(seed, k, 203) * Mathf.PI * 2f;
            starts.Add((at, new Vector2(Mathf.Cos(a), Mathf.Sin(a))));
        }
        var lines = new Line[starts.Count];
        Parallel.For(0, starts.Count, k => lines[k] = Sail(seed, isles, starts[k].at, starts[k].dir, RandomLineMetres, perMinute, reach, widest, -1, -1));
        return lines.ToList();
    }

    static Line Sail(int seed, List<Isle> isles, Vector2 start, Vector2 dir, float most, float perMinute, float reach, float widest, int origin, int target)
    {
        var line = new Line { startSea = SeaAt(seed, start) };
        var known = new HashSet<int>();
        int lastEvent = 0, k = 0;
        var seaAtLastEvent = line.startSea;
        for (; ; k++)
        {
            float gone = k * perMinute;
            var at = World.Wrap(start + dir * gone);
            if (k > 0)
            {
                if (gone > most || at.y < World.South + EdgeOfTheWorld || at.y > World.North - EdgeOfTheWorld) break;
                if (target >= 0 && World.Distance(at, isles[target].spot.at) - isles[target].spot.width * 0.5f < Arrived) break;
                if (Aground(isles, at, origin)) break;
            }
            var sea = SeaAt(seed, at);
            var seen = SeenFrom(isles, at, DeckHeight, reach, widest, origin);
            line.inSight.Add((sea, seen.Count));
            if (k == 0)
            {
                known.UnionWith(seen);
                continue;
            }
            int fresh = seen.Count(n => known.Add(n));
            if (fresh == 0) continue;
            line.news.Add((sea, fresh));
            line.gaps.Add((seaAtLastEvent, k - lastEvent));
            line.blanks.Add((seaAtLastEvent, k - lastEvent));
            line.longest = Mathf.Max(line.longest, k - lastEvent);
            lastEvent = k;
            seaAtLastEvent = sea;
        }
        int trailing = k - 1 - lastEvent;
        if (trailing > 0)
        {
            line.blanks.Add((seaAtLastEvent, trailing));
            line.longest = Mathf.Max(line.longest, trailing);
        }
        return line;
    }

    static void Chart(List<Isle> isles, int seed, string path)
    {
        const float metresAPixel = 100f;
        int w = Mathf.RoundToInt(World.Around / metresAPixel), h = Mathf.RoundToInt(World.NorthSouth / metresAPixel);
        var pic = new Picture(w, h);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var at = new Vector2(World.West + (x + 0.5f) * metresAPixel, World.North - (y + 0.5f) * metresAPixel);
                var sea = SeaAt(seed, at);
                if (sea == Seascape.Open) pic.Set(x, y, 0.05f, 0.10f, 0.22f);
                else if (sea == Seascape.Scattered) pic.Set(x, y, 0.10f, 0.22f, 0.40f);
                else pic.Set(x, y, 0.10f, 0.34f, 0.42f);
            }
        (int x, int y) Px(Vector2 at) => (Mathf.FloorToInt((World.Wrap(at).x - World.West) / metresAPixel), Mathf.FloorToInt((World.North - at.y) / metresAPixel));
        void Ring(int cx, int cy, int r, float cr, float cg, float cb)
        {
            for (int dy = -r - 1; dy <= r + 1; dy++)
                for (int dx = -r - 1; dx <= r + 1; dx++)
                {
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (Mathf.Abs(d - r) <= 2.2f) pic.Set(cx + dx, cy + dy, cr, cg, cb);
                }
        }
        foreach (var hand in Horizon.Avoid(seed))
        {
            var (x, y) = Px(new Vector2(hand.x, hand.y));
            pic.Dot(x, y, Mathf.Max(2, Mathf.RoundToInt(hand.z / metresAPixel)), 0.55f, 0.55f, 0.55f);
        }
        foreach (var i in isles)
        {
            var (x, y) = Px(i.spot.at);
            pic.Dot(x, y, Mathf.Max(1, Mathf.RoundToInt(i.spot.width * 0.5f / metresAPixel)), 0.85f, 0.78f, 0.55f);
            if (i.fromSummit[0] == 0) Ring(x, y, 30, 1f, 0.15f, 0.15f);
            else if (i.fromSummit[1] == 0) Ring(x, y, 24, 1f, 0.6f, 0.1f);
            else if (i.fromSummit[2] == 0) Ring(x, y, 24, 0.95f, 0.3f, 0.95f);
            if (i.fromLanding[0] == 0) Ring(x, y, 16, 1f, 1f, 0.3f);
        }
        pic.Save(path);
    }
}
