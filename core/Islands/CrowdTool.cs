// The island tool's `crowd [seed:which ...] [--out <folder>]` (K33): for each city (by default the bone city of seed 13, Mawas, the bone city of seed 1, Rik, the nearest city to the start since C67, and the chalk city of seed 15, Fapa, chalk's worked example since Rik became bone) its people moment by moment (CityCrowd) on a fair game day: a picture of the city's plan with its people at noon, a dot each by pose and a line for each one's last minute of play (60 s), and a strip of eight hours across the day; counts by pose at each of the eight hours; who is out of doors at noon and at midnight and the most on one street; over the whole day at one-minute steps, everyone in the sea, in the wall, inside a building's footprint or under its eaves, and two in one place; a second apart, the largest step against each one's pace; children at play on the greens and open plots and out after dusk; the waterfront's works by the hour; at noon (K34, K35) the most before one workplace, at the big works by the water, at the other workplaces, at a home craft and at their own door; and what a call for the 300 nearest costs, and the same answer from a second making of the town; into <folder>/crowd-<theme>-seed<seed>.md and its pictures.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class CrowdTool
{
    public const int Day = 3, Calls = 600;
    public const float ViewPad = 40f, Eaves = 0.25f, SameMetres = 0.5f, ReachMetres = 400f, Grid = 16f;
    public static readonly float[] Hours = { 0f, 3f, 6f, 9f, 12f, 15f, 18f, 21f };
    public static readonly (int seed, string which)[] Chosen = { (13, "bone"), (1, "bone"), (15, "chalk") };
    public static readonly (int seed, string which)[] Evenings = { (13, "bone"), (1, "bone"), (15, "chalk"), (26, "stilt") };
    public static readonly CrowdPose[] Shown = { CrowdPose.Walking, CrowdPose.Carrying, CrowdPose.Standing, CrowdPose.AtWork, CrowdPose.Sitting, CrowdPose.Playing, CrowdPose.Buying, CrowdPose.Keeping, CrowdPose.Crafting };

    public static (float r, float g, float b) Colour(CrowdPose p) => p switch
    {
        CrowdPose.Walking => (1f, 1f, 1f),
        CrowdPose.Carrying => (1f, 0.9f, 0.1f),
        CrowdPose.Standing => (0.45f, 0.8f, 1f),
        CrowdPose.AtWork => (1f, 0.5f, 0.05f),
        CrowdPose.Sitting => (0.6f, 0.3f, 0.95f),
        CrowdPose.Playing => (1f, 0.25f, 0.7f),
        CrowdPose.Buying => (0.1f, 1f, 0.85f),
        CrowdPose.Keeping => (0.95f, 0.1f, 0.1f),
        CrowdPose.Crafting => (0.3f, 0.85f, 0.2f),
        _ => (0f, 0f, 0f),
    };

    public sealed class Made
    {
        public TalkTown town;
        public Folk folk;
        public CityCrowd crowd;
        public IslandShape shape;
        public CityPlan plan;
        public double settleMs, landMs, gridMs, daysMs, prepareMs;
    }

    public static Made Make(int seed, string which)
    {
        var m = new Made();
        var clock = Stopwatch.StartNew();
        var (_, shape, sites, ws) = CityTool.Settled(seed, which);
        m.settleMs = clock.Elapsed.TotalMilliseconds;
        m.shape = shape;
        m.plan = sites.city;
        int key = ws.cityKeys.FirstOrDefault(k => ws.ThemeOf(k).id == m.plan.theme.id);
        m.town = TalkTowns.From(seed, key, m.plan);
        clock.Restart();
        TalkTowns.Land(m.town, shape);
        m.landMs = clock.Elapsed.TotalMilliseconds;
        m.folk = new Folk(m.town);
        clock.Restart();
        m.crowd = new CityCrowd(m.folk);
        m.gridMs = clock.Elapsed.TotalMilliseconds;
        clock.Restart();
        foreach (var p in m.folk.people) m.folk.Day(p, Day);
        m.daysMs = clock.Elapsed.TotalMilliseconds;
        clock.Restart();
        m.crowd.Day(Day);
        m.prepareMs = clock.Elapsed.TotalMilliseconds;
        return m;
    }

    sealed class Faults
    {
        readonly Dictionary<(int, int), List<TalkBox>> boxes = new();
        readonly Dictionary<(int, int), List<(TalkWall w, Vector2 a, Vector2 b)>> walls = new();
        readonly Made m;

        public Faults(Made m)
        {
            this.m = m;
            var g = m.town.ground;
            foreach (var b in g.buildings)
            {
                float r = Mathf.Sqrt(b.width * b.width + b.depth * b.depth) * 0.5f + Eaves;
                foreach (var c in Cells(b.at - Vector2.one * r, b.at + Vector2.one * r)) Add(boxes, c, b);
            }
            foreach (var w in g.walls)
                foreach (var (a, b) in w.Segments())
                {
                    float r = Mathf.Max(w.inner, w.outer) + 1f;
                    foreach (var c in Cells(Vector2.Min(a, b) - Vector2.one * r, Vector2.Max(a, b) + Vector2.one * r)) Add(walls, c, (w, a, b));
                }
        }

        static void Add<T>(Dictionary<(int, int), List<T>> d, (int, int) c, T v)
        {
            if (!d.TryGetValue(c, out var l)) d[c] = l = new List<T>();
            l.Add(v);
        }

        static IEnumerable<(int, int)> Cells(Vector2 lo, Vector2 hi)
        {
            for (int j = Mathf.FloorToInt(lo.y / Grid); j <= Mathf.FloorToInt(hi.y / Grid); j++)
                for (int i = Mathf.FloorToInt(lo.x / Grid); i <= Mathf.FloorToInt(hi.x / Grid); i++) yield return (i, j);
        }

        static (int, int) CellOf(Vector2 p) => (Mathf.FloorToInt(p.x / Grid), Mathf.FloorToInt(p.y / Grid));

        public bool Inside(Vector2 p, float pad)
        {
            if (!boxes.TryGetValue(CellOf(p), out var l)) return false;
            foreach (var b in l)
                if (b.Holds(p, pad)) return true;
            return false;
        }

        public bool InWall(Vector2 p, bool ditch)
        {
            if (!walls.TryGetValue(CellOf(p), out var l)) return false;
            foreach (var (w, a, b) in l)
                if (TalkStreet.Segment(p, a, b) < (ditch ? w.outer : w.inner) && !m.town.ground.InGate(p)) return true;
            return false;
        }

        public bool InSea(Vector2 p)
        {
            if (m.town.ground.Dry(p)) return false;
            float h = m.shape.Height(p, out _, out bool lake);
            if (h >= 0f && !lake) return false;
            foreach (var st in m.town.streets)
                if (st.Distance(p) <= st.half) return false;
            return true;
        }
    }

    static string Name(CrowdPose p) => p switch
    {
        CrowdPose.AtWork => "at work",
        CrowdPose.Carrying => "carrying",
        CrowdPose.Crafting => "at a home craft",
        _ => p.ToString().ToLowerInvariant(),
    };

    static int Pairs(List<CrowdFigure> shown, out int walkers, out int still)
    {
        var cells = new Dictionary<(int, int), List<int>>();
        for (int k = 0; k < shown.Count; k++)
        {
            var c = (Mathf.FloorToInt(shown[k].at.x / SameMetres), Mathf.FloorToInt(shown[k].at.y / SameMetres));
            if (!cells.TryGetValue(c, out var l)) cells[c] = l = new List<int>();
            l.Add(k);
        }
        int n = 0;
        walkers = 0;
        still = 0;
        for (int k = 0; k < shown.Count; k++)
        {
            int ci = Mathf.FloorToInt(shown[k].at.x / SameMetres), cj = Mathf.FloorToInt(shown[k].at.y / SameMetres);
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    if (!cells.TryGetValue((ci + di, cj + dj), out var l)) continue;
                    foreach (int o in l)
                        if (o > k && (shown[o].at - shown[k].at).magnitude < SameMetres)
                        {
                            n++;
                            if (shown[o].pace > 0f && shown[k].pace > 0f) walkers++;
                            if (shown[o].pace <= 0f && shown[k].pace <= 0f) still++;
                        }
                }
        }
        return n;
    }

    public const float NearMetres = 60f, NodeEvery = 4f;

    public static (Vector2 at, int n) MostWithin(TalkTown town, List<CrowdFigure> shown, float metres)
    {
        var cells = new Dictionary<(int, int), List<Vector2>>();
        foreach (var f in shown)
        {
            var c = (Mathf.FloorToInt(f.at.x / metres), Mathf.FloorToInt(f.at.y / metres));
            if (!cells.TryGetValue(c, out var l)) cells[c] = l = new List<Vector2>();
            l.Add(f.at);
        }
        var best = (at: Vector2.zero, n: 0);
        foreach (var st in town.streets)
            for (int k = 0; k + 1 < st.points.Count; k++)
            {
                var a = st.points[k];
                var b = st.points[k + 1];
                int steps = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / NodeEvery));
                for (int s = 0; s <= steps; s++)
                {
                    var p = Vector2.Lerp(a, b, s / (float)steps);
                    int ci = Mathf.FloorToInt(p.x / metres), cj = Mathf.FloorToInt(p.y / metres), n = 0;
                    for (int dj = -1; dj <= 1; dj++)
                        for (int di = -1; di <= 1; di++)
                            if (cells.TryGetValue((ci + di, cj + dj), out var l))
                                foreach (var q in l)
                                    if ((q - p).sqrMagnitude <= metres * metres) n++;
                    if (n > best.n) best = (p, n);
                }
            }
        return best;
    }

    static void Crowding(StringBuilder o, Made m)
    {
        var all = m.crowd.Everyone(Day, 12f);
        var shown = all.Where(f => f.Shown).ToList();
        var atWork = all.Where(f => f.pose == CrowdPose.AtWork && f.who.work != null && !f.who.atDoor).GroupBy(f => f.who.work).Select(gr => (gr.Key, n: gr.Count())).OrderByDescending(x => x.n).ThenBy(x => x.Key.name).ToList();
        var (at, near) = MostWithin(m.town, shown, NearMetres);
        var places = m.town.spots.Where(s => Townsfolk.Workplaces.Contains(s.kind)).ToList();
        var worked = new HashSet<TalkSpot>(m.folk.people.Where(p => p.work != null).Select(p => p.work));
        var shops = m.town.spots.Where(s => s.kind == TalkSpotKind.Shop || s.kind == TalkSpotKind.Inn).ToList();
        var workshops = places.Where(s => s.name == "the workshops").ToList();
        int MostAt(TalkSpot s) => atWork.Where(x => x.Key == s).Select(x => x.n).DefaultIfEmpty(0).First();
        o.AppendLine("## Crowding at noon (K34)");
        o.AppendLine();
        o.AppendLine($"- **Before one workplace** (at work by its door): the most {(atWork.Count > 0 ? $"{atWork[0].n}, before {atWork[0].Key.name}" : "0")}; the next: {string.Join(", ", atWork.Skip(1).Take(5).Select(x => $"{x.n} {x.Key.name}"))}; {atWork.Count(x => x.n > 8)} workplaces with more than 8.");
        o.AppendLine($"- **At their own door** (their workplace full, K34): {m.folk.people.Count(p => p.atDoor)} in all, {all.Count(f => (f.pose == CrowdPose.AtWork || f.pose == CrowdPose.Crafting) && f.who.atDoor)} at work there at noon; at the market {all.Count(f => f.who.work?.kind == TalkSpotKind.Market && (f.pose == CrowdPose.Keeping || f.pose == CrowdPose.AtWork))} keeping a stall or at work there.");
        var ways = new TownWays(new StreetGraph(m.town, TalkSettings.Default));
        var big = atWork.Where(x => Townsfolk.BigWorks(x.Key)).ToList();
        var other = atWork.Where(x => !Townsfolk.BigWorks(x.Key) && Townsfolk.Capped(x.Key)).ToList();
        var crafts = all.Where(f => f.pose == CrowdPose.Crafting || f.pose == CrowdPose.AtWork && f.who.work != null && f.who.atDoor).ToList();
        o.AppendLine($"- **At the big works by the water** (the quay and its landings, the yard, the works by the water; K35): {big.Sum(x => x.n)} at work at noon at {big.Count} of {places.Count(Townsfolk.BigWorks)}, the most {(big.Count > 0 ? $"{big[0].n}, at {big[0].Key.name}" : "0")}; their crews (of the most it takes; the people of working age living within {PeopleSettings.Default.spreadMetres:0} m of it by the streets) {string.Join(", ", places.Where(Townsfolk.BigWorks).Select(s => $"{s.name} {m.folk.people.Count(p => p.work == s && !p.atDoor)} of {Townsfolk.CrewOf(m.town, s, PeopleSettings.Default)} ({m.folk.people.Count(p => p.age != AgeBand.Child && p.home != null && ways.Metres(s, p.home.at) <= PeopleSettings.Default.spreadMetres)})"))}.");
        o.AppendLine($"- **At the other workplaces** (not the market): {other.Sum(x => x.n)} at work at noon, the most {(other.Count > 0 ? $"{other[0].n}, at {other[0].Key.name}" : "0")}.");
        o.AppendLine($"- **At a home craft before their door** (K35): {crafts.Count} at noon ({string.Join(", ", crafts.GroupBy(f => f.thing ?? "no craft").OrderByDescending(gr => gr.Count()).Select(gr => $"{gr.Count()} {gr.Key}"))}); of the working, {m.folk.people.Count(p => p.atDoor)} of {m.folk.people.Count(p => p.work != null && p.age != AgeBand.Child)} work at home ({100f * m.folk.people.Count(p => p.atDoor) / Math.Max(1, m.folk.people.Count(p => p.work != null && p.age != AgeBand.Child)):0}%).");
        o.AppendLine($"- **Within {NearMetres:0} m of one point on a street:** the most {near} (at {at.x:0}, {at.y:0}).");
        o.AppendLine($"- **Workplaces:** {places.Count} (quay and landings, great building, yard, inn, sacred ground, shops, works, stores), {places.Count(worked.Contains)} with someone working there, nobody at {(places.Count(s => !worked.Contains(s)) == 0 ? "none" : string.Join(", ", places.Where(s => !worked.Contains(s)).GroupBy(s => s.name).Select(gr => $"{gr.Count()} {gr.Key}")))}; shops and the inn {shops.Count}, kept by their keeper {shops.Count(s => m.folk.people.Any(p => p.keeper && p.work == s))}; workshop rows {workshops.Count}, the most at one at noon {workshops.Select(MostAt).DefaultIfEmpty(0).Max()}, working there in all {string.Join(", ", workshops.Select(s => m.folk.people.Count(p => p.work == s && !p.atDoor)))}.");
        o.AppendLine();
    }

    public static int Run(string[] args)
    {
        var chosen = new List<(int, string)>();
        string folder = "docs/design/studies/K33";
        for (int k = 1; k < args.Length; k++)
        {
            if (args[k] == "--out") { folder = args[++k]; continue; }
            chosen.Add((int.Parse(args[k].Split(':')[0]), args[k].Split(':')[1]));
        }
        if (chosen.Count == 0) chosen.AddRange(Chosen);
        Directory.CreateDirectory(folder);
        foreach (var (seed, which) in chosen) One(seed, which, folder);
        return 0;
    }

    static void One(int seed, string which, string folder)
    {
        var m = Make(seed, which);
        var town = m.town;
        var crowd = m.crowd;
        var folk = m.folk;
        var g = town.ground;
        var c = folk.customs;
        float secondsAnHour = (float)(folk.settings.daySeconds / 24.0);
        string tag = $"{m.plan.theme.id}-seed{seed}";
        var o = new StringBuilder();
        o.AppendLine($"# The people of {town.name} ({m.plan.theme.id}, seed {seed}) moment by moment (K33, K34)");
        o.AppendLine();
        o.AppendLine($"Written by `dotnet run --project core/Islands -c Release -- crowd {seed}:{which}`. Game day {Day} under a fair sky (DaySky.Fair), no stock (nobody hungry or short). {folk.people.Count} people in {folk.Households} homes; {g.buildings.Count} buildings, {g.greens.Count} play greens, {g.open.Count} open plots, {g.walls.Count} wall runs with {g.gates.Count} gates, {g.benches.Count} benches, {g.stalls.Count} stalls. The walk grid: {crowd.across} x {crowd.up} cells of {crowd.settings.cellMetres} m (a byte each, {crowd.across * (long)crowd.up / 1e6:0.0} MB), {crowd.FreeCells} free. A game hour is {secondsAnHour:0} s of play.");
        o.AppendLine();
        o.AppendLine($"Pictures: `{tag}-noon.png` (noon, 1 m a pixel) and `{tag}-day.png` (the eight hours, 0 to 21 every three, left to right and top to bottom, 2 m a pixel, the hour written top left). A dot by pose: white walking, yellow carrying, light blue standing, orange at work, purple sitting, pink a child at play, cyan buying, red keeping a stall, green at a home craft before their door; a grey line is each one's last minute of play (60 s, {60f / secondsAnHour:0.0} game hours). Homes and buildings brown, play greens magenta, open plots orange, the wall black with its gates yellow.");
        o.AppendLine();

        o.AppendLine("## By pose at each of the eight hours");
        o.AppendLine();
        o.AppendLine("| hour | " + string.Join(" | ", Shown.Select(Name)) + " | out of doors | indoors | asleep |");
        o.AppendLine("|---|" + string.Join("", Shown.Select(_ => "---|")) + "---|---|---|");
        foreach (float h in Hours)
        {
            var all = crowd.Everyone(Day, h);
            o.AppendLine($"| {h:0} | " + string.Join(" | ", Shown.Select(p => all.Count(f => f.pose == p))) + $" | {all.Count(f => f.Shown)} | {all.Count(f => f.pose == CrowdPose.Indoors)} | {all.Count(f => f.pose == CrowdPose.Asleep)} |");
        }
        o.AppendLine();

        foreach (float h in new[] { 12f, 0f })
        {
            var all = crowd.Everyone(Day, h);
            var outside = all.Where(f => f.Shown).ToList();
            var byStreet = new Dictionary<TalkStreet, int>();
            foreach (var f in outside)
            {
                TalkStreet best = null;
                float d = float.PositiveInfinity;
                foreach (var st in town.streets)
                {
                    float e = st.Distance(f.at);
                    if (e < d)
                    {
                        d = e;
                        best = st;
                    }
                }
                if (best != null && d <= best.half + 2f) byStreet[best] = byStreet.GetValueOrDefault(best) + 1;
            }
            var top = byStreet.OrderByDescending(x => x.Value).ThenBy(x => x.Key.TalkSaid).FirstOrDefault();
            o.AppendLine($"- **At {(h == 12f ? "noon" : "midnight")}:** {outside.Count} of {all.Count} out of doors ({100f * outside.Count / Math.Max(1, all.Count):0}%), {byStreet.Values.Sum()} of them on a street; the most on one street {(top.Key != null ? $"{top.Value}, on {top.Key.TalkSaid} ({(top.Key.rank == 0 ? "major" : top.Key.rank == 1 ? "minor" : "lane")}, {Length(top.Key):0} m)" : "none")}.");
        }
        o.AppendLine();
        Crowding(o, m);
        var faults = new Faults(m);
        int sea = 0, wall = 0, ditch = 0, inside = 0, eaves = 0, pairs = 0, walkPairs = 0, stillPairs = 0, worstPairs = 0, looked = 0;
        float worstPairsAt = 0f;
        var seaWho = new List<string>();
        var insideWho = new List<string>();
        for (int minute = 0; minute < 24 * 60; minute++)
        {
            float h = minute / 60f;
            var shown = crowd.Everyone(Day, h).Where(f => f.Shown).ToList();
            looked += shown.Count;
            foreach (var f in shown)
            {
                if (faults.InSea(f.at))
                {
                    sea++;
                    if (seaWho.Count < 5) seaWho.Add($"{f.who.name} {Name(f.pose)} at {h:0.00} ({f.at.x:0.0}, {f.at.y:0.0})");
                }
                if (faults.InWall(f.at, false)) wall++;
                if (faults.InWall(f.at, true)) ditch++;
                if (faults.Inside(f.at, 0f))
                {
                    inside++;
                    if (insideWho.Count < 5) insideWho.Add($"{f.who.name} {Name(f.pose)} at {h:0.00} ({f.at.x:0.0}, {f.at.y:0.0})");
                }
                if (faults.Inside(f.at, Eaves)) eaves++;
            }
            int n = Pairs(shown, out int w, out int st);
            pairs += n;
            walkPairs += w;
            stillPairs += st;
            if (n > worstPairs)
            {
                worstPairs = n;
                worstPairsAt = h;
            }
        }
        o.AppendLine("## Over the whole day at one-minute steps (1440 moments)");
        o.AppendLine();
        o.AppendLine($"- {looked} sightings of a person out of doors.");
        o.AppendLine($"- **In the sea:** {sea}{(seaWho.Count > 0 ? " (" + string.Join("; ", seaWho) + ")" : "")}.");
        o.AppendLine($"- **In the wall** (within its half thickness, not in a gate): {wall}; in its ditch or bank's outer room: {ditch}.");
        o.AppendLine($"- **Inside a building's footprint:** {inside}{(insideWho.Count > 0 ? " (" + string.Join("; ", insideWho) + ")" : "")}; **on a roof** (under its eaves, {Eaves} m beyond the walls): {eaves}.");
        o.AppendLine($"- **Two in one place** (nearer than {SameMetres} m): {stillPairs} pairs of two standing, sitting or at play; passing as they walk, {pairs - stillPairs} pairs (two walking {walkPairs}, one walking past one standing {pairs - stillPairs - walkPairs}: ways crossing, mostly at a workplace's door as its people arrive together), at most {worstPairs} pairs at one moment (at {worstPairsAt:0.00}).");
        o.AppendLine();

        float step = 1f / secondsAnHour, largest = 0f, largestOver = 0f, fastest = 0f;
        string largestWho = "", overWho = "";
        int jumps = 0, appear = 0;
        var before = crowd.Everyone(Day, 0f);
        int seconds = (int)Math.Round(24f * secondsAnHour);
        for (int s = 1; s <= seconds; s++)
        {
            var now = crowd.Everyone(Day, s * step);
            for (int k = 0; k < now.Count; k++)
            {
                var a = before[k];
                var b = now[k];
                if (!a.Shown || !b.Shown)
                {
                    if (a.Shown != b.Shown) appear++;
                    continue;
                }
                float d = (b.at - a.at).magnitude;
                float allowed = Mathf.Max(a.pace, b.pace) * 1f + 0.01f;
                fastest = Mathf.Max(fastest, Mathf.Max(a.pace, b.pace));
                if (d > largest)
                {
                    largest = d;
                    largestWho = $"{b.who.name}, {Name(a.pose)} to {Name(b.pose)}, at {s * step:0.00}, pace {Mathf.Max(a.pace, b.pace):0.00} m/s";
                }
                if (d > allowed)
                {
                    jumps++;
                    if (d - allowed > largestOver)
                    {
                        largestOver = d - allowed;
                        overWho = $"{b.who.name}, {Name(a.pose)} to {Name(b.pose)}, {d:0.00} m at {s * step:0.00}";
                    }
                }
            }
            before = now;
        }
        var walkPaces = new List<float>();
        foreach (var p in folk.people)
            for (float h = 0f; h < 24f; h += 1f / 60f)
            {
                var f = crowd.Of(p, Day, h);
                if (f.pace > 0f) walkPaces.Add(f.pace);
            }
        walkPaces.Sort();
        o.AppendLine("## A second apart (every second of play through the day, 1200 of them)");
        o.AppendLine();
        o.AppendLine($"- **The largest step:** {largest:0.00} m ({largestWho}); steps longer than the walker's own pace allows: {jumps}{(jumps > 0 ? $" (the worst {largestOver:0.00} m over: {overWho})" : "")}; people appearing at or going in at a door: {appear}.");
        o.AppendLine($"- **Paces walked:** the stroll is {folk.settings.WalkMetresASecond:0.00} m/s; along the crowd's ways (round buildings, to the street's side) the median {Q(walkPaces, 0.5f):0.00}, the 99th in a hundred {Q(walkPaces, 0.99f):0.00}, the most {fastest:0.00} m/s.");
        o.AppendLine();

        o.AppendLine("## Children, the old, the keepers and the works by the water");
        o.AppendLine();
        o.AppendLine("| hour | children at play | on a green or open plot | children out of doors | the old out | the old sitting | keepers at their shops | at work at the waterfront's works, yard and quay |");
        o.AppendLine("|---|---|---|---|---|---|---|---|");
        for (float h = 0f; h < 24f; h += 1f)
        {
            var all = crowd.Everyone(Day, h);
            var kids = all.Where(f => f.who.age == AgeBand.Child).ToList();
            int playing = kids.Count(f => f.pose == CrowdPose.Playing);
            int onGreen = kids.Count(f => f.pose == CrowdPose.Playing && (g.greens.Any(b => b.Holds(f.at)) || g.open.Any(b => b.Holds(f.at))));
            var old = all.Where(f => f.who.age == AgeBand.Old && f.Shown).ToList();
            int keepers = all.Count(f => f.who.keeper && f.who.work != null && (f.pose == CrowdPose.AtWork || f.pose == CrowdPose.Sitting || f.pose == CrowdPose.Keeping) && (f.at - f.who.work.at).magnitude < 30f);
            int water = all.Count(f => (f.pose == CrowdPose.AtWork || f.pose == CrowdPose.Sitting) && f.who.work != null && f.who.work.zone == TalkZone.Waterfront && (f.who.work.kind == TalkSpotKind.Works || f.who.work.kind == TalkSpotKind.Yard || f.who.work.kind == TalkSpotKind.Quay));
            o.AppendLine($"| {h:0} | {playing} | {onGreen} | {kids.Count(f => f.Shown)} | {old.Count} | {old.Count(f => f.pose == CrowdPose.Sitting)} | {keepers} of {folk.people.Count(p => p.keeper)} | {water} |");
        }
        int lateKids = 0;
        for (float h = c.duskFrom; h < 24f; h += 1f / 60f) lateKids += crowd.Everyone(Day, h).Count(f => f.who.age == AgeBand.Child && f.Shown && f.pose != CrowdPose.Walking);
        o.AppendLine();
        o.AppendLine($"Children out of doors and not walking home from dusk ({c.duskFrom:0.0}) to midnight, over every minute: {lateKids}. The city's work hours: {string.Join(", ", c.work.Select(w => $"{w.from:0.#} to {w.to:0.#}"))}; children play from an hour after each span starts to its end.");
        o.AppendLine();

        var cd = crowd.Day(Day);
        var eye = town.Spot(TalkSpotKind.Market).at;
        var got = new List<CrowdFigure>();
        int most = 0;
        var clock = Stopwatch.StartNew();
        for (int r = 0; r < Calls; r++)
        {
            crowd.Seen(Day, 6f + r * 0.025f, eye, ReachMetres, got);
            most = Math.Max(most, got.Count);
        }
        double callMs = clock.Elapsed.TotalMilliseconds / Calls;
        clock.Restart();
        for (int r = 0; r < Calls; r++) crowd.Seen(Day, 6f + r * 0.025f, eye, 60f, got);
        double nearMs = clock.Elapsed.TotalMilliseconds / Calls;
        crowd.Seen(Day, 12f, eye, ReachMetres, got);
        int noon300 = got.Count;
        float noonFar = got.Count > 0 ? (got[got.Count - 1].at - eye).magnitude : 0f;
        clock.Restart();
        for (int r = 0; r < Calls / 6; r++) crowd.Everyone(Day, 6f + r * 0.15f);
        double everyoneMs = clock.Elapsed.TotalMilliseconds / (Calls / 6);

        var again = Make(seed, which);
        int differ = 0, compared = 0;
        foreach (float h in Hours.Concat(new[] { 7.33f, 12.5f, 17.77f, 23.99f }))
        {
            var a = crowd.Everyone(Day, h);
            var b = again.crowd.Everyone(Day, h);
            for (int k = 0; k < a.Count; k++)
            {
                compared++;
                if (a[k].at != b[k].at || a[k].pose != b[k].pose || a[k].heading != b[k].heading || a[k].pace != b[k].pace) differ++;
            }
        }
        var seenA = new List<CrowdFigure>();
        var seenB = new List<CrowdFigure>();
        crowd.Seen(Day, 12f, eye, ReachMetres, seenA);
        again.crowd.Seen(Day, 12f, eye, ReachMetres, seenB);
        bool sameSeen = seenA.Count == seenB.Count && seenA.Zip(seenB).All(x => x.First.who.index == x.Second.who.index && x.First.at == x.Second.at);

        o.AppendLine("## Cost");
        o.AppendLine();
        o.AppendLine($"- **A call for the 300 nearest** within {ReachMetres:0} m of the market: {callMs:0.000} ms (mean of {Calls}, 6:00 to 21:00); at noon it gives {noon300}, the farthest {noonFar:0} m off; within 60 m: {nearMs:0.000} ms; everyone ({folk.people.Count}) at once: {everyoneMs:0.000} ms.");
        o.AppendLine($"- **Once a game day** (on a worker): the people's days {m.daysMs:0} ms, then the crowd's day (stands, ways, the index) {m.prepareMs:0} ms ({cd.detours} stretches of way taken round a building, the wall or the water, {cd.stuck} with no way round, {cd.benchSeats} sittings on a bench; {cd.borrowed} walks given time from the stays either side to keep to a stroll, {cd.hurried} still hurried). **Once a town:** its land lattice {m.landMs:0} ms, the walk grid {m.gridMs:0} ms; the plan itself {m.settleMs:0} ms.");
        o.AppendLine($"- **A second making** of the town, its people and its crowd: {differ} of {compared} figures differ (twelve moments); the noon call's 300 the same: {(sameSeen ? "yes" : "no")}.");
        File.WriteAllText(Path.Combine(folder, $"crowd-{tag}.md"), o.ToString().Replace("\r\n", "\n"));

        var base1 = Base(m, 1f);
        var noon = Copy(base1);
        Draw(noon, m, 12f, 1f, 2, secondsAnHour);
        noon.pic.Save(Path.Combine(folder, $"{tag}-noon.png"));
        var base2 = Base(m, 2f);
        int w0 = base2.pic.width, h0 = base2.pic.height;
        var strip = new Picture(w0 * 4, h0 * 2);
        for (int k = 0; k < Hours.Length; k++)
        {
            var one = Copy(base2);
            Draw(one, m, Hours[k], 2f, 1, secondsAnHour);
            one.pic.Number(6, 6, (int)Hours[k], 4);
            int ox = (k % 4) * w0, oy = (k / 4) * h0;
            for (int y = 0; y < h0; y++)
                Array.Copy(one.pic.rgb, y * w0 * 3, strip.rgb, ((oy + y) * strip.width + ox) * 3, w0 * 3);
        }
        strip.Save(Path.Combine(folder, $"{tag}-day.png"));
        Console.WriteLine($"{tag}: {folk.people.Count} people; sea {sea}, wall {wall}, inside {inside}, eaves {eaves}; largest step {largest:0.00} m, jumps {jumps}; call {callMs:0.000} ms; differ {differ}");
    }

    static float Length(TalkStreet st)
    {
        float t = 0f;
        for (int k = 1; k < st.points.Count; k++) t += (st.points[k] - st.points[k - 1]).magnitude;
        return t;
    }

    static float Q(List<float> sorted, float q) => sorted.Count == 0 ? 0f : sorted[Mathf.Clamp((int)(q * (sorted.Count - 1)), 0, sorted.Count - 1)];

    internal sealed class Sheet
    {
        public Picture pic;
        public Vector2 origin;
        public float metre;

        public (int x, int y) Pixel(Vector2 p) => (Mathf.FloorToInt((p.x - origin.x) / metre), pic.height - 1 - Mathf.FloorToInt((p.y - origin.y) / metre));

        public void Line(Vector2 a, Vector2 b, int r, float cr, float cg, float cb)
        {
            int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / (metre * 0.5f)));
            for (int k = 0; k <= n; k++)
            {
                var (x, y) = Pixel(Vector2.Lerp(a, b, k / (float)n));
                if (r <= 0) pic.Set(x, y, cr, cg, cb);
                else pic.Dot(x, y, r, cr, cg, cb);
            }
        }

        public void Fill(TalkBox b, float cr, float cg, float cb)
        {
            float step = metre * 0.5f;
            for (float v = -b.depth * 0.5f; v <= b.depth * 0.5f; v += step)
                for (float u = -b.width * 0.5f; u <= b.width * 0.5f; u += step)
                {
                    var (x, y) = Pixel(b.at + b.Side * u + b.Front * v);
                    pic.Set(x, y, cr, cg, cb);
                }
        }
    }

    internal static Sheet Copy(Sheet s)
    {
        var p = new Picture(s.pic.width, s.pic.height);
        Array.Copy(s.pic.rgb, p.rgb, p.rgb.Length);
        return new Sheet { pic = p, origin = s.origin, metre = s.metre };
    }

    internal static Sheet Base(Made m, float metre)
    {
        var g = m.town.ground;
        var pts = g.buildings.Select(b => b.at).Concat(g.walls.SelectMany(wl => wl.line)).Concat(m.town.homes.Select(x => x.at)).ToList();
        var lo = pts.Aggregate(Vector2.Min) - Vector2.one * ViewPad;
        var hi = pts.Aggregate(Vector2.Max) + Vector2.one * ViewPad;
        int w = Mathf.CeilToInt((hi.x - lo.x) / metre) + 1, h = Mathf.CeilToInt((hi.y - lo.y) / metre) + 1;
        var s = new Sheet { pic = new Picture(w, h), origin = lo, metre = metre };
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var p = lo + new Vector2(x + 0.5f, h - 1 - y + 0.5f) * metre;
                if (g.Dry(p)) s.pic.Set(x, y, 0.42f, 0.52f, 0.34f);
                else s.pic.Set(x, y, 0.16f, 0.3f, 0.5f);
            }
        foreach (var st in m.town.streets)
            for (int k = 1; k < st.points.Count; k++) s.Line(st.points[k - 1], st.points[k], Mathf.Max(0, Mathf.RoundToInt(st.half / metre)), 0.62f, 0.6f, 0.55f);
        foreach (var b in g.greens) s.Fill(b, 0.7f, 0.25f, 0.6f);
        foreach (var b in g.open) s.Fill(b, 0.8f, 0.5f, 0.15f);
        foreach (var b in g.buildings) s.Fill(b, 0.45f, 0.3f, 0.25f);
        foreach (var wl in g.walls)
            foreach (var (a, b) in wl.Segments()) s.Line(a, b, Mathf.Max(1, Mathf.RoundToInt(wl.inner / metre)), 0.05f, 0.05f, 0.05f);
        foreach (var gate in g.gates)
        {
            var along = gate.along.normalized;
            s.Line(gate.at - along * gate.width * 0.5f, gate.at + along * gate.width * 0.5f, 1, 1f, 0.85f, 0.1f);
        }
        return s;
    }

    internal static void Draw(Sheet s, Made m, float hour, float metre, int dot, float secondsAnHour)
    {
        float minute = 60f / secondsAnHour;
        var all = m.crowd.Everyone(Day, hour);
        foreach (var f in all)
        {
            if (!f.Shown) continue;
            var last = f.at;
            for (int k = 1; k <= 20; k++)
            {
                float h = hour - minute * k / 20f;
                if (h < 0f) break;
                var e = m.crowd.Of(f.who, Day, h);
                if (!e.Shown) break;
                if ((e.at - last).sqrMagnitude > 1e-4f) s.Line(last, e.at, 0, 0.82f, 0.82f, 0.82f);
                last = e.at;
            }
        }
        foreach (var f in all)
        {
            if (!f.Shown) continue;
            var (r, g, b) = Colour(f.pose);
            var (x, y) = s.Pixel(f.at);
            s.pic.Dot(x, y, dot, r, g, b);
        }
    }
}
