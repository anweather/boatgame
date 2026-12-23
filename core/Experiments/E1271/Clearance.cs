// How high over the ground a whole roost up in alarm flies, by its plan, at every hunted roost of twelve seeds: today's rings against the one lap.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class Clearance
{
    public const int Seeds = 12, Stoops = 6;
    public const float From = 3f, To = 14f;

    public static List<(int seed, Colony roost)> Hunted(int seeds, float within)
    {
        var found = new List<(int, Colony)>();
        var seen = new HashSet<(float, float)>();
        for (int seed = 1; seed <= seeds; seed++)
        {
            var islands = new List<IslandPlan>();
            IslandPlan.Near(seed, IslandPlan.Home(seed).centre, within, islands);
            foreach (var isle in islands)
            {
                var all = new List<Colony>();
                Colony.Of(isle, all);
                foreach (var c in all)
                    if (c.hunter != null && !c.kind.pirate && seen.Add((c.roost.x, c.roost.z))) found.Add((seed, c));
            }
        }
        return found;
    }

    public static void Say(Action<string> say)
    {
        var roosts = Hunted(Seeds, 14000f);
        say($"the lowest bird of a whole roost up in alarm over the ground under it, by the plan, {From} to {To} s into {Stoops} stoops, at the {roosts.Count} hunted roosts within 14 km of home in seeds 1 to {Seeds}:");
        foreach (var steered in new[] { Steered.Today, Steered.OneLap })
        {
            float least = float.MaxValue;
            int into = 0;
            var each = new List<float>();
            foreach (var (_, c) in roosts)
            {
                float lowest = Least(c, steered);
                each.Add(lowest);
                least = Mathf.Min(least, lowest);
                if (lowest < 0f) into++;
            }
            say($"  {(steered == Steered.Today ? "today's rings" : "the one lap")}: under the ground at {into} of them, {least:0} m at the worst; half of them {Measures.Quantile(each, 0.5f):0} m or lower");
        }
    }

    static float Least(Colony c, Steered steered)
    {
        var r = new Roost(c, steered);
        float least = float.MaxValue;
        for (int q = 0; q < Stoops; q++)
            for (float s = From; s < To; s += 0.5f)
            {
                double clock = Program.Stoop(c, 100 + q) + s;
                r.Share(clock);
                r.Plan(clock);
                foreach (var p in r.plan) least = Mathf.Min(least, p.at.y - c.island.Height(new Vector2(p.at.x, p.at.z)));
            }
        return least;
    }
}
