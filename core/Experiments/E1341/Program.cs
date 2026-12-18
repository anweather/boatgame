// Experiments #1341 and #1343 (the glow held, rare and sure, with 1343 as the second argument): do the chance moments' signs come true often enough to be believed? Each kind's sign held as in play over many seeds in a 3-hour session, through the game's own ChanceBook, as built and dealt from a bag (ChanceBag): the share of signs that end in what they warn of, the wait, and the longest run of harmless signs a crew sees.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

static class Program
{
    const double Session = 3 * 3600.0;
    const int Threads = 4;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    sealed class Case
    {
        public string name;
        public ChanceKind kind;
        public Func<int, long, double, float> sign;
        public bool hourAfter, oncePerStorm;
    }

    sealed class Run
    {
        public int signs, struck, longest;
        public List<double> waits = new(), lengths = new();
    }

    static long PlaceOf(int seed) => 1000L + seed * 7919L;

    static Run Session1(Case c, int seed, Func<ChanceKind, ChanceBag> bags)
    {
        var book = new ChanceBook(seed) { Bags = bags };
        long place = PlaceOf(seed);
        var r = new Run();
        int harmlessRun = 0;
        double began = 0, blockedUntil = double.NegativeInfinity;
        bool spent = false;
        for (long k = 0; k * ChanceBook.Tick < Session; k++)
        {
            double now = k * ChanceBook.Tick;
            float s = c.sign(seed, place, now);
            if (s <= 0f) spent = false;
            ChanceEnd end;
            if (book.IsWaiting) end = book.Step(now, s);
            else
            {
                if (s <= 0f || spent || now < blockedUntil || !book.Begin(c.kind, place, now, s)) continue;
                began = now;
                r.signs++;
                end = book.Step(now, s);
            }
            if (c.oncePerStorm && HeldGlow.On && end is ChanceEnd.Happened or ChanceEnd.Passed) spent = true;
            if (end == ChanceEnd.Happened)
            {
                r.struck++;
                r.waits.Add(book.Last.At - began);
                r.lengths.Add(book.Last.At - began);
                harmlessRun = 0;
                if (c.hourAfter) blockedUntil = book.Last.At + FreakWaves.Hour;
            }
            else if (end == ChanceEnd.Passed)
            {
                r.lengths.Add(book.Last.At - began);
                harmlessRun++;
                r.longest = Math.Max(r.longest, harmlessRun);
            }
        }
        return r;
    }

    static Run[] Many(Case c, int seeds, Func<ChanceKind, ChanceBag> bags)
    {
        var runs = new Run[seeds];
        Parallel.For(0, seeds, new ParallelOptions { MaxDegreeOfParallelism = Threads }, i => runs[i] = Session1(c, i + 1, bags));
        return runs;
    }

    static double Pct(List<double> v, double p)
    {
        if (v.Count == 0) return double.NaN;
        v.Sort();
        return v[Math.Min(v.Count - 1, (int)Math.Floor(p * v.Count))];
    }

    static double StruckShare(Run[] runs) => (double)runs.Sum(r => r.struck) / Math.Max(1, runs.Sum(r => r.signs));

    static string Row(Case c, Run[] runs)
    {
        int signs = runs.Sum(r => r.signs), struck = runs.Sum(r => r.struck);
        var waits = runs.SelectMany(r => r.waits).ToList();
        var lengths = runs.SelectMany(r => r.lengths).ToList();
        var longest = runs.Select(r => (double)r.longest).ToList();
        double overThree = runs.Count(r => r.longest > 3) / (double)runs.Length;
        return string.Format(Inv, "| {0} | {1:0.0} | {2:0.0} | {3:0}% | {4:0} / {5:0} s | {6:0} s | {7:0} / {8:0} / {9:0} | {10:0}% |",
            c.name, signs / (double)runs.Length, struck / (double)runs.Length, 100.0 * struck / Math.Max(1, signs),
            Pct(waits, 0.5), Pct(waits, 0.9), Pct(lengths, 0.5), Pct(longest, 0.5), Pct(longest, 0.9), longest.Max(), 100 * overThree);
    }

    const string Head = "| sign | signs a session | strikes a session | signs that strike | wait to strike, median / 90% | a sign lasts, median | longest harmless run: median / 90% / most | sessions with over 3 harmless in a row |\n|---|---|---|---|---|---|---|---|";

    static float LightningSign(int seed, long place, double t, float charge, float set) =>
        charge >= MastLightning.GlowFrom && MastLightning.GlowsIn(seed, place, MastLightning.SpellOf(t)) ? charge * MastLightning.TakenIn(set) : 0f;

    static float Hauled(double t, float load, double spell) => Math.Floor(t / spell) % 2 == 0 ? load : 0f;

    static float GreatStorm(double t, float sign) => t % 3600.0 < 49 * 60.0 ? sign : 0f;

    static List<(string group, List<Case> cases)> Cases()
    {
        var l = new List<Case>();
        foreach (float charge in new[] { 0.41f, 1f, 2f })
            foreach (float set in new[] { 1f, 0f })
            {
                float ch = charge, st = set;
                l.Add(new Case { name = string.Format(Inv, "glow, charge {0}, sail {1}", ch, st > 0f ? "set" : "furled"), kind = ChanceKind.Lightning, sign = (s, p, t) => LightningSign(s, p, t, ch, st) });
            }
        var line = new List<Case>();
        foreach (float load in new[] { 0.6f, 0.75f, 1f })
            foreach (double spell in new[] { 60.0, 180.0 })
            {
                float ld = load;
                double sp = spell;
                line.Add(new Case { name = string.Format(Inv, "fray, load {0}, hauled {1:0} s then eased as long", ld, sp), kind = ChanceKind.ChafedLine, sign = (s, p, t) => Hauled(t, ld, sp) });
            }
        var sea = new List<Case>();
        foreach (float strength in new[] { 4.9f, 5.9f })
        {
            float sg = FreakWaves.Sign(strength);
            sea.Add(new Case { name = string.Format(Inv, "a great storm's sea, level {0}, 49 min an hour", strength), kind = ChanceKind.BigSea, sign = (s, p, t) => GreatStorm(t, sg), hourAfter = true });
        }
        var bite = new List<Case>();
        foreach (float fish in new[] { 1f, 1.5f })
        {
            float f = fish;
            bite.Add(new Case { name = string.Format(Inv, "a twitch, fish {0}", f), kind = ChanceKind.Bite, sign = (s, p, t) => f });
        }
        return new() { ("lightning on the mast", l), ("a frayed line", line), ("a freak wave", sea), ("a bite", bite) };
    }

    static ChanceBag Calibrate(Case c, float step, int seeds, double want)
    {
        float lo = 0.01f, hi = 1f;
        for (int i = 0; i < 18; i++)
        {
            float mid = 0.5f * (lo + hi);
            var bag = new ChanceBag(mid, step);
            double struck = Many(c, seeds, k => bag).Average(r => r.struck);
            if (struck > want) hi = mid; else lo = mid;
        }
        return new ChanceBag(0.5f * (lo + hi), step);
    }

    const double StormFor = 49 * 60.0;

    static float StormCharge(double t, float peak)
    {
        double u = t % 3600.0 / StormFor;
        if (u >= 1.0) return 0f;
        float r = Mathf.Abs(2f * (float)u - 1f);
        return peak * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 1f, r)));
    }

    static float StormGlow(int seed, long place, double t, float peak, float set)
    {
        float charge = StormCharge(t, peak);
        return charge >= MastLightning.GlowFrom && (HeldGlow.On || MastLightning.GlowsIn(seed, place, MastLightning.SpellOf(t))) ? charge * MastLightning.TakenIn(set) : 0f;
    }

    static List<Case> StormCases()
    {
        var l = new List<Case>();
        foreach (float peak in new[] { 0.41f, 1f, 2f })
            foreach (float set in new[] { 1f, 0f })
            {
                float p = peak, s = set;
                l.Add(new Case { name = string.Format(Inv, "charge {0} at the heart, {1}", p, s > 0f ? "crew idle, sail set" : "crew acting, sail furled"), kind = ChanceKind.Lightning, sign = (sd, pl, t) => StormGlow(sd, pl, t, p, s), oncePerStorm = true });
            }
        return l;
    }

    static string HeldRow(Case c, Run[] runs)
    {
        int signs = runs.Sum(r => r.signs), struck = runs.Sum(r => r.struck);
        var waits = runs.SelectMany(r => r.waits).ToList();
        var longest = runs.Select(r => (double)r.longest).ToList();
        return string.Format(Inv, "| {0} | {1:0.0} | {2:0.00} | {3:0}% | {4:0} / {5:0} / {6:0} s | {7:0} / {8:0} | {9:0}% |",
            c.name, signs / (double)runs.Length, struck / (double)runs.Length, 100.0 * struck / Math.Max(1, signs),
            Pct(waits, 0.1), Pct(waits, 0.5), Pct(waits, 0.9), Pct(longest, 0.5), longest.Max(), 100.0 * runs.Count(r => r.longest > 3) / runs.Length);
    }

    const string HeldHead = "| glow | glows a session | strikes a session | glows that strike | from the glow to the strike: 10% / median / 90% | longest harmless run: median / most | sessions with over 3 harmless in a row |\n|---|---|---|---|---|---|---|";

    static string Held(int seeds)
    {
        var o = new StringBuilder();
        o.AppendLine(string.Format(Inv, "{0} seeds, a 3-hour session each: a storm crossing the boat for {1:0} minutes of every hour, its charge on her mast rising from nothing at its edge to the heart's and back (MastLightning's own falloff, from a fifth of its radius); the crew idle (sail set) or acting (the struck mast's sail furled from the glow on).", seeds, StormFor / 60));
        var cases = StormCases();
        HeldGlow.On = false;
        o.AppendLine();
        o.AppendLine("## As built: a glow in each lit 20 s spell, each its own sign");
        o.AppendLine();
        o.AppendLine(HeldHead);
        foreach (var c in cases) o.AppendLine(HeldRow(c, Many(c, seeds, null)));
        Console.Error.WriteLine("as built");
        HeldGlow.On = true;
        var idle = cases[2];
        int calibrate = Math.Max(1000, seeds / 5);
        foreach (double want in new[] { 2.0 / 3.0, 0.7, 0.8 })
        {
            float lo = 0.01f, hi = 4f;
            for (int i = 0; i < 20; i++)
            {
                float mid = 0.5f * (lo + hi);
                var bag = new ChanceBag(mid, 0f);
                if (StruckShare(Many(idle, calibrate, k => bag)) > want) hi = mid; else lo = mid;
            }
            var found = new ChanceBag(0.5f * (lo + hi), 0f);
            o.AppendLine();
            o.AppendLine(string.Format(Inv, "## Held while the charge lasts: lightning's odds times {0:0.000} (HeldGlow.Rate times this), so {1:0}% of glows strike at charge 1 with the crew idle; furled, {2} of the odds", HeldGlow.Rate * found.lower, 100 * want, HeldGlow.Furled));
            o.AppendLine();
            o.AppendLine(HeldHead);
            foreach (var c in cases) o.AppendLine(HeldRow(c, Many(c, seeds, k => found)));
            Console.Error.WriteLine("held " + want);
        }
        o.AppendLine();
        o.AppendLine(string.Format(Inv, "## The switch as set: -glow-held (HeldGlow.Rate {0}, Furled {1})", HeldGlow.Rate, HeldGlow.Furled));
        o.AppendLine();
        o.AppendLine(HeldHead);
        foreach (var c in cases) o.AppendLine(HeldRow(c, Many(c, seeds, null)));
        HeldGlow.On = false;
        return o.ToString();
    }

    static void Main(string[] args)
    {
        int seeds = args.Length > 0 ? int.Parse(args[0], Inv) : 10000;
        if (args.Length > 1 && args[1] == "1343")
        {
            Console.Write(Held(seeds));
            return;
        }
        int calibrate = Math.Max(1000, seeds / 5);
        var o = new StringBuilder();
        o.AppendLine(string.Format(Inv, "{0} seeds, a {1:0}-hour session each, the book's {2:0} s ticks and {3:0}-minute gap between moments.", seeds, Session / 3600, ChanceBook.Tick, ChanceBook.Gap / 60));
        var groups = Cases();
        o.AppendLine();
        o.AppendLine("## As built");
        foreach (var (group, cases) in groups)
        {
            o.AppendLine();
            o.AppendLine("### " + group);
            o.AppendLine();
            o.AppendLine(Head);
            foreach (var c in cases) o.AppendLine(Row(c, Many(c, seeds, k => new ChanceBag(1f, 0f))));
            Console.Error.WriteLine(group + ": as built");
        }
        foreach (float step in new[] { 0.5f, 1f, 2f })
        {
            o.AppendLine();
            o.AppendLine(string.Format(Inv, "## From a bag: each harmless sign raises the next one's odds by {0} of its start", step));
            foreach (var (group, cases) in groups)
            {
                var main = cases[group == "lightning on the mast" ? 2 : group == "a frayed line" ? 2 : 0];
                double want = Many(main, calibrate, k => new ChanceBag(1f, 0f)).Average(r => r.struck);
                var bag = Calibrate(main, step, calibrate, want);
                o.AppendLine();
                o.AppendLine(string.Format(Inv, "### {0}: its start {1:0.000} of today's odds, held to today's strikes a session on \"{2}\"", group, bag.lower, main.name));
                o.AppendLine();
                o.AppendLine(Head);
                foreach (var c in cases) o.AppendLine(Row(c, Many(c, seeds, k => bag)));
                Console.Error.WriteLine(group + ": bag " + step);
            }
        }
        o.AppendLine();
        o.AppendLine("## The switch as set: -chance-bag (ChanceBag's own numbers, each harmless sign adding its start again)");
        ChanceBag.On = true;
        foreach (var (group, cases) in groups)
        {
            o.AppendLine();
            o.AppendLine(string.Format(Inv, "### {0}: its start {1:0.000} of today's odds", group, ChanceBag.Of(cases[0].kind).lower));
            o.AppendLine();
            o.AppendLine(Head);
            foreach (var c in cases) o.AppendLine(Row(c, Many(c, seeds, null)));
        }
        ChanceBag.On = false;
        Console.Write(o.ToString());
    }
}
