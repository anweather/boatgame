// A boat in the core (T15): its design's hull in the water (HullWater) on a plain body (CoreBody) weighed as Boat weighs it (BoatWeight), its crew, and its step (BoatStep) as the game runs them, each physics step on the core's open sea in a steady wind.
using System.Collections.Generic;
using UnityEngine;

public sealed class CoreBoat
{
    public readonly BoatDesign design;
    public readonly CoreBody body = new CoreBody();
    public readonly HullWater water;
    public readonly BoatStep step;
    public readonly List<ICrew> crew = new List<ICrew>();
    public readonly OpenSea sea;
    public readonly Vector3 dryCentre, dryInertia;
    public Vector3 wind;
    public System.Func<Vector3, Vector3> windAt;
    public float row, throttle, steer;
    public int bailing;
    public double time;

    readonly BoatWeight weight = new BoatWeight();

    public CoreBoat(BoatDesign d, OpenSea sea, Vector3 at, float yaw = 0f)
    {
        design = d;
        this.sea = sea;
        var (verts, tris) = HullPlan.Shell(d);
        float min = float.MaxValue, max = float.MinValue;
        foreach (var v in verts)
        {
            min = Mathf.Min(min, v.z);
            max = Mathf.Max(max, v.z);
        }
        water = new HullWater
        {
            waterlineLength = d.length * (d.endSharpness > 0f ? 0.9f : 1f),
            dragMass = d.mass,
            planingDrag = d.planingDrag,
            slips = d.slips,
        };
        water.Load(verts.ToArray(), tris.ToArray(), max - min);

        dryCentre = new Vector3(0f, -d.depth + d.centreOfMassHeight, 0f);
        var (cv, ct) = HullPlan.Shell(d, 8, 3);
        dryInertia = CoreBody.InertiaOf(cv.ToArray(), ct.ToArray(), d.mass, dryCentre, out _, out _);
        body.mass = d.mass;
        body.centerOfMass = dryCentre;
        body.inertiaTensor = dryInertia;
        body.position = at + Vector3.up * d.depth * 0.4f;
        body.rotation = Quaternion.Euler(0f, yaw, 0f);
        step = new BoatStep(d, d.sailArea, water, crew, body, HeightAt, xz => -1000f, p => windAt != null ? windAt(p) : wind);
    }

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
        water.Step(body, sea, true, dt);
        step.Fly(water.Submerged <= 0.0005f, water.Slam, dt);
        if (step.Step(design, row, throttle, steer, bailing, crew.Count > 0, dt)) step.BreakMast();
        body.Integrate(dt);
        time += dt;
    }

    public float Heel => Vector3.Angle(body.Up, Vector3.up);
    public float Yaw => Mathf.Atan2(body.Forward.x, body.Forward.z) * Mathf.Rad2Deg;
}
