// The ways a roost can go up, side by side: today's rings, the rings all one way, four rounds of steering by the nearest seven and the game's one lap, each flown through the same sixteen stoops of the hawk with every bird at home, and in play, through every stoop of twenty days that finds enough birds on the roost.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class Table
{
    public const int Stoops = 16, Days = 20, Enough = 10;
    public const float ByTheRoost = 100f;
    public static readonly string[] Phases = { "rising", "top", "settling" };

    public static int PhaseOf(float s) => s < 2f ? -1 : s < 4.5f ? 0 : s < 9f ? 1 : s < 16f ? 2 : -1;

    public static List<FlockRules> Rounds() => new()
    {
        new FlockRules { name = "seven, round 1" },
        new FlockRules { name = "seven, round 2", toOwnRing = false },
        new FlockRules { name = "seven, round 3", toOwnRing = false, hold = 0.35f, frightWithin = 25f },
        Seven,
    };

    public static readonly FlockRules Seven = new() { name = "seven, round 4", toOwnRing = false, hold = 0.35f, frightWithin = 25f, leave = 2.5f, sooner = true, flat = 0.6f, apart = 6f };

    public static List<(string name, Func<Colony, Roost> make)> Ways(bool rounds)
    {
        var ways = new List<(string, Func<Colony, Roost>)>
        {
            ("today", c => new Roost(c, Steered.Today)),
            ("one way round", c => new Roost(c, Steered.OneWayRound)),
        };
        foreach (var r in Rounds())
            if (rounds || r == Seven) ways.Add((r.name, c => new Roost(c, Steered.NearestSeven, r)));
        ways.Add(("one lap", c => new Roost(c, Steered.OneLap)));
        return ways;
    }

    public static void AllHome(int birds, bool rounds, Action<string> say)
    {
        say($"{birds} birds, all on the roost when the hawk comes, one hawk, {Stoops} stoops; rising is 2 to 4.5 s into the stoop, top 4.5 to 9 s, settling 9 to 16 s");
        var roost = Roost.Of(Program.Terns(), birds);
        foreach (var (name, make) in Ways(rounds))
        {
            var sums = new Look[3];
            var frames = new int[3];
            int caught = 0;
            float alone = 0f, down = 0f, seconds = 0f, slow = 0f, apart = 0f;
            int birdsIn = 0, turned = 0, frightened = 0;
            for (int q = 0; q < Stoops; q++)
            {
                double stoop = Program.Stoop(roost, 100 + q);
                var r = make(roost);
                Fly(r, stoop, -1f, 27f, float.MaxValue, sums, frames, ref alone, ref down);
                caught += r.caught;
                var t = TurnShared.Of(make(roost), stoop, Program.Dt);
                seconds += t.seconds / Stoops;
                slow += 1f / t.speed / Stoops;
                apart += t.apart / Stoops;
                var p = TurnPassed.Of(() => make(roost), stoop, Program.Dt);
                birdsIn += p.birds;
                turned += p.turned;
                frightened += p.frightened;
            }
            say($"{name}: the hawk catches one in {caught} of {Stoops} stoops; the last bird is down at {down:0.0} s; at worst {alone:0} birds alone");
            for (int p = 0; p < 3; p++) say(Row(Phases[p], sums[p] / Math.Max(frames[p], 1)));
            say(apart < 15f ? $"  the turn from 5 to 12 s: each bird flies the flock's own turn to within {apart:0} degrees, 90% of them within {seconds:0.0} s of each other, so it crosses at {1f / slow:0} m/s"
                : $"  the turn from 5 to 12 s: none shared; whatever its delay, a bird is {apart:0} degrees off the flock's heading");
            say($"  the hawk's fright near it turns {100f * turned / birdsIn:0}% of the birds, {100f * (turned - frightened) / Math.Max(turned, 1):0}% of those never having had it in reach");
        }
    }

    public static void InPlay(Colony c, Action<string> say)
    {
        var stoops = new List<(double clock, int up)>();
        Colony.hourStandsStill = false;
        double from = Math.Ceiling(60.0 / c.hunter.Hunt) * c.hunter.Hunt;
        for (double clock = from; clock < Days * Pace.Settings.DaySeconds; clock += c.hunter.Hunt)
        {
            int up = Facts.Up(c, Pace.Settings.HourAt(clock + 5.0, 0f), clock + 5.0);
            if (up >= Enough) stoops.Add((clock, up));
        }
        float mean = 0f;
        foreach (var (_, up) in stoops) mean += up / (float)Math.Max(stoops.Count, 1);
        say($"in play, the {c.count} terns at {c.roost.x:0},{c.roost.z:0}: the {stoops.Count} stoops in {Days} days with {Enough} birds or more to frighten ({mean:0} of them on average), some of them only now flying home");
        foreach (var (name, make) in Ways(false))
            foreach (float within in new[] { float.MaxValue, ByTheRoost })
            {
                var sums = new Look[3];
                var frames = new int[3];
                int caught = 0;
                float alone = 0f, down = 0f;
                foreach (var (clock, _) in stoops)
                {
                    var r = make(c);
                    r.allHome = false;
                    Fly(r, clock, -20f, 27f, within, sums, frames, ref alone, ref down);
                    caught += r.caught;
                }
                say(within == ByTheRoost ? $"{name}, only the birds within {within:0} m of the roost:" : $"{name}: the hawk catches one in {caught} of {stoops.Count} stoops");
                for (int p = 0; p < 3; p++) say(Row(Phases[p], sums[p] / Math.Max(frames[p], 1)));
            }
        Colony.hourStandsStill = true;
    }

    static void Fly(Roost r, double stoop, float from, float to, float within, Look[] sums, int[] frames, ref float alone, ref float down)
    {
        int steps = (int)Math.Round((to - from) / Program.Dt);
        for (int k = 0; k < steps; k++)
        {
            float s = from + k * Program.Dt;
            r.Step(stoop + s, Program.Dt);
            if (s > 9f)
                for (int i = 0; i < r.Count; i++)
                    if (r.up[i]) down = Math.Max(down, s);
            int phase = PhaseOf(s);
            if (phase < 0) continue;
            var look = Measures.Of(r, within);
            if (look.up < 2f) continue;
            sums[phase] += look;
            frames[phase]++;
            alone = Math.Max(alone, look.alone);
        }
    }

    static string Row(string phase, Look l) =>
        $"  {phase,-9} aligned {l.polar:0.00}, with its nearest seven {l.local,5:0.00}, round its middle {l.mill:0.00}; {l.alone:0.0} alone of {l.up:0}, {l.groups:0.0} groups; {l.wide:0} m wide, {l.tall:0} m tall, {l.off:0} m off the roost, the nearest bird {l.gap:0.0} m off, {l.touching:0.0} touching, {l.under:0.0} in the ground; the hawk {l.hawk:0} m off";
}
