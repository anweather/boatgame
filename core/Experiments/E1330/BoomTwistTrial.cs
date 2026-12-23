// The outrigger's two booms, each with its own share of the float's push: the up-and-down push shared as CoreBoat.Strain shares it, plus the float's pitching moment over the booms' spacing, plus on one and minus on the other. The float's water is stepped a second time beside the game's, from the same body at the same moment, onto a body that only writes the pushes down, so the moment holds every push (the slams too) and the craft is not moved.
using System.Collections.Generic;
using UnityEngine;

public sealed class BoomTwistTrial
{
    sealed class Written : IBody
    {
        readonly IBody seen;
        public Vector3 force, moment, about;

        public Written(IBody seen) { this.seen = seen; }

        public void Clear(Vector3 centre)
        {
            about = centre;
            force = moment = Vector3.zero;
        }

        public float Mass => seen.Mass;
        public Vector3 Forward => seen.Forward;
        public Vector3 Up => seen.Up;
        public Vector3 Position => seen.Position;
        public Matrix4x4 LocalToWorld => seen.LocalToWorld;
        public Vector3 WorldCenterOfMass => seen.WorldCenterOfMass;
        public Vector3 Velocity => seen.Velocity;
        public Vector3 Gravity => seen.Gravity;
        public Vector3 GetPointVelocity(Vector3 point) => seen.GetPointVelocity(point);
        public Vector3 TransformPoint(Vector3 local) => seen.TransformPoint(local);
        public Vector3 TransformDirection(Vector3 local) => seen.TransformDirection(local);
        public Vector3 InverseTransformDirection(Vector3 world) => seen.InverseTransformDirection(world);

        public void AddForceAtPosition(Vector3 f, Vector3 point)
        {
            force += f;
            moment += Vector3.Cross(point - about, f);
        }

        public void AddForce(Vector3 f) => force += f;
    }

    public readonly CoreBoat boat;
    public readonly CoreBoat.LashedHull hull;
    readonly HullWater water;
    readonly Written written;
    Vector3 lastVelocity, lastSpin, lastForce, lastMoment;
    bool measured;
    float age;

    public float evenLoad;
    public readonly float[] loads;
    public float lift, twist, liftSigned, twistSigned;
    public float mostApart;

    public BoomTwistTrial(CoreBoat boat)
    {
        this.boat = boat;
        hull = boat.lashed[0];
        written = new Written(hull.body);
        loads = new float[hull.beams.Count];
        water = new HullWater
        {
            waterlineLength = hull.water.waterlineLength,
            dragMass = hull.water.dragMass,
            planingDrag = hull.water.planingDrag,
            speedWall = hull.water.speedWall,
            slips = hull.water.slips,
            slipsAcross = hull.water.slipsAcross,
        };
        var (verts, tris) = HullPlan.Shell(hull.design);
        float min = float.MaxValue, max = float.MinValue;
        foreach (var v in verts)
        {
            min = Mathf.Min(min, v.z);
            max = Mathf.Max(max, v.z);
        }
        water.Load(verts.ToArray(), tris.ToArray(), max - min);
    }

    public static float[] Shares(Vector3 held, Vector3 moment, Vector3 centre, IReadOnlyList<Vector3> beams)
    {
        var middle = Vector3.zero;
        foreach (var b in beams) middle += b;
        middle /= beams.Count;
        float spread = 0f;
        foreach (var b in beams) spread += (b.z - middle.z) * (b.z - middle.z);
        float pitching = moment.x + Vector3.Cross(new Vector3(0f, centre.y - middle.y, centre.z - middle.z), held).x;
        var shares = new float[beams.Count];
        for (int i = 0; i < shares.Length; i++)
            shares[i] = held.y / beams.Count - (spread > 1e-4f ? pitching * (beams[i].z - middle.z) / spread : 0f);
        return shares;
    }

    public void Tick(float dt)
    {
        var body = boat.body;
        boat.sea.waves.Advance(boat.time);
        boat.sea.now = boat.time;
        boat.Weigh();
        var centre = body.TransformPoint(hull.at + hull.dryCentre);
        Strain(body, centre, dt);
        written.Clear(centre);
        water.Step(written, boat.sea, false, dt);
        lastForce = water.Force;
        lastMoment = written.moment;
        boat.Tick(dt);
        mostApart = Mathf.Max(mostApart, (water.Force - hull.water.Force).magnitude);
    }

    void Strain(CoreBody body, Vector3 centre, float dt)
    {
        var v = body.GetPointVelocity(centre);
        var spin = body.angularVelocity;
        var accel = measured ? (v - lastVelocity) / dt : Vector3.zero;
        var spinning = measured ? (spin - lastSpin) / dt : Vector3.zero;
        lastVelocity = v;
        lastSpin = spin;
        measured = true;
        float m = hull.design.mass;
        var held = body.InverseTransformDirection(m * accel - (lastForce + m * body.gravity));
        var inertia = hull.dryInertia;
        var w = body.InverseTransformDirection(spin);
        var turning = Vector3.Scale(inertia, body.InverseTransformDirection(spinning)) + Vector3.Cross(w, Vector3.Scale(inertia, w));
        var moment = turning - body.InverseTransformDirection(lastMoment);
        var shares = Shares(held, moment, hull.at + hull.dryCentre, hull.beams);
        float span = Mathf.Abs(hull.at.x), even = Mathf.Abs(held.y) * span / hull.beams.Count;
        lift = even;
        liftSigned = held.y * span / hull.beams.Count;
        twistSigned = (shares[1] - shares[0]) * 0.5f * span;
        twist = Mathf.Abs(shares[0] - shares[1]) * 0.5f * span;
        age += dt;
        if (age <= CoreBoat.BeamSettle) return;
        float ease = Mathf.Clamp01(dt / 0.3f);
        evenLoad = Mathf.Lerp(evenLoad, even, ease);
        for (int i = 0; i < loads.Length; i++) loads[i] = Mathf.Lerp(loads[i], Mathf.Abs(shares[i]) * span, ease);
    }
}
