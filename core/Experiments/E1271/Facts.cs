// What seed 1 gives the alarm to work with, from the game's own plan: which roosts have a hawk, how often it stoops, and how many birds are there to go up at each stoop through the day, with the day running as in play and with the hour held as a list of views holds it.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class Facts
{
    public const int Days = 20;

    public static void Say(Action<string> say)
    {
        var home = IslandPlan.Home(1);
        say($"home: centre {home.centre.x:0},{home.centre.y:0}, half {home.half:0} m; the dock's head {home.DockHead.x:0.0},{home.DockHead.y:0.0}, the village's way {home.villageWay.x:0.00},{home.villageWay.y:0.00}");
        var islands = new List<IslandPlan>();
        IslandPlan.Near(1, home.centre, 12000f, islands);
        var hunted = new List<Colony>();
        foreach (var isle in islands)
        {
            var all = new List<Colony>();
            Colony.Of(isle, all);
            foreach (var c in all)
            {
                string who = c.kind.hunter ? $"stoops every {c.Hunt / c.count:0.000} s on the {(c.quarry != null ? c.quarry.kind.name : "none")}s" : c.hunter != null ? "hunted" : "no hawk";
                say($"  {isle.kind,-6} at {isle.centre.x,6:0},{isle.centre.y,6:0}: {c.count,3} {c.kind.name,-12} roost {c.roost.x:0.0},{c.roost.y:0.0},{c.roost.z:0.0}  {who}");
                if (c.hunter != null && !c.kind.pirate) hunted.Add(c);
            }
        }
        foreach (var c in hunted) Hunted(c, say);
    }

    static void Hunted(Colony c, Action<string> say)
    {
        say($"the {c.count} {c.kind.name}s at {c.roost.x:0},{c.roost.z:0}, the birds up at each stoop's top, the day running ({Days} days):");
        Colony.hourStandsStill = false;
        int stoops = 0, some = 0, ten = 0, twenty = 0;
        var tops = new List<float>();
        for (int day = 0; day < Days; day++)
        {
            string line = "";
            foreach (var (hour, clock) in Tops(c, day * Pace.Settings.DaySeconds, Pace.Settings.DaySeconds, float.NaN))
            {
                int up = Up(c, hour, clock);
                stoops++;
                if (up > 0) tops.Add(up);
                if (up > 0) some++;
                if (up >= 10) ten++;
                if (up >= 20) twenty++;
                line += $" {hour:0.0} h: {up};";
            }
            if (day < 4) say($"  day {day}:{line}");
        }
        Colony.hourStandsStill = true;
        say($"  a day: {stoops / (float)Days:0.0} stoops, {some / (float)Days:0.0} with any bird up, {ten / (float)Days:0.0} with 10 or more, {twenty / (float)Days:0.0} with 20 or more; the birds up when any are: median {Measures.Quantile(tops, 0.5f):0}, most {Measures.Quantile(tops, 1f):0}");
        string held = "";
        for (float hour = 7f; hour <= 18f; hour += 0.5f)
        {
            int times = 0, up = 0;
            foreach (var (_, clock) in Tops(c, 0.0, 1200.0, hour))
            {
                up += Up(c, hour, clock);
                times++;
            }
            if (times > 0) held += $" {hour:0.0} h {up / (float)times:0};";
        }
        say("  the hour held, the mean birds up:" + held);
        Hawk(c, say);
    }

    static void Hawk(Colony c, Action<string> say)
    {
        var goal = c.roost + Vector3.up * 7f;
        float planned = float.MaxValue, came = 0f, from = 0f, fastest = 0f;
        for (int q = 0; q < 8; q++)
        {
            double stoop = (100 + q) * (double)c.hunter.Hunt;
            var r = new Roost(c, Steered.Today) { catches = false };
            float near = float.MaxValue;
            var was = r.HawkPlan(stoop).at;
            from += (was - goal).magnitude / 8f;
            for (int k = 0; k < (int)(30f / Program.Dt); k++)
            {
                float s = k * Program.Dt - 15f;
                r.Step(stoop + s, Program.Dt);
                var plan = r.HawkPlan(stoop + s).at;
                if (s > 0f && s < 9f)
                {
                    fastest = Mathf.Max(fastest, (plan - was).magnitude / Program.Dt);
                    planned = Mathf.Min(planned, (plan - goal).magnitude);
                    near = Mathf.Min(near, (r.hawkAt - goal).magnitude);
                }
                was = plan;
            }
            came += near / 8f;
        }
        say($"  the hawk's stoop starts {from:0} m from the roost; its plan moves at up to {fastest:0} m/s, its body flies at most {c.hunter.kind.speed * 2.6f:0} m/s; its plan comes to {planned:0} m of the point over the roost, its body to {came:0} m (mean of 8 stoops)");
    }

    static IEnumerable<(float hour, double clock)> Tops(Colony c, double from, double seconds, float held)
    {
        float was = 0f;
        for (double clock = from; clock < from + seconds; clock += 0.25)
        {
            float hour = float.IsNaN(held) ? Pace.Settings.HourAt(clock, 0f) : held;
            float alarm = c.hunter.Alarm(hour, clock, 0f);
            if (alarm >= 0.999f && was < 0.999f) yield return (hour, clock);
            was = alarm;
        }
    }

    public static int Up(Colony c, float hour, double clock)
    {
        int up = 0;
        var shared = c.Now(hour, clock, 0f);
        for (int i = 0; i < c.count; i++)
            if (c.At(i, hour, clock, 0f, shared).doing == BirdDoing.Alarmed) up++;
        return up;
    }
}
