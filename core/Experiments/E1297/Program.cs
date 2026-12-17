using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1297: would a fog bank as a long oval lying along the wind and drifting with it (FogBanks, behind -fog-banks) be met on a crossing, how long would it hold a boat, and what does going round it cost against waiting it out, from first sight at 5 or 1 km.
public static class Program
{
    const int Seed = 1;
    const double Step = 10.0;
    const float Thick = 0.5f, Sail = 3f, Row = 1f, Margin = 300f, Formed = 0.5f;
    static readonly float[] Sights = { 1000f, 5000f };

    enum Way { Through, Round, Wait }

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
        public long fog, samples;
        public List<double> spells = new();
    }

    static Census Count(bool banks, Vector2[] places, double from, double span)
    {
        FogBanks.On = banks;
        var pace = PaceSettings.Default;
        var each = new Census[places.Length];
        Parallel.For(0, places.Length, p =>
        {
            var r = new Census();
            double began = double.NaN;
            for (double t = from; t < from + span; t += Step)
            {
                bool fog = Fog.At(Seed, places[p], pace.Weather(t), pace).fog >= Thick;
                r.samples++;
                if (fog)
                {
                    r.fog++;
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
            all.fog += r.fog;
            all.samples += r.samples;
            all.spells.AddRange(r.spells);
        }
        return all;
    }

    sealed class Crossing
    {
        public double leaves, took, straight, inFog, waited;
        public bool met, formed;
        public Vector2 from, to;
    }

    static bool Blocks(in FogBanks.Bank b, Vector2 at, Vector2 to, double clock)
    {
        for (int k = 0; k <= 40; k++)
            if (b.EdgeFrom(Vector2.Lerp(at, to, k / 40f), clock) < Margin) return true;
        return false;
    }

    static Vector2 RoundIt(in FogBanks.Bank b, Vector2 at, Vector2 to, double clock)
    {
        var mid = World.Near(b.At(clock), at);
        var across = new Vector2(-b.along.y, b.along.x);
        float aim = Mathf.Atan2(to.y - at.y, to.x - at.x), left = 0f, right = 0f;
        for (int k = 0; k < 72; k++)
        {
            float a = k * Mathf.PI / 36f;
            var p = mid + b.along * ((b.halfLong + Margin) * Mathf.Cos(a)) + across * ((b.halfWide + Margin) * Mathf.Sin(a));
            float off = Mathf.DeltaAngle(aim * Mathf.Rad2Deg, Mathf.Atan2(p.y - at.y, p.x - at.x) * Mathf.Rad2Deg);
            left = Mathf.Max(left, off);
            right = Mathf.Min(right, off);
        }
        float turn = (left < -right ? left + 2f : right - 2f) * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(aim + turn), Mathf.Sin(aim + turn));
    }

    static bool FormedAround(double clock, Vector2 at, List<(double clock, Vector2 at)> track, List<FogBanks.Bank> near)
    {
        var pace = PaceSettings.Default;
        FogBanks.Near(Seed, clock, pace, at, 0f, near);
        foreach (var b in near)
        {
            if (b.EdgeFrom(at, clock) > 0f) continue;
            var then = b.start <= track[0].clock ? track[0].at : track.First(p => p.clock >= b.start).at;
            if (b.EdgeFrom(then, Math.Max(b.start, track[0].clock)) < Margin) return true;
        }
        return false;
    }

    static Crossing Sailed(Way way, float sight, Vector2 from, Vector2 to, double leaves, List<FogBanks.Bank> near)
    {
        var pace = PaceSettings.Default;
        var c = new Crossing { leaves = leaves, from = from, to = to, straight = (to - from).magnitude / Sail };
        var at = from;
        var track = new List<(double clock, Vector2 at)>();
        double t = leaves, end = leaves + 6.0 * c.straight + 7200.0;
        while ((to - at).magnitude > Sail * (float)Step && t < end)
        {
            double weather = pace.Weather(t), clock = Storms.Clock(weather, pace);
            var a = Fog.At(Seed, at, weather, pace);
            bool inFog = a.fog >= Thick;
            track.Add((clock, at));
            if (inFog)
            {
                if (!c.met && FogBanks.On) c.formed = FormedAround(clock, at, track, near);
                c.met = true;
                c.inFog += Step;
            }
            var heading = (to - at).normalized;
            float speed = Mathf.Max(Sail * (1f - (1f - Fog.FogWind) * a.ease), Row);
            if (way != Way.Through && !inFog)
            {
                FogBanks.Near(Seed, clock, pace, at, sight, near);
                foreach (var b in near)
                {
                    float edge = b.EdgeFrom(at, clock);
                    if (b.Life(clock) < Formed || edge > sight || edge < Margin || !Blocks(b, at, to, clock)) continue;
                    if (way == Way.Wait)
                    {
                        speed = 0f;
                        c.waited += Step;
                    }
                    else heading = RoundIt(b, at, to, clock);
                    break;
                }
            }
            at += heading * speed * (float)Step;
            t += Step;
        }
        c.took = t - leaves;
        return c;
    }

    static readonly Vector2[] Ring = Around(10f, 16, 0f);

    const int Over = 5;

    static List<Crossing> Crossings(Way way, float sight, double from, double span, double every)
    {
        var all = new List<Crossing>[Ring.Length];
        Parallel.For(0, Ring.Length, k =>
        {
            var near = new List<FogBanks.Bank>();
            var list = new List<Crossing>();
            for (double t = from + k * every / Ring.Length; t < from + span; t += every)
                list.Add(Sailed(way, sight, Ring[k], Ring[(k + Over) % Ring.Length], t, near));
            all[k] = list;
        });
        return all.SelectMany(x => x).ToList();
    }

    static void Map(string path, Vector2 middle, double t, string title)
    {
        const int Side = 480, Head = 24;
        const float Metres = 125f;
        var pace = PaceSettings.Default;
        var png = new Png(Side * 2, Side + Head);
        for (int y = 0; y < png.height; y++)
            for (int x = 0; x < png.width; x++) png.Set(x, y, 16, 20, 26);
        for (int k = 0; k < 2; k++)
        {
            FogBanks.On = k == 1;
            int ox = k * Side;
            Parallel.For(0, Side, py =>
            {
                for (int px = 0; px < Side; px++)
                {
                    var xz = middle + new Vector2((px - Side / 2) * Metres, (Side / 2 - py) * Metres);
                    var a = Fog.At(Seed, xz, pace.Weather(t), pace);
                    float r = Mathf.Lerp(28f, 120f, a.haze * 0.5f), g = Mathf.Lerp(44f, 130f, a.haze * 0.5f), b = Mathf.Lerp(60f, 140f, a.haze * 0.5f);
                    r = Mathf.Lerp(r, 220f, a.fog);
                    g = Mathf.Lerp(g, 222f, a.fog);
                    b = Mathf.Lerp(b, 225f, a.fog);
                    png.Set(ox + px, Head + py, (byte)Mathf.Clamp(r, 0f, 255f), (byte)Mathf.Clamp(g, 0f, 255f), (byte)Mathf.Clamp(b, 0f, 255f));
                }
            });
            if (k == 1)
            {
                var near = new List<FogBanks.Bank>();
                double clock = Storms.Clock(pace.Weather(t), pace);
                FogBanks.Near(Seed, clock, pace, middle, 40000f, near);
                foreach (var bank in near)
                {
                    var c = World.Near(bank.At(clock), middle);
                    for (int a = 0; a < 40; a++)
                    {
                        var p = c + bank.drift * (a * 30f);
                        int px = ox + Side / 2 + (int)((p.x - middle.x) / Metres), py = Head + Side / 2 - (int)((p.y - middle.y) / Metres);
                        if (px > ox && px < ox + Side && py > Head && py < png.height) png.Set(px, py, 240, 150, 60);
                    }
                }
            }
            for (int a = 0; a < Ring.Length; a++)
                for (int s = 0; s <= 200; s += 4)
                {
                    var p = Vector2.Lerp(Ring[a], Ring[(a + Over) % Ring.Length], s / 200f);
                    int px = ox + Side / 2 + (int)((p.x - middle.x) / Metres), py = Head + Side / 2 - (int)((p.y - middle.y) / Metres);
                    if (px > ox && px < ox + Side && py > Head && py < png.height) png.Set(px, py, 200, 200, 120);
                }
            Font.Write(png, ox + 6, 6, $"{(k == 1 ? "fog banks" : "today")}  {title}", 2, 230, 230, 230);
        }
        png.Save(path);
    }

    static string Min(double seconds) => (seconds / 60.0).ToString("0.0", CultureInfo.InvariantCulture);

    static double Pct(IList<double> xs, double p) => xs.Count == 0 ? 0 : xs.OrderBy(x => x).ElementAt(Math.Min(xs.Count - 1, (int)(p * xs.Count)));

    public static void Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = args.Length > 0 ? args[0] : "docs/research/experiments/1297-fog-banks";
        int days = args.Length > 1 ? int.Parse(args[1]) : 40;
        Directory.CreateDirectory(folder);
        var pace = PaceSettings.Default;
        var places = Around(10f, 8, 0f).Concat(Around(20f, 8, 22.5f)).Concat(Around(40f, 8, 0f)).ToArray();
        double from = Storms.QuietSeconds(pace) + 600.0, span = days * pace.DaySeconds;
        var o = new List<string>
        {
            $"# Experiment #1297's numbers: seed {Seed}, {places.Length} open-sea places 10, 20 and 40 km round home, {days} days of the pace ({span / 3600.0:0.0} hours of play each), sampled every {Step} s; in fog where the fog is {Thick} or more",
            "",
            "| | in fog | a fog an hour at a place | a fog, median | longest |",
            "|---|---|---|---|---|",
        };
        foreach (bool banks in new[] { false, true })
        {
            var r = Count(banks, places, from, span);
            o.Add($"| {(banks ? "fog banks" : "today")} | {r.fog / (double)r.samples:P2} | {r.spells.Count / (span * places.Length / 3600.0):0.00} | {Min(Pct(r.spells, 0.5))} min | {Min(r.spells.Count > 0 ? r.spells.Max() : 0)} min |");
            Console.WriteLine(o[^1]);
        }
        FogBanks.On = true;
        var seen = new Dictionary<(double, float), FogBanks.Bank>();
        var list = new List<FogBanks.Bank>();
        for (double t = from; t < from + span; t += 300.0)
        {
            FogBanks.Near(Seed, Storms.Clock(pace.Weather(t), pace), pace, World.HomeCentre, 40000f, list);
            foreach (var b in list) seen[(b.start, b.halfWide)] = b;
        }
        var all = seen.Values.ToList();
        o.Add("");
        o.Add($"{all.Count} banks came within 40 km of home's middle; {Pct(all.Select(b => 2.0 * b.halfWide).ToList(), 0.5) / 1000.0:0.0} km wide and {Pct(all.Select(b => 2.0 * b.halfLong).ToList(), 0.5) / 1000.0:0.0} km long at the median, drifting {Pct(all.Select(b => (double)b.drift.magnitude).ToList(), 0.5):0.0} m/s, lying {Min(Pct(all.Select(b => (double)b.lasts).ToList(), 0.5))} min, their tops {Pct(all.Select(b => (double)b.top).ToList(), 0.5):0} m.");
        Console.WriteLine(o[^1]);
        double every = 600.0;
        o.Add("");
        o.Add($"## Crossings: across the open sea round home, from each of 16 places on a ring 10 km out to the place {Over} round from it ({(Ring[0] - Ring[Over]).magnitude / 1000f:0.0} km), one leaving each place every {every / 60:0} min for {days} days, sailing {Sail} m/s in the wind (less where it falls light before a bank), rowing {Row} m/s at least. Through: straight on. Round: from first sight of a formed bank across her course, steer round it {Margin} m clear. Wait: from first sight, heave to until it no longer lies across her course");
        o.Add("");
        o.Add("| fog | way | sight | crossings | met fog | of those, it formed round her or as she left | in fog, median of those met | in fog, longest | time lost, mean of those that met fog going through | waited, median of those that waited | of the banks she saw ahead going through: kept out of fog | their time in fog, mean | their time lost, mean |");
        o.Add("|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (bool banks in new[] { false, true })
        {
            FogBanks.On = banks;
            var through = Crossings(Way.Through, 0f, from, span, every);
            var metIdx = through.Select((x, i) => (x, i)).Where(p => p.x.met).Select(p => p.i).ToList();
            var aheadIdx = metIdx.Where(i => !through[i].formed).ToList();
            void Row(string name, float sight, List<Crossing> cs)
            {
                var met = cs.Where(x => x.met).ToList();
                var waited = cs.Where(x => x.waited > 0).ToList();
                double lost = metIdx.Count > 0 ? metIdx.Average(i => cs[i].took - cs[i].straight) : 0;
                o.Add($"| {(banks ? "fog banks" : "today")} | {name} | {(sight > 0 ? $"{sight / 1000f:0} km" : "")} | {cs.Count} | {met.Count / (double)cs.Count:P1} | {(banks && met.Count > 0 ? $"{met.Count(x => x.formed) / (double)met.Count:P0}" : "")} | {Min(Pct(met.Select(x => x.inFog).ToList(), 0.5))} min | {Min(met.Count > 0 ? met.Max(x => x.inFog) : 0)} min | {Min(lost)} min | {(waited.Count > 0 ? Min(Pct(waited.Select(x => x.waited).ToList(), 0.5)) + " min" : "")} | {(banks && aheadIdx.Count > 0 ? $"{aheadIdx.Count(i => !cs[i].met) / (double)aheadIdx.Count:P0} of {aheadIdx.Count}" : "")} | {(banks && aheadIdx.Count > 0 ? Min(aheadIdx.Average(i => cs[i].inFog)) + " min" : "")} | {(banks && aheadIdx.Count > 0 ? Min(aheadIdx.Average(i => cs[i].took - cs[i].straight)) + " min" : "")} |");
                Console.WriteLine(o[^1]);
            }
            Row("through", 0f, through);
            if (!banks) continue;
            foreach (float sight in Sights)
            {
                Row("round", sight, Crossings(Way.Round, sight, from, span, every));
                Row("wait", sight, Crossings(Way.Wait, sight, from, span, every));
            }
        }
        FogBanks.On = true;
        for (double t = from; t < from + span; t += 300.0)
        {
            double clock = Storms.Clock(pace.Weather(t), pace);
            FogBanks.Near(Seed, clock, pace, World.HomeCentre, 15000f, list);
            var shown = list.Where(x => x.Life(clock) >= 1f && clock - x.start > 300).ToList();
            if (shown.Count == 0) continue;
            Map(Path.Combine(folder, "map.png"), World.HomeCentre, t, $"t {t:0} s");
            o.Add("");
            o.Add($"The map `map.png`: 60 km square round home's middle at {t:0} s of the weather, a bank within 15 km; white the fog, grey the haze round it, the yellow dotted lines the crossings, orange a bank's drift over the next 20 minutes. Today on the left, the banks on the right.");
            Console.WriteLine(o[^1]);
            break;
        }
        FogBanks.On = false;
        File.WriteAllLines(Path.Combine(folder, "numbers.md"), o);
        Console.WriteLine($"wrote {Path.Combine(folder, "numbers.md")}");
    }
}
