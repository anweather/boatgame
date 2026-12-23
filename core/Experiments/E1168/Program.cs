// Experiment #1168, the outside half: two canoes lashed with two beams (fore and aft) sailed in the core (CoreBoat, the game's beam load) in wind 3, 5 and 7 on the swell, at four points of sail; how hard the beams are pulled, and so how many of a hand-bound lashing's eight turns each needs to hold, to stay out of the helm's amber (60%) and red (80%), and whether a sloppy lashing would snap.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

sealed class Helm : ICrew
{
    public Vector3 Place { get; set; }
    public bool HasTiller => true;
    public float Steer => 0f;
    public float Throttle => 0f;
    public float OarPort => 0f;
    public float OarStarboard => 0f;
    public bool Bailing => false;
    public float Anchoring => 0f;
    public float High => Rest.SitHigh;
}

static class Program
{
    const int Turns = 8, Beams = 2;
    const float CanoesBeam = 800f, Dt = CoreBody.PhysicsStep, Settle = 30f, Sailed = 180f, Amber = 0.6f, Red = 0.8f;
    static readonly float[] Winds = { 0f, 3f, 5f, 7f };
    static readonly (string name, float off)[] Points = { ("close-hauled", 50f), ("a beam reach", 90f), ("a broad reach", 135f), ("running", 180f) };
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static void Run(CoreBoat boat, float seconds, Action each = null)
    {
        int steps = Mathf.RoundToInt(seconds / Dt);
        for (int i = 0; i < steps; i++)
        {
            each?.Invoke();
            boat.Tick(Dt);
        }
    }

    static int Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(folder);
        var o = new StringBuilder();
        var canoe = BoatDesign.Canoe;
        float gap = LashPlan.Gap(canoe, canoe), full = LashPlan.Strength(CanoesBeam, canoe, gap);
        o.AppendLine(QuickRun.SwellSaid(out var swell));
        o.AppendLine(string.Format(Inv, "Two canoes {0:0.00} m apart, {1} beams, each beam {2:0} at full strength (LashPlan.Strength, eight turns); a lashing of n turns holds n/8 of that. Each point of sail: {3:0} s to settle, then {4:0} s sailed with the heading held, the sail set; the load is CoreBoat's (the joined hull's weight and the water on it, as BoatLashing bends a beam).", gap, Beams, full, Settle, Sailed));
        o.AppendLine("Per row: the most load on a beam over the run, the load it is over 1% of the time, then the fewest turns to hold the most (strain under 100%), to stay out of red (under 80%) and out of amber (under 60%), and the time 4 of 8 turns (a sloppy lashing) would spend in amber.");
        o.AppendLine();
        foreach (float wind in Winds)
        {
            var w = swell;
            if (wind == 0f) w.swellHeight = 0f;
            w.windStrength = wind;
            w.gusts = 0f;
            w.windToward = new Vector2(0f, 1f);
            var waves = new SeaWaves();
            waves.Build(QuickRun.Seed, w);
            var sea = new OpenSea(waves) { strength = wind };
            foreach (var (name, off) in Points)
            {
                float yaw = off;
                var boat = new CoreBoat(canoe, sea, Vector3.zero, yaw);
                boat.Lash(canoe, new Vector3(gap, 0f, 0f), Beams);
                boat.crew.Add(new Helm { Place = new Vector3(0f, 0f, -canoe.length * 0.25f) });
                boat.Weigh();
                boat.time = QuickRun.TourClock;
                boat.wind = w.Wind;
                boat.step.Sail.set = wind > 0f ? 1f : 0f;
                boat.beamStrength = full;
                boat.LayOnSea();
                boat.body.freezeYaw = true;
                Run(boat, Settle);
                var loads = new List<float>();
                float most = 0f, speed = 0f;
                int n = 0;
                Run(boat, Sailed, () =>
                {
                    float l = 0f;
                    foreach (var h in boat.lashed) l = Mathf.Max(l, h.load);
                    loads.Add(l);
                    most = Mathf.Max(most, l);
                    speed += boat.body.velocity.magnitude;
                    n++;
                });
                loads.Sort();
                float p99 = loads[(int)(loads.Count * 0.99f)], p1 = loads[(int)(loads.Count * 0.01f)];
                int hold = Need(most, full, 1f), noRed = Need(most, full, Red), noAmber = Need(most, full, Amber);
                float sloppy = full * 4f / Turns;
                int over = 0;
                foreach (var l in loads) if (l / sloppy > Amber) over++;
                o.AppendLine(string.Format(Inv, "wind {0:0} {1,-14} {2,4:0.0} m/s: the beam's load at most {3,6:0} ({4,4:0%} of full), 1% of the time over {5,6:0}, under {11,4:0}; turns to hold {6}, out of red {7}, out of amber {8}; 4 turns in amber {9,5:0.0%} of the time{10}",
                    wind, name, speed / n, most, most / full, p99, hold, noRed, noAmber, (float)over / loads.Count, boat.BeamSnapped ? " (snapped at full strength)" : "", p1));
            }
        }
        File.WriteAllText(Path.Combine(folder, "measure.txt"), o.ToString());
        Console.Write(o.ToString());
        return 0;
    }

    static int Need(float load, float full, float under)
    {
        for (int t = 1; t <= Turns; t++) if (load < full * t / Turns * under) return t;
        return Turns + 1;
    }
}
