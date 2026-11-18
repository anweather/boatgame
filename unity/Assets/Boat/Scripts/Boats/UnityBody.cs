using UnityEngine;

// A boat's Rigidbody and its Transform as an IBody (T13): each call goes straight to Unity's own, made once with the boat.
public sealed class UnityBody : IBody
{
    readonly Rigidbody body;
    readonly Transform transform;

    public UnityBody(Rigidbody body, Transform transform)
    {
        this.body = body;
        this.transform = transform;
    }

    public float Mass => body.mass;
    public Vector3 Forward => transform.forward;
    public Vector3 GetPointVelocity(Vector3 at) => body.GetPointVelocity(at);
    public Vector3 TransformPoint(Vector3 local) => transform.TransformPoint(local);
    public Vector3 TransformDirection(Vector3 local) => transform.TransformDirection(local);
    public Vector3 InverseTransformDirection(Vector3 world) => transform.InverseTransformDirection(world);
    public void AddForceAtPosition(Vector3 force, Vector3 at) => body.AddForceAtPosition(force, at);
}
