// Experiment #1343 re-checked on today's develop: the glow on the mast held while a storm's charge lasts (-glow-held, HeldGlow) against the glow as built, through the game's own ChanceBook and MastLightning's sign; the share of glows that strike with the crew idle and furled, the longest run of harmless glows, strikes a session, and how long the crew has from the glow to the strike, as numbers and pictures.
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

    public sealed class Tally
    {
        public int glows, strikes, longest;
        public readonly List<double> waits = new();
        public readonly List<int> longestRuns = new();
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

    static Tally Session1(float peak, bool furl, int seed)
    {
        var book = new ChanceBook(seed);
        long place = 1000L + seed * 7919L;
        var t = new Tally();
        bool spent = false;
        int run = 0;
        double began = 0;
        for (long k = 0; k * ChanceBook.Tick < Session; k++)
        {
            double now = k * ChanceBook.Tick;
            float s = Glow(seed, place, now, peak, 1f);
            float acting = Glow(seed, place, now, peak, furl ? 0f : 1f);
            if (s <= 0f) spent = false;
            ChanceEnd end;
            if (book.IsWaiting) end = book.Step(now, acting);
            else
            {
                if (s <= 0f || spent || !book.Begin(ChanceKind.Lightning, place, now, s)) continue;
                t.glows++;
                began = now;
                end = book.Step(now, acting);
            }
            if (HeldGlow.On && end is ChanceEnd.Happened or ChanceEnd.Passed) spent = true;
            if (end == ChanceEnd.Happened)
            {
                t.strikes++;
                t.waits.Add(book.Last.At - began);
                run = 0;
            }
            else if (end == ChanceEnd.Passed)
            {
                run++;
                t.longest = Math.Max(t.longest, run);
            }
        }
        return t;
    }

    public static Tally Many(float peak, bool furl, int seeds)
    {
        var all = new Tally[seeds];
        Parallel.For(0, seeds, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i => all[i] = Session1(peak, furl, i + 1));
        var sum = new Tally();
        foreach (var t in all)
        {
            sum.glows += t.glows;
            sum.strikes += t.strikes;
            sum.waits.AddRange(t.waits);
            sum.longestRuns.Add(t.longest);
            sum.longest = Math.Max(sum.longest, t.longest);
        }
        sum.waits.Sort();
        sum.longestRuns.Sort();
        return sum;
    }

    static double At(List<double> v, double p) => v.Count == 0 ? double.NaN : v[Math.Min(v.Count - 1, (int)(p * v.Count))];

    static void Main(string[] args)
    {
        int seeds = args.Length > 0 ? int.Parse(args[0], Inv) : 10000;
        string outDir = args.Length > 1 ? args[1] : ".";
        Directory.CreateDirectory(outDir);
        var o = new StringBuilder();
        o.AppendLine(string.Format(Inv, "{0} seeds, a 3-hour session each, a storm crossing the ship for {1:0} minutes of every hour. Idle: sail set. Acting: the struck mast's sail furled from the glow on. HeldGlow.Rate {2}, Furled {3}; as built, furled keeps {4}.", seeds, StormFor / 60, HeldGlow.Rate, HeldGlow.Furled, MastLightning.FurledOdds));
        o.AppendLine();
        o.AppendLine("| glow | charge at the heart | glows a session | strike share, idle | strike share, acting | strikes a session, idle / acting | glow to strike, idle: 10% / median / 90% | longest harmless run, idle: median / most |");
        o.AppendLine("|---|---|---|---|---|---|---|---|");
        var shares = new List<(bool held, float peak, double idle, double acting)>();
        List<double> heldWaits = null, builtWaits = null;
        foreach (bool held in new[] { false, true })
            foreach (float peak in new[] { 0.41f, 1f, 2f })
            {
                HeldGlow.On = held;
                var idle = Many(peak, false, seeds);
                var acting = Many(peak, true, seeds);
                double si = idle.strikes / (double)Math.Max(1, idle.glows), sa = acting.strikes / (double)Math.Max(1, acting.glows);
                shares.Add((held, peak, si, sa));
                if (peak == 1f) { if (held) heldWaits = idle.waits; else builtWaits = idle.waits; }
                o.AppendLine(string.Format(Inv, "| {0} | {1} | {2:0.0} | {3:0}% | {4:0}% | {5:0.00} / {6:0.00} | {7:0} / {8:0} / {9:0} s | {10} / {11} |",
                    held ? "held" : "as built", peak, idle.glows / (double)seeds, 100 * si, 100 * sa, idle.strikes / (double)seeds, acting.strikes / (double)seeds,
                    At(idle.waits, 0.1), At(idle.waits, 0.5), At(idle.waits, 0.9), idle.longestRuns[idle.longestRuns.Count / 2], idle.longest));
                Console.Error.WriteLine((held ? "held " : "built ") + peak);
            }
        HeldGlow.On = false;
        File.WriteAllText(Path.Combine(outDir, "recheck.md"), o.ToString());
        Console.Write(o.ToString());
        Pictures.Shares(Path.Combine(outDir, "strike-shares.png"), shares);
        Pictures.Waits(Path.Combine(outDir, "glow-to-strike.png"), builtWaits, heldWaits);
    }
}
