// Experiment #1164's console program: every shader term on Unity's float time replayed frame by frame at 60 fps in float32 against the same in double, at 1 to 72 hours of a session; the hour each first steps visibly; how long a wrapped clock may run; what the noise hashes keep; and the pictures.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

public static class Program
{
    const int Seed = 1164, Instances = 16, Fps = 60;
    const double VisibleRadians = 0.05, FlipbookSteps = 8.0;
    static readonly double[] Hours = { 1, 4, 8, 24, 72 };
    static readonly double[] Loops = { 60, 120, 300, 600, 1200, 1800, 3600, 7200, 14400 };
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static float[] ks;

    sealed class Seen
    {
        public double jump, uneven, steps, delta;
        public bool Visible(TimeTerm term) => term.unit == Measured.Frames ? steps < FlipbookSteps : jump * TimeTerms.ToRadians(term.unit) >= VisibleRadians;
        public double JumpRadians(TimeTerm term) => jump * TimeTerms.ToRadians(term.unit);
    }

    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = Inv;
        ks = Enumerable.Range(0, Instances).Select(j => Seeded.Unit(Seed, j)).ToArray();
        var terms = TimeTerms.All();
        if (args.Contains("--check"))
        {
            var check = new StringBuilder();
            bool smooth = OnTheEffectsClock(check, terms);
            Console.Write(check.ToString());
            Environment.Exit(smooth ? 0 : 1);
        }
        string outDir = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(outDir);
        var r = new StringBuilder();
        r.AppendLine("# #1164's numbers");
        r.AppendLine();
        r.AppendLine(string.Format(Inv, "Each term in float32 against double, {0} frames a second, 10 s at each hour, the worst of {1} instances (seeds, heights, places) from Seeded.Unit({2}, j). A visible step: a jump error of {3} rad or more (a noise cell counted as one cycle, 2 pi rad), or a flipbook moving in fewer than {4} steps a display frame.", Fps, Instances, Seed, VisibleRadians, FlipbookSteps));
        r.AppendLine();
        Clock(r);
        Table(r, terms, out var onsets);
        Wraps(r, terms);
        Seams(r, terms);
        Hashes(r, terms);
        OnTheEffectsClock(r, terms);
        File.WriteAllText(Path.Combine(outDir, "numbers.md"), r.ToString());
        File.WriteAllText(Path.Combine(outDir, "flipbook-blend.svg"), FlipbookPicture());
        File.WriteAllText(Path.Combine(outDir, "jump-by-hour.svg"), JumpPicture(terms));
        Console.Write(r.ToString());
    }

    static bool OnTheEffectsClock(StringBuilder r, List<TimeTerm> terms)
    {
        r.AppendLine(string.Format(Inv, "## On the game's effects clock (X49): wrapped every {0:0} s (EffectClock.Loop), at 24 h and 72 h", EffectClock.Loop));
        r.AppendLine();
        r.AppendLine("| term | 24 h | 72 h | smooth |");
        r.AppendLine("|---|---|---|---|");
        int smooth = 0;
        foreach (var term in terms)
        {
            var cells = new List<string>();
            bool all = true;
            foreach (var h in new[] { 24.0, 72.0 })
            {
                double start = h * 3600 + EffectClock.Loop - 10.0 - (h * 3600) % EffectClock.Loop;
                var s = Worst(term, start, 600, Instances, EffectClock.Loop);
                all &= !s.Visible(term);
                cells.Add(term.unit == Measured.Frames ? string.Format(Inv, "{0:0.#} steps a frame", s.steps) : Sig(s.JumpRadians(term)) + " rad");
            }
            if (all) smooth++;
            r.AppendLine(string.Format(Inv, "| {0} | {1} | {2} |", term.name, string.Join(" | ", cells), all ? "yes" : "**no**"));
        }
        r.AppendLine();
        r.AppendLine(string.Format(Inv, "{0} of {1} terms smooth on the effects clock, measured over the 10 s before a wrap, where its float is coarsest.", smooth, terms.Count));
        r.AppendLine();
        return smooth == terms.Count;
    }

    static Seen Measure(TimeTerm term, double start, int frames, float k, double loop = 0)
    {
        double PlaceOf(double T) => loop > 0 ? T % loop : term.wrapped ? T % TimeTerms.SmallWavesLoop : T;
        double lastF = 0, lastD = 0, most = 0, least = double.MaxValue, worst = 0, sum = 0, ulpMost = 0;
        for (int i = 0; i <= frames; i++)
        {
            double T = PlaceOf(start + (double)i / Fps);
            float t = (float)T;
            double f = term.inFloat(t, k), d = term.inDouble(T, k);
            if (i > 0)
            {
                double df = f - lastF, dd = d - lastD;
                worst = Math.Max(worst, Math.Abs(df - dd));
                most = Math.Max(most, Math.Abs(df));
                least = Math.Min(least, Math.Abs(df));
                sum += Math.Abs(dd);
            }
            ulpMost = Math.Max(ulpMost, Ulp((float)f));
            lastF = f;
            lastD = d;
        }
        double mean = sum / frames;
        return new Seen { jump = worst, uneven = (most - least) / mean, steps = mean / ulpMost, delta = mean };
    }

    static Seen Worst(TimeTerm term, double start, int frames, int instances = Instances, double loop = 0)
    {
        Seen w = null;
        for (int j = 0; j < instances; j++)
        {
            var s = Measure(term, start, frames, ks[j], loop);
            if (w == null) { w = s; continue; }
            w.jump = Math.Max(w.jump, s.jump);
            w.uneven = Math.Max(w.uneven, s.uneven);
            w.steps = Math.Min(w.steps, s.steps);
        }
        return w;
    }

    static double Ulp(float x)
    {
        x = Math.Abs(x);
        if (x == 0f) return float.Epsilon;
        return MathF.BitIncrement(x) - x;
    }

    static void Clock(StringBuilder r)
    {
        r.AppendLine("## The clock itself: _Time.y as a float, frame to frame");
        r.AppendLine();
        r.AppendLine("| hour | its last digit (ulp) | a frame's step, shortest to longest | uneven |");
        r.AppendLine("|---|---|---|---|");
        foreach (var h in Hours)
        {
            double least = double.MaxValue, most = 0, start = h * 3600;
            for (int i = 1; i <= 600; i++)
            {
                double step = (float)(start + i / 60.0) - (double)(float)(start + (i - 1) / 60.0);
                least = Math.Min(least, step);
                most = Math.Max(most, step);
            }
            r.AppendLine(string.Format(Inv, "| {0} h | {1:0.000} ms | {2:0.00} to {3:0.00} ms | {4:0}% |", h, Ulp((float)start) * 1000, least * 1000, most * 1000, (most - least) * 60 * 100));
        }
        r.AppendLine();
    }

    static void Table(StringBuilder r, List<TimeTerm> terms, out Dictionary<TimeTerm, double> onsets)
    {
        onsets = new Dictionary<TimeTerm, double>();
        r.AppendLine("## Term by term: the worst jump error a frame (radians; flipbooks: steps a display frame), and the hour it first steps visibly");
        r.AppendLine();
        r.AppendLine("| term | file | fastest | " + string.Join(" | ", Hours.Select(h => h + " h")) + " | first visible | worst unevenness at 24 h |");
        r.AppendLine("|---|---|---|" + string.Concat(Hours.Select(_ => "---|")) + "---|---|");
        foreach (var term in terms)
        {
            var cells = new List<string>();
            Seen at24 = null;
            foreach (var h in Hours)
            {
                var s = Worst(term, h * 3600, 600);
                if (h == 24) at24 = s;
                string mark = s.Visible(term) ? " **x**" : "";
                cells.Add(term.unit == Measured.Frames ? string.Format(Inv, "{0:0.#} steps, {1} of a drawing{2}", s.steps, Sig(s.jump), mark) : string.Format(Inv, "{0}{1}", Sig(s.JumpRadians(term)), mark));
            }
            double onset = Onset(term);
            onsets[term] = onset;
            string unit = term.unit == Measured.Radians ? "rad/s" : term.unit == Measured.Cells ? "cells/s" : "frames/s";
            r.AppendLine(string.Format(Inv, "| {0} | {1} | {2:0.##} {3} ({4}) | {5} | {6} | {7:0}% |", term.name, term.file, term.rate, unit, term.said, string.Join(" | ", cells), double.IsNaN(onset) ? "not by 96 h" : string.Format(Inv, "{0:0.0} h", onset), at24.uneven * 100));
        }
        r.AppendLine();
    }

    static double Onset(TimeTerm term)
    {
        for (double h = 0.05; h <= 96.0001; h += 0.05)
            if (Worst(term, h * 3600, 120, 8).Visible(term)) return h;
        return double.NaN;
    }

    static void Wraps(StringBuilder r, List<TimeTerm> terms)
    {
        r.AppendLine("## A wrapped clock: the worst term just before the wrap, for each wrap period");
        r.AppendLine();
        r.AppendLine("| wrap | worst jump error (rad), the term | the slowest flipbook's steps a frame | all smooth? |");
        r.AppendLine("|---|---|---|---|");
        foreach (var loop in Loops)
        {
            double worst = 0, fewest = double.MaxValue;
            string who = "";
            foreach (var term in terms.Where(t => !t.wrapped))
            {
                var s = Worst(term, loop - 10.0, 590, Instances, loop);
                if (term.unit == Measured.Frames) fewest = Math.Min(fewest, s.steps);
                else if (s.JumpRadians(term) > worst) { worst = s.JumpRadians(term); who = term.name; }
            }
            bool smooth = worst < VisibleRadians && fewest >= FlipbookSteps;
            r.AppendLine(string.Format(Inv, "| {0} s | {1}, {2} | {3:0.#} | {4} |", loop, Sig(worst), who, fewest, smooth ? "yes" : "**no**"));
        }
        r.AppendLine();
    }

    static void Seams(StringBuilder r, List<TimeTerm> terms)
    {
        r.AppendLine("## The seam at a wrap of 120 s and of 3600 s");
        r.AppendLine();
        r.AppendLine("A sine whose rate is a whole number of cycles over the wrap, and a flipbook whose frames are a whole number of its 64-frame loops, meet themselves at the seam; the rate moves by at most half a cycle over the wrap. A noise does not repeat in time: at the seam it jumps to an unrelated field, as much change at once as its own motion makes over the frames given, unless its hash is tiled in time over the cells given.");
        r.AppendLine();
        r.AppendLine("| term | at 120 s | at 3600 s |");
        r.AppendLine("|---|---|---|");
        foreach (var term in terms.Where(t => !t.wrapped))
            r.AppendLine(string.Format(Inv, "| {0} | {1} | {2} |", term.name, Seam(term, 120), Seam(term, 3600)));
        r.AppendLine();
    }

    static string Seam(TimeTerm term, double loop)
    {
        if (term.unit == Measured.Cells)
            return string.Format(Inv, "a pop worth {0:0.#} frames of its motion; tile over {1:0} cells", Fps / term.rate, Math.Round(term.rate * loop));
        double cycle = term.unit == Measured.Radians ? 2 * Math.PI : 64.0;
        double whole = Math.Max(1, Math.Round(term.rate * loop / cycle));
        double rate = whole * cycle / loop;
        return string.Format(Inv, "none at {0:0.####} (was {1:0.####}, {2:+0.00;-0.00;0.00}%)", rate, term.rate, (rate / term.rate - 1) * 100);
    }

    static void Hashes(StringBuilder r, List<TimeTerm> terms)
    {
        r.AppendLine("## The noise hashes along time: distinct values among 256 consecutive lattice cells where each noise term has got to");
        r.AppendLine();
        r.AppendLine("FlameHash and SmokeHash begin with frac(c x 0.3183099 + 0.1), the 0.1031 hashes (UnderHash, ValleyCellsHash) with frac(c x 0.1031); as c grows, that frac keeps fewer values, and the noise along time comes back to the same few slices. 256 is whole.");
        r.AppendLine();
        r.AppendLine("| term | hash | " + string.Join(" | ", Hours.Select(h => h + " h")) + " |");
        r.AppendLine("|---|---|" + string.Concat(Hours.Select(_ => "---|")));
        foreach (var term in terms.Where(t => t.hash == "flame" || t.hash == "0.1031"))
        {
            var cells = Hours.Select(h =>
            {
                float c = MathF.Floor(Math.Abs(term.inFloat((float)(h * 3600), 0.5f)));
                var seen = new HashSet<float>();
                for (int j = 0; j < 256; j++)
                {
                    float cell = c + j;
                    float x = term.hash == "flame" ? cell * 0.3183099f + 0.1f : cell * 0.1031f;
                    seen.Add(x - MathF.Floor(x));
                }
                return seen.Count.ToString(Inv);
            });
            r.AppendLine(string.Format(Inv, "| {0} | {1} | {2} |", term.name, term.hash, string.Join(" | ", cells)));
        }
        r.AppendLine();
    }

    static string Sig(double v) => v == 0 ? "0" : v >= 0.1 ? v.ToString("0.00", Inv) : v.ToString("0.0e0", Inv);

    const string Ink = "#191919", Soft = "#666666", Grid = "#e2e2e2", Exact = "#257de0", Float = "#f47230", Third = "#00b894", Fourth = "#f2a600";

    static string FlipbookPicture()
    {
        const int W = 920, H = 590, PadL = 60, PadT = 56, CellW = 400, CellH = 200, GapX = 50, GapY = 60;
        var s = new StringBuilder();
        s.AppendLine($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{W}\" height=\"{H}\" viewBox=\"0 0 {W} {H}\" font-family=\"system-ui, sans-serif\" font-size=\"12\">");
        s.AppendLine($"<rect width=\"{W}\" height=\"{H}\" fill=\"#ffffff\"/>");
        s.AppendLine($"<text x=\"{PadL}\" y=\"22\" font-size=\"15\" fill=\"{Ink}\">The fire flipbook's blend between its two frames, 10 display frames at 60 fps</text>");
        s.AppendLine($"<text x=\"{PadL}\" y=\"40\" fill=\"{Soft}\">blue: what it should be (double); orange: what the shader gets (float32). Seed offset {Seeded.Unit(Seed, 0) * 64:0.0} frames.</text>");
        var rows = new[] { ("bonfire, 25.6 frames/s", TimeTerms.BonfireFps), ("torch's licks, 69.12 frames/s", TimeTerms.TorchLicksFps) };
        var cols = new[] { 1.0, 24.0 };
        float k = Seeded.Unit(Seed, 0);
        for (int ri = 0; ri < rows.Length; ri++)
            for (int ci = 0; ci < cols.Length; ci++)
            {
                double x0 = PadL + ci * (CellW + GapX), y0 = PadT + 20 + ri * (CellH + GapY);
                s.AppendLine($"<text x=\"{x0}\" y=\"{y0 - 8}\" fill=\"{Ink}\">{rows[ri].Item1}, after {cols[ci]:0} h</text>");
                for (int g = 0; g <= 4; g++)
                {
                    double gy = y0 + CellH - g * CellH / 4.0;
                    s.AppendLine(F($"<line x1=\"{x0}\" y1=\"{gy}\" x2=\"{x0 + CellW}\" y2=\"{gy}\" stroke=\"{Grid}\" stroke-width=\"1\"/>"));
                    s.AppendLine(F($"<text x=\"{x0 - 6}\" y=\"{gy + 4}\" text-anchor=\"end\" fill=\"{Soft}\">{g * 0.25:0.00}</text>"));
                }
                double fps = rows[ri].Item2, start = cols[ci] * 3600;
                double X(int i) => x0 + 10 + i * (CellW - 20) / 9.0;
                double Y(double f) => y0 + CellH - f * CellH;
                var exact = new StringBuilder();
                for (int i = 0; i < 10; i++)
                {
                    double T = start + i / 60.0;
                    double d = T * (double)(float)fps + (double)k * 64.0;
                    float t = (float)T * (float)fps + k * 64f;
                    double fd = d - Math.Floor(d), ff = t - MathF.Floor(t);
                    exact.Append(F($"{(i == 0 ? "M" : "L")}{X(i):0.0},{Y(fd):0.0} "));
                    s.AppendLine(F($"<circle cx=\"{X(i):0.0}\" cy=\"{Y(fd):0.0}\" r=\"5\" fill=\"#ffffff\" stroke=\"{Exact}\" stroke-width=\"2\"/>"));
                    s.AppendLine(F($"<rect x=\"{X(i) - 4:0.0}\" y=\"{Y(ff) - 4:0.0}\" width=\"8\" height=\"8\" fill=\"{Float}\" stroke=\"#ffffff\" stroke-width=\"2\"/>"));
                    if (ri == rows.Length - 1) s.AppendLine(F($"<text x=\"{X(i):0.0}\" y=\"{y0 + CellH + 16}\" text-anchor=\"middle\" fill=\"{Soft}\">{i}</text>"));
                }
                s.AppendLine($"<path d=\"{exact}\" fill=\"none\" stroke=\"{Exact}\" stroke-width=\"1\" stroke-dasharray=\"3 3\"/>");
            }
        s.AppendLine($"<text x=\"{PadL + CellW + GapX / 2}\" y=\"{H - 8}\" text-anchor=\"middle\" fill=\"{Soft}\">display frame</text>");
        s.AppendLine("</svg>");
        return s.ToString();
    }

    static string JumpPicture(List<TimeTerm> terms)
    {
        const int W = 820, H = 440, L = 80, T = 60, PW = 560, PH = 320;
        var picked = new[] { ("fire light's flicker", Exact), ("flame torn by day, finest", Float), ("smoke puff, finest", Third), ("underwater light shafts", Fourth) };
        double lx0 = Math.Log10(0.25), lx1 = Math.Log10(96), ly0 = -4, ly1 = 1;
        double X(double h) => L + (Math.Log10(h) - lx0) / (lx1 - lx0) * PW;
        double Y(double v) => T + PH - (Math.Log10(Math.Max(v, 1e-6)) - ly0) / (ly1 - ly0) * PH;
        var s = new StringBuilder();
        s.AppendLine($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{W}\" height=\"{H}\" viewBox=\"0 0 {W} {H}\" font-family=\"system-ui, sans-serif\" font-size=\"12\">");
        s.AppendLine($"<rect width=\"{W}\" height=\"{H}\" fill=\"#ffffff\"/>");
        s.AppendLine($"<text x=\"{L}\" y=\"24\" font-size=\"15\" fill=\"{Ink}\">The worst jump error a frame against hours of a session (float32 _Time.y)</text>");
        s.AppendLine($"<text x=\"{L}\" y=\"42\" fill=\"{Soft}\">radians, log scale; a noise cell counted as 2 pi; the dashed line is the visible step, 0.05 rad</text>");
        for (int e = (int)ly0; e <= ly1; e++)
        {
            s.AppendLine(F($"<line x1=\"{L}\" y1=\"{Y(Math.Pow(10, e)):0.0}\" x2=\"{L + PW}\" y2=\"{Y(Math.Pow(10, e)):0.0}\" stroke=\"{Grid}\"/>"));
            s.AppendLine(F($"<text x=\"{L - 8}\" y=\"{Y(Math.Pow(10, e)) + 4:0.0}\" text-anchor=\"end\" fill=\"{Soft}\">1e{e}</text>"));
        }
        foreach (var h in new[] { 0.25, 1, 4, 8, 24, 72 })
        {
            s.AppendLine(F($"<line x1=\"{X(h):0.0}\" y1=\"{T}\" x2=\"{X(h):0.0}\" y2=\"{T + PH}\" stroke=\"{Grid}\"/>"));
            s.AppendLine(F($"<text x=\"{X(h):0.0}\" y=\"{T + PH + 18}\" text-anchor=\"middle\" fill=\"{Soft}\">{h} h</text>"));
        }
        s.AppendLine(F($"<line x1=\"{L}\" y1=\"{Y(VisibleRadians):0.0}\" x2=\"{L + PW}\" y2=\"{Y(VisibleRadians):0.0}\" stroke=\"{Ink}\" stroke-dasharray=\"5 4\"/>"));
        s.AppendLine(F($"<text x=\"{L + 4}\" y=\"{Y(VisibleRadians) - 6:0.0}\" fill=\"{Ink}\">visible</text>"));
        foreach (var (name, colour) in picked)
        {
            var term = terms.First(t => t.name == name);
            var path = new StringBuilder();
            double last = 0;
            int n = 0;
            for (double lh = lx0; lh <= lx1 + 1e-9; lh += (lx1 - lx0) / 120)
            {
                double h = Math.Pow(10, lh);
                last = Worst(term, h * 3600, 120, 8).JumpRadians(term);
                path.Append(F($"{(n++ == 0 ? "M" : "L")}{X(h):0.0},{Y(last):0.0} "));
            }
            s.AppendLine($"<path d=\"{path}\" fill=\"none\" stroke=\"{colour}\" stroke-width=\"2\"/>");
            s.AppendLine(F($"<text x=\"{L + PW + 8}\" y=\"{Y(last) + 4:0.0}\" fill=\"{Ink}\">{name}</text>"));
        }
        s.AppendLine("</svg>");
        return s.ToString();
    }

    static string F(FormattableString f) => f.ToString(Inv);
}
