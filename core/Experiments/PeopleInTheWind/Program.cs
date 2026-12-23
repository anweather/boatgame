using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

// The study of people on foot in the great storm: `dotnet run --project core/Experiments/PeopleInTheWind -c Release -- <folder>` writes numbers.md (what a body can stand, the wind at eight places, the stronger winds, the eye, the four sailors minute by minute) and, in <folder>/drawn, the island's ground coloured by what a person could do there at five moments with the lists draw.mjs lays over them (story.json). The same every time (D2).
public static class Program
{
    const int Seed = 1, Every = 4;
    const float EyeLasts = 180f, NearFire = 400f;
    static readonly float[] Strengths = { 37f, 45f, 55f, 70f };
    static readonly CultureInfo C = CultureInfo.InvariantCulture;
    static readonly (float at, string words)[] Moments = { (-3600f, "an hour before"), (60f, "the edge arrives"), (570f, "at the height"), (1080f, "near its end"), (2400f, "after") };
    static readonly Color[] Colours = { new(0.86f, 0.9f, 0.74f), new(0.96f, 0.77f, 0.33f), new(0.87f, 0.42f, 0.16f), new(0.45f, 0.1f, 0.24f), new(0.3f, 0.5f, 0.63f) };
    static readonly string[] Can = { "walk", "walk leaning", "only crawl or hold on", "be blown away", "nothing: the sea is over it" };

    static IslandPlan island;
    static HomeVillagePlan plan;
    static List<(Vector2 foot, float height)> palms;

    public static int Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "people-in-the-wind", drawn = Path.Combine(folder, "drawn");
        Directory.CreateDirectory(drawn);
        IslandWorld.Current.GrowHome(true);
        island = IslandPlan.Home(Seed);
        palms = PalmGroves.Place(island, Seed).Select(p => (island.centre + p.Foot, p.height)).ToList();
        plan = HomeInTheStorm.Village(island, Seed);
        var storms = Strengths.SelectMany(v => new[] { (v, 0f), (v, EyeLasts) }).AsParallel().AsOrdered().WithDegreeOfParallelism(4).Select(c => new HomeInTheStorm(island, plan, palms, new StormHours(Seed, c.Item1, c.Item2))).ToList();
        var ours = storms[0];
        var text = new StringBuilder("# The numbers\n\nWritten by `core/Experiments/PeopleInTheWind`; seed 1, the wind in m/s. The same every time.\n");
        Body(text);
        Places(text, ours);
        Stronger(text, storms);
        Played(text, storms);
        File.WriteAllText(Path.Combine(folder, "numbers.md"), text.ToString());
        Story(ours, drawn);
        return 0;
    }

    static string N(float v, string form = "0") => v.ToString(form, C);

    static void Body(StringBuilder text)
    {
        text.Append("\n## What a body can stand\n\nThe steady wind at which a person of 75 kg, and a child of 30, begins to slide.\n\n| stance | wet grass | dry grass | wet sand | wet rock | a child, wet grass |\n|---|---|---|---|---|---|\n");
        var grown = new SailorInWind();
        var child = new SailorInWind(new SailorWindSettings { mass = 30f });
        foreach (WindStance s in Enum.GetValues(typeof(WindStance)))
            text.Append($"| {s.ToString().ToLowerInvariant()} | {N(grown.SlidesAt(s, WindGround.Grass, true))} | {N(grown.SlidesAt(s, WindGround.Grass, false))} | {N(grown.SlidesAt(s, WindGround.Sand, true))} | {N(grown.SlidesAt(s, WindGround.Rock, true))} | {N(child.SlidesAt(s, WindGround.Grass, true))} |\n");
        text.Append("\nWith the game's gusts (1.4 times the wind) on wet grass, by the steady wind at the chest:\n\n| steady wind | upright | leaning | crouching | crawling | flat | crouching, both hands on something |\n|---|---|---|---|---|---|---|\n");
        foreach (float v in new[] { 10f, 14f, 18f, 22f, 26f, 30f, 34f, 38f, 45f, 55f, 70f })
        {
            text.Append($"| {N(v)} |");
            foreach (WindStance s in Enum.GetValues(typeof(WindStance))) text.Append($" {Words(grown.Says(WindOnSailor.Of(v, WindGusts.MostOfTheWind, WindGround.Grass, true, s)))} |");
            text.Append($" {Words(grown.Says(WindOnSailor.Of(v, WindGusts.MostOfTheWind, WindGround.Grass, true, WindStance.Crouching, WindHold.TwoHands)))} |\n");
        }
        text.Append($"\nHands tire: the whole grip for {N(grown.HandsFor(1f))} s, half of it for {N(grown.HandsFor(0.5f))} s, a fifth for {N(grown.HandsFor(0.2f) / 60f)} min.\n");
    }

    static string Words(WindSays s) => s.does switch
    {
        WindDoes.Stands => "stands",
        WindDoes.Slowed => "slowed",
        WindDoes.Pushed => $"pushed {N(s.far)} m",
        WindDoes.LosesFeet => "loses their feet",
        _ => s.goesOn ? "carried off, no end to it" : $"carried {N(s.far)} m a gust",
    };

    static Vector2 Best(WindOverHome o, Func<Vector2, float> score)
    {
        float best = float.MinValue;
        Vector2 at = default;
        for (int z = 1; z < o.high; z += Every)
            for (int x = 1; x < o.wide; x += Every)
            {
                var p = o.At(x, z);
                if (o.Ground(p) <= HomeVillageRuin.SeaReach) continue;
                float s = score(p);
                if (s <= best) continue;
                best = s;
                at = p;
            }
        return at;
    }

    static void Places(StringBuilder text, HomeInTheStorm s)
    {
        var o = s.home;
        var fire = plan.site.middle;
        var way = s.hours.stormWay;
        var huts = plan.huts;
        var behind = huts[HomeVillageData.NetMender];
        var places = new (string name, Vector2 at)[]
        {
            ("the landing, on the beach", plan.Piece(HomePieceKind.Landing).at),
            ("the fire, open ground", fire),
            ("between the huts, behind the net-mender's", behind.at + way * (behind.wide * 0.5f + 1.5f)),
            ("in the palms by the village", Best(o, p => (p - fire).magnitude > 200f ? -1f : palms.Count(q => Vector2.Dot(p - q.foot, way) is > 0f and < WindOverHome.WoodReach && Mathf.Abs(Vector2.Dot(p - q.foot, new Vector2(way.y, -way.x))) < WindOverHome.WoodWide))),
            ("the first ridge behind the village", Best(o, p => (p - fire).magnitude > NearFire ? -1f : o.Crest(p, way) * 100f + o.Ground(p) * 0.1f)),
            ("the top of the hill", Best(o, p => o.Ground(p))),
            ("the far side, in the hill's lee", Best(o, p => Vector2.Dot(p - fire, way) < 700f ? -10f : -s.home.ShareAt(s.Felt(300f, way), p))),
            ("where the 24 sit it out", s.ruin.refuge),
        };
        text.Append("\n## The wind at eight places, our strongest storm\n\nThe wind at the chest with its gust, and what a person standing in the open could do.\n\n| place | ground, m up | " + string.Join(" | ", Moments.Select(m => $"{m.words} ({N(m.at / 60f)} min)")) + " |\n|---|---|" + string.Concat(Moments.Select(_ => "---|")) + "\n");
        foreach (var (name, at) in places)
        {
            text.Append($"| {name} | {N(o.Ground(at))} |");
            foreach (var (t, _) in Moments)
            {
                var m = s.hours.At(t, at);
                float steady = m.speed * o.ShareAt(s.Felt(t - s.hours.Later(at), m.way), at);
                text.Append($" {N(steady)}, gusts {N(steady * m.Gust)}: {Can[(int)s.Could(at, t)]} |");
            }
            text.Append('\n');
        }
    }

    static float[] Shares(HomeInTheStorm s, float t, Func<Vector2, bool> where = null)
    {
        var n = new float[Colours.Length];
        for (int z = 1; z < s.home.high; z += Every)
            for (int x = 1; x < s.home.wide; x += Every)
            {
                var p = s.home.At(x, z);
                if (s.home.Ground(p) > 0f && (where == null || where(p))) n[(int)s.Could(p, t)]++;
            }
        float all = Mathf.Max(1f, n.Sum());
        return n.Select(v => v / all).ToArray();
    }

    static string P(float share) => N(share * 100f) + "%";

    static void Stronger(StringBuilder text, List<HomeInTheStorm> storms)
    {
        text.Append("\n## Stronger than ours\n\nThe share of the whole island where a person in the open could do each thing 16 minutes in, the palms down that go; the buildings (whole, torn, bare, down) as the ruin's own sums leave them.\n\n| storm | walk | walk leaning | only crawl | blown away | under the sea | buildings whole, torn, bare, down | palms standing | the 24 where they sit |\n|---|---|---|---|---|---|---|---|---|\n");
        var rows = storms.AsParallel().AsOrdered().WithDegreeOfParallelism(4).Select(s =>
        {
            var n = Shares(s, 960f);
            var left = Enumerable.Range(0, plan.huts.Count).GroupBy(s.Left).ToDictionary(g => g.Key, g => g.Count());
            string buildings = string.Join(", ", new[] { HomeLeft.Whole, HomeLeft.Torn, HomeLeft.Bare, HomeLeft.Down }.Select(l => left.TryGetValue(l, out int k) ? k : 0));
            return $"| {Name(s)} | {string.Join(" | ", n.Select(P))} | {buildings} | {s.palmsGo.Count(g => float.IsInfinity(g))} of {palms.Count} | {Sit(s, 960f)} |\n";
        }).ToList();
        text.Append(string.Concat(rows));
        text.Append("\n## With a still eye: which shelters stop being shelters\n\nWithin 400 m of the fire: ground where a person could still keep their feet before the eye, after it, and both. The last column names any building the wind from the land strains more than the wind off the sea.\n\n| storm | before the eye | after it | the same place both times | hurt more from behind |\n|---|---|---|---|---|\n");
        foreach (var s in storms.Where(s => s.hours.eye > 0f))
        {
            int land = 0, before = 0, after = 0, both = 0;
            for (int z = 1; z < s.home.high; z += Every)
                for (int x = 1; x < s.home.wide; x += Every)
                {
                    var p = s.home.At(x, z);
                    if (s.home.Ground(p) <= 0f || (p - plan.site.middle).magnitude > NearFire) continue;
                    bool a = s.Could(p, 420f) <= OnFoot.Lean, b = s.Could(p, 960f) <= OnFoot.Lean;
                    land++;
                    before += a ? 1 : 0;
                    after += b ? 1 : 0;
                    both += a && b ? 1 : 0;
                }
            var worse = Enumerable.Range(0, plan.huts.Count).Where(k => s.back.buildings[k].Strain > s.ruin.buildings[k].Strain).Select(k => $"{plan.huts[k].name} ({s.ruin.buildings[k].left.ToString().ToLowerInvariant()} to {s.back.buildings[k].left.ToString().ToLowerInvariant()})");
            text.Append($"| {N(s.hours.strongest)} | {P((float)before / land)} | {P((float)after / land)} | {P((float)both / land)} | {(worse.Any() ? string.Join(", ", worse) : "none")} |\n");
        }
    }

    static string Name(HomeInTheStorm s) => N(s.hours.strongest) + (s.hours.eye > 0f ? ", after its eye" : "");

    static string Sit(HomeInTheStorm s, float t) => string.Join(", ", s.ruin.people.GroupBy(p => s.Could(p.refuge, t)).OrderBy(g => g.Key).Select(g => $"{g.Count()} could {Can[(int)g.Key]}"));

    static void Played(StringBuilder text, List<HomeInTheStorm> storms)
    {
        var eyed = storms.First(s => s.hours.eye > 0f).hours;
        text.Append($"\n## Three storms played\n\nMinutes are from the moment it is overhead at the village; the eye is from {N(eyed.EyeFrom / 60f, "0.0")} to {N(eyed.EyeTo / 60f, "0.0")}. Metres are from the fire.\n");
        var all = storms.Where(s => s.hours.eye > 0f && s.hours.strongest < 70f).AsParallel().AsOrdered().WithDegreeOfParallelism(4).Select(s => Players.Of(s).Select(w => w.Play(-1500f, 2000f)).ToList()).ToList();
        foreach (var three in all)
        {
            text.Append($"\n### A {N(three[0].storm.hours.strongest)} m/s storm with an eye\n\n");
            foreach (var w in three)
                text.Append($"- **One who {w.name}:** {(w.Taken ? "taken; wakes on the beach" : "comes through on their own feet")}; off their feet {w.Falls} time(s), carried {N(w.Farthest)} m at the farthest.\n");
            text.Append("\n| minute | " + string.Join(" | ", three.Select(w => "one who " + w.name)) + " |\n|---|---|---|---|\n");
            for (int m = -19; m <= 21; m++)
            {
                if (m is > -17 and < -1) continue;
                text.Append($"| {m} |");
                foreach (var w in three) text.Append($" {Minute(w, m * 60f)} |");
                text.Append('\n');
            }
            float goes = three[0].storm.GoesAt(HomeVillageData.NetMender);
            text.Append($"\nThe net-mender's hut in this storm: {three[0].storm.Left(HomeVillageData.NetMender).ToString().ToLowerInvariant()}{(float.IsInfinity(goes) ? "" : $", going at minute {N(goes / 60f, "0.0")}")}.\n");
        }
    }

    static string Minute(Walker w, float from)
    {
        var said = w.log.Where(l => l.at >= from && l.at < from + 60f && l.big).Select(l => l.words).ToList();
        var here = w.trail.Where(q => q.at >= from && q.at < from + 60f).ToList();
        if (here.Count == 0) return "";
        var last = here[^1];
        string how = last.down ? "down" : last.stance switch { WindStance.Upright => "upright", WindStance.Leaning => "leaning", WindStance.Crouching => "crouched", WindStance.Crawling => "crawling", _ => "flat" };
        return $"{N((last.where - plan.site.middle).magnitude)} m, {how}, gusts {N(here.Max(q => q.wind))}{(said.Count > 0 ? ": " + string.Join("; ", said) : "")}";
    }

    static void Story(HomeInTheStorm s, string folder)
    {
        var o = s.home;
        for (int k = 0; k < Moments.Length; k++) Ground(s, Moments[k].at, o.from, o.wide * WindOverHome.Cell, o.high * WindOverHome.Cell, WindOverHome.Cell).Save(Path.Combine(folder, $"moment-{k}.png"));
        const float near = 300f, tall = near * 0.68f;
        var corner = (plan.site.middle + s.ruin.refuge) * 0.5f - new Vector2(near, tall) * 0.5f;
        Ground(s, 570f, corner, near, tall, 0.35f).Save(Path.Combine(folder, "village.png"));
        var times = new List<float>();
        for (float t = -3900f; t <= 2700f; t += t is >= -120f and < 300f or >= 1080f and < 1380f ? 15f : 60f) times.Add(t);
        var line = times.AsParallel().AsOrdered().WithDegreeOfParallelism(4).Select(t => (t, n: Shares(s, t), wind: s.hours.At(t).speed, gust: s.hours.At(t).speed * s.hours.At(t).Gust)).ToList();
        string XY(Vector2 p) => $"[{N(p.x, "0.0")},{N(p.y, "0.0")}]";
        string List<T>(IEnumerable<T> all, Func<T, string> say) => "[" + string.Join(",", all.Select(say)) + "]";
        var json = new StringBuilder("{");
        json.Append($"\"from\":{XY(o.from)},\"size\":[{o.wide * 2},{o.high * 2}],\"near\":{{\"from\":{XY(corner)},\"size\":[{N(near)},{N(tall)}]}},\"way\":{XY(s.hours.stormWay * 10f)},\"over\":{N(s.hours.Over)},");
        json.Append($"\"moments\":{List(Moments, m => { var w = s.hours.At(m.at); return $"{{\"at\":{N(m.at)},\"words\":\"{m.words}\",\"wind\":{N(w.speed)},\"gust\":{N(w.speed * w.Gust)},\"shares\":{List(Shares(s, m.at), v => N(v, "0.000"))},\"people\":{List(s.ruin.people, p => XY(p.At(m.at)))},\"roofs\":{List(s.ruin.buildings, b => (b.left != HomeLeft.Whole && m.at >= b.goesAt ? (int)b.left : 0).ToString())}}}"; })},");
        json.Append($"\"huts\":{List(s.ruin.buildings, b => $"{{\"at\":{XY(b.hut.at)},\"wide\":{N(b.hut.wide, "0.0")},\"deep\":{N(b.hut.deep, "0.0")},\"side\":{XY((b.hut.World(new Vector2(1f, 0f)) - b.hut.at) * 10f)},\"round\":{(b.hut.Round ? "true" : "false")}}}")},");
        json.Append($"\"palms\":{List(Enumerable.Range(0, palms.Count), k => $"[{N(palms[k].foot.x, "0.0")},{N(palms[k].foot.y, "0.0")},{(float.IsInfinity(s.palmsGo[k]) ? "99999" : N(s.palmsGo[k]))}]")},");
        json.Append($"\"fire\":{XY(plan.site.middle)},\"refuge\":{XY(s.ruin.refuge)},\"line\":{List(line, l => $"{{\"t\":{N(l.t)},\"wind\":{N(l.wind, "0.0")},\"gust\":{N(l.gust, "0.0")},\"n\":{List(l.n, v => N(v, "0.000"))}}}")}}}");
        File.WriteAllText(Path.Combine(folder, "story.json"), json.ToString());
    }

    static Picture Ground(HomeInTheStorm s, float t, Vector2 corner, float wide, float high, float step)
    {
        int w = (int)(wide / step), h = (int)(high / step);
        var pic = new Picture(w, h);
        var o = s.home;
        float over = s.SeaAt(t);
        s.Felt(t, s.hours.At(t).way);
        Parallel.For(0, h, y =>
        {
            for (int x = 0; x < w; x++)
            {
                var p = corner + new Vector2((x + 0.5f) * step, (h - y - 0.5f) * step);
                float g = o.Ground(p);
                if (g <= 0f || g <= over)
                {
                    float deep = Mathf.Clamp01((over - g) / 12f), storm = s.hours.At(t, p).storm;
                    var sea = Color.Lerp(Color.Lerp(new Color(0.55f, 0.74f, 0.78f), new Color(0.36f, 0.58f, 0.7f), deep), new Color(0.35f, 0.41f, 0.46f), storm * 0.8f);
                    if (g > 0f) sea = Color.Lerp(sea, Color.white, 0.25f);
                    pic.Set(x, y, sea.r, sea.g, sea.b);
                    continue;
                }
                var c = Colours[(int)s.Could(p, t)];
                float lit = Mathf.Clamp(1f + 0.4f * ((o.Ground(p + new Vector2(-3f, 3f)) - o.Ground(p + new Vector2(3f, -3f))) / -8.5f), 0.55f, 1.25f);
                if (Mathf.Floor(g / 50f) != Mathf.Floor(o.Ground(p + new Vector2(2f, 0f)) / 50f) || Mathf.Floor(g / 50f) != Mathf.Floor(o.Ground(p + new Vector2(0f, 2f)) / 50f)) lit *= 0.86f;
                pic.Set(x, y, c.r * lit, c.g * lit, c.b * lit);
            }
        });
        return pic;
    }
}
