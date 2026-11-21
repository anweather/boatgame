// A lashed hull's view of the craft's one body (B200): the body as Boat.Take gives a lashed boat in play, turned with the body and set out from it at the hull's place, so its water pushes the body there.
using UnityEngine;

public sealed class LashedBody : IBody
{
    readonly CoreBody body;
    readonly Vector3 at;

    public LashedBody(CoreBody body, Vector3 at)
    {
        this.body = body;
        this.at = at;
    }

    public float Mass => body.Mass;
    public Vector3 Forward => body.Forward;
    public Vector3 Up => body.Up;
    public Vector3 Position => body.TransformPoint(at);
    public Matrix4x4 LocalToWorld => Matrix4x4.TRS(Position, body.rotation, new Vector3(1f, 1f, 1f));
    public Vector3 WorldCenterOfMass => body.WorldCenterOfMass;
    public Vector3 Velocity => body.Velocity;
    public Vector3 Gravity => body.Gravity;
    public Vector3 GetPointVelocity(Vector3 point) => body.GetPointVelocity(point);
    public Vector3 TransformPoint(Vector3 local) => body.TransformPoint(at + local);
    public Vector3 TransformDirection(Vector3 local) => body.TransformDirection(local);
    public Vector3 InverseTransformDirection(Vector3 world) => body.InverseTransformDirection(world);
    public void AddForceAtPosition(Vector3 force, Vector3 point) => body.AddForceAtPosition(force, point);
    public void AddForce(Vector3 force) => body.AddForce(force);
}
