// One boat held at a heading in a steady or gusty wind under one of five rigs (whole, a jury rig, a jury rig with the oars left, rowed, adrift) in the core, and the way she made over the sea; the jury rig is the game's own sail (Sail) with a third of it set, a shorter mast, a yard that cannot come in closer than about 60 degrees and a weaker spar.
using System.Collections.Generic;
using UnityEngine;

public enum Rig { Whole, Jury, JuryAndOars, Rowed, Adrift }

public sealed class JuryTrial
{
    public const float Dt = CoreBody.PhysicsStep, Share = 1f / 3f, YardIn = 60f, HoldsWind = 13.5f, AirDensity = 1.225f, Hoisting = 20f, Knots = 1.94384f;
    public static readonly string[] Boats = { "the raft", "the village canoe", "the ship" };
    public static readonly float Shorter = Mathf.Sqrt(Share);

    public int boat;
    public Rig rig;
    public float wind, off, gusts, seconds;
    public float across, upwind, along, apparent, strainMost, heelMost, brokeAt = -1f, setAtEnd;
    public bool over;

    public float Speed => Mathf.Sqrt(across * across + upwind * upwind);
    public float MadeGoodOff => Mathf.Atan2(Mathf.Abs(across), upwind) * Mathf.Rad2Deg;

    static bool HasJury(Rig r) => r == Rig.Jury || r == Rig.JuryAndOars;

    public static float JuryStrength(BoatDesign d) =>
        d.sailArea / d.masts * Share * d.MastArm * (d.squareSail ? 1.15f : 1.3f) * 0.5f * AirDensity * HoldsWind * HoldsWind;

    public static BoatDesign DesignOf(int boat, Rig rig)
    {
        var d = boat == 0 ? BoatDesign.Raft : boat == 1 ? BoatDesign.Canoe : BoatDesign.Ship;
        if (HasJury(rig)) d.sailHeight *= Shorter;
        if (rig == Rig.JuryAndOars && d.oarBlades.Length > 0)
        {
            var left = new List<Vector3>(d.oarBlades);
            left.RemoveAt(left.Count / 2);
            d.oarBlades = left.ToArray();
        }
        return d;
    }

    public JuryTrial Run(int start = 0)
    {
        QuickRun.SwellSaid(out var w);
        w.windStrength = wind;
        w.gusts = gusts;
        w.windToward = new Vector2(0f, 1f);
        w.swellToward = new Vector2(0f, 1f);
        var waves = new SeaWaves();
        waves.Build(QuickRun.Seed, w);
        var want = Quaternion.Euler(0f, off, 0f) * new Vector3(0f, 0f, -1f);
        var d = DesignOf(boat, rig);
        var b = new CoreBoat(d, new OpenSea(waves) { strength = wind }, Vector3.zero, Mathf.Atan2(want.x, want.z) * Mathf.Rad2Deg);
        if (boat == 1) b.Outrigger();
        bool rows = rig == Rig.Rowed || rig == Rig.JuryAndOars, handsSteer = rig == Rig.Rowed && boat == 0;
        var helm = boat == 2 ? ShipPlan.Helm : new Vector3(0f, 0f, -d.length * 0.3f);
        QuickRun.Rower rower = null;
        if (rows && boat != 1) rower = new QuickRun.Rower { Place = boat == 2 ? ShipPlan.RowingPlaces[0] : handsSteer ? helm : Vector3.zero, OarPort = 1f, OarStarboard = 1f };
        if (!handsSteer) b.crew.Add(new QuickRun.WheelHand { Place = helm });
        if (rower != null) b.crew.Add(rower);
        if (rig == Rig.JuryAndOars && boat == 0) rower.OarPort = 0f;
        if (rows && boat == 1) b.row = rig == Rig.JuryAndOars ? 0.5f : 1f;
        b.LayOnSea();
        b.time = QuickRun.TourClock + 60.0 * start;
        QuickRun.Gusty(b, w);
        float set = rig == Rig.Whole ? 1f : HasJury(rig) ? Share : 0f;
        b.step.SetAll(0f);
        if (HasJury(rig))
        {
            foreach (var s in b.step.Sails) s.minBoom = YardIn;
            b.step.MastStrength = JuryStrength(d);
        }
        else if (rig != Rig.Whole) foreach (var s in b.step.Sails) s.area = 0f;

        float settle = boat == 2 ? 120f : 40f, measured = seconds > 0f ? seconds : boat == 2 ? 90f : 60f;
        int first = Mathf.RoundToInt(settle / Dt), last = first + Mathf.RoundToInt(measured / Dt);
        var from = Vector3.zero;
        var ahead = Vector3.zero;
        double felt = 0;
        for (int i = 0; i < last; i++)
        {
            if (i == first) from = b.body.position;
            foreach (var s in b.step.Sails) s.sheet = Mathf.MoveTowards(s.sheet, s.BestSheet(), 40f * Dt);
            var fwd = Vector3.ProjectOnPlane(b.body.Forward, Vector3.up).normalized;
            float error = Vector3.SignedAngle(fwd, want, Vector3.up);
            float c = Mathf.Clamp(error / 25f - b.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
            if (handsSteer)
            {
                bool round = Mathf.Abs(error) > QuickRun.TurnsOnTheSpotPast;
                rower.OarPort = round ? Mathf.Sign(c) : Mathf.Clamp(1f + c, -1f, 1f);
                rower.OarStarboard = round ? -Mathf.Sign(c) : Mathf.Clamp(1f - c, -1f, 1f);
            }
            else b.steer = c;
            QuickRun.Hands(b, b.step.Bilge.Fill > 0.01f ? 1 : 0);
            b.step.SetAll(set * Mathf.Clamp01(i * Dt / Hoisting));
            bool whole = !b.step.MastBroken;
            b.Tick(Dt);
            if (whole && b.step.MastBroken && brokeAt < 0f) brokeAt = (i + 1) * Dt;
            if (b.body.Up.y < 0.17f) over = true;
            if (i < first) continue;
            strainMost = Mathf.Max(strainMost, b.step.MastStrain);
            heelMost = Mathf.Max(heelMost, b.Heel);
            ahead += fwd;
            var local = b.body.InverseTransformDirection(b.windAt != null ? b.windAt(b.body.position) - b.body.velocity : b.wind - b.body.velocity);
            felt += Mathf.Abs(Mathf.Atan2(local.x, -local.z) * Mathf.Rad2Deg);
        }
        var way = (b.body.position - from) / measured * Knots;
        across = way.x * -1f * Mathf.Sign(Mathf.Sin(off * Mathf.Deg2Rad) + 1e-4f);
        upwind = -way.z;
        along = Vector3.Dot(way, want);
        apparent = (float)(felt / (last - first));
        setAtEnd = b.step.Sail.set;
        return this;
    }
}
