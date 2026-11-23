// A plain rigid body for the core's boat tests (T13, T14): set where it is, how it is turned and how it moves, and it keeps each force the force-makers, the hull and the bilge put on it.
using System.Collections.Generic;
using UnityEngine;

public sealed class PlainBody : IBody
{
    public Vector3 position;
    public Quaternion rotation = Quaternion.identity;
    public Vector3 velocity, angularVelocity, centre;
    public float mass = 100f;
    public Vector3 gravity = new Vector3(0f, -9.81f, 0f);

    public readonly List<(Vector3 force, Vector3 at)> Pushes = new List<(Vector3, Vector3)>();

    public float Mass => mass;
    public Vector3 Forward => rotation * Vector3.forward;
    public Vector3 Up => rotation * Vector3.up;
    public Vector3 Position => position;
    public Matrix4x4 LocalToWorld => Matrix4x4.TRS(position, rotation, new Vector3(1f, 1f, 1f));
    public Vector3 WorldCenterOfMass => TransformPoint(centre);
    public Vector3 Velocity => velocity;
    public Vector3 Gravity => gravity;
    public Vector3 GetPointVelocity(Vector3 at) => velocity + Vector3.Cross(angularVelocity, at - TransformPoint(centre));
    public Vector3 TransformPoint(Vector3 local) => position + rotation * local;
    public Vector3 TransformDirection(Vector3 local) => rotation * local;
    public Vector3 InverseTransformDirection(Vector3 world) => new Quaternion(-rotation.x, -rotation.y, -rotation.z, rotation.w) * world;
    public void AddForceAtPosition(Vector3 force, Vector3 at) => Pushes.Add((force, at));
    public void AddForce(Vector3 force) => Pushes.Add((force, WorldCenterOfMass));

    public Vector3 Force
    {
        get
        {
            var sum = Vector3.zero;
            foreach (var p in Pushes) sum += p.force;
            return sum;
        }
    }

    public Vector3 Torque
    {
        get
        {
            var sum = Vector3.zero;
            var c = TransformPoint(centre);
            foreach (var p in Pushes) sum += Vector3.Cross(p.at - c, p.force);
            return sum;
        }
    }
}
