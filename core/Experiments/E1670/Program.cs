using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1670: crews with no arrow on the chart out of sight of the land they know, raft and ship, 15 to 120 km, by heading and time alone or with the pole star's height too: how many raise the island they meant, how far off the rest are and what they see then, how long they are lost, and the longest they are lost with nothing on the horizon to try. Also how often any land is in sight at all, by the chart's rule and standing out, by day and by night. Run: dotnet run -c Release --project core/Experiments/E1670 -- <folder> [passages a seed | clouds: the same with a cloud over fewer islands]
public static class Program
{
    enum Knows { StandsOut, ShowsAtAll, SeenNear }

    enum Crew { Swell, Sun, Star }

    struct Told
    {
        public bool raised, found, islandAtMiss, cloudAtMiss;
        public float missKm, lostWorld, lostPlay, blankPlay, blankWorld, longest, minutes;
    }

    static readonly float[] Lengths = { 15f, 40f, 80f, 120f };
    static readonly (string name, float reach)[] Airs = { ("clear", Seas.Clear), ("common", Seas.Common), ("damp", Seas.Damp) };

    const float HourSeconds = GameDay.Minutes * 60f / 24f, StickOff = 0.5f, GivesUpAfter = 2f;

    static float U(int seed, int n, int salt) => Seeded.Unit(seed, 16700, n, salt);

    static float Normal(int seed, int n, int salt) => Mathf.Sqrt(-2f * Mathf.Log(Mathf.Max(1e-6f, U(seed, n, salt)))) * Mathf.Cos(2f * Mathf.PI * U(seed, n, salt + 50));

    static Vector2 Way(float bearing) => new(Mathf.Sin(bearing * Mathf.Deg2Rad), Mathf.Cos(bearing * Mathf.Deg2Rad));

    static float RowOf(float latitude)
    {
        float low = World.South, high = World.North;
        for (int k = 0; k < 30; k++)
        {
            float mid = 0.5f * (low + high);
            if (Warmth.Latitude(mid) > latitude) high = mid;
            else low = mid;
        }
        return 0.5f * (low + high);
    }

    static float EyeOf(AskBoat boat, bool aloft) => boat == AskBoat.Raft ? 2f : aloft ? 14.9f : 6.7f;

    static float See(float reach, bool dark, float night) => reach * Seas.Seen * (dark ? night : 1f);

    static Told Sail(Seas sea, int n, int from, int to, AskBoat boat, Crew crew, float reach, float night, bool aloft, Knows by, float cloudSeen = 21000f, bool cloudByNight = false, bool[] clouds = null)
    {
        int seed = sea.seed;
        float pace = BoatPace.MetresASecond(boat), eye = EyeOf(boat, aloft), step = boat == AskBoat.Raft ? 60f : 30f;
        var target = sea.spots[to];
        var at = sea.spots[from].at;
        var line = World.Offset(at, target.at);
        float length = line.magnitude, bearing = Mathf.Atan2(line.x, line.y) * Mathf.Rad2Deg;
        float off = (crew == Crew.Swell ? 6f : 2.5f) * Normal(seed, n, 1), guessed = 1f + 0.1f * Normal(seed, n, 2), stick = StickOff * Normal(seed, n, 3);
        float hour = 6f + U(seed, n, 4) * 6f;
        at += line.normalized * sea.spots[from].width * 0.5f;
        var known = new HashSet<int> { from };
        for (int k = 0; k < sea.spots.Count; k++)
            if (by != Knows.SeenNear && sea.StandsOut(k, sea.Edge(k, at), eye, See(Airs[0].reach, false, night))) known.Add(k);
        float row = target.at.y, down = sea.belts.Trade(target.at) ? -1f : 1f, ran = 0f, spell = 0f;
        bool sure = true;
        var shown = new List<int>();
        if (crew == Crew.Star)
        {
            line -= new Vector2(down * 0.15f * length, 0f);
            bearing = Mathf.Atan2(line.x, line.y) * Mathf.Rad2Deg;
        }
        float t = 0f, planned = line.magnitude / (pace * guessed), blank = 0f, blankWorld = 0f, passedAt = -1f;
        bool onRow = false, missed = false;
        var told = new Told { missKm = -1f };
        int heading = -1;
        Vector2 cloudAt = default;
        var way = Way(bearing + off);
        while (t < planned * 3f + 40000f)
        {
            float local = Mathf.Repeat(hour + t / HourSeconds, 24f), see = See(reach, Seas.Dark(local), night);
            bool dark = Seas.Dark(local), knows = false, any = false, cloud = false;
            shown.Clear();
            float nearest = float.MaxValue, cloudNear = float.MaxValue, landNear = float.MaxValue;
            for (int k = 0; k < sea.spots.Count; k++)
            {
                float dy = Mathf.Abs(sea.spots[k].at.y - at.y);
                if (dy > 60000f) continue;
                float d = sea.Edge(k, at);
                if (d < landNear) landNear = d;
                if (d > 60000f) continue;
                if (sea.Shows(k, d, eye, see))
                {
                    if (by != Knows.SeenNear || d < 1500f || eye >= 10f && d < 8000f) shown.Add(k);
                    if (by == Knows.ShowsAtAll && sure && known.Contains(k)) knows = true;
                    if (sea.StandsOut(k, d, eye, see))
                    {
                        any = true;
                        if (k == to) { if (!missed) told.raised = true; told.found = true; }
                        if (known.Contains(k)) knows = true;
                        if (d < nearest) { nearest = d; if (missed) heading = k; }
                    }
                }
                if ((clouds == null || clouds[k]) && d < cloudSeen && d <= reach * Seas.Seen && (cloudByNight || !dark && Seas.CloudShare(local) > 0.3f) && d < cloudNear) { cloud = true; cloudNear = d; cloudAt = sea.spots[k].at; }
            }
            told.minutes += step / Hurry.TopFor(landNear, float.PositiveInfinity, pace);
            sure = knows || landNear < 300f;
            if (sure) foreach (int k in shown) known.Add(k);
            if (told.found) return told;
            if (missed && sure) { told.found = true; return told; }
            float times = Hurry.TopFor(landNear, float.PositiveInfinity, pace);
            if (!sure)
            {
                told.lostWorld += step;
                told.lostPlay += step / times;
                spell += step / times;
                told.longest = Mathf.Max(told.longest, spell);
                if (!any && !cloud) { blank += step / times; blankWorld += step; }
                else { blank = 0f; blankWorld = 0f; }
                told.blankPlay = Mathf.Max(told.blankPlay, blank);
                told.blankWorld = Mathf.Max(told.blankWorld, blankWorld);
            }
            else blank = blankWorld = spell = 0f;
            if (!missed && (crew == Crew.Star ? ran > 0.35f * length : t > planned))
            {
                missed = true;
                told.missKm = (World.Distance(at, target.at) - target.width * 0.5f) / 1000f;
                told.islandAtMiss = any;
                told.cloudAtMiss = cloud;
                heading = -1;
            }
            if (missed)
            {
                if (heading >= 0) way = Toward(at, sea.spots[heading].at);
                else if (cloud) way = Toward(at, cloudAt);
            }
            else if (crew == Crew.Star)
            {
                float up = row - RowOf(Warmth.Latitude(at.y) + stick);
                if (dark && (t > planned || Mathf.Abs(up) < 600f && t > planned * 0.7f)) onRow = true;
                if (onRow)
                {
                    way = Mathf.Abs(up) > 600f ? new Vector2(down * 0.3f, Mathf.Sign(up)).normalized : new Vector2(down, 0f);
                    if (Mathf.Abs(up) <= 600f) ran += pace * step;
                }
            }
            at = World.Wrap(at + (way * pace + sea.streams.At(at)) * step);
            at.y = Mathf.Clamp(at.y, World.South + 500f, World.North - 500f);
            t += step;
        }
        return told;
    }

    static (Seas sea, int n, int a, int b)[] Pairs(Seas[] seas, float km, int each) => seas.SelectMany(sea => Enumerable.Range(0, each * 60).Select(n =>
    {
        int a = (int)(U(sea.seed, n, 11) * sea.spots.Count), b = (int)(U(sea.seed, n, 12) * sea.spots.Count);
        float d = World.Distance(sea.spots[a].at, sea.spots[b].at) / 1000f;
        return (sea, n, a, b, ok: a != b && Mathf.Abs(d - km) < km * 0.1f);
    }).Where(p => p.ok).Select(p => (p.sea, p.n, p.a, p.b)).Take(each)).ToArray();

    static Vector2 Toward(Vector2 from, Vector2 to) => new Vector2(World.Toward(from.x, to.x), to.y - from.y).normalized;

    static float Of(IEnumerable<float> all, float share)
    {
        var s = all.OrderBy(x => x).ToArray();
        return s.Length == 0 ? 0f : s[Mathf.Clamp(Mathf.RoundToInt(share * (s.Length - 1)), 0, s.Length - 1)];
    }

    static void Clouds(string folder)
    {
        using var file = new StreamWriter(Path.Combine(folder, "clouds.md")) { NewLine = "\n" };
        void Say(string s) { Console.WriteLine(s); file.WriteLine(s); }
        var seas = new[] { 1, 2, 3 }.AsParallel().AsOrdered().Select(s => new Seas(s)).ToArray();
        var ways = new (string name, Func<Seas, bool[]> of)[] { ("every island, as the study counted", s => s.everyCloud), ("over 25 m high or 220 m round, until now", s => s.cloudsBefore), ("over 150 m high or 600 m round", s => s.clouds) };
        Say($"| clouds stand over | {string.Join(" | ", ways.Select(w => w.name))} |");
        Say("|---|---|---|---|");
        Say($"| islands with one, seeds 1 to 3 | {string.Join(" | ", ways.Select(w => string.Join(", ", seas.Select(s => $"{w.of(s).Count(c => c)} of {s.spots.Count}"))))} |");
        foreach (var (name, eye) in new[] { ("raft, 2 m", 2f), ("ship's wheel, 6.7 m", 6.7f) })
            Say($"| {name}, 14:00, common air: no island standing out and no cloud | {string.Join(" | ", ways.Select(w => $"{NothingNear(seas, eye, w.of):0}%"))} |");
        foreach (float km in new[] { 80f, 120f })
            foreach (var boat in new[] { AskBoat.Raft, AskBoat.Ship })
            {
                var pairs = Pairs(seas, km, 150);
                string Blank(Func<Seas, bool[]> of)
                {
                    var all = new Told[pairs.Length];
                    Parallel.For(0, pairs.Length, k => all[k] = Sail(pairs[k].sea, pairs[k].n, pairs[k].a, pairs[k].b, boat, Crew.Sun, Seas.Common, 0.35f, boat == AskBoat.Ship, Knows.StandsOut, clouds: of(pairs[k].sea)));
                    return $"{Of(all.Select(r => r.blankPlay / 60f), 0.9f):0.0} / {all.Max(r => r.blankPlay / 60f):0} / {100f * all.Count(r => r.blankPlay > 600f) / all.Length:0.0}%";
                }
                Say($"| {boat}, {km:0} km: longest with nothing to try, play min (nine in ten / most / over 10) | {string.Join(" | ", ways.Select(w => Blank(w.of)))} |");
            }
    }

    static float NothingNear(Seas[] seas, float eye, Func<Seas, bool[]> of)
    {
        var rows = Enumerable.Range(0, 3000).AsParallel().Select(n =>
        {
            var sea = seas[n % 3];
            var p = new Vector2(World.West + U(sea.seed, n, 71) * World.Around, World.South + U(sea.seed, n, 72) * World.NorthSouth);
            bool any = false;
            for (int k = 0; k < sea.spots.Count; k++)
            {
                float d = sea.Edge(k, p);
                if (d < 200f) return (false, false);
                any |= sea.StandsOut(k, d, eye, Seas.Common * Seas.Seen) || of(sea)[k] && d < 21000f;
            }
            return (true, !any);
        }).Where(r => r.Item1).ToArray();
        return 100f * rows.Count(r => r.Item2) / rows.Length;
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1670";
        int each = args.Length > 1 && int.TryParse(args[1], out int asked) ? asked : 150;
        Directory.CreateDirectory(folder);
        if (args.Length > 1 && args[1] == "sheets")
        {
            Sheets.Draw(folder);
            return;
        }
        if (args.Length > 1 && args[1] == "clouds")
        {
            Clouds(folder);
            return;
        }
        using var file = new StreamWriter(Path.Combine(folder, "numbers.md")) { NewLine = "\n" };
        void Say(string s) { Console.WriteLine(s); file.WriteLine(s); }
        var seas = new[] { 1, 2, 3 }.AsParallel().AsOrdered().Select(s => new Seas(s)).ToArray();
        Say("# #1670: no arrow out of sight of known land");
        Say("");
        Say("## How often is there any land in sight at all?");
        Say("");
        Say("3,000 places at sea a row, three seeds. Night is counted as a share of the day's sight.");
        Say("");
        Say("| eye | air | light | nothing by the chart's rule | nothing standing out | no island's cloud drawn near either, at 14:00 |");
        Say("|---|---|---|---|---|---|");
        foreach (var (eyeName, eye) in new[] { ("raft, 2 m", 2f), ("ship's wheel, 6.7 m", 6.7f), ("crow's nest, 14.9 m", 14.9f) })
            foreach (var (air, reach) in Airs)
                foreach (var (light, share) in new[] { ("day", 1f), ("full moon", 0.5f), ("no moon", 0.25f) })
                {
                    var rows = Enumerable.Range(0, 3000).AsParallel().Select(n =>
                    {
                        var sea = seas[n % 3];
                        var p = new Vector2(World.West + U(sea.seed, n, 71) * World.Around, World.South + U(sea.seed, n, 72) * World.NorthSouth);
                        bool shows = false, stands = false, cloud = false;
                        for (int k = 0; k < sea.spots.Count; k++)
                        {
                            float d = sea.Edge(k, p);
                            if (d < 200f) return (false, false, false, false);
                            shows |= sea.Shows(k, d, eye, reach * Seas.Seen * share);
                            stands |= sea.StandsOut(k, d, eye, reach * Seas.Seen * share);
                            cloud |= d < 21000f && d < reach * Seas.Seen;
                        }
                        return (true, !shows, !stands, !stands && !cloud);
                    }).Where(r => r.Item1).ToArray();
                    float Share(Func<(bool, bool, bool, bool), bool> f) => 100f * rows.Count(f) / rows.Length;
                    Say($"| {eyeName} | {air} | {light} | {Share(r => r.Item2):0}% | {Share(r => r.Item3):0}% | {(light == "day" ? $"{Share(r => r.Item4):0}%" : "none by night")} |");
                }
        Say("");
        Say("## Passages");
        Say("");
        Say("From an island to another at the length named (a tenth either way), leaving between 6 and 12. Whatever shows while she is on the chart is charted. She goes off it when no charted island stands out, and is on it again when one does or the crew lands. Play minutes are hurried as the game does it; world minutes are at the helm. Blank is the longest spell lost with no land standing out and no island's cloud.");
        Say("");
        Say("| km | boat | steers by | air | raise it | the rest are off by, km (middle, nine in ten) | of them see an island / only a cloud / neither | then find land | off the chart, share of the passages / play min (middle, nine in ten) / longest spell (nine in ten) | blank, play min (middle, nine in ten, most) | blank at the helm, min (nine in ten) |");
        Say("|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (float km in Lengths)
        {
            var pairs = Pairs(seas, km, each);
            foreach (var boat in new[] { AskBoat.Raft, AskBoat.Ship })
                foreach (Crew crew in Enum.GetValues(typeof(Crew)))
                    foreach (var (air, reach) in crew == Crew.Sun ? Airs : Airs.Skip(1).Take(1))
                    {
                        var all = new Told[pairs.Length];
                        Parallel.For(0, pairs.Length, k => all[k] = Sail(pairs[k].sea, pairs[k].n, pairs[k].a, pairs[k].b, boat, crew, reach, 0.35f, boat == AskBoat.Ship, Knows.StandsOut));
                        var rest = all.Where(r => !r.raised).ToArray();
                        string See(Func<Told, bool> f) => rest.Length == 0 ? "-" : $"{100f * rest.Count(f) / rest.Length:0}%";
                        Say($"| {km:0} | {boat} | {(crew == Crew.Swell ? "swell" : crew == Crew.Sun ? "sun and stars" : "star's row")} | {air} | {100f * all.Count(r => r.raised) / all.Length:0}% | {Of(rest.Select(r => r.missKm), 0.5f):0} / {Of(rest.Select(r => r.missKm), 0.9f):0} | {See(r => r.islandAtMiss)} / {See(r => !r.islandAtMiss && r.cloudAtMiss)} / {See(r => !r.islandAtMiss && !r.cloudAtMiss)} | {See(r => r.found)} | {100f * all.Count(r => r.lostPlay > 0f) / all.Length:0}% / {Of(all.Select(r => r.lostPlay / 60f), 0.5f):0} / {Of(all.Select(r => r.lostPlay / 60f), 0.9f):0} / {Of(all.Select(r => r.longest / 60f), 0.9f):0} | {Of(all.Select(r => r.blankPlay / 60f), 0.5f):0.0} / {Of(all.Select(r => r.blankPlay / 60f), 0.9f):0.0} / {all.Max(r => r.blankPlay / 60f):0.0} | {Of(all.Select(r => r.blankWorld / 60f), 0.9f):0} |");
                    }
        }
        Say("");
        Say("## Which rule keeps her on the chart?");
        Say("");
        Say("By the sun and stars in common air: a charted island standing out keeps her, or any part of one that shows at all, or only one the crew has been near (1.5 km, or 8 km from the crow's nest) or on. Each cell: share of the play minutes off the chart / longest spell off it, play min (middle / nine in ten) / longest of that with nothing to try (nine in ten / most).");
        Say("");
        Say("| km | boat | any charted land standing out | any charted land that shows at all | only land known from near |");
        Say("|---|---|---|---|---|");
        foreach (float km in Lengths)
            foreach (var boat in new[] { AskBoat.Raft, AskBoat.Ship })
            {
                var pairs = Pairs(seas, km, each);
                string Off(Knows by)
                {
                    var all = new Told[pairs.Length];
                    Parallel.For(0, pairs.Length, k => all[k] = Sail(pairs[k].sea, pairs[k].n, pairs[k].a, pairs[k].b, boat, Crew.Sun, Seas.Common, 0.35f, boat == AskBoat.Ship, by));
                    return $"{100f * all.Sum(r => r.lostPlay) / all.Sum(r => r.minutes):0}% / {Of(all.Select(r => r.longest / 60f), 0.5f):0} / {Of(all.Select(r => r.longest / 60f), 0.9f):0} / {Of(all.Select(r => r.blankPlay / 60f), 0.9f):0.0} / {all.Max(r => r.blankPlay / 60f):0}";
                }
                Say($"| {km:0} | {boat} | {Off(Knows.StandsOut)} | {Off(Knows.ShowsAtAll)} | {Off(Knows.SeenNear)} |");
            }
        Say("");
        Say("## Which sign should be stronger?");
        Say("");
        Say("The longest spell off the chart with nothing to try, play min (nine in ten / most / share of the passages over 10), by the sun and stars in common air, if an island's cloud were drawn further off or stood through the night.");
        Say("");
        Say("| km | boat | as it is, 21 km by day | 30 km | 40 km | 40 km, and by night too |");
        Say("|---|---|---|---|---|---|");
        foreach (float km in new[] { 80f, 120f })
            foreach (var boat in new[] { AskBoat.Raft, AskBoat.Ship })
            {
                var pairs = Pairs(seas, km, each);
                string Blank(float seen, bool byNight)
                {
                    var all = new Told[pairs.Length];
                    Parallel.For(0, pairs.Length, k => all[k] = Sail(pairs[k].sea, pairs[k].n, pairs[k].a, pairs[k].b, boat, Crew.Sun, Seas.Common, 0.35f, boat == AskBoat.Ship, Knows.StandsOut, seen, byNight));
                    return $"{Of(all.Select(r => r.blankPlay / 60f), 0.9f):0.0} / {all.Max(r => r.blankPlay / 60f):0} / {100f * all.Count(r => r.blankPlay > 600f) / all.Length:0.0}%";
                }
                Say($"| {km:0} | {boat} | {Blank(21000f, false)} | {Blank(30000f, false)} | {Blank(40000f, false)} | {Blank(40000f, true)} |");
            }
        Say("");
        Say("## What does the one aloft add?");
        Say("");
        Say("The ship by the sun and stars with nobody in the crow's nest (eyes 6.7 m up at the wheel) and with a mate there all the way (14.9 m). Each cell: raise the island / share of the play minutes off the chart / longest with nothing to try, play min (nine in ten).");
        Say("");
        Say("| km | air | from the wheel | from the nest |");
        Say("|---|---|---|---|");
        foreach (float km in new[] { 40f, 80f, 120f })
            foreach (var (air, reach) in Airs.Skip(1))
            {
                var pairs = Pairs(seas, km, each);
                string From(bool aloft)
                {
                    var all = new Told[pairs.Length];
                    Parallel.For(0, pairs.Length, k => all[k] = Sail(pairs[k].sea, pairs[k].n, pairs[k].a, pairs[k].b, AskBoat.Ship, Crew.Sun, reach, 0.35f, aloft, Knows.StandsOut));
                    return $"{100f * all.Count(r => r.raised) / all.Length:0}% / {100f * all.Sum(r => r.lostPlay) / all.Sum(r => r.minutes):0.0}% / {Of(all.Select(r => r.blankPlay / 60f), 0.9f):0.0}";
                }
                Say($"| {km:0} | {air} | {From(false)} | {From(true)} |");
            }
    }
}
