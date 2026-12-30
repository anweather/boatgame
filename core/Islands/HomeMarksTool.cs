// The island tool's home-marks [seeds]: where an old pair of leading marks can stand at home, behind the gap in the home reef, in each of the first worlds, and how wide that gap is for a raft (#1782, leading marks).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[PlaceTool("home-marks")]
public static class HomeMarksTool
{
    public static int Run(string[] args)
    {
        int seeds = args.Length > 1 ? int.Parse(args[1]) : 20;
        foreach (var line in Enumerable.Range(1, seeds).Select(s =>
        {
            var plan = IslandPlan.Home(s);
            var g = plan.Grown;
            var inward = (g.origin - g.gap).normalized;
            var across = new Vector2(inward.y, -inward.x);
            float wide = 0f;
            bool Passes(float x)
            {
                for (float t = -45f; t <= 45f; t += 1f)
                    if (plan.Height(g.gap + across * x + inward * t) > -QuickRun.RaftDraws - 0.1f) return false;
                return true;
            }
            for (float x = -60f; x <= 60f; x += 1f) if (Passes(x)) wide++;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var place = LeadingMarks.AtHome(plan);
            string where = place == null ? "no place" : $"stone {place.line.near} at {plan.Height(place.line.near):0.0} m, pole {place.line.far} at {plan.Height(place.line.far):0.0} m, {place.line.Between:0} m apart, least water {place.least:0.0} m, {(place.line.near - plan.village).magnitude:0} m from the village, {(place.line.near - plan.DockHead).magnitude:0} m from the dock's head, {place.line.AsideAsSeen(place.shore, LeadingLine.InLineWithin):0.0} m aside at the gap is the least an eye tells, found in {watch.ElapsedMilliseconds} ms";
            return $"world {s}: gap {wide:0} m of 120 m carries a raft; {where}";
        }).ToList()) Console.WriteLine(line);
        return 0;
    }
}
