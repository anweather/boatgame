// A boat in the core (T15): its design's hull in the water (HullWater) on a plain body (CoreBody) weighed as Boat weighs it (BoatWeight), its crew, and its step (BoatStep) as the game runs them, each physics step on the core's open sea in a steady wind; hulls lashed to it (an outrigger's float, B200) push the same body where they sit, with their beams' weight and load, as Boat.Lash has them in play.
using System.Collections.Generic;
using UnityEngine;

public sealed class CoreBoat
{
    public readonly BoatDesign design;
    public readonly CoreBody body = new CoreBody();
    public readonly HullWater water;
    public readonly BoatStep step;
    public readonly List<ICrew> crew = new List<ICrew>();
    public readonly List<(float mass, Vector3 at)> passengers = new List<(float mass, Vector3 at)>();
    public readonly OpenSea sea;
    public readonly Vector3 dryCentre, dryInertia;
    public Vector3 wind;
    public System.Func<Vector3, Vector3> windAt;
    public System.Func<Vector2, float> bedAt = _ => -1000f;
    public float row, throttle, steer;
    public int bailing, pumping;
    public double time;

    readonly BoatWeight weight = new BoatWeight();

    public sealed class LashedHull
    {
        public BoatDesign design;
        public Vector3 at, dryCentre, dryInertia, lastVelocity;
        public HullWater water;
        public LashedBody body;
        public readonly List<Vector3> beams = new List<Vector3>();
        public float load, age;
        public bool measured;
    }

    public readonly List<LashedHull> lashed = new List<LashedHull>();
    public float beamStrength = 800f, mostStrain;
    public bool BeamSnapped => mostStrain >= 1f;

    public float BeamStrain
    {
        get
        {
            float most = 0f;
            foreach (var l in lashed) most = Mathf.Max(most, beamStrength > 0f ? l.load / beamStrength : 0f);
            return most;
        }
    }

    public CoreBoat(BoatDesign d, OpenSea sea, Vector3 at, float yaw = 0f)
    {
        design = d;
        this.sea = sea;
        water = WaterOf(d);
        dryCentre = DryCentre(d);
        dryInertia = DryInertia(d);
        body.mass = d.mass;
        body.linearDamping = d.LinearDamping;
        body.angularDamping = BoatDesign.TurnDamping;
        body.centerOfMass = dryCentre;
        body.inertiaTensor = dryInertia;
        body.position = at + Vector3.up * d.depth * 0.4f;
        body.rotation = Quaternion.Euler(0f, yaw, 0f);
        step = new BoatStep(d, d.sailArea, water, crew, body, HeightAt, xz => bedAt(xz), p => windAt != null ? windAt(p) : wind);
    }

    static HullWater WaterOf(BoatDesign d)
    {
        var (verts, tris) = HullPlan.Shell(d);
        float min = float.MaxValue, max = float.MinValue;
        foreach (var v in verts)
        {
            min = Mathf.Min(min, v.z);
            max = Mathf.Max(max, v.z);
        }
        var w = new HullWater
        {
            waterlineLength = d.WaterlineLength,
            dragMass = d.mass,
            planingDrag = d.planingDrag,
            speedWall = d.speedWall,
            slips = d.slips,
            slipsAcross = d.slipsAcross,
        };
        w.Load(verts.ToArray(), tris.ToArray(), max - min);
        return w;
    }

    static Vector3 DryCentre(BoatDesign d) => new Vector3(0f, -d.depth + d.centreOfMassHeight, 0f);

    static Vector3 DryInertia(BoatDesign d)
    {
        var (cv, ct) = HullPlan.Shell(d, 8, 3);
        return CoreBody.InertiaOf(cv.ToArray(), ct.ToArray(), d.mass, DryCentre(d), out _, out _);
    }

    public LashedHull Lash(BoatDesign d, Vector3 near, int beams)
    {
        var at = LashPlan.Placed(design, d, near);
        var l = new LashedHull { design = d, at = at, water = WaterOf(d), dryCentre = DryCentre(d), dryInertia = DryInertia(d), body = new LashedBody(body, at) };
        for (int n = 0; n < Mathf.Min(beams, LashPlan.MostBeams); n++) l.beams.Add(LashPlan.BeamAt(design, d, at, n));
        lashed.Add(l);
        return l;
    }

    public LashedHull Outrigger() => Lash(BoatDesign.Float, LashPlan.OutriggerAt(design), LashPlan.OutriggerBooms);

    public void Fit(SailCloth cloth)
    {
        step.MastStrength = design.MastStrengthUnder(cloth);
        if (!step.MastBroken) step.Sail.area = design.SailAreaOf(cloth);
    }

    float HeightAt(Vector3 at) => sea.HeightAt(at);

    public void Weigh()
    {
        weight.Clear();
        weight.Hull(BoatWeight.HullMass(design), dryCentre, step.Bilge.Mass, step.Bilge.Centre, dryInertia, design.mass);
        foreach (var c in crew) weight.Load(BoatWeight.CrewMass, BoatWeight.CrewAt(BoatWeight.OnDeck(design, c.Place), c.High));
        foreach (var (mass, at) in passengers) weight.Load(mass, at);
        foreach (var l in lashed) weight.Hull(BoatWeight.HullMass(l.design), l.at + l.dryCentre, 0f, l.at + l.dryCentre, l.dryInertia, l.design.mass);
        foreach (var l in lashed)
            foreach (var b in l.beams) weight.Beam(LashPlan.BeamMass, b);
        weight.Sum();
        body.mass = weight.Mass;
        body.centerOfMass = weight.Centre;
        body.inertiaTensorRotation = Quaternion.identity;
        body.inertiaTensor = weight.Inertia;
    }

    public void LayOnSea()
    {
        Weigh();
        body.position.y = HeightAt(body.position) + water.Afloat(body.mass);
        body.velocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
    }

    public void Tick(float dt = CoreBody.PhysicsStep)
    {
        sea.waves.Advance(time);
        sea.now = time;
        Weigh();
        Strain(dt);
        water.Step(body, sea, true, dt);
        bool clear = water.Submerged <= 0.0005f;
        float slam = water.Slam;
        foreach (var l in lashed)
        {
            l.water.Step(l.body, sea, false, dt);
            clear &= l.water.Submerged <= 0.0005f;
            slam += l.water.Slam;
        }
        step.Fly(clear, slam, dt);
        step.Bilge.pumpers = pumping;
        if (WheelOrders.SailsFrom(design)) step.HearTheWheel(design, dt);
        if (step.Step(design, row, throttle, steer, bailing, crew.Count > 0, dt)) step.BreakMast();
        body.Integrate(dt);
        time += dt;
    }

    void Strain(float dt)
    {
        foreach (var l in lashed)
        {
            var v = body.GetPointVelocity(body.TransformPoint(l.at + l.dryCentre));
            var accel = l.measured ? (v - l.lastVelocity) / dt : Vector3.zero;
            l.lastVelocity = v;
            l.measured = true;
            if (l.beams.Count == 0) continue;
            float m = l.design.mass;
            var held = m * accel - (l.water.Force + m * body.gravity);
            float bending = Mathf.Abs(Vector3.Dot(held, body.Up)) * Mathf.Abs(l.at.x) / l.beams.Count;
            l.age += dt;
            if (l.age > BeamSettle) l.load = Mathf.Lerp(l.load, bending, Mathf.Clamp01(dt / 0.3f));
        }
        mostStrain = Mathf.Max(mostStrain, BeamStrain);
    }

    public const float BeamSettle = 2f;

    public float Heel => Vector3.Angle(body.Up, Vector3.up);
    public float Yaw => Mathf.Atan2(body.Forward.x, body.Forward.z) * Mathf.Rad2Deg;
}
