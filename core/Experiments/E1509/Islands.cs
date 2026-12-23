using System;
using System.Collections.Generic;
using UnityEngine;

// The islands the tide's experiments read: the home island as played (grown) and as it was, the seed's nearest islands with a reef, and its nearest atolls, each with its ring read and its tide's range.
public sealed class Island
{
    public string name;
    public IslandPlan plan;
    public RingScan ring;
    public float range, reefWidth, dockX;
    public bool home;

    public static Island Of(string name, IslandPlan plan, bool home, float reach, float window)
    {
        var ring = new RingScan(xz => plan.Shape(xz, out _, out _, out _, false), plan.centre, reach, window, 2880);
        return new Island
        {
            name = name,
            plan = plan,
            ring = ring,
            home = home,
            range = TideTrial.RangeOf(plan, home),
            reefWidth = plan.Grown != null ? GrownHome.ReefWidth : plan.reefWidth,
            dockX = home ? plan.DockHead.x : plan.centre.x,
        };
    }

    public static Island Home(int seed, bool grown)
    {
        var p = grown ? IslandPlan.MakeGrownHome(seed) : IslandPlan.MakeHome(seed);
        return Of(grown ? "home (grown, as played)" : "home (today's shape)", p, true, grown ? p.half : p.reefAt * 1.6f + 80f, 40f);
    }

    public static List<Island> Seeded(int seed, Func<IslandPlan, bool> wanted, int count, string label)
    {
        var plans = new List<(float d, IslandPlan p)>();
        var home = World.HomeCentre;
        int around = 4;
        for (int i = -around; i <= around; i++)
            for (int j = -around; j <= around; j++)
            {
                var p = IslandPlan.OfSquare(seed, i, j);
                if (p == null || p.reefAt <= 0f || !wanted(p)) continue;
                float d = (p.centre - home).magnitude;
                if (d < 3000f) continue;
                plans.Add((d, p));
            }
        plans.Sort((a, b) => a.d.CompareTo(b.d));
        var islands = new List<Island>();
        for (int k = 0; k < Mathf.Min(count, plans.Count); k++)
        {
            var p = plans[k].p;
            islands.Add(Of($"{label} {k + 1} ({p.kind}, {plans[k].d / 1000f:0.0} km off)", p, false, p.reefAt * 1.6f + 80f, Mathf.Max(40f, p.reefWidth * 2.5f)));
        }
        return islands;
    }
}
