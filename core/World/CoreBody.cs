// A plain rigid body for the core (T15): mass, a centre of mass and a principal inertia turned by a rotation as Unity's Rigidbody has them, forces and torques gathered at points, gravity and PhysX's damping, stepped by semi-implicit Euler (velocity first, then position), with no collisions.
using UnityEngine;

public sealed class CoreBody : IBody
{
    public const float PhysicsStep = 0.0125f;

    public Vector3 position;
    public Quaternion rotation = Quaternion.identity;
    public Vector3 velocity, angularVelocity;
    public float mass = 1f;
    public Vector3 centerOfMass;
    public Vector3 inertiaTensor = new Vector3(1f, 1f, 1f);
    public Quaternion inertiaTensorRotation = Quaternion.identity;
    public float linearDamping = 0.01f, angularDamping = 0.05f, maxAngularVelocity = BoatDesign.MostSpin;
    public Vector3 gravity = new Vector3(0f, -9.81f, 0f);
    public bool freezeYaw, holdHeading;
    float heldHeading = float.NaN;

    Vector3 force, torque;

    public float Mass => mass;
    public Vector3 Forward => rotation * Vector3.forward;
    public Vector3 Up => rotation * Vector3.up;
    public Vector3 Right => rotation * Vector3.right;
    public Vector3 Position => position;
    public Matrix4x4 LocalToWorld => Matrix4x4.TRS(position, rotation, new Vector3(1f, 1f, 1f));
    public Vector3 WorldCenterOfMass => TransformPoint(centerOfMass);
    public Vector3 Velocity => velocity;
    public Vector3 Gravity => gravity;
    public Vector3 GetPointVelocity(Vector3 at) => velocity + Vector3.Cross(angularVelocity, at - WorldCenterOfMass);
    public Vector3 TransformPoint(Vector3 local) => position + rotation * local;
    public Vector3 TransformDirection(Vector3 local) => rotation * local;
    public Vector3 InverseTransformDirection(Vector3 world) => Inverse(rotation) * world;
    public Vector3 InverseTransformPoint(Vector3 world) => Inverse(rotation) * (world - position);

    public void AddForceAtPosition(Vector3 f, Vector3 at)
    {
        force += f;
        torque += Vector3.Cross(at - WorldCenterOfMass, f);
    }

    public void AddForce(Vector3 f) => force += f;

    public void AddTorque(Vector3 t) => torque += t;

    public void Integrate(float dt)
    {
        velocity += (force / mass + gravity) * dt;
        var axes = rotation * inertiaTensorRotation;
        var t = Inverse(axes) * torque;
        var turn = new Vector3(t.x / inertiaTensor.x, t.y / inertiaTensor.y, t.z / inertiaTensor.z);
        angularVelocity += axes * turn * dt;
        velocity *= Mathf.Max(0f, 1f - linearDamping * dt);
        angularVelocity *= Mathf.Max(0f, 1f - angularDamping * dt);
        if (freezeYaw) angularVelocity.y = 0f;
        if (angularVelocity.magnitude > maxAngularVelocity) angularVelocity = angularVelocity.normalized * maxAngularVelocity;

        var centre = WorldCenterOfMass + velocity * dt;
        rotation = Turned(rotation, angularVelocity * dt);
        if (holdHeading) rotation = Held(rotation);
        position = centre - rotation * centerOfMass;
        force = Vector3.zero;
        torque = Vector3.zero;
    }

    Quaternion Held(Quaternion q)
    {
        var f = q * Vector3.forward;
        if (f.x * f.x + f.z * f.z < 1e-6f) return q;
        float now = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
        if (float.IsNaN(heldHeading)) heldHeading = now;
        return Quaternion.AngleAxis(Mathf.DeltaAngle(now, heldHeading), Vector3.up) * q;
    }

    public static Quaternion Inverse(Quaternion q) => new Quaternion(-q.x, -q.y, -q.z, q.w);

    static Quaternion Turned(Quaternion q, Vector3 by)
    {
        float angle = by.magnitude;
        if (angle < 1e-9f) return q;
        var axis = by / angle;
        float s = Mathf.Sin(angle * 0.5f);
        var r = new Quaternion(axis.x * s, axis.y * s, axis.z * s, Mathf.Cos(angle * 0.5f)) * q;
        float n = Mathf.Sqrt(r.x * r.x + r.y * r.y + r.z * r.z + r.w * r.w);
        return new Quaternion(r.x / n, r.y / n, r.z / n, r.w / n);
    }

    public static Vector3 InertiaOf(Vector3[] verts, int[] tris, float mass, Vector3 about, out float volume, out Vector3 products)
    {
        double v = 0, xx = 0, yy = 0, zz = 0, xy = 0, yz = 0, zx = 0;
        for (int i = 0; i < tris.Length; i += 3)
        {
            var a = verts[tris[i]] - about;
            var b = verts[tris[i + 1]] - about;
            var c = verts[tris[i + 2]] - about;
            double d = Vector3.Dot(a, Vector3.Cross(b, c));
            v += d / 6.0;
            xx += d * Second(a.x, b.x, c.x);
            yy += d * Second(a.y, b.y, c.y);
            zz += d * Second(a.z, b.z, c.z);
            xy += d * Mixed(a.x, b.x, c.x, a.y, b.y, c.y);
            yz += d * Mixed(a.y, b.y, c.y, a.z, b.z, c.z);
            zx += d * Mixed(a.z, b.z, c.z, a.x, b.x, c.x);
        }
        double density = mass / v;
        volume = (float)v;
        products = new Vector3((float)(-density * yz), (float)(-density * zx), (float)(-density * xy));
        return new Vector3((float)(density * (yy + zz)), (float)(density * (xx + zz)), (float)(density * (xx + yy)));
    }

    static double Second(double a, double b, double c) => (a * a + b * b + c * c + a * b + b * c + c * a) / 60.0;

    static double Mixed(double a1, double b1, double c1, double a2, double b2, double c2) =>
        (2.0 * (a1 * a2 + b1 * b2 + c1 * c2) + a1 * b2 + a2 * b1 + a1 * c2 + a2 * c1 + b1 * c2 + b2 * c1) / 120.0;
}
