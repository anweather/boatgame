using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1295: would a calm as a drifting disc of still air (CalmDiscs, behind -calm-discs), its dead air ending at a sharp edge, be met on a crossing, hold a boat, and be cleared by steering round it from first sight at 5, 2 or 0.5 km.
public static class Program
{
    const int Seed = 1;
    const double Step = 10.0;
    const float Dead = 0.05f, Sail = 3f, Row = 1f, Margin = 300f, Seen = 0.5f;
    static readonly float[] Sights = { 0f, 500f, 2000f, 5000f };

    static Vector2[] Around(float km, int count, float turn)
    {
        var list = new Vector2[count];
        for (int k = 0; k < count; k++)
        {
            float a = (k * 360f / count + turn) * Mathf.Deg2Rad;
            list[k] = World.HomeCentre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * km * 1000f;
        }
        return list;
    }

    sealed class Census
    {
        public long dead, samples;
        public List<double> spells = new();
    }

    sealed class Variant
    {
        public string name;
        public bool discs;
        public float least, most, every;
    }

    static readonly Variant[] Variants =
    {
        new() { name = "today", discs = false },
        new() { name = "short discs", discs = true, least = 480f, most = 1200f, every = 1f },
        new() { name = "long discs", discs = true, least = 1800f, most = 5400f, every = 4f },
    };

    static void Set(Variant v)
    {
        CalmDiscs.On = v.discs;
        if (!v.discs) return;
        CalmDiscs.LeastLasts = v.least;
        CalmDiscs.MostLasts = v.most;
        CalmDiscs.OwnEvery = v.every;
    }

    static Census Count(bool discs, Vector2[] places, double from, double span)
    {
        CalmDiscs.On = discs;
        var pace = PaceSettings.Default;
        var each = new Census[places.Length];
        Parallel.For(0, places.Length, p =>
        {
            var r = new Census();
            double began = double.NaN;
            for (double t = from; t < from + span; t += Step)
            {
                bool dead = Calm.Factor(Seed, places[p], pace.Weather(t), pace, 0f, null, 0f) < Dead;
                r.samples++;
                if (dead)
                {
                    r.dead++;
                    if (double.IsNaN(began)) began = t;
                }
                else if (!double.IsNaN(began))
                {
                    r.spells.Add(t - began);
                    began = double.NaN;
                }
            }
            each[p] = r;
        });
        var all = new Census();
        foreach (var r in each)
        {
            all.dead += r.dead;
            all.samples += r.samples;
            all.spells.AddRange(r.spells);
        }
        return all;
    }

    sealed class Crossing
    {
        public double leaves, took, straight, held;
        public bool met, sawOne, formed;
        public float sight;
        public Vector2 from, to;
    }

    static bool FormedAround(double clock, Vector2 at, List<(double clock, Vector2 at)> track, List<CalmDiscs.Disc> near)
    {
        var pace = PaceSettings.Default;
        CalmDiscs.Near(Seed, clock, pace, at, 0f, near);
        foreach (var d in near)
        {
            if (CalmDiscs.Inside(d, at, clock) < 0.5f) continue;
            double born = d.start - CalmDiscs.Ahead(pace);
            var then = born <= track[0].clock ? track[0].at : track.First(p => p.clock >= born).at;
            if (CalmDiscs.Inside(d, then, born) > 0f) return true;
        }
        return false;
    }

    static bool Trace;

    static Crossing Sailed(bool discs, Vector2 from, Vector2 to, double leaves, float sight, List<CalmDiscs.Disc> near)
    {
        var pace = PaceSettings.Default;
        var c = new Crossing { leaves = leaves, sight = sight, from = from, to = to, straight = (to - from).magnitude / Sail };
        var at = from;
        var track = new List<(double clock, Vector2 at)>();
        double t = leaves, end = leaves + 6.0 * c.straight + 3600.0;
        float eases = (float)CalmDiscs.Ahead(pace);
        while ((to - at).magnitude > Sail * (float)Step && t < end)
        {
            double weather = pace.Weather(t), clock = Storms.Clock(weather, pace);
            float f = Calm.Factor(Seed, at, weather, pace, 0f, null, 0f);
            track.Add((clock, at));
            if (f < Dead)
            {
                if (!c.met && discs) c.formed = FormedAround(clock, at, track, near);
                c.met = true;
                c.held += Step;
            }
            var way = (to - at).normalized;
            if (discs && sight > 0f)
            {
                CalmDiscs.Near(Seed, clock, pace, at, sight, near);
                foreach (var d in near)
                {
                    if (Trace) Console.WriteLine($"t {t - leaves:0} d {World.Distance(d.At(clock), at):0} r {d.radius:0} shape {Calm.Shape((float)(clock - d.start), d.lasts, eases):0.00} f {f:0.00}");
                    if (Calm.Shape((float)(clock - d.start), d.lasts, eases) > Seen) continue;
                    var mid = World.Near(d.At(clock), at);
                    var off = mid - at;
                    float dist = off.magnitude, keep = d.radius + Margin;
                    if (dist - d.radius > sight || dist <= d.radius + CalmDiscs.Edge) continue;
                    keep = Mathf.Min(keep, 0.999f * dist);
                    c.sawOne = true;
                    float side = Mathf.Asin(Mathf.Clamp01(keep / dist)), toMid = Mathf.Atan2(off.y, off.x), toWay = Mathf.Atan2(way.y, way.x);
                    float apart = Mathf.DeltaAngle(toMid * Mathf.Rad2Deg, toWay * Mathf.Rad2Deg) * Mathf.Deg2Rad;
                    if (Mathf.Abs(apart) >= side || Vector2.Dot(off, to - at) <= 0f || dist > (to - at).magnitude + keep) continue;
                    float turned = toMid + (apart >= 0f ? side : -side);
                    way = new Vector2(Mathf.Cos(turned), Mathf.Sin(turned));
                }
            }
            at += way * Mathf.Max(Sail * f, Row) * (float)Step;
            t += Step;
        }
        c.took = t - leaves;
        return c;
    }

    static readonly Vector2[] Ring = Around(10f, 16, 0f);

    const int Over = 5;

    static List<Crossing> Crossings(bool discs, float sight, double from, double span, double every)
    {
        CalmDiscs.On = discs;
        var all = new List<Crossing>[Ring.Length];
        Parallel.For(0, Ring.Length, k =>
        {
            var near = new List<CalmDiscs.Disc>();
            var list = new List<Crossing>();
            for (double t = from + k * every / Ring.Length; t < from + span; t += every)
                list.Add(Sailed(discs, Ring[k], Ring[(k + Over) % Ring.Length], t, sight, near));
            all[k] = list;
        });
        return all.SelectMany(x => x).ToList();
    }

    static void Map(string path, Vector2 middle, double t, string title, List<Crossing> tracks)
    {
        const int Side = 480, Head = 24;
        const float Metres = 125f;
        var pace = PaceSettings.Default;
        var png = new Png(Side * 2, Side + Head);
        for (int y = 0; y < png.height; y++)
            for (int x = 0; x < png.width; x++) png.Set(x, y, 16, 20, 26);
        for (int k = 0; k < 2; k++)
        {
            CalmDiscs.On = k == 1;
            var s = new WeatherCells.Systems();
            WeatherCells.Now(Seed, pace.Weather(t), pace, middle, s, 60000f);
            int ox = k * Side;
            Parallel.For(0, Side, py =>
            {
                for (int px = 0; px < Side; px++)
                {
                    var xz = middle + new Vector2((px - Side / 2) * Metres, (Side / 2 - py) * Metres);
                    var l = WeatherCells.At(Seed, xz, Vector2.zero, s).Seen;
                    float cloud = Mathf.Clamp01((l.humidity - 0.45f) * 2f);
                    float r = 28f + 100f * cloud, g = 44f + 100f * cloud, b = 60f + 100f * cloud;
                    float calm = 1f - Calm.Regional(Seed, xz, pace.Weather(t), pace);
                    if (calm > 0.02f)
                    {
                        r = Mathf.Lerp(r, 150f, calm);
                        g = Mathf.Lerp(g, 225f, calm);
                        b = Mathf.Lerp(b, 215f, calm);
                    }
                    if (l.storm >= 0.5f)
                    {
                        r = 40f;
                        g = 70f;
                        b = 170f;
                    }
                    png.Set(ox + px, Head + py, (byte)Mathf.Clamp(r, 0f, 255f), (byte)Mathf.Clamp(g, 0f, 255f), (byte)Mathf.Clamp(b, 0f, 255f));
                }
            });
            if (k == 1)
            {
                var near = new List<CalmDiscs.Disc>();
                CalmDiscs.Near(Seed, Storms.Clock(pace.Weather(t), pace), pace, middle, 40000f, near);
                foreach (var d in near)
                {
                    var c = World.Near(d.At(Storms.Clock(pace.Weather(t), pace)), middle);
                    for (int a = 0; a < 40; a++)
                    {
                        var p = c + d.drift * (a * 30f);
                        int px = ox + Side / 2 + (int)((p.x - middle.x) / Metres), py = Head + Side / 2 - (int)((p.y - middle.y) / Metres);
                        if (px > ox && px < ox + Side && py > Head && py < png.height) png.Set(px, py, d.trailing ? (byte)240 : (byte)250, d.trailing ? (byte)150 : (byte)250, d.trailing ? (byte)60 : (byte)250);
                    }
                }
            }
            foreach (var c in tracks)
                for (int a = 0; a <= 200; a++)
                {
                    var p = Vector2.Lerp(c.from, c.to, a / 200f);
                    int px = ox + Side / 2 + (int)((p.x - middle.x) / Metres), py = Head + Side / 2 - (int)((p.y - middle.y) / Metres);
                    if (px > ox && px < ox + Side && py > Head && py < png.height) png.Set(px, py, 200, 200, 120);
                }
            for (int dy = -3; dy <= 3; dy++)
                for (int dx = -3; dx <= 3; dx++)
                {
                    int px = ox + Side / 2 + (int)((World.HomeCentre.x - middle.x) / Metres) + dx, py = Head + Side / 2 - (int)((World.HomeCentre.y - middle.y) / Metres) + dy;
                    if (px > ox && px < ox + Side && py > Head && py < png.height) png.Set(px, py, 230, 60, 50);
                }
            Font.Write(png, ox + 6, 6, $"{(k == 1 ? "calm discs" : "today")}  {title}", 2, 230, 230, 230);
        }
        png.Save(path);
    }

    static string Min(double seconds) => (seconds / 60.0).ToString("0.0", CultureInfo.InvariantCulture);

    static double Pct(IList<double> xs, double p) => xs.Count == 0 ? 0 : xs.OrderBy(x => x).ElementAt(Math.Min(xs.Count - 1, (int)(p * xs.Count)));

    public static void Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = args.Length > 0 ? args[0] : "docs/research/experiments/1295-calm-discs";
        int days = args.Length > 1 ? int.Parse(args[1]) : 40;
        Directory.CreateDirectory(folder);
        var pace = PaceSettings.Default;
        var one = Environment.GetEnvironmentVariable("E1295_ONE");
        if (one != null)
        {
            var w = one.Split(',');
            Set(Variants[int.Parse(w[0])]);
            Trace = true;
            int r = int.Parse(w[2]);
            var c = Sailed(true, Ring[r], Ring[(r + Over) % Ring.Length], double.Parse(w[1]), float.Parse(w[3]), new List<CalmDiscs.Disc>());
            Console.WriteLine($"met {c.met} formed {c.formed} held {c.held}");
            return;
        }
        var places = Around(10f, 8, 0f).Concat(Around(20f, 8, 22.5f)).Concat(Around(40f, 8, 0f)).ToArray();
        double from = Storms.QuietSeconds(pace) + 600.0, span = days * pace.DaySeconds;
        var o = new List<string>
        {
            $"# Experiment #1295's numbers: seed {Seed}, {places.Length} open-sea places 10, 20 and 40 km round home, {days} days of the pace ({span / 3600.0:0.0} hours of play each), sampled every {Step} s; dead air where the wind is under {Dead} of its own",
            "",
            "| | dead air | a calm an hour at a place | a calm, median | longest |",
            "|---|---|---|---|---|",
        };
        foreach (var v in Variants)
        {
            Set(v);
            var r = Count(v.discs, places, from, span);
            o.Add($"| {v.name} | {r.dead / (double)r.samples:P2} | {r.spells.Count / (span * places.Length / 3600.0):0.00} | {Min(Pct(r.spells, 0.5))} min | {Min(r.spells.Count > 0 ? r.spells.Max() : 0)} min |");
            Console.WriteLine(o[^1]);
        }
        o.Add("");
        foreach (var v in Variants.Where(x => x.discs))
        {
            Set(v);
            var seen = new Dictionary<(double, float), CalmDiscs.Disc>();
            var near = new List<CalmDiscs.Disc>();
            for (double t = from; t < from + span; t += 300.0)
            {
                CalmDiscs.Near(Seed, Storms.Clock(pace.Weather(t), pace), pace, World.HomeCentre, 40000f, near);
                foreach (var d in near) seen[(d.start, d.radius)] = d;
            }
            var all = seen.Values.ToList();
            o.Add($"{v.name}: {all.Count} discs came within 40 km of home's middle, {all.Count(d => d.trailing)} of them left where a storm died; across {Pct(all.Select(d => 2.0 * d.radius).ToList(), 0.5) / 1000.0:0.0} km at the median, drifting {Pct(all.Select(d => (double)d.drift.magnitude).ToList(), 0.5):0.00} m/s, dead {Min(Pct(all.Select(d => (double)d.lasts).ToList(), 0.5))} min.");
            Console.WriteLine(o[^1]);
        }
        double every = 600.0;
        o.Add("");
        o.Add($"## Crossings: across the open sea round home, from each of 16 places on a ring 10 km out to the place {Over} round from it ({(Ring[0] - Ring[Over]).magnitude / 1000f:0.0} km, passing {(0.5f * (Ring[0] + Ring[Over]) - World.HomeCentre).magnitude / 1000f:0.0} km from home's middle), one leaving each place every {every / 60:0} min for {days} days, sailing {Sail} m/s times the wind's share, rowing {Row} m/s at least; steering round a disc seen within the sight once its wind is half gone, {Margin} m clear of its edge");
        o.Add("");
        o.Add("| | sight | crossings | met dead air | of those, the calm formed round her | held, median of those met | held, longest | time lost to calms, mean a crossing | met with no steering, cleared by steering |");
        o.Add("|---|---|---|---|---|---|---|---|---|");
        List<Crossing> blind = null, shownBlind = null;
        Variant shownVariant = null;
        foreach (var v in Variants)
        {
            List<Crossing> unsteered = null;
            foreach (float sight in v.discs ? Sights : new[] { 0f })
            {
                Set(v);
                var cs = Crossings(v.discs, sight, from, span, every);
                if (sight == 0f) unsteered = cs;
                var met = cs.Where(x => x.met).ToList();
                string cleared = "", formed = v.discs && sight == 0f && met.Count > 0 ? $"{met.Count(x => x.formed) / (double)met.Count:P0}" : "";
                if (v.discs && sight > 0f)
                {
                    var was = unsteered.Select((x, i) => (x, i)).Where(p => p.x.met).Select(p => p.i).ToList();
                    var could = was.Where(i => !unsteered[i].formed).ToList();
                    cleared = was.Count > 0 ? $"{was.Count(i => !cs[i].met) / (double)was.Count:P0} of {was.Count} ({(could.Count > 0 ? could.Count(i => !cs[i].met) / (double)could.Count : 0):P0} of the {could.Count} it did not form round)" : "none met";
                }
                double lost = cs.Average(x => x.took - x.straight);
                o.Add($"| {v.name} | {(sight > 0f ? $"{sight / 1000f:0.#} km" : "none")} | {cs.Count} | {met.Count / (double)cs.Count:P1} | {formed} | {Min(Pct(met.Select(x => x.held).ToList(), 0.5))} min | {Min(met.Count > 0 ? met.Max(x => x.held) : 0)} min | {Min(lost)} min | {cleared} |");
                Console.WriteLine(o[^1]);
            }
            if (v.discs && (shownBlind == null || v.name == "long discs"))
            {
                shownBlind = unsteered;
                shownVariant = v;
            }
        }
        blind = shownBlind;
        Set(shownVariant);
        var shown = blind?.Where(x => x.met).OrderByDescending(x => x.held).FirstOrDefault();
        if (shown != null)
        {
            var near = new List<CalmDiscs.Disc>();
            Set(shownVariant);
            double when = shown.leaves;
            for (double t = shown.leaves; t < shown.leaves + shown.took; t += 60.0)
                if (Calm.Factor(Seed, Vector2.Lerp(shown.from, shown.to, (float)((t - shown.leaves) / shown.took)), pace.Weather(t), pace, 0f, null, 0f) < Dead)
                {
                    when = t;
                    break;
                }
            CalmDiscs.Near(Seed, Storms.Clock(pace.Weather(when), pace), pace, World.HomeCentre, 30000f, near);
            Map(Path.Combine(folder, "map.png"), World.HomeCentre, when, $"t {when:0} s", blind.Where(x => x.leaves == shown.leaves).ToList());
            o.Add("");
            o.Add($"The map: `map.png`, {shownVariant.name}, 60 km square round home's middle at {when:0} s of the weather, as the longest-held crossing met its calm; teal the dead and easing air, blue the storms' rain, the yellow lines the crossings leaving then, white dots a disc's drift over the next 20 minutes (orange one left by a storm). {near.Count} discs within 30 km then, {near.Count(d => d.trailing)} left by storms.");
            o.Add($"Views: from the crossing's eye at {when:0} s, -calm-discs -weather-start {when - 2400.0:0}");
        }
        Set(Variants[2]);
        var nearby = new List<CalmDiscs.Disc>();
        for (double t = from; t < from + span; t += 300.0)
        {
            double clock = Storms.Clock(pace.Weather(t), pace);
            CalmDiscs.Near(Seed, clock, pace, World.HomeCentre, 40000f, nearby);
            var left = nearby.Where(d => d.trailing && clock - d.start > 0 && clock - d.start < 900).ToList();
            if (left.Count == 0) continue;
            var d0 = left[0];
            var mid = World.Near(d0.At(clock), World.HomeCentre);
            Map(Path.Combine(folder, "map-left-by-a-storm.png"), mid, t, $"t {t:0} s", new List<Crossing>());
            o.Add($"The map `map-left-by-a-storm.png`: long discs, 60 km square round a disc left where a storm died ({mid.x:0}, {mid.y:0}), {clock - d0.start:0} s into its dead air at {t:0} s; the storm's rain gone on along its way.");
            Console.WriteLine(o[^1]);
            break;
        }
        File.WriteAllLines(Path.Combine(folder, "first-write-up-numbers.md"), o);
        Console.WriteLine($"wrote {Path.Combine(folder, "first-write-up-numbers.md")}");
    }
}
