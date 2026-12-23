// What a frame of 60 birds up in alarm costs in the core, each part by itself: where they should be (the plan) on today's rings and on the one lap, the bodies' steering today, as it was when each bird looked at every other (#1261, before B489), and by the nearest seven with a grid and without. Every way is timed in turn within each round, and the best of the rounds is taken.
using System;
using System.Diagnostics;
using System.Globalization;
using UnityEngine;

public static class Timing
{
    public const int Birds = 60, Rounds = 25, Frames = 4000;
    public const float At = 6.5f;

    public static void Say(Action<string> say)
    {
        var c = Roost.Of(Program.Terns(), Birds);
        double clock = Program.Stoop(c, 100) + At;
        var plain = Table.Seven;
        var pairs = new FlockRules { name = plain.name, toOwnRing = plain.toOwnRing, hold = plain.hold, frightWithin = plain.frightWithin, leave = plain.leave, sooner = plain.sooner, flat = plain.flat, apart = plain.apart, grid = false };
        Roost Up(Roost r)
        {
            r.catches = false;
            for (int k = 0; k < (int)((At + 1f) / Program.Dt); k++) r.Step(clock - At - 1.0 + k * (double)Program.Dt, Program.Dt);
            return r;
        }
        var today = Up(new Roost(c, Steered.Today));
        var every = Up(new Roost(c, Steered.Today) { everyOther = true });
        var seven = Up(new Roost(c, Steered.NearestSeven, plain));
        var sevenPairs = Up(new Roost(c, Steered.NearestSeven, pairs));
        var lap = Up(new Roost(c, Steered.OneLap));
        void Plan(Roost r)
        {
            r.Share(clock);
            r.Plan(clock);
        }
        var parts = new (string name, Action frame)[]
        {
            ("the plan, today's rings", () => Plan(today)),
            ("the plan, the one lap", () => Plan(lap)),
            ("steering, today (5 of the colony each)", () => today.Steer(0f)),
            ("steering, every other bird (before B489)", () => every.Steer(0f)),
            ("steering, the nearest seven by a grid", () => seven.Steer(0f)),
            ("steering, the nearest seven from every pair", () => sevenPairs.Steer(0f)),
            ("steering, on the one lap (today's, unchanged)", () => lap.Steer(0f)),
        };
        var best = new double[parts.Length];
        Array.Fill(best, double.MaxValue);
        var self = Process.GetCurrentProcess();
        string before = Load();
        for (int round = 0; round < Rounds; round++)
            for (int p = 0; p < parts.Length; p++)
            {
                self.Refresh();
                var from = self.TotalProcessorTime;
                for (int k = 0; k < Frames; k++) parts[p].frame();
                self.Refresh();
                best[p] = Math.Min(best[p], (self.TotalProcessorTime - from).TotalMilliseconds / Frames);
            }
        say($"a frame of {Birds} birds up, {At} s into a stoop, ms of the process's own processor time, the best of {Rounds} rounds of {Frames} frames, each way in turn in every round (.NET {Environment.Version} on this machine, its load {before} before and {Load()} after)");
        for (int p = 0; p < parts.Length; p++) say($"  {parts[p].name,-46} {best[p]:0.0000}");
        say($"  whole: today {best[0] + best[2]:0.0000}, before B489 {best[0] + best[3]:0.0000}, the nearest seven {best[0] + best[4]:0.0000} ({best[4] - best[2]:+0.0000} on today), the one lap {best[1] + best[6]:0.0000} ({best[1] + best[6] - best[0] - best[2]:+0.0000;-0.0000})");
    }

    static string Load()
    {
        try
        {
            using var p = Process.Start(new ProcessStartInfo("uptime") { RedirectStandardOutput = true });
            string said = p.StandardOutput.ReadToEnd();
            int at = said.LastIndexOf("average", StringComparison.Ordinal);
            string averages = said.Substring(said.IndexOf(':', at) + 1).Trim();
            return averages.Split(' ')[0].TrimEnd(',').ToString(CultureInfo.InvariantCulture);
        }
        catch (Exception)
        {
            return "not known";
        }
    }
}
