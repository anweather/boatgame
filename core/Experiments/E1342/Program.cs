// Experiment #1342: would a lightning strike's harm grow with the mast's charge and the sail it carries (scorched under a third, cracked to two thirds, split over), so taking sail in pays off even when struck? The ship's mast in many 3-hour sessions of storms crossing her, through the game's own ChanceBook and MastLightning's sign, the glow as built and held (#1343); each strike's harm read from its charge times TakenIn(set) at the moment it lands (StrikeHarmTrial).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

static class Program
{
    const double Session = 3 * 3600.0, StormFor = 49 * 60.0;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    sealed class Case
    {
        public string name;
        public float peak, set;
        public bool furlOnGlow;
    }

    sealed class Tally
    {
        public int glows, strikes;
        public readonly int[] bands = new int[3];
        public readonly List<float> harms = new();
    }

    static float StormCharge(double t, float peak)
    {
        double u = t % 3600.0 / StormFor;
        if (u >= 1.0) return 0f;
        float r = Mathf.Abs(2f * (float)u - 1f);
        return peak * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 1f, r)));
    }

    static float Glow(int seed, long place, double t, float peak, float set)
    {
        float charge = StormCharge(t, peak);
        return charge >= MastLightning.GlowFrom && (HeldGlow.On || MastLightning.GlowsIn(seed, place, MastLightning.SpellOf(t))) ? charge * MastLightning.TakenIn(set) : 0f;
    }

    static Tally Session1(Case c, int seed)
    {
        var book = new ChanceBook(seed);
        long place = 1000L + seed * 7919L;
        var tally = new Tally();
        bool spent = false;
        for (long k = 0; k * ChanceBook.Tick < Session; k++)
        {
            double now = k * ChanceBook.Tick;
            float set = c.furlOnGlow && book.IsWaiting ? 0f : c.set;
            float s = Glow(seed, place, now, c.peak, set);
            if (s <= 0f) spent = false;
            ChanceEnd end;
            if (book.IsWaiting) end = book.Step(now, Glow(seed, place, now, c.peak, c.furlOnGlow ? 0f : c.set));
            else
            {
                if (s <= 0f || spent || !book.Begin(ChanceKind.Lightning, place, now, s)) continue;
                tally.glows++;
                end = book.Step(now, Glow(seed, place, now, c.peak, c.furlOnGlow ? 0f : c.set));
            }
            if (HeldGlow.On && end is ChanceEnd.Happened or ChanceEnd.Passed) spent = true;
            if (end != ChanceEnd.Happened) continue;
            float struckSet = c.furlOnGlow ? 0f : c.set;
            float harm = StrikeHarmTrial.Harm(StormCharge(book.Last.At, c.peak), struckSet);
            tally.strikes++;
            tally.bands[(int)StrikeHarmTrial.Of(harm)]++;
            tally.harms.Add(harm);
        }
        return tally;
    }

    static Tally Many(Case c, int seeds)
    {
        var all = new Tally[seeds];
        Parallel.For(0, seeds, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i => all[i] = Session1(c, i + 1));
        var sum = new Tally();
        foreach (var t in all)
        {
            sum.glows += t.glows;
            sum.strikes += t.strikes;
            for (int b = 0; b < 3; b++) sum.bands[b] += t.bands[b];
            sum.harms.AddRange(t.harms);
        }
        return sum;
    }

    static List<Case> Cases()
    {
        var l = new List<Case>();
        foreach (float peak in new[] { 0.41f, 1f, 2f })
        {
            l.Add(new Case { name = string.Format(Inv, "charge {0}, full sail", peak), peak = peak, set = 1f });
            l.Add(new Case { name = string.Format(Inv, "charge {0}, half sail", peak), peak = peak, set = 0.5f });
            l.Add(new Case { name = string.Format(Inv, "charge {0}, furled from the glow", peak), peak = peak, set = 1f, furlOnGlow = true });
            l.Add(new Case { name = string.Format(Inv, "charge {0}, furled all storm", peak), peak = peak, set = 0f });
        }
        return l;
    }

    static string Pct(int part, int whole) => whole == 0 ? "-" : string.Format(Inv, "{0:0}%", 100.0 * part / whole);

    static void Main(string[] args)
    {
        int seeds = args.Length > 0 ? int.Parse(args[0], Inv) : 4000;
        string outDir = args.Length > 1 ? args[1] : ".";
        Directory.CreateDirectory(outDir);
        StrikeHarmTrial.Check();
        var o = new StringBuilder();
        o.AppendLine(string.Format(Inv, "{0} seeds, a 3-hour session each, a storm crossing the ship for {1:0} minutes of every hour (its charge rising from nothing to the heart's and back, MastLightning's falloff). Each strike's harm is its charge times TakenIn(set) as it lands: under {2:0.00} scorched, under {3:0.00} cracked, else split.", seeds, StormFor / 60, StrikeHarmTrial.CrackFrom, StrikeHarmTrial.SplitFrom));
        var rows = new List<(string glow, Case c, Tally t)>();
        foreach (bool held in new[] { false, true })
        {
            HeldGlow.On = held;
            string glow = held ? "held (#1343, -glow-held)" : "as built";
            o.AppendLine();
            o.AppendLine("## The glow " + glow + (held ? string.Format(Inv, ", furled keeps {0} of the odds", HeldGlow.Furled) : string.Format(Inv, ", furled keeps {0} of the odds", MastLightning.FurledOdds)));
            o.AppendLine();
            o.AppendLine("| storm and crew | strikes a session | scorched | cracked | split | split a session | harm, median |");
            o.AppendLine("|---|---|---|---|---|---|---|");
            foreach (var c in Cases())
            {
                var t = Many(c, seeds);
                rows.Add((glow, c, t));
                t.harms.Sort();
                string median = t.harms.Count == 0 ? "-" : t.harms[t.harms.Count / 2].ToString("0.00", Inv);
                o.AppendLine(string.Format(Inv, "| {0} | {1:0.00} | {2} | {3} | {4} | {5:0.00} | {6} |", c.name, t.strikes / (double)seeds, Pct(t.bands[0], t.strikes), Pct(t.bands[1], t.strikes), Pct(t.bands[2], t.strikes), t.bands[2] / (double)seeds, median));
                Console.Error.WriteLine(glow + " " + c.name);
            }
        }
        HeldGlow.On = false;
        File.WriteAllText(Path.Combine(outDir, "numbers.md"), o.ToString());
        Console.Write(o.ToString());
        Pictures.Bands(Path.Combine(outDir, "harm-by-band.png"), rows.Select(r => (r.glow, r.c.name, r.t.bands, r.t.strikes, seeds)).ToList());
        Pictures.Masts(Path.Combine(outDir, "three-harms.png"));
    }
}
