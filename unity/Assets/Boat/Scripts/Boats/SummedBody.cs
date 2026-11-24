using UnityEngine;

// A Rigidbody read once a physics step and pushed once (B303): its place, turn, speed, spin and middle of weight are taken at Begin, a point's speed is worked out here (the speed plus the spin across the arm, as Rigidbody.GetPointVelocity does), and every push is added up as one force and one twist about the middle of weight, handed to the Rigidbody at End. A hull with many faces under water (the ship's) then asks the engine twice a step instead of three times a face.
public sealed class SummedBody : IBody
{
    readonly Rigidbody body;
    readonly Transform transform;
    Matrix4x4 localToWorld;
    Quaternion turn;
    Vector3 position, centre, velocity, spin, force, twist;

    public SummedBody(Rigidbody body, Transform transform)
    {
        this.body = body;
        this.transform = transform;
    }

    public void Begin()
    {
        localToWorld = transform.localToWorldMatrix;
        turn = transform.rotation;
        position = transform.position;
        centre = body.worldCenterOfMass;
        velocity = body.linearVelocity;
        spin = body.angularVelocity;
        force = Vector3.zero;
        twist = Vector3.zero;
    }

    public void End()
    {
        body.AddForce(force);
        body.AddTorque(twist);
    }

    public float Mass => body.mass;
    public Vector3 Forward => turn * Vector3.forward;
    public Vector3 Up => turn * Vector3.up;
    public Vector3 Position => position;
    public Matrix4x4 LocalToWorld => localToWorld;
    public Vector3 WorldCenterOfMass => centre;
    public Vector3 Velocity => velocity;
    public Vector3 Gravity => Physics.gravity;
    public Vector3 GetPointVelocity(Vector3 at) => velocity + Vector3.Cross(spin, at - centre);
    public Vector3 TransformPoint(Vector3 local) => localToWorld.MultiplyPoint3x4(local);
    public Vector3 TransformDirection(Vector3 local) => turn * local;
    public Vector3 InverseTransformDirection(Vector3 world) => Quaternion.Inverse(turn) * world;

    public void AddForceAtPosition(Vector3 push, Vector3 at)
    {
        force += push;
        twist += Vector3.Cross(at - centre, push);
    }

    public void AddForce(Vector3 push) => force += push;
}
