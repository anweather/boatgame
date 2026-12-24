// Experiment #1694's rigid body that can lie on the ground: the core's CoreBody (the same damping, the same steps) with what it lacks, the ground: where a point of the hull is in the bed, a push that stops it going further in and a rub of BoatAfloat.GroundGrip that holds it still up to its share of that push, found by sequential impulses as the engine finds it.
using UnityEngine;

public sealed class GroundedBody : IBody
{
    public const float Slides = 0.8f, BoatAfloatGrip = 0.3f, Rounds = 12, Slop = 0.005f, Lifts = 0.1f, LiftsAtMost = 0.5f;

    public Vector3 position, velocity, angularVelocity, centerOfMass, inertiaTensor = Vector3.one;
    public Quaternion rotation = Quaternion.identity;
    public float mass = 1f, linearDamping, angularDamping;
    public readonly Vector3[] keel;
    public System.Func<Vector2, float> bed;
    public int Touching { get; private set; }
    public float Rubbed { get; private set; }

    Vector3 force, torque;
    readonly Vector3[] arm, normal;
    readonly float[] pressed, rubbedX, rubbedZ, want;

    public GroundedBody(Vector3[] keel)
    {
        this.keel = keel;
        int n = keel.Length;
        arm = new Vector3[n];
        normal = new Vector3[n];
        pressed = new float[n];
        rubbedX = new float[n];
        rubbedZ = new float[n];
        want = new float[n];
    }

    public float Mass => mass;
    public Vector3 Forward => rotation * Vector3.forward;
    public Vector3 Up => rotation * Vector3.up;
    public Vector3 Position => position;
    public Matrix4x4 LocalToWorld => Matrix4x4.TRS(position, rotation, new Vector3(1f, 1f, 1f));
    public Vector3 WorldCenterOfMass => position + rotation * centerOfMass;
    public Vector3 Velocity => velocity;
    public Vector3 Gravity => new(0f, -9.81f, 0f);
    public Vector3 GetPointVelocity(Vector3 at) => velocity + Vector3.Cross(angularVelocity, at - WorldCenterOfMass);
    public Vector3 TransformPoint(Vector3 local) => position + rotation * local;
    public Vector3 TransformDirection(Vector3 local) => rotation * local;
    public Vector3 InverseTransformDirection(Vector3 world) => CoreBody.Inverse(rotation) * world;

    public void AddForceAtPosition(Vector3 f, Vector3 at)
    {
        force += f;
        torque += Vector3.Cross(at - WorldCenterOfMass, f);
    }

    public void AddForce(Vector3 f) => force += f;

    Vector3 Turned(Vector3 t)
    {
        var l = CoreBody.Inverse(rotation) * t;
        return rotation * new Vector3(l.x / inertiaTensor.x, l.y / inertiaTensor.y, l.z / inertiaTensor.z);
    }

    float Heft(Vector3 r, Vector3 way) => 1f / (1f / mass + Vector3.Dot(way, Vector3.Cross(Turned(Vector3.Cross(r, way)), r)));

    void Push(Vector3 r, Vector3 impulse)
    {
        velocity += impulse / mass;
        angularVelocity += Turned(Vector3.Cross(r, impulse));
    }

    public void Integrate(float dt)
    {
        velocity += (force / mass + Gravity) * dt;
        angularVelocity += Turned(torque) * dt;
        velocity *= Mathf.Max(0f, 1f - linearDamping * dt);
        angularVelocity *= Mathf.Max(0f, 1f - angularDamping * dt);
        Ground(dt);
        if (angularVelocity.magnitude > BoatDesign.MostSpin) angularVelocity = angularVelocity.normalized * BoatDesign.MostSpin;
        var centre = WorldCenterOfMass + velocity * dt;
        var by = angularVelocity * dt;
        float angle = by.magnitude;
        if (angle > 1e-9f)
        {
            var axis = by * (Mathf.Sin(angle * 0.5f) / angle);
            var r = new Quaternion(axis.x, axis.y, axis.z, Mathf.Cos(angle * 0.5f)) * rotation;
            float n = Mathf.Sqrt(r.x * r.x + r.y * r.y + r.z * r.z + r.w * r.w);
            rotation = new Quaternion(r.x / n, r.y / n, r.z / n, r.w / n);
        }
        position = centre - rotation * centerOfMass;
        force = torque = Vector3.zero;
    }

    void Ground(float dt)
    {
        Touching = 0;
        Rubbed = 0f;
        if (bed == null) return;
        var middle = WorldCenterOfMass;
        for (int i = 0; i < keel.Length; i++)
        {
            var at = TransformPoint(keel[i]);
            float deep = bed(new Vector2(at.x, at.z)) - at.y;
            float comes = GetPointVelocity(at).y * dt;
            if (deep < 0f && deep - comes < 0f) continue;
            int k = Touching++;
            const float e = 0.5f;
            float x = bed(new Vector2(at.x + e, at.z)) - bed(new Vector2(at.x - e, at.z)), z = bed(new Vector2(at.x, at.z + e)) - bed(new Vector2(at.x, at.z - e));
            normal[k] = new Vector3(-x, 2f * e, -z).normalized;
            arm[k] = at - middle;
            pressed[k] = rubbedX[k] = rubbedZ[k] = 0f;
            float gap = deep * normal[k].y;
            want[k] = gap < 0f ? gap / dt : Mathf.Min(LiftsAtMost, Lifts * Mathf.Max(0f, gap - Slop) / dt);
        }
        for (int round = 0; round < Rounds; round++)
            for (int k = 0; k < Touching; k++)
            {
                var n = normal[k];
                var r = arm[k];
                float into = Vector3.Dot(velocity + Vector3.Cross(angularVelocity, r), n);
                float before = pressed[k];
                pressed[k] = Mathf.Max(0f, before + (want[k] - into) * Heft(r, n));
                Push(r, n * (pressed[k] - before));
                var a = Vector3.Cross(n, Vector3.forward).normalized;
                var b = Vector3.Cross(a, n);
                var slides = velocity + Vector3.Cross(angularVelocity, r);
                float x = rubbedX[k] - Vector3.Dot(slides, a) * Heft(r, a), z = rubbedZ[k] - Vector3.Dot(slides, b) * Heft(r, b);
                float rubs = Mathf.Sqrt(x * x + z * z), most = BoatAfloatGrip * pressed[k];
                if (rubs > most)
                {
                    float keeps = rubs > 1e-9f ? Slides * most / rubs : 0f;
                    x *= keeps;
                    z *= keeps;
                }
                Push(r, a * (x - rubbedX[k]) + b * (z - rubbedZ[k]));
                rubbedX[k] = x;
                rubbedZ[k] = z;
            }
        for (int k = 0; k < Touching; k++) Rubbed += Mathf.Sqrt(rubbedX[k] * rubbedX[k] + rubbedZ[k] * rubbedZ[k]) / dt;
    }
}
