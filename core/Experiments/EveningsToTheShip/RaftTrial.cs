// The raft with the things a village could sell her crew, sailed in the game's own water (CoreBoat, as QuickRun.SailsAt sails each boat, by the same steering and the same weather): her speed off the wind at three winds as she is, under the loom's woven sail, with a steering oar (twice her rudder), with a leeboard (a deeper strip of hull held against sliding), and laden, under full sail or, where that turns her over, half or a quarter of it, so a mend's gain is measured and not guessed.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class RaftRig
{
    public string name;
    public SailCloth cloth;
    public float rudderTimes = 1f, finTimes = 1f, cargoKg;

    public static readonly RaftRig[] All =
    {
        new() { name = "as built" },
        new() { name = "woven sail", cloth = SailCloth.Woven },
        new() { name = "steering oar", rudderTimes = 2f },
        new() { name = "leeboard", finTimes = 3f },
        new() { name = "woven sail and leeboard", cloth = SailCloth.Woven, finTimes = 3f },
        new() { name = "420 kg aboard", cargoKg = 420f },
    };

    public static int Named(string name) => Array.FindIndex(All, r => r.name == name);
}

public static class RaftTrial
{
    public static readonly float[] Levels = { 1f, 2f, 3f };
    public const string Oars = "rowed straight into the wind";
    static readonly float[] Sails = { 1f, 0.5f, 0.25f };
    const float Settle = 40f, Measured = 60f;

    sealed class Tiller : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller => true;
        public float Steer => 0f;
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    static BoatDesign Design(RaftRig rig)
    {
        var d = BoatDesign.Raft;
        d.rudderArea *= rig.rudderTimes;
        d.mass += rig.cargoKg;
        if (rig.cargoKg > 0f) d = BoatDesign.Finned(d);
        for (int k = 0; k < d.fins.Length; k++) d.fins[k].area *= rig.finTimes;
        return d;
    }

    public static float Knots(RaftRig rig, float level, float off)
    {
        foreach (float set in Sails)
            if (Sailed(rig, level, off, set) is var knots && !float.IsNaN(knots)) return knots;
        return 0f;
    }

    static float Sailed(RaftRig rig, float level, float off, float set)
    {
        QuickRun.SwellSaid(out var w);
        w.windStrength = level;
        w.gusts = 0f;
        w.windToward = w.swellToward = new Vector2(0f, 1f);
        var waves = new SeaWaves();
        waves.Build(QuickRun.Seed, w);
        var sea = new OpenSea(waves) { strength = level };
        var want = Quaternion.Euler(0f, off, 0f) * new Vector3(0f, 0f, -1f);
        var d = Design(rig);
        var b = new CoreBoat(d, sea, Vector3.zero, Mathf.Atan2(want.x, want.z) * Mathf.Rad2Deg);
        b.crew.Add(new Tiller { Place = new Vector3(0f, 0f, -d.length * 0.5f + Mathf.Min(1.2f, d.length * 0.2f)) });
        if (rig.cloth == SailCloth.Woven) b.Fit(SailCloth.Woven);
        b.LayOnSea();
        b.time = QuickRun.TourClock;
        b.wind = w.Wind;
        b.step.SetAll(set);
        b.body.velocity = b.body.Forward;
        bool over = false;
        void Run(float seconds)
        {
            for (int k = 0; !over && k < Mathf.RoundToInt(seconds / CoreBody.PhysicsStep); k++)
            {
                foreach (var sail in b.step.Sails) sail.sheet = Mathf.MoveTowards(sail.sheet, sail.BestSheet(), 40f * CoreBody.PhysicsStep);
                var fwd = Vector3.ProjectOnPlane(b.body.Forward, Vector3.up).normalized;
                b.steer = Mathf.Clamp(Vector3.SignedAngle(fwd, want, Vector3.up) / 25f - b.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
                b.Tick(CoreBody.PhysicsStep);
                over = b.body.Up.y < 0.3f;
            }
        }
        Run(Settle);
        var from = b.body.position;
        Run(Measured);
        if (over) return float.NaN;
        var moved = b.body.position - from;
        return Mathf.Max(0f, Vector3.Dot(new Vector3(moved.x, 0f, moved.z), want)) / Measured * 1.94384f;
    }

    public static string File_ => Path.Combine(IslandsKeptInTheCore.Root(), "docs", "research", "evenings-to-the-ship", "raft-speeds.txt");

    public static void Measure()
    {
        var offs = QuickRun.ReachOffs;
        Directory.CreateDirectory(Path.GetDirectoryName(File_));
        var had = File.Exists(File_) ? File.ReadAllLines(File_).ToList() : new List<string> { "The raft's knots made good along her course, by RaftTrial; degrees off the wind: " + string.Join(" ", offs) };
        foreach (var rig in RaftRig.All)
            foreach (float level in Levels)
            {
                string start = $"{rig.name}|{level}|";
                if (had.Exists(l => l.StartsWith(start, StringComparison.Ordinal))) continue;
                var knots = new float[offs.Length];
                Parallel.For(0, offs.Length, o => knots[o] = Knots(rig, level, offs[o]));
                had.Add(start + string.Join(" ", knots.Select(k => k.ToString("0.00", CultureInfo.InvariantCulture))));
                File.WriteAllLines(File_, had);
            }
        if (had.Exists(l => l.StartsWith(Oars, StringComparison.Ordinal))) return;
        var rowed = new float[5];
        Parallel.For(0, rowed.Length, l => rowed[l] = Mathf.Max(0f, QuickRun.RowedStraightIntoTheWind(QuickRun.Oared.Raft, l).knots));
        had.Add($"{Oars}|0 to 4|{string.Join(" ", rowed.Select(k => k.ToString("0.00", CultureInfo.InvariantCulture)))}");
        File.WriteAllLines(File_, had);
    }
}
