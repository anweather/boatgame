using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

// Experiment #1510: would a lagoon filling and emptying through its reef's gap (LagoonTrial, on #1509's TideTrial) make a stream in the gap that turns with the tide, strong at spring ebb and still at slack, so a crew learns to take the gap at slack.
public static class Program
{
    const int Seed = 1;
    const double Month = TideTrial.MonthDays * GameDay.Seconds, SpinUp = 1200.0;
    const float Dt = 2f, RaftSpeed = 1.1f, RaftOars = 0.77f, ShipOars = 1.03f, ShipSails = 4.2f, Slack = 0.3f, ReefFlatAt = -0.15f;
    static readonly float[] WavePeriods = { 3f, 4f, 6f, 8f, 12f };
    static readonly StringBuilder log = new();

    static void Say(string line)
    {
        Console.WriteLine(line);
        log.AppendLine(line);
    }

    sealed class Run
    {
        public float[] sea, lagoon, gap, deep, over;
        public bool[] spring;
        public float section, upper, lagoonArea;
        public string what;
    }

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = args.Length > 0 ? args[0] : "docs/research/experiments/1510-lagoon-stream";
        Directory.CreateDirectory(folder);
        Say($"Boats against the stream: the raft makes about {RaftSpeed:0.0} m/s under sail (the issue's figure), her oars at least {RaftOars:0.00} m/s; the ship rows {ShipOars:0.00} m/s and sails about {ShipSails:0.0} m/s in a fresh wind. Slack is the stream under {Slack:0.0} m/s.");
        Say($"The flow through each opening: speed = sqrt(head / (1/2g + n^2 L / depth^(4/3))), n = {LagoonTrial.Roughness}, L the reef's width across; the lagoon's level stepped every {Dt:0} s.");
        Say("");
        var grown = Island.Home(Seed, true);
        var today = Island.Home(Seed, false);
        var atolls = Island.Seeded(Seed, p => p.kind == IslandKind.Atoll, 3, "seed atoll");
        Run chartRun = null, chartFlat = null;
        foreach (var i in new[] { grown, today }.Concat(atolls))
        {
            var ranges = i == grown ? new[] { 0.6f, 1.0f } : new[] { i.range };
            foreach (float range in ranges)
            {
                var plain = Simulate(i, range, 0f, "as the reef is built");
                Report(i, range, plain);
                float raise = ReefFlatAt - MedianCrest(i);
                var flat = Simulate(i, range, raise, $"its crest raised {raise:0.00} m to a reef flat at {ReefFlatAt:0.00} m");
                Report(i, range, flat);
                if (i == grown && range == 0.6f)
                {
                    chartRun = plain;
                    chartFlat = flat;
                }
            }
        }
        Chart(chartRun, chartFlat, Path.Combine(folder, "home-gap-stream.png"));
        File.WriteAllText(Path.Combine(folder, "numbers.txt"), log.ToString());
        return 0;
    }

    static RingScan.Opening MainGap(Island i) => i.ring.Openings(0.9f, 3f).OrderByDescending(o => o.Section(0f, i.ring)).First();

    static float MedianCrest(Island i)
    {
        var gap = new HashSet<int>(MainGap(i).Rays(i.ring.rays));
        var h = new List<float>();
        for (int k = 0; k < i.ring.rays; k++) if (!i.ring.closed[k] && !gap.Contains(k)) h.Add(i.ring.crestHeight[k]);
        h.Sort();
        return h[h.Count / 2];
    }

    static Run Simulate(Island i, float range, float raise, string what)
    {
        var gapOpening = MainGap(i);
        var gapRays = new HashSet<int>(gapOpening.Rays(i.ring.rays));
        var lagoon = new LagoonTrial(i.ring, i.reefWidth, gapRays, raise);
        int n = (int)(Month / Dt);
        var run = new Run
        {
            sea = new float[n], lagoon = new float[n], gap = new float[n], deep = new float[n], over = new float[n], spring = new bool[n],
            section = gapOpening.Section(0f, i.ring), lagoonArea = i.ring.Area(0f), what = what,
        };
        lagoon.Start(TideTrial.Level(-SpinUp, i.dockX, range));
        for (double t = -SpinUp; t < 0; t += Dt) lagoon.Step(TideTrial.Level(t + Dt, i.dockX, range), Dt);
        for (int s = 0; s < n; s++)
        {
            double t = s * Dt;
            float sea = TideTrial.Level(t + Dt, i.dockX, range);
            lagoon.Step(sea, Dt);
            float mid = 0.5f * (sea + lagoon.Level);
            float section = gapOpening.Section(mid, i.ring);
            run.sea[s] = sea;
            run.lagoon[s] = lagoon.Level;
            run.gap[s] = section > 0f ? lagoon.GapFlow / section : 0f;
            run.deep[s] = lagoon.Speed(gapOpening.deepest, sea, lagoon.Level);
            float overSection = 0f;
            for (int k = 0; k < i.ring.rays; k++)
                if (!i.ring.closed[k] && !gapRays.Contains(k)) overSection += i.ring.crestWidth[k] * Mathf.Max(0f, Mathf.Max(sea, lagoon.Level) - i.ring.crestHeight[k] - raise);
            run.over[s] = overSection > 0f ? (lagoon.Through - lagoon.GapFlow) / overSection : 0f;
            float m = TideTrial.Month(t) * 2f % 1f;
            run.spring[s] = m < 0.25f || m > 0.75f;
            float rate = (TideTrial.Level(t + 1.0, i.dockX, range) - TideTrial.Level(t - 1.0, i.dockX, range)) / 2f;
            run.upper = Mathf.Max(run.upper, Mathf.Abs(rate) * run.lagoonArea / Mathf.Max(run.section, 1f));
        }
        return run;
    }

    static void Report(Island i, float range, Run r)
    {
        var o = MainGap(i);
        int n = r.sea.Length;
        Say($"{i.name}, spring range {range:0.00} m, {r.what}:");
        Say($"  lagoon {r.lagoonArea / 1e4f:0.0} ha; its gap at {o.bearing:0} degrees {o.width:0} m wide, {-o.deepest:0.00} m deep at most, {r.section:0} m2 across at mean sea level");
        float seaRange = r.sea.Max() - r.sea.Min(), lagoonRange = r.lagoon.Max() - r.lagoon.Min();
        Say($"  the lagoon's own range {lagoonRange:0.00} m of the sea's {seaRange:0.00}; its high water {Lag(r.sea, r.lagoon):0} s after the sea's; the head across the reef at most {Enumerable.Range(0, n).Max(s => Mathf.Abs(r.sea[s] - r.lagoon[s])) * 100:0.0} cm");
        float springFlood = Most(r, true, 1), springEbb = Most(r, true, -1), neapFlood = Most(r, false, 1), neapEbb = Most(r, false, -1);
        Say($"  the gap's stream (mean across it): spring flood {springFlood:0.00} m/s in, spring ebb {springEbb:0.00} m/s out; neap flood {neapFlood:0.00}, neap ebb {neapEbb:0.00}; at its deepest {r.deep.Max():0.00} in and {-r.deep.Min():0.00} out");
        Say($"  if every drop came through the gap alone: {r.upper:0.00} m/s at most");
        Say($"  the stream over the reef's crest (mean): {r.over.Max():0.00} m/s in, {-r.over.Min():0.00} out at most");
        float m = (float)(Dt / 60.0);
        Say($"  minutes a month the gap's stream beats the raft's sailing ({RaftSpeed:0.0}): {r.gap.Count(u => Mathf.Abs(u) > RaftSpeed) * m:0.0}; her oars ({RaftOars:0.00}): {r.gap.Count(u => Mathf.Abs(u) > RaftOars) * m:0.0}; the ship's oars ({ShipOars:0.00}): {r.gap.Count(u => Mathf.Abs(u) > ShipOars) * m:0.0}; the ship's sails: {r.gap.Count(u => Mathf.Abs(u) > ShipSails) * m:0.0}; of {Month / 60:0}");
        var slacks = Spells(r.gap, u => Mathf.Abs(u) < Slack);
        var strong = Spells(r.gap, u => Mathf.Abs(u) > RaftOars);
        Say($"  slack (under {Slack:0.0} m/s): {slacks.Count} spells a month, {(slacks.Count == 0 ? 0f : slacks.Average() * m):0.0} min each on average ({(slacks.Count == 0 ? 0f : slacks.Min() * m):0.0} to {(slacks.Count == 0 ? 0f : slacks.Max() * m):0.0}); stronger than the raft's oars: {strong.Count} spells, longest {(strong.Count == 0 ? 0f : strong.Max() * m):0.0} min");
        float ebb = -r.gap.Min();
        Say($"  waves running in against the strongest ebb ({ebb:0.00} m/s) at the gap's mouth: {string.Join("; ", WavePeriods.Select(p => Against(p, ebb)))}");
        Say("");
    }

    static float Most(Run r, bool spring, int sign)
    {
        float most = 0f;
        for (int s = 0; s < r.gap.Length; s++)
            if (r.spring[s] == spring) most = Mathf.Max(most, sign * r.gap[s]);
        return most;
    }

    static float Lag(float[] a, float[] b)
    {
        int best = 0;
        float bestSum = float.MinValue;
        for (int shift = 0; shift < 200; shift++)
        {
            float sum = 0f;
            for (int s = 0; s + shift < a.Length; s++) sum += a[s] * b[s + shift];
            if (sum > bestSum)
            {
                bestSum = sum;
                best = shift;
            }
        }
        return best * Dt;
    }

    static List<int> Spells(float[] v, Func<float, bool> when)
    {
        var spells = new List<int>();
        int run = 0;
        bool started = false;
        foreach (var x in v)
        {
            if (when(x)) run++;
            else
            {
                if (run > 0 && started) spells.Add(run);
                run = 0;
                started = true;
            }
        }
        return spells;
    }

    static string Against(float period, float ebb)
    {
        float g = LagoonTrial.Gravity, omega = 2f * Mathf.PI / period, k0 = omega * omega / g;
        float sigma0 = omega, cg0 = 0.5f * sigma0 / k0;
        if (ebb <= 0f) return $"{period:0} s: unchanged";
        float kStar = g / (4f * ebb * ebb);
        if (omega >= g / (4f * ebb)) return $"{period:0} s: blocked (stopped at the mouth, breaking)";
        float lo = k0, hi = kStar, k;
        for (int i = 0; i < 60; i++)
        {
            float mid = 0.5f * (lo + hi);
            if (Mathf.Sqrt(g * mid) - mid * ebb < omega) lo = mid;
            else hi = mid;
        }
        k = 0.5f * (lo + hi);
        float sigma = Mathf.Sqrt(g * k), cg = 0.5f * sigma / k;
        float height = Mathf.Sqrt(cg0 * sigma / (sigma0 * (cg - ebb)));
        return $"{period:0} s: {height:0.00}x as high, {height * k / k0:0.00}x as steep";
    }

    static void Chart(Run plain, Run flat, string path)
    {
        const int W = 1800, H = 640, left = 80, right = 20;
        var png = new Png(W, H);
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++) png.Set(x, y, 250, 250, 246);
        int n = plain.gap.Length;
        int X(int s) => left + (int)((long)s * (W - left - right) / n);
        void Panel(int top, int bottom, float lo, float hi, float[] grid, string unit)
        {
            foreach (float v in grid)
            {
                int y = top + (int)((hi - v) / (hi - lo) * (bottom - top));
                for (int x = left; x < W - right; x++) png.Set(x, y, 205, 205, 205);
                Font.Write(png, 6, y - 5, $"{v:0.0}{unit}", 2, 90, 90, 90);
            }
        }
        void Trace(float[] v, int top, int bottom, float lo, float hi, byte r, byte g, byte b)
        {
            int px = -1, py = -1;
            for (int s = 0; s < n; s += 2)
            {
                int x = X(s), y = top + (int)((hi - Mathf.Clamp(v[s], lo, hi)) / (hi - lo) * (bottom - top));
                if (px >= 0) Line(png, px, py, x, y, r, g, b);
                px = x;
                py = y;
            }
        }
        Panel(40, 200, -0.35f, 0.35f, new[] { -0.3f, 0f, 0.3f }, " M");
        Trace(plain.sea, 40, 200, -0.35f, 0.35f, 30, 70, 140);
        Trace(plain.lagoon, 40, 200, -0.35f, 0.35f, 220, 120, 40);
        Font.Write(png, left, 22, "THE SEA (BLUE) AND THE LAGOON (ORANGE) AT HOME, SPRING RANGE 0.6 M", 2, 30, 30, 30);
        float top2 = 250, bottom2 = 600, lo2 = -2.3f, hi2 = 2.3f;
        Panel((int)top2, (int)bottom2, lo2, hi2, new[] { -1.5f, -RaftSpeed, 0f, RaftSpeed, 1.5f }, "");
        Trace(plain.gap, (int)top2, (int)bottom2, lo2, hi2, 30, 70, 140);
        Trace(flat.gap, (int)top2, (int)bottom2, lo2, hi2, 200, 40, 40);
        Font.Write(png, left, 232, "THE STREAM IN THE GAP, M/S (+ IN, - OUT): BLUE THE REEF AS BUILT, RED A REEF FLAT AT -0.15 M; LINES AT THE RAFT'S 1.1", 2, 30, 30, 30);
        for (int d = 0; d <= (int)TideTrial.MonthDays; d++)
        {
            int x = X((int)(d * GameDay.Seconds / Dt));
            Font.Write(png, x - 30, 612, $"{d * GameDay.Minutes:0} MIN", 2, 60, 60, 60);
        }
        png.Save(path);
    }

    static void Line(Png png, int x0, int y0, int x1, int y1, byte r, byte g, byte b)
    {
        int steps = Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)) + 1;
        for (int s = 0; s <= steps; s++)
        {
            int x = x0 + (x1 - x0) * s / steps, y = y0 + (y1 - y0) * s / steps;
            png.Set(x, y, r, g, b);
            png.Set(x, y + 1, r, g, b);
        }
    }
}
