// Experiment #1694, where a lost raft ends up: rafts gone from the landings where they go, followed on over the open sea until they take the ground of any island or the hours run out, and what a crew left ashore would have to cross to reach them.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Adrift
{
    const float Dt = 2f * CoreBody.PhysicsStep;

    public static void Say(int landings, float hours)
    {
        var spots = Trials.Spots(40).Where(s => s.beach.slope > 0.18f).Take(landings).ToList();
        var lines = new string[spots.Count];
        Parallel.For(0, spots.Count, k =>
        {
            var spot = spots[k];
            var isle = spot.beach.isle;
            double begins = Trials.Begins(spot, "any"), t = begins;
            var skies = new Skies(isle.seed, spot.beach.shore, begins - 20.0, hours * 3600.0 + 60.0);
            var sea = new ShoreSea(skies, isle.bed, spot.beach.shore, false, 0f);
            sea.Advance(t, spot.beach.shore);
            var raft = new LeftRaft(isle, sea, skies) { out_ = spot.beach.out_, keepsOn = true };
            raft.Lie(spot.beach.shore + spot.beach.out_ * 40f, -spot.beach.out_);
            raft.Leave(Left.Sand);
            var near = new List<IslandPlan>();
            string end = null;
            float after5 = 0f, after30 = 0f;
            int steps = (int)(hours * 3600f / Dt), sure = 0;
            for (int i = 1; i <= steps && end == null; i++)
            {
                sea.Advance(t, raft.At);
                raft.Tick(t, Dt);
                t += Dt;
                if (i == (int)(300f / Dt)) after5 = (raft.At - raft.leftAt).magnitude;
                if (i == (int)(1800f / Dt)) after30 = (raft.At - raft.leftAt).magnitude;
                if (i % 400 != 0) continue;
                IslandPlan.Near(isle.seed, raft.At, 600f, near);
                bool ashore = near.Any(p => p.Height(raft.At) > -0.5f);
                sure = ashore ? sure + 1 : 0;
                if (sure >= 6) end = near.Any(p => p.centre == isle.plan.centre) ? "back on the same island" : "ashore on another island";
            }
            lines[k] = $"landing {spot.number}, seed {isle.seed}, {isle.plan.kind}: {after5:0} m off after 5 minutes, {after30:0} after 30; {end ?? "still at sea"} after {(t - begins) / 60.0:0} minutes, {(raft.At - raft.leftAt).magnitude:0} m from where she lay";
        });
        foreach (var l in lines) Console.WriteLine(l);
    }
}
